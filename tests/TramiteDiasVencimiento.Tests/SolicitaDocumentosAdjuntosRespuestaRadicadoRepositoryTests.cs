using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitaDocumentosAdjuntosRespuestaRadicadoRepositoryTests
{
    [Fact]
    public async Task SolicitaDocumentosAdjuntosRespuestaRadicadoAsync_UsaRaAnexosRespuestaConFiltroPaginacionYOrden()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        engine.Setup(e => e.GetAllAsync<DocumentoAdjuntoRespuestaRadicadoItemDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => captured = q)
            .ReturnsAsync(new QueryResult<DocumentoAdjuntoRespuestaRadicadoItemDto>
            {
                Success = true,
                Data =
                [
                    new DocumentoAdjuntoRespuestaRadicadoItemDto
                    {
                        IdAnexoRespuesta = 1,
                        IdRespuestaRadicado = 2200466700018,
                        IdImagen = 9,
                        Gabinete = "G",
                        NombreArchivo = "a.pdf",
                        TipoAdjunto = "AnexoRespuesta",
                        PermiteVisualizar = true,
                        PermiteEliminar = true
                    }
                ]
            });

        var repository = new SolicitaDocumentosAdjuntosRespuestaRadicadoRepository(
            engine.Object,
            Mock.Of<ILogger<SolicitaDocumentosAdjuntosRespuestaRadicadoRepository>>());

        var result = await repository.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(
            2200466700018,
            "WF",
            new DocumentoAdjuntoRespuestaRadicadoQueryDto
            {
                Page = 3,
                PageSize = 20,
                SortField = "nombreArchivo",
                SortDir = "ASC",
                IncludeTotal = false
            });

        Assert.True(result.success);
        Assert.NotNull(captured);
        Assert.Equal("ra_anexos_respuesta", captured!.TableName);
        Assert.Equal(2200466700018, captured.Filters["ra_respuesta_radicado_ID_RESPUESTA_RADICADO"]);
        Assert.Equal(20, captured.Limit);
        Assert.Equal(40, captured.Offset);
        Assert.Equal("nombre_archivo", captured.OrderByFields.Single().Column);
        Assert.Equal("ASC", captured.OrderByFields.Single().Direction);
        Assert.Contains("ra_respuesta_radicado_ID_RESPUESTA_RADICADO AS IdRespuestaRadicado", captured.RawSelect);
        Assert.Contains("nombre_archivo", captured.RawSelect);
        Assert.Contains("AS NombreArchivo", captured.RawSelect);
        Assert.Equal("a.pdf", result.data.Items.Single().NombreArchivo);
    }
}
