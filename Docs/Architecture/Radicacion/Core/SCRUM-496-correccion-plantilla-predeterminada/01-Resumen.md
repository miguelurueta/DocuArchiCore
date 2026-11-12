# SCRUM-496 — Plantilla predeterminada por dirección

Estado: REAL-01 aprobada con datos reales tras corrección de registros por el usuario; restantes pruebas supervisadas y publicación pendientes. La aceptación sintética previa conserva su alcance histórico. IIS permanece sin modificar. Diseño aprobado: una única plantilla activa por dirección, coherente con la marca default, sin nuevos parámetros HTTP.

## Fuentes y antecedentes

- [Prompt BE-06 y matrices obligatorias](../AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-06-correccion-plantilla-predeterminada.md).
- [Exploración y política 7.1](../AutocompleteRadicadosYDetalleDocumental/Exploracion/01-Exploracion-Consolidada.md).
- [Plantilla default SCRUM-345/346](../../../../Radicacion/Validacion/Core/SCRUM-345-plantilla-default-radicacion/01-Resumen.md).
- [Pendientes SCRUM-318](../../../../Radicacion/Tramite/Core/SCRUM-318-actualiza-api-pendientes-radicacion/01-Resumen.md), [estado activo SCRUM-319](../../../../Radicacion/Tramite/Core/SCRUM-319-api-estado-radicado-activo-contexto/01-Resumen.md) y [contador SCRUM-320](../../../../Radicacion/Tramite/Core/SCRUM-320-api-contador-radicados-pendientes/01-Resumen.md).
- [Enviar SCRUM-321](../../../../Radicacion/Tramite/Core/SCRUM-321-api-envia-radicado-a-pendiente/01-Resumen.md), [tomar SCRUM-322](../../../../Radicacion/Tramite/Core/SCRUM-322-api-tomar-radicado-de-pendiente-contexto/01-Resumen.md) y [módulos SCRUM-416](../../../../Radicacion/Tramite/Core/SCRUM-416-tomar-pendiente-modulos-2-y-3/01-Resumen.md).
- [Fecha base SCRUM-340](../../../../Radicacion/Tramite/Core/SCRUM-340-actualizacion-api-fecha-limite/01-Resumen.md).

Esta carpeta conserva exclusivamente cambios y evidencias de SCRUM-496. Las referencias anteriores son históricas y no certifican el comportamiento actual.

## Implementación

El selector requiere dirección interna, consulta hasta dos activas sin filtrar antes la marca y acepta solo una activa marcada y con metadata válida. Los diez servicios del flujo entrante usan ese selector; no se agregan parámetros HTTP, cambios de DTOs ni React. Alta y fecha rechazan trámites de otra plantilla. El alta revalida en su conexión/transacción después de Q01 y antes de Q02/Q03, preservando identidad, exclusión de activo y rollback.

Cuatro commits productivos están fijados en implementation-snapshots.json del cambio OpenSpec. Los checkouts limpios de publicación tienen los mismos commits y bytes de fuente que los primarios probados; los tres archivos ajenos del checkout API se preservaron. MiApp.DTOs y Abstractions no tienen cambio funcional.

## Validación local

Se completó la matriz BE-06 por subcasos: recorrido real de diez servicios, once pares HTTP comparados con la versión anterior, dos contextos autenticados, configuraciones inválidas, causa MySQL real, permisos, listados, límites/vacíos y concurrencia. La evidencia distingue suites fallidas de preparación y la continuación ejecutada después de corregir el fixture; no transforma sus resultados originales en PASS.

Pasaron 22 pruebas del selector (17 unitarias y cinco MySQL), una prueba MySQL adicional de pertenencia/días, 72 pruebas HTTP Production con datos simulados, y 26 casos transaccionales incluidos en la regresión focal. La regresión tiene 313 aprobadas y 13 omitidas, no contabilizadas como PASS. La revisión LEG incluye 35 miembros. DOC contrasta 315 símbolos, cuatro casos de uso y cuatro diagramas. Consultar [05-Pruebas.md](05-Pruebas.md) y [aceptación por caso](Evidencias/e2e-aceptacion.json).

Las siete bases sintéticas se eliminaron y su ausencia quedó comprobada. Se usó MySQL local autorizado, sin Docker ni cambios de datos del usuario. La entrega development fue verificada al ejecutar las E2E; al preparar los artefactos de publicación se agregaron sus copias persistentes, sin cambiar los cuatro commits productivos. No se afirma que el recibo anterior cubra nuevos bytes de tooling.

## Estado del flujo

Implementación y evidencia locales listas para la revisión final y publicación gestionada. El PR coordinador existente es [771](https://github.com/miguelurueta/DocuArchiCore/pull/771); aún contiene la planificación hasta publicar los commits nuevos. Merge y archivo pertenecen a pasos posteriores. No se modifica IIS ni se certifica el incidente original de ese despliegue.

## Hallazgo REAL-01 con datos existentes

La API actual sobre docuarchi, empresa 2/módulo 12, devuelve HTTP 400 PLANTILLA_ACTIVAS_MULTIPLES. Existen tres entrantes activas (67,74,75) de empresa 2 y solo67/RAD_GESTION marcada. Pendiente confirmar si deben coexistir activas con una sola predeterminada. No se modifica configuración para hacer pasar la prueba. [Resultado visible](Evidencias/Validacion-Datos-Reales/01-plantilla-default-2026-11-12T11-42-35-708Z.md).

### Repetición REAL-01 aprobada

El usuario corrigió la configuración. La repetición con login real devuelve HTTP200, success=true, ID67/RAD_GESTION/RADICACION ENTRANTE. 74/75 están inactivas. No hubo modificación de plantillas/consecutivos durante esta prueba. [Resultado actualizado](Evidencias/Validacion-Datos-Reales/01-plantilla-default-2026-11-12T12-05-59-021Z.md).

## REAL-02: estructura correcta y metadatos pendientes

HTTP200 y13 controles de67/RAD_GESTION; cinco dinámicos coinciden con BD. La relación del script794 hacia IDENTIFICACION_REMITENTE no aparece como destino bloqueado en la metadata. La causa está en un helper intacto respecto al commit base. [Resultado supervisado](Evidencias/Validacion-Datos-Reales/02-Resultado-Consolidado.md). Aprobación/publicación siguen detenidas.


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
