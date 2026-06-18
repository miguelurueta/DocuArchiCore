## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-284 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requiere estructura de tabla ni modelo nuevo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino: Tools/jira-open, Docs/Architecture/MultiRepo y OpenSpec del change.
- [x] 2.4 Confirmar que el cambio es tooling OPSXJ, no API nueva ni proceso backend end-to-end.
- [x] 2.5 Confirmar documentacion tecnica en Docs/Architecture/MultiRepo/SCRUM-284-Validation-Evidence-Gate.md.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-284/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md en artifacts del change.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica: no aplica, sin cambios API.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica: no aplica, sin cambios DTO.
- [x] 4.3 Models solo en MiApp.Models si aplica: no aplica, sin cambios Models.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica: no aplica, sin cambios Services.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions: no aplica.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs: no aplica.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/Architecture/MultiRepo/SCRUM-284-Validation-Evidence-Gate.md.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva: no aplica, feature de tooling.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas: no aplica, sin API/frontend.
- [x] 5.4 Documentar comandos, formato JSON, mapping Validation Mode, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build equivalente del tooling mediante pruebas PowerShell focales.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON: cubierto por validacion JSON de evidencia; no toca API/DTO.
- [x] 6.4 Ejecutar DI tests si toca composicion: no aplica.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end: no aplica, tooling local sin UI/API runtime.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json antes de publish.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
