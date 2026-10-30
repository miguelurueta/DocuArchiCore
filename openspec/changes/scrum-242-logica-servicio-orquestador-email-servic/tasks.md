## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-242 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 No aplica: reutilizar modelos existentes de EMAIL-01; no crear tablas/modelos en este ticket.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-242/spec.md con requisitos finales.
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

- [x] 6.1 Ejecutar build. API completa compilada: 0 errores, 18 advertencias.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Hallazgos historicos resueltos y revision vigente con pruebas MySQL, contrato documental y evidencias Azure compartidas verificadas. CI remota propia obligatoria antes de merge.

## 8. Publicacion

- [x] 8.1 Publicar PR coordinador revisado mediante el flujo Git autorizado; PR #755 creado. CI correcto es obligatorio antes de merge y cierre, con conciliacion opsxj:orchestrate:publish -Resume. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
## Dependencias pendientes antes de implementar

Ver revision-dependencias.md y Docs/Email/Despacho/Core/SCRUM-242-servicio-despacho-correo/. Se implementaron servicio y extension atomica; PartialSuccess usa metadata y la huella contenido canonico. Tareas 4.1/4.2/4.3 no requieren endpoints/DTOs/modelos nuevos; 5.2 no aplica como FIX documental. Las pruebas de 6.2/6.3/6.4 son focales, no integracion con broker. La revision 7.1 registra riesgos, no aprobacion final.

## Integracion pendiente

- [x] 6.6 Ejecutar MySQL real: rollback de las tres entidades y concurrencia persistente (43/43 pruebas aprobadas con MySQL 8.0.45 temporal).
- [x] 6.7 Dependencia EMAIL-05 integrada por SCRUM-245; evidencia real de publicacion y recuperacion MySQL -> Azure reutilizada con sus limites. Ver 11-Cierre-Y-Trazabilidad.md.
- [x] 7.4 Reconciliar impacto funcional y estrategia PR de Services/Repository/API con el estado de orquestacion antes de publicar.
