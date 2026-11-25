using System.Data;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionUnicidadTests
{
    [Fact]
    public async Task Sin_otro_documento_no_rechaza_la_asignacion_propia()
        => await Comprobar(CrearMotor(1, []));

    [Fact]
    public async Task Otro_documento_del_contexto_impide_asignar_UNICO()
    {
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            Comprobar(CrearMotor(1, [new() { IdDocumento = 124 }])));
        Assert.Equal("TIPDOC-UPD-TYPOLOGY-NOT-UNIQUE", fallo.Codigo);
    }

    [Fact]
    public async Task Flag_cero_acreditado_no_restringe_otras_asignaciones()
    {
        var motor = CrearMotor(0, [new() { IdDocumento = 124 }]);
        await Comprobar(motor, unico: false);
        motor.Verify(x => x.GetAllBeginTransAsync<DocumentoGabineteTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true), Times.Never);
    }

    [Fact]
    public async Task Cambio_de_regla_o_flag_despues_del_plan_se_rechaza()
    {
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Comprobar(CrearMotor(0, [])));
        Assert.Equal("TIPDOC-UPD-CONCURRENT-CHANGE", fallo.Codigo);
    }

    private static Task Comprobar(Mock<IDapperCrudEngine> motor, bool unico = true)
        => new UnicidadActualizacionTipologiaRepository(motor.Object).ComprobarUnicidadTipologiaAsync(new()
        {
            NombreGabinete = "gab_sintetico", Documento = new() { IdDocumento = 123 },
            Inventario = new() { IdRegistroProduccionDocumental = 456 }
        }, new() { IdRegla = 71, Unico = unico, Clasificacion = new() { IdTipologiaDocumental = 45, IdSerie = 8, IdSubSerie = 10 } },
            "RAD-SINTETICO", Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default);

    private static Mock<IDapperCrudEngine> CrearMotor(int unico, DocumentoGabineteTipologiaRow[] otros)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.Setup(x => x.GetAllBeginTransAsync<ReglaActualizacionTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<ReglaActualizacionTipologiaRow>
            { Success = true, Data = [new() { IdRegla = 71, IdTipologia = 45, IdSerie = 8, IdSubSerie = 10, Unico = unico }] });
        motor.Setup(x => x.GetAllBeginTransAsync<DocumentoGabineteTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<DocumentoGabineteTipologiaRow> { Success = true, Data = otros });
        return motor;
    }
}
