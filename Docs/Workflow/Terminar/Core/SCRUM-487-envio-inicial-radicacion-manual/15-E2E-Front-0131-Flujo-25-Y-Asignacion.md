# SCRUM-487 — Envío inicial del radicado frontend 2600496700131

Fecha: 2026-11-05. Alcance RQ-01/RQ-03/RQ-05, avance parcial de la matriz 4.3. El usuario solicitó crear y ejecutar una E2E para terminar este radicado y comprobar su asignación. Antecedentes: [integración principal](11-Integracion-Principal-Y-Flujo-0128.md), [recepción y continuidad virtual](14-E2E-Actividad-Virtual-Y-Continuidad.md) y [pruebas](07-Pruebas.md).

Se creó únicamente un arnés E2E en Tools/e2e-agent. No se modificaron la lógica de la aplicación, los contratos HTTP, la configuración persistida, los documentos ni las asignaciones mediante SQL. La terminación se hizo por el POST existente, una sola vez, con login real Gestión141/Workflow137 y API completa en Production sobre las bases DA/WF actuales del equipo. El proceso propio desactivó correo externo y habilitó la política de terminación; no certifica notificación externa ni la configuración del proceso que atiende al frontend.

## Resultado observado

**La terminación y asignación pasaron 17 controles. Se confirmó un hallazgo documental separado: la API permitió enviar el radicado sin documentos.** No se presenta ese envío como cumplimiento de la obligatoriedad del rótulo.

| Operación HTTP real | Resultado |
|---|---|
| GET /api/radicacion/estados/303/politica-terminacion | 200, success=true, WorkflowConnectorSelection y tarea1117 |
| GET /api/workflow/tareas/1117/transiciones | 200, tokenVersion2802, conector302 permitido hacia AUXILIARCONTABLE |
| POST /api/workflow/tareas/1117/terminaciones | 200, success=true, 306ms; un único intento |

Payload real: tokenVersion=2802 e idConector=302. Se enviaron Idempotency-Key y X-Correlation-ID nuevos; la clave real se conserva únicamente en la intención privada. RequestId del POST: cccd97dc-2d6d-4083-a656-b1b4f1203651.

| Registro | Antes | Después comprobado |
|---|---|---|
| RAD_GESTION | ID1024, trámite307 FACTURA FLUJO, flujo25 | Sin cambios |
| Registro general / respuesta / documentos | Registro1197, sin respuesta ni documentos en CONTABIL | Sin cambios |
| Estado Radicación |303, estado0, tarea1117 |303, estado2, misma tarea1117 |
| Estado Workflow de origen |2802, actividad91, usuario137, flujo25/nodo197, marcador1 | Cerrado a2026-11-05 15:39:08, marcador0 |
| Estado Workflow sucesor | No existía |2803, actividad92, flujo25/nodo198, abierto, Estado_Tarea0 y marcador0 |
| Propietario y selección del sucesor | No aplica | Id_Usuario=NULL y Fecha_Seleccion=NULL; recepción grupal |
| Idempotencia / auditoría | Cero intenciones y auditorías de terminación | Una intención COMPLETED, radicacion_actualizada=true y una auditoría |

## Asignación y bandeja

El conector302 enlaza nodo197/actividad91 con nodo198/actividad92. La actividad92 AUXILIARCONTABLE tiene un único grupo activo en la ruta9: grupo45. Su única cuenta activa consultada fue usuario Workflow63, login melbaa. La configuración no prescribe usuario específico ni balanceo.

Por ello Id_Usuario=NULL es coherente con la recepción al grupo; no se asignó individualmente a melbaa ni permaneció a nombre de Luz. La consulta equivalente de bandeja grupal incluyó el estado2803 con actividad92, usuario/selección/fin nulos, Estado_Tarea0, ESTADO_ACTIVIDA_MODULO_RAD0 y DAT.estado_modulo_radicado0. Se verificó correspondencia con los predicados del legado en workflow/ClassListandoTareas.vb, líneas817–828. No se navegó la pantalla WebForms ni se verificaron todos los filtros variables de sesión, fecha o límites de esa pantalla.

No se seleccionó ni continuó el estado2803. Quedó disponible para comprobación manual del usuario.

## Hallazgo documental y alcance separado

La inspección previa del trámite307 confirmó seis tipologías, OBLIGA_LISTA_CHEQUEO=1 y Rótulo Radicado77 con OBLIGATORIO=1 y UNICO=1. El conteo real antes/después de la E2E fue cero documentos en CONTABIL. El POST devolvió éxito sin que el arnés agregara archivos, modificara esas reglas o enviara banderas para omitirlas.

Este resultado aporta evidencia al alcance independiente de validación documental registrado previamente como SCRUM-489, según el journal local confirmado del publicador. No implementa ese ticket ni se atribuye el rechazo ausente a una línea concreta sin completar su diagnóstico. Tampoco implementa SCRUM-490, cuyo defecto de contexto documental corresponde a consultas de alta/toma/estado activo.

## Ejecución, controles y reproducción segura

Comando realmente ejecutado:

    node Tools/e2e-agent/run-scrum487-front0131-termination.cjs --current-test-db --execute-authorized

El arnés comprueba identidad del radicado/estado/tarea, selección y versión, flujo/nodo/conector/grupo, equivalencia de DLL de Services y Repository, autenticación real, política y preview frescos y ausencia de cambios antes del POST. Después contrasta cierre, sucesor único, conservación de tarea/flujo, actividad/nodo, recepción grupal, DA0→2, idempotencia/auditoría, conservación de documento/registro general/respuesta y presencia en la consulta equivalente de bandeja.

La intención durable .tmp/terminacion-0131-1117-302-intencion.json impide otro envío. No volver a ejecutar para repetir la mutación. Si una petición queda incierta, reconciliar primero su intención y registros; no generar otra clave ni borrar la intención. Tras la ejecución se añadió una protección temprana para conservar el informe original al detectar intención existente; el archivo del arnés realmente ejecutado se preservó antes de ese ajuste y su hash coincide con el reporte.

Validación del código del arnés: node --check. Verificación adicional de protección: invocación posterior bloqueada antes de consultas/API, postAttempts=0 y sin cambiar el hash del informe original. Esta invocación no es un segundo POST ni un replay de la operación.

## Evidencias y límites

- [Resultado HTTP/SQL y 17 controles](Evidencias/e2e-front0131-terminacion-asignacion.json).
- [Bytes del arnés ejecutado](Evidencias/front0131-harness-ejecutado.cjs.txt).
- [Comprobación de bloqueo de repetición](Evidencias/front0131-bloqueo-repeticion.json).

El informe incluye hashes de binarios, fuentes productivas consultadas y arnés, sin representar cambios locales como un nuevo commit. Los snapshots completos e intención permanecen privados en .tmp. La evidencia acredita este caso Flujo/Normal/marcador1; no completa la matriz4.3 ni la revisión integral4.5, no demuestra cero regresiones y no incluye UI, carga, selección posterior o entrega de correo. No se publicó, mergeó ni actualizó Jira por esta prueba.
