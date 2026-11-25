using System.Data;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionExpedienteTests
{
    [Fact]
    public async Task Sin_vinculos_no_bloquea_ni_consulta_o_crea_expediente_XML()
    {
        var motor = CrearMotor([], []);
        var resultado = await Resolver(motor);
        Assert.Empty(resultado);
        Assert.Single(motor.Invocations);
    }

    [Fact]
    public async Task Union_directo_e_indice_comprueba_ambos_sin_descartar_el_directo()
    {
        var motor = CrearMotor([Indice(20)], [Expediente(10), Expediente(20)]);
        var resultado = await Resolver(motor, 10);
        Assert.Equal(new long[] { 10, 20 }, resultado.Select(x => x.IdExpediente));
        Assert.True(resultado[0].TieneVinculoDirecto);
        Assert.Null(resultado[0].Indice);
        Assert.False(resultado[1].TieneVinculoDirecto);
        Assert.NotNull(resultado[1].Indice);
        Assert.All(resultado, x => { Assert.False(x.AplicaXml); Assert.Null(x.RutaXml); });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(null)]
    public async Task Cualquier_expediente_no_disponible_bloquea(int? estado)
    {
        var motor = CrearMotor([Indice(20)], [Expediente(10), Expediente(20, estado)]);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(motor, 10));
        Assert.Equal("TIPDOC-UPD-EXPEDIENTE-UNAVAILABLE", fallo.Codigo);
    }

    [Fact]
    public async Task Referencia_directa_positiva_rota_no_equivale_a_sin_expediente()
    {
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(CrearMotor([], []), 999));
        Assert.Equal("TIPDOC-UPD-RELATION-INCONSISTENT", fallo.Codigo);
    }

    [Fact]
    public async Task Indices_duplicados_no_se_deduplican_para_ocultar_inconsistencia()
    {
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            Resolver(CrearMotor([Indice(20), Indice(20, 2)], [Expediente(20)])));
        Assert.Equal("TIPDOC-UPD-RELATION-INCONSISTENT", fallo.Codigo);
    }

    [Fact]
    public async Task XML_aplicable_requiere_indice_existente_y_configuracion_unica_sin_escritura_fisica()
    {
        var rutaBase = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "scrum500-solo-resolucion", Guid.NewGuid().ToString("N")));
        var motor = CrearMotor([Indice(20)], [Expediente(20, electronico: 2, disco: 1)], [new() { Disco = 1, Ruta = rutaBase }]);
        var resultado = Assert.Single(await Resolver(motor));
        Assert.True(resultado.AplicaXml);
        Assert.Equal(Path.Combine(rutaBase, "000000001", "000000020.xml"), resultado.RutaXml);
        Assert.False(Directory.Exists(rutaBase));
    }

    [Fact]
    public async Task XML_aplicable_sin_indice_no_lo_inserta_implicitamente()
    {
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            Resolver(CrearMotor([], [Expediente(20, electronico: 2, disco: 1)]), 20));
        Assert.Equal("TIPDOC-UPD-RELATION-INCONSISTENT", fallo.Codigo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task Ruta_XML_ausente_o_multiple_no_toma_First(int cantidad)
    {
        var rutas = Enumerable.Repeat(new RutaExpedienteTipologiaRow { Disco = 1, Ruta = Path.GetTempPath() }, cantidad).ToArray();
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            Resolver(CrearMotor([Indice(20)], [Expediente(20, electronico: 2, disco: 1)], rutas)));
        Assert.Equal("TIPDOC-UPD-CONFIGURATION-INVALID", fallo.Codigo);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(3)]
    public async Task Estado_electronico_desconocido_no_omite_XML_por_defecto(int? estado)
    {
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            Resolver(CrearMotor([Indice(20)], [Expediente(20, electronico: estado)])));
        Assert.Equal("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", fallo.Codigo);
    }

    private static IndiceExpedienteTipologiaRow Indice(long expediente, long id = 1)
        => new() { IdIndice = id, IdInventario = 456, IdExpediente = expediente, TipologiaDocumental = "Anterior" };

    private static DisponibilidadExpedienteTipologiaRow Expediente(long id, int? estado = 1, int? electronico = 0, long? disco = null)
        => new() { IdExpediente = id, Estado = estado, EstadoElectronico = electronico, IdDisco = disco };

    private static Task<IReadOnlyList<ExpedienteActualizacionTipologia>> Resolver(Mock<IDapperCrudEngine> motor, long? directo = null)
        => new ExpedienteActualizacionTipologiaRepository(motor.Object).ResolverExpedientesDisponiblesAsync(new()
        {
            Inventario = new() { IdRegistroProduccionDocumental = 456, IdExpedienteDirecto = directo }
        }, Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default);

    private static Mock<IDapperCrudEngine> CrearMotor(IndiceExpedienteTipologiaRow[] indices,
        DisponibilidadExpedienteTipologiaRow[] expedientes, RutaExpedienteTipologiaRow[]? rutas = null)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.Setup(x => x.GetAllBeginTransAsync<IndiceExpedienteTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<IndiceExpedienteTipologiaRow> { Success = true, Data = indices });
        motor.Setup(x => x.GetAllBeginTransAsync<DisponibilidadExpedienteTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync((QueryOptions consulta, IDbConnection _, IDbTransaction _, bool _) => new QueryResult<DisponibilidadExpedienteTipologiaRow>
            { Success = true, Data = expedientes.Where(x => x.IdExpediente == (long)consulta.Filters["ID_EXPEDIENTE"]) });
        motor.Setup(x => x.GetAllBeginTransAsync<RutaExpedienteTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<RutaExpedienteTipologiaRow> { Success = true, Data = rutas ?? [] });
        return motor;
    }
}
