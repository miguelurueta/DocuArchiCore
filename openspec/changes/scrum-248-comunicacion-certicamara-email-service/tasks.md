## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-248 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. Justificacion: No aplica al alcance aprobado: se reutilizan los modelos y el DDL real ya inspeccionado; si el contrato exige otra estructura, reabrir esta tarea antes de implementarla.

- [ ] 1.4 Obtener contrato oficial verificable del servicio Certimail contratado: transporte, autenticacion/TLS, sufijo, limites, identificadores y resultados. BLOQUEA transporte.
- [x] 1.5 Contrastar DDL real, indices, motor/collation y aislamiento de Outbox/evidencia; definir reserva atomica por operacion/destinatario. Diseno documentado; implementacion y pruebas de garantia siguen en 4 y 6.
- [x] 1.6 Antes de modificar satelites, actualizar consistentemente plan de impacto y orchestration-state.json y preparar ramas de implementacion; traceability_only no autoriza cambios.

Revision de 1.5 (2026-11-20): metadata viva de email_local y DA/docuarchi verificada. El primer 1045 procedia del camino mysql.exe; repetir el acceso anterior con MySql.Data 9.5.0 funciono con el mismo perfil privado. DA es MySQL 5.1.37-community/InnoDB/utf8_general_ci/REPEATABLE-READ. Evidencia y trazabilidad en Docs/Email/Despacho/Core/SCRUM-248-proveedor-certimail/03-Trazabilidad-De-Acceso-DA.md; diseno en 02-Diseno-De-Persistencia.md. Se completa inspeccion/diseno base, no se acredita implementacion ni concurrencia. Contrato, identidad/roles y migracion definitiva siguen condicionados a 1.4 y a implementacion/validacion posterior. No se ejecutaron migraciones.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-248/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. Justificacion: No aplica: no se crean ni modifican endpoints; se reutiliza ControladorCorreo y el flujo existente.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. Justificacion: No aplica: se conservan DTO y contratos HTTP/cola publicados; no hay DTO paralelo para Certimail.
- [x] 4.3 Models solo en MiApp.Models si aplica. Justificacion: No aplica al alcance aprobado: se reutiliza RaEmailEvidenciaCertificada y Outbox; cambios futuros de esquema/modelo requieren reabrir esta tarea con contrato verificado.
- [ ] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [ ] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [ ] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend. Justificacion: No aplica: no se modifica API ni su contrato de errores. apiErrorReview conserva scope=not_applicable y motivo; no se declara conformidad de APIs nuevas.
- [x] 4.8 Aplicar LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol (verbo y objeto/finalidad), Async y XML util en metodos publicos/privados, interfaces y constructores incluidos primarios. summary explica comportamiento, param coincide con cada parametro real y returns describe resultados. Excepciones de nombre justificadas por compatibilidad; sin renombrado general historico.

- [x] 4.9 Incremento independiente del contrato: primitiva local de reclamacion y lote inicial atomico con DapperCrudEngine + QueryOptions, sin conexion al Worker. No completa 4.5 ni garantiza unicidad global por destinatario.

- [x] 4.10 Revisar todos los escritores de evidencia y callers actuales, probar sus limites en MySQL desechable y bloquear regresiones de uso de CRUD sin diseno concurrente; no afirmar unicidad global.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. Justificacion: No aplica como FIX productivo: se desarrolla una capacidad interna sobre el componente existente. Su documentacion previa fue contrastada y enlazada; las correcciones documentales quedan en la carpeta propia 248.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas. Justificacion: No aplica la parte API/frontend: backend sin endpoints nuevos. Requerimientos, casos de uso y diagramas internos existentes siguen obligatorios; el cierre documental final permanece en 5.5.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [ ] 5.5 Aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md al cierre: contrastar documentacion existente con codigo, declarar alcance y diagramas requeridos en documentation-local.json de cada carpeta, inventario/casos de uso en diagram-contract.json y politica local-documentation.json del cambio. No reconstruir documentacion por duplicado ni modificar CI.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Justificacion: No aplica la condicion HTTP/DTO/JSON: no cambia ese contrato. Las pruebas del contrato externo Certimail y del transporte siguen pendientes; no se dan por ejecutadas.
- [ ] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.
- [x] 6.6 Ejecutar npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json> sobre repositorios/base del cambio; inspeccionar inventario y exclusiones, corregir nombres genericos y XML ausente/vacio/inconsistente. No confundir estructura valida con significado correcto.

- [x] 6.7 Probar el incremento local con dos procesos reales y MySQL desechable: ganador unico, replay, lote, conflicto inactivo, rollback e instantaneas/alias distintos.

- [x] 6.8 Corregir los 13 fallos documentales con contexto Roslyn completo y composicion estricta del delta 248; probar mutaciones, suite completa y preservacion de los nueve diagramas 246.

- [x] 6.9 Preparar referencias compiladas reproducibles y verificar build, suite Email y documentos 247/248 desde una descarga Git limpia, sin bin/obj/.local previos ni perfiles privados.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Declarar apiErrorReview.scope y reason; para APIs nuevas o cambios de errores aportar evidencia de codigo, pruebas ejecutadas y resultados por ERR-01..08 con SHA256. Un PASS textual no acredita implementacion. Justificacion: Declaracion verificada: apiErrorReview.scope=not_applicable, sin cambio de API/errores HTTP. La aprobacion arquitectonica global sigue pendiente.
- [ ] 7.4 Corregir hallazgos bloqueantes antes de orchestrate:publish.
- [ ] 7.5 Revisar significado en espanol, comportamiento, errores y efectos por miembro afectado; registrar reviewedBy, reviewedAtUtc, id, sourceHash, status y explanation en architecture-review.json.codeReadabilityReview; justificar nombres impuestos por framework/dependencia/contrato. Ejecutar validador con -Verify antes de publish. Traspasar explicitamente LEG-01..08 y AGENTS.md a repos hermanos.
- [ ] 7.6 Ejecutar validacion documental final solo local: npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath <documentation-local.json>. Corregir diagramas/simbolos/firmas/inventario/casos y pendientes; conservar reporte vigente por hashes. La prueba estructural no demuestra fidelidad completa del comportamiento. Sin tareas nuevas en CI.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
## Evidencia inicial

Discovery y escenarios: refinement.md. Las rutas confirmadas son las existentes; rutas nuevas se definen tras contrato. Progreso documental no acredita implementacion. Resultados de base: implementation-start.json y TestResults/scrum248-baseline/scrum248-baseline.trx. Registro historico de inicio: en ese momento las tareas 4..8 estaban pendientes; los resultados del incremento posterior figuran al final y en implementation-progress.json.

## Incremento ejecutado 2026-11-23

6.1 y 6.2 acreditan el delta local actual: build sin errores, 21 pruebas unitarias nuevas, una integrada MySQL con multiples escenarios y 80 regresiones, todas correctas y sin omitidas. Deben repetirse ante cambios posteriores. 4.5 y el cierre integral siguen pendientes: falta preparador conforme al contrato, conexion al Worker, identidad/roles, migracion final y validacion de la integracion. La tarea 1.4 sigue bloqueando transporte. No se enviaron correos ni se escribio en DA. La publicacion requiere revision vigente y fijar el SHA de MiApp.Repository antes de actualizar el coordinador remoto.

Revision del incremento: siete miembros nuevos/modificados contrastados por nombre/XML/significado y sourceHash; validador -Verify correcto. Documentacion local correcta: 47 simbolos, cuatro diagramas Mermaid, esquema TXT y cuatro casos de uso. 4.8, 5.1, 5.4 y 6.6 describen el alcance implementado actual; su evidencia debe actualizarse cuando se agregue transporte o cambie codigo. El cierre documental y arquitectonico de todo SCRUM-248 permanece pendiente.

## Respaldo parcial autorizado

Se publica exclusivamente el incremento local revisado en PR borrador. MiApp.Repository #231: 0226c388ebbc5b7d3d80272278f0986de1cdb2ad. DocuArchiCore #793: pruebas, documentacion y manifiesto de composicion. Las tareas de publicacion/cierre integral 8.1 y 8.2 siguen abiertas. El PR borrador #794 conserva por separado la recuperacion anterior de SCRUM-246. No se fusiona main ni se activa Certimail.

## Auditoria integral posterior: no confundir focales con cierre

Se auditaron siete repositorios y seis SCRUM Email. Build completo: cero errores y 310 advertencias. Suite completa: 335 casos, 317 correctos, 13 fallos documentales y cinco omitidos; el alcance focal anterior no demuestra la composicion completa. Corregir los validadores historicos que no contemplan 248 y preparar referencias compiladas reproducibles. CI de #793/#231/#794 no inicia jobs por pagos/limite de gasto. architecture-review.json vuelve a pending para la integracion completa. Las tareas de cierre siguen abiertas y el progreso permanece 21/43. Ver Docs/Email/Despacho/Core/SCRUM-248-proveedor-certimail/12-Auditoria-Integral-Email.md. No se enviaron correos, no se escribio en DA ni se modifico Jira.

## Correccion documental verificada 2026-12-09

Tarea 6.8 completada: 29 focales documentales y suite completa de 342 casos (337 correctos, cero fallos, cinco omitidos); build con cero errores. Los 13 fallos anteriores quedan corregidos sin cambiar los inventarios ni los nueve diagramas historicos. Composicion explicita en historical-documentation-composition.json e informe propio 14-Correccion-Validadores-Documentales.md. No se completan las tareas de transporte, cierre integral o CI por este resultado. Progreso actual: 22/44.

## Aplicabilidad revisada 2026-12-10

Matriz en 17-Aplicabilidad-De-Tareas.md. Se cierran condiciones que no aplican al alcance aprobado, no actividades tecnicas ficticias. 4.6 y 6.4 permanecen abiertas: la composicion del transporte se decide con el contrato oficial. Nuevos requisitos de esquema reabren 1.3/4.3. La revision de escritores no completa 4.5 ni garantiza entrega unica.

Revision de escritores ejecutada en MySQL desechable: carrera y rollback conservados; bypass CRUD demostrado con tres registros identicos asociados al mismo padre preparado. UPDATE no elimina duplicados. La guarda arquitectonica impide incorporar nuevos callers Services/API sin revisar el diseno. No se reclama unicidad global ni se completa 4.5.

## Tres puntos aplicados y verificados 2026-12-10

Validacion limpia desde siete fetch remotos con SHA exacto: referencias binarias reproducidas sin ignorar diferencias, build y suite Email aprobados, documentos 247/248 aprobados. Sin perfiles privados ni bin/obj/.local previos. Revision de escritores probada con MySQL desechable y guarda de arquitectura; CRUD historicos siguen sin unicidad global y no tienen callers productivos. Nueve condiciones cerradas con justificacion, DI/transporte pendientes. Progreso actual: 33/46. Evidencia propia en 18-Resultado-De-Preparacion-Y-Revision.md. No se habilita Certimail ni se cierra el SCRUM.
