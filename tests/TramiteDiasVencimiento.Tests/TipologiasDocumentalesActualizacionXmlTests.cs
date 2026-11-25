using System.Text;
using System.Xml.Linq;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionXmlTests
{
    private readonly IPreparadorXmlTipologiaDocumental _preparador = new PreparadorXmlTipologiaDocumental();
    private const string XmlOriginal = """
        <?xml version="1.0" encoding="utf-8"?>
        <tipoIndiceContenido estado="abierto"><!-- conservar comentario -->
          <tipodocumentoFoliado>
            <DocumentoIndizado origen="legado"><Id>456</Id><Nombre_Documento>ACTA.PDF</Nombre_Documento>
              <Tipologia_Documental origen="regla">Anterior</Tipologia_Documental>
              <Fecha_Incorporacion_Expediente>10/01/2026</Fecha_Incorporacion_Expediente>
              <Valor_Huella>ABC123</Valor_Huella><Funcion_Resumen>SHA256</Funcion_Resumen>
              <Orden_Documento_Expediente>7</Orden_Documento_Expediente>
              <Pagina_Inicio>12</Pagina_Inicio><Pagina_Fin>15</Pagina_Fin><Formato>.PDF</Formato><Tamano>12 Kb</Tamano>
            </DocumentoIndizado>
            <DocumentoIndizado><Id>123</Id><Tipologia_Documental>Anterior</Tipologia_Documental><Nombre_Documento>OTRO.PDF</Nombre_Documento></DocumentoIndizado>
          </tipodocumentoFoliado>
        </tipoIndiceContenido>
        """;

    [Theory]
    [InlineData("Contrato")]
    [InlineData("Acta & resolución <final>")]
    [InlineData(null)]
    public void Solo_cambia_tipologia_del_inventario_existente_y_conserva_el_resto(string? destino)
    {
        var bytes = Encoding.UTF8.GetBytes(XmlOriginal);
        var resultado = _preparador.PrepararCambioTipologiaXml(bytes, 456, destino);
        Assert.True(resultado.CambioAplicado);
        Assert.Equal(XmlOriginal, Encoding.UTF8.GetString(bytes));
        var antes = XDocument.Parse(XmlOriginal, LoadOptions.PreserveWhitespace);
        var despues = XDocument.Parse(Encoding.UTF8.GetString(resultado.Contenido), LoadOptions.PreserveWhitespace);
        Assert.Equal(2, despues.Descendants("DocumentoIndizado").Count());
        var campo = despues.Descendants("DocumentoIndizado").Single(x => x.Element("Id")!.Value == "456").Element("Tipologia_Documental")!;
        Assert.Equal(destino ?? "", campo.Value);
        Assert.Equal("regla", campo.Attribute("origen")!.Value);
        campo.Value = "Anterior";
        Assert.True(XNode.DeepEquals(antes, despues), "Todo nodo, atributo y valor ajeno a tipología debe conservarse.");
    }

    [Fact]
    public void Misma_tipologia_no_reescribe_ni_normaliza_bytes()
    {
        var bytes = Encoding.UTF8.GetBytes(XmlOriginal);
        var resultado = _preparador.PrepararCambioTipologiaXml(bytes, 456, "Anterior");
        Assert.False(resultado.CambioAplicado);
        Assert.Equal(bytes, resultado.Contenido);
    }

    [Theory]
    [InlineData("<indice />")]
    [InlineData("<indice><DocumentoIndizado><Id>999</Id><Tipologia_Documental>A</Tipologia_Documental></DocumentoIndizado></indice>")]
    [InlineData("<indice><DocumentoIndizado><Id>456</Id></DocumentoIndizado></indice>")]
    [InlineData("<indice><DocumentoIndizado><Id>456</Id><Id>456</Id><Tipologia_Documental>A</Tipologia_Documental></DocumentoIndizado></indice>")]
    [InlineData("<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>A</Tipologia_Documental><Tipologia_Documental>B</Tipologia_Documental></DocumentoIndizado></indice>")]
    [InlineData("<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>A</Tipologia_Documental></DocumentoIndizado><DocumentoIndizado><Id>456</Id><Tipologia_Documental>B</Tipologia_Documental></DocumentoIndizado></indice>")]
    [InlineData("<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental><Otro>A</Otro></Tipologia_Documental></DocumentoIndizado></indice>")]
    [InlineData("<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>A<!-- conservar --></Tipologia_Documental></DocumentoIndizado></indice>")]
    [InlineData("<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>A</Tipologia_Documental><DocumentoIndizado><Id>1</Id></DocumentoIndizado></DocumentoIndizado></indice>")]
    [InlineData("<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>A</Tipologia_Documental>")]
    [InlineData("<!DOCTYPE indice [<!ENTITY dato SYSTEM 'file:///inexistente'>]><indice>&dato;</indice>")]
    public void Representacion_incoherente_no_se_reconstruye_ni_incorpora_documentos(string xml)
    {
        var bytes = Encoding.UTF8.GetBytes(xml);
        var excepcion = Assert.Throws<RepresentacionTipologiaInvalidaException>(() =>
            _preparador.PrepararCambioTipologiaXml(bytes, 456, "Nueva"));
        Assert.Equal("TIPDOC-UPD-RELATION-INCONSISTENT", excepcion.Message);
        Assert.Equal(xml, Encoding.UTF8.GetString(bytes));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Identidad_invalida_no_se_interpreta_como_documento_nuevo(long id)
        => Assert.Throws<RepresentacionTipologiaInvalidaException>(() =>
            _preparador.PrepararCambioTipologiaXml(Encoding.UTF8.GetBytes(XmlOriginal), id, "Nueva"));

    [Fact]
    public void Campo_existente_vacio_puede_asignarse_o_retirarse_sin_agregar_otro()
    {
        var xml = Encoding.UTF8.GetBytes("<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental /></DocumentoIndizado></indice>");
        Assert.False(_preparador.PrepararCambioTipologiaXml(xml, 456, null).CambioAplicado);
        var asignado = _preparador.PrepararCambioTipologiaXml(xml, 456, "Nueva");
        var retirado = _preparador.PrepararCambioTipologiaXml(asignado.Contenido, 456, null);
        var documento = XDocument.Parse(Encoding.UTF8.GetString(retirado.Contenido));
        Assert.Single(documento.Descendants("DocumentoIndizado"));
        Assert.Empty(Assert.Single(documento.Descendants("Tipologia_Documental")).Value);
    }
}
