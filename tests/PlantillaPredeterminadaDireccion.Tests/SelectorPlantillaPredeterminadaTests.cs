using System.Data;
using System.Text.Json;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using Moq;
using Xunit;

namespace PlantillaPredeterminadaDireccion.Tests;

public sealed class SelectorPlantillaPredeterminadaTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(3)]
    public async Task DireccionDesconocidaSeRechazaSinConsultar(int valor)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var resultado = await new SystemPlantillaRadicadoR(motor.Object)
            .ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", (DireccionPlantillaRadicacion)valor);
        Assert.False(resultado.success);
        Assert.Equal("PLANTILLA_DIRECCION_INVALIDA", resultado.meta!.Metadata!["TechnicalCode"]);
        motor.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(DireccionPlantillaRadicacion.Entrante, "RADICACION ENTRANTE")]
    [InlineData(DireccionPlantillaRadicacion.Saliente, "RADICACION SALIENTE")]
    public async Task ConsultaExigeDireccionYEstadoSinFiltrarMarca(DireccionPlantillaRadicacion direccion, string tipo)
    {
        QueryOptions? opciones = null;
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllAsync<SystemPlantillaRadicado>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => opciones = q)
            .ReturnsAsync(new QueryResult<SystemPlantillaRadicado> { Success = true, Data = [Plantilla(11, tipo)] });

        var resultado = await new SystemPlantillaRadicadoR(motor.Object)
            .ConsultarPlantillaPredeterminadaPorDireccionAsync("DA_AUTENTICADO", direccion);

        Assert.True(resultado.success);
        Assert.Equal(11, resultado.data.id_Plantilla);
        Assert.Equal("YES", resultado.message);
        Assert.Equal("DA_AUTENTICADO", opciones!.DefaultAlias);
        Assert.Equal("system_plantilla_radicado", opciones.TableName);
        Assert.Equal(2, opciones.Limit);
        Assert.Equal(1, opciones.Filters["Estado_Plantilla"]);
        Assert.Single(opciones.Filters);
        Assert.Equal(tipo, opciones.RawParameters["direccionPlantilla"]);
        Assert.Equal("AND UPPER(TRIM(Tipo_Plantilla)) = @direccionPlantilla", Assert.Single(opciones.RawConditions));
        Assert.Empty(opciones.OrderByFields);
        Assert.DoesNotContain("util_default_radicado", string.Join(" ", opciones.RawConditions));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task DosActivasSeRechazanAunqueUnaSolaEsteMarcada(int segundaMarca)
    {
        var segunda = Plantilla(999);
        segunda.util_default_radicado = segundaMarca;
        var motor = MotorConFilas(Plantilla(11), segunda);
        var resultado = await new SystemPlantillaRadicadoR(motor.Object)
            .ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante);
        Assert.False(resultado.success);
        Assert.Null(resultado.data);
        Assert.Equal("PLANTILLA_ACTIVAS_MULTIPLES", resultado.meta!.Metadata!["TechnicalCode"]);
    }

    [Fact]
    public async Task SinActivaNoDevuelveExitoVacio()
    {
        var resultado = await new SystemPlantillaRadicadoR(MotorConFilas().Object)
            .ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante);
        Assert.False(resultado.success);
        Assert.Equal("PLANTILLA_SIN_ACTIVA", resultado.meta!.Metadata!["TechnicalCode"]);
    }

    [Fact]
    public async Task UnicaActivaSinMarcaSeRechaza()
    {
        var fila = Plantilla(11);
        fila.util_default_radicado = 0;
        var resultado = await new SystemPlantillaRadicadoR(MotorConFilas(fila).Object)
            .ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante);
        Assert.False(resultado.success);
        Assert.Equal("PLANTILLA_MARCA_INCOHERENTE", resultado.meta!.Metadata!["TechnicalCode"]);
    }

    [Theory]
    [InlineData("otra tabla")]
    [InlineData("rad_gestion;DROP TABLE x")]
    [InlineData("`rad_gestion`")]
    [InlineData("")]
    public async Task MetadataInvalidaSeRechazaSinDevolverTabla(string tabla)
    {
        var fila = Plantilla(11);
        fila.Nombre_Plantilla_Radicado = tabla;
        var resultado = await new SystemPlantillaRadicadoR(MotorConFilas(fila).Object)
            .ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante);
        Assert.False(resultado.success);
        Assert.Equal("PLANTILLA_METADATA_INVALIDA", resultado.meta!.Metadata!["TechnicalCode"]);
        Assert.Null(resultado.data);
        Assert.DoesNotContain("DROP TABLE", JsonSerializer.Serialize(resultado));
    }

    [Fact]
    public async Task FalloSinExcepcionPreservaEstadoSinPublicarMensajeProveedor()
    {
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllAsync<SystemPlantillaRadicado>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<SystemPlantillaRadicado>
            { Success = false, ErrorMessage = "password=secreto; SELECT * FROM documento", Message = "C:\\datos\\secreto" });
        var diagnostico = new DatabaseOperationDiagnostics();
        var resultado = await new SystemPlantillaRadicadoR(motor.Object)
            .ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante, diagnostico);
        Assert.False(resultado.success);
        Assert.True(diagnostico.Failed);
        Assert.Null(diagnostico.Cause);
        Assert.Equal("PLANTILLA_CONSULTA_SIN_CAUSA_TECNICA", resultado.meta!.Metadata!["TechnicalCode"]);
        var json = JsonSerializer.Serialize(resultado);
        Assert.DoesNotContain("secreto", json);
        Assert.DoesNotContain("SELECT", json);
        Assert.DoesNotContain("C:\\datos", json);
    }

    [Fact]
    public async Task ExcepcionConservaLaMismaCausaYPublicaSoloDiagnosticoControlado()
    {
        var causa = new TimeoutException("password=secreto; /documentos/privados");
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllAsync<SystemPlantillaRadicado>(It.IsAny<QueryOptions>())).ThrowsAsync(causa);
        var diagnostico = new DatabaseOperationDiagnostics();
        var resultado = await new SystemPlantillaRadicadoR(motor.Object)
            .ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante, diagnostico);
        Assert.Same(causa, diagnostico.Cause);
        Assert.Equal("read-da-template", diagnostico.Operation);
        Assert.Equal("PLANTILLA_CONSULTA_TIMEOUT", resultado.meta!.Metadata!["TechnicalCode"]);
        Assert.DoesNotContain("secreto", JsonSerializer.Serialize(resultado));
        Assert.DoesNotContain("privados", JsonSerializer.Serialize(resultado));
    }

    [Fact]
    public async Task RevalidacionUsaConexionTransaccionYBloqueoDelLlamador()
    {
        var conexion = new Mock<IDbConnection>();
        conexion.SetupGet(x => x.State).Returns(ConnectionState.Open);
        var transaccion = new Mock<IDbTransaction>();
        transaccion.SetupGet(x => x.Connection).Returns(conexion.Object);
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.Setup(x => x.GetAllBeginTransAsync<SystemPlantillaRadicado>(
                It.Is<QueryOptions>(q => q.Limit == 2 && q.LockMode == QueryLockMode.ForUpdate
                    && !q.Filters.ContainsKey("util_default_radicado")), conexion.Object, transaccion.Object, true))
            .ReturnsAsync(new QueryResult<SystemPlantillaRadicado> { Success = true, Data = [Plantilla(11)] });

        var resultado = await new SystemPlantillaRadicadoR(motor.Object)
            .RevalidarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante, 11,
                conexion.Object, transaccion.Object);
        Assert.True(resultado.success);
        motor.Verify(x => x.GetAllAsync<SystemPlantillaRadicado>(It.IsAny<QueryOptions>()), Times.Never);
        transaccion.Verify(x => x.Commit(), Times.Never);
        transaccion.Verify(x => x.Rollback(), Times.Never);
        conexion.Verify(x => x.Dispose(), Times.Never);
    }

    [Fact]
    public async Task RevalidacionNoSustituyeIdentidadEsperada()
    {
        var conexion = new Mock<IDbConnection>();
        conexion.SetupGet(x => x.State).Returns(ConnectionState.Open);
        var transaccion = new Mock<IDbTransaction>();
        transaccion.SetupGet(x => x.Connection).Returns(conexion.Object);
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllBeginTransAsync<SystemPlantillaRadicado>(It.IsAny<QueryOptions>(), conexion.Object, transaccion.Object, true))
            .ReturnsAsync(new QueryResult<SystemPlantillaRadicado> { Success = true, Data = [Plantilla(22)] });
        var resultado = await new SystemPlantillaRadicadoR(motor.Object)
            .RevalidarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante, 11,
                conexion.Object, transaccion.Object);
        Assert.False(resultado.success);
        Assert.Null(resultado.data);
        Assert.Equal("PLANTILLA_SELECCION_CAMBIO", resultado.meta!.Metadata!["TechnicalCode"]);
    }

    private static Mock<IDapperCrudEngine> MotorConFilas(params SystemPlantillaRadicado[] filas)
    {
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllAsync<SystemPlantillaRadicado>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<SystemPlantillaRadicado> { Success = true, Data = filas });
        return motor;
    }

    private static SystemPlantillaRadicado Plantilla(int id, string tipo = "RADICACION ENTRANTE")
        => new() { id_Plantilla = id, Nombre_Plantilla_Radicado = "rad_prueba_" + id,
            Tipo_Plantilla = tipo, Estado_Plantilla = 1, util_default_radicado = 1 };
}
