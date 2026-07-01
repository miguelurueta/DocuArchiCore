# Documento Tecnico Frontend

SCRUM-308 no agrega endpoint para frontend.

## Alcance Para UI

No hay cambio directo de UI. El frontend debe seguir consumiendo el estado Document Processing existente:

- `POST /api/document-processing/jobs`
- `GET /api/document-processing/jobs/{jobId}`

El texto OCR completo y chunks son contrato interno backend. Frontend no debe enviar `ocrJobId` ni leer `ra_ocr_*`.

## Reglas Para Frontend

| Tema | Regla |
|---|---|
| API nueva | No aplica. |
| Formulario nuevo | No aplica. |
| Campo nuevo | No aplica. |
| Seguridad | No se expone texto OCR por HTTP en este SCRUM. |
| Estados UI | Usar los estados existentes de Document Processing: `queued`, `processing`, `ready`, `failed`, `low_quality`. |

Si en un SCRUM futuro se decide exponer texto OCR a UI, debe crearse un contrato HTTP independiente con permisos, limites de paginacion, sanitizacion y `AppResponses`.

