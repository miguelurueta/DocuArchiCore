# Modelo de requerimientos y casos de uso

## Objetivo funcional

Relacionar cada solicitud de correo con la tarea terminada y el estado recién creado, usando destinatarios y empresa resueltos por el servidor, y conservar la terminación ante fallos poscommit.

## Actores

- Usuario Workflow autenticado: solicita terminar una tarea.
- API DocuArchi: valida ruta, body, header y claims.
- Servicio de correo: registra el outbox y publica al broker.
- Worker de correo externo a Workflow: procesa posteriormente el mensaje.

## Postcondiciones

- La transición confirmada conserva su resultado canónico Normal o Final.
- Cuando aplica correo, el resultado expone aceptación durable o una alarma sanitizada.
- En Final existe estado creado y no existe tarea sucesora.

## Reglas de negocio

- La notificación solo se solicita con la bandera efectiva habilitada.
- El destinatario procede del estado confirmado: usuario individual o integrantes activos del grupo.
- La empresa procede exclusivamente del claim `emp`.
- Correo se solicita después del commit y nunca causa rollback posterior.
- La clave de correo es determinística por tarea y estado.

## CU-01: terminar y notificar a un usuario

Precondiciones: tarea seleccionada y activa; transición autorizada; notificación habilitada; usuario destino activo con correo válido; claim `emp` válido.

Flujo principal: `POST /api/workflow/tareas/{idTarea}/terminaciones` → `CompleteAsync` → transición atómica y commit → resolución de contexto y usuario → composición HTML/texto → `IServiceDespachoCorreo.SolicitarEnvioAsync` → HTTP 200 con resultado de notificación.

Alternativas y errores: sin correo válido produce `EMAIL_NOTIFICATION_NO_RECIPIENT`; contexto ausente/ambiguo produce `EMAIL_NOTIFICATION_CONTEXT_UNAVAILABLE`; rechazo o excepción del servicio produce alarma. Ninguno revierte la transición confirmada.

Resultado: tarea terminada; estado nuevo persistido; si el outbox fue aceptado, se devuelven `IdEmailOutbox`, `MessageId` y correlación.

## CU-02: terminar y notificar a un grupo

Precondiciones: iguales a CU-01, con destino grupal activo.

Flujo: el repositorio obtiene integrantes activos, elimina correos inválidos o duplicados y conserva la colección `To` restante. El cuerpo incluye nombre del grupo y la nota funcional grupal.

Alternativa: un grupo sin integrante con correo válido genera alarma no bloqueante. Resultado: la transición sigue confirmada.

## CU-03: finalizar sin tarea sucesora

Precondiciones: existe exactamente una actividad marcada final para la ruta y la preparación clasifica la operación como `Final`.

Flujo: se cierra el estado actual, se crea el estado final sobre la misma tarea, no se invoca la creación de tarea sucesora, se confirma la transacción y se notifica con `TaskId` y `CreatedStateId`.

Errores previos al commit: final ausente/ambiguo, conflicto o fallo atómico impiden la terminación y no solicitan correo. Resultado exitoso: `IdTareaSucesora = null` e `IdEstadoCreado > 0`.

## CU-04: repetir una terminación

Precondición: misma clave idempotente y mismo payload autorizado.

Flujo: Workflow recupera el resultado canónico. Si conserva `EMAIL_NOTIFICATION_PENDING`, repite la solicitud con la misma clave determinística; el servicio de correo devuelve la identidad original como idempotente.

Resultado: no se duplica la transición ni la identidad lógica de correo.

## CU-05: configuración de correo ausente

Precondición: transición válida, pero dispatcher/empresa/catálogo/remitente no disponible.

Flujo: se confirma primero la transición; después se produce una alarma sanitizada. La API devuelve HTTP 200, `success=true` y `meta.status=completed_with_notification_warning`.

## Criterios de aceptación

- Pruebas demuestran orden commit→correo y cero invocaciones de correo en rollback.
- Casos individual/grupo comparan el `To` exacto.
- Final mantiene `IdTareaSucesora=null` y usa `IdEstadoCreado` en la referencia.
- Aceptación, parcial, persistido incierto, rechazo y replay conservan los IDs disponibles.
- Documentación y diagramas resuelven firmas contra metadatos compilados.

## Dependencias

Servicio de correo habilitado, publisher registrado, catálogos activos, remitente empresarial y persistencia Workflow compatible.

## Fuera de alcance

Entrega física síncrona, un worker de correo en Workflow, alta automática de catálogos, selección de remitente desde el cliente y modificación del mecanismo existente que ubica la actividad final.
