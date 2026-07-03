# Funciones

## `DocumentProcessingService.SelectProcessor`

Entrada: extension de archivo.

Retorno: `OCR`, `OFFICE` o `UNSUPPORTED`.

Errores: no lanza; extensiones no conocidas retornan `UNSUPPORTED`.

## `PhysicalPathDocumentProcessingSourceResolver.ResolveAsync`

Entrada: `DocumentProcessingCreateRequest`.

Retorno: `DocumentProcessingSourceResolution`.

Errores controlados:

- `DOCPROC_PHYSICAL_PATH_REQUIRED`
- `DOCPROC_PHYSICAL_PATH_NOT_ROOTED`
- `DOCPROC_PHYSICAL_PATH_INVALID`
- `DOCPROC_PHYSICAL_PATH_OUTSIDE_ROOT`
- `DOCPROC_PHYSICAL_PATH_NOT_FOUND`

## `StoredDocumentDocumentProcessingResolver.ResolveAsync`

Entrada: `StoredDocumentReference`, alias DB y `usuarioId`.

Retorno: ruta segura y metadata para Document Processing.

Errores controlados:

- `DOCPROC_USER_REQUIRED`
- `DOCPROC_STORED_REFERENCE_INVALID`
- `DOCPROC_STORED_DOCUMENT_NOT_FOUND`
- `DOCPROC_STORED_LOCATION_INVALID`
- `DOCPROC_STORED_FILE_NOT_FOUND`
