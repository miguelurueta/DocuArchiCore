# Guia de implementacion de homonimia empresarial indexada

## Proposito

Esta guia consolida la ejecucion y aceptacion de los prompts que extienden el flujo de
homonimia empresarial de terceros/remitentes. No reemplaza el detalle de cada prompt: define
el orden de implementacion, las dependencias, la evidencia minima y los controles que debe
revisar el implementador antes de solicitar aceptacion.

Prompts cubiertos:

- `PROMPT-BE-14-HOMONIMIA-EMPRESARIAL-TERCERO.md`
- `PROMPT-BE-15-INDICE-HOMONIMIA-EMPRESARIAL-TERCERO.md`
- `PROMPT-BE-16-PRUEBAS-INDICE-HOMONIMIA-TERCERO.md`
- `PROMPT-BE-17-EDICION-PARCIAL-VALIDACION-REGLAS-TERCERO.md`
- `PROMPT-FE-15-HOMONIMIA-CANDIDATOS-INDEXADOS-TERCERO.md`
- `PROMPT-BE-18-ADMIN-INICIAR-BACKFILL-HOMONIMIA-TERCERO.md`
- `PROMPT-BE-19-ADMIN-CONSULTAR-OPERACION-HOMONIMIA-TERCERO.md`
- `PROMPT-BE-20-ADMIN-REANUDAR-BACKFILL-HOMONIMIA-TERCERO.md`
- `PROMPT-BE-21-ADMIN-DIAGNOSTICAR-INDICE-HOMONIMIA-TERCERO.md`
- `PROMPT-BE-22-ADMIN-ESTADO-INDICE-HOMONIMIA-TERCERO.md`
- `PROMPT-BE-23-ADMIN-LISTAR-OPERACIONES-HOMONIMIA-TERCERO.md`

La implementacion React administrativa se documenta en
`Front/01-exploracion-admin-indice-homonimia-alcance-minimo.md` y en los prompts FE-13 a FE-16
del repositorio `DocuArchiCore.react`.

## Invariante arquitectonica

Todo tercero activo sujeto a una regla activa de homonimia indexada debe tener una entrada
vigente y correcta en `ra_tercero_homonimia_indice`. La tabla real del tercero sigue siendo la
fuente de verdad; el indice es una proyeccion de busqueda que debe permanecer sincronizada en
la misma transaccion de crear, actualizar, eliminar/desactivar o reactivar.

No se acepta una solucion que conserve `CandidateLimit = 1000` como mecanismo funcional para
detectar homonimia. El limite solo puede aplicarse despues de filtrar por la llave normalizada.

## Orden obligatorio de implementacion

| Fase | Prompt conductor | Implementacion | Dependencia para avanzar |
|---:|---|---|---|
| 1 | BE-14 | Cerrar contrato funcional, errores, candidatos y confirmacion estricta | Contrato backend estable y documentado |
| 2 | BE-15 | Crear indice, normalizador compartido, repositorio, servicio, unidad de trabajo y mantenimiento del ciclo de vida | Escritura transaccional disponible sin activar aun la lectura indexada |
| 3 | BE-17 | Detectar cambios reales y decidir cuando evaluar/mantener el indice en edicion | Valores efectivos y `camposModificados` calculados en backend |
| 4 | BE-18 | Crear persistencia de operaciones, inicio de backfill y worker independiente del navegador | Backfill interno BE-15 disponible e idempotente |
| 5 | BE-19 | Exponer progreso persistido por `idEjecucion` | Operaciones y checkpoints BE-18 disponibles |
| 6 | BE-20 | Implementar reanudacion segura desde checkpoint backend | Consulta de estado y politica de reanudabilidad estables |
| 7 | BE-21 | Implementar diagnostico de solo lectura previo y final | Fuente real, indice y normalizador compartido disponibles |
| 8 | BE-22 | Exponer resumen liviano y ultima ejecucion | Metricas operativas y diagnosticos con vigencia conocida |
| 9 | BE-15/BE-21 | Ejecutar backfill, diagnosticar y activar lectura por despliegue controlado | Cero faltantes e inconsistencias criticas |
| 10 | FE-15 | Integrar revision, token/hash, candidatos exactos y reintentos del CRUD normal | Contrato funcional backend estable |
| 11 | BE-23 | Exponer operaciones recientes paginadas para completar el mockup sin historial local | Persistencia BE-18 y detalle BE-19 disponibles |
| 12 | FE-13 a FE-16 | Implementar contratos, consola, diagnostico, inicio, progreso, reanudacion e historial paginado | BE-18 a BE-23 publicados en Swagger |
| 13 | BE-16/FE-15 ampliados | Ejecutar unitarias, integracion, transacciones, concurrencia y E2E React/API/BD | Todas las capas integradas en ambiente real de prueba |

## Matriz detallada de implementacion y aceptacion

| Prompt | Detalle de implementacion | Que cubre | Que debe revisar el implementador | Evidencia minima para aceptacion |
|---|---|---|---|---|
| BE-14 | Extender DTOs de crear/editar; diferenciar duplicidad fuerte de homonimia revisable; devolver candidatos; implementar codigos funcionales; validar confirmacion con regla y conjunto exacto de ids; auditar confirmaciones | Contrato funcional base, seguridad, controller delgado, errores API y flujo de dos intentos | Una duplicidad `BLOQUEAR` nunca se omite; lista null/vacia, parcial, extra o duplicada falla; flags heredados no bastan; candidatos se recalculan; no se exponen normalizados sensibles; `requestId`, `Code` y `UserMessage` estan presentes | Pruebas de contrato y servicio para 409/400/200; Swagger; ejemplo request/response; auditoria sanitizada; `prompt-review` PASS |
| BE-15 | Crear tabla y modelos del indice; extraer normalizador unico; implementar lookup exacto, upsert, desactivacion, backfill y reconciliacion; integrar unidad de trabajo; activar lectura mediante configuracion reversible | Rendimiento, precision sobre mas de 1000 registros, atomicidad y ciclo completo de crear/editar/eliminar/reactivar | Lookup filtra por plantilla, campo, regla, normalizado y activo; excluye registro actual; ambos repositorios comparten conexion/transaccion; indisponibilidad falla cerrado; nombre vacio desactiva indice; cambios de regla/metadata/normalizador reconstruyen o versionan; rollback de lectura conserva escritura | Script SQL idempotente; pruebas de repositorio e integracion; evidencia de rollback real; conteos de backfill/reconcile; plan de despliegue y rollback; metricas sanitizadas |
| BE-17 | Cargar registro actual; fusionar payload parcial; comparar con normalizacion compatible; calcular `valoresEfectivos` y `camposModificados`; filtrar reglas; gobernar mantenimiento del indice | Actualizacion parcial, reglas compuestas, exclusiones y operaciones idempotentes | Backend no confia en campos declarados por frontend; cambiar correo no consulta homonimia; cambiar nombre si la consulta; regla compuesta usa todos los valores efectivos; sin cambios no toca indice; reactivacion fuerza validacion de campos indexados | Pruebas que verifican invocaciones y no invocaciones; actualizacion parcial real; exclusion del mismo id; indice sin duplicados; E2E de correo y cambio de nombre |
| FE-15 | Conservar formulario ante 409; mostrar candidatos; exigir revision explicita; reenviar ids exactos y token/hash opaco; manejar nueva revision y exceso de candidatos | Experiencia de usuario y contrato de confirmacion sin acoplarse a la tabla indice | Frontend no normaliza ni inventa ids; no confirma listas vacias o parciales; reemplaza candidatos si backend informa cambios; no hace persistencia optimista; conserva `requestId`; maneja 409, 400 y 200 | Pruebas de componente/payload; evidencia visual o E2E; typecheck/build; contrato comparado con Swagger; manejo de reintento probado |
| BE-16 | Construir suites unitarias, repositorio, integracion, transaccion, concurrencia, backfill, reconciliacion y E2E real con limpieza | Demostracion objetiva de todos los requisitos anteriores | La prueba de mas de 1000 valida la consulta indexada; fallos inducidos revisan estado final en BD; concurrencia no omite revision; backfill es reintentable; limpieza no deja basura; no se sustituyen E2E exigidos por mocks | Salidas de build/tests; `summary.json` sanitizado; ids creados; estado de limpieza; conteos antes/despues; comandos ejecutados; riesgos residuales |
| BE-18 | Implementar `POST /admin/backfill`, tabla operativa, exclusion de ejecuciones concurrentes y worker | Inicio administrativo persistente | Operacion queda `PENDIENTE` antes del 202; worker no depende del HTTP/React; checkpoint avanza tras commit; una sola ejecucion activa por plantilla/regla | Contract 202, SQL idempotente, prueba concurrente, fallo de lote, supervivencia al cierre del navegador y E2E |
| BE-19 | Implementar `GET /admin/operaciones/{idEjecucion}` | Recuperacion de progreso y resultado | Consulta sin efectos laterales; aislamiento por alias; `puedeReanudar` decidido por backend; conteos y estados validos | Contract 200/400/403/404, polling repetido, E2E durante backfill y Swagger |
| BE-20 | Implementar `POST /admin/operaciones/{idEjecucion}/reanudar` | Recuperacion de fallos | Solo estado reanudable; razon obligatoria; checkpoint no viene de React; compare-and-set evita doble reanudacion; configuracion incompatible bloquea | Prueba de concurrencia, reanudacion hasta completar, sin duplicados/omisiones y estado final en BD |
| BE-21 | Implementar `POST /admin/diagnosticar` estrictamente de solo lectura | Cobertura, integridad y puerta previa/final | Detecta faltantes, huerfanos, desactualizados e inactivos incorrectos; no muta indice ni operaciones; mantiene precision sobre mas de 1000 | Conteos antes/despues, prueba de cero mutaciones, performance focal y E2E contra BD real |
| BE-22 | Implementar `GET /admin/estado` liviano | Carga inicial de la pagina React | No dispara diagnostico pesado; informa vigencia/stale, estado de preparacion y ultima ejecucion; filtros autorizados | Pruebas de transiciones, carga acotada, consulta repetida sin mutaciones y E2E |
| BE-23 | Implementar `GET /admin/operaciones` paginado, filtrado y ordenado | Historial real resumido | Aislamiento por tenant, allowlist de sort, paginacion server-side y sin mutaciones | Contract/repository/performance/E2E y Swagger |
| FE-13 a FE-16 | Consumir BE-18 a BE-23 desde la consola React | Administracion HTML/React completa | Solo envia parametros contractuales; recupera estado; separa permisos; no calcula normalizados ni historial local | Vitest, Playwright, typecheck/build, cierre/reapertura, paginacion y seguridad |

## Flujo administrativo minimo React/API

| Paso | React | API/Backend | Aceptacion |
|---:|---|---|---|
| 1 | Abre la pagina | BE-22 devuelve estado y ultima ejecucion | Respuesta rapida, vigente y sanitizada |
| 2 | Solicita diagnostico | BE-21 compara fuente e indice sin mutar | Entrega faltantes e inconsistencias criticas |
| 3 | Confirma alcance y razon | BE-18 persiste operacion y responde 202 | `idEjecucion` existe antes de responder |
| 4 | Puede cerrar navegador | Worker procesa lotes y checkpoints | Proceso continua sin sesion React activa |
| 5 | Consulta progreso | BE-19 recupera estado persistido | Recarga no pierde la operacion |
| 6 | Solicita reanudacion si aplica | BE-20 valida estado y checkpoint | Una sola reanudacion, sin duplicados |
| 7 | Ejecuta diagnostico final | BE-21 verifica resultado | Cero faltantes y cero inconsistencias criticas |
| 8 | Informa listo | Despliegue activa lectura indexada | Activacion permanece fuera de UI en alcance minimo |

## Flujo tecnico que debe quedar implementado

| Paso | Crear | Actualizar | Eliminar/desactivar | Reactivar |
|---:|---|---|---|---|
| 1. Resolver contexto | Metadata, reglas y campos | Metadata, registro actual y reglas | Metadata y registro actual | Metadata, registro actual y reglas |
| 2. Detectar aplicabilidad | Evaluar todas las reglas con valores requeridos | Evaluar solo reglas intersectadas por cambios reales | Resolver filas vigentes del indice | Tratar campos indexados como aplicables |
| 3. Consultar homonimia | Lookup por llave normalizada | Lookup por llave, excluyendo el mismo id | No requiere lookup salvo politica adicional | Recalcular llave y ejecutar lookup |
| 4. Resolver resultado | Bloquear, pedir revision o continuar | Bloquear, pedir revision o continuar | Validar permiso/politica de eliminacion | Bloquear, pedir revision o continuar |
| 5. Transaccion | Insertar tercero + upsert indice | Actualizar tercero + upsert/desactivar indice | Eliminar/desactivar tercero + desactivar indice | Reactivar tercero + upsert/activar indice |
| 6. Fallo parcial | Rollback completo | Rollback a valores anteriores | Rollback de eliminacion/desactivacion | Rollback de reactivacion |
| 7. Respuesta | Exito normal o `HOMONIMIA_CONFIRMADA` | Exito normal o `HOMONIMIA_CONFIRMADA` | Exito de eliminacion/desactivacion | Exito normal o `HOMONIMIA_CONFIRMADA` |

## Puerta de aceptacion transversal

| Area | Criterio de aceptacion | Como revisarlo | Rechazar si |
|---|---|---|---|
| Arquitectura | Controller delega; service orquesta; repositories persisten; normalizador es compartido | Revision de dependencias y llamadas por capa | Hay SQL, normalizacion o decisiones de homonimia en controller |
| Configuracion | Tabla, campo y regla se resuelven desde metadata validada | Revisar que no existan ids/nombres fisicos en logica de negocio | Se hardcodea tabla, campo, empresa, plantilla o script |
| Busqueda | Igualdad sobre `valor_normalizado`; limite posterior al filtro | Revisar query y plan/indices; ejecutar caso superior a 1000 | Se leen 1000 filas genericas para comparar en memoria o se usa `LIKE` como decision final |
| Confirmacion | Conjunto exacto, no vacio, recalculado y asociado a revision vigente | Pruebas con faltantes, extras, duplicados y cambio concurrente | Un flag booleano o subconjunto autoriza persistir |
| Atomicidad | Tercero e indice comparten conexion y transaccion | Inducir fallo en cada segunda escritura y consultar estado final | Queda un tercero sin indice o un indice con estado distinto al tercero |
| Edicion parcial | Solo se evalua/mantiene una regla si cambia un campo participante | Espias/mocks focales mas prueba de integracion | Cambiar correo dispara homonimia de nombre o una edicion idempotente toca indice |
| Ciclo de vida | Crear, editar, vaciar nombre, eliminar, desactivar y reactivar mantienen la invariante | Pruebas de cada transicion y reconciliacion final | Existen filas activas huerfanas, faltantes o con valor anterior |
| Concurrencia | Revalidacion previa al commit evita omitir candidatos | Prueba paralela deterministica con barrera controlada | Dos solicitudes equivalentes persisten sin observar/revisar el candidato correspondiente |
| Backfill | Por lotes, idempotente, reintentable y con checkpoints | Ejecutar dos veces; inducir fallo intermedio; comparar conteos | Duplica filas, pierde lotes confirmados o activa lectura con errores criticos |
| Seguridad | Permisos, errores sanitizados y datos sensibles protegidos | Contract tests, logs/evidencias y endpoint operativo | Se exponen SQL, tokens, connection strings, `ex.Message` o normalizados sensibles |
| Observabilidad | Eventos, duracion, conteos, requestId y metricas de consistencia | Revisar logs sanitizados y reporte de reconcile | No se puede diagnosticar lookup, mantenimiento, backfill o inconsistencia |
| Frontend | Revision visible, sin calculo local y sin persistencia optimista | Pruebas de componente y E2E | Inventa candidatos, confirma vacio o asume exito ante 409/400 |
| Administracion React | Estado persistido y recuperable; cinco APIs operativas mas listado BE-23 | Cerrar navegador, reabrir, consultar por id y paginar historial | El proceso/historial depende de memoria React o una peticion HTTP larga |
| APIs administrativas | BE-18 a BE-22 mantienen responsabilidades separadas | Contract tests y revision controller/service/repository | Estado dispara trabajo pesado, diagnostico muta o React controla checkpoint |
| Operacion persistente | Estado y checkpoint sobreviven reinicios/fallos previstos | Fallo inducido y reanudacion E2E | Se responde 202 antes de persistir o el checkpoint avanza antes del commit |
| Compatibilidad | Crear/editar inicial conservan contrato y Swagger documenta extensiones opcionales | Contract tests y comparacion OpenAPI | Se rompe un consumidor que no esta confirmando homonimia |

## Evidencia que debe entregar el implementador

| Entregable | Contenido obligatorio |
|---|---|
| Resumen tecnico | Componentes modificados por capa, decisiones tomadas y desviaciones justificadas |
| SQL | Creacion/indices, idempotencia, compatibilidad MySQL 5.1 y procedimiento de rollback |
| Build y pruebas | Comandos, versiones, salida resumida y estado PASS/FAIL sin ocultar pruebas fallidas |
| Pruebas transaccionales | Fallo inducido, estado inicial, operacion, estado final del tercero y del indice |
| Backfill/reconcile | Filas leidas, insertadas, actualizadas, inactivadas, rechazadas, errores y checkpoints |
| APIs administrativas | Contratos 202/200/400/403/404/409, Swagger y pruebas de permisos |
| React administrativo | Vitest/Playwright, permisos, recarga, polling y payloads sin detalles fisicos |
| E2E | Payload resumido, 409 inicial, candidatos, confirmacion, 200 final, ids y limpieza |
| Concurrencia | Escenario reproducible, sincronizacion de solicitudes y resultado persistido |
| Seguridad | Permisos verificados y muestra sanitizada de errores/logs |
| Riesgos residuales | Riesgo, impacto, mitigacion, responsable y condicion de seguimiento |

## Lista final antes de solicitar aceptacion

- [ ] BE-14 a BE-23 y FE-13 a FE-16 fueron tratados como un solo flujo con responsabilidades separadas.
- [ ] El contrato de candidatos exactos esta alineado entre backend, frontend, Swagger y pruebas.
- [ ] La lectura funcional ya no depende de los primeros 1000 registros de la tabla dinamica.
- [ ] Crear, actualizar, eliminar/desactivar y reactivar mantienen el indice atomicamente.
- [ ] Actualizar un campo no participante no consulta ni modifica el indice.
- [ ] El normalizador usado por lookup, escritura y backfill es la misma dependencia.
- [ ] Backfill y reconciliacion terminaron sin inconsistencias criticas antes de activar lectura.
- [ ] Se probaron lista vacia, parcial, extra, duplicada y candidatos cambiantes.
- [ ] Se probaron fallos transaccionales y concurrencia contra una base real de prueba.
- [ ] El frontend no conoce la tabla ni calcula valores normalizados.
- [ ] Los endpoints operativos tienen permiso especifico, auditoria y exclusion concurrente.
- [ ] BE-18 persiste la ejecucion antes de responder 202 y el worker es independiente del navegador.
- [ ] BE-19 recupera progreso sin mutar y BE-20 reanuda solo desde checkpoint backend valido.
- [ ] BE-21 es solo lectura y BE-22 no dispara diagnosticos pesados automaticamente.
- [ ] React consume las cinco APIs operativas y BE-23 para historial; no envia checkpoint, tabla, campo ni normalizado.
- [ ] Swagger, documentacion tecnica, diagramas y evidencias reflejan el comportamiento final.
- [ ] `prompt-review` pasa para cada prompt modificado.
- [ ] Build, pruebas focales, integracion y E2E estan en PASS o existe bloqueo formal verificable.

## Condicion de aceptacion

La implementacion se acepta solamente cuando todas las invariantes y criterios criticos de esta
guia estan demostrados con evidencia ejecutada. La existencia del codigo, de la tabla o de pruebas
mockeadas por separado no demuestra atomicidad, consistencia historica, concurrencia ni el flujo
real de confirmacion.
