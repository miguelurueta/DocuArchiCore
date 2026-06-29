# Modelo De Requerimientos

## Actores

- `Document Processing`: consumidor interno que selecciona OCR cuando aplique.
- `OCR interno`: resuelve configuracion y prepara trazabilidad.
- `Operador tecnico`: administra seed/perfiles en base de datos.

## Precondiciones

- Existe `defaultDbAlias` valido.
- El documento ya fue resuelto por Document Processing con `operationId` y `stableSourceId`.
- Las tablas `ra_ocr_*` fueron aplicadas.

## Reglas

- Si no existe perfil DB activo compatible, se usa fallback `RespuestaHistoricalOcrOptions`.
- Si el perfil existe pero su motor no esta activo, se usa fallback.
- La configuracion efectiva debe serializarse en `selected_config_json`.
- Los paths de binarios permanecen en appsettings/env como fallback seguro.
- Office no se trata como OCR.

## Criterios De Aceptacion

- Resolver DB activo retorna `UsedFallback=false`.
- Sin perfil DB retorna `UsedFallback=true`.
- Perfil solicitado no activo no se usa.
- Politica PDF/PDF-A queda en snapshot.
- Job preparado persiste snapshot sin ejecutar OCR.
