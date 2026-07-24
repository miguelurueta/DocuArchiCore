using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaUbicacionDebtGuardTests
{
    private static readonly string[] ForbiddenLegacyTerms =
    [
        "FindControl",
        "UpdatePanel",
        "Hidden",
        "HiddenField",
        "HtmlInputHidden",
        "DropDownList",
        "Buttonllenardepartamento",
        "Buttonllenarciudad",
        "drowlist",
        "drowlis",
        "llenardepartamento",
        "llenarciudad",
        "seleccionmuicipio"
    ];

    [Fact]
    public void CodigoProductivoUbicacion_NoIntroduceControlesWebFormsNiDrowlist()
    {
        var root = LocateRepositoryGroupRoot();
        var files = new[]
        {
            Path.Combine(root, "DocuArchi.Api", "Controllers", "Radicacion", "PlantillaRadicado", "TercerosPlantillaValidacionController.cs"),
            Path.Combine(root, "MiApp.DTOs", "DTOs", "Radicacion", "PlantillaValidacion", "PlantillaValidacionDtos.cs"),
            Path.Combine(root, "MiApp.Services", "Service", "Radicacion", "PlantillaValidacion", "TercerosPlantillaUbicacionService.cs"),
            Path.Combine(root, "MiApp.Repository", "Repositorio", "Radicador", "PlantillaValidacion", "TercerosPlantillaUbicacionRepository.cs"),
            Path.Combine(root, "DocuArchi.Api", "Infrastructure", "DependencyInjection", "TercerosPlantillaValidacionServiceCollectionExtensions.cs")
        };

        foreach (var file in files)
        {
            Assert.True(File.Exists(file), $"No existe el archivo productivo esperado: {file}");
            var text = File.ReadAllText(file);

            foreach (var term in ForbiddenLegacyTerms)
            {
                Assert.DoesNotContain(term, text, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    [Fact]
    public void CodigoProductivoUbicacion_SoloPermiteDepartementoComoCompatibilidadDocumentada()
    {
        var root = LocateRepositoryGroupRoot();
        var serviceFile = Path.Combine(root, "MiApp.Services", "Service", "Radicacion", "PlantillaValidacion", "TercerosPlantillaUbicacionService.cs");
        var dtoFile = Path.Combine(root, "MiApp.DTOs", "DTOs", "Radicacion", "PlantillaValidacion", "PlantillaValidacionDtos.cs");

        var serviceText = File.ReadAllText(serviceFile);
        var dtoText = File.ReadAllText(dtoFile);

        Assert.DoesNotContain("class Departemento", serviceText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ObtenerDepartemento", serviceText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ResolverDepartemento", serviceText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("TerceroDepartemento", serviceText, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("departemento", serviceText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Departemento", dtoText, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Program_NoRegistraDependenciasIndividualesDelModuloTerceros()
    {
        var root = LocateRepositoryGroupRoot();
        var programFile = Path.Combine(root, "DocuArchi.Api", "Program.cs");
        var text = File.ReadAllText(programFile);

        Assert.Contains("AddTercerosPlantillaValidacion", text, StringComparison.Ordinal);
        Assert.DoesNotContain("AddScoped<ITercerosPlantillaUbicacionService", text, StringComparison.Ordinal);
        Assert.DoesNotContain("AddScoped<ITercerosPlantillaUbicacionRepository", text, StringComparison.Ordinal);
    }

    private static string LocateRepositoryGroupRoot()
    {
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "DocuArchiCore.sln")))
            {
                return current.Parent?.FullName ?? current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("No se encontro DocuArchiCore.sln para ubicar repos satelite.");
    }
}
