# Requerimientos FROM_EMAIL

| Requisito | Comportamiento verificable |
|---|---|
| Empresa autenticada | Claim emp positivo y alias válido antes del servicio. |
| Remitente institucional | Solo registros activos de la empresa; selector opcional FromEmail. |
| Selección inequívoca | Sin selector requiere un único activo; no se elige arbitrariamente. |
| Nombre institucional | nombre_remitente se persiste en from_name. |
| Idempotencia empresarial | Empresas diferentes no recuperan la misma reserva. |
| Snapshot | Cola referencia outbox; cambios posteriores no reescriben el envío. |
| Persistencia | Outbox, reserva y estado se confirman antes de publicar. |
| Compatibilidad | V1 conserva estructura; servicio requiere parámetro idEmpresa; desplegar consumidores juntos. |
| Pruebas | Unitarias, contratos, DI e integración con MySQL desechable. |
## Validación de destinatarios

- El formato de todos los destinatarios (`To`, `Cc` y `Bcc`) es obligatorio: correo requerido, longitud máxima, caracteres de control y sintaxis válida.
- Si un solo destinatario es inválido, se rechaza la solicitud completa con `EMAIL_RECIPIENTS_INVALID`; no se crea outbox ni se publica en la cola.
- La validación de existencia real del buzón es una extensión opcional (`EmailDispatch:EnableRecipientExistenceValidation`), desactivada por defecto. Requiere registrar una implementación de `IEmailRecipientExistenceValidator`; mientras no exista un proveedor o directorio, al activarla el servicio responde `EMAIL_RECIPIENT_VALIDATION_UNAVAILABLE`.