# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/*/Terminar`, `Infrastructure/DependencyInjection` | Controller y DI | Mantener endpoints y componer la modalidad gestionada | claims, route, body, flag | `AppResponses<T>` | HTTP/composición |
| MiApp.DTOs | `DTOs/*/Terminar` | DTO | Exponer preview token y tokenVersion sin IDs destino | política resuelta | JSON público | contrato |
| MiApp.Models | `Models/Workflow/Terminar` | Models | Tipar resolución, fingerprint y plan | estado confiable | modelos internos | dominio |
| MiApp.Services | `Service/*/Terminar` | Service | Resolver, emitir/revalidar preview y orquestar commit | actor, tarea, token | resultado tipado | aplicación |
| MiApp.Repository | `Repositorio/Workflow/Terminar` | Repository | Leer respuesta/destino y persistir UoW | IDs confiables | cardinalidad/modelos | persistencia |
| MiApp.Repository | `Repositorio/Radicador/Tramite` | Repository/builder | Conservar semántica física legacy al radicar | DTO semántico | columnas/parámetros | compatibilidad |
| DocuArchiCore | `tests`, `Tools/e2e-agent`, `Docs`, `openspec` | Tests/documentación | Verificar y trazar el cambio | solución compuesta | evidencia | calidad |

## Controller y contrato

Los controllers existentes conservan ruta, autenticación y `AppResponses<T>`; no acceden a Repository. Los errores se traducen mediante catálogos/factories sanitizados con `Code`, `UserMessage` y `requestId`.

## Service y modelos

`WorkflowManagedDestinationResolver` centraliza autorización, radicado, respuesta, aprobaciones y destino. `WorkflowTerminationPreparationResolver` valida token/fingerprint y produce el plan; `CompleteWorkflowTaskService` mantiene separadas las ramas ManualConnector y ManagedDestination.

## Repository y persistencia

`WorkflowManagedDestinationRepository` usa consultas parametrizadas y `Limit=2`. Las tablas relevantes son `ra_respuesta_radicado`, `remit_dest_interno`, `usuario_workflow`, `grupos_workflow` y `listado_actividades_workflow`. No usa `Remit_Dest_Interno_id_Remit_Dest_Int` ni `Destinatario_Externo_id_Dest_Ext` como fuente del destino gestionado.

## DTO, DI y observabilidad

El DTO omite IDs autoritativos. Las interfaces se registran por extension methods con lifetime scoped; el token service usa opciones validadas. Los logs registran fase, código y requestId, nunca token protegido, SQL ni credenciales.

## Pruebas

184 pruebas de regresión corregida y un E2E MySQL/Kestrel real aprobado. Detalle en `07-Pruebas.md` y `01-Evidencia-Y-Operacion.md`.
