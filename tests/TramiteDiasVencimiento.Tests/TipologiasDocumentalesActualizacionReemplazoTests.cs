using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Xunit;
using Entorno = TramiteDiasVencimiento.Tests.TipologiasDocumentalesActualizacionDurableTests.Entorno;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionReemplazoTests
{
    [Fact]
    public async Task Reemplazo_real_conserva_otros_documentos_y_cierre_no_bloquea_una_operacion_posterior()
    {
        using var entorno = new Entorno();
        var original = File.ReadAllText(entorno.Recursos[0].RutaXml!);
        using (var sesion = await entorno.AbrirAsync())
        {
            Preparar(sesion, entorno);
            sesion.AplicarReemplazosPreparados(entorno.Identidad.IdOperacion);
            foreach (var recurso in entorno.Recursos)
            {
                var despues = XDocument.Parse(File.ReadAllText(recurso.RutaXml!));
                Assert.Equal(2, despues.Descendants("DocumentoIndizado").Count());
                var campo = despues.Descendants("DocumentoIndizado").Single(x => x.Element("Id")!.Value == "456").Element("Tipologia_Documental")!;
                Assert.Equal("Nueva", campo.Value);
                campo.Value = "Anterior";
                Assert.True(XNode.DeepEquals(XDocument.Parse(original), despues));
            }
            Assert.True(sesion.FinalizarOperacionXml(entorno.Identidad.IdOperacion, EstadoConfirmacionSqlTipologia.Confirmada));
            Assert.Empty(sesion.ConsultarOperacionesPendientes());
            Assert.Empty(entorno.Manifiestos());
            Assert.Equal(2, Directory.GetFiles(entorno.Raiz, "*.finalizada", SearchOption.AllDirectories).Length);
            Assert.Empty(Directory.GetFiles(entorno.Raiz, "*.anterior.xml", SearchOption.AllDirectories));
        }
        var otros = entorno.Recursos.Select(x => new ExpedienteActualizacionTipologia
        {
            IdExpediente = x.IdExpediente, AplicaXml = true, RutaXml = x.RutaXml,
            Indice = new() { IdIndice = x.Indice!.IdIndice + 100, IdInventario = 999, IdExpediente = x.IdExpediente }
        }).ToArray();
        using var siguiente = await new RegistroDurableXmlTipologia(new PreparadorXmlTipologiaDocumental()).AbrirRecursosXmlAsync(otros, default);
        Assert.Empty(siguiente.ConsultarOperacionesPendientes());
        var nuevo = siguiente.PrepararMaterialOperacion(entorno.Identidad with { IdOperacion = Guid.NewGuid(), IdDocumento = 888, IdRegistroProduccionDocumental = 999 }, "Otra");
        Assert.Equal(2, nuevo.Archivos.Count);
    }

    [Fact]
    public async Task Fallo_en_segundo_reemplazo_conserva_respaldos_y_restaura_primero_solo_tras_evidencia_sql()
    {
        using var entorno = new Entorno();
        var originales = entorno.Recursos.Select(x => File.ReadAllBytes(x.RutaXml!)).ToArray();
        using var sesion = await entorno.AbrirAsync();
        Preparar(sesion, entorno);
        using (var bloqueado = new FileStream(entorno.Recursos[1].RutaXml!, FileMode.Open, FileAccess.Read, FileShare.Read))
            Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.AplicarReemplazosPreparados(entorno.Identidad.IdOperacion));
        Assert.Contains("Nueva", File.ReadAllText(entorno.Recursos[0].RutaXml!));
        Assert.Equal(originales[1], File.ReadAllBytes(entorno.Recursos[1].RutaXml!));
        Assert.Equal(2, entorno.Manifiestos().Length);
        sesion.ReconciliarRepresentacionesXml(entorno.Identidad.IdOperacion, EstadoConfirmacionSqlTipologia.NoConfirmada);
        for (var i = 0; i < 2; i++) Assert.Equal(originales[i], File.ReadAllBytes(entorno.Recursos[i].RutaXml!));
        Assert.True(sesion.FinalizarOperacionXml(entorno.Identidad.IdOperacion, EstadoConfirmacionSqlTipologia.NoConfirmada));
        Assert.Empty(sesion.ConsultarOperacionesPendientes());
    }

    [Fact]
    public async Task Tercer_hash_se_conserva_y_no_inicia_restauracion_de_otros_archivos()
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        Preparar(sesion, entorno);
        sesion.AplicarReemplazosPreparados(entorno.Identidad.IdOperacion);
        File.WriteAllText(entorno.Recursos[1].RutaXml!, "<indice>otro escritor</indice>");
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.ReconciliarRepresentacionesXml(entorno.Identidad.IdOperacion, EstadoConfirmacionSqlTipologia.NoConfirmada));
        Assert.Contains("Nueva", File.ReadAllText(entorno.Recursos[0].RutaXml!));
        Assert.Equal("<indice>otro escritor</indice>", File.ReadAllText(entorno.Recursos[1].RutaXml!));
        Assert.Equal(2, entorno.Manifiestos().Length);
        Assert.Equal(2, Directory.GetFiles(entorno.Raiz, "*.anterior.xml", SearchOption.AllDirectories).Length);
    }

    [Fact]
    public async Task Plan_sql_indeterminado_no_autoriza_reconciliar_ni_cerrar()
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        Preparar(sesion, entorno);
        var antes = File.ReadAllBytes(entorno.Recursos[0].RutaXml!);
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.ReconciliarRepresentacionesXml(entorno.Identidad.IdOperacion, EstadoConfirmacionSqlTipologia.Indeterminada));
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.FinalizarOperacionXml(entorno.Identidad.IdOperacion, EstadoConfirmacionSqlTipologia.Indeterminada));
        Assert.Equal(antes, File.ReadAllBytes(entorno.Recursos[0].RutaXml!));
        Assert.Equal(2, entorno.Manifiestos().Length);
    }

    [Fact]
    public async Task Temporal_manipulado_con_hash_recalculado_no_permite_cambiar_otros_nodos()
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        var manifiesto = Preparar(sesion, entorno);
        var modificado = manifiesto.Archivos[0];
        var directorio = Path.GetDirectoryName(entorno.Manifiestos().Single(x => Path.GetDirectoryName(x)!.EndsWith(
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(OperatingSystem.IsWindows() ? modificado.RutaXml.ToUpperInvariant() : modificado.RutaXml))))))!;
        var temporal = Path.Combine(directorio, modificado.TemporalRelativo);
        var falso = File.ReadAllText(temporal).Replace("ACTA.PDF", "OTRO.PDF", StringComparison.Ordinal);
        File.WriteAllBytes(temporal, Encoding.UTF8.GetBytes(falso));
        var hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(temporal)));
        foreach (var ruta in entorno.Manifiestos())
        {
            var json = JsonNode.Parse(File.ReadAllText(ruta))!;
            json["Archivos"]![0]!["HashNuevo"] = hash;
            File.WriteAllText(ruta, json.ToJsonString());
        }
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.ReconciliarRepresentacionesXml(entorno.Identidad.IdOperacion, EstadoConfirmacionSqlTipologia.Confirmada));
        Assert.All(entorno.Recursos, x => Assert.Contains("ACTA.PDF", File.ReadAllText(x.RutaXml!)));
    }

    private static ManifiestoRecuperacionTipologia Preparar(ISesionRegistroDurableTipologia sesion, Entorno entorno)
    {
        var anterior = new ClasificacionActualizacionTipologia { IdTipologiaDocumental = 1, DescripcionTipologia = "Anterior" };
        sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva", new EstadoSqlRecuperacionTipologia
        {
            Radicado = "RAD-TEST", Expedientes = entorno.Recursos,
            Plan = new() { Anterior = new() { IdDocumento = 123, IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_prueba", Gabinete = anterior, Inventario = anterior },
                GabineteDestino = anterior with { IdTipologiaDocumental = 2, DescripcionTipologia = "Nueva" },
                InventarioDestino = anterior with { IdTipologiaDocumental = 2, DescripcionTipologia = "Nueva" } }
        });
        return sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
    }
}
