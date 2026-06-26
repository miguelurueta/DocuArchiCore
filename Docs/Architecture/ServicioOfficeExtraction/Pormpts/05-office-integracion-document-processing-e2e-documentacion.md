# Prompt 05 - Integracion Office con Document Processing y E2E real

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

Si no crea API publica, debe documentar `No aplica API publica`; el consumo entra por `IDocumentProcessingService` o API Document Processing.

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

## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.


## ORGANIZACION DE CARPETAS Y DEUDA TECNICA DE RAIZ

El repo tiene rutas existentes donde quedaron archivos grandes en la raiz del modulo junto a subcarpetas especializadas. Ejemplo real:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/`

En esa ruta existen archivos raiz y subcarpetas:

- `IRespuestaHistoricalDocumentExtractionAdminService.cs`
- `IRespuestaHistoricalDocumentExtractionService.cs`
- `Ocr/`
- `Office/`

Regla obligatoria para esta implementacion:

- No crear nuevos servicios, DTOs, helpers, repositories ni clases de soporte sueltos en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Crear una carpeta especializada por responsabilidad tecnica.
- Usar `Core/` solo si el modulo ya tiene esa convencion o si se crea una capa comun claramente justificada.
- Para OCR, nuevos componentes deben vivir bajo subcarpetas como `Ocr/Configuration/`, `Ocr/Processing/`, `Ocr/Artifacts/`, `Ocr/Workers/`, `Ocr/Reports/` o equivalente.
- Para Office, nuevos componentes deben vivir bajo subcarpetas como `Office/Configuration/`, `Office/Extraction/`, `Office/Conversion/`, `Office/Artifacts/`, `Office/Workers/`, `Office/Reports/` o equivalente.
- Si se modifica un archivo existente en raiz, debe ser por compatibilidad o fachada; no agregar ahi nuevas responsabilidades extensas.
- Si se detecta deuda tecnica en raiz, documentarla como deuda existente y no ampliarla.

Regla equivalente para documentacion:

- No dejar archivos tecnicos sueltos en la raiz del directorio de documentacion.
- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio, por ejemplo `Docs/Architecture/ServicioOfficeExtraction/README.md`, solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.

## ROL ESPERADO
Arquitecto senior de integracion backend enterprise para cerrar Office Extraction dentro de Document Processing.

## CONTEXTO
Depende de Prompts 01-04 y de Docs/Architecture/ServicioDocumentProcessing/README.md.

## OBJETIVO
Integrar Office como procesador interno de Document Processing, soportando 	emporary-upload, stored-document y physical-path, con E2E real y documentacion final.

## RESTRICCIONES CRITICAS
- No crear endpoint publico Office separado.
- No subir chunks desde Office.
- No obligar a re-subir documentos almacenados.
- No invocar OCR si Office entrega texto valido.
- No usar permisos hardcodeados.

## ESTRUCTURA AFECTADA
- IDocumentProcessingService.
- Orquestador Document Processing.
- IOfficeExtractionService.
- a_docproc_* y a_office_*.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- DocumentProcessingOrchestrator selecciona processor OFFICE.
- Resolver temporary-upload.
- Resolver stored-document.
- Resolver physical-path interno.

## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Document Processing resuelve fuente, detecta Office, crea a_docproc_job, crea a_office_job, ejecuta Office sync/async, refleja artefactos en a_docproc_artifact, devuelve estado comun.

## OBSERVABILIDAD OBLIGATORIA
Trazabilidad cruzada a_docproc_job.id, a_office_job.id, operationId, stableSourceId, sourceType, processorType OFFICE, status comun/especializado, errorCode.

## PRUEBAS OBLIGATORIAS
Routing Office/no OCR, temporary-upload, stored-document, physical-path, artifact reflection, permisos/ownership, build, DI, focal, contract si API cambia.

## E2E
E2E real: physical-path Office, stored-document Office, temporary-upload Office con chunk existente, caso negativo unsupported/converter_unavailable. Validar a_docproc_* y a_office_*.

## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Office Extraction, si el SCRUM real define dominio/componente, reemplazar placeholders por la ruta real. Mantener referencia cruzada en:

`Docs/Architecture/ServicioOfficeExtraction/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Actualizar Docs/Architecture/ServicioDocumentProcessing/README.md y Docs/Architecture/ServicioOfficeExtraction/README.md con flujo final, API/servicio, fuentes, evidencia E2E, tablas y permisos.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar documentos que indiquen consumo directo de Office o ausencia de fuente stored-document.

## CRITERIOS DE ACEPTACION
Document Processing invoca Office internamente, E2E real pasa, documentacion final actualizada.


