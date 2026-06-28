# SCRUM-303 - Documento frontend

## Uso

El frontend debe consumir un unico endpoint para poblar listas de tipologias documentales en carga de archivos. El selector debe enviar el contexto canonico en mayuscula.

## Mapeo de pantallas

| Pantalla | Contexto |
| --- | --- |
| Produccion de expediente | `PRODUCCION` |
| Radicacion de tramite | `RADICACION` |
| Workflow de tramite | `WORKFLOW` |
| Parametrizacion por serie | `TRD_SERIE` |
| Parametrizacion por subserie | `TRD_SUBSERIE` |
| Migracion documental | `MIGRACION` |

## Consideraciones

- Usar `data[].id` como identificador de `tipo_doc_series`.
- No persistir ni esperar `ID_TIPO_DOCUMENTAL_CHEQUEO`.
- Si `meta.status` es `empty`, mostrar el selector sin opciones.
- Si `success` es `false`, mostrar `message` y registrar `errors[].code` para soporte.
