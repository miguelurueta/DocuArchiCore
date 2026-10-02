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

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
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
