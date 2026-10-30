using System.Reflection;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

return InspectorDocumentacion.EjecutarInventarioFuentes(args);

/// <summary>Obtiene símbolos reales desde fuentes explícitas para contrastar documentación sin ejecutar la aplicación.</summary>
internal static class InspectorDocumentacion
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true, WriteIndented = true };
    private static readonly SymbolDisplayFormat Presentacion = SymbolDisplayFormat.FullyQualifiedFormat.WithMiscellaneousOptions(
        SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier | SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);

    /// <summary>Emite un inventario candidato; exportar símbolos no significa aprobar documentación.</summary>
    /// <param name="argumentos">Ruta absoluta de la solicitud con repositorios, fuentes, contexto y referencias locales.</param>
    /// <returns>Cero para inventario obtenido; uno ante fuentes inválidas o símbolos no resueltos.</returns>
    public static int EjecutarInventarioFuentes(string[] argumentos)
    {
        try
        {
            if (argumentos.Length != 1) throw new InvalidOperationException("DOC_SOURCE_INPUT: indicar request.json.");
            var solicitud = JsonSerializer.Deserialize<Solicitud>(File.ReadAllText(argumentos[0]), Json) ?? throw new InvalidOperationException("DOC_SOURCE_INPUT: solicitud vacía.");
            if (solicitud.Repositories.Length == 0) throw new InvalidOperationException("DOC_SOURCE_INPUT: faltan repositorios.");
            var simbolos = solicitud.Repositories.SelectMany(InspeccionarRepositorio).OrderBy(s => s.Repo).ThenBy(s => s.File).ThenBy(s => s.Id).ToArray();
            if (simbolos.Select(s => s.Id).Distinct().Count() != simbolos.Length) throw new InvalidOperationException("DOC_SYMBOL_DUPLICATE: identidad duplicada; revisar declaraciones parciales y alcance.");
            Console.WriteLine(JsonSerializer.Serialize(new { status = "inventory", symbols = simbolos }, Json));
            return 0;
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            Console.WriteLine(JsonSerializer.Serialize(new { status = "failed", findings = new[] { error is InvalidOperationException ? error.Message : "DOC_SOURCE_INPUT: " + error.GetType().Name } }, Json));
            return 1;
        }
    }

    /// <summary>Construye un modelo semántico por repositorio y obtiene miembros del alcance, separados de las fuentes de contexto.</summary>
    /// <param name="repo">Rutas del repositorio y archivos locales ya seleccionados por el contrato de alcance.</param>
    /// <returns>Símbolos de tipos, métodos, funciones, constructores, propiedades y campos con sus firmas reales.</returns>
    private static IEnumerable<Simbolo> InspeccionarRepositorio(Repositorio repo)
    {
        if (repo.Sources.Length == 0) throw new InvalidOperationException($"DOC_SOURCE_EMPTY: {repo.Name}: no hay fuentes incluidas.");
        var opciones = new CSharpParseOptions(LanguageVersion.Preview, preprocessorSymbols: repo.Defines);
        var rutas = repo.Sources.Concat(repo.ContextSources).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var arboles = rutas.Select(r =>
        {
            var ruta = ResolverRutaRepositorio(repo.Root, r);
            var arbol = CSharpSyntaxTree.ParseText(File.ReadAllText(ruta), opciones, ruta);
            if (arbol.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error) || arbol.GetRoot().DescendantTrivia().Any(t => t.IsKind(SyntaxKind.DisabledTextTrivia)))
                throw new InvalidOperationException($"DOC_SOURCE_PARSE: {repo.Name}/{r}: sintaxis o variante de preprocesador sin revisar.");
            if (arbol.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>().Any(i => i.Expression is MemberAccessExpressionSyntax access &&
                new[] { "MapGet", "MapPost", "MapPut", "MapDelete", "MapPatch", "MapMethods", "MapGroup", "MapHealthChecks" }.Contains(access.Name.Identifier.ValueText)))
                throw new InvalidOperationException($"DOC_ENDPOINT_UNSUPPORTED: {repo.Name}/{r}: Minimal API requiere adaptador explícito; no se infieren endpoints incompletos.");
            return arbol;
        }).ToArray();
        var referencias = (((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Concat(repo.References.Select(r => ResolverRutaRepositorio(repo.Root, r)))).Distinct(StringComparer.OrdinalIgnoreCase).Select(p => MetadataReference.CreateFromFile(p)).ToArray();
        var usings = new[] { "System", "System.Collections.Generic", "System.Linq", "System.Threading", "System.Threading.Tasks" }.Concat(repo.GlobalUsings).Distinct();
        var contexto = CSharpSyntaxTree.ParseText(string.Join("\n", usings.Select(u => "global using " + u + ";")), opciones);
        var compilacion = CSharpCompilation.Create("RevisionDocumental_" + Guid.NewGuid().ToString("N"), arboles.Append(contexto), referencias,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        var resultado = new List<Simbolo>();
        var tiposInventariados = new HashSet<string>();
        foreach (var archivo in repo.Sources)
        {
            var arbol = arboles.Single(t => t.FilePath == ResolverRutaRepositorio(repo.Root, archivo));
            var modelo = compilacion.GetSemanticModel(arbol);
            foreach (var declaracion in arbol.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>()
                .GroupBy(d => NombreCompleto(modelo.GetDeclaredSymbol(d)!)).Select(g => g.First()))
            {
                var tipo = (INamedTypeSymbol?)modelo.GetDeclaredSymbol(declaracion) ?? throw new InvalidOperationException($"DOC_SYMBOL: {archivo}: tipo no resuelto.");
                var propietario = NombreCompleto(tipo);
                foreach (var parametroTipo in tipo.TypeParameters)
                    foreach (var restriccion in parametroTipo.ConstraintTypes) VerificarTipoResuelto(restriccion, archivo, propietario);
                foreach (var padre in tipo.Interfaces.Cast<ITypeSymbol>().Concat(tipo.BaseType is null ? [] : new[] { tipo.BaseType })) VerificarTipoResuelto(padre, archivo, propietario);
                var miembros = tipo.GetMembers().Where(s => !s.IsImplicitlyDeclared && s.Locations.Any(l => l.SourceTree == arbol)).ToArray();
                var dependencias = tipo.InstanceConstructors.SelectMany(c => c.Parameters).SelectMany(p => EnumerarTiposDependencia(p.Type)).Distinct().Order().ToArray();
                if (tiposInventariados.Add(propietario)) AgregarSimbolo(tipo, "type", propietario, "No aplica", "No aplica", tipo.Interfaces.Select(NombreCompleto).Order().ToArray(), dependencias);
                foreach (var miembro in miembros)
                {
                    if (miembro is IMethodSymbol metodo && metodo.MethodKind is MethodKind.Ordinary or MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.UserDefinedOperator or MethodKind.Conversion)
                    {
                        VerificarTipoResuelto(metodo.ReturnType, archivo, propietario + "." + metodo.Name);
                        foreach (var parametro in metodo.Parameters) VerificarTipoResuelto(parametro.Type, archivo, propietario + "." + metodo.Name);
                        foreach (var parametroTipo in metodo.TypeParameters)
                            foreach (var restriccion in parametroTipo.ConstraintTypes) VerificarTipoResuelto(restriccion, archivo, propietario + "." + metodo.Name);
                        AgregarSimbolo(metodo, metodo.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor ? "constructor" : "method", DescribirFirma(metodo), DescribirParametros(metodo), metodo.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor ? "No aplica" : NombreTipo(metodo.ReturnType));
                    }
                    else if (miembro is IPropertySymbol propiedad)
                    {
                        VerificarTipoResuelto(propiedad.Type, archivo, propietario + "." + propiedad.Name);
                        AgregarSimbolo(propiedad, "property", propiedad.Name + ": " + NombreTipo(propiedad.Type), "No aplica", NombreTipo(propiedad.Type));
                    }
                    else if (miembro is IFieldSymbol campo)
                    {
                        VerificarTipoResuelto(campo.Type, archivo, propietario + "." + campo.Name);
                        AgregarSimbolo(campo, "field", campo.Name + ": " + NombreTipo(campo.Type), "No aplica", NombreTipo(campo.Type));
                    }
                }
                foreach (var local in arbol.GetRoot().DescendantNodes().OfType<LocalFunctionStatementSyntax>())
                {
                    var funcion = (IMethodSymbol)modelo.GetDeclaredSymbol(local)!;
                    if (!SymbolEqualityComparer.Default.Equals(funcion.ContainingType, tipo)) continue;
                    VerificarTipoResuelto(funcion.ReturnType, archivo, propietario + "." + funcion.Name);
                    foreach (var parametro in funcion.Parameters) VerificarTipoResuelto(parametro.Type, archivo, propietario + "." + funcion.Name);
                    AgregarSimbolo(funcion, "function", funcion.ContainingSymbol.Name + "." + DescribirFirma(funcion), DescribirParametros(funcion), NombreTipo(funcion.ReturnType));
                }
                void AgregarSimbolo(ISymbol simbolo, string clase, string firma, string parametros, string retorno, string[]? interfaces = null, string[]? deps = null)
                {
                    var atributos = simbolo.GetAttributes();
                    foreach (var atributo in atributos)
                    {
                        if (atributo.AttributeClass is not null) VerificarTipoResuelto(atributo.AttributeClass, archivo, propietario + "." + simbolo.Name);
                        if (atributo.ConstructorArguments.Concat(atributo.NamedArguments.Select(a => a.Value)).Any(a => a.Kind == TypedConstantKind.Error))
                            throw new InvalidOperationException($"DOC_ATTRIBUTE: {archivo}: {propietario}.{simbolo.Name}: argumento de atributo sin resolución.");
                    }
                    var id = repo.Name + "|" + (clase == "function" ? propietario + "|" + simbolo.ContainingSymbol.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat) + "|" + firma
                        : simbolo.GetDocumentationCommentId() ?? propietario + "|" + simbolo.ContainingSymbol.ToDisplayString() + "|" + firma);
                    // Definición e implementación parcial conservan identidad independiente.
                    if (simbolo is IMethodSymbol parcial && (parcial.PartialDefinitionPart is not null || parcial.PartialImplementationPart is not null)) id += parcial.PartialDefinitionPart is null ? "|declaration" : "|implementation";
                    var endpoint = simbolo is IMethodSymbol m ? DescribirEndpoint(m) : "No aplica";
                    resultado.Add(new(id, repo.Name, archivo, propietario, clase, simbolo.Name, firma, parametros, retorno,
                        simbolo.DeclaredAccessibility.ToString(), simbolo is IPropertySymbol p && (p.IsRequired || atributos.Any(a => NombreCompleto(a.AttributeClass!) is "System.ComponentModel.DataAnnotations.RequiredAttribute" or "System.Text.Json.Serialization.JsonRequiredAttribute")),
                        atributos.FirstOrDefault(a => a.AttributeClass is not null && NombreCompleto(a.AttributeClass) == "System.Text.Json.Serialization.JsonPropertyNameAttribute")?.ConstructorArguments.FirstOrDefault().Value as string ?? "No aplica",
                        string.Join("; ", atributos.Select(a => a.ToString()).Order()), interfaces ?? [], deps ?? [], endpoint,
                        clase == "type" ? tipo.TypeKind.ToString() : "No aplica", clase == "type" && tipo.BaseType is not null ? NombreCompleto(tipo.BaseType) : "No aplica"));
                }
            }
        }
        return resultado;
    }

    /// <summary>Resuelve una ruta relativa sin permitir escapes ni enlaces de fuentes o referencias fuera del repositorio.</summary>
    /// <param name="raiz">Raíz absoluta del checkout revisado.</param>
    /// <param name="relativa">Archivo relativo que debe existir dentro del checkout.</param>
    /// <returns>Ruta absoluta verificada del archivo.</returns>
    private static string ResolverRutaRepositorio(string raiz, string relativa)
    {
        var baseRuta = Path.GetFullPath(raiz).TrimEnd(Path.DirectorySeparatorChar);
        var ruta = Path.GetFullPath(Path.Combine(baseRuta, relativa));
        if (Path.IsPathRooted(relativa) || !ruta.StartsWith(baseRuta + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || !File.Exists(ruta))
            throw new InvalidOperationException($"DOC_SOURCE_PATH: {relativa}: archivo inexistente o fuera del repositorio.");
        for (var actual = new FileInfo(ruta) as FileSystemInfo; actual is not null && actual.FullName != baseRuta; actual = Directory.GetParent(actual.FullName))
            if ((actual.Attributes & FileAttributes.ReparsePoint) != 0) throw new InvalidOperationException($"DOC_SOURCE_PATH: {relativa}: enlace no permitido.");
        return ruta;
    }

    /// <summary>Impide aceptar firmas inventadas o simplificadas cuando faltan referencias semánticas.</summary>
    /// <param name="tipo">Tipo del contrato, incluidos argumentos genéricos o elementos de arrays.</param>
    /// <param name="archivo">Archivo relativo que debe aparecer en el diagnóstico.</param>
    /// <param name="propietario">Tipo o miembro responsable del contrato.</param>
    private static void VerificarTipoResuelto(ITypeSymbol tipo, string archivo, string propietario)
    {
        if (tipo.TypeKind == TypeKind.Error) throw new InvalidOperationException($"DOC_UNRESOLVED_TYPE: {archivo}: {propietario}: {tipo}; declarar fuentes de contexto o referencias locales.");
        if (tipo is INamedTypeSymbol nombrado) foreach (var argumento in nombrado.TypeArguments) VerificarTipoResuelto(argumento, archivo, propietario);
        if (tipo is IArrayTypeSymbol array) VerificarTipoResuelto(array.ElementType, archivo, propietario);
        if (tipo is IPointerTypeSymbol pointer) VerificarTipoResuelto(pointer.PointedAtType, archivo, propietario);
        if (tipo is IFunctionPointerTypeSymbol functionPointer)
        {
            VerificarTipoResuelto(functionPointer.Signature.ReturnType, archivo, propietario);
            foreach (var parametro in functionPointer.Signature.Parameters) VerificarTipoResuelto(parametro.Type, archivo, propietario);
        }
    }

    /// <summary>Conserva identidad completa de tipos al comparar propietarios, interfaces y dependencias.</summary>
    /// <param name="simbolo">Símbolo declarado o referenciado por el código.</param>
    /// <returns>Nombre C# completo y estable del símbolo.</returns>
    private static string NombreCompleto(ISymbol simbolo) => simbolo.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat);

    /// <summary>Presenta un tipo con genéricos y nullabilidad para la documentación legible.</summary>
    /// <param name="tipo">Tipo resuelto por Roslyn.</param>
    /// <returns>Representación C# del tipo.</returns>
    private static string NombreTipo(ITypeSymbol tipo) => tipo.ToDisplayString(Presentacion).Replace("global::", "");

    /// <summary>Conserva dependencias del constructor, incluidos tipos contenidos en arrays y genéricos.</summary>
    /// <param name="tipo">Tipo de un parámetro de construcción declarado.</param>
    /// <returns>Tipos completos que respaldan relaciones estructurales de dependencia.</returns>
    private static IEnumerable<string> EnumerarTiposDependencia(ITypeSymbol tipo)
    {
        yield return NombreCompleto(tipo);
        if (tipo is IArrayTypeSymbol array)
            foreach (var item in EnumerarTiposDependencia(array.ElementType)) yield return item;
        if (tipo is INamedTypeSymbol named)
            foreach (var argument in named.TypeArguments)
                foreach (var item in EnumerarTiposDependencia(argument)) yield return item;
    }

    /// <summary>Describe parámetros reales, incluidos nombres, tipos, ref/out, opcionales y params.</summary>
    /// <param name="metodo">Método o función cuya firma se documenta.</param>
    /// <returns>Lista canónica de parámetros, o No aplica cuando no recibe argumentos.</returns>
    private static string DescribirParametros(IMethodSymbol metodo) => metodo.Parameters.Length == 0 ? "No aplica" : string.Join(", ", metodo.Parameters.Select(p =>
        (p.IsParams ? "params " : "") + (p.RefKind == RefKind.None ? "" : p.RefKind.ToString().ToLowerInvariant() + " ") + p.Name + ": " + NombreTipo(p.Type) +
        (p.IsOptional ? " = " + ((p.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() as ParameterSyntax)?.Default?.Value.NormalizeWhitespace().ToFullString() ?? "default") : "")));

    /// <summary>Forma la firma legible completa que debe utilizar cada llamada del diagrama.</summary>
    /// <param name="metodo">Símbolo del método o constructor concreto, sin confundir sobrecargas.</param>
    /// <returns>Nombre, aridad genérica, parámetros y retorno implementados.</returns>
    private static string DescribirFirma(IMethodSymbol metodo) => (metodo.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor ? ".ctor" : metodo.Name) +
        (metodo.TypeParameters.Length == 0 ? "" : "<" + string.Join(", ", metodo.TypeParameters.Select(p => p.Name)) + ">") +
        "(" + (metodo.Parameters.Length == 0 ? "" : DescribirParametros(metodo)) + "): " + (metodo.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor ? "No aplica" : NombreTipo(metodo.ReturnType));

    /// <summary>Obtiene verbos, rutas y autorización declarados en atributos; no infiere filtros globales ni reglas de negocio.</summary>
    /// <param name="metodo">Acción potencial de un controlador.</param>
    /// <returns>Frontera HTTP declarada o No aplica cuando no hay atributos HTTP.</returns>
    private static string DescribirEndpoint(IMethodSymbol metodo)
    {
        var atributos = metodo.GetAttributes();
        if (atributos.Any(a => a.AttributeClass?.Name == "AcceptVerbsAttribute"))
            throw new InvalidOperationException($"DOC_ENDPOINT_UNSUPPORTED: {metodo.ContainingType}.{metodo.Name}: AcceptVerbs requiere adaptador explícito.");
        var http = atributos.Where(a => a.AttributeClass?.Name is "HttpGetAttribute" or "HttpPostAttribute" or "HttpPutAttribute" or "HttpDeleteAttribute" or "HttpPatchAttribute" or "HttpHeadAttribute" or "HttpOptionsAttribute").ToArray();
        if (http.Length == 0) return "No aplica";
        var tipo = metodo.ContainingType;
        var cadena = new List<INamedTypeSymbol>();
        for (var actual = tipo; actual is not null; actual = actual.BaseType) cadena.Add(actual);
        var atributosTipo = cadena.SelectMany(t => t.GetAttributes()).ToArray();
        if (atributos.Concat(atributosTipo).Any(a => a.ConstructorArguments.Concat(a.NamedArguments.Select(n => n.Value)).Any(v => v.Kind == TypedConstantKind.Error)))
            throw new InvalidOperationException($"DOC_ENDPOINT_ATTRIBUTE: {tipo}.{metodo.Name}: plantilla/autorización sin resolución semántica.");
        var rutasTipo = cadena.Select(t => t.GetAttributes().Where(a => a.AttributeClass?.Name == "RouteAttribute").ToArray()).FirstOrDefault(a => a.Length > 0) ?? [];
        var rutasMetodo = atributos.Where(a => a.AttributeClass?.Name == "RouteAttribute").ToArray();
        if (rutasMetodo.Length > 0 && http.Any(a => a.ConstructorArguments.FirstOrDefault().Value is string))
            throw new InvalidOperationException($"DOC_ENDPOINT_UNSUPPORTED: {tipo}.{metodo.Name}: selectores Route y Http con plantilla simultánea requieren revisión explícita.");
        var controller = tipo.Name.EndsWith("Controller", StringComparison.Ordinal) ? tipo.Name[..^10] : tipo.Name;
        var autorizacion = atributos.Concat(atributosTipo).Any(a => a.AttributeClass?.Name == "AllowAnonymousAttribute") ? "AllowAnonymous" :
            string.Join("; ", atributos.Concat(atributosTipo).Where(a => a.AttributeClass?.Name == "AuthorizeAttribute").Select(a => a.ToString()).Order());
        if (autorizacion.Length == 0) autorizacion = "Sin atributo; revisar filtros globales";
        var bases = rutasTipo.Length == 0 ? new[] { "" } : rutasTipo.Select(a => a.ConstructorArguments.FirstOrDefault().Value as string ?? "").ToArray();
        return string.Join("; ", http.SelectMany(a => bases.SelectMany(baseRuta => (rutasMetodo.Length == 0 ? new[] { a.ConstructorArguments.FirstOrDefault().Value as string ?? "" }
            : rutasMetodo.Select(r => r.ConstructorArguments.FirstOrDefault().Value as string ?? "").ToArray()).Select(sufijo =>
        {
            var ruta = sufijo.StartsWith("~/") || sufijo.StartsWith('/') ? sufijo.TrimStart('~', '/') : baseRuta.Trim('/') + "/" + sufijo.Trim('/');
            ruta = "/" + ruta.Trim('/').Replace("[controller]", controller).Replace("[action]", metodo.Name);
            return a.AttributeClass!.Name[4..^9].ToUpperInvariant() + " " + ruta + " | Auth: " + autorizacion;
        }))).Distinct().Order());
    }
}

internal sealed record Solicitud(Repositorio[] Repositories);
internal sealed record Repositorio(string Name, string Root, string[] Sources, string[] ContextSources, string[] References, string[] GlobalUsings, string[] Defines);
internal sealed record Simbolo(string Id, string Repo, string File, string Type, string Kind, string Name, string Signature, string Parameters, string Return,
    string Access, bool Required, string JsonName, string Attributes, string[] Interfaces, string[] Dependencies, string Endpoint, string TypeKind, string BaseType);
