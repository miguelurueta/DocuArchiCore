# SCRUM-189 — Documento Maestro StorageEngine

Este índice consolida la documentación integral solicitada para auditoría y arquitectura final.

## Referencias principales
- `SCRUM-189-Arquitectura-Integral-StorageEngine.md`
- `../StorageEngine/SCRUM-189-Auditoria-Codigo-StorageEngine.md`
- `../StorageEngine/SCRUM-189-Modelo-ER-StorageEngine.md`
- `SCRUM-189-Diagramas-StorageEngine.md`
- `../StorageEngine/SCRUM-189-Plan-Pruebas-Validacion.md`
- `../StorageEngine/SCRUM-189-Matriz-Paridad-Legacy.md`
- `../StorageEngine/SCRUM-189-Riesgos-Deuda-Tecnica.md`
- `../StorageEngine/SCRUM-189-Go-NoGo-Produccion.md`
- `../StorageEngine/SCRUM-193-Arquitectura-Compensacion-DB-Fallo-Fisico.md`
- `../StorageEngine/SCRUM-193-Implementacion-Compensacion-DB-Fallo-Fisico.md`
- `../StorageEngine/SCRUM-193-Observabilidad-Compensacion-DB-Fallo-Fisico.md`
- `../StorageEngine/SCRUM-193-Pruebas-Compensacion-DB-Fallo-Fisico.md`
- `../StorageEngine/SCRUM-193-Regresion-Legacy-Compensacion-DB-Fallo-Fisico.md`
- `SCRUM-250-Documento-Tecnico-Publicable-AnexosRespuesta.md`
- `SCRUM-250-Integracion-Frontend-AnexosRespuesta.md`

## Estado
- Ticket: `SCRUM-189`
- Objetivo: auditoría técnica integral y recomendación de salida productiva.

## Evolución SCRUM-250

SCRUM-250 extiende StorageEngineV2 para crear, de forma opcional y transaccional, la relación entre el documento almacenado y una respuesta de radicado en `ra_anexos_respuesta`.

Puntos integrados al cierre arquitectónico:

- `AlmacenarDocumentoRequest` acepta `AnexoRespuesta`.
- `AnexoRespuesta` no es obligatorio; cuando es `null`, no se inserta relación y el flujo anterior se mantiene.
- `StorageTransactionCoordinator` valida e inserta la relación antes del `Commit`.
- La relación participa en la misma conexión y transacción que gabinete, inventario, expediente, índice y workflow log.
- `NombreArchivo` debe venir del frontend como nombre original del archivo; no se toma el nombre físico `DIG...`.
- `NombreArchivo` se recorta a 120 caracteres antes de persistirse en `ra_anexos_respuesta.nombre_archivo`.
- El repositorio nuevo usa `IDapperCrudEngine` y `QueryOptions`; no usa SQL manual.
- El upload temporal completado se limpia después de consumo exitoso y los `chunks` se limpian al completar el upload.
