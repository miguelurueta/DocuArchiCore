# Propuesta de disposición de los cuatro correos heredados

Actualización del 18 de noviembre de 2026: el usuario autorizó esta propuesta y se ejecutó la cancelación con auditoría, sin envío ni eliminación. Véase [resultado verificado](39-Cancelacion-OTP-Heredados.md). La tabla siguiente conserva el estado previo para trazabilidad.

| Outbox | Proceso | Estado previo | Intento | Identificador del proveedor presente |
|---|---|---|---:|---|
| 1 | LOGIN_OTP | EN_COLA | 0 | No |
| 2 | LOGIN_OTP | EN_COLA | 0 | No |
| 3 | LOGIN_OTP | EN_COLA | 0 | No |
| 4 | LOGIN_OTP | PUBLICADO | 1 | No |

La ausencia de identificador del proveedor no demuestra que nunca se intentara entregar un correo. No se propone reenviarlos ni reutilizar sus códigos de acceso.

Se recomienda cancelar administrativamente estos cuatro envíos, conservando las filas y su historial. La aplicación representa la cancelación operativa mediante el estado terminal existente FALLIDO, con código controlado EMAIL_LEGACY_OTP_CANCELLED y motivo de cancelación solicitado por el operador. No se agrega un estado CANCELADO inexistente ni se borran datos. El Worker ya excluye FALLIDO de envío y la recuperación no lo vuelve a publicar.

Si el usuario autoriza:

1. Confirmar que no haya consumidores/recuperación activos sobre DA.
2. Respaldar las filas afectadas y bloquearlas dentro de una transacción.
3. Verificar IDs, proceso LOGIN_OTP, estado e intento originales y ausencia de datos que indiquen un envío posterior; abortar ante cualquier diferencia.
4. Actualizar únicamente los cuatro Outbox a FALLIDO con el código y motivo de cancelación y las fechas de actualización/fallo. Mantener contenido, destinatarios, identificadores, intentos e idempotencia.
5. Añadir la transición al historial ra_email_estado en la misma transacción; si algo falla, revertir toda la transacción.
6. Verificar el estado terminal y la exclusión de recuperación. No enviar correos como parte de esta operación.

La autorización fue recibida y la cancelación ya está verificada. El broker del perfil DA permanece deshabilitado hasta completar la activación y verificación del Worker.
