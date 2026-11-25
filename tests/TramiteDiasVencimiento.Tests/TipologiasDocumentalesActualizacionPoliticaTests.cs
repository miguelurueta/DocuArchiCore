using System.Data;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionPoliticaTests
{
    [Theory]
    [InlineData(true, 0, false)]
    [InlineData(true, 1, true)]
    [InlineData(false, 0, false)]
    [InlineData(false, 1, true)]
    public async Task Politica_unica_se_lee_en_transaccion_y_direccion_acreditadas(bool entrante, int valor, bool esperado)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var conexion = Mock.Of<IDbConnection>();
        var transaccion = Mock.Of<IDbTransaction>();
        QueryOptions? consulta = null;
        motor.Setup(x => x.GetAllBeginTransAsync<PoliticaRetiradaTipologiaRow>(It.IsAny<QueryOptions>(), conexion, transaccion, true))
            .Callback<QueryOptions, IDbConnection, IDbTransaction, bool>((opciones, _, _, _) => consulta = opciones)
            .ReturnsAsync(new QueryResult<PoliticaRetiradaTipologiaRow> { Success = true, Data = [new() { IdConfiguracion = 7, ExigeTipologia = valor }] });
        var resultado = await new PoliticaRetiradaTipologiaRepository(motor.Object)
            .ConsultarExigenciaTipologiaAsync(15, entrante, conexion, transaccion, default);
        Assert.Equal(esperado, resultado);
        Assert.Equal(2, consulta!.Limit);
        Assert.Equal(QueryLockMode.ForUpdate, consulta.LockMode);
        Assert.Equal(15L, Assert.Single(consulta.Filters).Value);
        Assert.Equal(entrante ? "tipo_doc_entrante_id_Tipo_Doc_Entrante" : "tipo_doc_saliente_id_Tip_Doc_Saliente", Assert.Single(consulta.Filters).Key);
        motor.VerifyAll();
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 0)]
    [InlineData(1, null)]
    [InlineData(1, -1)]
    [InlineData(1, 2)]
    public async Task Ausencia_multiplicidad_y_valor_desconocido_nunca_permiten_retirar(int cantidad, int? valor)
    {
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllBeginTransAsync<PoliticaRetiradaTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<PoliticaRetiradaTipologiaRow>
            {
                Success = true, Data = Enumerable.Range(1, cantidad).Select(id => new PoliticaRetiradaTipologiaRow { IdConfiguracion = id, ExigeTipologia = valor })
            });
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            new PoliticaRetiradaTipologiaRepository(motor.Object).ConsultarExigenciaTipologiaAsync(15, true, Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default));
        Assert.Equal("TIPDOC-UPD-CONFIGURATION-INVALID", fallo.Codigo);
    }

    [Fact]
    public async Task Resultado_fallido_sin_excepcion_conserva_causa_interna_sin_inventar_codigo_tecnico()
    {
        var motor = new Mock<IDapperCrudEngine>();
        const string mensajePrivado = "SQL privado password=ejemplo_no_real";
        motor.Setup(x => x.GetAllBeginTransAsync<PoliticaRetiradaTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<PoliticaRetiradaTipologiaRow> { Success = false, ErrorCode = 500, ErrorMessage = mensajePrivado });
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            new PoliticaRetiradaTipologiaRepository(motor.Object).ConsultarExigenciaTipologiaAsync(15, true, Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default));
        Assert.Equal("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", fallo.Codigo);
        Assert.Equal(mensajePrivado, fallo.MensajeInterno);
        Assert.Equal("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", fallo.Message);
        Assert.Null(fallo.CodigoTecnico);
        Assert.Null(fallo.InnerException);
    }

    [Fact]
    public async Task Excepcion_original_y_cancelacion_no_se_convierten_en_false()
    {
        var motor = new Mock<IDapperCrudEngine>();
        var causa = new InvalidOperationException("diagnóstico interno");
        motor.Setup(x => x.GetAllBeginTransAsync<PoliticaRetiradaTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true)).ThrowsAsync(causa);
        var repositorio = new PoliticaRetiradaTipologiaRepository(motor.Object);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            repositorio.ConsultarExigenciaTipologiaAsync(15, false, Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default));
        Assert.Same(causa, fallo.InnerException);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repositorio.ConsultarExigenciaTipologiaAsync(15, false, Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), new CancellationToken(true)));
        motor.Verify(x => x.GetAllBeginTransAsync<PoliticaRetiradaTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true), Times.Once);
    }
}
