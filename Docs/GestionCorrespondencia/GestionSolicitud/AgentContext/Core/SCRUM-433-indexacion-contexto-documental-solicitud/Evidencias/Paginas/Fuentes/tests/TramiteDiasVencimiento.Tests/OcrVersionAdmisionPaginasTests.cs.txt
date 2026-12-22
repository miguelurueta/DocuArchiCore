using System.Data;
using System.Text.Json;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class OcrVersionAdmisionPaginasTests
{
    [Theory]
    [InlineData("storage-files-v1")]
    [InlineData("storage-files-v2-pages")]
    public async Task Replay_conserva_identidad_existente_sin_duplicar_ni_confirmar_transaccion(string version)
    {
        var admision = StorageProcessingAdmissionTests.Admission();
        var clave = StorageProcessingCanonicalIdentity.Admission(admision.Identity, admision.StorageOperationId,
            "extract", admision.Snapshot.Policy.ProfileKey, admision.Snapshot.Policy.ProfileVersion, version);
        var existente = new StorageProcessingIntent { Id = 17, AdmissionKey = clave.Digest,
            AdmissionIdentity = clave.CanonicalBase64, ExtractorVersion = version,
            PolicySnapshot = StorageProcessingCanonicalIdentity.CanonicalJson(JsonSerializer.Serialize(admision.Snapshot)) };
        var (repositorio, lectura, escritura, conexion, transaccion) = CrearRepositorio(existente);
        var resultado = await repositorio.RegisterEnlistedAsync(admision, "replay", conexion.Object, transaccion.Object);
        Assert.Same(existente, resultado);
        Assert.Equal(version, resultado.ExtractorVersion);
        transaccion.Verify(t => t.Commit(), Times.Never()); transaccion.Verify(t => t.Rollback(), Times.Never());
        lectura.Verify(r => r.GetAllBeginTransAsync<StorageProcessingIntent>(It.IsAny<QueryOptions>(), conexion.Object,
            transaccion.Object, true), Times.Exactly(version == "storage-files-v1" ? 2 : 1));
        escritura.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Admision_nueva_versiona_la_segmentacion_y_rechaza_snapshot_incompatible_en_replay()
    {
        var admision = StorageProcessingAdmissionTests.Admission();
        var (repositorio, _, escritura, conexion, transaccion) = CrearRepositorio(null);
        QueryOptions? insercion = null;
        escritura.Setup(r => r.InsertLongBeginTransV2Async(It.IsAny<QueryOptions>(), conexion.Object,
            transaccion.Object, It.IsAny<CancellationToken>()))
            .Callback<QueryOptions, IDbConnection, IDbTransaction, CancellationToken>((q, _, _, _) => insercion = q)
            .ReturnsAsync(new QueryResult<long> { Success = true, Data = [23] });
        var resultado = await repositorio.RegisterEnlistedAsync(admision, "nueva", conexion.Object, transaccion.Object);
        Assert.Equal(23, resultado.Id); Assert.Equal("storage-files-v2-pages", resultado.ExtractorVersion);
        Assert.Equal("storage-files-v2-pages", insercion!.ReglasValidacionCampo["extractor_version"]);
        var anterior = StorageProcessingCanonicalIdentity.Admission(admision.Identity, admision.StorageOperationId,
            "extract", admision.Snapshot.Policy.ProfileKey, admision.Snapshot.Policy.ProfileVersion, "storage-files-v1");
        Assert.NotEqual(anterior.Digest, resultado.AdmissionKey);
        resultado.PolicySnapshot = "{}";
        var otro = CrearRepositorio(resultado);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => otro.Repositorio.RegisterEnlistedAsync(
            admision, "conflicto", otro.Conexion.Object, otro.Transaccion.Object));
        Assert.Equal("STORAGE_PROCESSING_ADMISSION_CONFLICT", error.Code);
        otro.Lectura.Verify(r => r.GetAllBeginTransAsync<StorageProcessingIntent>(It.IsAny<QueryOptions>(),
            otro.Conexion.Object, otro.Transaccion.Object, true), Times.Once());
        otro.Escritura.VerifyNoOtherCalls();
    }

    private static (StorageProcessingIntentRepository Repositorio, Mock<IDapperCrudEngine> Lectura,
        Mock<IDapperCrudTransactionalEngine> Escritura, Mock<IDbConnection> Conexion, Mock<IDbTransaction> Transaccion)
        CrearRepositorio(StorageProcessingIntent? existente)
    {
        var fabrica = new Mock<IDbConnectionFactory>();
        fabrica.Setup(f => f.GetAvailableAliases()).Returns(["da"]); fabrica.Setup(f => f.ProviderBsd()).Returns("mysql");
        var conexion = new Mock<IDbConnection>(); conexion.SetupGet(c => c.State).Returns(ConnectionState.Open);
        var transaccion = new Mock<IDbTransaction>(); transaccion.SetupGet(t => t.Connection).Returns(conexion.Object);
        var lectura = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var escritura = lectura.As<IDapperCrudTransactionalEngine>();
        lectura.Setup(r => r.GetAllBeginTransAsync<StorageProcessingIntent>(It.IsAny<QueryOptions>(), conexion.Object,
            transaccion.Object, true)).ReturnsAsync((QueryOptions q, IDbConnection _, IDbTransaction _, bool _) =>
                new QueryResult<StorageProcessingIntent> { Success = true, Data = existente is not null
                    && Equals(q.Filters["admission_key"], existente.AdmissionKey) ? [existente] : [] });
        return (new(new StorageProcessingStore(fabrica.Object, lectura.Object)), lectura, escritura, conexion, transaccion);
    }
}
