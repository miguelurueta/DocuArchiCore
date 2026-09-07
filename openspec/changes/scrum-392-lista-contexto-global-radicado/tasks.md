## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-392 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requieren tablas nuevas; se usarán estructuras existentes y prechecks del SQL aprobado.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Clasificar el cambio como API nueva y proceso end-to-end multi-repositorio.
- [x] 2.5 Confirmar ruta `Docs/ListaDocumentosRadicado/ContextoDocumental/Core/SCRUM-392-lista-contexto-global-radicado/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-392/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [ ] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs implementados exclusivamente en `MiApp.DTOs/DTOs/GestorDocumental/ContextoDocumental/` con contrato JSON explícito.
- [x] 4.3 Models y catálogos implementados exclusivamente en `MiApp.Models/Models/GestorDocumental/ContextoDocumental/`; CONSULTA se reconoce para auditoría y permanece excluido de eliminación.
- [x] 4.4 Services/UseCases implementados en MiApp.Services mediante orquestador y resolvers explícitos, política CONSULTA y observabilidad sanitizada. Evidencia: PR #270; build sin errores.
- [x] 4.5 Repository implementado exclusivamente en `MiApp.Repository` usando `IDapperCrudEngine + QueryOptions` para Radicación, Workflow, gabinete y campo documental.
- [ ] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [ ] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.

## 5. Documentacion Tecnica

- [ ] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [ ] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [ ] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [ ] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [ ] 6.1 Ejecutar build.
- [ ] 6.2 Ejecutar tests unitarios/focales.
- [ ] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [ ] 6.4 Ejecutar DI tests si toca composicion.
- [ ] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
