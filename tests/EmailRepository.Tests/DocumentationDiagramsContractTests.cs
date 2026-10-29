using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Xunit;

namespace EmailRepository.Tests;

public sealed class DocumentationDiagramsContractTests
{
    private static readonly string[] RequiredDiagrams =
    [
        "Diagramas/01-Casos-De-Uso.md",
        "Diagramas/02-Secuencia.md",
        "Diagramas/03-Estados.md",
        "Diagramas/04-Clases.md"
    ];

    private static readonly IReadOnlyDictionary<string, string> Signatures = new Dictionary<string, string>
    {
        ["MiApp.Services.Service.Email.IServiceDespachoCorreo|SolicitarEnvioAsync"] =
            "Task<AppResponses<RespuestaEnvioCorreoDto>>(SolicitudEnvioCorreoDto,string,int,CancellationToken)",
        ["MiApp.Services.Service.Email.IServiceDespachoCorreo|ConsultarEstadosAsync"] =
            "Task<AppResponses<IReadOnlyList<RaEmailEstado>>>(string,string,CancellationToken)",
        ["MiApp.Services.Service.Email.ServicioDespachoCorreo|SolicitarEnvioAsync"] =
            "Task<AppResponses<RespuestaEnvioCorreoDto>>(SolicitudEnvioCorreoDto,string,int,CancellationToken)",
        ["MiApp.Services.Service.Email.ServicioDespachoCorreo|ConsultarEstadosAsync"] =
            "Task<AppResponses<IReadOnlyList<RaEmailEstado>>>(string,string,CancellationToken)",
        ["MiApp.Repository.Repositorio.Email.IRepositorioCorreo|RegistrarDespachoAtomicoAsync"] =
            "Task<AppResponses<int>>(RaEmailOutbox,RaEmailIdempotencia,RaEmailEstado,string,CancellationToken)",
        ["MiApp.Repository.Repositorio.Email.IRepositorioCorreo|ObtenerProcesoAsync"] =
            "Task<AppResponses<RaEmailProceso>>(string,string,CancellationToken)",
        ["MiApp.Repository.Repositorio.Email.IRepositorioCorreo|ObtenerProveedorAsync"] =
            "Task<AppResponses<RaEmailProveedor>>(string,string,CancellationToken)",
        ["MiApp.Repository.Repositorio.Email.IRepositorioCorreo|ObtenerTipoEnvioAsync"] =
            "Task<AppResponses<RaEmailTipoEnvio>>(string,string,CancellationToken)",
        ["MiApp.Repository.Repositorio.Email.IRepositorioCorreo|ObtenerEnvioPorIdempotenciaAsync"] =
            "Task<AppResponses<RaEmailOutbox>>(string,string,CancellationToken)",
        ["MiApp.Repository.Repositorio.Email.IRepositorioCorreo|ObtenerRemitentesEmpresaAsync"] =
            "Task<AppResponses<List<RaEmailConfiguracionEmpresa>>>(int,string,string,CancellationToken)",
        ["MiApp.Services.Service.Email.Queue.IServicioColaCorreo|PublicarAsync"] =
            "Task(EmailQueueMessageV1,CancellationToken)"
    };

    [Fact]
    public void Required_diagrams_exist_have_mermaid_and_resolve_code_references()
    {
        var root = FindRepositoryRoot();
        var docs = Path.Combine(root, "Docs", "Email", "Despacho", "Core", "SCRUM-242-servicio-despacho-correo");
        var errors = new List<string>();

        foreach (var relative in RequiredDiagrams)
        {
            var path = Path.Combine(docs, relative.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(path))
            {
                errors.Add($"{relative}: archivo requerido ausente");
                continue;
            }

            var text = File.ReadAllText(path);
            if (!text.Contains("```mermaid", StringComparison.Ordinal) || !text.Contains("```", StringComparison.Ordinal))
                errors.Add($"{relative}: bloque Mermaid ausente o sin cierre");
            if (text.Contains("```mermaid", StringComparison.Ordinal) && text.Split("```mermaid").Length - 1 != text.Split("```", StringSplitOptions.None).Length / 2)
                errors.Add($"{relative}: bloques Mermaid desbalanceados");

            foreach (Match match in Regex.Matches(text, "<!--\\s*code:\\s*repo=(?<repo>[^ ]+)\\s+type=(?<type>[^ ]+)(?:\\s+member=(?<member>[^ ]+))?\\s*-->"))
            {
                var typeName = match.Groups["type"].Value;
                var type = Resolve(typeName);
                if (type is null)
                {
                    errors.Add($"{relative}: tipo inexistente {typeName}");
                    continue;
                }

                if (!match.Groups["member"].Success) continue;
                var member = match.Groups["member"].Value;
                var key = $"{typeName}|{member}";
                var methods = type.GetMethods().Where(m => m.Name == member).ToArray();
                if (methods.Length == 0)
                {
                    errors.Add($"{relative}: miembro inexistente {typeName}.{member}");
                    continue;
                }

                if (!Signatures.TryGetValue(key, out var expected)) continue;
                if (!methods.Any(m => CanonicalSignature(m) == expected))
                    errors.Add($"{relative}: firma inconsistente {typeName}.{member}; esperada {expected}; encontradas {string.Join(" | ", methods.Select(CanonicalSignature))}");
            }
        }

        errors.AddRange(ValidateRenderedCalls(File.ReadAllText(Path.Combine(docs, "Diagramas", "02-Secuencia.md"))));
        var syntax = RunMermaid(root, docs);
        if (syntax.ExitCode != 0) errors.Add(syntax.Output);
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("syntax")]
    public void Mermaid_parser_rejects_missing_or_invalid_required_diagrams(string mutation)
    {
        var root = FindRepositoryRoot();
        var original = Path.Combine(root, "Docs", "Email", "Despacho", "Core", "SCRUM-242-servicio-despacho-correo");
        var fixture = Directory.CreateTempSubdirectory("scrum242-doc-contract-").FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(fixture, "Diagramas"));
            foreach (var relative in RequiredDiagrams)
                File.Copy(Path.Combine(original, relative), Path.Combine(fixture, relative));
            var target = Path.Combine(fixture, "Diagramas", "02-Secuencia.md");
            if (mutation == "missing") File.Delete(target);
            else File.WriteAllText(target, File.ReadAllText(target).Replace("sequenceDiagram", "sequenceDiagram\nthis is invalid syntax"));
            var result = RunMermaid(root, fixture);
            Assert.NotEqual(0, result.ExitCode);
            Assert.Contains("02-Secuencia.md", result.Output);
            Assert.Contains(mutation == "missing" ? "required diagram missing" : "invalid Mermaid syntax", result.Output);
        }
        finally { Directory.Delete(fixture, true); }
    }

    [Theory]
    [InlineData("parameter")]
    [InlineData("return")]
    [InlineData("owner")]
    public void Compiled_signatures_reject_changed_diagram_calls(string mutation)
    {
        var text = File.ReadAllText(Path.Combine(FindRepositoryRoot(), "Docs", "Email", "Despacho", "Core", "SCRUM-242-servicio-despacho-correo", "Diagramas", "02-Secuencia.md"));
        text = mutation switch
        {
            "parameter" => text.Replace("idEmpresa: int", "idEmpresa: string"),
            "return" => text.Replace("Task<AppResponses<RespuestaEnvioCorreoDto>>", "Task<string>"),
            _ => text.Replace("participant R as IRepositorioCorreo", "participant R as IServiceDespachoCorreo")
        };
        Assert.NotEmpty(ValidateRenderedCalls(text));
    }

    private static IEnumerable<string> ValidateRenderedCalls(string text)
    {
        // Structural compiler metadata determines ownership, overload, parameter names/types,
        // nullability, optional parameters and return. Text is read only from the diagram.
        var nullability = new NullabilityInfoContext();
        var bindings = new (string Actor, Type Owner, string[] Methods)[]
        {
            ("S", typeof(ServicioDespachoCorreo), ["SolicitarEnvioAsync"]),
            ("R", typeof(IRepositorioCorreo), ["ObtenerProcesoAsync", "ObtenerProveedorAsync", "ObtenerTipoEnvioAsync", "ObtenerRemitentesEmpresaAsync", "ObtenerEnvioPorIdempotenciaAsync", "RegistrarDespachoAtomicoAsync"]),
            ("F", typeof(IIdempotencyKeyFactory), ["Crear", "EsEquivalente"]),
            ("Q", typeof(IServicioColaCorreo), ["PublicarAsync"])
        };
        foreach (var binding in bindings)
        {
            if (!Regex.IsMatch(text, @"(?m)^\s*participant " + binding.Actor + " as " + binding.Owner.Name + @"\s*$"))
                yield return $"02-Secuencia.md: {binding.Actor}: propietario inconsistente; esperado {binding.Owner.FullName}";
            foreach (var name in binding.Methods)
            {
                var candidates = binding.Owner.GetMethods().Where(m => m.Name == name);
                var key = binding.Owner.FullName + "|" + name;
                if (Signatures.TryGetValue(key, out var canonical)) candidates = candidates.Where(m => CanonicalSignature(m) == canonical);
                var selected = candidates.ToArray();
                if (selected.Length != 1)
                {
                    yield return $"02-Secuencia.md: {binding.Owner.FullName}.{name}: no se identifica una sobrecarga unica";
                    continue;
                }
                var method = selected[0];
                var parameters = string.Join(", ", method.GetParameters().Select(p => p.Name + ": " + AnnotatedType(nullability.Create(p)) + (p.IsOptional ? " = default" : "")));
                var signature = method.Name + "(" + parameters + "): " + AnnotatedType(nullability.Create(method.ReturnParameter));
                if (!Regex.IsMatch(text, @"(?m)^\s*\w+->>" + binding.Actor + @":\s*" + Regex.Escape(signature) + @"\s*$"))
                    yield return $"02-Secuencia.md: {binding.Owner.FullName}.{name}: llamada/firma inconsistente; esperada {signature}";
            }
        }
    }

    private static string AnnotatedType(NullabilityInfo info)
    {
        var type = info.Type;
        string name;
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            return AnnotatedType(info.GenericTypeArguments[0]) + "?";
        if (type.IsGenericType)
            name = type.Name.Split('`')[0] + "<" + string.Join(", ", info.GenericTypeArguments.Select(AnnotatedType)) + ">";
        else name = TypeName(type);
        return name + (!type.IsValueType && info.ReadState == NullabilityState.Nullable ? "?" : "");
    }

    private static (int ExitCode, string Output) RunMermaid(string root, string docs)
    {
        var info = new ProcessStartInfo("node")
        {
            WorkingDirectory = root, UseShellExecute = false,
            RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true
        };
        info.ArgumentList.Add(Path.Combine(root, "Tools", "documentation-tests", "validate-scrum242-diagrams.mjs"));
        info.ArgumentList.Add(docs);
        using var process = Process.Start(info) ?? throw new InvalidOperationException("Cannot start Mermaid parser; run npm ci in Tools/documentation-tests.");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        if (!process.WaitForExit(60000))
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException("SCRUM-242 Mermaid parser exceeded 60 seconds.");
        }
        return (process.ExitCode, stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult());
    }

    private static string FindRepositoryRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null && !Directory.Exists(Path.Combine(current.FullName, "Docs"))) current = current.Parent;
        return current?.FullName ?? throw new DirectoryNotFoundException("No se encontro la raiz del repositorio");
    }

    private static Type? Resolve(string fullName)
    {
        // Referenciar las asambleas de dominio fuerza su carga para que la resolucion use metadatos compilados.
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Concat(new[] { typeof(IServiceDespachoCorreo).Assembly, typeof(IRepositorioCorreo).Assembly, typeof(EmailQueueMessageV1).Assembly })
            .Distinct();
        return assemblies.Select(a => a.GetType(fullName, false, false)).FirstOrDefault(t => t is not null);
    }

    private static string CanonicalSignature(MethodInfo method)
    {
        var parameters = string.Join(',', method.GetParameters().Select(p => TypeName(p.ParameterType)));
        return $"{TypeName(method.ReturnType)}({parameters})";
    }

    private static string TypeName(Type type)
    {
        if (type.IsByRef) type = type.GetElementType()!;
        if (!type.IsGenericType)
        {
            if (type == typeof(void)) return "void";
            if (type == typeof(string)) return "string";
            if (type == typeof(int)) return "int";
            if (type == typeof(long)) return "long";
            if (type == typeof(bool)) return "bool";
            if (type == typeof(DateTime)) return "DateTime";
            if (type == typeof(CancellationToken)) return "CancellationToken";
            return type == typeof(Task) ? "Task" : type.Name;
        }
        var name = type.Name[..type.Name.IndexOf('`')];
        return $"{name}<{string.Join(',', type.GetGenericArguments().Select(TypeName))}>";
    }
}
