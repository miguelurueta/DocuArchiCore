using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitudRespuestaCamposValidosTests
{
    [Fact]
    public async Task Consulta_respuesta_excluye_las_cuatro_columnas_legacy_y_conserva_filtro_y_alias()
    {
        QueryOptions? ejecutada = null;
        var fila = new SolicitudRespuestaContextoRow { IdRespuestaRadicado = 586, Radicado = "2200466700090", IdResponsable = 136, IdArea = 46 };
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.Setup(m => m.GetAllAsync<SolicitudRespuestaContextoRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => ejecutada = q)
            .ReturnsAsync(new QueryResult<SolicitudRespuestaContextoRow> { Success = true, Data = [fila] });
        var resultado = await new SolicitudDocumentalContextRepository(motor.Object)
            .ConsultarContextosRespuestaAsync(null, 586, "DA");
        Assert.Same(fila, Assert.Single(resultado)); Assert.NotNull(ejecutada);
        Assert.Equal("ra_respuesta_radicado", ejecutada.TableName); Assert.Equal("DA", ejecutada.DefaultAlias);
        Assert.Equal(586L, ejecutada.Filters["ID_RESPUESTA_RADICADO"]); Assert.Equal(2, ejecutada.Limit);
        Assert.Equal(new[] { "ID_RESPUESTA_RADICADO AS IdRespuestaRadicado", "RADICADO AS Radicado",
            "ID_REMIT_DEST_INT AS IdResponsable", "ID_AREA AS IdArea" }, ejecutada.Columns);
        Assert.DoesNotContain(ejecutada.Columns, c => c.Contains("ID_RUTA_WF") || c.Contains("ID_TAREA_WF") || c.Contains("GABINETE") || c.Contains("ID_IMAGEN"));
    }
}
