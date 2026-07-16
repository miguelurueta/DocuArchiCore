# Alcance

## Incluye

- Endpoint existente `POST api/GestionCorrespondencia/respuestas/contexto-historico`.
- Reutilizacion de controller, service, DTOs y repository existentes.
- Contrato estable para tool calling.
- Trazabilidad por `sourceId`, `stableSourceId` y `fragmentId` cuando aplique.
- `sourceCoverage`, limites y advertencias obligatorias.
- Parametrizacion segura de consultas por lista de ids.
- Pruebas unitarias/focales y E2E estatico de contrato.

## No Incluye

- Backfill.
- Reindexacion.
- Reconciliacion.
- Reintentos.
- OCR online.
- Extraccion documental online.
- Lectura de documentos fisicos durante la request.
- Devolucion de bytes, paths fisicos o URLs temporales por defecto.

