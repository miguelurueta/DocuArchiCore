using MiApp.DTOs.DTOs.Common;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ServiceSolicitaListaTipologiasDocumentalesTests
{
    [Theory]
    [InlineData("TRD_SERIE", "idSerie")]
    [InlineData("TRD_SUBSERIE", "idSubSerie")]
    [InlineData("MIGRACION", "idSerie|idSubSerie")]
    public async Task SolicitaListaTipologiasDocumentalesAsync_ValidaParametrosPorContexto(string contexto, string field)
    {
        var service = BuildService(Mock.Of<ISolicitaListaTipologiasDocumentalesRepository>());

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = contexto },
            "DA",
            "req-1");

        Assert.False(result.success);
        Assert.Equal("error", result.meta?.Status);
        Assert.Contains(result.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>(), e => e.Field == field);
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesAsync_RadicacionSinResolucion_RetornaContextNotResolved()
    {
        var resolver = new Mock<IContextoTipologiaResolverService>();
        resolver.Setup(r => r.ResolverAsync(
                It.IsAny<SolicitaListaTipologiasDocumentalesRequest>(),
                "RADICACION",
                "DA",
                "DA",
                "req-1",
                null))
            .ReturnsAsync(ContextoTipologiaResuelto.NoResuelto("RADICACION"));

        var service = BuildService(Mock.Of<ISolicitaListaTipologiasDocumentalesRepository>(), resolver.Object);

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "RADICACION" },
            "DA",
            "req-1");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>(), e => e.Code == TipologiasDocumentalesErrorCatalog.ContextNotResolved);
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesAsync_WorkflowRutaMismatch_PropagaErrorEspecifico()
    {
        var resolver = new Mock<IContextoTipologiaResolverService>();
        resolver.Setup(r => r.ResolverAsync(
                It.IsAny<SolicitaListaTipologiasDocumentalesRequest>(),
                "WORKFLOW",
                "DA",
                "DA",
                "req-1",
                null))
            .ReturnsAsync(ContextoTipologiaResuelto.NoResuelto(
                "WORKFLOW",
                TipologiasDocumentalesErrorCatalog.WorkflowRouteMismatch,
                "idRutaWf"));

        var service = BuildService(Mock.Of<ISolicitaListaTipologiasDocumentalesRepository>(), resolver.Object);

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest
            {
                Contexto = "WORKFLOW",
                IdTareaWf = 123,
                IdRutaWf = 99
            },
            "DA",
            "req-1");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>(), e =>
            e.Code == TipologiasDocumentalesErrorCatalog.WorkflowRouteMismatch && e.Field == "idRutaWf");
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesAsync_IdTipoTramiteCero_RetornaParametroInvalido()
    {
        var service = BuildService(Mock.Of<ISolicitaListaTipologiasDocumentalesRepository>());

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "RADICACION", IdTipoTramite = 0 },
            "DA",
            "req-1");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>(), e => e.Field == "idTipoTramite");
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesAsync_ContextoInvalido_RetornaError()
    {
        var service = BuildService(Mock.Of<ISolicitaListaTipologiasDocumentalesRepository>());

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "radicacion-tramite", IdTipoTramite = 1 },
            "DA",
            "req-1");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>(), e => e.Code == TipologiasDocumentalesErrorCatalog.ContextInvalid);
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesAsync_IdTipoTramiteDirecto_ConservaCompatibilidadRadicacion()
    {
        var repository = new Mock<ISolicitaListaTipologiasDocumentalesRepository>();
        repository.Setup(r => r.SolicitaPorRadicacionTramiteAsync(4, true, "DA", "req-1"))
            .ReturnsAsync([new ResponseDropdownDto { Id = 101, Descripcion = "Solicitud" }]);

        var service = BuildService(repository.Object);

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest
            {
                Contexto = "RADICACION",
                IdTipoTramite = 4,
                TipoPlantillaTramite = "RADICACION ENTRANTE"
            },
            "DA",
            "req-1");

        Assert.True(result.success);
        Assert.Single(result.data);
        Assert.Equal(101, result.data[0].Id);
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesAsync_DeduplicaOrdenaYConservaIdCanonico()
    {
        var repository = new Mock<ISolicitaListaTipologiasDocumentalesRepository>();
        repository.Setup(r => r.SolicitaPorSerieAsync(10, "DA", "req-1"))
            .ReturnsAsync(
            [
                new ResponseDropdownDto { Id = 20, Descripcion = "Zeta" },
                new ResponseDropdownDto { Id = 10, Descripcion = "Acta" },
                new ResponseDropdownDto { Id = 10, Descripcion = "Acta duplicada" }
            ]);

        var service = BuildService(repository.Object);

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "TRD_SERIE", IdSerie = 10 },
            "DA",
            "req-1");

        Assert.True(result.success);
        Assert.Equal("YES", result.message);
        Assert.Equal("success", result.meta?.Status);
        Assert.Equal([10L, 20L], result.data.Select(x => x.Id).ToArray());
        Assert.DoesNotContain(result.data, item => item.Id <= 0);
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesAsync_SinDatos_RetornaEmpty()
    {
        var repository = new Mock<ISolicitaListaTipologiasDocumentalesRepository>();
        repository.Setup(r => r.SolicitaPorSubSerieAsync(30, "DA", "req-1"))
            .ReturnsAsync([]);

        var service = BuildService(repository.Object);

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "TRD_SUBSERIE", IdSubSerie = 30 },
            "DA",
            "req-1");

        Assert.True(result.success);
        Assert.Empty(result.data);
        Assert.Equal("Sin resultados", result.message);
        Assert.Equal("empty", result.meta?.Status);
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesAsync_RepositoryThrow_RetornaErrorSanitizado()
    {
        var repository = new Mock<ISolicitaListaTipologiasDocumentalesRepository>();
        repository.Setup(r => r.SolicitaPorSerieAsync(10, "DA", "req-1"))
            .ThrowsAsync(new InvalidOperationException("SELECT * FROM secreto"));

        var service = BuildService(repository.Object);

        var result = await service.SolicitaListaTipologiasDocumentalesAsync(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "TRD_SERIE", IdSerie = 10 },
            "DA",
            "req-1");

        Assert.False(result.success);
        Assert.Equal("error", result.meta?.Status);
        Assert.DoesNotContain("SELECT", result.message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesV2Async_ConsolidaPoliticaObligatorioYUnico()
    {
        var repository = new Mock<ISolicitaListaTipologiasDocumentalesRepository>();
        repository.Setup(r => r.SolicitaDetallePorTramiteAsync(4, true, "DA", "req-1"))
            .ReturnsAsync([
                new TipologiaDocumentalDto { Id = 101, Descripcion = "Identidad", Obligatorio = true },
                new TipologiaDocumentalDto { Id = 101, Descripcion = "Identidad", Unico = true }
            ]);
        repository.Setup(r => r.SolicitaPoliticaGlobalAsync(4, true, "DA", "req-1")).ReturnsAsync(true);
        var service = BuildService(repository.Object);

        var result = await service.SolicitaListaTipologiasDocumentalesV2Async(
            new SolicitaListaTipologiasDocumentalesRequest
            {
                Contexto = "RADICACION", IdTipoTramite = 4, TipoPlantillaTramite = "RADICACION ENTRANTE", VersionContrato = 2
            }, "DA", "req-1");

        Assert.True(result.success);
        Assert.True(result.data.RequiereTipologia);
        Assert.Equal("RA_DIG_CONFIG_DIGITALIZACION", result.data.FuenteConfiguracion);
        var item = Assert.Single(result.data.Tipologias);
        Assert.True(item.Obligatorio);
        Assert.True(item.Unico);
        Assert.Equal(101, item.Id);
    }

    [Fact]
    public async Task SolicitaListaTipologiasDocumentalesV2Async_ContextoTrd_NoInventaReglas()
    {
        var repository = new Mock<ISolicitaListaTipologiasDocumentalesRepository>();
        repository.Setup(r => r.SolicitaPorSerieAsync(10, "DA", "req-1"))
            .ReturnsAsync([new ResponseDropdownDto { Id = 20, Descripcion = "Acta" }]);
        var service = BuildService(repository.Object);

        var result = await service.SolicitaListaTipologiasDocumentalesV2Async(
            new SolicitaListaTipologiasDocumentalesRequest { Contexto = "TRD_SERIE", IdSerie = 10, VersionContrato = 2 },
            "DA", "req-1");

        Assert.True(result.success);
        Assert.False(result.data.RequiereTipologia);
        Assert.Equal("NO_APLICA_AL_CONTEXTO", result.data.FuenteConfiguracion);
        Assert.False(Assert.Single(result.data.Tipologias).Obligatorio);
        repository.Verify(r => r.SolicitaPoliticaGlobalAsync(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    private static ServiceSolicitaListaTipologiasDocumentales BuildService(
        ISolicitaListaTipologiasDocumentalesRepository repository,
        IContextoTipologiaResolverService? resolver = null)
    {
        resolver ??= BuildPassthroughResolver();

        return new ServiceSolicitaListaTipologiasDocumentales(
            repository,
            resolver,
            Mock.Of<ILogger<ServiceSolicitaListaTipologiasDocumentales>>());
    }

    private static IContextoTipologiaResolverService BuildPassthroughResolver()
    {
        var resolver = new Mock<IContextoTipologiaResolverService>();
        resolver.Setup(r => r.ResolverAsync(
                It.IsAny<SolicitaListaTipologiasDocumentalesRequest>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int?>()))
            .ReturnsAsync((
                SolicitaListaTipologiasDocumentalesRequest request,
                string contexto,
                string _,
                string __,
                string ___,
                int? ____) => new ContextoTipologiaResuelto
                {
                    Resuelto = true,
                    ContextoSolicitado = contexto,
                    ContextoFinal = contexto,
                    IdTipoTramite = request.IdTipoTramite,
                    IdExpediente = request.IdExpediente,
                    IdSerie = request.IdSerie,
                    IdSubSerie = request.IdSubSerie,
                    IdRutaWf = request.IdRutaWf,
                    FuenteResolucion = "test"
                });

        return resolver.Object;
    }
}
