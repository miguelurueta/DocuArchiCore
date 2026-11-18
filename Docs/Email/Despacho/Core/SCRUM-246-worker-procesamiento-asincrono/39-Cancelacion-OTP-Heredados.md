# Cancelación autorizada de correos LOGIN_OTP heredados

El 18 de noviembre de 2026 el usuario autorizó expresamente: «si marcalos como cancelados».

Se cancelaron en DA los Outbox 1, 2, 3 y 4 mediante una sola transacción. Se utilizó el estado terminal existente `FALLIDO` con código `EMAIL_LEGACY_OTP_CANCELLED` y motivo explícito de cancelación administrativa. No se añadió un estado `CANCELADO` inexistente en el contrato.

Antes de actualizar se bloquearon las filas y se compararon con el respaldo original: proceso LOGIN_OTP, estados EN_COLA/PUBLICADO, intentos 0/1, identificadores, contenido y ausencia de datos de envío posterior. Se guardó un respaldo privado adicional de las filas y su historial. Cada actualización comprobó estado e intento esperados y se insertó una transición en `ra_email_estado` dentro de la misma transacción.

Resultado verificado mediante una lectura posterior independiente:

- Cuatro Outbox en FALLIDO con el motivo de cancelación.
- Cuatro entradas de auditoría, una por Outbox.
- Contenido, destinatarios, identificadores, intentos e idempotencia conservados.
- Ninguna fila eliminada y ningún correo enviado.

El Worker rechaza FALLIDO como estado no reenviable y la recuperación no selecciona ese estado. La cancelación no afirma que un intento histórico nunca llegara a un proveedor: conserva la evidencia disponible y evita nuevos envíos automáticos.

El broker y los adjuntos continúan deshabilitados en el perfil DA. Esta operación resuelve la disposición de los cuatro registros, pero no declara desplegado el Worker ni completa por sí sola 10.7. El avance del Scrum permanece en 60/63.

El respaldo con datos originales permanece en `.local/email-tests/legacy-otp-cancellation/private-before.json`, fuera de Git. Las evidencias publicables no contienen cuerpos, códigos de acceso ni destinatarios: [cancelación](Evidencias/legacy-otp-cancellation/report.json), [verificación posterior](Evidencias/legacy-otp-cancellation/operational-readiness.json).
