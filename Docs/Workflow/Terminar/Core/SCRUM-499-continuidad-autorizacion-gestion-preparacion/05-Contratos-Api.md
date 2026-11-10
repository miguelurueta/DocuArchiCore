# Contratos API y compatibilidad

## Preparación

`GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf={idTarea}`. Autenticación y permiso ra.gestion.respuesta. Actor/empresa/alias vienen de claims del servidor; no se añade body ni se acepta usuario autorizable en query.

Antes: se priorizaba id_usuario_gestion_propietario sobre ID_REMIT_DEST_INT. Después: se exige responsable operativo con identidad, empresa, área y asignación Workflow actuales. El GET no modifica la columna física de propietario; en la proyección y la huella conserva IdPropietario con el contenido de ID_REMIT_DEST_INT. Las nuevas altas inicializan ambos campos con el destinatario por D-08 y dejan al autor en Q07. El acceso de B tras entrega válida es la modificación intencional; no se amplía al propietario ni a terceros.

| HTTP | Resultado |
|---|---|
| 200 | success=true, message=OK, PreparacionRespuestaDto con contexto, política, aprobación, firmantes, catálogo, referencia y bloqueos; puedeConfirmar=false. |
| 400 | PREPARACION_REQUEST_INVALID para binding/solicitud inválidos. |
| 401 | Falta de autenticación, conservada en la frontera del host. |
| 403 | PREPARACION_FORBIDDEN sin contexto ni motivo privado del rechazo. |
| 409 | PREPARACION_CONTEXT_CONFLICT solo después de acreditar acceso al objeto. |
| 500 | PREPARACION_READ_FAILED; una dependencia fallida no se convierte en 403 o lista vacía exitosa. |

Conservar Cache-Control:no-store, X-Request-Id y meta.RequestId. En error: errors[].Code/UserMessage estables, data nula, message compatible y meta.Metadata con Stage=preparacion, Operation y TechnicalDetail controlados. TechnicalCode solo aparece si la causa es conocida. Production ofrece el diagnóstico en Network sin depender de Development o stdout; no se promete Console frontend.

No se cambian nombres JSON/serializador global, no se agregan adjuntos/cantidadAdjuntos/operationId y no se formaliza, firma ni envía. HTTP 200 puede conservar bloqueos de aprobación, documento, firmantes o correo.

## Terminación gestionada — contexto intacto

`POST /api/workflow/tareas/{idTarea}/terminaciones`, preview/policy y clave de idempotencia existentes. SCRUM-499 no cambia request, status, token, locks, auditoría, unidad transaccional ni escrituras de ese comando. La E2E debe atravesarlo para probar continuidad; no puede sustituirse por SQL que alinee al propietario con B.

La compatibilidad de estos contratos se prueba con respuesta HTTP serializada Production y regresiones focales; el conjunto Services/API debe compilarse/desplegarse coordinadamente por su actor/constructor internos.
