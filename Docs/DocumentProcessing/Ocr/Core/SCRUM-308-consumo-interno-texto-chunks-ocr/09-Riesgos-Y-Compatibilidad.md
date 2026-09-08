# Riesgos Y Compatibilidad

| Riesgo | Mitigacion |
|---|---|
| Consumidores internos leen texto incompleto desde chunks. | `plain_text.txt` sigue siendo fuente canonica; chunks son fallback. |
| Overlap duplica texto reconstruido. | Reconstruccion usa `char_start`/`char_end` y omite overlap. |
| Path traversal desde `relative_path`. | Se normaliza ruta y se valida que permanezca bajo root configurado. |
| Consulta pesada por OCR grande. | Chunks se leen paginados con `Limit`/`Offset`; no se usa `GROUP_CONCAT`. |
| Exposicion accidental a frontend. | No se crea API publica ni DTO HTTP. |
| Cambio de interfaz `IOcrTextChunkRepository`. | Se conserva `ListByOcrJobAsync`; solo se agregan metodos nuevos. |

Compatibilidad:

- No cambia contratos HTTP.
- No cambia tablas.
- No requiere migracion SQL.
- Reutiliza `ra_docproc_job`, `ra_ocr_artifact` y `ra_ocr_text_chunk` existentes.

