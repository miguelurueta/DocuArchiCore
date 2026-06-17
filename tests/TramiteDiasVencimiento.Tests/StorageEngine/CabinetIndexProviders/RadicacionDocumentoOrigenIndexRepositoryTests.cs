using System.Data;
using System.Reflection;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.GabineteMetadata;
using Xunit;

namespace TramiteDiasVencimiento.Tests.StorageEngine.CabinetIndexProviders
{
    public sealed class RadicacionDocumentoOrigenIndexRepositoryTests
    {
        [Fact]
        public async Task TryGetTrdHeredableAsync_ShouldValidatePhysicalMetadataBeforeDynamicRead()
        {
            var engine = FakeDapperCrudEngine.Empty();
            var metadata = new FakeStorageGabineteMetadataRepository(
            [
                Column("ID"),
                Column("ID_AREA"),
                Column("NOMBREAREA"),
                Column("ID_SERIE"),
                Column("NOMBRESERIE"),
                Column("ID_SUB_SERIE"),
                Column("NOMBRESUBSERIE"),
                Column("ID_EXPEDIENTE"),
                Column("ID_CLASE_DOCUMENTO"),
                Column("CLASEDOCUMENTO"),
                Column("FECHAELABORACION"),
                Column("ID_TIPODOCUMENTO")
            ]);
            var sut = new RadicacionDocumentoOrigenIndexRepository(engine, metadata);
            engine.ConfigureRow(row =>
            {
                Set(row, "IdArea", 10);
                Set(row, "NombreArea", "Area Central");
                Set(row, "IdSerie", 20);
                Set(row, "NombreSerie", "Serie Central");
                Set(row, "IdSubSerie", 30);
                Set(row, "NombreSubSerie", "Subserie Central");
                Set(row, "IdExpediente", 77L);
                Set(row, "IdClaseDocumento", 8);
                Set(row, "ClaseDocumento", "Respuesta");
                Set(row, "FechaElaboracion", "2026-04-20");
            });

            var result = await sut.TryGetTrdHeredableAsync("RAD_ENTRADA", 991, "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.Found, result.Status);
            Assert.Equal(10, result.IdArea);
            Assert.Equal(77L, result.IdExpediente);
            Assert.Equal(20, result.IdSerie);
            Assert.Equal(30, result.IdSubSerie);
            Assert.Equal("8", result.IndexFields["ID_CLASE_DOCUMENTO"]);
            Assert.Equal("Respuesta", result.IndexFields["CLASEDOCUMENTO"]);
            Assert.Equal("2026-04-20", result.IndexFields["FECHAELABORACION"]);
            Assert.Equal("RAD_ENTRADA", engine.LastOptions!.TableName);
            Assert.Equal(991L, engine.LastOptions.Filters["ID"]);
            Assert.Contains(result.Warnings, warning => warning.Contains("TIPODOCUMENTO"));
            Assert.DoesNotContain(engine.LastOptions.Columns, column => column.Contains("TIPODOCUMENTO"));
        }

        [Fact]
        public async Task TryGetTrdHeredableAsync_ShouldRejectUnsafeCabinetNameWithoutQuery()
        {
            var engine = FakeDapperCrudEngine.Empty();
            var metadata = new FakeStorageGabineteMetadataRepository([]);
            var sut = new RadicacionDocumentoOrigenIndexRepository(engine, metadata);

            var result = await sut.TryGetTrdHeredableAsync("RAD;DROP", 991, "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.InvalidInput, result.Status);
            Assert.Null(engine.LastOptions);
            Assert.Equal(0, metadata.PhysicalColumnCalls);
        }

        [Fact]
        public async Task TryGetTrdHeredableAsync_ShouldFailControlledWhenMetadataDoesNotExposeTrd()
        {
            var engine = FakeDapperCrudEngine.Empty();
            var metadata = new FakeStorageGabineteMetadataRepository([Column("ID")]);
            var sut = new RadicacionDocumentoOrigenIndexRepository(engine, metadata);

            var result = await sut.TryGetTrdHeredableAsync("RAD_ENTRADA", 991, "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.TechnicalError, result.Status);
            Assert.Equal("RADICACION_DOCUMENTO_ORIGEN_METADATA_INVALID", result.ErrorCode);
            Assert.Null(engine.LastOptions);
        }

        [Fact]
        public async Task TryGetTrdHeredableAsync_ShouldDifferentiateNotFoundFromTechnicalError()
        {
            var engine = FakeDapperCrudEngine.Empty();
            var metadata = new FakeStorageGabineteMetadataRepository([Column("ID"), Column("ID_AREA")]);
            var sut = new RadicacionDocumentoOrigenIndexRepository(engine, metadata);

            var result = await sut.TryGetTrdHeredableAsync("RAD_ENTRADA", 991, "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.NotFound, result.Status);
            Assert.Null(result.ErrorCode);
        }

        private static StoragePhysicalColumnMetadata Column(string name)
        {
            return new StoragePhysicalColumnMetadata
            {
                ColumnName = name,
                DataType = "int"
            };
        }

        private static void Set(object target, string propertyName, object? value)
        {
            target.GetType()
                .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
                .SetValue(target, value);
        }

        private sealed class FakeStorageGabineteMetadataRepository : IStorageGabineteMetadataRepository
        {
            private readonly IReadOnlyList<StoragePhysicalColumnMetadata> _columns;

            public FakeStorageGabineteMetadataRepository(IReadOnlyList<StoragePhysicalColumnMetadata> columns)
            {
                _columns = columns;
            }

            public int PhysicalColumnCalls { get; private set; }

            public Task<IReadOnlyList<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete.GabineteFieldMetadata>> GetFieldsAsync(
                string nombreGabinete,
                string alias)
            {
                throw new NotSupportedException();
            }

            public Task<IReadOnlyList<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete.GabineteFieldMetadata>> GetIndexableFieldsAsync(
                string nombreGabinete,
                string alias)
            {
                throw new NotSupportedException();
            }

            public Task<IReadOnlyList<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete.GabineteFieldMetadata>> GetVisibleFieldsAsync(
                string nombreGabinete,
                string alias)
            {
                throw new NotSupportedException();
            }

            public Task<IReadOnlyList<StoragePhysicalColumnMetadata>> GetPhysicalColumnsAsync(
                string nombreTabla,
                string alias)
            {
                PhysicalColumnCalls++;
                return Task.FromResult(_columns);
            }
        }

        private sealed class FakeDapperCrudEngine : IDapperCrudEngine
        {
            private Action<object>? _configureRow;

            public QueryOptions? LastOptions { get; private set; }

            public static FakeDapperCrudEngine Empty() => new();

            public void ConfigureRow(Action<object> configureRow)
            {
                _configureRow = configureRow;
            }

            public Task<QueryResult<T>> GetAllAsync<T>(QueryOptions option) where T : class
            {
                LastOptions = option;
                T? row = null;
                if (_configureRow != null)
                {
                    row = Activator.CreateInstance(typeof(T), nonPublic: true) as T;
                    _configureRow(row!);
                }

                return Task.FromResult(new QueryResult<T>
                {
                    Success = true,
                    Message = "YES",
                    ErrorMessage = "YES",
                    Data = row == null ? [] : [row]
                });
            }

            public QueryOptions CreateQuery() => new();

            public Task<QueryResult<int>> InsertBeginTrandAsync<T>(QueryOptions option, T entity, string usuario, IDbConnection conn, IDbTransaction trans, bool returnKey = true, string keyName = "") => throw new NotSupportedException();
            public Task<QueryResult<T>> GetAllBeginTransAsync<T>(QueryOptions option, IDbConnection conn, IDbTransaction trans, bool optionForUpdate) => throw new NotSupportedException();
            public Task<QueryResult<bool>> UpdateBeginTransAsync(QueryOptions option, IDbConnection conn, IDbTransaction trans, string usuario) => throw new NotSupportedException();
            public Task<QueryResult<int>> InsertAsync<T>(QueryOptions option, T entity, string usuario, bool returnKey = true) => throw new NotSupportedException();
            public Task<QueryResult<int>> InsertDynamicWithValidationAsync(QueryOptions option, string usuario, bool returnKey = false, string keyName = "") => throw new NotSupportedException();
            public Task<QueryResult<bool>> UpdateAsync<T>(QueryOptions option, T entity, string usuario) => throw new NotSupportedException();
            public Task<QueryResult<bool>> UpdateDynamicWithValidationAsync(QueryOptions option, string usuario) => throw new NotSupportedException();
            public Task<QueryResult<bool>> DeleteBeginTransAsync<T>(QueryOptions option, IDbConnection conn, IDbTransaction trans) => throw new NotSupportedException();
            public Task<QueryResult<bool>> DeleteAsync<T>(QueryOptions option) => throw new NotSupportedException();
        }
    }
}
