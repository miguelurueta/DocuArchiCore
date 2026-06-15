# Uso Del Comando

## Por Ruta De Archivo

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- Docs/Architecture/Core/Prompts/PROMPT-X.md -NonInteractive
```

## Por SCRUM

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- SCRUM-276 -NonInteractive
```

El modo SCRUM busca prompts relacionados en:

```text
Docs/Architecture/Core/Prompts
```

Si no encuentra uno unico, exige ruta explicita.

## Reporte JSON

```text
Tools/jira-open/.opsxj/reports/prompt-review-report.json
```

## Ejemplo De Salida

```text
PASS prompt-review
Prompt: <path>
Skill: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
Findings: 0 blockers, 0 major, 0 minor, 1 info
```

## Limitaciones

- Es validacion textual, no semantica completa.
- No reemplaza revision arquitectonica de implementacion.
- No ejecuta build, tests ni E2E.
- No consulta Jira ni GitHub.
