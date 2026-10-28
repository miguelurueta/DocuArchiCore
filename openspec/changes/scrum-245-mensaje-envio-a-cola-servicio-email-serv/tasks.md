## 1. Discovery

- [x] 1.1 Revisar el contexto versionado de Jira SCRUM-245 y confirmar alcance con el cambio FROM_EMAIL solicitado.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Usar la estructura de tabla e INSERT proporcionados por el usuario.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-245/spec.md con requisitos finales.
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
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Revision final 2026-10-28 bloqueada; ver final-review-2026-10-28.json y Docs/Email/Despacho/Core/SCRUM-245-mensaje-cola/10-Revision-Final-2026-10-28.md.

## 8. Publicacion

Ciclo Azure 2026-10-27 aprobado: ACK, Abandon/reentrega y DLQ explicita via SDK. Mensajes sinteticos retirados, incluido el anterior; sin residuos identificados. No acredita consumidor productivo ni recuperacion Outbox; 7.3 permanece abierta.

Evidencia Azure 2026-10-27: publicacion real y verificacion Peek aprobadas; ver 05-Pruebas.md y architecture-review.json. Esta prueba de transporte no resuelve los hallazgos 7.3 ni sustituye el E2E del despacho.

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->

## 9. Ajuste FROM_EMAIL

- [x] 9.1 Mapear RaEmailConfiguracionEmpresa con campos en espaÃ±ol y consulta por empresa activa.
- [x] 9.2 Propagar empresa autenticada; selector opcional y nombre institucional.
- [x] 9.3 Aislar idempotencia y mantener snapshot en outbox y contrato de cola V1.
- [x] 9.4 Preparar fixture empresarial desechable y pruebas de FK, selecciÃ³n, serializaciÃ³n y flujo completo.
- [x] 9.5 Actualizar contratos y diagramas de SCRUM-245 y dependencias SCRUM-242/244.

Restriccion historica de la entrega local: no se publicaba. El 2026-10-27 el usuario autorizo continuar el proceso de publicacion; la tarea 8.1 sigue pendiente por los hallazgos de prepublication-review-2026-10-27.md. No se ejecutaron operaciones en Jira/GitHub ni despliegue durante esta revision.
- [x] 9.6 Aplicar validaciÃ³n obligatoria de formato para todos los destinatarios y dejar extensiÃ³n opcional de existencia real desactivada por defecto.


## 10. Correcciones y evidencia de cierre (2026-10-27)

- [x] 10.1 Corregir recuperacion con reserva condicional y vencimiento; verificar dos regresiones previas y ocho competidores con MySQL real.
- [x] 10.2 Corregir ACK condicionado a persistencia, duplicados ya enviados, estados no enviables, recursos del consumidor y registro enumerable de proveedores; ejecutar regresiones.
- [x] 10.3 Validar suite corregida: 108 aprobadas, 0 fallidas, 2 omitidas; API compilada y OpenSpec estricto aprobado.
- [x] 10.4 Ejecutar consumidor productivo corregido con Azure real, repositorio/proveedor simulados: exito, reintento y agotamiento hacia DLQ.
- [x] 10.5 Completar login HTTP autenticado y verificacion posterior en DB; aprobados 2026-10-27, ver evidencia HTTP y MySQL. E2E de segunda empresa excluido del alcance de cierre por decision explicita del usuario el 2026-10-28; no ejecutado, no bloqueante.
- [x] 10.6 Validar recuperacion post-commit combinando MySQL real y Azure; no confundir pruebas independientes con E2E combinado.
- [x] 10.7 Resolver resultados inciertos y reservas vencidas mediante cuarentena ENVIO_INCIERTO sin reenvio automatico; verificar DB caida, proveedor lento/cancelado y resultado tardio. Inventario historico registrado; tres EN_COLA antiguos requieren disposicion antes de activar Workers.

Las tareas 7.3 y 8.1 permanecen abiertas. Las correcciones locales no equivalen a aprobacion final ni publicacion.


## 11. Hallazgos de revision final (2026-10-28)

- [x] 11.1 F-01: respetar remitente persistido en adapter ACS o aislar formalmente Worker/adapter fuera de la entrega; probar el mensaje construido.
- [x] 11.2 F-02: resolver contexto de alias API/cola/Worker, o restringir alias soportado antes de persistir; verificar el contrato de enrutamiento.
- [ ] 11.3 G-01: plan/sync reconciliados y commits/PR aislados creados; falta completar revision ERR-01..08 y CI remota sobre SHA finales. Ver 12-Publicacion.md y publication-record.json.

E2E opcional de segunda empresa excluido del cierre por el usuario; no se reabre. Revision realizada sin modificar comportamiento productivo. Las tareas anteriores de pruebas completadas conservan su evidencia.

Validacion 11.1/11.2: 126 aprobadas, 0 fallidas, 2 opt-in omitidas; API y herramienta compiladas sin errores. Ver final-validation-2026-10-28.json. G-01 y publicacion permanecen pendientes.


## 12. Preparacion de publicacion solicitada por el usuario

- [x] 12.1 Preparar seis ramas limpias sobre main, preservar los arboles originales y la compatibilidad publicada.
- [x] 12.2 Crear y subir commits; abrir Core #752, Models #138, DTOs #203, Repository #217, Services #328 y API #255 como borradores revisables.
- [x] 12.3 Compilar solucion/API/probe y ejecutar suite MySQL, compatibilidad, documentacion Node y diagnostico login offline; registrar resultados reales.
- [ ] 12.4 Completar adecuacion/evidencia ERR-01..ERR-08 requerida por la norma vigente antes de aprobar errores API.
- [ ] 12.5 Resolver bloqueo de facturacion de GitHub, confirmar CI verde y preparar manifiesto final elegible.
- [ ] 12.6 Hacer merge en el orden declarado y cerrar Jira solo tras superar los controles.

Estado remoto confirmado: CI de Core #752 run 40769906404 no inicia jobs por pagos/limite de gasto. Todos los PR permanecen borradores; Jira sigue En revision. No se usaron overrides ni cambios de visibilidad.
