# Pruebas de SCRUM-380

## Estado del E2E real

Fecha de verificación: 2026-10-02.

El E2E real de notificaciones desacopladas queda **bloqueado y no ejecutado**. No se declara aprobado. La inspección no destructiva de la infraestructura local encontró:

- no existe `Tools/e2e-agent/test/scrum380NotificacionesDesacopladas.live.e2e.test.js`;
- no existe `Tools/e2e-agent/config.local.json`;
- no están definidas las variables requeridas para URL, usuario, contraseña, empresa, destinatarios ni conexión E2E;
- los `appsettings` locales contienen aliases MySQL, pero no una sección operativa `EmailDispatch` ni una selección `AZURE_ACS` verificable;
- no se proporcionó una base objetivo autorizada en la que comprobar `NOTIFICACION_TAREA_WORKFLOW`, remitentes de empresa o estados posteriores por `MessageId`.

Por estas razones no se enviaron solicitudes HTTP, no se modificaron tareas reales, no se escribieron filas de outbox y no se intentó una entrega de correo.

## Matriz pendiente

| Escenario | Resultado requerido | Estado 2026-10-02 |
|---|---|---|
| Transición con destinatario individual | HTTP exitoso, `IdEmailOutbox`, `MessageId` y consulta posterior de estados | Bloqueado por entorno no configurado |
| Transición con destino grupal | `To` con integrantes activos y una identidad durable de envío | Bloqueado por entorno no configurado |
| Finalización | estado final creado, tarea sucesora nula y correo relacionado con tarea/estado | Bloqueado por entorno no configurado |
| Configuración de correo ausente | terminación confirmada y alarma sanitizada sin rollback | Bloqueado por falta de fixture/base autorizada |

## Precondiciones para reanudar

1. API desplegada desde las ramas de SCRUM-380 y accesible desde el runner.
2. Credenciales E2E no productivas y empresa autorizada, inyectadas por variables de entorno o almacén seguro.
3. Base Workflow con fixtures recuperables para destino individual, grupal y actividad final.
4. Catálogo activo `NOTIFICACION_TAREA_WORKFLOW` con proveedor `AZURE_ACS` y tipo `NORMAL`.
5. Un remitente activo inequívoco para la empresa o un selector explícito autorizado.
6. Broker y worker propios del servicio de correo operativos; Workflow no inicia otro worker.
7. Destinatarios controlados de prueba y autorización expresa para producir los cuatro cambios de estado.

La evidencia futura debe conservar únicamente request/response sanitizados, IDs técnicos, códigos y estados. No debe almacenar JWT, contraseñas, connection strings, cuerpos completos ni direcciones de correo completas.

## Cobertura automática disponible

Las pruebas unitarias y contractuales sí validan el orden `commit -> despacho`, resolución individual/grupal, finalización sin tarea sucesora, alarmas no bloqueantes, IDs de outbox y replay idempotente. Esa cobertura no sustituye el E2E real ni demuestra la entrega física del mensaje.
