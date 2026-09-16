# Contratos API

## Método HTTP Y Ruta

`POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete`.

## Autenticación Y Claims

Bearer obligatorio mediante `[Authorize]`. Claims requeridos: `defaulalias` y `usuarioid`.

## Request

```json
{"tipo":"entrante","texto":"EMS","limite":20,"contexto":{}}
```

## Response

```json
{"success":true,"data":{"nombreCanonico":"remitente","items":[{"value":"EMSA","label":"EMSA"}],"hasMore":false},"errors":[],"meta":{"status":"ok","requestId":"...","responseVersion":"1.0"}}
```

## Codigos HTTP

200 éxito/vacío; 400 validación, claim o campo/provider; 401 sin autenticación; 500 repository/inesperado.

## Codigos Funcionales

`CONSULTA_PREVIA_AUTOCOMPLETE_REQUEST_INVALIDO`, `CLAIM_REQUIRED`, `CAMPO_NO_PERMITIDO`, `NO_HABILITADO`, `REPOSITORY_ERROR` y `UNEXPECTED`.

## Compatibilidad

Contrato aditivo; no modifica Query ni el endpoint legacy.

## Sanitizacion

No expone SQL, conexión, rutas, JWT, stack trace ni secretos.
