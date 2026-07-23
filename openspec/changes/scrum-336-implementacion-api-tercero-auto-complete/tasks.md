## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-336 y confirmar alcance. Evidencia: `design.md` contiene alcance de API candidata autocomplete campos tercero.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones. Evidencia: DocuArchi.Api, MiApp.DTOs, MiApp.Services, MiApp.Repository y DocuArchiCore.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. Evidencia: no se creo modelo ni tabla nueva; se reutiliza metadata y plantilla validada.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. Evidencia: API nueva aditiva.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/. Evidencia: `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-336-autocomplete-campos-tercero/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-336/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito. Evidencia: tests focales de controller/service/repository.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [x] 4.3 Models solo en MiApp.Models si aplica. Evidencia: no se requirio modelo nuevo.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. Evidencia: no se agrego dependencia nueva; se reutiliza `AddTercerosPlantillaValidacion`.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. Evidencia: no es FIX; se ubico documentacion previa SCRUM-332 a SCRUM-335.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos. Evidencia: `opsxj:docs-review` PASS.

## 6. Pruebas

- [x] 6.1 Ejecutar build. Evidencia: `dotnet build DocuArchiCore.sln` correcto, 0 errores.
- [x] 6.2 Ejecutar tests unitarios/focales. Evidencia: 48 tests `TercerosPlantillaValidacion` superados.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Evidencia: controller test valida `AppResponses<List<TerceroCampoAutocompleteOptionDto>>`.
- [x] 6.4 Ejecutar DI tests si toca composicion. Evidencia: filtro `TercerosPlantillaValidacion` incluyo DI existente.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end. Evidencia: agregado `Tools/e2e-agent/test/scrum336TercerosAutocomplete.live.e2e.test.js`; `npm.cmd test -- test\scrum336TercerosAutocomplete.live.e2e.test.js` ejecutado con 1 test omitido por faltar `RUN_SCRUM336_LIVE_E2E=1`, `E2E_USER`, `E2E_PASSWORD` y backend/BD real.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Evidencia: `architecture-review.json` con veredicto approved.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Nota: refrescar `commitSha` despues del commit funcional final.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Evidencia: sin hallazgos bloqueantes; `docs-review` paso.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Evidencia: revision arquitectonica aprobada, PR Composition Strategy completo y publish ejecutado en esta continuacion.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Evidencia: entrega resumida al cierre con build/tests/docs/E2E live preparado y riesgo residual de corrida live completa si no hay credenciales.
