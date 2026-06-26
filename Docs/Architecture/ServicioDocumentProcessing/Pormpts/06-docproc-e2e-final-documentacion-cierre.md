# Prompt 06 - E2E final Document Processing y cierre documental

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
Arquitecto senior de calidad enterprise para cierre E2E, evidencia, documentacion y readiness operativa.

## CONTEXTO
Depende de Prompts 01-05 y de servicios OCR/Office internos.

## OBJETIVO
Ejecutar y documentar el E2E completo de Document Processing con las tres fuentes y los dos procesadores internos.

## RESTRICCIONES CRITICAS
- No simular exito E2E.
- No usar permisos hardcodeados.
- No ocultar fallos de OCR/Office.
- No cerrar si no hay evidencia SQL.

## ESTRUCTURA AFECTADA
- Tests E2E Tools/e2e-agent/.
- Documentacion tecnica del SCRUM.
- Documentos de arquitectura.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
No crear servicios nuevos salvo ajustes de cierre. Usar componentes implementados en prompts anteriores.

## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Ejecutar E2E: temporary-upload, stored-document, physical-path, OCR, Office, unsupported, artifacts y reportes.

## OBSERVABILIDAD OBLIGATORIA
Evidencia cruzada: a_docproc_job, a_docproc_artifact, a_docproc_event, a_ocr_job/a_office_job, logs con operationId.

## PRUEBAS OBLIGATORIAS
Build, unit, focal, contract, DI, repository, E2E real completo.

## E2E
Casos obligatorios:
1. temporary-upload con archivo PDF/imagen.
2. temporary-upload con Office si perfil upload lo permite.
3. stored-document real.
4. physical-path interno.
5. OCR real.
6. Office real.
7. caso negativo unsupported/fail.

## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, si el SCRUM real define dominio/componente, reemplazar placeholders por la ruta real. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Actualizar ServicioDocumentProcessing, SevicioOCR, ServicioOfficeExtraction y carpeta tecnica del SCRUM con evidencia E2E, comandos, SQL, resultados y riesgos.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar cualquier documento que contradiga el flujo final.

## CRITERIOS DE ACEPTACION
E2E real completo pasa o documenta fallos reales bloqueantes; evidencia SQL y documental completa.
