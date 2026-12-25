# Exploración y diseño de integración

| Repo | Ubicación real | Pieza | Responsabilidad actual | Entrada | Salida | Alcance454 |
|---|---|---|---|---|---|---|
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs | IndexarContextoSolicitudAsync / ReconciliarContextoSolicitudAsync | Inventario autorizado, disponibilidad, preparación y commit CAS | Request, actor, evento, correlación, cancelación | Proyección y seguimiento durable | Reutilizar desde consumidor de admisión |
| MiApp.Repository | Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SeguimientoIndexacionSolicitudRepository.cs | ReservarSiguienteAsync / GuardarSeguimientoEnTransaccionAsync | Seguimiento de contextos ya admitidos | Scope, reserva, contexto | Reintento/seguimiento persistidos | Mantener separado del tipo nuevo |
| DocuArchi.Api | Infrastructure/HostedServices/OcrWorkerHostedService.cs y OfficeWorkerHostedService.cs | EjecutarAliasAsync | Recuperación/despacho/reconciliación por scope | Alias, cancelación | Lote existente | Conectar admisiones iniciales antes del seguimiento |
| MiApp.Services | Service/GestorDocumental/AlmacenamientoDocumental/DocumentStorageOrchestrator.cs | ExecuteAsync | Prepare → transacción → fase física → Confirm | StorageContext | AlmacenarDocumentoResult | Componer adaptador; núcleo sin dependencia de Solicitud |
| MiApp.Services | Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs | ExecuteAsync y llamada a EnlistAsync | Commit de metadata y admisión común | Contexto, reserva y transacción | Resultado transaccional | Reutilizar misma transacción, sin commit propio |
| MiApp.Services | Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdmissionService.cs | StorageProcessingPhysicalManifest.VerifyAsync | Verificar XML, conjunto y hashes | Snapshot y raíz acreditada | Manifiesto o causa controlada | Reutilizar en recuperación, fuera de consulta |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/DocumentExtraction/SolicitudDocumentalExtractionService.cs | LeerReferenciasPreparadasAsync | Lectura435 con ACL, cobertura y límites | Request/actor | Datos preparados | Preservar contrato y efectos |

## Persistencia revisada en scripts

SCRUM-432/Sql/002-crear-tablas-contexto-solicitud.sql define ra_contex_solic_document_event con context_id nullable, event_type/event_status, payload_json, scope_key/event_key único, lease_owner/lease_until y reintentos. Permite proponer outbox previo al contexto sin crear otra tabla. La confirmación de esa estructura en la base real es tarea pendiente, no se deduce del script.

## Decisiones de seguridad

Resolver actor real de ambos módulos en servidor y revalidarlo en background; no equiparar identificadores numéricos de DA y Gestión. Solo referencias mínimas y manifiesto relativo en el sobre, sin JWT, credenciales ni texto. Una referencia no autoriza. Confirmación física y permiso son verificaciones distintas. Detalle completo en design.md.
