using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Query;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Regresiones controladas de identidad. No ejecutan Docker, SQL ni una E2E de negocio.
public sealed class ConsultaPreviaIdentidad492Tests
{
    [Fact]
    public async Task Fuente_HistoricaInactivaConservaTablaEIdentidadSinSelectorOperativo()
    {
        var conexiones = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        var resolver = new Mock<IResolucionDocumentoRadicacionRepository>(MockBehavior.Strict);
        var fuente = new FuenteDocumentalConsultaPreviaRepository(conexiones.Object, resolver.Object);
        var historica = new PlantillaDocumentalRadicacion
        {
            IdPlantilla = 69, Tabla = "documentos_salientes", Activa = false,
            Direccion = DireccionPlantillaRadicacion.Saliente
        };
        var plantilla = await fuente.AcreditarPlantillaConsultaPreviaAsync(69, "saliente", "DA",
            historica, "DA", new(), default);
        var consulta = Consulta();
        var identidad = await fuente.AcreditarIdentidadConsultaPreviaAsync(consulta, "DA", new(), default);
        Assert.Same(historica, plantilla);
        Assert.False(plantilla.Activa);
        Assert.Same(consulta.IdentidadResuelta, identidad);
        Assert.Equal(plantilla.Tabla, identidad.Tabla);
        Assert.Equal(plantilla.IdPlantilla, identidad.IdPlantilla);
        Assert.Empty(conexiones.Invocations);
        Assert.Empty(resolver.Invocations);
    }

    [Theory]
    [InlineData("alias")]
    [InlineData("plantilla")]
    [InlineData("documento")]
    [InlineData("consecutivo")]
    [InlineData("direccion")]
    [InlineData("tabla")]
    public async Task Detalle_IdentidadInternaContradictoriaNoAbreConexion(string contradiccion)
    {
        var conexiones = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        var resolver = new Mock<IResolucionDocumentoRadicacionRepository>(MockBehavior.Strict);
        var fuente = new FuenteDocumentalConsultaPreviaRepository(conexiones.Object, resolver.Object);
        var diagnostico = new DatabaseOperationDiagnostics();
        var query = new ConsultaPreviaRadicadoDetalleQuery
        {
            IdPlantilla = 69, Tipo = "saliente", Radicado = "0000001", AliasResuelto = contradiccion == "alias" ? "OTRO" : "DA",
            IdentidadResuelta = new()
            {
                IdPlantilla = contradiccion == "plantilla" ? 67 : 69,
                IdDocumento = contradiccion == "documento" ? 0 : 381,
                Consecutivo = contradiccion == "consecutivo" ? "1" : "0000001",
                Tabla = contradiccion == "tabla" ? "tabla;otra" : "documentos_salientes",
                Direccion = contradiccion == "direccion" ? DireccionPlantillaRadicacion.Entrante : DireccionPlantillaRadicacion.Saliente
            }
        };
        var fallo = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() =>
            fuente.AcreditarIdentidadConsultaPreviaAsync(query, "DA", diagnostico, default));
        Assert.Same(diagnostico, fallo.Diagnostic);
        Assert.EndsWith(contradiccion == "alias" ? "ContextoInvalido" : "IdentidadInconsistente", diagnostico.Operation);
        Assert.Empty(conexiones.Invocations);
        Assert.Empty(resolver.Invocations);
    }

    [Fact]
    public async Task Detalle_DosFilasNoSeleccionaUnaIdentidadArbitraria()
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.Setup(m => m.GetAllAsync<object>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<object> { Success = true, Data = [Fila("0000001"), Fila("0000001")] });
        var repo = new ConsultaPreviaRadicadoRepository(motor.Object, ConsultaPreviaDependenciasPrueba.CrearFuente());
        var fallo = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() =>
            repo.GetDetalleRadicadoAsync(Consulta(), "DA", "492:ambigua", default));
        Assert.EndsWith("ReferenciaAmbigua", fallo.Diagnostic.Operation);
        var llamada = Assert.Single(motor.Invocations);
        var consulta = Assert.IsType<QueryOptions>(llamada.Arguments[0]);
        Assert.Equal(2, consulta.Limit);
    }

    [Fact]
    public async Task Detalle_AusenciaPosteriorNoReutilizaCamposDeOtraLectura()
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.SetupSequence(m => m.GetAllAsync<object>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<object> { Success = true, Data = [Fila("0000001")] })
            .ReturnsAsync(new QueryResult<object> { Success = true, Data = [] });
        var repo = new ConsultaPreviaRadicadoRepository(motor.Object, ConsultaPreviaDependenciasPrueba.CrearFuente());
        Assert.True((await repo.GetDetalleRadicadoAsync(Consulta(), "DA", "492:existente", default)).Found);
        var ausente = await repo.GetDetalleRadicadoAsync(Consulta(), "DA", "492:ausente", default);
        Assert.False(ausente.Found);
        Assert.Empty(ausente.Campos);
        Assert.Equal("0000001", ausente.Radicado);
        Assert.Equal(2, motor.Invocations.Count);
    }

    private static Dictionary<string, object> Fila(string consecutivo) => new()
        { ["idRadicado"] = 381L, ["radicado"] = consecutivo, ["asunto"] = "valor controlado" };

    private static ConsultaPreviaRadicadoDetalleQuery Consulta() => new()
    {
        IdPlantilla = 69, Tipo = "saliente", Radicado = "0000001", AliasResuelto = "DA",
        IdentidadResuelta = new() { IdPlantilla = 69, IdDocumento = 381, Tabla = "documentos_salientes", Consecutivo = "0000001", Direccion = DireccionPlantillaRadicacion.Saliente },
        CamposPermitidos = [new() { NombreCampo = "Consecutivo_Rad", NombreCanonico = "radicado", Columna = "r.Consecutivo_Rad", Visible = true, Consultable = true }]
    };
}
