# Contrato API

`GET /api/gestor-documental/tipologias-documentales`, Bearer obligatorio, claim `defaulalias` obligatorio. Query común: `contexto` y parámetros del contexto; `versionContrato=2` opta por V2.

V2 success:

```json
{"success":true,"message":"YES","data":{"requiereTipologia":true,"contextoSolicitado":"RADICACION","contextoResuelto":"RADICACION","fuenteConfiguracion":"RA_DIG_CONFIG_DIGITALIZACION","tipologias":[{"id":85,"descripcion":"Derecho De Petición","obligatorio":true,"unico":true}]},"meta":{"status":"success","requestId":"...","total":1},"errors":[]}
```

Sin `versionContrato=2`, `data` continúa siendo `[ { "Id": 85, "Descripcion": "..." } ]`. Esto es intencional para compatibilidad.

Errores: 400 para claim/contexto/parámetros/resolución; 500 para `TIPDOC-DB-QUERY-FAILED`. Todos usan AppResponses, Code, UserMessage y requestId, sin SQL ni excepciones crudas.
