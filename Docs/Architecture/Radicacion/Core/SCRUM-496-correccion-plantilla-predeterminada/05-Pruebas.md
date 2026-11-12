# Pruebas SCRUM-496

Aceptación local BE-06 registrada por subcaso en [e2e-aceptacion.json](Evidencias/e2e-aceptacion.json). Un PASS unitario, del inventario o documental no sustituye pruebas funcionales. Las configuraciones y filas mutantes pertenecieron exclusivamente a esquemas sintéticos del MySQL local autorizado; no se utilizó Docker.

## Resultados y alcance

| Grupo | Resultado ejecutado | Alcance/límite |
|---|---|---|
| Baseline inicial | 295 PASS, 13 omitidos, un fallo previo entre 309 | HttpContext ausente en invocación directa de controller; resultado original conservado. |
| Selector | 22 PASS (17 unitarios + cinco métodos MySQL) | Ocho configuraciones inválidas, normalización binaria, aliases, ID histórico, MySQL 1146 y LOCK WAIT; no sustituye alta HTTP. |
| Días/pertenencia MySQL | Un PASS adicional | Cero días legítimo frente a trámite de otra plantilla; TRX tramite-dias-mysql.trx. |
| Regresión de 13 clases | 313 PASS, 13 omitidos, cero fallos | Incluye 26 transaccionales y consumidores; los omitidos opt-in no se certifican. |
| HTTP Production | 72 PASS | Controllers/servicios/selector reales; dependencias de datos simuladas. 55 fallos, 11 JWT ausentes, cuatro vacíos, rollback secundario y logging secundario. |
| Comparación anterior/actual | Once pares HTTP compatibles | 22 requests con login real y copias equivalentes de datos propios; normaliza RequestId y DurationMs de tomar tras validarlos. |
| Recorrido real | 15 requests observados | 38 comprobaciones; API/base/positivos con login real. |
| Configuración y proveedor DA | 66 requests observados | Subcasos aceptados dentro de una suite original fallida de fixture; ver explicación. |
| CTX corregido y restantes | 109 requests observados | 180 comprobaciones; API/base/positivos con login real. |
| Límite/vacíos/finales | 10 requests observados | 23 comprobaciones; API/base/positivos con login real. |
| Concurrencia real | 8 requests observados | 18 comprobaciones; API/base/positivos con login real. |

## Matriz E2E-PD-01..14

| Caso | Resultado observado | Evidencia |
|---|---|---|
| E2E-PD-01 | Entrante 9001 frente a saliente mayor 9999; contexto CTX 19001 frente a 19999, alias desde login real. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [comparacion-http-compatible.json](Evidencias/comparacion-http-compatible.json) |
| E2E-PD-02 | Controles/metadatos entrantes distintos de saliente; lecturas sin consumo y comparación serializada. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [comparacion-http-compatible.json](Evidencias/comparacion-http-compatible.json) |
| E2E-PD-03 | Histórico de tabla entrante consultable, saliente exclusivo ausente, vacío legítimo null y límite real de 50 entre 60 tokens ordenados; rowTomSelect conservado. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [e2e-complementarios.json](Evidencias/e2e-complementarios.json), [e2e-transversales-contexto-resto.json](Evidencias/e2e-transversales-contexto-resto.json) |
| E2E-PD-04 | Alta EXTERNA/NUEVO y módulo técnico 1 con Workflow tipo 2: documento/general/estado/respuesta y secuencia global +1; IdPlantilla JSON 9999 ignorado y backend 9001. Las ramas históricas adicionales tienen regresión focal, sin afirmar E2E de todas las modalidades. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [e2e-concurrencia.json](Evidencias/e2e-concurrencia.json) |
| E2E-PD-05 | Fecha base domingo/feriado fija produce 2026-11-17; fecha omitida usa calendario independiente; cero días es ausencia válida; trámite saliente rechazado. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [e2e-transversales-contexto-resto.json](Evidencias/e2e-transversales-contexto-resto.json), [e2e-complementarios.json](Evidencias/e2e-complementarios.json) |
| E2E-PD-06 | Activo con identidad del alta; ausencia después de enviar; estados activos saliente/histórico inactivo no contaminan el entrante y el actor C vacío permanece independiente. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [e2e-transversales-contexto-resto.json](Evidencias/e2e-transversales-contexto-resto.json), [e2e-complementarios.json](Evidencias/e2e-complementarios.json) |
| E2E-PD-07 | Dos pendientes propios persistidos, excluye B/otras plantillas/estados; +1 al enviar y -1 al tomar; C total cero. | [e2e-transversales-contexto-resto.json](Evidencias/e2e-transversales-contexto-resto.json), [e2e-complementarios.json](Evidencias/e2e-complementarios.json) |
| E2E-PD-08 | GET/POST separados; páginas de una fila, DESC, búsqueda con total filtrado 1 frente al contador 2, comparación con IDs persistidos y vacíos reales distintos por verbo. | [e2e-transversales-contexto-resto.json](Evidencias/e2e-transversales-contexto-resto.json), [e2e-complementarios.json](Evidencias/e2e-complementarios.json) |
| E2E-PD-09 | 0→1 y repetición, propietario B, estado 2 e histórica/saliente rechazados sin efectos; mismo ID/consecutivo. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [e2e-transversales-contexto-resto.json](Evidencias/e2e-transversales-contexto-resto.json) |
| E2E-PD-10 | 1→0, repetición, propietario y plantilla prohibidos; Workflow real reutilizado y competencia con un activo único sin tareas duplicadas. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [e2e-transversales-contexto-resto.json](Evidencias/e2e-transversales-contexto-resto.json), [e2e-concurrencia.json](Evidencias/e2e-concurrencia.json) |
| E2E-PD-11 | Cinco perfiles inválidos en once pares por cada uno de dos contextos autenticados; el perfil sin activa conserva la marca histórica inactiva en DA. JWT ausente y claims incompletos se distinguen de positivos con login real. | [e2e-transversales-principal.json](Evidencias/e2e-transversales-principal.json), [e2e-transversales-contexto-resto.json](Evidencias/e2e-transversales-contexto-resto.json) |
| E2E-PD-12 | Cadena real de diez servicios más comprobación posterior de activo/listados/contador e identidad, con persistencia independiente y datos adicionales de fixture explícitos. | [e2e-recorrido-real.json](Evidencias/e2e-recorrido-real.json), [e2e-complementarios.json](Evidencias/e2e-complementarios.json) |
| E2E-PD-13 | LOCK WAIT observado para Q01 y Q03, actualización administrativa bloqueada hasta commit, fallo MySQL 1062 en Q05 con rollback y dos tomas simultáneas con exclusión. | [e2e-concurrencia.json](Evidencias/e2e-concurrencia.json) |
| E2E-PD-14 | Once fallos MySQL 1146 reales en Production, más 72 pruebas HTTP de integración con datos simulados para causas conocidas/desconocidas/sin excepción, sanitización y secundarias. Los dobles se declaran como integración y no reemplazan positivos reales. | [e2e-transversales-principal.json](Evidencias/e2e-transversales-principal.json), [http-production.json](Evidencias/http-production.json) |

## Correspondencia PD-01..10

PD-01..04: selector MySQL, E2E predeterminada/estructura/token y perfiles inválidos DA/CTX. PD-05: diez servicios y once pares serializados. PD-06: ausencia legítima real y fallos del selector/proveedor. PD-07: asignación backend, trámite y calendario independiente. PD-08: propietario/estado/plantilla e identidad de transiciones. PD-09: barreras/rollback/competencia y secundarias de integración. PD-10: HTTP Production y correlación/sanitización. Cada enlace E2E identifica su subcaso; no se suman pruebas superpuestas como un total único.

## Ejecución y reproducción

Los comandos originales unitarios/HTTP están en baseline-inicial.json, selector-unitarias.json, selector-mysql-local.json, alta-transacciones-unitarias.json, http-production.json y regresion-consumidores.json. TRX/logs locales referidos conservan SHA256; las evidencias HTTP seguras y sus hashes se versionan. Inventario real ejecutado: npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope radicacion --format json, y el scope "fecha limite". Es discovery y no E2E.

Preparación: RUN_SCRUM496_LIVE_E2E=1 habilita scrum496PrepareEnvironment.cjs, scrum496PrepareTransversalFixtures.cjs y scrum496PrepareIsolationContext.cjs. Preparar inicialmente el core, ejecutar el recorrido y después los fixtures transversales/contexto. El contexto requiere los suplementos SQL 03/04 de Fixtures; la herramienta persistente ya los integra. La ejecución original los aplicó mediante el script archivado en Fuentes-Ejecutadas, corrigiendo catálogo y sede sin copiar negocio real. El manifiesto de credenciales queda privado en .tmp y se archiva allí al limpiar.

```powershell
$env:RUN_SCRUM496_LIVE_E2E='1'
$env:Logging__EventLog__LogLevel__Default='None'
node --test Tools/e2e-agent/test/scrum496PlantillaPredeterminadaDireccion.live.e2e.test.js
$env:RUN_SCRUM496_TRANSVERSAL_E2E='1'
node --test Tools/e2e-agent/test/scrum496PlantillaTransversales.live.e2e.test.js
# La continuación solo recupera una ejecución detenida por el fixture CTX, con SHA del reporte previo.
node --test .tmp/scrum496-transversales-contexto-resto.test.cjs
$env:RUN_SCRUM496_COMPLEMENTARY_E2E='1'
node .tmp/scrum496-complementarios.cjs
dotnet build Tools/e2e-agent/Scrum496.BarreraMySql/Scrum496.BarreraMySql.csproj --nologo --verbosity quiet
$env:RUN_SCRUM496_CONCURRENCY_E2E='1'
node --test .tmp/scrum496-concurrencia-ejecutada.test.cjs
$env:RUN_SCRUM496_CLEANUP='1'
node Tools/e2e-agent/src/scrum496CleanupEnvironment.cjs
```

Estos son los comandos realmente ejecutados. fuentes-runners-ejecutados.json vincula los tres archivos inicialmente ejecutados en .tmp con sus copias persistentes idénticas byte por byte. Para repetir desde la raíz se pueden usar scrum496ContinueTransversalRecovery.cjs, scrum496ComplementaryChecks.cjs y scrum496Concurrencia.live.e2e.test.js. La recuperación no forma parte de la suite normal: exige el reporte previo fallido y verifica sus 66 subcasos aprobados. No se repite sobre altas a ciegas; la preparación y los guards detectan estado previo.

Entrega ejecutada: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:local-delivery -- SCRUM-496 -Stage development -NonInteractive. El recibo preservado identifica los siete proyectos compilados y los commits ejecutados. Al consolidar se conservaron archivos de prueba adicionales; el recibo histórico no se presenta como vigente para bytes nuevos de tooling ni sustituye el checkpoint final posterior del flujo.

## Fallos y ajustes conservados

La primera integración MySQL detectó AND omitido en RawConditions y una configuración de timeout no admitida por MySQL 5.1; se corrigieron SQL y observación sin alterar configuración global. El arnés inicial de controller omitía HttpContext. La expectativa del builder esperaba actor 77 aunque SCRUM-485 ya usa destinatario 9; el builder quedó intacto. El token ocultaba fallo como éxito vacío y su expectativa se actualizó al rechazo requerido.

El arranque real inicial encontró permisos de EventLog/DataProtection; se deshabilitó EventLog solo en el proceso de prueba. Estructura necesitó metadata de validación sintética. CTX inicialmente carecía de catálogo y sede de su empresa: el alta rechazaba antes del selector. Se corrigió el fixture y se ejecutó la continuación, conservando e2e-transversales.json con status failed y los 66 subcasos principales aprobados como un alcance separado, no una suite ficticiamente verde.

Los primeros asserts de vacío suponían listas donde el contrato real usa null: autocomplete y listado GET vacío. Se corrigió el arnés, preservando API y evidencias históricas. La compilación inicial del auxiliar C# lo incluía en el proyecto principal; DocuArchiCore.csproj ahora lo excluye y la entrega posterior compiló correctamente.

Q05 se forzó con un trigger de duplicado únicamente en el esquema propio, compatible con MySQL 5.1. Su respuesta conserva RAD_TXN_Q05, Operation=registrar-radicacion-Q05 y la fábrica histórica con TechnicalCode=WORKFLOW_RADICACION_UPDATE_FAILED y detalle controlado de unicidad. No se afirma que ese código público sea MYSQL_1062 ni se cambia esa compatibilidad fuera del selector. El monitor InnoDB se examina solo en memoria; se guardan contadores de LOCK WAIT, nunca su contenido global.

## Limpieza y límites

limpieza-local.json acredita siete esquemas ausentes: DA/WF principales, cuatro copias before/after y CTX. Se verificó propiedad exacta antes de eliminar, sin rebobinar secuencias o cambiar negocio/configuración del usuario. Todas las APIs auxiliares se detuvieron por su registro de propiedad. Las pruebas del selector también limpiaron sus esquemas aleatorios por método.

No se certifican otros proveedores/índices, todas las modalidades históricas, navegador React ni el incidente del IIS existente. NU1900 por feed de vulnerabilidades inaccesible no es una auditoría de paquetes aprobada. Los 13 casos históricos opt-in omitidos permanecen explícitos. No se añadieron trabajos de CI ni se ejecutaron workflows manuales para esta validación local.


## Corrección incremental REAL-02 — 2026-11-12

Hallazgo de metadatos resuelto en MiApp.Services `44e36128a77e8bb584fcbbaa0aae546ff0f67141`: destinos con nombre diferente al origen conservan su relación. El helper privado `ConstruirMetadataDestinosValidacionDinamicaAsync` tiene XML y sufijo Async; su llamada se actualizó sin cambiar la firma pública. [Resultado real consolidado](Evidencias/Validacion-Datos-Reales/02-Resultado-Consolidado.md): mismo arnés antes/después, HTTP200, 13 controles, 34 comprobaciones, script794 y metadatos completos; configuración, relaciones, consecutivos y conteos sin cambios durante la prueba.

Pendiente FE-REAL-02 en `tasks.md`: navegador del checkout `D:/imagenesda/React/DocuArchiCore.react` para asignación/bloqueo y limpieza/desbloqueo con datos reales. La lectura estática observa que los destinos empiezan editables y el formulario bloquea campos aplicados por asignación; no depende únicamente del flag soloLectura recibido. Las pruebas existentes ejecutadas en ese checkout produjeron 30 PASS y 1 fallo de etiqueta por mayúsculas sin aplicar cambios frontend; no se presenta ese resultado como E2E real. Véase [traspaso y normas](Traspaso-REAL-02.md).


## REAL-03 — Autocomplete sobre datos existentes

$env:RUN_SCRUM496_REAL_TOKEN='1'; node Tools/e2e-agent/src/scrum496RealTokenRadicado.cjs

[Reporte real](Evidencias/Validacion-Datos-Reales/03-autocomplete-token-2026-11-12T14-23-25-292Z.md): login real, API completa Production con commits/binarios registrados, empresa2/módulo12/aliasDA, plantilla67/RAD_GESTION. Cuatro POST HTTP200: exacto2600466700157 (1 opción/71ms), sufijo6700157 (1/17ms), prefijo26 (49/24ms,149 coincidencias BD), búsqueda ausente (data:null/7ms). Las47 comprobaciones cubren oráculo SQL, contrato rowTomSelect, orden/deduplicación/límite50, correlación y vacío legítimo. El prefijo26 tiene149 coincidencias persistidas. El contrato toma primero50 filas ordenadas y luego deduplica; por eso devuelve49 opciones únicas, coincidentes con el oráculo SQL. No se cambió esa semántica ni se corrigieron filas de la base.

Configuración y resultados SQL estables, consecutivos157/157, documentos941 y estados307 antes/después. No hay SQL de escritura ni fixtures del arnés; el login conserva sus efectos ordinarios. API propia detenida. No certifica interfaz React/IIS ni resuelve el hallazgo de ID remitente136 del radicado manual. Siguiente prueba supervisada: REAL-04 de fecha límite.


## REAL-04 — Fecha límite con calendario existente

$env:RUN_SCRUM496_REAL_DUE_DATE='1'; node Tools/e2e-agent/src/scrum496RealFechaLimite.cjs

REAL-04 técnica ejecutada con login real y API completa Production:6 solicitudes/64 comprobaciones PASS. Trámite1/plantilla67,10 días: desde2026-11-12 devuelve2026-11-26, igual al radicado2600466700157. Base omitida usa fecha local2026-11-12 y devuelve26/11; base sábado2026-11-14 normaliza al primer hábil y devuelve2026-11-30; base festiva persistida2020-01-01 normaliza a02/01 y devuelve2020-01-16. Trámite215 con días NULL conserva HTTP200/data:null/Sin resultados; trámite9 de plantilla69 devuelve HTTP400/PLANTILLA_RADICACION_TRAMITE_INCOMPATIBLE. El oráculo independiente enumera fechas y selecciona la fecha por posición después de filtrar fines de semana y festivos activos; no usa como expectativa la salida HTTP.

Aceptación real PARCIAL: rea_001_feriados solo tiene fechas activas de2014..2020; ninguna de2026. La API coincide con lo configurado, pero este resultado no aprueba el calendario vigente ni su corrección normativa. Revisar/completar el calendario de2026 con la fuente funcional correspondiente y repetir antes de cerrar REAL-04. No se cargaron fechas ni se modificó configuración o código productivo.

Documento y fecha guardada, trámites, calendario, consecutivos157/157, documentos941 y estados307 sin cambios antes/después. El login conserva sus efectos ordinarios; el arnés no hace SQL de escritura ni crea fixtures y detiene su API propia. [Reporte y conteo visible](Evidencias/Validacion-Datos-Reales/04-fecha-limite-2026-11-12T14-30-10-101Z.md). FE-REAL-02 y el ID remitente136 siguen pendientes por separado.


## REAL-05 — Sin activo propio en datos existentes

$env:RUN_SCRUM496_REAL_ACTIVE='1'; node Tools/e2e-agent/src/scrum496RealEstadoActivo.cjs

REAL-05 ejecutada con login real, API completa Production y datos existentes. Gestión141→radicador27, plantilla67. No hay estados0 propios ni de otros propietarios en esa plantilla durante esta ejecución. El radicado2600466700157/estado327 está en estado2 antes/después. Dos GET autenticados HTTP200 devuelven TieneActivoEstado0:false, identidades/contexto nulos, banderas documentales falsas y DestinoPostRegistro:resumen; tienen correlación y el DTO completo se conserva en la repetición. GET sin JWT devuelve401. Las34 comprobaciones pasan para esta rama, pero no acreditan un activo real, su contexto documental ni la ruta Workflow.

Configuración, actor, estados, documento de referencia, consecutivos157/157, documentos941 y estados307 sin cambios. El arnés no hace SQL de escritura ni crea fixtures; el login conserva sus efectos ordinarios. [Reporte y alcance](Evidencias/Validacion-Datos-Reales/05-estado-activo-2026-11-12T14-39-26-933Z.md). No se alteraron estados para forzar la rama pendiente; REAL-05.2 sigue abierta, junto con calendario2026 y hallazgos anteriores.


## REAL-06 — Contador positivo sobre estados existentes

$env:RUN_SCRUM496_REAL_COUNTER='1'; node Tools/e2e-agent/src/scrum496RealContadorPendientes.cjs

REAL-06 aprobada para el contador positivo existente: login real Gestión141→radicador27, plantilla67/estado1. GET contador devuelve HTTP200/message:YES/data.TotalPendientes:131 en64ms, igual al COUNT SQL y al filtrado independiente de metadata de estados. La repetición devuelve131 en11ms, sin consumir pendientes. Se excluyen4 pendientes de otros propietarios,3 propios de otra plantilla y150 estados propios distintos de1. El DTO no devuelve filas del listado. Sin JWT devuelve401; correlación certificada en ambas respuestas autenticadas, no en el rechazo global anterior a MVC. Las43 comprobaciones pasaron.

Metadata de todos los estados y configuración/actor sin cambios; consecutivos157/157, documentos941 y estados307 estables. El estado327 del radicado2600466700157 permanece2 y no se suma. No hay SQL de escritura ni fixtures del arnés; el login conserva sus efectos ordinarios. API propia detenida. [Evidencia real](Evidencias/Validacion-Datos-Reales/06-contador-pendientes-2026-11-12T14-45-43-994Z.md). Solo lectura del total positivo actual: no acredita aquí el delta+1 al enviar, -1 al tomar, la rama de cero pendientes, interacción React ni IIS. Las transiciones reales corresponden a REAL-10/REAL-11; la evidencia histórica controlada de7.7 se conserva separada.


## REAL-07 — Listado GET completo sobre pendientes existentes

$env:RUN_SCRUM496_REAL_LIST_GET='1'; node Tools/e2e-agent/src/scrum496RealListaPendientesGet.cjs

REAL-07 aprobada con login real Gestión141→radicador27/aliasDA, plantilla67/estado1 y API completa Production. El GET devuelve131 filas, iguales al COUNT SQL, al filtrado de estados y al contador consultado en la misma ejecución. Todas las filas coinciden con SQL en identidad, consecutivo, remitente/trámite comparados en memoria, fecha yyyy-MM-dd y tarea Workflow. IDs de estado únicos y orden descendente exacto; excluye4 pendientes ajenos,3 propios de otra plantilla y150 estados propios distintos de1. El radicado2600466700157/estado327 sigue2 y no se incluye.

Se verificaron las siete columnas incluyendo acciones, aliases normalizados, IDs ocultos conservados, aliases de filas/valores y la acción cliente asignacion-tarea con payload de estado/tarea/consecutivo. La acción solo se inspeccionó; no se ejecutó. Metadata GET:Page1/PageSize131/Total131, orden id_estado_radicado desc. GET no recibe paginación/búsqueda; la colección completa conserva el contrato legado incluso con más de100 filas. POST con paginación/búsqueda queda para REAL-08.

Las53 comprobaciones pasaron:GET autenticado/contador/repetición HTTP200 y sin JWT401. Tabla completa, fuentes de filas, configuración/actor y metadata de todos los estados sin cambios; consecutivos157/157, documentos941 y estados307 estables. Sin SQL de escritura ni fixtures del arnés; login con efectos ordinarios y API propia detenida. [Resultado y filas verificadas](Evidencias/Validacion-Datos-Reales/07-listado-pendientes-get-2026-11-12T14-53-37-307Z.md). Este resultado no certifica la interfaz React/IIS, rama vacía del usuario ni paginación/búsqueda POST. Los nombres personales y textos libres se contrastaron en memoria y se omitieron en la proyección de evidencia. El401 global no incluye certificación de correlación; las respuestas autenticadas sí se correlacionaron.


## REAL-08 — Paginación, búsqueda y orden POST sobre datos existentes

$env:RUN_SCRUM496_REAL_LIST_POST='1'; node Tools/e2e-agent/src/scrum496RealListaPendientesPost.cjs

REAL-08 aprobada con login real Gestión141→radicador27, empresa2/módulo12/aliasDA, plantilla67/estado1, API completa Production y formato de request observado en React (SearchType/Search/SortField/SortDir/Page/PageSize/IncludeConfig). Las11 consultas POST devolvieron HTTP200 y141 comprobaciones pasaron, con filas y totales contrastados mediante SQL independiente por caso. La API conserva131 pendientes generales y coincide con el contador consultado en esta misma ejecución.

Página1 y2:10 filas cada una, sin solapamiento; página14:1 fila; página15:0 filas y total131. Orden ascendente/descendente de ID correcto. Búsqueda del consecutivo real2600496700150 con espacios externos:1 fila/total1 tras normalización. Ausencia confirmada por SQL:tabla paginada Rows:[]/Total:0; sin paginación devuelve data:null/message:Sin resultados. PageSize0 sin búsqueda devuelve131 filas. PageSize999 se limita a100. Page0/PageSize-1/campo de orden no permitido/dirección inválida se normalizan a Page1/PageSize25/id_estado_radicado desc; columnas se incluyen aunque IncludeConfig:false. Sin JWT:401.

Todos los oráculos de los casos, metadata de estados, fuentes de filas/configuración/actor y estado del radicado2600466700157 se mantuvieron iguales antes/después; consecutivos157/157, documentos941 y estados307 estables. No hay SQL de escritura ni fixtures del arnés; login con efectos ordinarios y API propia detenida. [Resultado detallado por caso](Evidencias/Validacion-Datos-Reales/08-listado-pendientes-post-2026-11-12T15-40-05-817Z.md). No se ejecutó navegador ni se certifica IIS, orden por todos los campos permitidos, búsquedas por nombres personales o transiciones de estado. Las filas se comparan incluyendo remitente/trámite en memoria, omitiendo esos textos del reporte; se conservan proyecciones seguras, hashes de respuestas, arnés, fuentes y mapper de petición React. La correlación del401 global anterior a MVC no se certifica; los11 POST autenticados sí se correlacionaron.


## REAL-09 — Alta única y rectificación del mapeo físico

[Resultado consolidado](Evidencias/Validacion-Datos-Reales/09-Resultado-Consolidado.md):radicado2600466700158, documento1050, estado328=0, tarea1140/ruta9. Una sola llamada POST HTTP200/415ms; documento/estado/general/respuesta/tarea+1, consecutivos157→158, salientes436 y pendientes131 estables. Se conserva el registro marcado como prueba para REAL-10/11.

Se retira el supuesto dato faltante del ID136 y el fallo de remitente en REAL-09: la interpretación del arnés era incorrecta. RegistroPlantillaBuilder conserva desde antes de SCRUM-496 el mapeo físico histórico: Destinatario_Externo_id_Dest_Ext guarda destinatario interno; Remit_Dest_Interno_id_Remit_Dest_Int guarda remitente externo. El radicado anterior2600466700157 tiene remitente externo7 y destinatario interno136, ambos existentes, con identificación y nombre coherentes. No se repararon datos ni se cambió producción.

La fuente inicial y el fallo del arnés se preservan. La continuación de lectura aprobó40 comprobaciones sin otra alta. La identificación fue obtenida por asignación dinámica real y comparada sin guardar su contenido. Se completó REAL-05 positiva mediante el activo328/contexto/trámite1/ruta9. Pendientes:calendario2026, interacción visual FE-REAL-02 y siguientes transiciones. El contexto conserva gabinete0 configurado; esta prueba no certifica carga de documentos.

Comando de alta ejecutado una vez: RUN_SCRUM496_REAL_REGISTER=1/RUN_SCRUM496_REAL_REGISTER_WRITE=1 node Tools/e2e-agent/src/scrum496RealRegistrarEntrante.cjs. Verificación posterior: RUN_SCRUM496_REAL_REGISTER_VERIFY=1 node Tools/e2e-agent/src/scrum496RealVerificarRegistroEntrante.cjs.


## REAL-10 — Envío real del activo a pendiente

$env:RUN_SCRUM496_REAL_SEND='1'; $env:RUN_SCRUM496_REAL_SEND_WRITE='1'; node Tools/e2e-agent/src/scrum496RealEnviarPendiente.cjs

REAL-10 aprobada con JWT de login real Gestión141→radicador27, empresa2/módulo12/aliasDA, plantilla67 y API completa Production. Se usó exclusivamente el estado328 del radicado de prueba2600466700158/documento1050, marcado por REAL-09. POST enviar-pendiente devolvió HTTP200 y contrato EstadoAnterior0/EstadoActual1, mismo ID/consecutivo y destino resumen. SQL independiente confirmó que solo cambió la columna estado de ese registro; el resto de metadata de todos los estados quedó igual. El contador real pasó131→132 y la consulta estado-activo quedó sin activo. El listado POST con búsqueda exacta devuelve el estado328/tarea1140.

Tras reconciliar la transición se envió una segunda solicitud deliberada:HTTP400/RADICACION_ENVIAR_PENDIENTE_ALREADY_PENDING, sin efectos adicionales. No es un reintento automático ante un resultado incierto. Sin JWT:401. Respuestas autenticadas, incluidas las de rechazo de repetición, correlacionadas por requestId.

Las50 comprobaciones pasaron. Documento, general, respuesta, actor/configuración, vínculos de tarea1140/ruta9 y metadata Workflow iguales; consecutivos158/158, documentos942 y estados308 estables. El arnés no escribe SQL; la transición se ejecuta por la API y la autenticación conserva sus efectos ordinarios. [Resultado detallado](Evidencias/Validacion-Datos-Reales/10-enviar-pendiente-2026-11-12T16-08-56-607Z.md). No acredita rechazos de otros propietarios/plantillas, fallos de proveedor, carreras concurrentes ni interacción React/IIS con esta ejecución. No se ejecutó tomar ni se crearon radicados/tareas nuevos. Se conserva estado1 para REAL-11 y siguen pendientes calendario2026 y FE-REAL-02 visual.


## REAL-11 — Toma del pendiente con reutilización de Workflow

$env:RUN_SCRUM496_REAL_TAKE='1'; $env:RUN_SCRUM496_REAL_TAKE_WRITE='1'; node Tools/e2e-agent/src/scrum496RealTomarPendiente.cjs

REAL-11 aprobada con JWT de login real Gestión141→radicador27, empresa2/módulo12/aliasDA, plantilla67 y API completa Production. POST tomar del estado328/radicado2600466700158 devolvió HTTP200 en78ms con EstadoAnterior1/EstadoActual0, documento1050, tarea1140, destino documentos y WorkflowFueCreado:false. Body vacío: el servidor resolvió el vínculo existente sin ID de tarea suministrado por cliente. SQL independiente confirmó que solo cambió estado de ese registro, contador132→131 y demás metadata de estados intacta. GET estado-activo devuelve328/1050/tarea1140/ruta9; búsqueda exacta en listado pendiente devuelve tabla vacía/Total0.

No se crearon tareas ni registros Workflow:859 tareas,2658 estados Workflow y843 filas de la tabla de ruta antes/después; se conservaron vínculos, actor137 y actividad91. Documento/general/respuesta/configuración/actor iguales, consecutivos158/158, documentos942 y estados308 estables. Una segunda toma deliberada posterior a la reconciliación fue rechazada HTTP400/RADICACION_TOMAR_PENDIENTE_ALREADY_ACTIVE, sin efectos adicionales. Sin JWT:401. Las54 comprobaciones pasaron.

El arnés no escribe SQL; la única transición exitosa se ejecuta por API. La repetición es una prueba explícita del rechazo tras reconciliar, no un reintento automático. [Resultado detallado](Evidencias/Validacion-Datos-Reales/11-tomar-pendiente-2026-11-12T16-15-21-540Z.md). Se probó modalidad2 con tarea existente; no acredita provisión de tarea ausente, modalidad3, rechazos de otros propietarios, carreras concurrentes o fallos de proveedor. No certifica interfaz React/IIS. El POST conserva IdRutaWorkflowConfigurada9 y ruta efectiva nula en su contexto según contrato existente; GET estado-activo sí acreditó efectiva9 desde Workflow. El gabinete0 se conserva según configuración. Calendario2026 y FE-REAL-02 visual siguen pendientes. El registro de prueba queda activo0; no se ejecuta cierre ni limpieza.

Batería real:10 casos aprobados; REAL-04 pendiente de calendario vigente. No se declara aceptación completa/publicación por estos resultados.


## Aceptación posterior de REAL-04 por el usuario

REAL-04 queda **aprobada** por instrucción expresa del usuario, conservando el calendario actual y el resultado2026-11-26 observado en React. REAL-04.2 se cierra por dispensa, sin carga de festivos ni nueva ejecución. Las referencias cronológicas anteriores al calendario pendiente describen el estado histórico; el estado vigente está en [la aceptación consolidada](Evidencias/Validacion-Datos-Reales/04-Resultado-Consolidado.md). No se certifica actualización ni corrección normativa del calendario. La batería tiene11 casos aprobados en sus alcances, uno por aceptación expresa de la limitación. La revisión final y publicación conservan sus controles propios.


## Cierre visual y revisión técnica local vigentes

FE-REAL-02 aprobada en el ciclo observado mediante grabaciones reales del usuario: selección/asignación/bloqueo y retirada/limpieza/desbloqueo con escritura posterior. Véase [cierre técnico](07-Cierre-Tecnico.md) para evidencias y límites. Las menciones cronológicas anteriores al frontend pendiente describen estados históricos; no se acredita red, despliegue ni todos los scripts. REAL-04 conserva la aprobación expresa del calendario actual.


## Publicación e integración posterior

Los cuatro satélites se integraron con CI aprobado y árboles idénticos a sus commits revisados. Véase [publicación e integración](08-Publicacion-E-Integracion.md) para PRs, merges y unidad final de CI. Las notas previas de publicación pendiente son cronológicas. La integración del coordinador exige su CI final aprobado; este informe se prepara antes de ese merge.
