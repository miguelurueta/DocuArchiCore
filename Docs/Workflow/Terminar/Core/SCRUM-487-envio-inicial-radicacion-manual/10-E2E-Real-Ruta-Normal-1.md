# SCRUM-487 — E2E real Ruta Normal, marcador inicial 1

Ejecución aprobada técnicamente. Aceptación del resultado por el usuario pendiente. Captura UTC: 2026-11-04T15:08:32.433Z.

Radicado **2600466700126**, tarea **1112**, conector **1**. El alta usa el productor SCRUM-485; el envío usa la API compilada del worktree SCRUM-487, autenticación/JWT real y MySQL actual. No se enviaron tareas históricas.

| Operación HTTP real | Estado | success | RequestId |
|---|---|---|---|
| policy | 200 | true | 0HNPQGLB6H8T3:00000003 |
| preview | 200 | true | cfd1ef505cbf1dbe83f5e9dd56278f32 |
| complete | 200 | true | scrum487-case1-1793804791663-46027e |
| replay | 200 | true | scrum487-case1-1793804791663-46027e |

POST ejecutado: `/api/workflow/tareas/1112/terminaciones`, con tokenVersion 2792 e idConector 1. Se repitió el mismo cuerpo y la misma clave de idempotencia; no se publica la clave. La lectura posterior al replay coincide íntegramente con la lectura tras el primer envío: dos estados, una auditoría Termina y una intención COMPLETED.

| Tabla / registro | Valores comprobados |
|---|---|
| RAD_GESTION | id_Radicado=1019; consecutivo=2600466700126; folios=2 |
| ra_registro_general_radicacion | id_registro_general_radicado=1192; id_Radicado_plantilla=1019 |
| ra_rad_estados_modulo_radicacion | id_estado_radicado=298; estado 0 → 2; id_tarea_workflow=1112; radicador=27; plantilla=67; trámite=296 |
| inicio_tareas_workflow | id_Tarea=1112; ruta=9; una cabecera conservada |
| estados_tarea_workflow — origen | id_Estado=2792; actividad=91; usuario=137; selección=2026-11-04 09:54:06.000000; fin=2026-11-04 10:07:27.000000; marcador 1 → 0 |
| estados_tarea_workflow — siguiente | id_Estado=2793; misma tarea=1112; actividad=92; usuario=null; selección=NULL; fin=NULL; marcador=0 |
| DAT_ADIC_TARCONTABILIDADCCV | ID_DAT=893; tarea=1112; radicado=2600466700126; flujo=0 (releído después del replay) |
| wf_log_workflow | id_log_workflow=162; operación=Termina; terminacion=normal;origen=manual_connector;conector=1;estado_cerrado=2792;estado_creado=2793;radicacion_actualizada=1 |
| workflow_terminaciones_idempotencia | id=25; estado=COMPLETED; cerrado=2792; id_tarea_sucesora=2793; auditoría=162; radicacion_actualizada=true |
| ra_respuesta_radicado / ra_log_respuesta_radicado | 0 / 0 filas después del replay; requiere_respuesta=0 |

La comparación del alta con el radicado legado 2600466700108 conservó ocho tablas y sus comprobaciones funcionales. Diferencia explícita: RAD_GESTION.id_tipo_flujo_workflow es 0 en el legado y NULL en el alta moderna; Workflow y datos dinámicos tienen flujo 0. RegistroPlantillaBuilder permite NULL al no recibir flujo; el resolvedor de terminación consulta el flujo del estado Workflow. No se declara igualdad exacta ni se modifica este dato para forzar la comparación. PLACA y TipoRadicado conservan las diferencias de entrada ya declaradas por el productor.

Intentos previos conservados en los reportes de ejecución: arranque sin POST; alta detenida por diferencia NULL/0; consulta de política HTTP 503 por flag deshabilitado; arnés detenido ante el aviso informativo EMAIL_NOTIFICATION_CONFIGURED; POST rechazado 409 por falsa ambigüedad del vínculo DA. Se reutilizó siempre el radicado identificado después del alta. No se creó un segundo radicado al reanudar. El flag RADICACION_TERMINATION_POLICY se habilitó solo en el host propio; la configuración guardada permanece intacta.

Defecto de código detectado y corregido durante esta E2E: ConsultarVinculosRadicacionAsync concatenaba AND e.id_tarea_workflow después del último LEFT JOIN sin generar WHERE. En una base con otras tareas devolvía vínculos ajenos y rechazaba el envío. Se cambió exclusivamente ese prefijo a WHERE, conservando parámetros, LEFT JOIN, límite dos y validación de ambigüedad real. Las tres pruebas físicas con cero, uno y dos vínculos propios más dos ajenos reprodujeron dos fallos antes de la corrección y pasan después. Regresión actual: 508 pruebas; MySQL físico: 31. [Diagnóstico y reproducción](Evidencias/diagnostico-filtro-contexto.json).

Limitaciones: caso de API, sin navegador; despacho de correo deshabilitado en el host propio, sin certificación de entrega; siete variantes iniciales de negocio y restantes casos pendientes, SQL Server físico y evaluación de contención/índice DA pendientes. No se publicó ni se hizo merge. Las filas documentales, generales, dinámicas y de respuesta se releyeron después del replay y coinciden con el alta; los estados Workflow, DA, auditoría e idempotencia también tienen lecturas posteriores al envío y replay.

[Evidencia con registros, comprobaciones, hashes de código/binarios y resultados HTTP](Evidencias/e2e-ruta-normal-1.json).

Destino configurado: grupo habilitado 45 en ruta 9 / actividad 92. ResolveOrdinaryAsync resuelve grupo cuando no hay usuario explícito; el sucesor tiene Id_Usuario=NULL y FECHA_SELECCION=NULL. Esto acredita envío a la actividad, sin afirmar asignación individual ni una comprobación de la bandeja UI.
