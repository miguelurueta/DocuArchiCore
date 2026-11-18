using System.Data;
using System.Reflection;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Acciones;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ConsultaPreviaAccionesIdentidadTests
{
    [Theory]
    [InlineData("RAD_ENTRANTE", 67, DireccionPlantillaRadicacion.Entrante)]
    [InlineData("RAD_SALIENTE", 69, DireccionPlantillaRadicacion.Saliente)]
    public async Task Lectura_ProyectaUnicamenteLaIdentidadResuelta(string tabla, int plantilla,
        DireccionPlantillaRadicacion direccion)
    {
        var identidad = Identidad(tabla, plantilla, direccion);
        var resolvedor = Resolvedor(identidad);
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        QueryOptions? capturada = null;
        motor.Setup(x => x.GetAllAsync<ConsultaPreviaRadicadoRelacionRadicadoModel>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => capturada = q)
            .ReturnsAsync(new QueryResult<ConsultaPreviaRadicadoRelacionRadicadoModel>
            {
                Success = true,
                Data = [Fila(plantilla)]
            });
        var repositorio = Repositorio(motor, resolvedor);

        var resultado = await repositorio.GetRadicadoAsync("RAD-PRUEBA", "DA", "req-prueba", default);

        Assert.NotNull(resultado);
        Assert.Same(identidad, resultado.IdentidadDocumental);
        Assert.Equal("DA", resultado.AliasDa);
        Assert.Equal(45, resultado.IdExpediente);
        Assert.Equal("EXP-PRUEBA", resultado.CodigoExpediente);
        Assert.Equal(tabla + " AS r", capturada!.TableName);
        Assert.Equal(2, capturada.Limit);
        Assert.Equal("DA", capturada.DefaultAlias);
        Assert.Equal(137L, capturada.RawParameters["idDocumento"]);
        Assert.Equal(plantilla, capturada.RawParameters["idPlantilla"]);
        Assert.Equal("RAD-PRUEBA", capturada.RawParameters["radicado"]);
        Assert.Contains("r.id_Radicado = @idDocumento", capturada.SubQuery);
        Assert.Contains("r.System_Plantilla_Radicado_id_Plantilla = @idPlantilla", capturada.SubQuery);
        Assert.Contains("r.Consecutivo_Rad = @radicado", capturada.SubQuery);
        Assert.DoesNotContain("Tipo_radicado_plantilla", capturada.SubQuery);
    }

    [Fact]
    public async Task AusenciaEnIndice_DevuelveNuloSinConsultarTablaFija()
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var resolvedor = Resolvedor(null, MotivoResolucionDocumental.ReferenciaNoEncontrada);
        var resultado = await Repositorio(motor, resolvedor).GetRadicadoAsync("RAD-PRUEBA", "DA", "req", default);
        Assert.Null(resultado);
        motor.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(MotivoResolucionDocumental.ReferenciaAmbigua)]
    [InlineData(MotivoResolucionDocumental.ReferenciaHuerfana)]
    [InlineData(MotivoResolucionDocumental.IdentidadInconsistente)]
    public async Task RechazoDelResolvedor_FallaCerradoSinProyeccion(MotivoResolucionDocumental motivo)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() =>
            Repositorio(motor, Resolvedor(null, motivo)).GetRadicadoAsync("RAD-PRUEBA", "DA", "req", default));
        Assert.Equal("consulta-previa-accion-documental-" + motivo, error.Diagnostic.Operation);
        Assert.True(error.Diagnostic.Failed);
        motor.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task ProyeccionDesaparecidaDuplicadaOContradictoria_NoDevuelveOtraFila(int variante)
    {
        var motor = new Mock<IDapperCrudEngine>();
        var filas = variante == 0 ? Array.Empty<ConsultaPreviaRadicadoRelacionRadicadoModel>()
            : variante == 2 ? new[] { Fila(), Fila() } : new[] { Fila(99) };
        motor.Setup(x => x.GetAllAsync<ConsultaPreviaRadicadoRelacionRadicadoModel>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<ConsultaPreviaRadicadoRelacionRadicadoModel> { Success = true, Data = filas });
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() =>
            Repositorio(motor, Resolvedor(Identidad())).GetRadicadoAsync("RAD-PRUEBA", "DA", "req", default));
        Assert.Equal("consulta-previa-accion-documental-IdentidadInconsistente", error.Diagnostic.Operation);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FalloSinLanzar_ConservaCausaInternaSinConvertirMensajesEnExcepcion(bool conCausa)
    {
        var causa = conCausa ? new InvalidOperationException("password=secreto; SQL sensible") : null;
        var fallido = new QueryResult<ConsultaPreviaRadicadoRelacionRadicadoModel>
        {
            Success = false, ErrorMessage = "password=secreto; SQL sensible", Message = "proveedor"
        };
        typeof(QueryResult<ConsultaPreviaRadicadoRelacionRadicadoModel>)
            .GetProperty("Cause", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(fallido, causa);
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllAsync<ConsultaPreviaRadicadoRelacionRadicadoModel>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(fallido);
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() =>
            Repositorio(motor, Resolvedor(Identidad())).GetRadicadoAsync("RAD-PRUEBA", "DA", "req", default));
        Assert.True(error.Diagnostic.Failed);
        Assert.Same(causa, error.Diagnostic.Cause);
        Assert.Same(causa, error.InnerException);
        Assert.DoesNotContain("secreto", error.Message);
    }

    [Theory]
    [InlineData("rad_gestion; DELETE FROM x")]
    [InlineData("otra.tabla")]
    [InlineData("")]
    public async Task IdentificadorNoAcreditable_NoLlegaAlMotor(string tabla)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() =>
            Repositorio(motor, Resolvedor(Identidad(tabla))).GetRadicadoAsync("RAD-PRUEBA", "DA", "req", default));
        motor.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CancelacionAntesDeResolver_NoEjecutaDependencias()
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var resolvedor = new Mock<IResolucionDocumentoRadicacionRepository>(MockBehavior.Strict);
        using var cancelacion = new CancellationTokenSource(); cancelacion.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Repositorio(motor, resolvedor).GetRadicadoAsync("RAD-PRUEBA", "DA", "req", cancelacion.Token));
        motor.VerifyNoOtherCalls();resolvedor.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CancelacionTrasResolver_NoEjecutaProyeccion()
    {
        using var cancelacion = new CancellationTokenSource();
        var resolvedor = Resolvedor(Identidad(), alResolver: cancelacion.Cancel);
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Repositorio(motor, resolvedor).GetRadicadoAsync("RAD-PRUEBA", "DA", "req", cancelacion.Token));
        motor.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DependenciaAusente_FallaCerradoSinUsarTablaHistorica()
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repositorio = new ConsultaPreviaRadicadoActionRepository(motor.Object, Mock.Of<IDbConnectionFactory>());
        await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() =>
            repositorio.GetRadicadoAsync("RAD-PRUEBA", "DA", "req", default));
        motor.VerifyNoOtherCalls();
    }

    private static ConsultaPreviaRadicadoActionRepository Repositorio(Mock<IDapperCrudEngine> motor,
        Mock<IResolucionDocumentoRadicacionRepository> resolvedor)
        => new(motor.Object, Mock.Of<IDbConnectionFactory>(), resolvedor.Object);

    private static IdentidadDocumentalRadicacion Identidad(string tabla = "RAD_ENTRANTE", int plantilla = 67,
        DireccionPlantillaRadicacion direccion = DireccionPlantillaRadicacion.Entrante)
        => new() { Tabla = tabla, IdPlantilla = plantilla, IdDocumento = 137, Consecutivo = "RAD-PRUEBA", Direccion = direccion };

    private static ConsultaPreviaRadicadoRelacionRadicadoModel Fila(int plantilla = 67)
        => new() { Found = true, IdRadicado = 137, IdPlantilla = plantilla, Radicado = "RAD-PRUEBA", IdExpediente = 45, CodigoExpediente = "EXP-PRUEBA" };

    private static Mock<IResolucionDocumentoRadicacionRepository> Resolvedor(IdentidadDocumentalRadicacion? identidad,
        MotivoResolucionDocumental motivo = MotivoResolucionDocumental.Ninguno, Action? alResolver = null)
    {
        var mock = new Mock<IResolucionDocumentoRadicacionRepository>(MockBehavior.Strict);
        mock.Setup(x => x.ConsultarIdentidadDocumentoRadicacionAsync("RAD-PRUEBA", "DA",
                It.IsAny<DatabaseOperationDiagnostics>(), null, null, null, null, false, It.IsAny<CancellationToken>()))
            .Callback(() => alResolver?.Invoke())
            .ReturnsAsync(new ResultadoResolucionDocumental<IdentidadDocumentalRadicacion> { Valor = identidad, Motivo = motivo });
        return mock;
    }
}
