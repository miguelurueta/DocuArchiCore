## Why

El workspace backend DocuArchi conserva una estrategia multi-repo. Hoy ya existen piezas separadas para materializar, diagnosticar y validar el entorno (`workspace:bootstrap`, `workspace:doctor`, `workspace:hygiene`, `workspace:guard` y `api:run`), pero el flujo completo de reconstruccion desde un equipo nuevo sigue dependiendo de que el usuario conozca el orden correcto, los parametros seguros y las validaciones que debe ejecutar.

SCRUM-266 define la capa de reconstruccion operativa del workspace: un flujo repetible que parte del repo coordinador `DocuArchiCore`, consume `openspec/context/repo-catalog.json` como fuente de verdad y deja el workspace listo para desarrollo o entrega un diagnostico accionable.

## What Changes

- Refinar el cambio OpenSpec para implementar un orquestador de reconstruccion de workspace, no una API de negocio.
- Definir `opsxj:workspace:reconstruct` como wrapper opcional recomendado sobre comandos existentes.
- Reutilizar, sin duplicar reglas internas, los comandos:
  - `opsxj:workspace:hygiene`
  - `opsxj:workspace:bootstrap`
  - `opsxj:workspace:guard -- -Mode advisory`
  - `opsxj:workspace:doctor`
  - `opsxj:api:run -- -ValidateOnly -NoBrowser`
- Mantener `repo-catalog.json` como unica fuente de verdad de repos, rutas, remotos y materializacion.
- Documentar el flujo para Windows local, Codespaces y onboarding.
- Generar reporte de reconstruccion en `Tools/jira-open/.opsxj/reports/workspace-reconstruction-report.json`.

## Non-Goals

- No reimplementar internamente la logica de bootstrap, doctor, hygiene, guard ni api-run.
- No modificar repos satelite salvo evidencia tecnica de incompatibilidad real.
- No clonar `DocuArchiCore.Web` por defecto.
- No ejecutar `git pull` por defecto.
- No sobrescribir cambios locales.
- No introducir cambios de Controllers, Services, Repositories, DTOs o Models de negocio.

## Capabilities

### New Capabilities

- `jira-scrum-266`: reconstruccion del workspace completo desde Git usando los comandos oficiales de tooling multi-repo.

### Modified Capabilities

- Tooling multi-repo de `Tools/jira-open` para exponer un flujo unificado de reconstruccion, si la implementacion decide crear el wrapper `opsxj:workspace:reconstruct`.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-266
- OpenSpec change path: `openspec/changes/scrum-266-reconstruir-workspace-completo/`
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-09-reconstruir-workspace-completo-desde-repos-git.md`
- Source of truth: `openspec/context/repo-catalog.json`
- Principal repo con cambios esperados: `DocuArchiCore`
- Repos satelite: validacion/trazabilidad, sin cambios funcionales esperados.
