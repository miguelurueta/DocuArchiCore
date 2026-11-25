## 1. Discovery

- [x] 1.1 Revisar Jira SCRUM-503, prompt, exploración completa y antecedentes; fijar decisiones ya confirmadas y registrar el alcance pendiente en refinement.md y evidencia 001.
- [ ] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [ ] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [ ] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [ ] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Identificar actualización de APIs existentes y contrato/errores afectados, con preparación end to end backend y frontend separado; registrar aplicabilidad ERR-01..08, LEG y DOC.
- [x] 2.5 Fijar carpeta propia Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/ enlazada a SCRUM-405 y SCRUM-500.

## 3. Especificacion

- [ ] 3.1 Completar specs/jira-scrum-503/spec.md con requisitos finales.
- [ ] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [ ] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [ ] 4.1 Controller solo en DocuArchi.Api si aplica.
- [ ] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [ ] 4.3 Models solo en MiApp.Models si aplica.
- [ ] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [ ] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [ ] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [ ] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.
- [ ] 4.8 Aplicar LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol (verbo y objeto/finalidad), Async y XML util en metodos publicos/privados, interfaces y constructores incluidos primarios. summary explica comportamiento, param coincide con cada parametro real y returns describe resultados. Excepciones de nombre justificadas por compatibilidad; sin renombrado general historico.

## 5. Documentacion Tecnica

- [ ] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [ ] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [ ] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [ ] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [ ] 5.5 Aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md al cierre: contrastar documentacion existente con codigo, declarar alcance y diagramas requeridos en documentation-local.json de cada carpeta, inventario/casos de uso en diagram-contract.json y politica local-documentation.json del cambio. No reconstruir documentacion por duplicado ni modificar CI.

## 6. Pruebas

- [ ] 6.1 Ejecutar build.
- [ ] 6.2 Ejecutar tests unitarios/focales.
- [ ] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [ ] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Ejecutar inventarios locales SCRUM-503 y lista-documentos; registrar 002/003 y decisión de reutilizar los runners de contexto/listado 392/405/407 en 07-Pruebas.md. No se ejecutaron login, API ni SQL. E2E real supervisada y aceptación runtime permanecen pendientes.
- [ ] 6.6 Ejecutar npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json> sobre repositorios/base del cambio; inspeccionar inventario y exclusiones, corregir nombres genericos y XML ausente/vacio/inconsistente. No confundir estructura valida con significado correcto.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [ ] 7.3 Declarar apiErrorReview.scope y reason; para APIs nuevas o cambios de errores aportar evidencia de codigo, pruebas ejecutadas y resultados por ERR-01..08 con SHA256. Un PASS textual no acredita implementacion.
- [ ] 7.4 Corregir hallazgos bloqueantes antes de orchestrate:publish.
- [ ] 7.5 Revisar significado en espanol, comportamiento, errores y efectos por miembro afectado; registrar reviewedBy, reviewedAtUtc, id, sourceHash, status y explanation en architecture-review.json.codeReadabilityReview; justificar nombres impuestos por framework/dependencia/contrato. Ejecutar validador con -Verify antes de publish. Traspasar explicitamente LEG-01..08 y AGENTS.md a repos hermanos.
- [ ] 7.6 Ejecutar validacion documental final solo local: npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath <documentation-local.json>. Corregir diagramas/simbolos/firmas/inventario/casos y pendientes; conservar reporte vigente por hashes. La prueba estructural no demuestra fidelidad completa del comportamiento. Sin tareas nuevas en CI.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
