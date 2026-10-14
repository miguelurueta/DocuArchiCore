# Modelo de requerimientos

## Objetivo funcional

Completar una gestión y transferirla al responsable de la respuesta sin depender de las columnas físicas ambiguas de la plantilla.

## Actores

- Usuario autenticado que posee la tarea activa.
- Responsable interno destinatario y su identidad Workflow.
- Radicación, Workflow y bases MySQL participantes.

## Precondiciones

Existe una tarea activa y seleccionada por el actor, un único radicado en estado `0`, una única respuesta completa ligada a la tarea y cero aprobaciones pendientes.

## Postcondiciones

El origen queda cerrado; existe una única sucesora activa para usuario/grupo/actividad destino; Radicación queda en `2`; auditoría e idempotencia quedan comprometidas.

## Reglas de negocio y flujo principal

El backend resuelve `respuesta.ID_REMIT_DEST_INT -> remit_dest_interno.Relacion_Workflow -> usuario_workflow -> grupo/actividad`. Preview y POST recalculan la misma resolución. El POST valida el token, bloquea la tarea, crea la sucesora y actualiza Radicación en una UoW.

## Flujos alternos y validaciones

Ausencia, duplicidad, respuesta incompleta, aprobación pendiente, destino inactivo, ruta incompatible, token inválido o concurrencia fallan cerrado. Un replay idéntico devuelve el resultado previo; una misma clave con otro payload devuelve conflicto.

## Criterios de aceptación

El E2E real debe mostrar preview, commit `0 -> 2`, sucesora exacta a Carolina/Secretaría General, fila operacional, auditoría sin conector y replay sin duplicados.

## Dependencias

Data Protection con key ring durable, `DapperCrudEngine + QueryOptions`, bases DA/WF y feature flag `RADICACION_TERMINATION_POLICY`.

## Fuera de alcance

Frontend, `CloseRadication`, conectores, correo, eventos, outbox, migración histórica y módulos de envío 2/3.
