using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core;
using Microsoft.Extensions.Logging;
using System.Data;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitaEstructuraRespuestaIdTareaRepositoryTests
{
    [Fact]
    public async Task SolicitaEstructuraRespuestaIdTareaAsync_CuandoAliasEsVacio_RetornaValidacion()
    {
        var engine = new FakeDapperCrudEngine();
        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<SolicitaEstructuraRespuestaIdTareaRepository>.Instance;
        var repository = new SolicitaEstructuraRespuestaIdTareaRepository(engine, logger);

        var result = await repository.SolicitaEstructuraRespuestaIdTareaAsync(10, string.Empty);

        Assert.False(result.success);
        Assert.Equal("DefaultDbAlias requerido", result.message);
        Assert.NotNull(result.data);
        Assert.Empty(result.data);
        Assert.Equal(0, engine.GetAllCalls);
    }

    [Fact]
    public async Task SolicitaEstructuraRespuestaIdTareaAsync_CuandoIdEsInvalido_RetornaValidacion()
    {
        var engine = new FakeDapperCrudEngine();
        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<SolicitaEstructuraRespuestaIdTareaRepository>.Instance;
        var repository = new SolicitaEstructuraRespuestaIdTareaRepository(engine, logger);

        var result = await repository.SolicitaEstructuraRespuestaIdTareaAsync(0, "WF");

        Assert.False(result.success);
        Assert.Equal("IdTareaWf requerido", result.message);
        Assert.NotNull(result.data);
        Assert.Empty(result.data);
        Assert.Equal(0, engine.GetAllCalls);
    }

    [Fact]
    public async Task ActualizaIdTareaWfPorRadicadoAsync_CuandoRadicadoEsVacio_RetornaErrorTecnico()
    {
        var engine = new FakeDapperCrudEngine();
        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<SolicitaEstructuraRespuestaIdTareaRepository>.Instance;
        var repository = new SolicitaEstructuraRespuestaIdTareaRepository(engine, logger);

        var result = await repository.ActualizaIdTareaWfPorRadicadoAsync(10, " ", "WF");

        Assert.False(result.Success);
        Assert.Equal(0, result.RowsAffected);
        Assert.Equal("Radicado requerido", result.ErrorMessage);
    }

    [Fact]
    public async Task ActualizaIdTareaWfPorRadicadoAsync_CuandoUpdateEsExitoso_RetornaFilasAfectadas()
    {
        var engine = new FakeDapperCrudEngine
        {
            GetAllHandler = (rowType, _) => BuildCandidateResult(rowType, [101]),
            UpdateDynamicHandler = (_, _) => new QueryResult<bool>
            {
                Success = true,
                TotalRecords = 1,
                ErrorMessage = "YES",
                Message = "YES"
            }
        };

        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<SolicitaEstructuraRespuestaIdTareaRepository>.Instance;
        var repository = new SolicitaEstructuraRespuestaIdTareaRepository(engine, logger);

        var result = await repository.ActualizaIdTareaWfPorRadicadoAsync(99, "RAD-99", "WF");

        Assert.True(result.Success);
        Assert.Equal(1, result.RowsAffected);
        Assert.Equal(1, engine.UpdateDynamicCalls);
    }

    [Fact]
    public async Task ActualizaIdTareaWfPorRadicadoAsync_CuandoNoHayCandidatos_RetornaCeroYNoActualiza()
    {
        var engine = new FakeDapperCrudEngine
        {
            GetAllHandler = (rowType, _) => BuildCandidateResult(rowType, [])
        };

        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<SolicitaEstructuraRespuestaIdTareaRepository>.Instance;
        var repository = new SolicitaEstructuraRespuestaIdTareaRepository(engine, logger);

        var result = await repository.ActualizaIdTareaWfPorRadicadoAsync(50, "RAD-50", "WF");

        Assert.True(result.Success);
        Assert.Equal(0, result.RowsAffected);
        Assert.Equal(0, engine.UpdateDynamicCalls);
    }

    [Fact]
    public async Task ActualizaIdTareaWfPorRadicadoAsync_CuandoEngineFalla_RetornaErrorControlado()
    {
        var engine = new FakeDapperCrudEngine
        {
            GetAllHandler = (_, _) => throw new InvalidOperationException("db failure")
        };

        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<SolicitaEstructuraRespuestaIdTareaRepository>.Instance;
        var repository = new SolicitaEstructuraRespuestaIdTareaRepository(engine, logger);

        var result = await repository.ActualizaIdTareaWfPorRadicadoAsync(20, "RAD-20", "WF");

        Assert.False(result.Success);
        Assert.Equal(0, result.RowsAffected);
        Assert.Contains("db failure", result.ErrorMessage ?? string.Empty);
    }

    private static object BuildCandidateResult(Type rowType, int[] candidateIds)
    {
        var dataArray = Array.CreateInstance(rowType, candidateIds.Length);
        for (var i = 0; i < candidateIds.Length; i++)
        {
            var row = Activator.CreateInstance(rowType)!;
            rowType.GetProperty("IdRespuestaRadicado")!.SetValue(row, candidateIds[i]);
            dataArray.SetValue(row, i);
        }

        var queryResultType = typeof(QueryResult<>).MakeGenericType(rowType);
        var result = Activator.CreateInstance(queryResultType)!;
        queryResultType.GetProperty(nameof(QueryResult<object>.Success))!.SetValue(result, true);
        queryResultType.GetProperty(nameof(QueryResult<object>.Message))!.SetValue(result, "YES");
        queryResultType.GetProperty(nameof(QueryResult<object>.ErrorMessage))!.SetValue(result, "YES");
        queryResultType.GetProperty(nameof(QueryResult<object>.TotalRecords))!.SetValue(result, candidateIds.Length);
        queryResultType.GetProperty(nameof(QueryResult<object>.Data))!.SetValue(result, dataArray);

        return result;
    }

    private sealed class FakeDapperCrudEngine : IDapperCrudEngine
    {
        public Func<Type, QueryOptions, object>? GetAllHandler { get; init; }
        public Func<QueryOptions, string, QueryResult<bool>>? UpdateDynamicHandler { get; init; }
        public int UpdateDynamicCalls { get; private set; }
        public int GetAllCalls { get; private set; }

        public Task<QueryResult<T>> GetAllAsync<T>(QueryOptions option) where T : class
        {
            GetAllCalls++;
            if (GetAllHandler is null)
            {
                return Task.FromResult(new QueryResult<T>
                {
                    Success = true,
                    Message = "YES",
                    ErrorMessage = "YES",
                    Data = Array.Empty<T>(),
                    TotalRecords = 0
                });
            }

            return Task.FromResult((QueryResult<T>)GetAllHandler(typeof(T), option));
        }

        public Task<QueryResult<bool>> UpdateDynamicWithValidationAsync(QueryOptions option, string usuario)
        {
            UpdateDynamicCalls++;
            if (UpdateDynamicHandler is null)
            {
                return Task.FromResult(new QueryResult<bool>
                {
                    Success = true,
                    Message = "YES",
                    ErrorMessage = "YES",
                    TotalRecords = 1
                });
            }

            return Task.FromResult(UpdateDynamicHandler(option, usuario));
        }

        public QueryOptions CreateQuery() => new();
        public Task<QueryResult<int>> InsertBeginTrandAsync<T>(QueryOptions option, T entity, string usuario, IDbConnection conn, IDbTransaction trans, bool returnKey = true, string keyName = "") => throw new NotImplementedException();
        public Task<QueryResult<T>> GetAllBeginTransAsync<T>(QueryOptions option, IDbConnection conn, IDbTransaction trans, bool optionForUpdate) => throw new NotImplementedException();
        public Task<QueryResult<bool>> UpdateBeginTransAsync(QueryOptions option, IDbConnection conn, IDbTransaction trans, string usuario) => throw new NotImplementedException();
        public Task<QueryResult<int>> InsertAsync<T>(QueryOptions option, T entity, string usuario, bool returnKey = true) => throw new NotImplementedException();
        public Task<QueryResult<int>> InsertDynamicWithValidationAsync(QueryOptions option, string usuario, bool returnKey = false, string keyName = "") => throw new NotImplementedException();
        public Task<QueryResult<bool>> UpdateAsync<T>(QueryOptions option, T entity, string usuario) => throw new NotImplementedException();
        public Task<QueryResult<bool>> DeleteBeginTransAsync<T>(QueryOptions option, IDbConnection conn, IDbTransaction trans) => throw new NotImplementedException();
        public Task<QueryResult<bool>> DeleteAsync<T>(QueryOptions option) => throw new NotImplementedException();
    }
}
