# Contratos Api

## Autenticacion

No aplica a endpoint HTTP. El flujo usa credenciales existentes de GitHub/Jira/OpenSpec CLI.

## Claim

No aplica claim JWT. Para GitHub se usan tokens configurados en el entorno del tooling.

## Request

Comandos CLI:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- <ISSUE-KEY>
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- <ISSUE-KEY> -NonInteractive
```

## Response

Salida humana por consola. Para `status -Output json`, el response incluye:

```json
{
  "issueKey": "SCRUM-344",
  "changeName": "scrum-344-actualizacion-orchestador-fjujo",
  "lifecycle": "active|archived|missing",
  "archivePath": "",
  "status": "PASS|WARN|BLOCKED|NOT_STARTED"
}
```

## Codigos HTTP

No aplica. No hay endpoint.

## Codigos Funcionales

- `PASS`
- `WARN`
- `BLOCKED`
- `NOT_STARTED`
- `active`
- `archived`
- `missing`

## Compatibilidad

La salida textual agrega lineas, pero mantiene comandos y parametros existentes.

## Sanitizacion

No se imprimen tokens. Las rutas locales y PR URLs pueden aparecer como evidencia operativa.
