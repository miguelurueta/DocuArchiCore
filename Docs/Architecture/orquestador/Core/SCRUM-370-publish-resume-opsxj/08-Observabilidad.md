# Salida de operación

`-Resume -Output json` entrega una estructura estable para el operador:

```json
{
  "status": "pending",
  "nextAction": "Resolve the reported dependency/CI state and run opsxj:orchestrate:publish -Resume.",
  "repos": [{ "repo": "MiApp.Services", "prState": "waiting_dependencies" }]
}
```

No se registran secretos ni cuerpos de solicitudes remotas.

## Campos de log

- `requestId`: no_aplica HTTP; se usa `flowRunId` como correlación.
- `fase`: reconcile, dependency, CI, merge y projection.
- `error`: `errorCode` seguro y `nextAction`, sin excepción cruda.
- `log`: evento estructurado `orchestrate_publish_resume_transition`.
