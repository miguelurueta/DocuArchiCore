# 22-Clases-ISolicitudDocumentalConsultaAdapter

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalConsultaAdapter["ISolicitudDocumentalConsultaAdapter [code]"]
class code_ResultadoConsultaDocumentosSolicitud["ResultadoConsultaDocumentosSolicitud [code]"]
class code_SolicitudDocumentalConsultaAdapter["SolicitudDocumentalConsultaAdapter [code]"]
code_ISolicitudDocumentalConsultaAdapter : +ConsultarDocumentosRelacionadosSolicitudAsync(contexto, pagina, tamanoPagina, cancelacion) Task~ResultadoConsultaDocumentosSolicitud~
code_ResultadoConsultaDocumentosSolicitud : +ResultadoConsultaDocumentosSolicitud(Exitoso, Etapa, Contexto, Listado, Causa) void
code_ResultadoConsultaDocumentosSolicitud : +Causa System.ExceptionNullable
code_ResultadoConsultaDocumentosSolicitud : +Contexto ContextoDocumentalServiceResultNullable
code_ResultadoConsultaDocumentosSolicitud : +Etapa string
code_ResultadoConsultaDocumentosSolicitud : +Exitoso bool
code_ResultadoConsultaDocumentosSolicitud : +Listado AppResponses~ListaDocumentosRadicadosQueryResultDto~Nullable
code_SolicitudDocumentalConsultaAdapter : +SolicitudDocumentalConsultaAdapter(contextos, documentos) void
code_SolicitudDocumentalConsultaAdapter : +ConsultarDocumentosRelacionadosSolicitudAsync(contexto, pagina, tamanoPagina, cancelacion) Task~ResultadoConsultaDocumentosSolicitud~
code_SolicitudDocumentalConsultaAdapter ..|> code_ISolicitudDocumentalConsultaAdapter
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
