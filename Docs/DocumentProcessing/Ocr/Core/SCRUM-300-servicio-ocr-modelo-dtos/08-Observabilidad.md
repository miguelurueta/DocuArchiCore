# Observabilidad

## Logs Nuevos

`OcrConfigurationResolver` registra:

- `operationId`
- `stableSourceId`
- `profileKey`
- `provider`
- `usedFallback`
- `fallbackReason` cuando aplica

## Persistencia Auditable

`ra_ocr_job.selected_config_json` guarda el snapshot efectivo usado para preparar el job.

## Datos Prohibidos En Logs

- Tokens.
- Passwords.
- Connection strings.
- SQL sensible.
- Contenido documental.
- Texto OCR completo.
- Rutas fisicas si no son estrictamente necesarias.

## Consulta Operativa

```sql
SELECT id, operation_id, stable_source_id, provider, status, profile_config_id, created_at
FROM ra_ocr_job
WHERE operation_id = 'op-1'
ORDER BY created_at DESC;
```
