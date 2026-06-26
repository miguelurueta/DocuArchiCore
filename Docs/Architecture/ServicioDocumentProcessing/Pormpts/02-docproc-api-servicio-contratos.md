# Prompt 02 - API y servicio de consumo Document Processing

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
Arquitecto senior API-first .NET para endpoints criticos, contratos AppResponses y seguridad por claims.

## CONTEXTO
Depende del Prompt 01. Document Processing debe ser la unica API publica para consumo OCR/Office.

## OBJETIVO
Crear API y IDocumentProcessingService para crear jobs, consultar estado, consultar artefactos, retry y cancel.

## RESTRICCIONES CRITICAS
- No recibir binarios grandes directamente.
- No implementar otro upload chunk.
- No exponer rutas fisicas.
- No decidir OCR/Office en cliente.
- No hardcodear permisos.

## ESTRUCTURA AFECTADA
- DocuArchi.Api/Controllers/<Dominio>/<Componente>/
- MiApp.DTOs/DTOs/<Dominio>/<Componente>/
- MiApp.Services/Service/<Dominio>/<Componente>/DocumentProcessing/Api/
- DI modular.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- DocumentProcessingController
- IDocumentProcessingService
- DTOs submit/status/artifacts/retry/cancel.

## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
POST crea job con source 	emporary-upload, stored-document o physical-path interno. GET consulta status. GET artifacts devuelve referencias seguras. POST retry/cancel aplica permisos.

## OBSERVABILIDAD OBLIGATORIA
requestId, usuarioId, operationId, sourceType, stableSourceId, processorType, durationMs, errorCode, metaStatus, UserMessage.

## PRUEBAS OBLIGATORIAS
Controller tests, contract tests, service unit tests, DI tests, build, focal.

## E2E
E2E API con submit/status usando fuente simulada o fixture sin ejecutar OCR/Office real todavia.

## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, si el SCRUM real define dominio/componente, reemplazar placeholders por la ruta real. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Documentar API, request/response, errores, permisos, Swagger, ejemplos y contratos.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar docs que describan llamadas directas a OCR/Office como API principal.

## CRITERIOS DE ACEPTACION
API segura, contratos documentados, tests pasan.
