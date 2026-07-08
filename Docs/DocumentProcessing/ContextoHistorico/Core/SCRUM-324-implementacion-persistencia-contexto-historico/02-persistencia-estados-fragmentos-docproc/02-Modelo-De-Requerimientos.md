# Modelo De Requerimientos

## Actores

- Servicio de Contexto Historico.
- Servicio Document Processing.
- Repositorios de `ra_context_history_*`.
- Operador tecnico que valida evidencia SQL.

## Reglas De Negocio

| Regla | Descripcion |
|---|---|
| R1 | Solo `ready` con texto aceptado puede crear fragmentos. |
| R2 | `pending_dependency`, `pending_ocr`, `low_quality`, `unsupported`, `failed`, `cancelled` y `skipped_duplicate` no crean fragmentos. |
| R3 | `warning` se persiste como `low_quality`. |
| R4 | `fragment_hash` evita duplicados en reprocesos. |
| R5 | Eventos no deben incluir contenido documental completo ni secretos. |

## Precondiciones

- Existe `ra_context_history_document_index` con `stable_source_id`.
- Existe resultado Document Processing con `operationId` y `stableSourceId`.
- Existe alias de base de datos valido.

## Postcondiciones

- `extraction_status` queda mapeado.
- Fragmentos validos tienen `stable_source_hash` y `fragment_hash`.
- Eventos operativos quedan consultables por `operation_id`.

## Fuera De Alcance

- Crear controller/API publica.
- Cambiar DDL.
- Borrar fragmentos previos como politica general de reproceso.
