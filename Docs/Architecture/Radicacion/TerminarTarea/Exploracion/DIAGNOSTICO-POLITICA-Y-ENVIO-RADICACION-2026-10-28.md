# Diagnóstico de política y envío de tareas desde Radicación

Fecha: 2026-10-28.  
Última ampliación: 2026-10-30, decisión sobre el rechazo del marcador en la sección 15; se conservan los alcances de las secciones 13 y 14.  
Estado: exploración consolidada; no es implementación, diseño aprobado ni certificación de ausencia de regresiones.  
Alcance: consulta de modalidad y preparación/terminación de tareas desde Radicación Entrante.

La aprobación de la sección 13 corresponde únicamente a la decisión allí delimitada; no aprueba el resto de las alternativas de esta exploración ni acredita su implementación.

## 1. Resultado principal

El recorrido moderno mezcla la consulta de modalidad de Radicación con la preparación de una terminación ejecutable. Para ruta/flujo reutiliza consultas que exigen una tarea previamente seleccionada en Workflow. El envío inicial desde Radicación del legado admite una tarea asignada y abierta sin `FECHA_SELECCION` previa.

La consulta real de la tarea **1070**, alias **wf**, permitió identificar la condición concreta de su rechazo: `FECHA_SELECCION = NULL`. La tarea está activa y sus relaciones de ruta/actividad son válidas, pero `FindSelectedActiveAsync` devuelve cero filas por ese filtro.

Corregir únicamente el GET no completa la solución: preview de conectores y preparación del POST repiten el requisito. Además, el POST manual rechaza un marcador de Radicación distinto de cero y no construye el plan de actualización de Radicación `0 -> 2` en ese recorrido.

No se modificaron código de aplicación ni datos durante la investigación. Las comprobaciones de base de datos fueron `SELECT`; no se ejecutó una terminación real ni se corrieron suites de pruebas para certificar una corrección.

## 2. Requisito funcional aclarado durante la exploración

El usuario precisó que la consulta de política debe permitir al frontend conocer si corresponde:

- Envío por ruta.
- Envío por flujo.
- Envío automático a gestión, denominado también autogestión en la conversación.

Conocer la modalidad y estar habilitado para ejecutar el envío son decisiones diferentes. La clasificación no debe depender de haber completado una respuesta, de sus aprobaciones ni de emitir un token de ejecución. La preparación y la confirmación deben conservar sus propias validaciones de negocio y seguridad, diferenciadas por operación.

La matriz actual clasifica módulo 2 con `requiere_respuesta = 1` como `WorkflowManagedDestination`, y módulo 2 sin respuesta obligatoria como `WorkflowConnectorSelection`. Este último agrupa ruta y flujo; no los distingue explícitamente en la política y construye siempre la etiqueta «Enviar a flujo».

Módulo 3 utiliza `CloseRadication`, un cierre propio de Radicación. Su comportamiento existente debe preservarse; este diagnóstico no propone convertirlo a Workflow.

## 3. Trazabilidad documental

Este documento complementa, sin reescribir su historia, la [exploración original de Radicación Entrante](EXPLORACION-TERMINAR-TAREA-RADICACION-ENTRANTE.md).

| Implementación | Documentación | Relación con el diagnóstico |
|---|---|---|
| SCRUM-374 | [Política original](../../../../Radicacion/Terminar/Core/SCRUM-374-politica-terminacion-radicado/01-Resumen.md) y [contrato](../../../../Radicacion/Terminar/Core/SCRUM-374-politica-terminacion-radicado/05-Contratos-Api.md) | Endpoint, matriz de modos, bandera inicialmente apagada y errores públicos. |
| SCRUM-417 | [Gateway de política Workflow](../../../../Radicacion/Terminar/Core/SCRUM-417-gateway-politica-workflow/01-Resumen.md) | Autorización, tarea activa y vínculo tarea-Radicación. |
| SCRUM-418 | [Cambios técnicos](../../../../Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/03-Cambios-Tecnicos.md) y [evidencia/operación](../../../../Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/01-Evidencia-Y-Operacion.md) | Preview gestionado, respuesta como fuente del destino y terminación coordinada. |
| SCRUM-421 | [Lectura seleccionada compartida](../../../../Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/06-Lectura-Seleccionada-Compartida.md) | Consulta común que exige `FECHA_SELECCION IS NOT NULL` para selección manual. |

El [prompt backend 14](../../../Workflow/Terminar/Prompt/BackEnd/14-completar-enviar-a-gestion.md), en su sección «RESPUESTA OBLIGATORIA», ordena exigir respuesta y eliminar el comportamiento que permitía continuar sin una respuesta del usuario. Es un antecedente documental del acoplamiento observado; no prueba que esas reglas correspondan al envío inicial desde Radicación según la aclaración funcional actual.

Una implementación correctiva posterior debe tener su propio SCRUM y su propia carpeta técnica, enlazando estos antecedentes. No debe acumular sus cambios y evidencias en las carpetas de las implementaciones anteriores.

## 4. Recorrido implementado del GET

Ruta visible en frontend:

```http
GET /DocuArchiApi/api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

Ruta del controller: `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`.

```mermaid
flowchart TD
    A[Controller: bandera y claims] --> B[Servicio: radicado, pertenencia y estado]
    B --> C[Clasificar modalidad]
    C --> D[Gateway Workflow]
    D --> E{Modo gestionado}
    E -->|Sí| F[Tarea activa sin exigir selección]
    E -->|No: selección de conector| G[Tarea activa con selección obligatoria]
    G --> H{Exactamente una fila}
    H -->|No| I[WORKFLOW_TASK_NOT_ACTIVE]
    F --> J[Preparar destino, respuesta y token]
    J --> K[Comprobar contrato ejecutable]
```

| Componente | Comportamiento relevante |
|---|---|
| [RadicationCompletionPolicyController](../../../../../../DocuArchi.Api/Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs) | Revisa `RADICACION_TERMINATION_POLICY`, claims y delega al servicio. Convierte el código de error en HTTP mediante el catálogo. |
| [RadicationCompletionPolicyService](../../../../../../MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs) | Valida pertenencia y `estado = 0`, clasifica y llama al gateway. En modo gestionado exige destinatario, token y URI del comando antes de devolver éxito. |
| [RadicationCompletionPolicyRules](../../../../../../MiApp.Models/Models/Radicacion/Terminar/CloseRadicationModels.cs) | Resuelve la matriz por módulo y obligatoriedad de respuesta. |
| [WorkflowTerminationPolicyGateway](../../../../../../MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs) | Autoriza identidad, busca tarea, valida propietario y vínculo con Radicación; luego delega el destino gestionado o devuelve URI de transiciones. |
| [WorkflowSelectedTaskQuery](../../../../../../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowSelectedTaskQuery.cs) | Exige selección previa, tarea abierta y estado activo, además de joins de ruta, actividad e inicio de tarea. |

La validación `IdTareaWorkflow > 0` solo verifica la presencia de un ID. La comprobación de actividad y selección ocurre en las consultas posteriores.

## 5. Evidencia de la tarea 1070

Consulta realizada durante esta sesión contra la conexión configurada para `wf` en el backend local. `DbConnectionFactory` normaliza alias sin distinguir mayúsculas/minúsculas: `wf` y `WF` no son por sí mismos la causa del rechazo.

| Dato | Valor observado |
|---|---:|
| ID de tarea | 1070 |
| ID de estado Workflow | 2740 |
| Ruta / actividad | 9 / 91 |
| Usuario Workflow asignado | 137 |
| Flujo / actividad de flujo | 22 / 170 |
| Usuario específico de flujo | 0 |
| `ESTADO_TAREA` | 0 |
| `FECHA_INICIO` | 2026-10-21 15:11:45, valor leído de la base |
| `FECHA_FIN` | NULL |
| `FECHA_SELECCION` | NULL |
| `ESTADO_ACTIVIDA_MODULO_RAD` | 1 |
| Coincidencias de ruta, actividad/ruta e inicio de tarea/ruta | Una en cada relación |

Se reprodujeron mediante `SELECT` los predicados y joins de ambas búsquedas:

| Consulta reproducida | Filas |
|---|---:|
| `FindActiveAsync(1070, "wf")` | 1 |
| `FindSelectedActiveAsync(1070, "wf")` | 0 |

La diferencia que excluye la tarea es:

```sql
AND etw.FECHA_SELECCION IS NOT NULL
```

En Radicación se encontró el vínculo siguiente:

```text
idEstadoRadicado = 254
idTareaWorkflow = 1070
estado = 0
tipo documental = 298
util_tipo_modulo_envio = 2
requiere_respuesta = 0
```

Esto selecciona `WorkflowConnectorSelection` y, por tanto, `FindSelectedActiveAsync`. El contexto persistido consultado contiene flujo 22. La causa localizada de `task.unavailable` es el requisito de selección previa; no una respuesta incompleta ni un fallo de destino.

La autorización completa del usuario de la petición no fue reproducida: que exista asignación al usuario 137 no demuestra que quien llama tenga esa identidad. El resultado tampoco demuestra que todos los conectores o requisitos posteriores sean válidos.

### No confundir con el incidente inicial del estado 203

Los reportes iniciales correspondían al estado 203: primero `RADICACION_COMPLETION_POLICY_DISABLED` y después `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`, con RequestId `4000000e-0005-fc00-b63f-84710c7967bb` en el segundo caso.

La consulta posterior del estado 203 mostró `estado = 2` y tarea 951. Con bandera habilitada y acceso válido, el código revisado devuelve `RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE` para ese estado antes de preparar Workflow. No se reprodujo la petición histórica autenticada ni se encontró su traza en los logs locales revisados. No se debe atribuir al caso 203 la causa comprobada para la tarea 1070/estado 254.

Los datos son una fotografía de la sesión; pueden cambiar. No se conservó un artefacto SQL independiente ni una respuesta HTTP de reproducción. Este archivo registra los resultados relevantes, no una certificación E2E.

## 6. Qué hace el legado de Radicación

Repositorio leído: `D:/imagenesda/DocuachiNet/DocuArchiNet/`. Se revisaron el recorrido WebForms y el servicio de Radicación simplificada.

### Asignación, selección en sesión y fecha de selección

- `radicador/Class_ra_rad_estados_modulo_radicacion.vb`, `Asignar_radicado`, línea aproximada 1808: carga `Session("ID_TAREA_SELECCIONDA")` desde `stru_registro_estado.id_tarea_workflow`. No equivale a registrar `FECHA_SELECCION` en Workflow.
- `workflow/ClassWorkflow.vb`, `Registra_flujo_documento`, línea aproximada 5145: el INSERT inicial de `ESTADOS_TAREA_WORKFLOW` incluye usuario, actividad, inicio y contexto de flujo, pero no `FECHA_SELECCION`.
- `workflow/Class_estados_tarea_workflow.vb`, `Solicita_estado_prioridad`, línea aproximada 1087: al ejecutar busca tarea, usuario y actividad actuales con `FECHA_FIN IS NULL`; acepta que la selección sea nula.

### Terminación desde Radicación

`radicador/WebFormRadicacionEntrante.aspx.vb`, línea aproximada 1944, llama a `Terminar_Tarea_Workflow_Bacth` con `estado_actividad = 0`. El envío por ruta también utiliza ese valor.

En `workflow/ClassWorkflow.vb`:

1. Con `estado_actividad = 1`, solicita una fecha de selección existente.
2. Con `estado_actividad = 0`, usa la fecha de asignación, leída desde `FECHA_INICIO`; ver líneas aproximadas 3164-3187.
3. Al cerrar esa rama completa `fecha_Seleccion` con la fecha inicial y normaliza el marcador de Radicación; ver línea aproximada 3247.

Por tanto, el legado sí comprueba la tarea abierta del usuario/actividad para ejecutar, pero el envío inicial desde Radicación no depende de una selección previa registrada en la base.

### Enviar a pendiente y asignar desde pendiente

| Acción | Implementación observada |
|---|---|
| Enviar a pendiente | `Solicitar_enviar_radicado_a_estado_pendiente` delega en `Asignar_radicado`; cambia el radicado actual de `0` a `1` y limpia el contexto de pantalla/sesión. |
| Asignar desde pendiente | `Button_tool_asigna_radicados_pendientes_Click` llama a `Asignar_radicado`; activa el radicado con `1 -> 0` y carga su tarea en sesión. |
| Tarea inexistente | Para módulo 2, bajo la opción de creación, registra el Workflow y vincula su ID al radicado. |
| Tarea existente | La reutiliza; en estos recorridos no se encontró actualización de propietario o `FECHA_SELECCION`. |

Referencias: `radicador/Class_ra_rad_estados_modulo_radicacion.vb`, líneas aproximadas 1195, 1443, 1575, 1808 y 1956; `webservice/WebService_radicacion_Simplificada.asmx.vb`, `Service_actualiza_estado_registro_radicado_pendiente`, delega igualmente en el cambio de estado de Radicación.

No se debe equiparar pendiente de Radicación con pendiente de Workflow ni trasladar automáticamente sus cambios de estado.

## 7. Qué impide completar el POST moderno

| Punto | Evidencia y efecto |
|---|---|
| Preview | [ConsultarTransicionesDisponiblesService](../../../../../../MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs) usa `FindSelectedActiveAsync`. |
| Conectores | [TransitionConnectorResolver](../../../../../../MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs), línea aproximada 56, vuelve a exigir una tarea seleccionada. |
| Preparación manual | [WorkflowTerminationPreparationResolver](../../../../../../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs), línea aproximada 53, usa la misma lectura seleccionada. |
| Marcador de Radicación | Esa preparación rechaza `RadicacionActivityState != 0`, tanto para destino final como normal; líneas aproximadas 114 y 191. La tarea 1070 tiene valor 1. |
| Plan de Radicación | La rama manual devuelve una preparación sin actualización requerida de Radicación y sin transición DA. No basta retirar el rechazo del marcador: debe construirse el plan `0 -> 2`. |

El [motor de terminación](../../../../../../MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs) ya admite una preparación con `RequiresRadicacionUpdate = true` y `RadicacionTransition`; coordina cierre, estado sucesor, actualización DA, auditoría e idempotencia bajo la UoW.

El [store de cierre](../../../../../../MiApp.Repository/Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs), línea aproximada 177, ya admite selección nula:

```csharp
var selectedAt = task.SelectedAt ?? task.StartedAt;
if (!task.SelectedAt.HasValue)
{
    updateValues["FECHA_SELECCION"] = selectedAt;
    updateValues["Duracion_Inicio_Seleccion"] = 0;
}
```

La escritura ya tiene esa capacidad; los bloqueos están antes de alcanzarla y en la preparación incompleta del plan de Radicación.

## 8. Diferencia entre el alta moderna y la tarea investigada

[RegistroRadicadoTareaWorkflowRepository](../../../../../../MiApp.Repository/Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs), línea aproximada 159, registra actualmente `FECHA_SELECCION = fechaIni` y duración inicial cero.

[RegistrarRadicacionEntranteService](../../../../../../MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs) y el provisionamiento de [TomarRadicadoPendienteService](../../../../../../MiApp.Services/Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs) pasan actualmente marcador de Radicación cero al crear la tarea. La tarea 1070 tiene selección nula y marcador 1, por lo que no presenta esa misma preparación.

No se identificó de forma concluyente el escritor, versión o instancia que creó la tarea 1070. No debe afirmarse sin evidencia que la creó el legado o un despliegue antiguo.

En el flujo moderno de toma de pendientes, si ya existe un ID de tarea se reutiliza directamente; no se valida ni normaliza su selección en esa rama. El envío moderno a pendiente actualiza el estado de Radicación, no la asignación Workflow.

Estos hallazgos corrigen la interpretación inicial de que bastaba quitar un filtro del GET o que toda fecha nula era un defecto de datos.

## 9. Diagnóstico de errores y puntos de depuración

El código público no siempre identifica la condición original:

- [WorkflowManagedDestinationPolicyResolver](../../../../../../MiApp.Services/Service/Radicacion/Terminar/WorkflowManagedDestinationPolicyResolver.cs) transforma cualquier resolución gestionada no preparada en `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`.
- `WorkflowTerminationPolicyGateway` también convierte excepciones en ese código cuando el modo es gestionado.
- `RadicationCompletionPolicyService.ResolveWorkflowErrorCode` transforma un `RADICACION_COMPLETION_ACCESS_DENIED` del gateway en destino no disponible para ese modo. Por ello puede ocurrir un 503 antes de resolver el destinatario.
- El [catálogo de política](../../../../../../MiApp.Services/Service/Radicacion/Terminar/Errors/RadicationCompletionPolicyErrors.cs) asigna HTTP 503 al destino no disponible y HTTP 409 a `WORKFLOW_TASK_NOT_ACTIVE`.

Para depurar una nueva petición:

1. Detener en la primera instrucción de `GetPolicy` y comprobar el proceso/símbolos si no llega.
2. En `BuildWorkflowPolicyAsync`, inspeccionar `resolution.ErrorCode` inmediatamente después del gateway, antes del remapeo.
3. En `WorkflowTerminationPolicyGateway.Reject`, inspeccionar `stage` y `code`: `request.invalid`, `authorization.denied`, `task.unavailable`, `task.invalid`, `task.owner_denied` o `radicacion.mismatch`.
4. Si llegó al resolvedor gestionado, detener en `WorkflowManagedDestinationResolver.Failure` y observar `status` y su llamador. Si hay excepción, revisar el catch del gateway.

No alcanzar el resolvedor de destino no demuestra un error del debugger: puede existir un rechazo anterior, como ocurrió en la búsqueda de la tarea 1070.

## 10. Alcances y alternativas discutidas

| Alternativa | Evaluación al cierre de la conversación |
|---|---|
| Completar manualmente `FECHA_SELECCION` | No es una corrección integral: no resuelve el marcador ni el plan DA. No se ejecutó. |
| Cambiar solo el GET a `FindActiveAsync` | Insuficiente: preview, conectores y POST repiten el filtro. |
| Eliminar globalmente el requisito de selección | Riesgo de regresión para consumidores Workflow/Gestión de Respuesta; no recomendado. |
| Manejar asignación/selección desde enviar/tomar pendiente | Podría corregir parte de la preparación moderna, pero no es lo observado en el legado ni resuelve por sí solo el cierre DA. El usuario descartó esta alternativa. |
| Preparación específica de envío desde Radicación, con motor común | Recomendación arquitectónica de la exploración, todavía sin diseño aprobado ni implementación. |

La última recomendación consiste en identificar explícitamente la operación de Radicación por su registro, validar su vínculo y autorización en servidor, preparar conectores/destino con reglas propias del envío inicial y producir un plan completo para el motor transaccional existente. Una entrada HTTP propia es una opción de aislamiento propuesta; no existe un contrato nuevo aprobado ni se creó una ruta durante esta sesión.

No basta agregar un controller que delegue en los mismos resolvedores sin adaptar la preparación. Tampoco debe aceptarse una bandera libre del cliente para saltar controles. La lectura de tarea y las reglas compartidas de conectores deben separarse con cuidado, preservando la semántica de los consumidores existentes.

La clasificación y la ejecución deben tratarse como dos alcances: la primera es acotada; completar el recorrido de envío tiene complejidad media-alta por sus contratos, compatibilidad y coordinación transaccional. No requiere reescribir Workflow.

## 11. Condiciones para implementar y verificar sin introducir regresiones conocidas

Antes de implementar se debe inventariar el contrato y los consumidores reales desplegados. Actualmente el DTO de política incluye preview/token y el frontend puede depender de ellos; no deben retirarse silenciosamente. Elegir y documentar una transición compatible o un contrato versionado antes de cambiar la respuesta.

La solución debe conservar autenticación, propietario, vínculo único tarea-radicado, conector autorizado, control de concurrencia y detección de ambigüedad. Debe soportar tanto registros como la tarea 1070 como altas modernas, sin cambiar datos históricos únicamente para superar filtros.

El cierre Workflow y la transición de Radicación deben ocurrir en la misma transacción elegible, reutilizando el gate de topología. No encadenar dos POST ni confirmar escrituras independientes. Verificar la topología y capacidades del motor real: su elegibilidad transaccional no se comprobó durante esta exploración.

Matriz mínima de aceptación:

| Escenario | Resultado exigido |
|---|---|
| Clasificación de ruta, flujo y autogestión | Modalidad explícita; ninguna escritura ni dependencia de completitud de respuesta para clasificar. |
| Radicación con selección nula y marcador 1, autorizada | Recorrido completo válido y transición DA `0 -> 2`, con tratamiento de fecha dentro del cierre definido y probado. |
| Alta moderna con selección inicial y marcador 0 | Mismo resultado funcional, sin duplicar tarea ni transición. |
| Workflow que exige selección, sin seleccionar | Conserva el rechazo existente. |
| Propietario incorrecto, tarea duplicada o vínculo inconsistente | Rechazo sin escrituras. |
| Token obsoleto o dos confirmaciones concurrentes | Una sola transición efectiva; conflicto controlado para la intención incompatible. |
| Reintento de una intención confirmada | Replay sin nuevas sucesoras, auditorías ni efectos duplicados. |
| Fallo al actualizar Radicación | Rollback de Workflow y demás escrituras de la transición. |
| Terminación manual/gestionada y destino final existentes | Conservan contratos y comportamiento, incluidos eventos y notificaciones aplicables. |
| Módulo 3 | Conserva `CloseRadication` sin ejecutar Workflow. |

Las suites existentes de política, preview, conectores, preparación, `CompleteWorkflowTaskService`, transición/UoW e idempotencia son base de regresión, no evidencia de que el caso completo de Radicación ya funcione. Las pruebas del cambio deben observar HTTP serializado, SQL real del motor afectado y el estado final de ambas áreas. No basta una compilación o mocks de un resolvedor que ya devuelve éxito.

## 12. Aplicabilidad / contrato de errores

Tipo: documentación. Este archivo registra una exploración y no modifica un contrato HTTP ni su manejo runtime de errores.

Una implementación posterior que cree APIs o cambie el contrato/manejo de errores existente debe aplicar [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): conservar código público, mensaje funcional y causa técnica sanitizada; correlacionar respuesta y logs; comprobar compatibilidad y diagnóstico en Production; ejecutar pruebas HTTP y registrar la evidencia por requisito en `architecture-review.json.apiErrorReview` del nuevo SCRUM.

Los traspasos a repos hermanos deben incluir esa norma y las rutas de evidencia, porque el AGENTS del coordinador no se hereda en ellos. Esta exploración no declara cumplimiento runtime ni autoriza una migración general de APIs.

## 13. Decisión aprobada: etiqueta de ruta/flujo con un modo único

Fecha de aprobación: 2026-10-29. Aprobación expresa del usuario durante la exploración. Estado: decisión funcional aprobada, pendiente de consolidar en el prompt e implementar; no constituye aprobación del diseño completo de envío.

### 13.1. Comportamiento acordado

Conservar `WorkflowConnectorSelection` como modo común de selección manual. El backend debe determinar el origen real a partir del contexto persistido y validado de la tarea y devolver la etiqueta correspondiente en `Action.Label`:

| Contexto validado | Modo conservado | Action.Label requerido |
|---|---|---|
| Tarea que opera por ruta | `WorkflowConnectorSelection` | Enviar por ruta |
| Tarea que opera por flujo | `WorkflowConnectorSelection` | Enviar a flujo |

La etiqueta fija «Enviar a flujo» del constructor actual debe sustituirse por esa decisión del servidor. El modo gestionado conserva `WorkflowManagedDestination` y la etiqueta «Enviar a gestión»; no se modifica su preparación de destinatario/token por esta decisión.

Para resolver el texto del botón no se requiere otro modo ni un nuevo campo público de origen. Un campo estructurado adicional solo se justificaría si un consumidor necesitara otra decisión concreta; no forma parte del alcance aprobado aquí.

### 13.2. Responsabilidad de cada API

| Etapa | Responsabilidad conservada |
|---|---|
| GET de política de Radicación | Validar acceso/contexto y determinar la etiqueta con el origen real. Conservar tarea y referencia de consulta de transiciones del contrato existente. No resolver toda la lista de conectores para decidir el texto. |
| GET de transiciones Workflow | Entregar conectores, requisitos, versión y `ConnectorSource` de cada alternativa autorizada. Mantener la ruta canónica actual por tarea. |
| POST de terminación Workflow | Recibir la selección y versión, volver a autorizar/revalidar y preparar/ejecutar la transición. La actividad y los campos de flujo del estado sucesor pertenecen a esta etapa. |

React ya presenta `action.label` y utiliza el mismo recorrido para ambas variantes manuales. La política del servidor debe entregar el texto correcto; React no debe deducir el origen a partir de campos internos ni esperar a descargar conectores para decidir el primer botón.

### 13.3. Límites y verificación futura

- Reutilizar la resolución canónica del origen y comprobar su coherencia con la tarea y la configuración persistida. No inferir «ruta» por ausencia accidental de datos o ante una configuración contradictoria.
- Mantener autorización, propietario, vínculo único tarea-radicado y guardias de contexto. La aprobación de la etiqueta no autoriza eliminar globalmente la selección previa de consumidores Workflow.
- No modificar las firmas HTTP, la validación de URI canónica en React ni el payload manual del POST para resolver este cambio de etiqueta.
- Probar al menos una tarea de ruta y una de flujo: mismo modo, etiqueta distinta y consulta posterior de transiciones consistente con el origen mostrado.
- Verificar que el cambio de etiqueta no consulta conectores ni ejecuta escrituras, y que gestión/CloseRadication conservan sus etiquetas y comportamientos.
- Mantener separado el trabajo de identidad inicial, vínculo de tarea ausente, parsing JSON de React y diagnóstico de errores. Esta decisión no resuelve por sí sola esos hallazgos.

Al consolidar el prompt, enlazar esta decisión y el [análisis del contrato de errores, sección 9](ANALISIS-CONTRATO-ERRORES-POLITICA-TERMINACION-RADICACION.md#9-compatibilidad-y-relación-con-react). La implementación y sus evidencias tendrán su propio SCRUM y carpeta técnica; esta ampliación es exclusivamente documental.

## 14. Alcance actualizado: conservar la selección moderna y preparar pendientes históricos

Fecha: 2026-10-30. El usuario eligió conservar `FECHA_SELECCION` en el alta moderna para reducir el impacto sobre Terminar Tarea y solicitó preparar un prompt para la actualización de pendientes. Esta sección distingue esa decisión del diseño propuesto de normalización; no acredita implementación, reparación histórica ni aprobación técnica integral.

### 14.1. Lecturas verificadas y significado de los campos

El alta moderna guarda inicio y selección con el mismo valor. La lectura compartida `WorkflowSelectedTaskQuery` exige selección no nula, fecha final nula y estado de tarea cero. Política manual, transiciones, conectores y preparación del POST utilizan esa lectura; el modo gestionado dispone de lectura activa sin exigir selección. El bloqueo y cierre transaccional admiten selección nula y pueden completarla desde el inicio, pero esa capacidad no elimina los rechazos previos del recorrido manual.

Por tanto, se conserva la fecha inicial moderna. La alternativa anterior de retirar la selección al radicar requeriría otro alcance transversal y no se incorpora al nuevo prompt. Tampoco se elimina el filtro compartido de tarea seleccionada.

No confundir `FECHA_INICIO`, que no se modifica, con `FECHA_SELECCION`, que es el dato ausente en algunas tareas históricas. Selección no nula no basta para autorizar: se mantienen propietario, vínculo, unicidad y configuración.

### 14.2. Compatibilidad con Workflow y Gestión de Respuesta

El listado normal Workflow legado filtra `estados_tarea_workflow.ESTADO_ACTIVIDA_MODULO_RAD = 0` y, en la rama de asignación personal, no exige selección nula. Su excepción de actividad ENLASE omite el filtro dinámico `estado_modulo_radicado = 0`.

La bandeja actual de Gestión de Respuesta, implementada en `WorkflowInboxQueryBuilder`, exige propietario y actividad del usuario, `ESTADO_TAREA = 0`, `FECHA_FIN IS NULL`, `FECHA_SELECCION IS NULL`, marcador del estado `ESTADO_ACTIVIDA_MODULO_RAD = 0` y campo dinámico `estado_modulo_radicado = 1`. No aplica la excepción ENLASE de la bandeja Workflow. El repositorio y servicio de contexto documental vuelven a exigir selección nula y las condiciones del modo GESTION_RESPUESTA.

Al enviar se cierra el estado anterior y se inserta otro id_Estado con el mismo IdTareaWorkflow. El insert sucesor revisado omite selección y la base consultada tiene default NULL. La fecha del estado cerrado no afecta a la elegibilidad del nuevo estado. La normalización debe limitarse al id_Estado inicial exacto y nunca alcanzar a sus sucesores.

El posible reconocimiento del estado inicial como seleccionado por el Workflow enlace queda como riesgo de convivencia; el usuario no observó el cruce en sus pruebas actuales. No se documenta como fallo reproducido ni se cambian preventivamente los filtros de las bandejas.

### 14.3. Qué hace tomar pendiente y qué se propone

En `TomarRadicadoPendienteService`, una tarea persistida positiva se reutiliza directamente sin llamar al provisionador. El provisionador también retorna de inmediato si ya hay ID. La toma actual cambia estado de Radicación 1 -> 0 y no completa fechas de una tarea existente. La recuperación de una tarea ausente sí usa el alta moderna con selección inicial.

Se preparó [BE-13: normalizar selección al tomar pendiente](../../Core/PROMPT-13-BE-NORMALIZAR-SELECCION-WORKFLOW-AL-TOMAR-PENDIENTE.md), limitado al endpoint existente. Propuesta: después de validar que el estado abierto es inequívocamente el inicial de ese radicado y pertenece al actor, completar selección nula desde su inicio existente; conservar selección registrada y auditar la normalización como compatibilidad, no como interacción histórica demostrada. Activación y nueva normalización requieren coordinación transaccional elegible y control de concurrencia.

Módulo 3 conserva su recorrido sin Workflow. No se alteran alta moderna, propietario, actividad, contexto de flujo, marcadores, filtros o contratos de Terminar Tarea para salvar la normalización.

Las históricas ya activas no pasan por tomar pendiente: el endpoint conserva su rechazo. Necesitan una preparación controlada separada, todavía sin contrato aprobado; no se ordena reencolarlas, repararlas manualmente ni crear una API adicional. La tarea 1070 no quedará reparada por este prompt mientras esté activa.

Completar selección no resuelve el rechazo manual por marcador distinto de cero ni construye el plan de cierre Radicación 0 -> 2. Ese trabajo y la corrección de propietario BE-12 permanecen diferenciados. El nuevo prompt exige evidencia propia por SCRUM y ERR-01..08; su revisión textual no certifica comportamiento runtime.

El usuario exigió E2E reales para BE-13: login real, API completa y persistencia real aislada, verificando filas, rollback, concurrencia y compatibilidad documental. Los escenarios obligatorios deben ejecutarse y aprobarse antes de validar la implementación. Una precondición ausente o un skip deja la validación pendiente; una justificación no reemplaza las pruebas ni permite declarar completo el SCRUM. Esta ampliación documental no ejecuta esos E2E.

BE-13 también exige implementar efectivamente ERR-01..08 en todo el manejo de errores del endpoint tomar, incluidos claims, rechazos existentes y nuevos, recuperación y persistencia. Se reutilizan TomarRadicadoPendienteErrors, DatabaseOperationDiagnostics y la factoría HTTP; ampliar los descriptores y la proyección segura para preservar el motivo disponible, sin migrar otras APIs. Los E2E Production deben observar diagnóstico, sanitización, correlación y compatibilidad; una exigencia escrita no acredita cumplimiento runtime.

## 15. Decisión funcional: retirar el rechazo automático por marcador de Radicación

Fecha: 2026-10-30. El usuario indicó que debe quitarse la validación por marcador. Decisión para la corrección del envío; no se modificó código de aplicación.

Retirar el rechazo `if (task.RadicacionActivityState != 0) return Unavailable();` de las ramas manuales normal y final. Un marcador 1 no hace inválida por sí sola una tarea inicial que se está enviando desde Radicación. El cierre existente ya deja en cero el marcador del estado cerrado; no se debe adelantar esa escritura para superar la preparación.

Mantener selección, autorización, propietario efectivo, versión, vínculo y unicidad, además de conectores, destinos y requisitos aplicables. Preparar en servidor el contexto persistido de Radicación y su transición 0 -> 2 cuando corresponda; no inferir estados DA únicamente del marcador ni aceptar una bandera libre del cliente para omitir controles. Un vínculo inconsistente o una autorización inválida sigue siendo causa de rechazo, con diagnóstico específico.

La corrección debe coordinar cierre Workflow, estado siguiente/final correspondiente y actualización DA en la transacción elegible existente. Las tareas Workflow sin operación de Radicación conservan su recorrido sin actualización DA. Demostrar mediante E2E reales los casos normal/final con marcador 1, regresión con marcador 0, rechazos de seguridad y rollback ante fallo DA; no acreditar el envío por borrar dos líneas o porque el POST devuelve éxito.

Esta decisión no amplía BE-13: aquel prompt sigue limitado a tomar pendiente y normalizar selección. Se preparó el [Prompt 18 de terminación manual](../../../Workflow/Terminar/Prompt/BackEnd/18-corregir-envio-inicial-radicacion-terminacion-manual.md), que incorpora el retiro de ambos rechazos y conecta el envío inicial autorizado con el plan DA existente. No reimplementa el motor ni aplica DA 0 -> 2 a las terminaciones ordinarias/posteriores; exige E2E reales y ERR-01..08. Implementación y evidencia tendrán su propio SCRUM.
