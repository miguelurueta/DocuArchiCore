using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System.Data;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Identity;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageIdentityReservationCoordinatorTests
{
    [Fact]
    public async Task ReserveAsync_ShouldCommitShortTransaction_WhenReservationSucceeds()
    {
        var dbFactory = new Mock<IDbConnectionFactory>();
        var allocator = new Mock<IStorageIdentityAllocator>();
        var logger = new Mock<ILogger<StorageIdentityReservationCoordinator>>();
        var connection = new Mock<IDbConnection>();
        var transaction = new Mock<IDbTransaction>();
        var context = BuildContext();
        var reservation = BuildReservation();

        connection.SetupGet(x => x.State).Returns(ConnectionState.Open);
        connection.Setup(x => x.BeginTransaction(IsolationLevel.ReadCommitted)).Returns(transaction.Object);
        dbFactory.Setup(x => x.GetOpenConnectionAsync("db")).ReturnsAsync(connection.Object);
        allocator
            .Setup(x => x.ReserveAsync(context, connection.Object, transaction.Object))
            .ReturnsAsync(reservation);

        var sut = new StorageIdentityReservationCoordinator(
            dbFactory.Object,
            allocator.Object,
            logger.Object);

        var result = await sut.ReserveAsync(context);

        Assert.Equal(11, result.Identity.IdAlmacen);
        transaction.Verify(x => x.Commit(), Times.Once);
        transaction.Verify(x => x.Rollback(), Times.Never);
        logger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((value, _) =>
                    value.ToString()!.Contains("StoragePerf", StringComparison.OrdinalIgnoreCase)
                    && value.ToString()!.Contains("identityReservation.total", StringComparison.OrdinalIgnoreCase)
                    && value.ToString()!.Contains("req-reservation", StringComparison.OrdinalIgnoreCase)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task ReserveAsync_ShouldRollbackShortTransaction_WhenReservationFails()
    {
        var dbFactory = new Mock<IDbConnectionFactory>();
        var allocator = new Mock<IStorageIdentityAllocator>();
        var connection = new Mock<IDbConnection>();
        var transaction = new Mock<IDbTransaction>();
        var context = BuildContext();

        connection.SetupGet(x => x.State).Returns(ConnectionState.Open);
        connection.Setup(x => x.BeginTransaction(IsolationLevel.ReadCommitted)).Returns(transaction.Object);
        dbFactory.Setup(x => x.GetOpenConnectionAsync("db")).ReturnsAsync(connection.Object);
        allocator
            .Setup(x => x.ReserveAsync(context, connection.Object, transaction.Object))
            .ThrowsAsync(new StorageTransactionException("forced reservation failure"));

        var sut = new StorageIdentityReservationCoordinator(
            dbFactory.Object,
            allocator.Object,
            Mock.Of<ILogger<StorageIdentityReservationCoordinator>>());

        await Assert.ThrowsAsync<StorageTransactionException>(() => sut.ReserveAsync(context));

        transaction.Verify(x => x.Rollback(), Times.Once);
        transaction.Verify(x => x.Commit(), Times.Never);
    }

    private static StorageContext BuildContext()
    {
        return new StorageContext
        {
            DefaultDbAlias = "db",
            Usuario = "usr",
            UsuarioId = 1,
            RequestId = "req-reservation",
            NombreGabinete = "gab",
            RutaTemporalId = "tmp",
            NombreDocumento = "doc.pdf",
            ArchivosTemporales = ["file.pdf"],
            Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gab",
                RutaTemporalId = "tmp",
                NombreDocumento = "doc.pdf",
                RequestId = "req-reservation",
                StorageDocumentos =
                [
                    new StorageDocumentInputModel
                    {
                        IdDocumento = "1",
                        ArchivoTemporalId = "file.pdf",
                        NumeroPaginas = 2
                    }
                ]
            }
        };
    }

    private static StorageIdentityReservationResult BuildReservation()
    {
        return new StorageIdentityReservationResult
        {
            Identity = new StorageIdentityModel
            {
                IdAlmacen = 11,
                Disco = 2,
                Carpeta = 1,
                NumeroPaginasCarpeta = 6
            },
            PreviousProxId = 10,
            NewProxId = 11,
            PreviousFolder = 1,
            NewFolder = 1,
            PreviousFolderPages = 4,
            NewFolderPages = 6,
            TamDisc = 572523149
        };
    }
}
