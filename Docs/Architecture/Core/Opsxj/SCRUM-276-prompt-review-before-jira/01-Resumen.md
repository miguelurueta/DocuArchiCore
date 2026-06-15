# SCRUM-276 - Prompt Review Before Jira

## Objetivo

Agregar `opsxj:prompt-review` como validador local y deterministico para revisar prompts arquitectonicos antes de llevarlos a Jira.

## Alcance

- Tooling OPSXJ en `Tools/jira-open`.
- Validacion de prompts `.md` y `.txt`.
- Reporte humano en consola.
- Reporte JSON en `Tools/jira-open/.opsxj/reports/prompt-review-report.json`.
- Pruebas automatizadas del comando.

## Fuera De Alcance

- No consulta Jira.
- No consulta GitHub.
- No modifica el prompt evaluado.
- No ejecuta build, tests de producto ni E2E.
- No revisa codigo implementado.

## Resultado

El comando clasifica hallazgos como `BLOCKER`, `MAJOR`, `MINOR` e `INFO`.

Exit codes:

```text
0 = sin BLOCKER
1 = hay BLOCKER
2 = error operativo
```
