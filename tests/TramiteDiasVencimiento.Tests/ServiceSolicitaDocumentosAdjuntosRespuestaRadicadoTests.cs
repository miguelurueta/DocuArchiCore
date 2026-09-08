using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ServiceSolicitaDocumentosAdjuntosRespuestaRadicadoTests
{
    [Fact]
    public async Task SolicitaDocumentosAdjuntosRespuestaRadicadoAsync_CuandoAliasEsVacio_RetornaValidacion()
    {
        var repository = new Mock<ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository>();
        var service = new ServiceSolicitaDocumentosAdjuntosRespuestaRadicado(repository.Object);

        var result = await service.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(10, " ");

        Assert.False(result.success);
        Assert.Equal("DefaultDbAlias requerido", result.message);
        repository.Verify(r => r.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SolicitaDocumentosAdjuntosRespuestaRadicadoAsync_CuandoSinDatos_RetornaEmpty()
    {
        var repository = new Mock<ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository>();
        repository.Setup(r => r.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(10, "WF"))
            .ReturnsAsync(new AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>
            {
                success = true,
                message = "Sin resultados",
                data = [],
                meta = new AppMeta { Status = "empty" },
                errors = []
            });

        var service = new ServiceSolicitaDocumentosAdjuntosRespuestaRadicado(repository.Object);
        var result = await service.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(10, "WF");

        Assert.True(result.success);
        Assert.Empty(result.data);
        Assert.Equal("empty", result.meta?.Status);
    }

    [Fact]
    public async Task SolicitaDocumentosAdjuntosRespuestaRadicadoAsync_CuandoDuplicados_DeduplicaSinLimitarEnServicio()
    {
        var source = new List<DocumentoAdjuntoRespuestaRadicadoDto>();

        for (var i = 1; i <= 110; i++)
        {
            source.Add(new DocumentoAdjuntoRespuestaRadicadoDto
            {
                IdAnexoRespuesta = i,
                IdRespuestaRadicado = i,
                TipoAdjunto = "DocumentoPrincipal",
                IdImagen = i,
                Gabinete = "G",
                NombreArchivo = $"anexo-{i}.pdf"
            });

            source.Add(new DocumentoAdjuntoRespuestaRadicadoDto
            {
                IdAnexoRespuesta = i,
                IdRespuestaRadicado = i,
                TipoAdjunto = "DocumentoPrincipal",
                IdImagen = i,
                Gabinete = "G",
                NombreArchivo = $"anexo-{i}.pdf"
            });
        }

        var repository = new Mock<ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository>();
        repository.Setup(r => r.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(10, "WF"))
            .ReturnsAsync(new AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>
            {
                success = true,
                message = "YES",
                data = source,
                meta = new AppMeta { Status = "success" },
                errors = []
            });

        var service = new ServiceSolicitaDocumentosAdjuntosRespuestaRadicado(repository.Object);
        var result = await service.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(10, "WF");

        Assert.True(result.success);
        Assert.Equal(110, result.data.Count);
        Assert.Equal("anexo-1.pdf", result.data.First().NombreArchivo);
        Assert.Equal("success", result.meta?.Status);
    }

    [Fact]
    public async Task SolicitaDocumentosAdjuntosRespuestaRadicadoAsync_Canonico_NormalizaPaginacionYValidaAcceso()
    {
        var repository = new Mock<ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository>();
        repository.Setup(r => r.UsuarioTieneAccesoRespuestaRadicadoAsync(10, 77, "WF"))
            .ReturnsAsync(new AppResponses<bool>
            {
                success = true,
                message = "YES",
                data = true,
                meta = new AppMeta { Status = "success" },
                errors = []
            });
        repository.Setup(r => r.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(
                10,
                "WF",
                It.Is<DocumentoAdjuntoRespuestaRadicadoQueryDto>(q =>
                    q.Page == 1 &&
                    q.PageSize == 100 &&
                    q.SortField == "idAnexoRespuesta" &&
                    q.SortDir == "DESC" &&
                    q.IncludeTotal)))
            .ReturnsAsync(new AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>
            {
                success = true,
                message = "Sin resultados",
                data = new DocumentoAdjuntoRespuestaRadicadoListDto
                {
                    IdRespuestaRadicado = 10,
                    Page = 1,
                    PageSize = 100,
                    TotalRecords = 0,
                    Items = []
                },
                meta = new AppMeta { Status = "empty", Page = 1, PageSize = 100 },
                errors = []
            });

        var service = new ServiceSolicitaDocumentosAdjuntosRespuestaRadicado(repository.Object);

        var result = await service.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(
            10,
            77,
            "WF",
            new DocumentoAdjuntoRespuestaRadicadoQueryDto
            {
                Page = -1,
                PageSize = 150,
                SortField = "noPermitido",
                SortDir = "INVALID",
                IncludeTotal = true
            });

        Assert.True(result.success);
        Assert.Equal(100, result.data.PageSize);
        Assert.Equal(1, result.data.Page);
    }

    [Fact]
    public async Task SolicitaDocumentosAdjuntosRespuestaRadicadoAsync_Canonico_CuandoSinAcceso_RetornaForbidden()
    {
        var repository = new Mock<ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository>();
        repository.Setup(r => r.UsuarioTieneAccesoRespuestaRadicadoAsync(10, 77, "WF"))
            .ReturnsAsync(new AppResponses<bool>
            {
                success = true,
                message = "YES",
                data = false,
                meta = new AppMeta { Status = "forbidden" },
                errors = []
            });

        var service = new ServiceSolicitaDocumentosAdjuntosRespuestaRadicado(repository.Object);

        var result = await service.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(
            10,
            77,
            "WF",
            new DocumentoAdjuntoRespuestaRadicadoQueryDto());

        Assert.False(result.success);
        Assert.Equal("forbidden", result.meta?.Status);
        repository.Verify(r => r.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(
            It.IsAny<long>(),
            It.IsAny<string>(),
            It.IsAny<DocumentoAdjuntoRespuestaRadicadoQueryDto>()), Times.Never);
    }
}
