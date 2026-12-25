# 23-Clases-ISolicitudDocumentalConsultaAdapter

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalConsultaAdapter["ISolicitudDocumentalConsultaAdapter [code]"]
class code_ResultadoConsultaDocumentosSolicitud["ResultadoConsultaDocumentosSolicitud [code]"]
class code_SolicitudDocumentalConsultaAdapter["SolicitudDocumentalConsultaAdapter [code]"]
code_ISolicitudDocumentalConsultaAdapter : +ConsultarDocumentosRelacionadosSolicitudAsync(contexto, pagina, tamanoPagina, cancelacion) Task~ResultadoConsultaDocumentosSolicitud~
code_ResultadoConsultaDocumentosSolicitud : +ResultadoConsultaDocumentosSolicitud(Exitoso, Etapa, Contexto, Listado, Causa)
code_ResultadoConsultaDocumentosSolicitud : +Causa System.ExceptionNullable
code_ResultadoConsultaDocumentosSolicitud : +Contexto ContextoDocumentalServiceResultNullable
code_ResultadoConsultaDocumentosSolicitud : +Etapa string
code_ResultadoConsultaDocumentosSolicitud : +Exitoso bool
code_ResultadoConsultaDocumentosSolicitud : +Listado AppResponses~ListaDocumentosRadicadosQueryResultDto~Nullable
code_SolicitudDocumentalConsultaAdapter : +SolicitudDocumentalConsultaAdapter(contextos, documentos)
code_SolicitudDocumentalConsultaAdapter : +ConsultarDocumentosRelacionadosSolicitudAsync(contexto, pagina, tamanoPagina, cancelacion) Task~ResultadoConsultaDocumentosSolicitud~
code_SolicitudDocumentalConsultaAdapter ..|> code_ISolicitudDocumentalConsultaAdapter
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
