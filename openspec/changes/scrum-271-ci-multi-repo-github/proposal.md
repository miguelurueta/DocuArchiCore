## Why

El backend de DocuArchiCore se construye desde un workspace multi-repo. Un cambio en un repo satelite puede romper el build integrado aunque el repo individual parezca correcto. Ya se presento una desalineacion real durante restauracion por repos hermanos y `ProjectReference` faltantes.

Se necesita que GitHub valide el workspace reconstruido desde Git como fuente de verdad antes de permitir merges en repos backend criticos.

## What Changes

- Crear un workflow reusable central en `DocuArchiCore` para reconstruir el workspace multi-repo y compilar `DocuArchiCore.sln`.
- Crear un workflow caller para `DocuArchiCore`.
- Crear una plantilla caller para repos satelite.
- Documentar configuracion de `MULTIREPO_READ_TOKEN`, branch protection, pruebas reales y troubleshooting.
- Publicar artifacts de diagnostico de OPSXJ y test results cuando existan.
- Dejar fuera de alcance `Tools/e2e-agent` en esta fase para evitar fragilidad inicial del gate obligatorio.

## Capabilities

### New Capabilities

- `jira-scrum-271`: CI multi-repo backend con GitHub Actions, reusable workflow, callers, build integrado y branch protection.

### Modified Capabilities

- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-271
- Coordinator change path: `openspec/changes/scrum-271-ci-multi-repo-github/`
- Prompt fuente: `Docs/Architecture/Core/Prompts/PROMPT-MultiRepo-CI-GitHub-Actions.md`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`

## Repositories

Repos backend obligatorios que deben quedar cubiertos por el gate integrado:

- `DocuArchiCore`
- `DocuArchi.Api`
- `DocuArchiCore.Abstractions`
- `MiApp.DTOs`
- `MiApp.Models`
- `MiApp.Repository`
- `MiApp.Services`

La implementacion inicial se realiza en `DocuArchiCore`. Los repos satelite reciben caller workflow desde la plantilla documentada.

## Out Of Scope

- Ejecutar `Tools/e2e-agent`.
- Cambiar codigo funcional backend.
- Cambiar `ProjectReference`.
- Cambiar version de frameworks/proyectos.
- Crear secrets automaticamente.
- Activar branch protection automaticamente desde codigo.
- Hacer push o merge desde workflows.
