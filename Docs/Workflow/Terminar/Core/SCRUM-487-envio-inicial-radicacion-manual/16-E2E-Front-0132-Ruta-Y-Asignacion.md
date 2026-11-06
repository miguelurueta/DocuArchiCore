# SCRUM-487 — Terminación por ruta del radicado frontend 2600466700132

Fecha: 2026-11-05. Alcance RQ-01/RQ-03/RQ-05, avance parcial de la matriz 4.3. El usuario autorizó expresamente crear y ejecutar la E2E de terminación y asignación de este radicado. Antecedentes: [Ruta Normal](10-E2E-Real-Ruta-Normal-1.md), [corrección de actividad efectiva](13-Correccion-Actividad-Virtual-Y-Bandeja.md) y [E2E del flujo 25](15-E2E-Front-0131-Flujo-25-Y-Asignacion.md).

## Resultado y registro receptor

**Terminación y asignación grupal verificadas: 17 controles aprobados, cero fallidos y un único POST real.** Se ejecutó la API completa en Production sobre las bases DA/WF actuales del equipo, con login Gestión 141 / Workflow 137. No se creó otro radicado ni se preparó selección mediante SQL.

| Operación HTTP real | Resultado | Duración |
|---|---|---|
| GET /api/radicacion/estados/304/politica-terminacion | 200, success=true, WorkflowConnectorSelection y tarea 1118 | 85 ms |
| GET /api/workflow/tareas/1118/transiciones | 200, conector 1 de Ruta permitido hacia AUXILIARCONTABLE, versión 2804 | 55 ms |
| POST /api/workflow/tareas/1118/terminaciones | 200, success=true | 343 ms |

El POST envió tokenVersion=2804 e idConector=1, con Idempotency-Key nueva e intención durable. RequestId: 1501631f-ed85-4cd4-b4f9-50923e3bffd1. La clave de idempotencia queda únicamente en el archivo privado de intención.

| Registro | Antes | Después |
|---|---|---|
| Documento / registro general | RAD_GESTION 1025, registro general 1198, trámite 296 FACTURA SERVICIOS PUBLICOS | Sin cambios |
| Estado Radicación | 304, estado 0, tarea 1118 | Estado 2, misma tarea 1118 |
| Estado Workflow origen | 2804, actividad 91, usuario 137, marcador 1 | Cerrado a 2026-11-05 16:04:47, marcador 0 |
| Estado Workflow nuevo | No existía | 2805, actividad 92 AUXILIARCONTABLE, abierto, Estado_Tarea=0 y marcador 0 |
| Flujo y nodo del sucesor | No aplica | Ambos en 0, coherentes con Ruta |
| Usuario / selección del sucesor | No aplica | Id_Usuario=NULL, Fecha_Seleccion=NULL |
| Idempotencia / auditoría | Cero intenciones y auditorías de terminación | Una intención COMPLETED, radicacion_actualizada=true y una auditoría |

El conector inicial configurado es 1: actividad 91 a 92 en ruta 9. Para actividad 92 existe un único grupo activo: 45; su única cuenta activa consultada es Workflow 63, login melbaa. La asignación comprobada es al grupo, sin afirmar asignación individual a esa cuenta.

La consulta SQL equivalente de bandeja grupal incluyó el estado 2805: actividad 92, usuario/selección/fin nulos, Estado_Tarea=0, ESTADO_ACTIVIDA_MODULO_RAD=0 y DAT.estado_modulo_radicado=0. Se conserva la distinción entre condiciones de persistencia y aceptación visual: no se navegó la UI del legado ni se ejecutaron todos sus filtros variables de sesión, fecha o límite.

## Participantes y preservación

El destinatario documental permanece Carolina Cruz, ID interno 136 / Workflow 139, y el remitente externo EMSA, ID 7. La salida inicial probada sigue el conector de Ruta 1 al grupo 45. La destinataria documental no sustituye ese destino configurado del conector ordinario.

Los nombres físicos históricos están invertidos: Destinatario_Externo_id_Dest_Ext guarda el responsable interno 136, y Remit_Dest_Interno_id_Remit_Dest_Int guarda el remitente externo 7. No se intercambiaron ni corrigieron esos campos por su nombre. El hash completo de la fila RAD_GESTION se conservó antes/después del envío, al igual que registro general, respuesta y documentos del gabinete.

Se conservaron la tarea 1118 y su cabecera. No se seleccionó ni continuó el sucesor 2805, que quedó disponible para comprobación manual.

## Alcance documental, configuración y límites

La política documental está pendiente en SCRUM-489 y queda fuera de aceptación de esta prueba. El conteo de documentos fue cero antes/después; se registra como dato del caso, sin calificarlo como regresión ni implementación de la política pendiente. No se cargaron archivos ni se alteraron tipologías, permisos o reglas.

El proceso propio habilitó RADICACION_TERMINATION_POLICY y desactivó EmailDispatch__EnableDispatchService. No se cambió configuración persistida ni se certificó entrega de correo o equivalencia de configuración con el proceso que atiende al frontend. Los hashes de DLL de Services y Repository coincidieron con sus salidas compiladas; el reporte registra procedencia de binarios, fuentes y arnés sin inventar un commit nuevo.

Solo se añadieron el arnés, esta documentación, evidencia y trazabilidad de la tarea 7.2. No se modificó la aplicación ni se implementó SCRUM-490. Esta ejecución no completa la matriz global 4.3 ni la revisión integral 4.5, no repite suites históricas ni demuestra cero regresiones.

## Comando, protección de repetición y evidencias

Comando realmente ejecutado:

    node Tools/e2e-agent/run-scrum487-front0132-termination.cjs --current-test-db --execute-authorized

El arnés revalida identidad, trámite, ruta, selección, propietario, versión, conector y grupo; obtiene política/preview frescos y comprueba ausencia de cambios antes de enviar. Luego verifica cierre, sucesor único, identidad de tarea/ruta, flujo/nodo, asignación grupal, cambio DA 0 a 2, idempotencia/auditoría, conservación documental y consulta equivalente de bandeja.

La intención privada .tmp/terminacion-0132-1118-1-intencion.json impide otra ejecución. La comprobación del guard terminó con código 1 esperado, postAttempts=0, sin consultas/API y sin cambiar el hash del informe original. No fue un segundo POST ni un replay. Ante incertidumbre, reconciliar la intención y los registros antes de cualquier decisión; no borrar la intención ni generar otra clave para eludirla.

node --check aprobó la sintaxis del arnés. Se preservaron los bytes ejecutados y se verificó su hash contra el reporte.

- [HTTP, registros posteriores y 17 controles](Evidencias/e2e-front0132-terminacion-asignacion.json).
- [Arnés realmente ejecutado](Evidencias/front0132-harness-ejecutado.cjs.txt).
- [Protección ante repetición](Evidencias/front0132-bloqueo-repeticion.json).
