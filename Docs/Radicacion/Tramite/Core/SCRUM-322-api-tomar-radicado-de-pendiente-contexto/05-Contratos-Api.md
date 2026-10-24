> Corte posterior SCRUM-416: la política vigente separa módulos2/3, tarea nullable y pertenencia403. Ver [documentación propia416](../SCRUM-416-tomar-pendiente-modulos-2-y-3/README.md). Este documento conserva evidencia histórica322.

# Contratos API

## POST `/api/radicacion/pendientes/{idEstadoRadicado}/tomar`

Autenticacion: Bearer JWT.

Claims requeridos:

| Claim | Uso |
|---|---|
| `defaulalias` | Alias de datos de radicacion. |
| `usuarioid` | Usuario gestion autenticado. |
| `defaulaliaswf` | Necesario si backend debe crear workflow. |

Request:

```json
{
  "idTareaWorkflow": 670
}
```

`idTareaWorkflow` es opcional. Si no se envia, backend usa el valor persistido en la fila; si tampoco existe, intenta crear workflow.

Response success:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idEstadoRadicado": 1,
    "idRadicado": 551,
    "consecutivoRadicado": "2000466703307",
    "idTareaWorkflow": 670,
    "estadoAnterior": 1,
    "estadoActual": 0,
    "requiereGestionDocumental": true,
    "tieneTramiteDocumentalActivoEstado0": true,
    "destinoPostRegistro": "documentos",
    "contextoDocumental": {
      "idGabinete": 0,
      "nombreGabinete": "",
      "idTipoTramite": 1,
      "nombreTramite": "TUTELAS",
      "utilEstadoPendienteRad": true
    },
    "metadataOperativa": {
      "workflowFueCreado": false,
      "metaStatus": "ok",
      "durationMs": 12,
      "requestId": "0HNMS48U0M15O:00000005"
    }
  },
  "meta": {
    "status": "ok",
    "requestId": "0HNMS48U0M15O:00000005",
    "responseVersion": "1.0"
  },
  "errors": []
}
```

Errores funcionales:

| Codigo | HTTP | Escenario |
|---|---:|---|
| `RADICACION_TOMAR_PENDIENTE_CLAIM_INVALID` | 400 | `usuarioid` no numerico. |
| `RADICACION_TOMAR_PENDIENTE_NOT_FOUND` | 400 | Registro inexistente. |
| `RADICACION_TOMAR_PENDIENTE_FORBIDDEN` | 400 | Usuario/plantilla no coincide. |
| `RADICACION_TOMAR_PENDIENTE_ACTIVE_EXISTS` | 400 | Usuario ya tiene activo estado 0. |
| `RADICACION_TOMAR_PENDIENTE_ALREADY_ACTIVE` | 400 | Registro objetivo ya esta activo. |
| `RADICACION_TOMAR_PENDIENTE_INVALID_STATE` | 400 | Estado origen distinto de 1. |
| `RADICACION_TOMAR_PENDIENTE_WORKFLOW_ERROR` | 400 | No se pudo preparar workflow. |
| `RADICACION_TOMAR_PENDIENTE_CONCURRENCY` | 400 | Update no afecto exactamente una fila. |
