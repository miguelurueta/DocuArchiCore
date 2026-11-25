using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

return AnalizadorLegibilidad.EjecutarRevisionCodigo(args);

/// <summary>Inspecciona miembros C# afectados y contrasta estructura y aceptación semántica sin modificar repositorios.</summary>
internal static class AnalizadorLegibilidad
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true, WriteIndented = true };

    /// <summary>Lee una solicitud local y emite diagnósticos e inventario sin incluir cuerpos del código analizado.</summary>
    /// <param name="argumentos">Ruta JSON de solicitud y opción --verify para exigir aceptación semántica.</param>
    /// <returns>Cero si la comprobación solicitada pasa, uno ante hallazgos y dos ante una entrada o repositorio inválido.</returns>
    public static int EjecutarRevisionCodigo(string[] argumentos)
    {
        var resultado = new ResultadoRevision();
        try
        {
            if (argumentos.Length is < 1 or > 2 || (argumentos.Length == 2 && argumentos[1] != "--verify"))
                throw new InvalidOperationException("Uso: CodeReadability <request.json> [--verify]");
            var solicitud = JsonSerializer.Deserialize<SolicitudRevision>(File.ReadAllText(argumentos[0]), Json)
                ?? throw new InvalidOperationException("Solicitud JSON vacía.");
            if (solicitud.Repositories.Count == 0 || solicitud.Repositories.Select(r => r.Name).Distinct().Count() != solicitud.Repositories.Count)
                throw new InvalidOperationException("Declarar repositorios únicos para inspeccionar.");
            var verificar = argumentos.Length == 2;
            foreach (var repositorio in solicitud.Repositories)
                InspeccionarRepositorioAfectado(repositorio, solicitud.Review, verificar, resultado);
            if (verificar && resultado.Members.Count > 0 && (string.IsNullOrWhiteSpace(solicitud.Review?.ReviewedBy)
                || !DateTimeOffset.TryParse(solicitud.Review?.ReviewedAtUtc, out _)))
                resultado.Findings.Add("SEMANTIC_REVIEW: indicar reviewedBy y reviewedAtUtc válidos.");
            resultado.Status = resultado.Findings.Count == 0 ? "passed" : "failed";
            Console.WriteLine(JsonSerializer.Serialize(resultado, Json));
            return resultado.Findings.Count == 0 ? 0 : 1;
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            // No imprimir stdout de Git, solicitudes ni código potencialmente sensible.
            resultado.Status = "error";
            resultado.Findings.Add("READABILITY_INPUT: " + (error is InvalidOperationException ? error.Message : error.GetType().Name));
            Console.WriteLine(JsonSerializer.Serialize(resultado, Json));
            return 2;
        }
    }

    /// <summary>Obtiene el diff desde la base común e inspecciona únicamente miembros nuevos o modificados.</summary>
    /// <param name="repositorio">Checkout y rama base declarados para este repositorio.</param>
    /// <param name="revision">Aceptaciones semánticas previamente registradas por miembro.</param>
    /// <param name="verificar">Exige aceptación semántica cuando es verdadero.</param>
    /// <param name="resultado">Acumula inventario, exclusiones y hallazgos de todos los repositorios.</param>
    private static void InspeccionarRepositorioAfectado(RepositorioRevision repositorio, RevisionSemantica? revision, bool verificar, ResultadoRevision resultado)
    {
        if (string.IsNullOrWhiteSpace(repositorio.Name) || string.IsNullOrWhiteSpace(repositorio.Root) || string.IsNullOrWhiteSpace(repositorio.BaseRef)
            || repositorio.BaseRef.StartsWith('-')) throw new InvalidOperationException("Repositorio, root y baseRef son obligatorios.");
        var raiz = Path.GetFullPath(repositorio.Root);
        var baseSha = ConsultarGitLocal(raiz, "merge-base", repositorio.BaseRef, "HEAD").Trim();
        var head = ConsultarGitLocal(raiz, "rev-parse", "HEAD").Trim();
        resultado.Repositories.Add(new { repositorio.Name, BaseSha = baseSha, Head = head });
        var rutas = (ConsultarGitLocal(raiz, "diff", "--name-only", "--no-renames", "-z", baseSha, "--", "*.cs")
            + ConsultarGitLocal(raiz, "ls-files", "--others", "--exclude-standard", "-z", "--", "*.cs"))
            .Split('\0', StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
        foreach (var ruta in rutas)
        {
            if (EsRutaExcluida(ruta)) { resultado.Exclusions.Add($"{repositorio.Name}:{ruta}: prueba/tooling/generado"); continue; }
            var archivo = Path.GetFullPath(Path.Combine(raiz, ruta));
            if (!archivo.StartsWith(raiz + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Ruta fuera del repositorio.");
            if (!File.Exists(archivo)) continue; // No hay miembro nuevo que documentar en un archivo eliminado.
            if ((File.GetAttributes(archivo) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidOperationException("No se analizan enlaces de fuentes fuera del checkout.");
            var actual = CSharpSyntaxTree.ParseText(File.ReadAllText(archivo), new CSharpParseOptions(LanguageVersion.Preview, DocumentationMode.Diagnose));
            if (actual.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error)
                || actual.GetRoot().DescendantTrivia().Any(t => t.IsKind(SyntaxKind.DisabledTextTrivia)))
            {
                resultado.Findings.Add($"PARSE_OR_CONDITIONAL: {repositorio.Name}:{ruta}: revisar errores sintácticos o variantes de preprocesador.");
                continue;
            }
            var existia = ConsultarGitLocal(raiz, "ls-tree", "--name-only", baseSha, "--", ruta).Trim().Length > 0;
            var anterior = existia ? ConsultarGitLocal(raiz, "show", $"{baseSha}:{ruta}") : "";
            var previos = InventariarMiembros(CSharpSyntaxTree.ParseText(anterior).GetRoot())
                .GroupBy(m => m.Firma).ToDictionary(g => g.Key, g => g.First().Texto);
            foreach (var miembro in InventariarMiembros(actual.GetRoot()))
            {
                if (previos.TryGetValue(miembro.Firma, out var texto) && texto == miembro.Texto) continue;
                var id = $"{repositorio.Name}:{ruta}:{miembro.Firma}";
                var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(miembro.Texto))).ToLowerInvariant();
                resultado.Members.Add(new { Id = id, SourceHash = hash, miembro.Nombre, Line = miembro.Nodo.GetLocation().GetLineSpan().StartLinePosition.Line + 1 });
                var aceptaciones = revision?.Members.Where(m => m.Id == id).ToList() ?? [];
                var aceptacion = aceptaciones.Count == 1 ? aceptaciones[0] : null;
                var excepcion = aceptacion?.NameException;
                var nombreJustificado = excepcion is not null && new[] { "framework", "dependency", "compatibility" }.Contains(excepcion.Kind)
                    && !string.IsNullOrWhiteSpace(excepcion.Reason) && aceptacion!.SourceHash == hash;
                ValidarDocumentacionMiembro(miembro, id, nombreJustificado, resultado.Findings);
                if (verificar && (aceptacion?.Status != "passed" || aceptacion.SourceHash != hash || string.IsNullOrWhiteSpace(aceptacion.Explanation)))
                    resultado.Findings.Add($"SEMANTIC_REVIEW: {id}: falta aceptación única, justificada y vigente para nombre, XML y comportamiento.");
            }
        }
    }

    /// <summary>Reconoce métodos, firmas de interfaz y constructores, sin incorporar cuerpos hijos al constructor primario.</summary>
    /// <param name="raiz">Árbol sintáctico completo de una versión del archivo.</param>
    /// <returns>Miembros independientes con identidad por tipo, nombre, aridad y tipos de parámetros.</returns>
    private static IEnumerable<MiembroCodigo> InventariarMiembros(SyntaxNode raiz)
    {
        foreach (var nodo in raiz.DescendantNodes().Where(n => n is MethodDeclarationSyntax or ConstructorDeclarationSyntax
                     || n is TypeDeclarationSyntax { ParameterList: not null }))
        {
            var parametros = nodo switch { MethodDeclarationSyntax m => m.ParameterList, ConstructorDeclarationSyntax c => c.ParameterList, TypeDeclarationSyntax t => t.ParameterList!, _ => throw new InvalidOperationException() };
            var nombre = nodo switch { MethodDeclarationSyntax m => m.Identifier.ValueText, ConstructorDeclarationSyntax c => c.Identifier.ValueText, TypeDeclarationSyntax t => t.Identifier.ValueText, _ => "" };
            var contexto = string.Join(".", nodo.Ancestors().Reverse().Select(n => n switch
            { BaseNamespaceDeclarationSyntax ns => ns.Name.ToString(), TypeDeclarationSyntax t => t.Identifier.ValueText + t.TypeParameterList, _ => "" }).Where(s => s.Length > 0));
            var sufijo = nodo is MethodDeclarationSyntax metodo ? $"{metodo.ExplicitInterfaceSpecifier}{nombre}`{metodo.TypeParameterList?.Parameters.Count ?? 0}"
                : nodo is TypeDeclarationSyntax primario ? $"{nombre}{primario.TypeParameterList}.primary" : nombre + ".ctor";
            if (nodo is MethodDeclarationSyntax parcial && parcial.Modifiers.Any(SyntaxKind.PartialKeyword))
                sufijo += parcial.Body is null && parcial.ExpressionBody is null ? ".declaration" : ".implementation";
            var firma = $"{contexto}.{sufijo}({string.Join(",", parametros.Parameters.Select(p => p.Modifiers.ToString() + ":" + p.Type?.WithoutTrivia().ToString()))})";
            // Usar solo cabecera y documentación del tipo para constructores primarios.
            var texto = (nodo is TypeDeclarationSyntax tipo ? tipo.WithMembers(default).ToFullString() : nodo.ToFullString()).Replace("\r\n", "\n").Trim();
            yield return new(nodo, nombre, firma, texto, parametros.Parameters);
        }
    }

    /// <summary>Comprueba la estructura del XML y las restricciones mecánicas del nombre; la intención la evalúa el revisor.</summary>
    /// <param name="miembro">Declaración C# afectada con sus parámetros reales.</param>
    /// <param name="id">Identidad usada en cada diagnóstico.</param>
    /// <param name="nombreJustificado">Permite conservar un nombre impuesto con evidencia vigente.</param>
    /// <param name="hallazgos">Colección de incumplimientos estructurales encontrados.</param>
    private static void ValidarDocumentacionMiembro(MiembroCodigo miembro, string id, bool nombreJustificado, List<string> hallazgos)
    {
        if (miembro.Nodo is MethodDeclarationSyntax metodo && !nombreJustificado)
        {
            var nombre = Regex.Replace(miembro.Nombre, "Async$", "");
            if (Regex.IsMatch(nombre, "^(Get|Set|Resolve|Build|Execute|Handle|Run|Process|Find|Fetch|Create|Update|Delete|Validate|Prepare|Send)(?=[A-Z]|$)")
                || Regex.IsMatch(nombre, "^(Consultar|Obtener|Resolver|Construir|Ejecutar|Procesar|Validar|Preparar|Registrar|Actualizar|Enviar|Terminar|Crear|Eliminar)$"))
                hallazgos.Add($"NAME_ACTION_OBJECT: {id}: usar verbo en español y objeto/finalidad o justificar nombre impuesto.");
            var asincrono = metodo.Modifiers.Any(SyntaxKind.AsyncKeyword)
                || Regex.IsMatch(metodo.ReturnType.ToString(), @"\b(ValueTask|Task|IAsyncEnumerable|IAsyncEnumerator)\b");
            if (asincrono != miembro.Nombre.EndsWith("Async", StringComparison.Ordinal))
                hallazgos.Add($"ASYNC_SUFFIX: {id}: alinear Async con la firma asíncrona.");
        }
        var documentos = miembro.Nodo.GetLeadingTrivia().Select(t => t.GetStructure()).OfType<DocumentationCommentTriviaSyntax>().ToArray();
        if (documentos.Length != 1) { hallazgos.Add($"XML_REQUIRED: {id}: documentar directamente encima del miembro."); return; }
        XElement xml;
        try
        {
            var textoXml = Regex.Replace(documentos[0].ToFullString(), @"(?m)^\s*/// ?", "");
            xml = XElement.Parse("<member>" + textoXml + "</member>");
        }
        catch (System.Xml.XmlException) { hallazgos.Add($"XML_INVALID: {id}: corregir XML malformado."); return; }
        var resumenes = xml.Elements("summary").ToArray();
        var resumen = ObtenerEtiquetaUnica(resumenes)?.Value.Trim() ?? "";
        if (resumenes.Length != 1 || EsTextoInsuficiente(resumen, miembro.Nombre)
            || Regex.IsMatch(resumen, @"^(Fecha\b.*|\d[\d\s./-]*|(?:Ing\.?|Autor)\s*:.*)$", RegexOptions.IgnoreCase | RegexOptions.Singleline))
            hallazgos.Add($"XML_SUMMARY: {id}: explicar propósito y comportamiento en español.");
        var parametros = xml.Elements("param").ToArray();
        var esperados = miembro.Parametros.Select(p => p.Identifier.ValueText).ToArray();
        if (parametros.Length != esperados.Length || esperados.Any(p => parametros.Count(e => (string?)e.Attribute("name") == p) != 1)
            || parametros.Any(p => EsTextoInsuficiente(p.Value, (string?)p.Attribute("name") ?? "")))
            hallazgos.Add($"XML_PARAMS: {id}: un param útil por parámetro real, sin duplicados ni nombres ajenos.");
        var requiereRetorno = miembro.Nodo is MethodDeclarationSyntax m && m.ReturnType is not PredefinedTypeSyntax { Keyword.RawKind: (int)SyntaxKind.VoidKeyword };
        var retornos = xml.Elements("returns").ToArray();
        if (requiereRetorno ? retornos.Length != 1 || EsTextoInsuficiente(retornos.FirstOrDefault()?.Value ?? "", "") : retornos.Length != 0)
            hallazgos.Add($"XML_RETURNS: {id}: documentar retorno útil solo cuando corresponde.");
        if (xml.Elements("exception").Any(e => string.IsNullOrWhiteSpace((string?)e.Attribute("cref")) || EsTextoInsuficiente(e.Value, "")))
            hallazgos.Add($"XML_EXCEPTION: {id}: describir cada excepción documentada.");
    }

    /// <summary>Detecta vacíos y marcadores evidentes sin pretender validar automáticamente el significado en español.</summary>
    /// <param name="texto">Contenido textual de la etiqueta XML.</param>
    /// <param name="identificador">Nombre que no debe repetirse como única explicación.</param>
    /// <returns>Verdadero para texto vacío, repetido o pendiente de completar.</returns>
    private static bool EsTextoInsuficiente(string texto, string identificador) => string.IsNullOrWhiteSpace(texto)
        || Regex.Replace(texto, @"[\s._]", "").Equals(Regex.Replace(identificador, @"[\s._]", ""), StringComparison.OrdinalIgnoreCase)
        || Regex.IsMatch(texto.Trim(), @"^(TODO|TBD|por definir|pendiente|\.\.\.)$", RegexOptions.IgnoreCase);

    /// <summary>Excluye rutas conocidas de pruebas, herramientas y generación; el reporte conserva la decisión.</summary>
    /// <param name="ruta">Ruta Git relativa al repositorio.</param>
    /// <returns>Verdadero cuando la ruta queda fuera del código productivo revisado por esta política.</returns>
    private static bool EsRutaExcluida(string ruta) => ruta.Split('/').Any(s => new[] { "tests", "test", "tools", "bin", "obj", "generated" }.Contains(s.ToLowerInvariant()) || s.EndsWith(".Tests", StringComparison.OrdinalIgnoreCase))
        || Regex.IsMatch(ruta, @"\.(g|generated|designer)\.cs$", RegexOptions.IgnoreCase);

    /// <summary>Ejecuta consultas Git locales con argumentos separados y falla si no puede inspeccionar el repositorio.</summary>
    /// <param name="raiz">Checkout que debe leerse sin modificar su estado.</param>
    /// <param name="argumentos">Argumentos Git separados, nunca concatenados como un comando de shell.</param>
    /// <returns>Salida íntegra para el análisis en memoria, sin imprimir código en consola.</returns>
    private static string ConsultarGitLocal(string raiz, params string[] argumentos)
    {
        var inicio = new ProcessStartInfo("git") { WorkingDirectory = raiz, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8 };
        inicio.ArgumentList.Add("-c"); inicio.ArgumentList.Add("core.quotepath=false");
        foreach (var argumento in argumentos) inicio.ArgumentList.Add(argumento);
        using var proceso = Process.Start(inicio) ?? throw new InvalidOperationException("No se pudo iniciar Git.");
        var salida = proceso.StandardOutput.ReadToEndAsync();
        var error = proceso.StandardError.ReadToEndAsync();
        if (!proceso.WaitForExit(30000)) { proceso.Kill(true); throw new InvalidOperationException("Consulta Git excedió el tiempo permitido."); }
        Task.WaitAll(salida, error);
        if (proceso.ExitCode != 0) throw new InvalidOperationException($"Consulta Git {argumentos[0]} falló; verificar checkout y baseRef.");
        return salida.Result;
    }

    /// <summary>Obtiene el elemento único sin lanzar una excepción cuando XML contiene etiquetas repetidas.</summary>
    /// <param name="elementos">Etiquetas que deben contar con una única declaración.</param>
    /// <returns>El elemento único o nulo cuando falta o está duplicado.</returns>
    private static XElement? ObtenerEtiquetaUnica(XElement[] elementos) => elementos.Length == 1 ? elementos[0] : null;
}

internal sealed record MiembroCodigo(SyntaxNode Nodo, string Nombre, string Firma, string Texto, SeparatedSyntaxList<ParameterSyntax> Parametros);
internal sealed class SolicitudRevision { public List<RepositorioRevision> Repositories { get; set; } = []; public RevisionSemantica? Review { get; set; } }
internal sealed class RepositorioRevision { public string Name { get; set; } = ""; public string Root { get; set; } = ""; public string BaseRef { get; set; } = ""; }
internal sealed class RevisionSemantica { public string ReviewedBy { get; set; } = ""; public string ReviewedAtUtc { get; set; } = ""; public List<AceptacionMiembro> Members { get; set; } = []; }
internal sealed class AceptacionMiembro { public string Id { get; set; } = ""; public string SourceHash { get; set; } = ""; public string Status { get; set; } = ""; public string Explanation { get; set; } = ""; public ExcepcionNombre? NameException { get; set; } }
internal sealed class ExcepcionNombre { public string Kind { get; set; } = ""; public string Reason { get; set; } = ""; }
internal sealed class ResultadoRevision { public string Status { get; set; } = ""; public List<object> Repositories { get; } = []; public List<object> Members { get; } = []; public List<string> Exclusions { get; } = []; public List<string> Findings { get; } = []; }
