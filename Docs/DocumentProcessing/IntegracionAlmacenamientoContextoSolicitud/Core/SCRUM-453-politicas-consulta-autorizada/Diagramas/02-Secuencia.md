# Secuencia de lectura autorizada

Flujo de documento directo: controller/caso de uso → autorización → versión/conjunto → fragmentos → nueva acreditación → DTO/envelope. Las firmas completas son exigidas por DOC; en03/05 está la explicación legible. La comprobación de versión utiliza lectura física pura de452, no admisión. Proyección a DTO es explícita, sin capa mapper adicional. Search repite esta lectura por candidato antes de contar/paginar; su orden y presupuesto están en02/05.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autorizado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Query as StorageProcessingTextQueryService [code]
  participant code_Auth as IStorageProcessingReadAuthorizationRepository [code]
  participant code_Version as IStorageProcessingTextVersionService [code]
  participant code_Chunks as IStorageProcessingTextQueryRepository [code]
  participant external_MySQL as MySQL y artefactos previos [external]
  external_Cliente->>code_Api: ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>>>
  code_Api->>code_Query: ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>
  code_Query->>code_Auth: ConsultarGabineteVisibleAsync(alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string?>
  code_Query->>code_Version: VerificarVersionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
  code_Query->>code_Chunks: ConsultarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
  code_Chunks->>external_MySQL: SELECT parametrizado de identidad y artefacto exactos [external]
  external_MySQL-->>code_Chunks: Fragmentos internos dentro del presupuesto [external]
  code_Query->>code_Auth: Revalidar permiso actual antes de entrega [concept]
  code_Query->>code_Version: Revalidar ultima intencion y conjunto [concept]
  code_Query-->>code_Api: Proyeccion explicita de DTO con availability y diagnostics [concept]
  code_Api-->>external_Cliente: 200 AppResponses y X-Correlation-ID o rechazo seguro [external]
```
