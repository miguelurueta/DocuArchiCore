## Why

SCRUM-262 implementa el primer bloque operativo del roadmap multi-repo: `workspace:bootstrap` y `workspace:doctor`.

Hoy un desarrollador puede clonar `DocuArchiCore`, pero el workspace backend no queda necesariamente funcional porque la solucion depende de repos hermanos declarados fuera del repo coordinador. Esto genera fallos de referencias, confusion entre `DocuArchiCore` y `DocuArchi.Api`, diagnosticos manuales y dependencia de conocimiento tribal.

Ya existen las bases que este cambio debe consumir:

- `openspec/context/repo-catalog.json` como fuente de verdad de repos.
- `Tools/jira-open/workspace-guard.ps1` como guard arquitectonico.
- Gates CLI de SCRUM-261 para `orchestrate:new`, `orchestrate:publish` y `orchestrate:archive`.

## What Changes

- Agregar `opsxj:workspace:bootstrap` para materializar de forma segura los repos requeridos por `repo-catalog.json`.
- Agregar `opsxj:workspace:doctor` para diagnosticar la salud del workspace sin modificar repos.
- Generar reportes JSON en `Tools/jira-open/.opsxj/reports/`.
- Ejecutar `workspace:guard` desde doctor en modo advisory.
- Soportar modos `FULL`, `PARTIAL` y `CATALOG_ONLY`.
- Mantener `DocuArchiCore.Web` como opcional y no clonado por defecto.
- Agregar pruebas PowerShell con repos temporales/locales, sin clonar GitHub real.
- Documentar el flujo tecnico en `Docs/Architecture/MultiRepo/SCRUM-262-Workspace-Bootstrap-Doctor.md`.
- Actualizar la auditoria multi-repo con la decision operativa.

## Non-Goals

- No implementar `opsxj:api:run`; queda para Prompt 5.
- No implementar scanner enterprise de secretos ni baseline avanzada; queda para Prompt 7 / Prompt 2C.
- No agregar enforcement CI/Codespaces obligatorio; queda para Prompt 2D.
- No limpiar, borrar ni mover clones historicos; queda para Prompt 8.
- No implementar reconstruccion enterprise completa como orquestador final; queda para Prompt 9.
- No modificar `.sln`, `.csproj` productivos, controllers, DTOs, modelos ni servicios de negocio salvo que una validacion demuestre una incompatibilidad real.

## Capabilities

### New Capabilities

- `jira-scrum-262`: Workspace bootstrap and doctor for the DocuArchi multi-repo backend workspace.

### Modified Capabilities

- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-262
- OpenSpec change path: `openspec/changes/scrum-262-implementacion-workspace-doctor/`
- Primary repo: `DocuArchiCore`
- Primary tooling: `Tools/jira-open`
- Context:
  - `openspec/context/repo-catalog.json`
  - `openspec/context/workspace-guard-baseline.json`
  - `Docs/Architecture/MultiRepo/Prompts/PROMPT-04-implementar-workspace-bootstrap-y-workspace-doctor.md`
  - `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`
