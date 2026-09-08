using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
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
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class RespuestaRadicadoAnexoWriteRepositoryTests
    {
        [Fact]
        public async Task ValidateRespuestaRadicadoAsync_ShouldUseQueryOptionsAndTransaction()
        {
            var engine = new Mock<IDapperCrudEngine>();
            var connection = OpenConnection();
            var transaction = new Mock<IDbTransaction>().Object;
            QueryOptions? captured = null;

            engine
                .Setup(x => x.GetAllBeginTransAsync<StorageAnexoRespuestaParentValidationRow>(
                    It.IsAny<QueryOptions>(),
                    connection.Object,
                    transaction,
                    true))
                .Callback<QueryOptions, IDbConnection, IDbTransaction, bool>((options, _, _, _) => captured = options)
                .ReturnsAsync(new QueryResult<StorageAnexoRespuestaParentValidationRow>
                {
                    Success = true,
                    Data =
                    [
                        new StorageAnexoRespuestaParentValidationRow
                        {
                            IdRespuestaRadicado = 77,
                            EstadoRespuesta = 1,
                            EstadoAprobacion = 0
                        }
                    ]
                });

            var repository = new RespuestaRadicadoAnexoWriteRepository(engine.Object);
            var result = await repository.ValidateRespuestaRadicadoAsync(77, connection.Object, transaction);

            Assert.NotNull(result);
            Assert.NotNull(captured);
            Assert.Equal("ra_respuesta_radicado", captured!.TableName);
            Assert.Equal(77L, captured.Filters["ID_RESPUESTA_RADICADO"]);
            Assert.Equal(QueryLockMode.ForUpdate, captured.LockMode);
            Assert.Equal(1, captured.Limit);
        }

        [Fact]
        public async Task ExistsAnexoRespuestaAsync_ShouldFilterByResponseStorageAndCabinet()
        {
            var engine = new Mock<IDapperCrudEngine>();
            var connection = OpenConnection();
            var transaction = new Mock<IDbTransaction>().Object;
            QueryOptions? captured = null;

            engine
                .Setup(x => x.GetAllBeginTransAsync<StorageAnexoRespuestaExistingRow>(
                    It.IsAny<QueryOptions>(),
                    connection.Object,
                    transaction,
                    true))
                .Callback<QueryOptions, IDbConnection, IDbTransaction, bool>((options, _, _, _) => captured = options)
                .ReturnsAsync(new QueryResult<StorageAnexoRespuestaExistingRow>
                {
                    Success = true,
                    Data = Array.Empty<StorageAnexoRespuestaExistingRow>()
                });

            var repository = new RespuestaRadicadoAnexoWriteRepository(engine.Object);
            var result = await repository.ExistsAnexoRespuestaAsync(77, 16170, " Contabil ", connection.Object, transaction);

            Assert.Null(result);
            Assert.NotNull(captured);
            Assert.Equal("ra_anexos_respuesta", captured!.TableName);
            Assert.Equal(77L, captured.Filters["ra_respuesta_radicado_ID_RESPUESTA_RADICADO"]);
            Assert.Equal(16170L, captured.Filters["id_imagen_gabinete"]);
            Assert.Equal("Contabil", captured.Filters["nombre_gabinete"]);
            Assert.Equal(QueryLockMode.ForUpdate, captured.LockMode);
        }

        [Fact]
        public async Task InsertAnexoRespuestaAsync_ShouldPersistOnlySourceOfTruthColumns()
        {
            var engine = new Mock<IDapperCrudEngine>();
            var connection = OpenConnection();
            var transaction = new Mock<IDbTransaction>().Object;
            QueryOptions? captured = null;

            engine
                .Setup(x => x.InsertBeginTrandAsync(
                    It.IsAny<QueryOptions>(),
                    It.IsAny<object>(),
                    "usuario",
                    connection.Object,
                    transaction,
                    true,
                    "id_anexo_respuesta"))
                .Callback<QueryOptions, object, string, IDbConnection, IDbTransaction, bool, string>((options, _, _, _, _, _, _) => captured = options)
                .ReturnsAsync(new QueryResult<int>
                {
                    Success = true,
                    Data = [99]
                });

            var repository = new RespuestaRadicadoAnexoWriteRepository(engine.Object);
            var id = await repository.InsertAnexoRespuestaAsync(77, 16170, " Contabil ", " usuario.pdf ", connection.Object, transaction, "usuario");

            Assert.Equal(99, id);
            Assert.NotNull(captured);
            Assert.Equal("ra_anexos_respuesta", captured!.TableName);
            var columnNames = captured.CampoParameterRegla.Select(x => x.Nombre).ToArray();
            Assert.Equal(
                [
                    "ra_respuesta_radicado_ID_RESPUESTA_RADICADO",
                    "id_imagen_gabinete",
                    "nombre_gabinete",
                    "nombre_archivo"
                ],
                columnNames);
            Assert.Equal(77L, captured.ReglasValidacionCampo["ra_respuesta_radicado_ID_RESPUESTA_RADICADO"]);
            Assert.Equal(16170L, captured.ReglasValidacionCampo["id_imagen_gabinete"]);
            Assert.Equal("Contabil", captured.ReglasValidacionCampo["nombre_gabinete"]);
            Assert.Equal("usuario.pdf", captured.ReglasValidacionCampo["nombre_archivo"]);
        }

        [Fact]
        public async Task ValidateSourceOfTruthAsync_ShouldReadInformationSchemaColumns()
        {
            var engine = new Mock<IDapperCrudEngine>();
            var connection = OpenConnection();
            var transaction = new Mock<IDbTransaction>().Object;
            QueryOptions? captured = null;

            engine
                .Setup(x => x.GetAllBeginTransAsync<StorageAnexoRespuestaSchemaColumnRow>(
                    It.IsAny<QueryOptions>(),
                    connection.Object,
                    transaction,
                    false))
                .Callback<QueryOptions, IDbConnection, IDbTransaction, bool>((options, _, _, _) => captured = options)
                .ReturnsAsync(new QueryResult<StorageAnexoRespuestaSchemaColumnRow>
                {
                    Success = true,
                    Data = Array.Empty<StorageAnexoRespuestaSchemaColumnRow>()
                });

            var repository = new RespuestaRadicadoAnexoWriteRepository(engine.Object);
            await repository.ValidateSourceOfTruthAsync(connection.Object, transaction);

            Assert.NotNull(captured);
            Assert.Equal("information_schema.COLUMNS", captured!.TableName);
            Assert.Equal("ra_anexos_respuesta", captured.Filters["TABLE_NAME"]);
            Assert.Equal(QueryLockMode.None, captured.LockMode);
        }

        [Fact]
        public void RepositorySource_ShouldNotUseDirectSqlExecutionOrInterpolation()
        {
            var source = File.ReadAllText(FindRepositorySource());

            Assert.DoesNotContain("ExecuteAsync", source, StringComparison.Ordinal);
            Assert.DoesNotContain("QueryAsync", source, StringComparison.Ordinal);
            Assert.DoesNotContain("ExecuteScalarAsync", source, StringComparison.Ordinal);
            Assert.DoesNotContain("$\"", source, StringComparison.Ordinal);
            Assert.DoesNotContain("SELECT ", source, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("INSERT ", source, StringComparison.OrdinalIgnoreCase);
        }

        private static Mock<IDbConnection> OpenConnection()
        {
            var connection = new Mock<IDbConnection>();
            connection.SetupGet(x => x.State).Returns(ConnectionState.Open);
            return connection;
        }

        private static string FindRepositorySource()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                var candidate = Path.Combine(
                    directory.FullName,
                    "..",
                    "..",
                    "MiApp.Repository",
                    "Repositorio",
                    "GestionCorrespondencia",
                    "GestionRespuesta",
                    "RespuestaRadicadoAnexoWriteRepository.cs");
                var normalized = Path.GetFullPath(candidate);
                if (File.Exists(normalized))
                {
                    return normalized;
                }

                directory = directory.Parent;
            }

            throw new FileNotFoundException("No se encontro RespuestaRadicadoAnexoWriteRepository.cs");
        }
    }
}
