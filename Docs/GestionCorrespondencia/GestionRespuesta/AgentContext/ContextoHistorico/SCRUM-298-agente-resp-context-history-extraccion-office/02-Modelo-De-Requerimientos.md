# Modelo De Requerimientos

## Actores

- Operador interno de indexacion con permiso `gcor.ctxhist.index.operar`.
- Servicio administrativo `extraer-documentos`.
- Agente consumidor de fragmentos historicos.

## Precondiciones

- El documento esta registrado en `ra_context_history_document_index`.
- El archivo fisico se resuelve con el mecanismo existente de gabinete/ruta.
- El lote administrativo respeta alias, usuario, limites, `force/reason` y `dryRun`.

## Reglas

- `.docx` con texto usable debe terminar `ready` y generar fragmentos.
- `.xlsx` debe leer valores visibles de celdas con limites.
- `.doc` solo puede convertirse si `EnableLegacyDocConversion=true` y `LibreOfficeExecutablePath` existe.
- `.doc` sin LibreOffice configurado termina `unsupported` con `CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE`.
- Si el texto extraido es corrupto o insuficiente, el documento termina `pending_ocr`.
- Estados no consumibles limpian fragmentos previos.

## Criterios De Aceptacion

- No se ejecutan macros ni objetos embebidos.
- No se exponen paths fisicos, paths temporales, bytes ni texto completo por API.
- El endpoint `extraer-documentos` conserva su contrato.
- El lote continua aunque un documento Office falle.
- Build y pruebas focales pasan.
