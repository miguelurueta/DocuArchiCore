# Documento Tecnico Frontend

## No Aplica Consumo Directo

SCRUM-306 no entrega endpoints para frontend.

El frontend no debe:

- Encolar jobs OCR directamente.
- Ejecutar worker OCR.
- Consultar reportes operativos internos.
- Recibir rutas fisicas internas.

## Futuro Consumo Correcto

Cuando Document Processing exponga API publica, frontend debera consumir endpoints seguros como:

- `POST /api/document-processing/jobs`
- `GET /api/document-processing/jobs/{jobId}`
- `GET /api/document-processing/jobs/{jobId}/artifacts`

Campos seguros esperados:

| Campo | Uso UI |
|---|---|
| `jobId` | Seguimiento de proceso. |
| `status` | Estado visual. |
| `progress` | Indicador de avance si existe. |
| `message` | Mensaje seguro al usuario. |
| `errorCode` | Manejo funcional de error. |

## Restriccion

`InputFilePath`, `artifact_path`, paths Windows/UNC/Unix y logs tecnicos no deben llegar a UI.

