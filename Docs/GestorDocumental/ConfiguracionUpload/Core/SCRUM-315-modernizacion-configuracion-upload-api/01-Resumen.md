# SCRUM-315 - Modernizacion Configuracion Upload API

## Objetivo

Corregir el endpoint `GET /api/gestor-documental/configuracion-upload?nameProceso=CORRESPO` para que retorne campos poblados y modernizar su contrato sin cambiar el request usado por frontend.

## Causa raiz

La API antigua exponia `RaConfiguracionUploadModel` como contrato publico y dependia del mapeo de columnas de persistencia. En ambiente real la fila se encontraba, pero las propiedades salian `null`, lo que apunta a proyeccion/mapeo insuficiente entre columnas `UPPER_SNAKE_CASE` y propiedades PascalCase.

## Repos Impactados

- `DocuArchi.Api`: controller HTTP.
- `MiApp.DTOs`: DTO publico `ConfiguracionUploadResponseDto`.
- `MiApp.Services`: service retorna DTO publico y mapea desde modelo interno.
- `MiApp.Repository`: repository usa `DapperCrudEngine + QueryOptions` con aliases explicitos.
- `DocuArchiCore`: tests, E2E, OpenSpec y documentacion.

## Compatibilidad

Frontend no cambia request, ruta, query param ni uso de JWT. La respuesta conserva `AppResponses<T>` y cambia el tipo interno de `data` a DTO publico estable.
