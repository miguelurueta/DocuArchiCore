# SCRUMCORE-EMAIL-240 Observabilidad

## Campos De Correlacion

- `MessageId`: identifica el correo individual.
- `CorrelationId`: correlaciona el flujo distribuido.
- `CodigoProceso`: identifica el proceso funcional.
- `EntidadNegocio`: define la entidad dueña del evento.
- `IdEntidadNegocio`: identifica la instancia funcional.
- `NumeroRadicado`: vincula procesos documentales.
- `ReferenciaFuncional`: clave funcional legible para busqueda y auditoria.

## Propagacion Esperada

Los tickets posteriores deben propagar estos campos en outbox, cola, worker, provider, webhook, estado, DLQ y evidencia certificada.

## Sanitizacion

No se deben loggear:

- HTML completo.
- Body completo.
- Payload DLQ completo.
- Evidencias sensibles.
- Rutas sensibles completas.
- Secretos, tokens, passwords o access keys.

## Consultas Operativas

Los registros principales deben permitir busqueda por `codigo_proceso`, `entidad_negocio`, `id_entidad_negocio`, `numero_radicado`, `referencia_funcional`, `message_id` y `correlation_id`.
