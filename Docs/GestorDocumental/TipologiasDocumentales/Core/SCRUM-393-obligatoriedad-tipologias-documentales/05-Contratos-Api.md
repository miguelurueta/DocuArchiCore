# Contrato API

> Actualizacion SCRUM-408: las formas publicas V1/V2 permanecen iguales. Para V2 con `contexto=RADICACION`, `tipoPlantillaTramite` es obligatorio y solo acepta `RADICACION ENTRANTE` o `RADICACION SALIENTE`. `GESTION_RESPUESTA` es un contexto explicito que exige `idTareaWf`; `idRutaWf` sigue siendo opcional y verificable.

`GET /api/gestor-documental/tipologias-documentales`, Bearer obligatorio, claim `defaulalias` obligatorio. Query común: `contexto` y parámetros del contexto; `versionContrato=2` opta por V2.

## Autenticación y autorización

Header `Authorization: Bearer <token>`. `[Authorize]` obligatorio. `defaulalias` selecciona la conexión; `defaulaliaswf` puede resolver Workflow y `usuarioid` solo aporta trazabilidad. Ningún alias se acepta desde query/body.

## Request

No existe body. Query: `contexto` obligatorio; identificadores según contexto; `tipoPlantillaTramite` define entrada/salida; `versionContrato` opcional, valor 2 habilita V2.

V2 success:

```json
{"success":true,"message":"YES","data":{"requiereTipologia":true,"contextoSolicitado":"RADICACION","contextoResuelto":"RADICACION","fuenteConfiguracion":"RA_DIG_CONFIG_DIGITALIZACION","tipologias":[{"id":85,"descripcion":"Derecho De Petición","obligatorio":true,"unico":true}]},"meta":{"status":"success","requestId":"...","total":1},"errors":[]}
```

Sin `versionContrato=2`, `data` continúa siendo `[ { "Id": 85, "Descripcion": "..." } ]`. Esto es intencional para compatibilidad.

Errores: 400 para claim/contexto/parámetros/resolución; 500 para `TIPDOC-DB-QUERY-FAILED`. Todos usan AppResponses, Code, UserMessage y requestId, sin SQL ni excepciones crudas.

## Codigos HTTP

## Codigos Funcionales

| HTTP | Código funcional | Escenario |
|---:|---|---|
| 200 | ninguno | datos o lista vacía válida |
| 400 | `TIPDOC-AUTH-ALIAS-REQUIRED` | falta alias del claim |
| 400 | `TIPDOC-VAL-CONTEXT-REQUIRED`, `TIPDOC-VAL-CONTEXT-INVALID` | contexto |
| 400 | `TIPDOC-VAL-PARAM-REQUIRED`, `TIPDOC-CTX-NOT-RESOLVED` | entrada/resolución |
| 500 | `TIPDOC-DB-QUERY-FAILED`, `TIPDOC-UNEXPECTED-ERROR` | infraestructura |

## Response de error

## Sanitizacion

```json
{"success":false,"message":"Consulta de tipologias fallida | code=TIPDOC-DB-QUERY-FAILED | requestId=...","data":null,"meta":{"status":"error","requestId":"...","total":0},"errors":[{"code":"TIPDOC-DB-QUERY-FAILED","userMessage":"No fue posible consultar las tipologias documentales"}]}
```

El factory elimina SQL, rutas, stack trace, tokens, passwords y connection strings antes de construir el contrato público.
