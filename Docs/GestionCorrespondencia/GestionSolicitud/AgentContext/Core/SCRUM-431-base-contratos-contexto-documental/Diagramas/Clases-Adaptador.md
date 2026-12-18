> Evidencia documental histórica de la entrega parcial del adaptador. Para el estado implementado actual consultar [README](../README.md), el contrato y las pruebas finales. Las tareas pendientes mencionadas abajo pertenecen a ese momento anterior.

# Clases del adaptador interno implementado

Alcance: los tres tipos de `SolicitudDocumentalConsultaAdapter.cs`. El resultado es un record con cinco propiedades; la interfaz y el adaptador no declaran propiedades/campos adicionales. Los colaboradores son parámetros reales del constructor primario, representados como dependencias. [Firmas y nulabilidad](../04-Funciones.md).

```mermaid
classDiagram
  class code_ResultadoConsultaDocumentosSolicitud["ResultadoConsultaDocumentosSolicitud [code]"] {
    +bool Exitoso
    +string Etapa
    +ContextoDocumentalServiceResult? Contexto
    +AppResponses~ListaDocumentosRadicadosQueryResultDto~? Listado
    +Exception? Causa
    +ResultadoConsultaDocumentosSolicitud(bool Exitoso, string Etapa, ContextoDocumentalServiceResult? Contexto, AppResponses~ListaDocumentosRadicadosQueryResultDto~? Listado, Exception? Causa)
  }
  class code_ISolicitudDocumentalConsultaAdapter["ISolicitudDocumentalConsultaAdapter [code]"] {
    <<interface>>
    +ConsultarDocumentosRelacionadosSolicitudAsync(ContextoDocumentalRequest? contexto, int pagina, int tamanoPagina, CancellationToken cancelacion) Task~ResultadoConsultaDocumentosSolicitud~
  }
  class code_SolicitudDocumentalConsultaAdapter["SolicitudDocumentalConsultaAdapter [code]"] {
    +SolicitudDocumentalConsultaAdapter(IContextoDocumentalRadicadoService contextos, IListaDocumentosRadicadosRepository documentos)
    +ConsultarDocumentosRelacionadosSolicitudAsync(ContextoDocumentalRequest? contexto, int pagina, int tamanoPagina, CancellationToken cancelacion) Task~ResultadoConsultaDocumentosSolicitud~
  }
  class code_IContextoDocumentalRadicadoService["IContextoDocumentalRadicadoService [code]"] {
    <<interface>>
    +ResolveAsync(ContextoDocumentalRequest request, CancellationToken cancellationToken) Task~ContextoDocumentalServiceResult~
  }
  class code_IListaDocumentosRadicadosRepository["IListaDocumentosRadicadosRepository [code]"] {
    <<interface>>
    +SolicitaDocumentosRelacionadosAsync(ListaDocumentosRadicadosTreeQueryRequestDto request, string defaultDbAlias) Task~AppResponses~ListaDocumentosRadicadosQueryResultDto~~
  }
  code_SolicitudDocumentalConsultaAdapter ..|> code_ISolicitudDocumentalConsultaAdapter
  code_SolicitudDocumentalConsultaAdapter --> code_IContextoDocumentalRadicadoService : contextos
  code_SolicitudDocumentalConsultaAdapter --> code_IListaDocumentosRadicadosRepository : documentos
  code_ISolicitudDocumentalConsultaAdapter ..> code_ResultadoConsultaDocumentosSolicitud : retorna
  note for code_ResultadoConsultaDocumentosSolicitud "Contexto, Listado y Causa llevan JsonIgnore. Defaults null y CancellationToken default: ver firmas."
```

La vista incluye el adaptador y las firmas de los dos colaboradores que consume. No enumera la implementación completa de esos componentes históricos. La validación sintáctica de esta vista no equivale a la revisión DOC/radiografia-v1 completa de la futura API ni a revisión de exportaciones visuales.
