# SCRUM-250 ADR Anexos de Respuesta

## Decision

Para SCRUM-250, la creacion de `ra_anexos_respuesta` se implementa dentro de la transaccion de StorageEngineV2. La eliminacion fisica/logica de documentos relacionados no se modifica en este alcance.

## Contexto

La tabla `ra_anexos_respuesta` tiene FK con cascada hacia `ra_respuesta_radicado`, no hacia el gabinete/documento almacenado.

Esto significa:

- si se elimina la respuesta padre, la relacion se elimina por cascada;
- si se elimina el documento de gabinete, la tabla no tiene una FK que limpie automaticamente la relacion;
- el flujo de eliminacion documental debe decidir a futuro si bloquea, limpia explicitamente o conserva evidencia historica.

## Alternativas

### A. Confiar solo en cascada existente

Ventaja:

- no requiere cambios.

Riesgo:

- no cubre eliminacion del documento de gabinete.

### B. Limpiar explicitamente en delete documental

Ventaja:

- evita relaciones huerfanas cuando se elimina el documento.

Riesgo:

- requiere extender flujo de delete y auditar la perdida de relacion.

### C. Bloquear delete si el documento esta en `ra_anexos_respuesta`

Ventaja:

- protege evidencia de respuesta.

Riesgo:

- puede impedir operaciones operativas validas.

### D. Conservar historico en otra tabla y limpiar relacion activa

Ventaja:

- mantiene trazabilidad historica y evita huerfanos activos.

Riesgo:

- requiere nueva tabla/contrato.

## Decision para este cambio

SCRUM-250 no cambia delete. Se documenta como riesgo controlado y tarea futura.

Recomendacion futura:

1. Detectar relaciones en `ra_anexos_respuesta` antes de eliminar documentos.
2. Definir con negocio si se bloquea o se limpia.
3. Si se limpia, escribir evidencia historica antes de borrar la relacion.
4. Agregar pruebas E2E de delete con documento anexado.

## Consecuencias

- El almacenamiento con anexo queda atomico.
- El delete de documentos anexados mantiene el comportamiento actual.
- La consistencia futura depende de una historia especifica para delete.
