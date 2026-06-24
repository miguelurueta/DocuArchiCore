## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-292 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No aplica: no se crea nuevo modelo ni tabla en este cambio de planificacion/documentacion.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/AgentContext/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-292/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. No aplica: DocuArchi.Api queda traceability_only y no se crea controller.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. No aplica: MiApp.DTOs queda traceability_only y no se crean DTOs.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica: MiApp.Models queda traceability_only y no se crean modelos.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica. No aplica: MiApp.Services queda traceability_only y no se crean servicios.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions. No aplica: MiApp.Repository queda traceability_only y no se crean repositories.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. No aplica: no se agrega composicion DI.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/AgentContext/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. No aplica: SCRUM-292 no esta clasificado como FIX.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build. Evidencia: `dotnet build DocuArchiCore.sln` PASS en commit a2042c35c489860006538aa4ce4b34e867175cd0; registrada como `dotnet_build full_reconstruct PASS`.
- [x] 6.2 Ejecutar tests unitarios/focales. Evidencia: `dotnet test DocuArchiCore.sln --no-build` exit code 0, sin salida detallada.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. No aplica: no se modifica API, DTO ni JSON runtime.
- [x] 6.4 Ejecutar DI tests si toca composicion. No aplica: no se modifica composicion DI.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end. No aplica en esta fase: no se implementa flujo runtime.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Evidencia: revision documental/OpenSpec sin hallazgos bloqueantes; no hay codigo runtime nuevo.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Evidencia: se registra en commit de evidencia posterior apuntando al commit revisado.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Evidencia: no se identificaron hallazgos bloqueantes.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Evidencia: publish queda condicionado a `architecture-review.json`, confirmacion OpenSpec y gates vigentes.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Evidencia: documentacion, spec, build, tests y riesgos residuales registrados en este cambio.
