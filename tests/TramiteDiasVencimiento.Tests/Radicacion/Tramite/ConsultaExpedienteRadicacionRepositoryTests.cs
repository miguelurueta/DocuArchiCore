using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ConsultaExpedienteRadicacionRepositoryTests
{
    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public async Task ConsultaMinimaConservaIdentidadCodigoYEstadoSinLeerDatosPersonales(int estado)
    {
        QueryOptions? consulta = null; var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(r => r.GetAllAsync<ExpedienteDetalleDto>(It.IsAny<QueryOptions>())).Callback<QueryOptions>(q => consulta = q)
            .ReturnsAsync(new QueryResult<ExpedienteDetalleDto> { Success = true, Data = [new() { IdExpediente = 90, CodigoUnico = "EXP-90", EstadoExpediente = estado }] });
        var diagnostico = new DatabaseOperationDiagnostics();
        var respuesta = await new ExpedienteRepository(engine.Object).ConsultarExpedienteParaRadicacionAsync(90, "alias-autenticado", diagnostico);
        Assert.True(respuesta.success); Assert.False(diagnostico.Failed); Assert.Equal(estado, respuesta.data!.EstadoExpediente);
        Assert.Equal("alias-autenticado", consulta!.DefaultAlias); Assert.Equal("expediente_archivo", consulta.TableName);
        Assert.Equal(90, consulta.Filters["ID_EXPEDIENTE"]); Assert.Equal(2, consulta.Limit);
        Assert.Equal(new[] { "ID_EXPEDIENTE AS IdExpediente", "CODIGO_UNICO AS CodigoUnico", "ESTADO_EXPEDIENTE AS EstadoExpediente" }, consulta.Columns);
        engine.Verify(r => r.GetAllAsync<ExpedienteDetalleDto>(It.IsAny<QueryOptions>()), Times.Once); engine.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ConsultaMinimaDistingueAusenciaDeFallo()
    {
        var engine = new Mock<IDapperCrudEngine>(); engine.Setup(r => r.GetAllAsync<ExpedienteDetalleDto>(It.IsAny<QueryOptions>())).ReturnsAsync(new QueryResult<ExpedienteDetalleDto> { Success = true });
        var d = new DatabaseOperationDiagnostics(); var r = await new ExpedienteRepository(engine.Object).ConsultarExpedienteParaRadicacionAsync(90, "DA", d);
        Assert.True(r.success); Assert.Null(r.data); Assert.False(d.Failed);
    }

    [Theory]
    [InlineData("exception")] [InlineData("cause")] [InlineData("no-cause")] [InlineData("ambiguous")]
    public async Task ConsultaMinimaConservaFalloRealSinPublicarlo(string caso)
    {
        var engine = new Mock<IDapperCrudEngine>(); var causa = new TimeoutException("password=private-sql-expediente SELECT private");
        var setup = engine.Setup(r => r.GetAllAsync<ExpedienteDetalleDto>(It.IsAny<QueryOptions>()));
        if (caso == "exception") setup.ThrowsAsync(causa);
        else
        {
            var resultado = new QueryResult<ExpedienteDetalleDto>
            { Success = caso == "ambiguous", ErrorMessage = "private-sql-expediente", Data = caso == "ambiguous" ? [new(), new()] : [] };
            if (caso == "cause") typeof(QueryResult<ExpedienteDetalleDto>).GetProperty("Cause", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(resultado, causa);
            setup.ReturnsAsync(resultado);
        }
        var d = new DatabaseOperationDiagnostics(); var r = await new ExpedienteRepository(engine.Object).ConsultarExpedienteParaRadicacionAsync(90, "DA", d);
        Assert.False(r.success); Assert.True(d.Failed); Assert.Equal("read-expediente-radicacion", d.Operation);
        Assert.Same(caso is "exception" or "cause" ? causa : null, d.Cause);
        Assert.DoesNotContain("private-sql-expediente", System.Text.Json.JsonSerializer.Serialize(r));
    }
}
