# 02-Secuencia

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autorizado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Query as StorageProcessingTextQueryService [code]
  participant code_Auth as IStorageProcessingReadAuthorizationRepository [code]
  participant code_Version as IStorageProcessingTextVersionService [code]
  participant code_Chunks as IStorageProcessingTextQueryRepository [code]
  external_Cliente->>code_Api: ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>>>
  code_Api->>code_Query: ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>
  code_Query->>code_Auth: ConsultarGabineteVisibleAsync(alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string?>
  code_Query->>code_Version: VerificarVersionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
  code_Query->>code_Chunks: ConsultarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
  Note over code_Query: Revalida permiso y version antes de la pagina, sin iniciar extraccion
```
