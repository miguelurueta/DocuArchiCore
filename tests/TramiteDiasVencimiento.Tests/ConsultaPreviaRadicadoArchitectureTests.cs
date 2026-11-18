using System.Reflection;
using DocuArchi.Api.Controllers.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.UI.MuiTable;
using MiApp.DTOs.DTOs.Utilidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ConsultaPreviaRadicadoArchitectureTests
{
    private static readonly IReadOnlyDictionary<string, Type> ExpectedControllerContracts =
        new Dictionary<string, Type>(StringComparer.Ordinal)
        {
            ["GetEstructuraAsync"] = typeof(ConsultaPreviaRadicadoEstructuraDto),
            ["QueryAsync"] = typeof(DynamicUiTableDto),
            ["GetDetalleAsync"] = typeof(ConsultaPreviaRadicadoDetalleDto),
            ["CopiarDatosAsync"] = typeof(ConsultaPreviaRadicadoCopiarDatosResponseDto),
            ["AnexarExpedienteAsync"] = typeof(ConsultaPreviaRadicadoAnexarExpedienteResponseDto),
            ["RelacionarAsync"] = typeof(ConsultaPreviaRadicadoRelacionResponseDto)
        };

    [Fact]
    public void Controller_ConsultaPrevia_CumpleContratoSeguridadYDelegacion()
    {
        var controllerType = typeof(ConsultaPreviaRadicadoController);

        Assert.NotNull(controllerType.GetCustomAttribute<ApiControllerAttribute>());
        Assert.NotNull(controllerType.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Contains(controllerType.GetCustomAttributes<RouteAttribute>(), attr =>
            string.Equals(attr.Template, "api/radicacion/consulta-previa", StringComparison.OrdinalIgnoreCase));

        var constructor = Assert.Single(controllerType.GetConstructors());
        Assert.DoesNotContain(constructor.GetParameters(), parameter =>
            parameter.ParameterType.Name.Contains("Repository", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(controllerType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic), field =>
            field.FieldType.Name.Contains("Repository", StringComparison.OrdinalIgnoreCase));

        foreach (var expected in ExpectedControllerContracts)
        {
            var method = controllerType.GetMethod(expected.Key);
            Assert.NotNull(method);
            AssertAppResponseActionResult(method!, expected.Value);

            var responseTypes = method!
                .GetCustomAttributes<ProducesResponseTypeAttribute>()
                .Select(attribute => attribute.StatusCode)
                .ToHashSet();

            Assert.Contains(StatusCodes.Status200OK, responseTypes);
            Assert.Contains(StatusCodes.Status400BadRequest, responseTypes);
            Assert.Contains(StatusCodes.Status500InternalServerError, responseTypes);
        }
    }

    [Fact]
    public void ProductCode_ConsultaPrevia_NoMigraArtefactosWebFormsLegacy()
    {
        var forbiddenTerms = new[]
        {
            "Panel_Val_Radicacion",
            "GridView_val_radicacion",
            "UpdatePanel",
            "__doPostBack",
            "FindControl",
            "HiddenField",
            "HtmlInputHidden",
            "Button_consulta_val_radicacion",
            "Button_Asignar_nuevo_radicado",
            "Button_Asignar_relacionado_expediente",
            "Button_Asignar_radicado_relacionado",
            "CheckBox_val_remplaza",
            "CheckBox_val_agrega",
            "prevent(event,this)",
            "prevent_scrol(event,this)",
            "retorna_check_radicados_gred"
        };

        var productFiles = EnumerateConsultaPreviaProductFiles();
        Assert.NotEmpty(productFiles);

        var violations = new List<string>();
        foreach (var file in productFiles)
        {
            var text = File.ReadAllText(file);
            foreach (var term in forbiddenTerms)
            {
                if (text.Contains(term, StringComparison.OrdinalIgnoreCase))
                {
                    violations.Add($"{Path.GetRelativePath(WorkspaceRoot(), file)} contiene {term}");
                }
            }
        }

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void Services_ConsultaPrevia_MantieneSubestructuraSinCsEnRaiz()
    {
        var root = Path.Combine(WorkspaceParent(), "MiApp.Services", "Service", "Radicacion", "ConsultaPrevia");
        var filesInRoot = Directory.GetFiles(root, "*.cs", SearchOption.TopDirectoryOnly);

        Assert.Empty(filesInRoot);

        foreach (var expectedFolder in new[] { "Core", "Estructura", "Query", "Detalle", "Acciones", "Errors" })
        {
            Assert.True(Directory.Exists(Path.Combine(root, expectedFolder)), $"Falta subcarpeta {expectedFolder}");
        }
    }

    [Fact]
    public void Repositories_ConsultaPrevia_UsanDapperCrudEngineQueryOptionsYTransaccionesControladas()
    {
        var queryRepository = ReadSatellite(
            "MiApp.Repository",
            "Repositorio",
            "Radicador",
            "ConsultaPrevia",
            "Query",
            "ConsultaPreviaRadicadoRepository.cs");
        var estructuraRepository = ReadSatellite(
            "MiApp.Repository",
            "Repositorio",
            "Radicador",
            "ConsultaPrevia",
            "Estructura",
            "ConsultaPreviaRadicadoEstructuraRepository.cs");
        var actionRepository = ReadSatellite(
            "MiApp.Repository",
            "Repositorio",
            "Radicador",
            "ConsultaPrevia",
            "Acciones",
            "ConsultaPreviaRadicadoActionRepository.cs");
        // La clase parcial conserva lecturas y propiedad transaccional en archivos separados.
        actionRepository += ReadSatellite(
            "MiApp.Repository", "Repositorio", "Radicador", "ConsultaPrevia", "Acciones",
            "ConsultaPreviaRadicadoActionRepository.Lecturas.cs");
        actionRepository += ReadSatellite(
            "MiApp.Repository", "Repositorio", "Radicador", "ConsultaPrevia", "Acciones",
            "ConsultaPreviaRadicadoActionRepository.Transacciones.cs");

        Assert.Contains("IDapperCrudEngine", queryRepository, StringComparison.Ordinal);
        Assert.Contains("new QueryOptions", queryRepository, StringComparison.Ordinal);
        Assert.Contains("RawParameters", queryRepository, StringComparison.Ordinal);
        // La fábrica conserva composición de transición; las lecturas de documentos siguen en el motor.
        Assert.Contains("ValidarColumnasConsultaPreviaAsync", queryRepository, StringComparison.Ordinal);
        Assert.DoesNotContain("GetOpenConnectionAsync", queryRepository, StringComparison.Ordinal);
        Assert.DoesNotContain("BeginTransaction", queryRepository, StringComparison.Ordinal);
        Assert.DoesNotContain("ExecuteAsync", queryRepository, StringComparison.Ordinal);

        Assert.Contains("IDapperCrudEngine", estructuraRepository, StringComparison.Ordinal);
        Assert.Contains("new QueryOptions", estructuraRepository, StringComparison.Ordinal);
        Assert.Contains("Filters = new Dictionary<string, object>", estructuraRepository, StringComparison.Ordinal);

        Assert.Contains("IDapperCrudEngine", actionRepository, StringComparison.Ordinal);
        Assert.Contains("new QueryOptions", actionRepository, StringComparison.Ordinal);
        Assert.Contains("IDbConnectionFactory", actionRepository, StringComparison.Ordinal);
        Assert.Contains("BeginTransaction", actionRepository, StringComparison.Ordinal);
        Assert.Contains("transaccion.Commit()", actionRepository, StringComparison.Ordinal);
        Assert.Contains("transaccion.Rollback()", actionRepository, StringComparison.Ordinal);
        Assert.Contains("IsolationLevel.Serializable", actionRepository, StringComparison.Ordinal);
        Assert.Contains("ra_relacion_radicados_respuestas", actionRepository, StringComparison.Ordinal);
        Assert.Contains("ra_entr_relacion_radicados", actionRepository, StringComparison.Ordinal);

        Assert.DoesNotContain("TableName = request", queryRepository + estructuraRepository + actionRepository, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("TableName = query", queryRepository + estructuraRepository + actionRepository, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ErrorCatalog_ConsultaPrevia_TieneCodigosUnicosYDescriptoresCompletos()
    {
        var allProperty = typeof(MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors.ConsultaPreviaRadicadoErrorCatalog)
            .GetProperty("All", BindingFlags.Public | BindingFlags.Static);

        Assert.NotNull(allProperty);
        var descriptors = Assert.IsAssignableFrom<IEnumerable<MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors.ConsultaPreviaRadicadoErrorDescriptor>>(
            allProperty!.GetValue(null));

        var list = descriptors.ToArray();
        Assert.NotEmpty(list);
        Assert.Equal(list.Length, list.Select(item => item.Code).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(list, descriptor =>
        {
            Assert.False(string.IsNullOrWhiteSpace(descriptor.Code));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.Type));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.UserMessage));
            Assert.InRange(descriptor.HttpStatus, 400, 599);
            Assert.False(string.IsNullOrWhiteSpace(descriptor.MetaStatus));
        });
    }

    private static void AssertAppResponseActionResult(MethodInfo method, Type dataType)
    {
        Assert.True(method.ReturnType.IsGenericType);
        Assert.Equal(typeof(Task<>), method.ReturnType.GetGenericTypeDefinition());

        var actionResultType = method.ReturnType.GetGenericArguments()[0];
        Assert.True(actionResultType.IsGenericType);
        Assert.Equal(typeof(ActionResult<>), actionResultType.GetGenericTypeDefinition());

        var appResponseType = actionResultType.GetGenericArguments()[0];
        Assert.True(appResponseType.IsGenericType);
        Assert.Equal(typeof(AppResponses<>), appResponseType.GetGenericTypeDefinition());
        Assert.Equal(dataType, appResponseType.GetGenericArguments()[0]);
    }

    private static IReadOnlyList<string> EnumerateConsultaPreviaProductFiles()
    {
        var roots = new[]
        {
            Path.Combine(WorkspaceParent(), "DocuArchi.Api", "Controllers", "Radicacion", "ConsultaPrevia"),
            Path.Combine(WorkspaceParent(), "MiApp.DTOs", "DTOs", "Radicacion", "ConsultaPrevia"),
            Path.Combine(WorkspaceParent(), "MiApp.Models", "Models", "Radicacion", "ConsultaPrevia"),
            Path.Combine(WorkspaceParent(), "MiApp.Services", "Service", "Radicacion", "ConsultaPrevia"),
            Path.Combine(WorkspaceParent(), "MiApp.Repository", "Repositorio", "Radicador", "ConsultaPrevia")
        };

        return roots
            .Where(Directory.Exists)
            .SelectMany(root => Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            .ToArray();
    }

    private static string ReadSatellite(string repo, params string[] segments)
    {
        return File.ReadAllText(Path.Combine([WorkspaceParent(), repo, .. segments]));
    }

    private static string WorkspaceParent()
    {
        var satelliteRoot = Environment.GetEnvironmentVariable("DOCUARCHI_TEST_SATELLITE_ROOT");
        if (!string.IsNullOrWhiteSpace(satelliteRoot))
        {
            var resolved = Path.GetFullPath(satelliteRoot);
            Assert.True(File.Exists(Path.Combine(resolved, "MiApp.Repository", "MiApp.Repository.csproj")));
            return resolved;
        }
        return Directory.GetParent(WorkspaceRoot())!.FullName;
    }

    private static string WorkspaceRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "DocuArchiCore.sln")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("No fue posible ubicar DocuArchiCore.sln.");
    }
}
