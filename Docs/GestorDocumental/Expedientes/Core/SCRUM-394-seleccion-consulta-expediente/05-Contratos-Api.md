# Contratos API

Todos requieren `Authorization: Bearer <JWT>`.

| Método | Ruta | Request | Response |
|---|---|---|---|
| POST | `/api/gestion-expedientes/search` | texto, limit, offset, flags | `AppResponses<PagedResultDto<ExpedienteSearchResultDto>>` |
| GET | `/api/gestion-expedientes/{idExpediente}` | path id | `AppResponses<ExpedienteDetalleDto>` |
| POST | `/api/gestion-expedientes/{idExpediente}/validar-seleccion` | módulo y operación | `AppResponses<ValidarSeleccionExpedienteResponseDto>` |
| GET | `/api/gestion-expedientes/capabilities` | ninguno | `AppResponses<ExpedienteCapabilitiesDto>` |

Errores contienen código estable, mensaje de usuario sanitizado y `meta.requestId`. HTTP esperados: 200, 400, 401, 403, 404 y 500 controlado.

## Autenticación y Claims
Autenticación JWT obligatoria; claim `defaulalias` resuelve la base confiable.
## Codigos HTTP
200 éxito; 400 validación; 401/403 seguridad; 404 inexistente; 500 inesperado sanitizado.
## Codigos Funcionales
`EXPEDIENTE_SEARCH_TEXT_REQUIRED`, `EXPEDIENTE_ID_INVALID`, `EXPEDIENTE_NOT_FOUND`, `EXPEDIENTE_MODULE_INVALID`, `EXPEDIENTE_SEARCH_FAILED`, `EXPEDIENTE_READ_FAILED`.
## Compatibilidad
El endpoint legacy de PlantillaRadicado permanece disponible.
## Sanitizacion
No expone SQL, stack traces, tokens, conexiones ni contenido documental.
# Campos aditivos para controles

Cada elemento de búsqueda expone `id: number`, `value: string`, `label: string` y `disabled: boolean`, además de los campos de dominio existentes. `value` corresponde al identificador único del expediente convertido a texto; no usa `codigoUnico`, porque este puede repetirse.
