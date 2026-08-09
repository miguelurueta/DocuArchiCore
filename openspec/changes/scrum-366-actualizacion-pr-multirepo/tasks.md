## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-366 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo (no aplica: tooling sin modelo).

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar que el cambio es un FIX de tooling/orquestador, no una API.
- [x] 2.5 Confirmar ruta de documentación técnica existente en Docs/Architecture/orquestador/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-366/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explícita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica (no aplica).
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica (no aplica).
- [x] 4.3 Models solo en MiApp.Models si aplica (no aplica).
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica (no aplica).
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions (no aplica).
- [x] 4.6 DI nuevo en extension method del módulo, nunca directamente en Program.cs (no aplica).
- [x] 4.7 Contrato AppResponses/API (no aplica: no se modifica una API).

## 5. Documentacion Tecnica

- [x] 5.1 Actualizar documentación existente en Docs/Architecture/orquestador/.
- [x] 5.2 Ubicar PROMPT-06 como documentación del FIX antes de crear otra.
- [x] 5.3 Documentación API/frontend/diagramas (no aplica: tooling).
- [x] 5.4 Documentar funciones, estados, dependencias, pruebas y riesgos en PROMPT-06 y design.md.

## 6. Pruebas

- [x] 6.1 Ejecutar build (no aplica: el cambio es PowerShell/Node tooling; la suite se ejecuta con npm).
- [x] 6.2 Ejecutar tests focales de `Tools/jira-open` (`npm.cmd --prefix Tools/jira-open test`).
- [x] 6.3 Contract tests API/DTO (no aplica).
- [x] 6.4 DI tests (no aplica).
- [x] 6.5 E2E de API (no aplica: cambio de tooling).

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revisión contra backend-architecture-review sobre el commit de implementación.
- [x] 7.2 Registrar evidencia ligada al commit revisado en architecture-review.json (`052e0e26`).
- [x] 7.3 No se detectaron hallazgos bloqueantes en la revisión focal; la compuerta de dependencias es fail-closed.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revisión arquitectónica aprobada y vigente (bloqueado por build `full_reconstruct` con DLL bloqueada en `MiApp.DTOs`).
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentación actualizada y riesgos residuales en PROMPT-06 y el PR.
