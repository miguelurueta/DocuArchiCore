# SCRUM-223 - Metadata

- Ticket: `SCRUM-223`
- Tema: `IMPLEMENTACION-VALIDACION-ELIMINA-DOCUMENTO-COMPARTIDO`
- Módulo: `GestorDocumental/EliminarDocumento/StorageEngine`
- Tipo de cambio: `Backend validation rule (sin side effects)`
- Fecha: `2026-05-26`

## Entregables técnicos

- Regla nueva: `DeleteSharedDocumentRule` (`Order=25`, `Code=DELETE_SHARED_ACTIVE`)
- Extensión snapshot:
  - `HasSharedDocumentRelation`
  - `SharedDocumentRecordId`
  - `IsSharedDocumentRecordActive`
- Extensión repository/provider para estado compartido.
- Registro DI en `Program.cs`.

## Documentación asociada

- `SCRUM-223-Implementacion-Validacion-Documento-Compartido-Delete-StorageEngine.md`
- `SCRUM-223-Pruebas-Validacion-Documento-Compartido-Delete-StorageEngine.md`
- `SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md` (sección incremental)
- `SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md` (sección incremental)
