# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia contratos HTTP.
- No cambia DTOs publicos.
- No cambia tablas.
- Reutiliza `ra_ocr_job` y `ra_ocr_artifact`.
- Mantiene `DapperCrudEngine + QueryOptions`.

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Motor OCR real aun no esta conectado al worker. | `IOcrJobProcessor` desacopla el motor; `OcrDeferredJobProcessor` falla con codigo controlado. |
| `Priority` no se persiste porque `ra_ocr_job` no tiene columna. | Documentado como preparacion interna; seleccion actual por `created_at/id`. |
| `UpdateDynamicWithValidationAsync` no soporta `status IN` en update. | Toma atomica por `id + status` con igualdad. |
| Reportes internos podrian exponer paths si se publican sin filtro superior. | SCRUM-306 no crea API; futura API debe mapear descriptores seguros. |

