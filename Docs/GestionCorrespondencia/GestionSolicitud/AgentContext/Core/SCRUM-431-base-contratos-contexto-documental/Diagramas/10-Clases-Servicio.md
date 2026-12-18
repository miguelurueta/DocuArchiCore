# 10-Clases-Servicio

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextService["SolicitudDocumentalContextService [code]"]
class code_SolicitudDocumentalConsultaAdapter["SolicitudDocumentalConsultaAdapter [code]"]
class code_ISolicitudDocumentalConsultaAdapter["ISolicitudDocumentalConsultaAdapter [code]"]
code_SolicitudDocumentalContextService : -LimiteInventario int
code_SolicitudDocumentalContextService : +SolicitudDocumentalContextService(consulta  ISolicitudDocumentalConsultaAdapter, contextos  IContextoDocumentalRadicadoService, respuestas  ISolicitudDocumentalContextRepository, identidades  IPreparacionRespuestaRepository, configuracion  IContextoDocumentalRepository, documentos  IListaDocumentosRadicadosRepository, autorizacion  IStorageProcessingReadAuthorizationRepository, identidadDocumental  IStorageProcessingIdentityResolver, errores  SolicitudDocumentalContextErrorResponseFactory, logger  ILogger~SolicitudDocumentalContextService~) void
code_SolicitudDocumentalContextService : +ConsultarContextoSolicitudAsync(solicitud  SolicitudDocumentalContextRequestDtoNullable, actor  ClaimsPrincipal, requestId  string, cancelacion  CancellationToken   default) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
code_SolicitudDocumentalContextService : -EsSolicitudValida(solicitud  SolicitudDocumentalContextRequestDtoNullable, origen  stringNullable) bool
code_SolicitudDocumentalContextService : -ObtenerClaimUnico(actor  ClaimsPrincipal, nombre  string) stringNullable
code_SolicitudDocumentalContextService : -ResolverGabineteRespuestaAsync(respuesta  SolicitudRespuestaContextoRow, actor  ContextoDocumentalRequest, cancelacion  CancellationToken) Task~ContextoDocumentalRadicadoDto~
code_SolicitudDocumentalContextService : -ResolverRespuestaAutorizadaAsync(entrada  SolicitudDocumentalContextRequestDto, actor  ClaimsPrincipal, usuarioId  int, alias  string, cancelacion  CancellationToken) Task~SolicitudRespuestaContextoRow~
code_SolicitudDocumentalContextService --> code_ISolicitudDocumentalConsultaAdapter
code_SolicitudDocumentalConsultaAdapter : +SolicitudDocumentalConsultaAdapter(contextos  IContextoDocumentalRadicadoService, documentos  IListaDocumentosRadicadosRepository) void
code_SolicitudDocumentalConsultaAdapter : +ConsultarDocumentosRelacionadosSolicitudAsync(contexto  ContextoDocumentalRequestNullable, pagina  int, tamanoPagina  int, cancelacion  CancellationToken   default) Task~ResultadoConsultaDocumentosSolicitud~
code_SolicitudDocumentalConsultaAdapter ..|> code_ISolicitudDocumentalConsultaAdapter
code_ISolicitudDocumentalConsultaAdapter : +ConsultarDocumentosRelacionadosSolicitudAsync(contexto  ContextoDocumentalRequestNullable, pagina  int, tamanoPagina  int, cancelacion  CancellationToken   default) Task~ResultadoConsultaDocumentosSolicitud~
```
