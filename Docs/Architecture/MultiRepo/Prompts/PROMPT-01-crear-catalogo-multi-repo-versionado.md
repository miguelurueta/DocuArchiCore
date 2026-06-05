# Prompt 1 - Crear catalogo multi-repo versionado

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior y mantenedor de plataforma interna para el ecosistema DocuArchi.

Necesito crear un cambio OpenSpec para introducir un catalogo multi-repo versionado que sea la fuente de verdad del workspace backend. El proyecto conserva multi-repo y no se desea migrar a mono-repo. El objetivo es que `opsxj`, CI, Codespaces, bootstrap, doctor y guard usen el mismo catalogo, evitando reglas duplicadas en scripts.

Contexto:

- Repo coordinador: `DocuArchiCore`.
- Solucion principal: `DocuArchiCore/DocuArchiCore.sln`.
- Repos backend principales:
  - `DocuArchiCore`
  - `DocuArchi.Api`
  - `DocuArchiCore.Abstractions`
  - `MiApp.DTOs`
  - `MiApp.Models`
  - `MiApp.Repository`
  - `MiApp.Services`
- `DocuArchiCore.Web` existe fisicamente, pero esta fuera del build backend principal y solo debe materializarse cuando un ticket tenga impacto UI explicito.
- El documento base es `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.

Objetivo del cambio:

Crear `openspec/context/repo-catalog.json` con:

- nombre canonico del repo;
- rol arquitectonico;
- ruta relativa esperada;
- URL remota esperada;
- proyecto `.csproj` si aplica;
- si es requerido para build backend;
- si es opcional;
- si debe materializarse solo cuando hay impacto explicito;
- ramas base permitidas;
- comandos de validacion por repo;
- dependencias de proyecto permitidas.

Requisitos:

1. El catalogo debe declarar `DocuArchiCore.Web` como `requiredForBackendBuild = false`.
2. El catalogo debe representar el layout de repos hermanos actual.
3. El catalogo debe tener una seccion de `allowedProjectReferences`.
4. El catalogo debe permitir a futuro soportar Codespaces y workspace local Windows.
5. El catalogo no debe contener secretos.
6. El catalogo debe poder ser consumido por PowerShell desde `Tools/jira-open/opsxj.ps1`.

Entregables OpenSpec:

- `proposal.md`: explicar por que el catalogo es necesario para conservar multi-repo.
- `design.md`: definir estructura JSON, reglas de versionado, consumo por `opsxj`, CI y docs.
- `tasks.md`: tareas detalladas de implementacion y validacion.
- `sync.md`: impacto por repo.
- specs con escenarios:
  - catalogo existe y es JSON valido;
  - repos backend requeridos estan declarados;
  - `DocuArchiCore.Web` queda opcional;
  - dependencias permitidas estan declaradas;
  - no hay secretos en el catalogo.

No implementar todavia bootstrap ni guard completo. Este cambio solo crea la fuente de verdad y pruebas/validaciones minimas para asegurar que el JSON sea correcto.
````

