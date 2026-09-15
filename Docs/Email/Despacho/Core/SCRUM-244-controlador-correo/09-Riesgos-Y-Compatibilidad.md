# Riesgos y compatibilidad

## Compatibilidad
Se reutilizan los contratos de EMAIL-01/03 y la cola se consume solo mediante `IServiceDespachoCorreo`. No se agregan tablas ni repositorios.

## Riesgos
EMAIL-05/broker y la entrega E2E permanecen fuera de este Controller. La API puede devolver 503 cuando el Service reporta dependencia no disponible.

## Rollback
Retirar el Controller y su referencia de pruebas restaura el estado anterior; no hay migraciones ni cambios de esquema.
