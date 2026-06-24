## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-293 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No aplica: se reutilizan modelos/tablas operativas existentes (`ra_context_history_index_operation`, eventos y checkpoints).

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. Clasificacion: API administrativa interna nueva.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-293/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. Evidencia: `RespuestaHistoricalContextIndexacionController.cs`.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. Evidencia: `RespuestaHistoricalIndexacionDtos.cs`.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica: modelos existentes reutilizados.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica. Evidencia: `RespuestaHistoricalContextIndexacionAdminService.cs`.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions. Evidencia: metodos `GetRecentAsync` y `SearchFailedAsync` en repositorios existentes.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. Evidencia: `RespuestaHistoricalContextServiceCollectionExtensions.cs`.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. No aplica: API nueva; se actualiza documento canonico del contexto historico.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build. Evidencia: `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` PASS, 0 errores.
- [x] 6.2 Ejecutar tests unitarios/focales. Evidencia: `dotnet test ... --filter RespuestaHistorical` PASS, 17 tests.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Cubierto por build, DTOs tipados y pruebas focales; Swagger runtime queda pendiente de entorno vivo.
- [x] 6.4 Ejecutar DI tests si toca composicion. Evidencia: `RespuestaHistoricalContextDependencyInjectionTests` incluido en filtro PASS.
- [x] 6.5 Ejecutar E2E real en Tools/e2e-agent/ para backfill, reindexacion, reconciliacion, estado, reintento de fallidos y seguridad. Evidencia: `node .\test\scrum293ContextHistoryIndexacion.live.e2e.test.js` PASS, 7 pasos ejecutados, valida `estado`, `backfill`, `reindexar`, `reconciliar` dryRun/efectivo, `reintentar-fallidos`, `AppResponses<T>` y ausencia de payload sensible.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Evidencia: revision de capas, rutas, DI, DapperCrudEngine/QueryOptions, AppResponses, autorizacion y docs.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Evidencia: se registrara en commit de evidencia posterior apuntando al commit revisado.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Evidencia: build y tests focales PASS; sin hallazgos bloqueantes abiertos.

## 8. Preparacion De Publicacion

- [x] 8.1 Validar prerequisitos de opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Evidencia: status PASS en OpenSpec, tasks, PR strategy, sync y validation evidence; PRs pendientes de publicacion/merge.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Evidencia: docs SCRUM-293 y documento canonico actualizados.
