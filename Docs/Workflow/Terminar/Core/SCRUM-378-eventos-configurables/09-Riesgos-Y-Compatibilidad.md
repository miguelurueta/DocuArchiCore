# Riesgos y compatibilidad

## Riesgos controlados

- Scripts legacy no migrados: se reemplazan por handlers tipados.
- Plugins excepcionales: bloqueados hasta aprobación D-04 específica.
- Notificaciones: sólo outbox; el proveedor real pertenece a otro bounded context.
- Fallo posterior: no revierte WF/DA; queda retry/dead-letter.

## Riesgos pendientes

- Falta implementar la persistencia concreta de lease compare-and-swap y deduplicación física.
- Falta inventario E2E para determinar escenario automatizable.
- Falta revisión arquitectónica final antes de publish.
- Por compatibilidad HTTP, el campo expuesto como `idTareaSucesora` conserva su nombre aunque la transición normal ahora devuelve el `id_Estado` sucesor. Se recomienda versionar/renombrar a `idEstadoSucesor` en un cambio contractual posterior.
