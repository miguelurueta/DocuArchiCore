# SCRUM-506: recorrido autorizado sobre la base local real

Se ejecutó el recorrido autorizado por el usuario sobre `docuarchi` en MySQL 5.1.37, puerto 3306, con login real del actor 141 y API Production por HTTP TCP sin mocks. Perfil `E2E_RBAC_CONSULTA_A` (6), permiso `ADM_MENU_VER` (1), un miembro activo. Son registros E2E preexistentes en la base real; no se presentan como perfiles de negocio ni como prueba de navegador.

La inspección previa confirmó perfil/permiso activos, relación activa, actor ajeno al perfil y capacidades vigentes. Se comprobó el estado otra vez inmediatamente antes del primer comando. UUID distintos por intención, misma clave/cuerpo en el reintento; JWT exclusivamente en memoria.

| Paso | HTTP | Resultado |
|---|---|---|
| R11 revocar | 200 | activo → inactivo; conserva autoría |
| R11 reintento | 200 | resultado original; sin otro cambio/evento |
| R10 reactivar | 200 | inactivo → activo; renueva actor/fecha de asignación |
| R10 reintento | 200 | resultado original; sin otro cambio/evento |

24 comprobaciones aprobadas; 7 solicitudes HTTP incluyendo lecturas antes/después y auditoría. SQL y GET confirman estado final activo, dos eventos nuevos y correlación actual en cada respuesta. Los hashes de perfiles, permisos, membresías, otras concesiones, otros eventos y auditoría histórica permanecen iguales. No se crearon perfiles, usuarios o permisos ni se realizaron escrituras SQL directas. Host temporal detenido.

Fecha de asignación anterior: `2026-12-08T03:52:22`; final: `2026-12-12T03:17:11`. Eventos nuevos: 14, 15. Recuperar activo no restaura byte a byte la autoría anterior ni borra auditoría; ese efecto fue informado y autorizado.

[Informe legible](evidencias/e2e-base-real-autorizada.html) · [Solicitudes, respuestas y SQL](evidencias/e2e-base-real-autorizada.json) · [Pruebas previas aisladas](05-Pruebas.md).

El login conserva sus efectos normales de sesión/auditoría. La ausencia de otros cambios se limita a las tablas RBAC contrastadas. Estas solicitudes no aumentan el conteo xUnit 258/258 ni sustituyen la suite aislada de concurrencia, rollback y dos bases.

## Interrupción y recuperación del verificador

MySQL retornó SHA1 como byte[] y la primera versión del verificador esperaba texto. La API había confirmado R11; se detuvo el host y se corrigió únicamente esa lectura. La reanudación acreditó la misma clave contra el evento real y continuó R11 replay → R10 reactivar → R10 replay, conservando ambas intenciones originales. No se reinició el ciclo ni se crearon claves adicionales. El permiso estuvo inactivo entre `2026-12-12T03:14:49` y `2026-12-12T03:17:11` UTC. Se realizaron dos logins reales por el reinicio del host; las siete solicitudes contabilizadas son las de RBAC. Las 24 comprobaciones incluyen la validación de identidad/capacidades de ambos logins.
