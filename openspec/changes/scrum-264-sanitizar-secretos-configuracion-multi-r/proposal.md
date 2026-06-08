## Why

SCRUM-264 formaliza la gobernanza de configuracion y secretos del workspace multi-repo DocuArchi. Hoy existen archivos de configuracion, scripts, ejemplos y documentacion con marcadores o valores sensibles mezclados con configuracion local. Esto dificulta onboarding, Codespaces, CI y validacion local de `DocuArchi.Api`, y permite que nuevos secretos entren al repositorio sin una fuente de verdad ni baseline controlado.

El objetivo no es hacer una rotacion de secretos ni limpiar todo el historico en un solo paso. El objetivo es crear una base incremental y verificable para que la configuracion quede catalogada, los ejemplos sean seguros, la deuda historica quede baselineada y `workspace:guard strict -ChangedOnly` bloquee secretos nuevos.

## What Changes

- Crear `openspec/context/config-catalog.json` como fuente de verdad de claves de configuracion.
- Crear o actualizar templates/examples seguros, sin secretos reales.
- Asegurar que configuracion local sensible quede ignorada por Git (`.env.local`, `appsettings.Local.json` y equivalentes definidos).
- Crear `openspec/context/workspace-secrets-baseline.json` si el inventario detecta deuda historica que no se limpia en este cambio.
- Extender `opsxj:workspace:guard` para detectar secretos nuevos en `strict -ChangedOnly`, respetando baseline vigente y sin imprimir valores.
- Integrar validacion de configuracion en `workspace:doctor` de forma compatible con el comando existente, sin romper workspaces parciales.
- Generar reportes machine-readable en `Tools/jira-open/.opsxj/reports/`.
- Documentar User Secrets, variables de entorno, Codespaces Secrets, baseline y troubleshooting.

## Non-Goals

- No activar enforcement obligatorio nuevo en CI/Codespaces; ese alcance pertenece al Prompt 2D.
- No implementar bootstrap/doctor completo; SCRUM-262 ya provee la base y este cambio solo integra configuracion donde aplique.
- No implementar ni modificar `opsxj:api:run`; SCRUM-263 ya cubre lifecycle API/Swagger.
- No limpiar clones, worktrees o carpetas historicas; pertenece al Prompt 8.
- No reconstruir workspace desde Git; pertenece al Prompt 9.
- No rotar secretos reales desde codigo ni documentacion.
- No imprimir valores secretos completos en salidas humanas, JSON, logs o reportes.
- No modificar controllers, DTOs, models, services, repositories productivos ni `.csproj` productivos salvo evidencia estrictamente necesaria para User Secrets.

## Capabilities

### New Capabilities

- `jira-scrum-264`: Gobernanza incremental de configuracion y secretos multi-repo.

### Modified Capabilities

- `workspace-guard`: debe bloquear secretos nuevos en modo `strict -ChangedOnly` y respetar baseline de secretos.
- `workspace-doctor`: debe validar catalogo/configuracion cuando exista el soporte, sin exponer valores.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-264
- OpenSpec change path: `openspec/changes/scrum-264-sanitizar-secretos-configuracion-multi-r/`
- Fuente tecnica base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-07-sanitizar-secretos-y-configuracion-local-multi-repo.md`
- Documento base: `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`
- Repos satelite: validacion/inventario solamente salvo que se detecte un secreto versionado que deba reemplazarse por placeholder/template y quede documentado en `sync.md`.
