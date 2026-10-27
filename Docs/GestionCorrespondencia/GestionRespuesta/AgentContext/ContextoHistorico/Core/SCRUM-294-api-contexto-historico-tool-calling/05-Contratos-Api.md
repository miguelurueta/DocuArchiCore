# Contratos API

## Endpoint

- Metodo: `POST`
- Ruta: `api/GestionCorrespondencia/respuestas/contexto-historico`
- Controller: `RespuestaHistoricalContextController`
- Auth: Bearer token con claims `defaulalias` y `usuarioid`
- Header: `X-Request-Id` opcional

Actualización compatible SCRUM-430: con el flag habilitado se exige además `IdUsuarioDa` y acceso documental vigente. El flag está deshabilitado por defecto. El [documento canónico](../../../../../../Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Contexto-Historico-ToolCalling.md) describe el contrato vigente; los cambios y evidencias propios se mantienen en [SCRUM-430](../../../Core/SCRUM-430-agentcontext-contrato-transversal/README.md).

## Request

Ver documento canonico `API-Contexto-Historico-ToolCalling.md`.

## Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "RequestId": "req-294",
    "ContextStatus": "ready",
    "Clasificacion": { "PosibleMalaClasificacion": false },
    "Fuentes": [],
    "Respuestas": [],
    "Documentos": [],
    "DatosFaltantes": [],
    "Warnings": [],
    "Limits": {},
    "SourceCoverage": {}
  },
  "meta": { "Status": "ready", "RequestId": "req-294" },
  "errors": []
}
```

Ejemplo abreviado: la API conserva PascalCase dentro de `data`; corregir el casing de este documento no renombra campos del runtime. `data.AgentContext` se omite con el flag apagado; al habilitarlo añade el envelope `agent-context-v1` con campos internos camelCase. El contrato detallado de la extensión está en [SCRUM-430/05-Contratos-Api](../../../Core/SCRUM-430-agentcontext-contrato-transversal/05-Contratos-Api.md).

## Estados

- `ready`: contexto preparado suficiente.
- `partial`: contexto incompleto, pendiente, unsupported o failed interno.
- `empty`: no hay resultados preparados.
- `stale`: read model indica desactualizacion.

## Error Funcional

Incluye `errors[].Code`, `errors[].UserMessage`, `meta.RequestId` y `meta.Status`. SCRUM-430 conserva el significado de `message` y añade diagnóstico sanitizado en `meta.Metadata`: `Stage`, `Operation`, `TechnicalDetail` y `TechnicalCode` cuando la causa es verificable. No expone mensajes crudos del proveedor. HTTP observado: 200 para éxito, 400 para validación o fallo de servicio y 401 sin autenticación; no se añade política 403. El 500 declarado en Swagger no sustituye el 400 efectivo del controlador ante `success=false`.
