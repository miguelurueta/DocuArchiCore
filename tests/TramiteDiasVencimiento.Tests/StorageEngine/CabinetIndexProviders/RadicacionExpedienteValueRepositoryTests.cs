using System.Data;
using System.Reflection;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests.StorageEngine.CabinetIndexProviders
{
    public sealed class RadicacionExpedienteValueRepositoryTests
    {
        [Fact]
        public async Task TryGetTrdHeredableAsync_ShouldReturnFoundFromExpedienteArchivo()
        {
            var engine = FakeDapperCrudEngine.Success(row =>
            {
                Set(row, "IdExpediente", 57L);
                Set(row, "IdArea", 12);
                Set(row, "NombreArea", " Gestion ");
                Set(row, "IdSerie", 34);
                Set(row, "NombreSerie", "Contratos");
                Set(row, "IdSubSerie", 56);
                Set(row, "NombreSubSerie", "Prestacion");
            });
            var sut = new RadicacionExpedienteValueRepository(engine);

            var result = await sut.TryGetTrdHeredableAsync(57, "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.Found, result.Status);
            Assert.True(result.Found);
            Assert.Equal(12, result.IdArea);
            Assert.Equal("Gestion", result.NombreArea);
            Assert.Equal(34, result.IdSerie);
            Assert.Equal(56, result.IdSubSerie);
            Assert.Equal("expediente_archivo", engine.LastOptions!.TableName);
            Assert.Equal(57L, engine.LastOptions.Filters["ID_EXPEDIENTE"]);
        }

        [Fact]
        public async Task TryGetTrdHeredableAsync_ShouldReturnNotFoundWhenNoRows()
        {
            var sut = new RadicacionExpedienteValueRepository(FakeDapperCrudEngine.Empty());

            var result = await sut.TryGetTrdHeredableAsync(57, "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.NotFound, result.Status);
            Assert.False(result.Found);
            Assert.NotEmpty(result.Warnings);
        }

        [Fact]
        public async Task TryGetTrdHeredableAsync_ShouldReturnInvalidInputWithoutQuery()
        {
            var engine = FakeDapperCrudEngine.Empty();
            var sut = new RadicacionExpedienteValueRepository(engine);

            var result = await sut.TryGetTrdHeredableAsync(0, "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.InvalidInput, result.Status);
            Assert.Null(engine.LastOptions);
        }

        [Fact]
        public async Task TryGetTrdHeredableAsync_ShouldDifferentiateTechnicalError()
        {
            var sut = new RadicacionExpedienteValueRepository(
                FakeDapperCrudEngine.Failure("db unavailable"));

            var result = await sut.TryGetTrdHeredableAsync(57, "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.TechnicalError, result.Status);
            Assert.Equal("RADICACION_EXPEDIENTE_TRD_QUERY_FAILED", result.ErrorCode);
            Assert.Equal("db unavailable", result.ErrorMessage);
        }

        private static void Set(object target, string propertyName, object? value)
        {
            target.GetType()
                .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
                .SetValue(target, value);
        }

        private sealed class FakeDapperCrudEngine : IDapperCrudEngine
        {
            private readonly Func<Type, object?> _rowFactory;
            private readonly bool _success;
            private readonly string _message;

            private FakeDapperCrudEngine(Func<Type, object?> rowFactory, bool success, string message)
            {
                _rowFactory = rowFactory;
                _success = success;
                _message = message;
            }

            public QueryOptions? LastOptions { get; private set; }

            public static FakeDapperCrudEngine Success(Action<object> configureRow)
            {
                return new FakeDapperCrudEngine(type =>
                {
                    var row = Activator.CreateInstance(type, nonPublic: true)!;
                    configureRow(row);
                    return row;
                }, true, "YES");
            }

            public static FakeDapperCrudEngine Empty()
            {
                return new FakeDapperCrudEngine(_ => null, true, "YES");
            }

            public static FakeDapperCrudEngine Failure(string message)
            {
                return new FakeDapperCrudEngine(_ => null, false, message);
            }

            public Task<QueryResult<T>> GetAllAsync<T>(QueryOptions option) where T : class
            {
                LastOptions = option;
                var row = _rowFactory(typeof(T)) as T;
                return Task.FromResult(new QueryResult<T>
                {
                    Success = _success,
                    Message = _message,
                    ErrorMessage = _success ? "YES" : _message,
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
