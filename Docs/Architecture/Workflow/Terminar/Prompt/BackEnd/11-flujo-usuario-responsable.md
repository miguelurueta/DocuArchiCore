# Prompt 11 — Flujo de trabajo con Usuario Responsable/Radicador

## CONTEXTO

SCRUM-378 validó la terminación normal de Workflow para Ruta, Flujo ordinario,
idempotencia, outbox y rechazo de payloads inseguros. Durante la prueba viva se
identificó una brecha funcional deliberadamente bloqueada: una tarea en flujo de
trabajo cuyo conector destino es `USUARIORESPONSABLE`. El mismo bloqueo aplica al
caso hermano `USUARIORESPONSABLERADICADOR`, reconocido por el backend como
`FilingResponsibleUser`, pero rechazado actualmente cuando `FlowId > 0`.

Evidencia real disponible:

```text
issue: SCRUM-378
usuario: melbaa
workflowUserId: 63
taskId: 677
tokenVersion: 2530
ruta: 9
actividad origen: 92
conector flujo: 254
actividad destino: 130
tipo destino: USUARIORESPONSABLE
ID_FLUJO_TRABAJO: 20
ID_ACTIVIDAD_FLUJO_TRABAJO origen: 39
ID_ACTIVIDAD_FLUJO_TRABAJO destino: 177
resultado actual: HTTP 409 WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE
estado: cero mutacion, sin idempotencia, sin outbox
```

El bloqueo actual ocurre en `WorkflowTerminationPreparationResolver`: cuando el
destino es gestionado (`USUARIORESPONSABLE` o `USUARIORESPONSABLERADICADOR`) y la
tarea tiene `FlowId > 0`, retorna `ManagedDestinationUnavailable` antes de
resolver el responsable.

Este prompt implementa ese caso como un corte funcional separado de SCRUM-378.
No debe diluirse dentro de eventos configurables ni tratarse como balanceo,
reasignación o finalización.

## ROL ESPERADO

Actúa como arquitecto backend senior .NET 10, especialista en Workflow, MySQL,
consistencia transaccional e interoperabilidad WF/DA. Revisa el código real, las
pruebas existentes y el comportamiento legacy antes de modificar producción. No
copies código legacy ni introduzcas SQL concatenado, WebForms, `Session`,
`HttpContext.Current`, `DataTable`, `dynamic` ni reglas duras por tarea o ruta.

## OBJETIVO

Implementar la terminación de una tarea de **Flujo de trabajo** cuyo destino sea
`USUARIORESPONSABLE` o `USUARIORESPONSABLERADICADOR`, resolviendo el usuario
responsable desde persistencia confiable de Radicación/Workflow, cerrando el
estado activo y creando un nuevo estado sucesor dentro de la misma
`Inicio_Tareas_Workflow_id_Tarea`.

El flujo debe conservar el contexto de flujo:

```text
ID_FLUJO_TRABAJO
ID_ACTIVIDAD_FLUJO_TRABAJO destino
ID_USUARIO_WORKFLOW_FLUJO_TRABAJO responsable
ESTADO_RECUPERACION_FLUJO_TRABAJO
ESTADO_ACTIVIDA_MODULO_RAD
```

El cliente sólo envía `idTarea`, `idConector`, `tokenVersion` e
`Idempotency-Key`. El backend recalcula usuario, ruta, actividad, flujo, conector,
destino, responsable, grupo y permisos.

## ALCANCE FUNCIONAL

Implementar sólo la variante:

```text
task.FlowId > 0
connector.Source == Flujo
destination activity type == USUARIORESPONSABLE | USUARIORESPONSABLERADICADOR
transition kind == Normal
```

El flujo esperado es:

```text
claims + idTarea + idConector + tokenVersion + idempotencyKey
  -> resolver tarea activa seleccionada
  -> validar usuario efectivo de flujo
  -> resolver conector desde wf_registro_conectores_actividades_envio_flujo_trabajo
  -> detectar destino USUARIORESPONSABLE
  -> resolver responsable desde DA/WF con datos confiables
  -> validar usuario workflow responsable activo
  -> validar actividad/grupo destino coherente con flujo
  -> ejecutar BeforeTransition si aplica
  -> BEGIN
       reservar idempotencia
       cerrar estado activo
       insertar estado sucesor con contexto de flujo destino
       registrar auditoria
       insertar outbox si hay eventos aprobados
       completar idempotencia
     COMMIT
  -> replay idempotente devuelve resultado canonico
```

Fuera de alcance:

- Balanceo (`estado_valida_balanceo = 1`).
- Reasignación administrativa.
- Finalización sin sucesor.
- Cierre directo de Radicación.
- Eventos nuevos distintos a los ya soportados por SCRUM-378.

## RUTAS CANONICAS DEL MULTI-REPO

Ubicar responsabilidades en las capas existentes:

- Controller: `DocuArchi.Api/Controllers/Workflow/Terminar/`.
- DTOs HTTP: `MiApp.DTOs/DTOs/Workflow/Terminar/`.
- Modelos: `MiApp.Models/Models/Workflow/Terminar/`.
- Servicios: `MiApp.Services/Service/Workflow/Terminar/`.
- Repositorios: `MiApp.Repository/Repositorio/Workflow/Terminar/`.
- DI: `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`.
- Pruebas: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`.
- E2E viva: `Tools/e2e-agent/`.

No crear módulos paralelos ni rutas nuevas si el caso pertenece al módulo
`Workflow/Terminar`.

## RESTRICCIONES CRITICAS

- Usar .NET 10, `async/await` y `CancellationToken`.
- No aceptar desde cliente alias, usuario responsable, actividad destino, grupo,
  ruta, flujo, SQL ni decisión de consistencia.
- No resolver acceso sólo con `Id_Usuario` cuando la tarea de flujo usa
  `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO`; definir explícitamente el usuario efectivo
  y probarlo.
- No inventar responsable si DA no contiene una única relación confiable.
- No iniciar transacción ni reservar idempotencia si el responsable o el destino
  de flujo no están listos.
- Toda consulta debe ser parametrizada. Los nombres dinámicos de tablas DA sólo
  pueden venir de configuración persistida y validada mediante allowlist de
  identificadores.
- Mantener errores sanitizados, `requestId`, `AppResponses<T>` y códigos estables.
- Cero mutación ante rechazo funcional, configuración ambigua, usuario inactivo,
  token obsoleto, conector no disponible o regla no soportada.

## DECISIONES DE DISENO A IMPLEMENTAR

### Usuario efectivo de una tarea de flujo

Para una tarea con `ID_FLUJO_TRABAJO > 0`, el usuario autorizado puede provenir
del contexto de flujo:

```text
ID_USUARIO_WORKFLOW_FLUJO_TRABAJO > 0
```

La comparación de acceso no debe depender exclusivamente de `Id_Usuario` cuando
el flujo persistió el usuario en la columna de flujo. Definir una función o modelo
equivalente a `EffectiveWorkflowUserId` con precedencia documentada y pruebas:

```text
si FlowId > 0 y FlowWorkflowUserId > 0 -> FlowWorkflowUserId
si no -> WorkflowUserId/Id_Usuario
```

Si ambos existen y son contradictorios, rechazar con error controlado y cero
mutación hasta que una decisión funcional apruebe precedencia distinta.

### Resolución del responsable

Para `USUARIORESPONSABLE` y `USUARIORESPONSABLERADICADOR`, resolver el
responsable desde DA/WF de forma análoga a `WorkflowVirtualDestinationRepository`,
pero compatible con flujo.

Caso `USUARIORESPONSABLE`:

```text
ruta workflow
  -> configuracion_listado_ruta.campo_radicado
  -> DAT_ADIC_TAR{ruta}.INICIO_TAREAS_WORKFLOW_ID_TAREA
  -> radicado
  -> ra_registro_general_radicacion
  -> plantilla DA real
  -> Destinatario_Externo_id_Dest_Ext (nombre físico legacy; responsable interno)
  -> remit_dest_interno.Relacion_Workflow
  -> usuario_workflow activo
```

Caso `USUARIORESPONSABLERADICADOR`:

```text
ruta workflow
  -> configuracion_listado_ruta.campo_radicado
  -> DAT_ADIC_TAR{ruta}.INICIO_TAREAS_WORKFLOW_ID_TAREA
  -> radicado
  -> ra_registro_general_radicacion
  -> plantilla DA real
  -> Usuario_Radicador_id_usuario
  -> usuario_radicador.Relacion_Gestion
  -> remit_dest_interno.Relacion_Workflow
  -> usuario_workflow activo
```

El resultado debe entregar:

```text
WorkflowUserId responsable
WorkflowGroupId si aplica
ActivityId destino real
FlowActivityId destino
```

Para flujo, `ActivityId destino` viene del conector de flujo
`ID_ACTIVIDAD_DESTINO`, y `FlowActivityId destino` viene de
`IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO`. No sustituir esa actividad por el grupo del
responsable sin una regla explícita y probada.

### Estado sucesor

El estado sucesor debe insertarse en `estados_tarea_workflow`, no en
`inicio_tareas_workflow`, conservando la identidad legacy de la tarea:

```text
Inicio_Tareas_Workflow_id_Tarea = misma tarea
Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta = misma ruta
Id_Actividad = actividad destino del conector
Id_Usuario = usuario workflow responsable cuando el modelo efectivo lo requiera
ID_FLUJO_TRABAJO = mismo FlowId
ID_ACTIVIDAD_FLUJO_TRABAJO = destinationFlowActivityId
ID_USUARIO_WORKFLOW_FLUJO_TRABAJO = workflow user responsable
Fecha_Inicio = Fecha_Fin del estado cerrado
Fecha_Seleccion = null o valor aprobado por regla existente
Fecha_Fin = null
Estado_Tarea = 0
```

No cerrar el estado activo ni insertar sucesor si el responsable, el conector o la
actividad de flujo destino son ambiguos.

## CONTRATO HTTP Y ERRORES

Usar el endpoint existente:

```text
POST /api/workflow/tareas/{idTarea}/terminaciones
```

El request conserva el contrato de SCRUM-378:

```json
{
  "tokenVersion": 2530,
  "idConector": 254
}
```

Header obligatorio:

```text
Idempotency-Key: <clave estable>
```

Códigos esperados:

- `200 completed`: transición confirmada.
- `200 replayed`: misma idempotency key y mismo payload.
- `400 WORKFLOW_REQUEST_INVALID`: request inválido.
- `403 WORKFLOW_TASK_ACCESS_DENIED`: usuario no autorizado tras resolver usuario efectivo.
- `404 WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE`: tarea inactiva o token no corresponde.
- `409 WORKFLOW_CONNECTOR_NOT_AVAILABLE`: conector no corresponde a la tarea activa.
- `409 WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`: responsable/responsable radicador no resoluble, ambiguo o inactivo.
- `409 WORKFLOW_TASK_CONCURRENCY_CONFLICT`: token/estado cambió durante la operación.
- `422 WORKFLOW_RULE_VALIDATION_FAILED`: regla funcional no satisfecha.
- `500 WORKFLOW_TRANSACTION_UNEXPECTED_ERROR`: fallo inesperado sanitizado con rollback.

No exponer SQL, rutas internas, connection strings, stack trace, passwords ni datos
documentales.

## PRUEBAS OBLIGATORIAS

Agregar o actualizar pruebas unitarias y focales:

1. `FlowId > 0` usa `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO` como usuario efectivo.
2. `Id_Usuario` nulo y `FlowWorkflowUserId` igual al usuario autenticado permite preparar.
3. `Id_Usuario` distinto y `FlowWorkflowUserId` distinto rechaza con `AccessDenied`.
4. Conector de flujo a `USUARIORESPONSABLE` resuelve responsable único y prepara sucesor.
5. Conector de flujo a `USUARIORESPONSABLERADICADOR` resuelve usuario radicador,
   relación gestión, workflow user y prepara sucesor.
6. Responsable o responsable radicador ausente, ambiguo o inactivo devuelve
   `ManagedDestinationUnavailable`.
7. Actividad/flow activity destino ausente o ambigua devuelve error controlado.
8. Transición exitosa cierra exactamente una fila e inserta exactamente una sucesora.
9. Sucesora conserva `ID_FLUJO_TRABAJO` y avanza a `ID_ACTIVIDAD_FLUJO_TRABAJO` destino.
10. Idempotencia replay no duplica cierre, sucesor, auditoría ni outbox.
11. Payload con campos no permitidos devuelve `400` y cero escrituras.

Actualizar la E2E viva:

```text
run-scrum378-real.ps1 -TaskId 677 -User melbaa -PromptPassword -UsuarioResponsableFlujo
```

Antes del cambio, la prueba documenta:

```text
HTTP 409 WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE
cero mutacion
```

Después del cambio debe documentar:

```text
HTTP 200 completed
replay HTTP 200
idempotencia COMPLETED
estado sucesor activo creado bajo la misma tarea
ID_FLUJO_TRABAJO = 20
ID_ACTIVIDAD_FLUJO_TRABAJO = 177
ID_USUARIO_WORKFLOW_FLUJO_TRABAJO = responsable resuelto
```

Agregar una segunda E2E viva para `USUARIORESPONSABLERADICADOR` cuando exista
fixture real. Si no existe una tarea lista, el entregable debe incluir preflight
de búsqueda, diagnóstico de datos faltantes y prueba unitaria/focal completa del
resolver.

Si la tarea `677` ya fue consumida, buscar una tarea equivalente con preflight y
registrar el nuevo fixture en la evidencia.

## DOCUMENTACION TECNICA

Crear o actualizar documentación en:

```text
Docs/Workflow/Terminar/Core/SCRUM-XXX-flujo-usuario-responsable/
```

Incluir:

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `03-Flujo-Tecnico-Detallado.md`
- `04-Funciones.md`
- `05-Contratos-Api.md`
- `06-Pruebas.md`
- `07-Observabilidad.md`
- `09-Riesgos-Y-Compatibilidad.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`

Documentar explícitamente la diferencia entre:

```text
Ruta + USUARIORESPONSABLE
Ruta + USUARIORESPONSABLERADICADOR
Flujo ordinario
Flujo + USUARIORESPONSABLE
Flujo + USUARIORESPONSABLERADICADOR
Balanceo
Reasignacion
Finalizacion
```

## OBSERVABILIDAD

Agregar logs estructurados por fase:

```text
ResolveEffectiveUser
ResolveFlowConnector
ResolveResponsibleDestination
PrepareSuccessor
CloseActiveState
CreateSuccessorState
CompleteIdempotency
Commit
Rollback
```

Campos mínimos:

```text
requestId
taskId
tokenVersion
workflowUserId
effectiveWorkflowUserId
flowId
sourceFlowActivityId
destinationFlowActivityId
connectorId
errorCode
durationMs
metaStatus
```

No registrar contraseña, token, connection string, SQL completo ni contenido
documental.

## CRITERIOS DE ACEPTACION

- El backend termina correctamente una tarea de flujo con destino
  `USUARIORESPONSABLE` o `USUARIORESPONSABLERADICADOR` sin pedir usuario/destino
  al cliente.
- La autorización usa usuario efectivo de flujo de forma explícita y probada.
- La resolución del responsable y del responsable radicador es confiable, única y
  rechaza ambigüedad.
- Se crea un nuevo estado activo bajo la misma tarea, con contexto de flujo
  correcto.
- Idempotencia, auditoría, outbox y replay conservan los contratos de SCRUM-378.
- Los rechazos funcionales dejan WF, DA, idempotencia y outbox intactos.
- `dotnet build` y pruebas unit/focales pasan.
- La E2E viva demuestra el cambio con fixture real o equivalente.

## ENTREGABLE FINAL

Entregar:

1. Archivos modificados por repo/capa y responsabilidad.
2. Explicación del usuario efectivo y resolución de responsable.
3. Contrato HTTP y códigos de error.
4. Evidencia de pruebas unitarias/focales.
5. Evidencia E2E antes/después o, como mínimo, E2E posterior con tarea real.
6. Riesgos pendientes y casos fuera de alcance.
