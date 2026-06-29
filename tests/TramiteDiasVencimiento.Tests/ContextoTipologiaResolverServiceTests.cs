using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ContextoTipologiaResolverServiceTests
{
    [Fact]
    public async Task ResolverAsync_WorkflowSinIdTipoTramite_ResuelveDesdeTablaDinamica()
    {
        var repository = new Mock<IContextoTipologiaResolverRepository>();
        repository.Setup(r => r.SolicitaNombreCampoTramiteRutaAsync(7, "WF", "req-1"))
            .ReturnsAsync("TRAMITE");
        repository.Setup(r => r.SolicitaNombreRutaWorkflowAsync(7, "WF", "req-1"))
            .ReturnsAsync("PQRS");
        repository.Setup(r => r.SolicitaNombreTramiteWorkflowAsync(123, "PQRS", "TRAMITE", "WF", "req-1"))
            .ReturnsAsync("Solicitud externa");
        repository.Setup(r => r.SolicitaIdTipoTramitePorDescripcionAsync("Solicitud externa", "DA", "req-1"))
            .ReturnsAsync(55);

        var service = BuildService(repository.Object);

        var result = await service.ResolverAsync(
            new SolicitaListaTipologiasDocumentalesRequest
            {
                Contexto = "WORKFLOW",
                IdTareaWf = 123,
                IdRutaWf = 7
            },
            "WORKFLOW",
            "DA",
            "WF",
            "req-1");

        Assert.True(result.Resuelto);
        Assert.Equal("WORKFLOW", result.ContextoFinal);
        Assert.Equal(55, result.IdTipoTramite);
        Assert.Equal("workflow-dat-adic-tar", result.FuenteResolucion);
    }

    [Fact]
    public async Task ResolverAsync_WorkflowConNombreRutaLegacy_NoConsultaNombreRuta()
    {
        var repository = new Mock<IContextoTipologiaResolverRepository>();
        repository.Setup(r => r.SolicitaNombreCampoTramiteRutaAsync(7, "WF", "req-1"))
            .ReturnsAsync("TRAMITE");
        repository.Setup(r => r.SolicitaNombreTramiteWorkflowAsync(123, "PQRS", "TRAMITE", "WF", "req-1"))
            .ReturnsAsync("Solicitud externa");
        repository.Setup(r => r.SolicitaIdTipoTramitePorDescripcionAsync("Solicitud externa", "DA", "req-1"))
            .ReturnsAsync(55);

        var service = BuildService(repository.Object);

        var result = await service.ResolverAsync(
            new SolicitaListaTipologiasDocumentalesRequest
            {
                Contexto = "WORKFLOW",
                IdTareaWf = 123,
                IdRutaWf = 7,
                NombreRutaWorkflow = "PQRS"
            },
            "WORKFLOW",
            "DA",
            "WF",
            "req-1");

        Assert.True(result.Resuelto);
        repository.Verify(r => r.SolicitaNombreRutaWorkflowAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ResolverAsync_WorkflowDescripcionNoResuelve_IntentaTramiteExterno()
    {
        var repository = new Mock<IContextoTipologiaResolverRepository>();
        repository.Setup(r => r.SolicitaNombreCampoTramiteRutaAsync(7, "WF", "req-1"))
            .ReturnsAsync("TRAMITE");
        repository.Setup(r => r.SolicitaNombreRutaWorkflowAsync(7, "WF", "req-1"))
            .ReturnsAsync("PQRS");
        repository.Setup(r => r.SolicitaNombreTramiteWorkflowAsync(123, "PQRS", "TRAMITE", "WF", "req-1"))
            .ReturnsAsync("Solicitud externa");
        repository.Setup(r => r.SolicitaIdTipoTramitePorDescripcionAsync("Solicitud externa", "DA", "req-1"))
            .ReturnsAsync((long?)null);
        repository.Setup(r => r.SolicitaIdTipoTramiteExternoPorNombreAsync("Solicitud externa", "DA", "req-1"))
            .ReturnsAsync(77);

        var service = BuildService(repository.Object);

        var result = await service.ResolverAsync(
            new SolicitaListaTipologiasDocumentalesRequest
            {
                Contexto = "WORKFLOW",
                IdTareaWf = 123,
                IdRutaWf = 7
            },
            "WORKFLOW",
            "DA",
            "WF",
            "req-1");

        Assert.True(result.Resuelto);
        Assert.Equal(77, result.IdTipoTramite);
        Assert.Equal("workflow-external-tramite", result.FuenteResolucion);
    }

    [Fact]
    public async Task ResolverAsync_RadicadoExterno_ResuelveProduccion()
    {
        var repository = new Mock<IContextoTipologiaResolverRepository>();
        repository.Setup(r => r.SolicitaIdExpedientePorRadicadoExternoAsync("EXT-1", "DA", "req-1"))
            .ReturnsAsync(900);

        var service = BuildService(repository.Object);

        var result = await service.ResolverAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "RADICACION", RadicadoExterno = "EXT-1" },
            "RADICACION",
            "DA",
            "WF",
            "req-1");

        Assert.True(result.Resuelto);
        Assert.Equal("PRODUCCION", result.ContextoFinal);
        Assert.Equal(900, result.IdExpediente);
        Assert.Equal("radicado-externo-expediente", result.FuenteResolucion);
    }

    [Fact]
    public async Task ResolverAsync_SiiCache_ResuelveProduccion()
    {
        var repository = new Mock<IContextoTipologiaResolverRepository>();
        repository.Setup(r => r.SolicitaIdExpedienteSiiAsync("MAT-1", "GAB", "DA", "req-1"))
            .ReturnsAsync(901);

        var service = BuildService(repository.Object);

        var result = await service.ResolverAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "RADICACION", Matricula = "MAT-1", NombreGabinete = "GAB" },
            "RADICACION",
            "DA",
            "WF",
            "req-1");

        Assert.True(result.Resuelto);
        Assert.Equal("PRODUCCION", result.ContextoFinal);
        Assert.Equal(901, result.IdExpediente);
        Assert.Equal("sii-cache-expediente", result.FuenteResolucion);
    }

    [Theory]
    [InlineData("Ruta 1")]
    [InlineData("Ruta;DROP")]
    [InlineData("Ruta'")]
    [InlineData("Ruta-1")]
    [InlineData("Ruta/1")]
    [InlineData("Ruta.1")]
    [InlineData("Ruta--comment")]
    [InlineData("Ruta/*comment*/")]
    public void DynamicTableQueryOptions_RechazaIdentificadoresInvalidos(string value)
    {
        Assert.Throws<ArgumentException>(() => DynamicTableQueryOptions.ValidateIdentifier(value, "value"));
    }

    [Fact]
    public void DynamicTableQueryOptions_ConstruyeTablaWorkflowValidada()
    {
        var options = DynamicTableQueryOptions.ForWorkflowRoute(
            "PQRS",
            "DA",
            "TRAMITE AS NombreTramite",
            new Dictionary<string, object> { ["INICIO_TAREAS_WORKFLOW_ID_TAREA"] = 123L });

        Assert.Equal("dat_adic_tarPQRS", options.TableName);
        Assert.Equal("DA", options.DefaultAlias);
        Assert.Equal(123L, options.Filters["INICIO_TAREAS_WORKFLOW_ID_TAREA"]);
    }

    private static ContextoTipologiaResolverService BuildService(IContextoTipologiaResolverRepository repository)
    {
        return new ContextoTipologiaResolverService(
            repository,
            Mock.Of<ILogger<ContextoTipologiaResolverService>>());
    }
}
