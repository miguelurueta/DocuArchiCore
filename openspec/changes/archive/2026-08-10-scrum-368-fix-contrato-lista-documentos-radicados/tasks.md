## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-368 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-368/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [x] 4.3 Models solo en MiApp.Models si aplica.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales. Evidencia: 19 pruebas superadas con el filtro de ListaDocumentosRadicadoServiceTests y ListaDocumentosRadicadosContractRegressionTests.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Evidencia: contract tests incluidos en las 19 pruebas focales superadas.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Evaluar E2E en Tools/e2e-agent/. No ejecutado por falta de frontend integrado y de documento/gabinete autorizado; justificación formal en `Tools/e2e-agent/docs/SCRUM-368-E2E-no-ejecutado.md`.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Veredicto: aprobado sin hallazgos bloqueantes.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Evidencia final: commit exclusivo `f1d0d590` ligado al commit revisado `299b789e`; el CI de integración final pasó antes del merge de Core.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Se alineó el requestId HTTP y no quedaron hallazgos bloqueantes.

## 8. Publicacion

- [x] 8.1 Publicar la implementación con revisión arquitectónica aprobada y vigente. Se materializó en secuencia compatible mediante PRs #146 (DTOs), #261 (Services), #202 (API) y #490 (Core), todos fusionados tras CI PASS. El comando `orchestrate:publish` no se reejecuta tras esos merges porque reclasificaría repos ya integrados como `traceability_only` al no hallar diff pendiente.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentación actualizada y riesgos residuales. Entrega: contrato, pruebas focales, Swagger y documentación; riesgo residual: frontend debe enviar `SourceModule` válido y la E2E requiere documento/gabinete efímero autorizado.
