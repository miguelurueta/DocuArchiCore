using System.Data;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionLecturaIndeterminadaTests
{
    [Theory]
    [InlineData("firmas")]
    [InlineData("versiones")]
    [InlineData("expedientes")]
    [InlineData("unicidad")]
    public async Task Success_sin_coleccion_no_acredita_ausencia_de_restricciones(string fuente)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var documento = new DocumentoInventarioTipologia
        {
            NombreGabinete = "gab_sintetico", IdGabinete = 7,
            Documento = new() { IdDocumento = 123, EstadoFirmaDigital = 0 },
            Inventario = new() { IdRegistroProduccionDocumental = 456, IdDocumento = 123, EstadoFirmaDigital = 0 }
        };
        var conexion = Mock.Of<IDbConnection>();
        var transaccion = Mock.Of<IDbTransaction>();
        Func<Task> comprobar;
        if (fuente is "firmas" or "versiones")
        {
            motor.Setup(x => x.GetAllBeginTransAsync<RegistroFirmaTipologiaRow>(It.IsAny<QueryOptions>(), conexion, transaccion, true))
                .ReturnsAsync(new QueryResult<RegistroFirmaTipologiaRow> { Success = true, Data = fuente == "firmas" ? null! : [] });
            if (fuente == "versiones")
                motor.Setup(x => x.GetAllBeginTransAsync<VersionFirmaTipologiaRow>(It.IsAny<QueryOptions>(), conexion, transaccion, true))
                    .ReturnsAsync(new QueryResult<VersionFirmaTipologiaRow> { Success = true, Data = null! });
            comprobar = () => new RestriccionesFirmaTipologiaRepository(motor.Object).ComprobarDocumentoSinFirmasAsync(documento, conexion, transaccion, default);
        }
        else if (fuente == "expedientes")
        {
            motor.Setup(x => x.GetAllBeginTransAsync<IndiceExpedienteTipologiaRow>(It.IsAny<QueryOptions>(), conexion, transaccion, true))
                .ReturnsAsync(new QueryResult<IndiceExpedienteTipologiaRow> { Success = true, Data = null! });
            comprobar = () => new ExpedienteActualizacionTipologiaRepository(motor.Object)
                .ResolverExpedientesDisponiblesAsync(documento, conexion, transaccion, default);
        }
        else
        {
            motor.Setup(x => x.GetAllBeginTransAsync<ReglaActualizacionTipologiaRow>(It.IsAny<QueryOptions>(), conexion, transaccion, true))
                .ReturnsAsync(new QueryResult<ReglaActualizacionTipologiaRow>
                { Success = true, Data = [new() { IdRegla = 71, IdTipologia = 45, IdSerie = 8, IdSubSerie = 10, Unico = 1 }] });
            motor.Setup(x => x.GetAllBeginTransAsync<DocumentoGabineteTipologiaRow>(It.IsAny<QueryOptions>(), conexion, transaccion, true))
                .ReturnsAsync(new QueryResult<DocumentoGabineteTipologiaRow> { Success = true, Data = null! });
            comprobar = () => new UnicidadActualizacionTipologiaRepository(motor.Object).ComprobarUnicidadTipologiaAsync(documento,
                new() { IdRegla = 71, Unico = true, Clasificacion = new() { IdTipologiaDocumental = 45, IdSerie = 8, IdSubSerie = 10 } },
                "RAD-SINTETICO", conexion, transaccion, default);
        }
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(comprobar);
        Assert.Equal("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", fallo.Codigo);
        Assert.Null(fallo.InnerException); // El rechazo proviene del resultado incompleto, no de una llamada no configurada del mock.
        Assert.Null(fallo.CodigoTecnico);
        motor.VerifyAll();
    }
}
