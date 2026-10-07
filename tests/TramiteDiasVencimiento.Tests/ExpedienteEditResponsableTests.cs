using System.Data;
using System.Reflection;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteEditResponsableTests
{
    [Fact]
    public async Task GetForEdit_IdentificacionActivaUnica_ConservaIdResponsable()
    {
        var engine = new EditFakeCrudEngine(" 9001 ", [77]);
        var repository = CreateRepository(engine);

        var result = await repository.GetForEditAsync(12, "DA", CancellationToken.None);

        Assert.Equal(77, result?.IdResponsable);
        Assert.Equal("remit_dest_interno", engine.ResponsibleQuery?.TableName);
        Assert.Equal("9001", engine.ResponsibleQuery?.Filters["IDENTIFICACION"]);
        Assert.Equal(1, engine.ResponsibleQuery?.Filters["Estado_Usuario"]);
        Assert.Equal(2, engine.ResponsibleQuery?.Limit);
    }

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 77, 88 })]
    public async Task GetForEdit_SinCoincidenciaUnica_NoInventaIdResponsable(int[] ids)
    {
        var result = await CreateRepository(new EditFakeCrudEngine("9001", ids))
            .GetForEditAsync(12, "DA", CancellationToken.None);

        Assert.Null(result?.IdResponsable);
        Assert.Equal("9001", result?.IdentificacionResponsable);
    }

    private static ExpedienteWriteRepository CreateRepository(IDapperCrudEngine engine) =>
        new(engine, Mock.Of<IDapperCrudTransactionalEngine>(), Mock.Of<IDbConnectionFactory>());

    private sealed class EditFakeCrudEngine(string? identification, IReadOnlyList<int> responsibleIds)
        : IDapperCrudEngine
    {
        public QueryOptions? ResponsibleQuery { get; private set; }

        public Task<QueryResult<T>> GetAllAsync<T>(QueryOptions option) where T : class
        {
            var rows = new List<T>();
            if (option.TableName == "expediente_archivo")
            {
                var row = Create<T>();
                Set(row, "IdExpediente", 12);
                Set(row, "CodigoUnico", "EXP-12");
                Set(row, "IdUsuarioGestion", 7);
                Set(row, "IdentificacionResponsable", identification);
                rows.Add(row);
            }
            else if (option.TableName == "remit_dest_interno")
            {
                ResponsibleQuery = option;
                foreach (var id in responsibleIds)
                {
                    var row = Create<T>();
                    Set(row, "IdResponsable", id);
                    rows.Add(row);
                }
            }
            return Task.FromResult(new QueryResult<T> { Success = true, Data = rows });
        }

        private static T Create<T>() where T : class =>
            (T)Activator.CreateInstance(typeof(T), nonPublic: true)!;

        private static void Set<T>(T target, string property, object? value) where T : class =>
            typeof(T).GetProperty(property, BindingFlags.Public | BindingFlags.Instance)!.SetValue(target, value);

        public Task<QueryResult<T>> GetAllBeginTransAsync<T>(QueryOptions o, IDbConnection c, IDbTransaction t, bool f) => throw new NotSupportedException();
        public Task<QueryResult<int>> InsertBeginTrandAsync<T>(QueryOptions o, T e, string u, IDbConnection c, IDbTransaction t, bool r = true, string k = "") => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateBeginTransAsync(QueryOptions o, IDbConnection c, IDbTransaction t, string u) => throw new NotSupportedException();
        public Task<QueryResult<int>> InsertAsync<T>(QueryOptions o, T e, string u, bool r = true) => throw new NotSupportedException();
        public Task<QueryResult<int>> InsertDynamicWithValidationAsync(QueryOptions o, string u, bool r = false, string k = "") => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateAsync<T>(QueryOptions o, T e, string u) => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateDynamicWithValidationAsync(QueryOptions o, string u) => throw new NotSupportedException();
        public Task<QueryResult<bool>> DeleteBeginTransAsync<T>(QueryOptions o, IDbConnection c, IDbTransaction t) => throw new NotSupportedException();
        public Task<QueryResult<bool>> DeleteAsync<T>(QueryOptions o) => throw new NotSupportedException();
        public QueryOptions CreateQuery() => new();
    }
}
