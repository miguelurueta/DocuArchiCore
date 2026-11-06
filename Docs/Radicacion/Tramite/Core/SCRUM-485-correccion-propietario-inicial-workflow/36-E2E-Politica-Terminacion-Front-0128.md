# SCRUM-485 — E2E de política sobre el radicado del frontend 2600496700128

Fecha: 2026-11-05. Alcance autorizado: consultar la política del radicado existente y comprobar el resultado; no ejecutar terminación, moverlo a pendiente, reasignarlo ni crear otro radicado. No implementa correcciones en aplicación.

## Resultado observado

La API respondió HTTP200 y una política WorkflowConnectorSelection coherente con la configuración persistida del trámite298. El parser actual de React rechazó ese mismo objeto HTTP. Son dos resultados separados: la consulta backend pasó las comprobaciones del caso y el consumidor mantiene una incompatibilidad de nombres de propiedades.

| Dato | Valor comprobado |
|---|---|
| Radicado | 2600496700128 |
| Trámite | 298 — FACTURA CONTRATACION SERVICIO |
| Estado Radicación | 300, asignado0 |
| Plantilla / radicador / actor Gestión | 67 /27 /141 |
| Tarea / estado Workflow abierto | 1114 /2796 |
| Propietario Workflow / actividad / ruta | 137 /91 /9 |
| Flujo / nodo inicial | 22 /170 |
| Selección / marcador Radicación | Selección presente /1 |
| Configuración de terminación | util_tipo_modulo_envio2, requiere_respuesta0 |
| HTTP autenticado / sin token | 200 /401 |
| Mode / PolicyVersion | WorkflowConnectorSelection /1.0 |
| Acción | select-workflow-transition, «Enviar a flujo», sin confirmación |
| Workflow.TaskId / TokenVersion | "1114" /2796 |
| Workflow.TransitionsPreviewUri | /api/workflow/tareas/1114/transiciones |
| NextAction / destino gestionado | Nulo /ausente, coherente con este modo |
| Duración de la consulta autenticada | 81ms en esta ejecución |
| Correlación HTTP/log | Observada con el mismo RequestId |

La ruta correcta para este registro fue `GET /api/radicacion/estados/300/politica-terminacion`. El199 mencionado como ejemplo no fue consultado ni atribuido a este radicado.

La regla implementada en `../MiApp.Models/Models/Radicacion/Terminar/CloseRadicationModels.cs`, `RadicationCompletionPolicyRules.Evaluate`, elige con módulo2 y respuesta0 selección de conectores; módulo2 y respuesta1 elige gestión; módulo3 elige cierre. Además exige correspondencia de plantilla y trámite; el servicio exige propietario/estado y el gateway valida la tarea. Interna/Externa y Nuevo/Anexo/Relacionado no son las entradas de esta decisión. El valor documental2 observado en0128, objeto de RQ-28, permanece sin reparar y no impidió este GET.

## Hallazgo comprobado en React

Rutas relativas a `D:/imagenesda/React/DocuArchiCore.react`:

- `src/modules/radicacion/terminarTarea/services/radicationCompletionPolicy.service.ts`, `loadRadicationCompletionPolicy`, entrega `response.data` directamente al parser después de HTTP200.
- `src/modules/radicacion/terminarTarea/types/radicationCompletionPolicy.parser.ts`, `parseRadicationCompletionPolicy`, exige `meta.status`, `meta.responseVersion` y `meta.requestId`; después consulta `data.mode`, `data.action` y `data.workflow`.
- La respuesta real tiene `meta.Status`, `meta.ResponseVersion`, `meta.RequestId`, `data.Mode`, `data.Action` y `data.Workflow`. La envoltura `success/message/data/errors/meta` conserva minúsculas; no todo el JSON es PascalCase.

Se compiló el parser existente en memoria con esbuild y se invocó con el objeto de la respuesta real, sin modificar sus fuentes. Lanzó `RadicationCompletionPolicyContractError`. La primera condición ya falla porque `meta.status` es indefinido; modificar solo esa propiedad dejaría otras diferencias de casing sin resolver. No se ejecutó un navegador ni se atribuye un mensaje visual observado por el usuario.

La corrección ya está descrita en [FE-RT-02 — contrato JSON de política](../../../../Architecture/Radicacion/TerminarTarea/Exploracion/PromptFront/02-corregir-contrato-json-politica-terminacion-react.md). Esta prueba aporta evidencia nueva sobre el caso0128, no declara implementado aquel prompt ni autoriza sustituir el contrato global de serialización. Es un hallazgo distinto de [RQ-28 — modalidad documental](35-Politica-Nuevo-Anexo-Relacionado.md).

## Ejecución y procedencia

Se inspeccionó la E2E existente `Tools/e2e-agent/test/scrum417RadicationWorkflowPolicy.live.e2e.test.js`. Aunque comprueba un GET read-only, su preparación puede clonar registros y su limpieza eliminarlos. No se ejecutó ese ciclo sobre el registro del usuario. Se preparó `Tools/e2e-agent/run-radicacion-policy-existing.cjs`, reutilizando autenticación/cliente HTTP y lectura de base existentes, más las aserciones de401, modo, tarea, URI y snapshot de SCRUM-417, sobre el registro existente.

Comandos realmente ejecutados desde el coordinador:

```text
node --check Tools/e2e-agent/run-radicacion-policy-existing.cjs
node Tools/e2e-agent/run-radicacion-policy-existing.cjs --preflight --current-test-db --radicado 2600496700128
node Tools/e2e-agent/run-radicacion-policy-existing.cjs --live --current-test-db --radicado 2600496700128
```

Host completo Kestrel/Production, login real de Gestión141 y las bases DA/WF de prueba actuales. Se ejecutaron los binarios existentes; sus hashes están en la evidencia y coincidieron con las salidas de los repositorios hermanos. Esa igualdad por sí sola no demuestra correspondencia exacta del código fuente con el binario compilado. No se modificaron fuentes productivas ni configuración persistida.

Overrides exclusivos del proceso efímero: `FeatureFlags__RADICACION_TERMINATION_POLICY=true` porque el archivo base Production la deshabilita y Development la habilita; `Logging__EventLog__LogLevel__Default=None` para excluir el proveedor Windows que impedía atender correctamente el primer intento. Se conservó Console para observar gateway/controller y correlación. Los secretos DA/WF/JWT permanecieron en memoria y no se incluyen en evidencia. Los trabajadores documentales se deshabilitaron en el proceso de prueba mediante el lanzador existente. El arnés cerró únicamente su proceso propio.

El intento inicial sin exclusión de EventLog no alcanzó la llamada autorizada de política y terminó con `SCRUM485_API_NOT_READY`; se conserva [su evidencia](Evidencias/politica-terminacion-2600496700128-intento-arranque.json). No se presenta como un fallo funcional de esta política.

## Integridad y límites

Diez comprobaciones backend pasaron:401 sin token,200 autenticado, success, modo, RequestId, tarea, versión del estado abierto, URI de preview y snapshots DA/WF sin cambios. Se compararon todas las columnas de los registros objetivo de estas seis tablas, conservando solo hashes en la evidencia pública:

- DA: RAD_GESTION, ra_rad_estados_modulo_radicacion, ra_registro_general_radicacion y ra_respuesta_radicado.
- WF: INICIO_TAREAS_WORKFLOW y ESTADOS_TAREA_WORKFLOW.

El radicado permaneció asignado0 y con la misma tarea/estado Workflow. No se ejecutaron preview de transiciones, resolución de conectores, envío ni terminación. La integridad observada se limita a los registros/tablas indicados; no certifica todas las tablas de las bases ni ausencia de auditoría propia del login.

La prueba confirma este trámite y estado. No certifica el botón del navegador, las segundas APIs de ejecución, otros trámites, contratos de error no ejercitados ni ERR-01..08 completos. No reabre ni cierra las tareas de implementación de RQ-28 por haber pasado un GET. La evidencia funcional del consumidor es una reproducción directa de parser con respuesta real, separada de la E2E HTTP/backend.

## Matriz para continuar una a una

| Escenario | Referencia técnica existente | Estado de esta exploración |
|---|---|---|
| Selección de conectores, flujo22, trámite298 | SCRUM-417 /caso0128 | GET200 comprobado; parser React rechaza |
| Selección de conectores, solo ruta | SCRUM-417 y fixture propio asignado del trámite a contrastar | Pendiente; no reutilizar un registro ya terminado como si estuviera asignado |
| Gestión con respuesta | SCRUM-418 y configuración real del trámite | Pendiente |
| Solo soporte documental sin Workflow | SCRUM-422 /cierre y trámite de soporte a contrastar | Pendiente; el arnés actual de0128 exige tarea positiva y debe adaptarse o reutilizar el caso específico antes de ejecutarlo |
| Continuidad desde módulo Workflow | Configuración util_tipo_modulo_envio1 | Revisar elegibilidad: no asumir que debe pasar por el workbench/estado asignado de Radicación |

No crear registros ni mover otros activos para completar esa matriz sin la aprobación correspondiente del usuario. Para cada siguiente caso, contrastar configuración actual, propietario/estado y comportamiento real de la API; un409 por registro ya enviado no demuestra una modalidad incorrecta.

Resultado sanitizado: [E2E real0128](Evidencias/politica-terminacion-2600496700128-e2e-real.json). Estado técnico: `passed_api_rejected_by_react_parser`.
