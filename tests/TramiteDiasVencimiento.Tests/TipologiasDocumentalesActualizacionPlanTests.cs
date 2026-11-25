using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionPlanTests
{
    private readonly IPlanificadorMutacionTipologiaDocumental _planificador = new PlanificadorMutacionTipologiaDocumental();
    private static readonly ClasificacionActualizacionTipologia Clasificacion = new()
    {
        IdArea = 2, NombreArea = "Área", IdSerie = 8, NombreSerie = "Serie", IdSubSerie = 10,
        NombreSubSerie = "Subserie", IdTipologiaDocumental = 45, DescripcionTipologia = "Tipología"
    };

    [Fact]
    public void Asignacion_WF_RA_aplica_otra_clasificacion_completa_a_ambos_registros()
    {
        var estado = CrearEstado();
        var destino = Clasificacion with { IdArea = 3, NombreArea = "Otra área", IdSerie = 9, NombreSerie = "Otra serie", IdSubSerie = 11, NombreSubSerie = "Otra subserie" };
        var plan = _planificador.PrepararAsignacionWorkflowRadicacion(estado, new() { IdRegla = 71, Clasificacion = destino });
        Assert.True(plan.RequiereCambioSql);
        Assert.Equal(destino, plan.GabineteDestino);
        Assert.Equal(destino, plan.InventarioDestino);
        Assert.Equal(71, plan.IdRegla);
        Assert.Equal(ModoMutacionTipologiaDocumental.AplicarClasificacionRegla, plan.Modo);
        Assert.Same(estado, plan.Anterior);
        Assert.Equal(2, estado.Gabinete.IdArea);
    }

    [Fact]
    public void Mismo_ID_con_clasificacion_distinta_exige_cambio()
    {
        var estado = CrearEstado();
        var destino = Clasificacion with { NombreSerie = "Nombre acreditado actualizado" };
        var plan = _planificador.PrepararAsignacionWorkflowRadicacion(estado, new() { IdRegla = 71, Clasificacion = destino });
        Assert.Equal(estado.Gabinete.IdTipologiaDocumental, plan.GabineteDestino.IdTipologiaDocumental);
        Assert.True(plan.RequiereCambioSql);
    }

    [Fact]
    public void Igualdad_SQL_completa_no_se_confunde_con_confirmacion_del_XML()
    {
        var plan = _planificador.PrepararAsignacionWorkflowRadicacion(CrearEstado(), new() { IdRegla = 71, Clasificacion = Clasificacion });
        Assert.False(plan.RequiereCambioSql);
        // El indicador se limita a SQL; el orquestador aún debe acreditar restricciones, índice y XML.
        Assert.Equal(Clasificacion, plan.InventarioDestino);
    }

    [Fact]
    public void Retirada_conserva_separadamente_clasificaciones_y_nombres_de_cada_registro()
    {
        var estado = CrearEstado() with { Inventario = Clasificacion with { IdArea = 99, NombreArea = "Área histórica" } };
        var plan = _planificador.PrepararRetiradaTipologia(estado, exigeTipologia: false);
        Assert.Null(plan.GabineteDestino.IdTipologiaDocumental);
        Assert.Null(plan.GabineteDestino.DescripcionTipologia);
        Assert.Null(plan.InventarioDestino.IdTipologiaDocumental);
        Assert.Null(plan.InventarioDestino.DescripcionTipologia);
        Assert.Equal(estado.Gabinete, plan.GabineteDestino with { IdTipologiaDocumental = 45, DescripcionTipologia = "Tipología" });
        Assert.Equal(estado.Inventario, plan.InventarioDestino with { IdTipologiaDocumental = 45, DescripcionTipologia = "Tipología" });
        Assert.Null(plan.IdRegla);
        Assert.True(plan.RequiereCambioSql);
    }

    [Fact]
    public void Politica_obligatoria_rechaza_retirada_aunque_ya_este_vacia()
    {
        var estado = CrearEstado() with { Gabinete = Clasificacion with { IdTipologiaDocumental = null, DescripcionTipologia = null } };
        var fallo = Assert.Throws<FalloActualizacionTipologiaException>(() => _planificador.PrepararRetiradaTipologia(estado, true));
        Assert.Equal("TIPDOC-UPD-TYPOLOGY-REQUIRED", fallo.Codigo);
    }

    [Fact]
    public void Variante_interna_solo_tipologia_no_reclasifica_y_no_elige_WF_RA()
    {
        var estado = CrearEstado();
        var plan = _planificador.PrepararCambioSoloTipologia(estado, 46, "Otra tipología");
        Assert.Equal(ModoMutacionTipologiaDocumental.CambiarSoloTipologia, plan.Modo);
        Assert.Equal(estado.Gabinete, plan.GabineteDestino with { IdTipologiaDocumental = 45, DescripcionTipologia = "Tipología" });
        Assert.Equal(estado.Inventario, plan.InventarioDestino with { IdTipologiaDocumental = 45, DescripcionTipologia = "Tipología" });
    }

    [Theory]
    [InlineData(0, 456)]
    [InlineData(123, 0)]
    public void No_prepara_plan_para_identidad_ausente(long documento, long inventario)
    {
        var estado = CrearEstado() with { IdDocumento = documento, IdRegistroProduccionDocumental = inventario };
        Assert.Throws<FalloActualizacionTipologiaException>(() => _planificador.PrepararRetiradaTipologia(estado, false));
    }

    private static EstadoDocumentoActualizacionTipologia CrearEstado()
        => new() { IdDocumento = 123, IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_sintetico", Gabinete = Clasificacion, Inventario = Clasificacion };
}
