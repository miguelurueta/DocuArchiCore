# Contrato API

`POST /api/workflow/tareas/{idTarea}/terminaciones`

## Autenticación y claims

Requiere Bearer JWT. El servidor valida `IdUsuarioWorkflow` y usa `defaulaliaswf`; el cliente no envía alias ni usuario efectivo.

## Request

Request sin cambios:

```json
{ "tokenVersion": 2595, "idConector": 9 }
```

Respuesta Final aditiva:

## Response

```json
{
  "idTareaCerrada": 977,
  "idTareaSucesora": null,
  "idEstadoCreado": 2596,
  "tipo": "Final"
}
```

Normal conserva `idTareaSucesora` y además expone el alias neutral `idEstadoCreado`. El request rechaza campos como `tipo`, `operacion` o `reapertura`; la clasificación no es controlable por el cliente.

## Codigos HTTP

`200` completed/replayed; `400` request inválido; `401/403` autenticación/autorización; `404` tarea; `409` concurrencia/idempotencia/conector; `422` regla o configuración; `500/503` fallo inesperado/topología.

## Codigos Funcionales

Errores nuevos: `WORKFLOW_FINAL_ACTIVITY_MISSING` y `WORKFLOW_FINAL_ACTIVITY_AMBIGUOUS`, ambos sanitizados y con `requestId`.

## Compatibilidad y Sanitizacion

La ruta, request y estados HTTP previos se conservan. Los errores usan `Code`, `UserMessage` y `requestId`; no exponen SQL, conexiones, stack trace ni `ex.Message`.
