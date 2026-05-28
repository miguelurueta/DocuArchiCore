# ADR Delete StorageEngine

## ADR-01: Regla dueña por causal
- Decisión: cada causal bloqueante tiene una regla dueña y un code estable.
- Motivo: evitar ambigüedad en auditoría y soporte.

## ADR-02: Error contract aditivo
- Decisión: mantener shape legado y agregar solo campos opcionales (`errors[].code`, `errors[].userMessage`, `meta.requestId`).
- Motivo: no romper integración frontend vigente.

## ADR-03: Compensación persistente post-commit
- Decisión: persistir evidencia técnica en `ra_log_sotorage_compensacion`.
- Motivo: DB y FS no comparten ACID; se requiere trazabilidad de inconsistencias.

## ADR-04: Política XML índice expediente
- Decisión: `mark_for_reconciliation`.
- Motivo: desacoplar delete físico de regeneración de índice y dejar evidencia operativa.
