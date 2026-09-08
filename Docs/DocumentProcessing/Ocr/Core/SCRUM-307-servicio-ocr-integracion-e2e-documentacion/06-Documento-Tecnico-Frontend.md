# Documento Tecnico Frontend

## Objetivo

Consumir Document Processing sin llamar OCR directamente.

## Flujo Frontend

| Paso | Accion | Endpoint | Guarda |
|---|---|---|---|
| 1 | Si archivo nuevo, subir por chunk existente | `/api/gestor-documental/almacenamiento/upload-temporal/*` | `rutaTemporalId`, `archivoTemporalId` |
| 2 | Crear job Document Processing | `POST /api/document-processing/jobs` | `jobId`, `statusUrl` |
| 3 | Consultar estado | `GET /api/document-processing/jobs/{jobId}` | `status`, `artifacts` |

## Campos

| Campo | Tipo | Obligatorio | Fuente |
|---|---|---|---|
| `source` | string | si | UI/modulo |
| `rutaTemporalId` | string | si para temporary-upload | upload chunk |
| `archivoTemporalId` | string | si para temporary-upload | upload chunk |
| `storedDocument.gabinete` | string | si para stored-document | dominio |
| `storedDocument.idDocumento` | number | si para stored-document | dominio |
| `filePath` | string | solo interno | backend/batch |

## Estados UI

- `queued`: mostrar pendiente/procesando.
- `processing`: mostrar progreso indeterminado.
- `ready`: mostrar artefactos disponibles.
- `low_quality`: mostrar alerta de revision.
- `failed`: mostrar error funcional.
- `unsupported`: informar formato no soportado.

## Restricciones

- Frontend no envia rutas fisicas salvo herramientas internas autorizadas.
- Frontend no decide OCR vs Office.
- Frontend no muestra rutas de artefactos.
