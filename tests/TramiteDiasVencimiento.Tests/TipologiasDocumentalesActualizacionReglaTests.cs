using System.Data;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionReglaTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Regla_aplica_clasificacion_acreditada_y_conserva_su_PK_y_flags(bool unico, bool obligatorio)
    {
        var (motor, consultas) = CrearMotor([CrearRegla(unico: unico ? 1 : 0, obligatorio: obligatorio ? 1 : 0)]);
        var resultado = await Resolver(motor);
        Assert.Equal(71, resultado.IdRegla);
        Assert.Equal(unico, resultado.Unico);
        Assert.Equal(obligatorio, resultado.Obligatorio);
        Assert.Equal(2, resultado.Clasificacion.IdArea);
        Assert.Equal(8, resultado.Clasificacion.IdSerie);
        Assert.Equal(10, resultado.Clasificacion.IdSubSerie);
        Assert.Equal("Subserie de la regla", resultado.Clasificacion.NombreSubSerie);
        Assert.Equal(45, resultado.Clasificacion.IdTipologiaDocumental);
        Assert.Equal("Tipología del catálogo", resultado.Clasificacion.DescripcionTipologia);
        var catalogo = Assert.Single(consultas, x => x.TableName == "tipo_doc_series");
        Assert.Equal(8L, catalogo.Filters["Series_Documentales_Id_Series"]);
        Assert.False(catalogo.Filters.ContainsKey("sub_serie_id_serie"));
        Assert.All(consultas, x => { Assert.Equal(2, x.Limit); Assert.Equal(QueryLockMode.ForUpdate, x.LockMode); });
    }

    [Fact]
    public async Task Regla_sin_subserie_no_inventa_subclasificacion()
    {
        var (motor, consultas) = CrearMotor([CrearRegla(subserie: null, referencia: null)]);
        var resultado = await Resolver(motor);
        Assert.Null(resultado.Clasificacion.IdSubSerie);
        Assert.Null(resultado.Clasificacion.NombreSubSerie);
        Assert.DoesNotContain(consultas, x => x.TableName is "tipos_doc_subseries" or "subseries_documentales");
    }

    [Theory]
    [InlineData(0, "TIPDOC-UPD-TYPOLOGY-NOT-APPLICABLE")]
    [InlineData(2, "TIPDOC-UPD-CONTEXT-AMBIGUOUS")]
    public async Task Regla_ausente_o_multiple_no_se_elige_por_First(int cantidad, string codigo)
    {
        var (motor, consultas) = CrearMotor(Enumerable.Range(0, cantidad).Select(_ => CrearRegla()).ToArray());
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(motor));
        Assert.Equal(codigo, fallo.Codigo);
        Assert.Single(consultas);
    }

    [Theory]
    [InlineData("tipo_doc_series", 0)]
    [InlineData("tipo_doc_series", 2)]
    [InlineData("series_documentales", 0)]
    [InlineData("areas_depart_radicacion", 0)]
    [InlineData("subseries_documentales", 0)]
    public async Task Referencia_inexistente_o_multiple_rechaza_sin_ocultar_cardinalidad(string tabla, int cantidad)
    {
        var (motor, _) = CrearMotor([CrearRegla()], tabla, cantidad);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(motor));
        Assert.Equal(cantidad > 1 ? "TIPDOC-UPD-CONTEXT-AMBIGUOUS" : "TIPDOC-UPD-RELATION-INCONSISTENT", fallo.Codigo);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(2, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 2)]
    public async Task Flags_desconocidos_no_se_convierten_en_falsos(int unico, int obligatorio)
    {
        var (motor, _) = CrearMotor([CrearRegla(unico: unico, obligatorio: obligatorio)]);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(motor));
        Assert.Equal("TIPDOC-UPD-CONFIGURATION-INVALID", fallo.Codigo);
    }

    [Fact]
    public async Task Referencia_subtipologia_ajena_no_se_aplica_a_la_seleccion()
    {
        var (motor, _) = CrearMotor([CrearRegla(referencia: 999)]);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(motor));
        Assert.Equal("TIPDOC-UPD-RELATION-INCONSISTENT", fallo.Codigo);
    }

    [Fact]
    public async Task Regla_con_subserie_acredita_ID_publico_sin_exigir_catalogo_historico_no_operativo()
    {
        var (motor, consultas) = CrearMotor([CrearRegla()], "tipos_doc_subseries", 0);
        var resultado = await Resolver(motor);
        Assert.Equal(45, resultado.Clasificacion.IdTipologiaDocumental);
        Assert.Equal(10, resultado.Clasificacion.IdSubSerie);
        Assert.Contains(consultas, x => x.TableName == "tipo_doc_series");
        Assert.Contains(consultas, x => x.TableName == "subseries_documentales");
        Assert.DoesNotContain(consultas, x => x.TableName == "tipos_doc_subseries");
    }

    private static ReglaActualizacionTipologiaRow CrearRegla(long? subserie = 10, long? referencia = 45, int unico = 0, int obligatorio = 1)
        => new() { IdRegla = 71, IdSerie = 8, IdTipologia = 45, IdSubSerie = subserie, IdReferenciaSubSerie = referencia, Unico = unico, Obligatorio = obligatorio };

    private static Task<ReglaTipologiaAcreditada> Resolver(Mock<IDapperCrudEngine> motor)
        => new ReglaActualizacionTipologiaRepository(motor.Object).ResolverReglaTipologiaAsync(3, true, 45,
            Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default);

    private static (Mock<IDapperCrudEngine> Motor, List<QueryOptions> Consultas) CrearMotor(ReglaActualizacionTipologiaRow[] reglas,
        string? tablaAlterada = null, int cantidadAlterada = 1)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var consultas = new List<QueryOptions>();
        motor.Setup(x => x.GetAllBeginTransAsync<ReglaActualizacionTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .Callback<QueryOptions, IDbConnection, IDbTransaction, bool>((consulta, _, _, _) => consultas.Add(consulta))
            .ReturnsAsync(new QueryResult<ReglaActualizacionTipologiaRow> { Success = true, Data = reglas });
        motor.Setup(x => x.GetAllBeginTransAsync<CatalogoActualizacionTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync((QueryOptions consulta, IDbConnection _, IDbTransaction _, bool _) =>
            {
                consultas.Add(consulta);
                var fila = consulta.TableName switch
                {
                    "tipo_doc_series" => new CatalogoActualizacionTipologiaRow { Id = 45, Nombre = "Tipología del catálogo" },
                    "series_documentales" => new CatalogoActualizacionTipologiaRow { Id = 8, IdPadre = 2, Nombre = "Serie de la regla" },
                    "areas_depart_radicacion" => new CatalogoActualizacionTipologiaRow { Id = 2, Nombre = "Área de la regla" },
                    "subseries_documentales" => new CatalogoActualizacionTipologiaRow { Id = 10, IdPadre = 8, Nombre = "Subserie de la regla" },
                    "tipos_doc_subseries" => new CatalogoActualizacionTipologiaRow { Id = 45, IdPadre = 10, Nombre = "Nombre histórico subtipología" },
                    _ => throw new InvalidOperationException("Consulta no prevista en la prueba")
                };
                var cantidad = consulta.TableName == tablaAlterada ? cantidadAlterada : 1;
                return new QueryResult<CatalogoActualizacionTipologiaRow> { Success = true, Data = Enumerable.Repeat(fila, cantidad) };
            });
        return (motor, consultas);
    }
}
