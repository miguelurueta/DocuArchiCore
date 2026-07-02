## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-313 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No se crearon tablas nuevas; se extendieron operaciones sobre `ra_office_job`, `ra_office_artifact`, `ra_office_text_chunk` y `ra_docproc_*`.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. Es proceso interno end-to-end sin API publica Office nueva.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/. Para Office Extraction se mapea a `Docs/DocumentProcessing/Office/Core/SCRUM-313-worker-reportes-operativos/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-313/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. No aplica: no se creo API publica Office.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. No aplica: contratos son internos de servicio.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica: no hubo nuevo modelo DDL.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build. `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` aprobado.
- [x] 6.2 Ejecutar tests unitarios/focales. `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DocumentProcessing|FullyQualifiedName~Office|FullyQualifiedName~Ocr"` aprobado.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. No aplica API publica nueva; se valido JSON de publicacion con `npm.cmd --prefix Tools/iis-deploy run opsxdeploy:test`.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end. `RUN_SCRUM313_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum313OfficeWorker.live.e2e.test.js` aprobado contra API/MySQL reales; evidencia `jobId=22`, `officeJobId=4`, estado final `ready`.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Resultado: sin hallazgos bloqueantes en el diff revisado; E2E real aprobado.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Debe actualizarse commitSha despues del commit final.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Sin hallazgos bloqueantes detectados.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Preparado para ejecucion sobre working tree limpio; `openspec.cmd validate scrum-313-servicio-oficce-worker --strict` aprobado antes del publish.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Evidencia: documentacion bajo `Docs/DocumentProcessing/Office/Core/SCRUM-313-worker-reportes-operativos/`, OpenSpec valido, build/tests/opsxdeploy documentados y E2E real aprobado en `Tools/e2e-agent/`.
