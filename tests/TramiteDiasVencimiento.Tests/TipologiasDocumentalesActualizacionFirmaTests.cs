using System.Data;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionFirmaTests
{
    [Theory]
    [InlineData(1, 0, "TIPDOC-UPD-DOCUMENT-SIGNED")]
    [InlineData(0, 1, "TIPDOC-UPD-DOCUMENT-SIGNED")]
    [InlineData(null, 0, "TIPDOC-UPD-RESTRICTION-CHECK-FAILED")]
    [InlineData(0, null, "TIPDOC-UPD-RESTRICTION-CHECK-FAILED")]
    [InlineData(2, 0, "TIPDOC-UPD-RESTRICTION-CHECK-FAILED")]
    public async Task Flags_actuales_firmados_o_desconocidos_bloquean(int? gabinete, int? inventario, string codigo)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Comprobar(motor, CrearDocumento(gabinete, inventario)));
        Assert.Equal(codigo, fallo.Codigo);
        Assert.Empty(motor.Invocations);
    }

    [Fact]
    public async Task Documento_sin_versiones_ni_certificados_y_flags_cero_se_acredita_sin_firma()
        => await Comprobar(CrearMotor([], []), CrearDocumento());

    [Fact]
    public async Task Certificado_y_firma_digital_exclusivos_de_version_historica_no_bloquean_archivo_actual()
        => await Comprobar(CrearMotor([Firma(100)], [Version(100, 0, 1), Version(200, 1, 0)]), CrearDocumento());

    [Theory]
    [InlineData(null)]
    [InlineData(0L)]
    [InlineData(200L)]
    public async Task Certificado_del_documento_o_version_actual_bloquea_aunque_flags_de_gabinete_sean_cero(long? version)
    {
        var motor = CrearMotor([Firma(version)], [Version(100, 0), Version(200, 1)]);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Comprobar(motor, CrearDocumento()));
        Assert.Equal("TIPDOC-UPD-DOCUMENT-SIGNED", fallo.Codigo);
    }

    [Theory]
    [InlineData(1, "TIPDOC-UPD-DOCUMENT-SIGNED")]
    [InlineData(null, "TIPDOC-UPD-RESTRICTION-CHECK-FAILED")]
    [InlineData(2, "TIPDOC-UPD-RESTRICTION-CHECK-FAILED")]
    public async Task Firma_digital_de_version_actual_tambien_se_comprueba(int? digital, string codigo)
    {
        var motor = CrearMotor([], [Version(200, 1, digital)]);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Comprobar(motor, CrearDocumento()));
        Assert.Equal(codigo, fallo.Codigo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task Numero_de_versiones_activas_no_acreditable_no_equivale_a_sin_firma(int activas)
    {
        var versiones = activas == 0 ? new[] { Version(100, 0) } : new[] { Version(100, 1), Version(200, 1) };
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Comprobar(CrearMotor([], versiones), CrearDocumento()));
        Assert.Equal("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", fallo.Codigo);
    }

    [Theory]
    [InlineData(999, 1)]
    [InlineData(100, 0)]
    [InlineData(100, 2)]
    public async Task Version_o_certificado_referenciado_debe_existir_inequivocamente(long version, int certificados)
    {
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            Comprobar(CrearMotor([Firma(version)], [Version(100, 0), Version(200, 1)], certificados), CrearDocumento()));
        Assert.Equal("TIPDOC-UPD-RELATION-INCONSISTENT", fallo.Codigo);
    }

    private static DocumentoInventarioTipologia CrearDocumento(int? digitalGabinete = 0, int? digitalInventario = 0)
        => new()
        {
            NombreGabinete = "gab_sintetico", IdGabinete = 7,
            Documento = new() { IdDocumento = 123, EstadoFirmaDigital = digitalGabinete },
            Inventario = new() { IdRegistroProduccionDocumental = 456, IdDocumento = 123, NombreGabinete = "gab_sintetico", EstadoFirmaDigital = digitalInventario }
        };

    private static RegistroFirmaTipologiaRow Firma(long? version)
        => new() { IdRegistro = 11, IdCertificado = 12, IdInventario = 456, IdDocumento = 123, NombreGabinete = "gab_sintetico", IdVersion = version };

    private static VersionFirmaTipologiaRow Version(long id, int activa, int? digital = 0)
        => new() { IdVersion = id, IdDocumento = 123, NombreGabinete = "gab_sintetico", EstadoActivo = activa, EstadoEliminado = 0, EstadoFirmaDigital = digital };

    private static Task Comprobar(Mock<IDapperCrudEngine> motor, DocumentoInventarioTipologia documento)
        => new RestriccionesFirmaTipologiaRepository(motor.Object).ComprobarDocumentoSinFirmasAsync(documento,
            Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default);

    private static Mock<IDapperCrudEngine> CrearMotor(RegistroFirmaTipologiaRow[] firmas, VersionFirmaTipologiaRow[] versiones, int certificados = 1)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.Setup(x => x.GetAllBeginTransAsync<RegistroFirmaTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<RegistroFirmaTipologiaRow> { Success = true, Data = firmas });
        motor.Setup(x => x.GetAllBeginTransAsync<VersionFirmaTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<VersionFirmaTipologiaRow> { Success = true, Data = versiones });
        motor.Setup(x => x.GetAllBeginTransAsync<CertificadoFirmaTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<CertificadoFirmaTipologiaRow> { Success = true, Data = Enumerable.Repeat(new CertificadoFirmaTipologiaRow { IdCertificado = 12 }, certificados) });
        return motor;
    }
}
