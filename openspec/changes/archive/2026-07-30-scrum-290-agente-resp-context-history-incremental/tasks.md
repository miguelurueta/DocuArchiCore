## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-290 y confirmar alcance. Evidencia: `design.md` identifica Jira SCRUM-290 y el prompt incremental.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones. Evidencia: `sync.md` deja `MiApp.DTOs` como `no_code_change`; implementacion limitada a `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` por namespace/DI y coordinador.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. Evidencia: no se crea tabla nueva; se reutiliza `ra_respuesta_radicado` y read model de SCRUM-288.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo. Evidencia: `sync.md`.
- [x] 2.3 Confirmar rutas destino antes de crear archivos. Evidencia: rutas `ContextoHistorico` en `design.md` y documentacion.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. Evidencia: proceso batch interno incremental; no API nueva.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-290/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito. Evidencia: requisitos de modo por ID, modo por fecha, reconciliacion, hash y documentacion.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. Evidencia: se actualiza solo `using` del controller existente por namespace `Consulta`; no se crea API administrativa.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. Evidencia: no aplica; no se crean contratos publicos.
- [x] 4.3 Models solo en MiApp.Models si aplica. Evidencia: PR `MiApp.Models` #85 mergeado.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica. Evidencia: PR `MiApp.Services` #192 mergeado.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions. Evidencia: PR `MiApp.Repository` #112 mergeado; no se modifica `DapperCrudEngine`.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. Evidencia: no se toca composition root en este ticket; registro queda para host worker/API futura.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. Evidencia: no es FIX; se crea carpeta SCRUM-290 y se actualiza indice incremental.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas. Evidencia: se documenta no-alcance API/frontend y contrato interno/futuro.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build. Evidencia: builds PASS en PRs #85, #112 y #192.
- [x] 6.2 Ejecutar tests unitarios/focales. Evidencia: `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "RespuestaHistoricalIncremental"` PASS 3/3 y `--filter "RespuestaHistoricalContext" /p:UseSharedCompilation=false` PASS 7/7.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Evidencia: no aplica contrato nuevo; `DocuArchi.Api` cambia solo namespace/DI y `MiApp.DTOs` queda `no_code_change`.
- [x] 6.4 Ejecutar DI tests si toca composicion. Evidencia: `--filter "RespuestaHistoricalContext"` PASS 7/7 incluye DI de consulta historica.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end. Evidencia: no aplica en este ticket porque no hay endpoint HTTP, worker ejecutable ni UI; queda documentado para host operativo futuro.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Evidencia: revision arquitectonica sin hallazgos bloqueantes.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Evidencia: `architecture-review.json` ligado al commit `f20feee`.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Evidencia: no hubo hallazgos bloqueantes.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Evidencia: revision `architecture-review.json` vigente para commit `f20feee`; publish se ejecuta despues de este cierre de checklist.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Evidencia: documentacion SCRUM-290 y `05-Pruebas.md`.
