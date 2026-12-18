# Errores: causa privada y diagnóstico HTTP

Una vista del mismo POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Los saltos a otras vistas son de documentación, no llamadas adicionales. Las firmas de flechas son exactas; los valores/decisiones se precisan en notas y en el TXT.

```mermaid
sequenceDiagram
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
participant code_FronteraHttpSolicitudDocumental as FronteraHttpSolicitudDocumental [code]
participant code_SolicitudDocumentalContextErrorResponseFactory as SolicitudDocumentalContextErrorResponseFactory [code]
participant code_SolicitudDocumentalErrorCatalog as SolicitudDocumentalErrorCatalog [code]
participant code_DiagnosticoListadoDocumental as DiagnosticoListadoDocumental [code]
participant code_StorageErrorResponseFactory as StorageErrorResponseFactory [code]
Note over code_SolicitudDocumentalContextService: Fallo de contexto/listado, rechazo controlado o excepción no cancelada. Front usa el mismo mecanismo para binding/autorización.
code_SolicitudDocumentalContextService->>code_SolicitudDocumentalContextErrorResponseFactory: CrearErrorSolicitud(codigo: string, requestId: string, etapa: string, causa: System.Exception? = null, usuarioId: int = 0, duracionMs: long = 0): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>
code_SolicitudDocumentalContextErrorResponseFactory->>code_SolicitudDocumentalErrorCatalog: ResolverErrorSolicitud(codigo: string): MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalErrorDescriptor
code_SolicitudDocumentalContextErrorResponseFactory->>code_DiagnosticoListadoDocumental: CompletarFallo<T>(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<T>, requestId: string, etapa: string, causa: System.Exception? = null, codigoResultado: int = 0): void
code_DiagnosticoListadoDocumental->>code_DiagnosticoListadoDocumental: ClasificarCausaDisponible(causa: System.Exception?, codigoResultado: int): (string? Codigo, string? Detalle)
code_SolicitudDocumentalContextErrorResponseFactory->>code_StorageErrorResponseFactory: Sanitize(raw: string?): string
code_SolicitudDocumentalContextErrorResponseFactory->>code_DiagnosticoListadoDocumental: RegistrarFallo<T>(logger: Microsoft.Extensions.Logging.ILogger, respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<T>, usuarioId: int, duracionMs: long, codigoPublico: string): void
opt listado original fallido disponible
code_SolicitudDocumentalContextService->>code_DiagnosticoListadoDocumental: PropagarFalloRepositorio<T>(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<T>, origen: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosQueryResultDto>, requestId: string): void
code_SolicitudDocumentalContextService->>code_DiagnosticoListadoDocumental: RegistrarFallo<T>(logger: Microsoft.Extensions.Logging.ILogger, respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<T>, usuarioId: int, duracionMs: long, codigoPublico: string): void
end
code_FronteraHttpSolicitudDocumental->>code_SolicitudDocumentalContextErrorResponseFactory: ObtenerEstadoHttpSolicitud(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>): int
Note over code_SolicitudDocumentalContextErrorResponseFactory: Sin causa conocida: null técnico, nunca supuesto MySQL. Código real sin excepción RESULTADO_n. SecondaryFailureCount separado. HTTP y logs correlacionados en Production, sin mensajes de proveedor/SQL/tokens.
```
