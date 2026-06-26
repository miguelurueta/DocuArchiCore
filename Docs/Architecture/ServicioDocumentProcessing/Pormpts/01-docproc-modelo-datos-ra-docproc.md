# Prompt 01 - Modelo de datos comun ra_docproc_

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir `opsxj prompt-review`.

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

Si crea/modifica API/controller debe exigir `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, controller sin SQL, No acceso directo a repositories desde controller, Delegar a service/use case, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code`, `UserMessage`.

Repository: usar `DapperCrudEngine`, `QueryOptions`, prohibir Entity Framework y SQL concatenado.

DI: usar extension method modular. Program.cs debe limitarse a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`. Prohibido registrar servicios uno a uno en Program.cs.

Documentacion tecnica obligatoria en:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Archivos minimos:

01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md

Los archivos que no apliquen deben existir y explicar `No aplica` con justificacion tecnica. Documentar funciones, parametros, retorno y errores. Si es FIX/actualizacion/deuda tecnica, ubicar y actualizar documentacion existente o solicitar ruta al usuario si no se encuentra.

Pruebas obligatorias: build, unit, focal, contract si hay API/DTO, DI si hay registros, repository si hay repositorios, E2E real en `Tools/e2e-agent/` cuando aplique.

Observabilidad: incluir `requestId`, `usuarioId`, `operationId`, `stableSourceId`, `durationMs`, `errorCode`, `metaStatus`, `Code`, `UserMessage`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## ORGANIZACION DE CARPETAS Y DEUDA TECNICA DE RAIZ

No crear nuevos servicios, DTOs, helpers, repositories ni clases de soporte sueltos en la raiz de un directorio que ya tiene subcarpetas especializadas. Crear una carpeta especializada por responsabilidad tecnica.

Para Document Processing usar subcarpetas como:

- `DocumentProcessing/Core/`
- `DocumentProcessing/Api/`
- `DocumentProcessing/Orchestration/`
- `DocumentProcessing/Sources/`
- `DocumentProcessing/Artifacts/`
- `DocumentProcessing/Workers/`
- `DocumentProcessing/Reports/`
- `DocumentProcessing/Configuration/`

Si se modifica un archivo existente en raiz, debe ser por compatibilidad o fachada; no agregar ahi nuevas responsabilidades extensas.

La documentacion debe crear carpeta propia por prompt y subcarpetas `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/` cuando aplique.

## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.

## ROL ESPERADO
Arquitecto senior .NET/MySQL especializado en orquestacion documental, trazabilidad comun, jobs asincronos y MySQL 5.1.

## CONTEXTO
Document Processing es la capa superior aprobada sobre OCR y Office. Documentos base:
- Docs/Architecture/ServicioDocumentProcessing/README.md
- Docs/Architecture/SevicioOCR/README.md
- Docs/Architecture/ServicioOfficeExtraction/README.md

## OBJETIVO
Implementar modelo comun a_docproc_* para job padre, artefactos comunes y eventos de orquestacion.

## RESTRICCIONES CRITICAS
- No mezclar detalle OCR en a_docproc_*.
- No mezclar detalle Office en a_docproc_*.
- No crear upload chunk nuevo.
- No obligar a re-subir stored-document.
- MySQL 5.1: no JSON nativo, no CHECK, no features modernas.

## ESTRUCTURA AFECTADA
- MiApp.Models/Models/.../DocumentProcessing/
- MiApp.Repository/Repositorio/.../DocumentProcessing/
- MiApp.Services/Service/.../DocumentProcessing/
- DocuArchi.Api/Infrastructure/DependencyInjection/

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IDocumentProcessingJobRepository
- IDocumentProcessingArtifactRepository
- IDocumentProcessingEventRepository
- IDocumentProcessingJobFactory

## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Document Processing crea a_docproc_job, luego selecciona procesador interno OCR/Office/PDF_TEXT/UNSUPPORTED y guarda processor_type + processor_job_id.

## OBSERVABILIDAD OBLIGATORIA
Eventos job_created, source_resolved, processor_selected, processor_job_created, rtifact_registered, processing_completed, processing_failed.

## PRUEBAS OBLIGATORIAS
Repository tests, DI tests, unit factory tests, build, prueba focal.

## E2E
No procesa documentos reales en este prompt. Validar creacion de job/event/artifact comun con datos controlados.

## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, si el SCRUM real define dominio/componente, reemplazar placeholders por la ruta real. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Actualizar Docs/Architecture/ServicioDocumentProcessing/README.md con DDL final, tablas, relaciones, indices, consultas operativas, rollback y compatibilidad.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar documentos que no mencionen a_docproc_* como capa comun.

## CRITERIOS DE ACEPTACION
SQL, repositorios, modelos, DI y pruebas pasan.
