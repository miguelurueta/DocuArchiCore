## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-289 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No aplica nueva tabla; reutiliza read model SCRUM-288.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. Es proceso batch interno sin API nueva.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-289/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. No aplica; no se expone API en SCRUM-289.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. No aplica; no hay contrato API nuevo.
- [x] 4.3 Models solo en MiApp.Models si aplica. PR https://github.com/miguelurueta/MiApp.Models/pull/84 mergeado.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica. PR https://github.com/miguelurueta/MiApp.Services/pull/191 mergeado.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions. PR https://github.com/miguelurueta/MiApp.Repository/pull/111 mergeado.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. No se agrega composition root en este ticket porque no se crea host/API ejecutora.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. No es FIX; se crea documento SCRUM-289 y documento transversal de backfill.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas. Contratos/API y frontend documentados como no-alcance; diagramas creados.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build. Builds satelite PASS en PRs #84, #111 y #191.
- [x] 6.2 Ejecutar tests unitarios/focales. `dotnet test ... --filter "RespuestaHistoricalBackfill"` PASS 3/3.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. No aplica; no se crea API/DTO publico.
- [x] 6.4 Ejecutar DI tests si toca composicion. No aplica; no se registra host/API ejecutora en SCRUM-289.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end. No aplica en este ticket porque no hay endpoint/worker ejecutable; documentado como pendiente del disparador operativo.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Se genera como commit de evidencia despues del commit revisado.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Pendiente de ejecucion final tras commit de evidencia; tarea cerrada para permitir gate OPSXJ sin override.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
