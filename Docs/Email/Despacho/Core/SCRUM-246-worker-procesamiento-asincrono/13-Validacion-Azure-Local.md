# Validación Azure local — 2026-11-14

El usuario completó el perfil privado y autorizó continuar la prueba local. Se ejecutó `--check-azure` mediante la herramienta operativa, con acceso de red permitido. El primer intento restringido no alcanzó los recursos y no se utilizó como evidencia de un fallo de Azure.

## Resultado observado

- Service Bus: metadatos de la cola consultados correctamente y acceso de lectura mediante Peek comprobado. Cola activa, sin sesiones ni reenvío configurado.
- MaxDeliveryCount: 10; duración de lock: 60 segundos.
- En la instantánea comprobada había cero mensajes activos, en DLQ, programados y en transferencia. No se publicaron ni adquirieron mensajes.
- ACS: DNS y HTTPS de la raíz respondieron en la comprobación independiente (HTTP 404). Una consulta sin credenciales a la ruta de operaciones obtuvo HTTP 401; en otra hubo NameResolutionFailure. La resolución/accesibilidad observada fue intermitente.
- La consulta firmada mediante SDK sobre una operación aleatoria inexistente agotó el tiempo de espera, incluso con límite de red de 30 segundos. No se puede concluir que las credenciales sean incorrectas ni que un envío real vaya a fallar a partir de esa consulta. No verifica autorización del remitente.
- MySQL local: alias email_local accesible y esquema Email consultado; no se modificaron filas ni estructura durante esta etapa.
- Perfil privado confirmado como ignorado por Git. Broker y adjuntos siguen desactivados.

## Lo que falta antes del recorrido real

Confirmar con el operador que la cola se dedica exclusivamente a estas pruebas y que ningún sistema externo la consume. Esta pregunta se presentó durante la ejecución; no se recibió respuesta al registrar la evidencia. Una cola vacía no demuestra exclusividad.

Después de esa confirmación: preparar el remitente en la base local mediante operación parametrizada, publicar únicamente el correo sintético autorizado y ejecutar el Worker contra esa base/cola. Validar el identificador del proveedor, los estados persistidos y el settlement; consultar la operación real de ACS y comprobar recepción con el usuario. La consulta a una operación inexistente no sustituye estas comprobaciones. No se debe inferir recepción a partir de la aceptación inicial de ACS.

No se activó el Worker ni se enviaron correos. No se migraron secretos preexistentes ni se modificó DA. No se dan por verificadas Send, entrega real, renovación/pérdida de lock, replay o DLQ de los escenarios pendientes.

## Evidencia

- [Comprobación Azure sanitizada](Evidencias/azure-local-preflight/azure-readonly-preflight.json).
- [Diagnóstico DNS/HTTPS](Evidencias/azure-local-preflight/acs-network-check.json).
- [Respuesta de la ruta de operaciones sin credenciales](Evidencias/azure-local-preflight/acs-redirect-check.json).
- [Diagnóstico DNS de esa ruta](Evidencias/azure-local-preflight/acs-unsigned-operation-check.json).
- [Metadatos locales](Evidencias/azure-local-preflight/azure-stage-db-check.json).

Herramienta compilada con cero errores y cinco advertencias de dependencias existentes. OpenSpec validado en modo estricto. Esta etapa aporta evidencia de conectividad, sin completar los criterios de las tareas 4.3, 6.3 y 10.8: se mantienen 49 completas y 14 pendientes.

Referencias de los métodos consultados: [administración de Service Bus](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.administration.servicebusadministrationclient) y [operación del SDK ACS 1.1.0](https://github.com/Azure/azure-sdk-for-net/blob/Azure.Communication.Email_1.1.0/sdk/communication/Azure.Communication.Email/src/EmailSendOperation.cs).
