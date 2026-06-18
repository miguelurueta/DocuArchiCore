# SCRUM-284 - Validation Evidence Gate OPSXJ

## Objetivo

SCRUM-284 agrega una garantia end-to-end local opcional para `opsxj:orchestrate:publish` sin volver pesado el flujo default.

El comando normal permanece liviano:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive
```

El modo estricto es explicito:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive -RequireValidationEvidence
```

## Principio

`orchestrate:publish` no ejecuta `dotnet build` ni `opsxj:api:run`. El build/API puede ser costoso y depende del contexto local. El publish estricto solo verifica evidencia existente y bloquea cuando falta evidencia compatible con `PR Composition Strategy.Validation Mode`.

## Registro De Evidencia

La evidencia se registra con un comando explicito:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:validation:evidence -- -IssueKey SCRUM-XXX -Type dotnet_build -Scope full_reconstruct -Status PASS
```

Tipos soportados:

- `workspace_guard`
- `dotnet_build`
- `api_run`

Scopes soportados:

- `changed_only`
- `repo_build`
- `full_reconstruct`
- `swagger_validate`

Estados soportados:

- `PASS`
- `FAIL`

## Archivo

OPSXJ guarda la evidencia en:

```text
Tools/jira-open/.opsxj/reports/validation-evidence.json
```

Formato:

```json
{
  "schemaVersion": 1,
  "generatedAtUtc": "2026-06-18T00:00:00Z",
  "issueKey": "SCRUM-XXX",
  "changeName": "scrum-xxx-example",
  "commitSha": "HEAD_SHA_AT_EVIDENCE_TIME",
  "checks": [
    {
      "type": "dotnet_build",
      "scope": "full_reconstruct",
      "status": "PASS",
      "source": "manual",
      "generatedAtUtc": "2026-06-18T00:00:00Z",
      "commitSha": "HEAD_SHA_AT_EVIDENCE_TIME"
    }
  ]
}
```

`commitSha` se captura con `git rev-parse HEAD`. La evidencia de build/API se considera vigente si coincide con `HEAD`, o si el commit de evidencia es ancestro de `HEAD` y desde ese commit solo se modifico `Tools/jira-open/.opsxj/reports/validation-evidence.json`. Esto permite commitear la evidencia sin volverla obsoleta inmediatamente.

## Mapeo Validation Mode

| Validation Mode | Evidencia requerida con `-RequireValidationEvidence` |
|---|---|
| `docs_only` | Ninguna evidencia build/API |
| `fast_check` | `workspace_guard` PASS con `changed_only` o superior |
| `repo_build` | `dotnet_build` PASS con `repo_build` o `full_reconstruct` |
| `architecture_guard` | `workspace_guard` PASS con `changed_only` o superior |
| `full_reconstruct` | `dotnet_build` PASS con `full_reconstruct` |

Si `sync.md` marca claramente `DocuArchi.Api` como `implementation_required`, `full_reconstruct` exige tambien:

```text
api_run swagger_validate PASS
```

## Status

`opsxj:orchestrate:status` reporta evidencia si existe, pero no bloquea ni ejecuta validaciones.

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XXX
npm.cmd --silent --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XXX -Output json
```

El JSON incluye `validationEvidence` con evidencia encontrada, requerida, faltante, fallida, desactualizada o inconsistente.

## Bloqueos

Con `-RequireValidationEvidence`, publish bloquea si:

- falta evidencia requerida;
- la evidencia esta en `FAIL`;
- `issueKey` o `changeName` no coinciden;
- el JSON es invalido;
- el scope no satisface el `Validation Mode`;
- la evidencia build/API esta desactualizada.

## No Alcance

- No cambia `orchestrate:new`.
- No cambia `orchestrate:archive`.
- No ejecuta build/API automaticamente.
- No introduce dependencias externas.
- No modifica Jira/GitHub desde el comando de evidencia.
