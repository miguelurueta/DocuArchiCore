## Why

El esquema real ra_menu_principal tiene IdMenuPrincipal AUTO_INCREMENT y ValueNode UNIQUE. El asistente y su fixture original impusieron reservas manuales de ID por un supuesto incorrecto. Se debe usar identidad lógica para que cada destino genere sus IDs sin intervención del operador.

## What Changes

- Eliminar campos/reservas manuales de todos los recorridos de creación del asistente.
- Omitir PK en INSERT de menús nuevos; resolver IdPadre y relaciones por ValueNode en la transacción, reutilizando referencias existentes.
- Comprobar AUTO_INCREMENT y unicidad de ValueNode en esquema y precondiciones SQL; mantener conflictos, auditoría, CSRF y ROLLBACK.
- Aceptar reservas ausentes o vacías por compatibilidad, rechazar IDs manuales explícitos; no asignar números desde Node/PS ni usar MAX+1.
- Actualizar pruebas al DDL real y evidencia Docker, HTTP y navegador; documentación propia enlazada a antecedentes.

## Capabilities

### New Capabilities
- `asistente-local-menus-auto-increment`: creación automática de identidades físicas de menú y referencias por código.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

Solo asistente local en este repositorio, sin compilar API principal, modificar esquemas reales, CI ni APIs BE-04. Modifica contratos locales de planes y errores de validación incremental: aplicar ERR-01..08, conservar envelope/códigos/estados, documentar compatibilidad. SCRUM pendiente, carpeta propia.
