## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-247 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-247/spec.md con requisitos finales.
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
- [x] 4.8 Aplicar LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol (verbo y objeto/finalidad), Async y XML util en metodos publicos/privados, interfaces y constructores incluidos primarios. summary explica comportamiento, param coincide con cada parametro real y returns describe resultados. Excepciones de nombre justificadas por compatibilidad; sin renombrado general historico.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 Aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md al cierre: contrastar documentacion existente con codigo, declarar alcance y diagramas requeridos en documentation-local.json de cada carpeta, inventario/casos de uso en diagram-contract.json y politica local-documentation.json del cambio. No reconstruir documentacion por duplicado ni modificar CI.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.
- [x] 6.6 Ejecutar npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json> sobre repositorios/base del cambio; inspeccionar inventario y exclusiones, corregir nombres genericos y XML ausente/vacio/inconsistente. No confundir estructura valida con significado correcto.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Declarar apiErrorReview.scope y reason; para APIs nuevas o cambios de errores aportar evidencia de codigo, pruebas ejecutadas y resultados por ERR-01..08 con SHA256. Un PASS textual no acredita implementacion.
- [x] 7.4 Corregir hallazgos bloqueantes antes de orchestrate:publish.
- [x] 7.5 Revisar significado en espanol, comportamiento, errores y efectos por miembro afectado; registrar reviewedBy, reviewedAtUtc, id, sourceHash, status y explanation en architecture-review.json.codeReadabilityReview; justificar nombres impuestos por framework/dependencia/contrato. Ejecutar validador con -Verify antes de publish. Traspasar explicitamente LEG-01..08 y AGENTS.md a repos hermanos.
- [x] 7.6 Ejecutar validacion documental final solo local: npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath <documentation-local.json>. Corregir diagramas/simbolos/firmas/inventario/casos y pendientes; conservar reporte vigente por hashes. La prueba estructural no demuestra fidelidad completa del comportamiento. Sin tareas nuevas en CI.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->

## Discovery decisions
1.3, 4.1, 4.2, 4.3, 4.5 y 4.7: No aplica al delta: sin tablas, Controllers, DTOs, modelos, repositorios ni cambios HTTP. No se exige un modelo o DDL ficticio para marcar estas decisiones. Implementacion limitada a Services y DI de API; contratos existentes reutilizados. Los hallazgos nuevos y la evidencia se registran en la carpeta propia de SCRUM-247.

## Evidencia de avance local

4.4/4.6: Services b560574bd75714b9ee4e6d07f5544eb410ac8037; API ccef7e0bd4b0927dd3a35dfaacb99942cc226b3b. 4.8 y 6.6: 16 miembros, revision semantica y -Verify sin hallazgos. 6.1: build Release con 0 errores. 6.2/6.4: 68 focales correctas incluidas DI, timeout y concurrencia. 6.3: no cambia HTTP/DTO/JSON; regresiones funcionales de frontera correctas en suite MySQL, pero la suite global tiene un fallo documental historico que bloquea cierre/publicacion. 6.5: inventario E2E local ejecutado, sin escenario especifico; pruebas locales justificadas, sin envio externo.

5.3: sin nuevo contrato HTTP/frontend, No aplica crear APIs o documento frontend; contratos internos y cuatro diagramas propios documentados. 5.5/7.6: alcance local explicito de SCRUM-247; se conserva bloqueo de regresion documental historica SCRUM-245 fuera de este alcance, sin afirmar cierre global. 7.1: revision ejecutada con un hallazgo bloqueante documental; no aprobada para publish. 7.3: apiErrorReview not_applicable motivado. 7.5: revision de los 16 miembros/hash y traspaso LEG registrados.

## Cierre de validacion

El usuario autorizo completar las cinco tareas pendientes, incluida la correccion del unico diagrama de proveedores SCRUM-245. Regresion final: 311 correctas, 2 pruebas externas omitidas, 0 fallos; las menciones anteriores al bloqueo corresponden al avance historico y quedan resueltas. Inventario SCRUM-245 actualizado: 645 simbolos. Los nueve diagramas SCRUM-246 mantienen sus hashes. Revision final por commit y validacion DOC/LEG se registran antes de publish.

## Entrega final SCRUM-247

38/38 tareas completadas. Services #340, API #266 y Core #787 mergeados con controles aprobados. La entrega tecnica, evidencias y limitaciones se registran en Docs/Email/Despacho/Core/SCRUM-247-proveedor-azure-acs/11-Publicacion-Y-Cierre.md. La clasificacion conservadora de jobs omitidos del orquestador se resolvio mediante merge normal protegido, verificando gate y SHA exactos; no se alteraron checks o workflows para forzar aprobacion.
