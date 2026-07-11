# Contratos API

## Endpoint existente

`POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1`

Controller:

`DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs`

## Request

El request conserva los campos actuales. `tipoModuloRadicacion` puede seguir llegando por query string y/o en el request canonico interno para compatibilidad.

Regla contractual aclarada:

- `tipoModuloRadicacion` no es fuente canonica para decidir insercion en `ra_rad_estados_modulo_radicacion`.
- La fuente canonica es `tipo_doc_entrante.util_tipo_modulo_envio`, resuelta por backend desde el tipo documental/tramite.
- `tipoModuloRadicacion` solo opera como fallback si backend no resuelve `util_tipo_modulo_envio` valido.

## Response

No cambia el response publico existente de `AppResponses<RegistrarRadicacionEntranteResponseDto>`.

## Errores

No se agregan errores publicos nuevos. Los errores del flujo deben mantener el patron existente:

- `requestId` cuando aplique.
- `Code` cuando aplique.
- `UserMessage` o mensaje funcional sanitizado.

No se deben exponer JWT, connection strings, SQL sensible ni contenido documental.
