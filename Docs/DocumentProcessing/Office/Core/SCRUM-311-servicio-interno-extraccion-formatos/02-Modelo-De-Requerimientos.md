# Modelo de requerimientos

## Requisitos funcionales

- `IOfficeExtractionService` debe recibir `OfficeExtractionRequest` con `OperationId`, `StableSourceId`, `InputFilePath`, `FileExtension`, `DefaultDbAlias` y usuario.
- Debe resolver configuracion Office con `IOfficeConfigurationResolver`.
- Debe persistir `ra_office_job` antes de extraer texto.
- Debe extraer texto sin ejecutar macros.
- Debe marcar `ready` solo si la evaluacion de calidad pasa.
- Debe guardar texto completo solo en archivo fisico interno y chunks Office.

## Requisitos no funcionales

- No registrar contenido documental completo en logs.
- No mezclar resultados Office con `ra_ocr_*`.
- Usar repositorios existentes basados en `DapperCrudEngine` y `QueryOptions`.
- Registrar observabilidad con `requestId`, `usuarioId`, `operationId`, `stableSourceId`, extension, provider, duracion y estado.

## Criterios de aceptacion

- `.docx` extrae texto con proveedor directo.
- `.xlsx` extrae texto y reporta hojas.
- `.txt`, `.csv`, `.tsv` extraen texto con encoding controlado.
- `.doc` sin LibreOffice retorna `converter_unavailable`.
- Texto vacio retorna `low_quality`.
- El flujo exitoso crea job, artifact fisico y chunks Office.
