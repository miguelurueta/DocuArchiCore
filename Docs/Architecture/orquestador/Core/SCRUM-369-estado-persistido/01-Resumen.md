# SCRUM-369 — Estado persistido de OPSXJ

## Objetivo

Persistir el grafo operativo de un cambio OpenSpec en `orchestration-state.json` para que `opsxj:orchestrate:new` pueda reanudarse sin reconstruir manualmente PRs, dependencias y estado de validación.

## Alcance

- Repo: `DocuArchiCore`.
- Componente: `Tools/jira-open`.
- Cambio funcional: estado JSON versionado, proyección compatible a `sync.md` y validaciones seguras.
- Endpoint: `no_aplica`; el punto de entrada es el comando `opsxj:orchestrate:new`.

## Fuera de alcance

- APIs de negocio, controllers, DTOs, modelos, DI, SQL y repositorios.
- Cambios a repos satélite.
- Publicación, merge o archivado del cambio; corresponden a prompts posteriores.

## Resultado esperado

Cada cambio activo contiene `openspec/changes/<change>/orchestration-state.json` con el grafo de repos, PRs, dependencias, validación y archivo. `sync.md` permanece como vista humana compatible.
