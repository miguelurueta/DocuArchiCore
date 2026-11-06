# SCRUM-485 — Caso E2E de Radicación con flujo 22

**Rectificación de procedencia:** el usuario indicó que 0104 no debe utilizarse como referencia validada del módulo viejo y registrará un caso nuevo allí. La coincidencia de datos con la imagen no acredita su procedencia. La comparación formal con el legado queda pendiente de ese nuevo consecutivo. Las capturas y reportes anteriores se conservan como evidencia del momento; sus etiquetas de referencia legacy no equivalen a una procedencia confirmada. El HTTP 400, la persistencia parcial de 0105 y las comprobaciones contra configuración/código existentes son observaciones independientes que se mantienen.

Caso de la matriz solicitado por el usuario: imagen FACTURA CONTRATO SERVICIO. La búsqueda en las bases actuales encontró **2600496700104**, trámite **298 FACTURA CONTRATACION SERVICIO**, plantilla 67 y flujo **22 FACTURA CONTRATO SERVICIO**, coincidiendo con fecha documental 2019-10-07 y vencimiento 2026-12-14. Se capturaron sus tablas antes de la E2E; el arnés no creó ese registro de referencia ni atribuye al usuario una confirmación textual del consecutivo.

**Resultado: E2E fallida, con filas ya persistidas.** POST HTTP 400, RADICACION_VINCULO_WORKFLOW_FALLIDO. La inspección posterior, sin otro POST, obtuvo **16 validaciones correctas y 5 fallidas**. GET de conectores devolvió HTTP 409, WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE. No se presenta como prueba aprobada ni como ausencia de escrituras.

## Contexto y entrada

Actor Gestión 141/Luz, radicador 27, propietario Workflow 137 y actividad de su grupo 91. El flujo tiene una única actividad inicial: nodo/registro 170, actividad 91 y usuario específico 0. Trámite requiere_respuesta=0; por tanto, la referencia no tiene solicitud de respuesta ni auditoría de respuesta. Este caso no reutiliza la precondición de respuesta obligatoria del anterior TUTELAS.

La solicitud moderna se construyó desde los valores de la fila de referencia: remitente y destinatario por sus IDs efectivos, asunto, anexos, folios 1, campos del formulario, expediente/relaciones y fechas. El flujo se selecciona expresamente con ID 22: el catálogo del trámite no tiene ID_WF_FLUJOS_TRABAJO configurado. Se declararon nuevamente dos diferencias modernas: TipoRadicado INTERNA/2 y PLACA tomada del fixture existente cuando falta en legacy; PLACA es independiente de interna/externa. No se sustituyeron la fecha documental antigua ni el vencimiento por otros valores para pasar validaciones.

## Persistencia después de HTTP 400

| Dato | Valor comprobado |
|---|---|
| Radicado generado | **2600496700105** |
| ID registro | 998 |
| ID estado Radicación | 279 |
| Estado DA | **0 — activo** |
| id_tarea_workflow en estado DA | **0 — vínculo sin confirmar** |
| Flag_Flow de plantilla | **2**, no alcanzó la confirmación 7 |
| Tarea Workflow ya creada | **1096** |
| Estado Workflow | 2767 |
| Nodo de flujo persistido | **91**, esperado **170** |
| Marcador de estado Workflow | 0, hallazgo previo todavía abierto |

El primer reporte tiene created=[] porque la API devuelve error sin los IDs de un alta exitosa. La consulta posterior independiente acredita el documento y la tarea ya creados: ese array vacío no significa que no haya escrituras. DA del alta y Workflow se confirman antes de la fase final de vínculo, que falla y revierte su propia transacción. El consecutivo quedó consumido. No se inventa atomicidad distribuida ni se borran esas filas como compensación automática.

| Tabla | Filas referencia 0104 | Filas nuevo 0105 |
|---|---|---|
| RAD_GESTION | 1 | 1 |
| ra_registro_general_radicacion | 1 | 1 |
| ra_respuesta_radicado | 0 | 0 |
| ra_rad_estados_modulo_radicacion | 1 | 1 |
| ra_log_respuesta_radicado | 0 | 0 |
| INICIO_TAREAS_WORKFLOW | 1 | 1 |
| ESTADOS_TAREA_WORKFLOW | 1 | 1 |
| DAT_ADIC_TARCONTABILIDADCCV | 1 | 1 |

El contraste cubre ocho grupos: seis tablas con una fila y dos con ausencia de filas válida, **100 columnas de filas presentes**. No se afirman 171 valores comparados porque respuesta/auditoría no existen en este caso. Los campos documentales, propietarios, IDs de flujo, fechas, prefijo del consecutivo y ausencia de respuesta coinciden; los detalles se conservan en la evidencia sanitizada. El hash de la referencia 0104 coincide antes/después de la inspección.

## Defecto 1 — respuesta opcional tratada como obligatoria al vincular

RegistroRadicacionPolicyService.Evaluate decide Q06/Q07 por requiere_respuesta=1. Para trámite 298 es cero, por lo que no se crean esas filas, igual que en legacy. En cambio, RaRadEstadosModuloRadicacionR.ConfirmarVinculoWorkflowRadicacionAsync exige incondicionalmente responseRows.Count==1. La ausencia legítima provoca el rechazo del vínculo después de que DA y Workflow ya confirmaron sus altas.

Se confirmó con código, ausencia de respuesta en ambos casos y operación correlacionada confirmar-vinculo-radicacion en el log del POST. La condición ya estaba en la base anterior a la ampliación; ser preexistente no elimina el defecto. Debe resolverse desde configuración backend confiable, permitiendo ausencia únicamente cuando no se requiere respuesta y conservando cardinalidad, propiedad y rechazo de vínculos cruzados. No crear una respuesta ficticia para evitar el error. Otros trámites módulo 2 sin respuesta son candidatos a la misma rama, pero no se presentan como ejecutados.

## Defecto 2 — actividad general confundida con nodo del flujo

SolicitaDatosActividadInicioFlujoRepository devuelve dos valores diferentes: IdRegistroActividadFlujoTrabajo=170 e IdActividadFlujoTrabajo=91. RegistrarTareaWorkflowInternaAsync utiliza el segundo para ID_ACTIVIDAD_FLUJO_TRABAJO, mientras el legado utiliza el primero. La tarea nueva queda con Id_Actividad=91 correcto, pero también con ID_ACTIVIDAD_FLUJO_TRABAJO=91 incorrecto.

WorkflowTaskPreviewRepository.FindFlowActivityAsync consulta ese campo como PK ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO. En la lectura actual existe el nodo 170 del flujo 22 y no existe un nodo PK 91. TransitionConnectorResolver exige que nodo, flujo y actividad coincidan; la consulta real de conectores devolvió HTTP 409. La corrección debe conservar actividad del actor y dueño y pasar IdRegistroActividadFlujoTrabajo como nodo. Los tests existentes que esperan el valor de actividad general en ese parámetro también deben revisarse: no son un oráculo independiente del legado.

## Fallos de aceptación y consecuencias

| Comprobación | Resultado observado |
|---|---|
| Vínculo DA a tarea confirmada | 0 frente a 1096 |
| Nodo inicial configurado | 91 frente a 170 |
| Marcador que excluye Radicación de Workflow | 0 frente a 1; defecto conocido separado |
| Marcador de plantilla confirmado | 2 frente a 7, consecuencia del vínculo fallido |
| Preview de conectores disponible | HTTP 409 frente al éxito esperado |

Los cinco fallos no se contabilizan como cinco causas independientes. Hay dos defectos nuevos confirmados y el hallazgo anterior del marcador; vínculo sin confirmar y Flag_Flow 2 son efectos del primer defecto. El [traspaso de marcador/terminación](16-Dependencia-Marcador-Con-Terminacion.md) conserva su alcance, separado de estas dos correcciones del alta.

## Comandos, evidencia y continuidad

```powershell
node Tools/e2e-agent/run-scrum485-flow.cjs --live --current-test-db
node Tools/e2e-agent/run-scrum485-flow.cjs --live --current-test-db --inspect-only
```

El primer comando se ejecutó una vez y creó únicamente el caso fallido. El segundo arranca API/login reales pero consulta las filas y el preview; no vuelve a registrar. Requieren configuración, entrada y snapshots privados presentes en .tmp/scrum485-flujo. Los reportes incluyen hashes de fuentes y DLL; el binario corresponde al árbol de trabajo corregido de auditoría, no a un commit nuevo declarado ficticiamente.

- [Alta fallida](Evidencias/e2e-flujo-22-alta-fallida-2026-11-02.json).
- [Inspección y preview real](Evidencias/e2e-flujo-22-inspeccion-2026-11-02.json).
- [Diagnóstico, IDs y fuentes](Evidencias/diagnostico-e2e-flujo-22-2026-11-02.json).
- [Versión exacta del arnés de la primera ejecución](Evidencias/flujo-primera-ejecucion-2026-11-02.cjs.txt), preservada antes de añadir el modo de inspección.

No se cambió código de aplicación, configuración de trámites ni registros históricos para esta prueba. El fixture fallido 0105 se conserva activo y con el vínculo DA en cero: **requiere una recuperación explícita antes de repetir un alta del mismo contexto**, no un reintento ciego. No se ejecutaron envíos, terminaciones ni reparaciones. La matriz de configuraciones sigue abierta y publicación/merge continúan detenidos.


## Referencia confirmada recibida después

El usuario suministró 2600466700106 como registro del módulo viejo. La comparación formal se documentó separadamente en [18-Comparacion-Confirmada-Legacy-0106-Vs-E2E-0105.md](18-Comparacion-Confirmada-Legacy-0106-Vs-E2E-0105.md). Se conservan la rectificación y capturas anteriores. La nueva evidencia distingue entradas diferentes y los cambios posteriores de estado/vínculo/Flag_Flow de 0105; no se atribuyen esos cambios al POST que devolvió HTTP 400.
