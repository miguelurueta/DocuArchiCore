# Contratos API — no_aplica

No se expone una API HTTP ni se modifica controller, Swagger, `AppResponses<T>`, DTO o contrato frontend.

El contrato relevante es CLI/JSON:

```powershell
opsxj.ps1 orchestrate:publish SCRUM-370 -Resume -Output json
```

La salida contiene `flowRunId`, `status`, `nextAction`, `durationMs` y, por repo, acción, estado de PR, URL, SHA y código seguro.

## Autenticacion y Claim

No aplica Bearer ni Claim de API. La autenticación se resuelve mediante token/CLI de GitHub fuera del JSON y nunca se registra.

## Request

No aplica request HTTP. Entrada CLI: issue, `-Resume`, `-AutoMerge` y opcional `-Output json`.

## Response y Codigos HTTP

No aplica response ni Codigos HTTP de API. GitHub se consume internamente; sus respuestas se normalizan antes de llegar al operador.

## Codigos Funcionales

`OPSXJ_STATE_*`, `OPSXJ_GITHUB_*`, `OPSXJ_VALIDATION_RERUN_UNAVAILABLE` y `OPSXJ_AUTOMERGE_CHECKS_NOT_PASSED`.

## Compatibilidad y Sanitizacion

`sync.md` conserva columnas; los campos JSON son aditivos. Sanitizacion elimina tokens, payloads, SQL, rutas sensibles y excepciones crudas.
