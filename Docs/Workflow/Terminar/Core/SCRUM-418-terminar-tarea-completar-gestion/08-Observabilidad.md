# Observabilidad

## Campos y fases

Cada operación conserva `requestId` y registra fase (`authorization`, `resolution`, `preview`, `preparation`, `transaction`, `replay`), código funcional, resultado y duración cuando aplica.

## Logs de éxito

Permiten correlacionar tarea, estado de Radicación y modalidad `ManagedDestination` sin registrar el token ni el fingerprint completo. La auditoría persistida identifica `origen=managed_destination` y `conector=null`.

## Logs de error

El error público expone `Code`, `UserMessage` y `requestId`; el log técnico conserva fase y excepción sanitizada. No se registran SQL, connection strings, JWT, preview token, passwords, documentos ni headers sensibles.

## Trazabilidad E2E

La evidencia guarda run ID, UTC, IDs técnicos, invariantes, auditoría, idempotencia, destino y estado de la verificación de bandeja. No contiene credenciales.
