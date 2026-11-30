# Secuencia — GET /api/document-processing/storage/intents

Total/página comparten scope y filtros. Orden ID descendente. Es estado de intención, no disponibilidad de texto ni permiso documental.

[Guía individual](../../04-GET-Intenciones.md) · [Índice de diagramas](README.md). La secuencia muestra el camino principal y decisiones críticas, no todos los helpers/ramas. JWT y binding preceden al action según la frontera común. Las llamadas code llevan firma exacta y propietario real; participantes external identifican DB/cliente o dependencias previas fuera de26 fuentes, con motivo en diagram-contract.json. Las selecciones/joins y transacciones se describen junto a su repositorio, sin prometer conexión distribuida con el físico.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autenticado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingAdministrationService [code]
  participant external_DB as MySQL InnoDB [external]
  participant code_P2 as StorageProcessingAdministrativeReadRepository [code]
  external_Cliente->>code_Api: ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>>>
  code_Api->>code_Servicio: ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>
  code_Servicio->>code_Servicio: AcreditarAdministrador(): int
  code_Servicio->>code_Servicio: ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
  code_Servicio->>code_Servicio: ResolverGabineteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<string>
  code_Servicio->>code_P2: ConsultarIntencionesAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, status: string?, page: int, pageSize: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPage>
  code_P2->>external_DB: COUNT y pagina de intent con mismo scope cabinet y filtros via Store [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
  loop Cada item de la pagina
    code_Servicio->>code_Servicio: ProyectarIntencion(row: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto
  end
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>external_Cliente: 200 items total y pagina administrativa con AppResponses y correlacion [concept]
  Note over code_Api,code_Servicio: Rechazos del action usan filtro local y catalogo seguro descritos en el contrato
```

Errores/alternativas completas y respuestas: documento individual. Evidencia de comportamiento: E2E-04 histórico, sin nueva ejecución por diagramar.
