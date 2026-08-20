## Context

- Jira issue key: SCRUM-389
- Jira summary: PUBLICACION-SATELITE-IMPACTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-389

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT 17 - Publicación satélite sólo por impacto declarado

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Corrección posterior a SCRUM-383 y SCRUM-384; contrato de composición de PR ya existente |
| Tipo | Corrección quirúrgica de seguridad del flujo OPSXJ |
| Prioridad | 1 — evita mutaciones y PRs no solicitados |
| Dependencia | Prompts 10 y 11 ya ejecutados; estado y `sync.md` existentes |
| Desbloquea | Publicación segura de cambios futuros; no bloquea los Prompts 13 a 16 |
| Ámbito | `Tools/jira-open/opsxj.ps1`, pruebas focales y documentación operativa en `DocuArchiCore` |

## Prompt

````text
Actúa como implementador senior de PowerShell, Git, GitHub API, OpenSpec y pruebas de tooling multi-repo.

Crea un cambio OpenSpec nuevo, independiente y correctivo. No reabras, modifiques ni repitas SCRUM-382, SCRUM-383 o SCRUM-384. Corrige exclusivamente la ruta `opsxj:orchestrate:publish` que puede abrir PRs en repositorios satélite cuando una fila fue declarada como `traceability_only`.

Lee antes de modificar:

- `Tools/jira-open/opsxj.ps1`, en especial `Invoke-OrchestratePublish`, `Invoke-OrchestratedRepoPublish`, `Get-OrchestratedRepoPublishState`, la composición de PR y la resolución de visibilidad temporal;
- `Tools/jira-open/test-opsxj-orchestrate-publish-flow.ps1` y las pruebas relacionadas de estado/composición;
- `openspec/context/repo-catalog.json`;
- `openspec/changes/archive/2026-08-20-scrum-383-resolucion-inmutable/design.md`;
- `openspec/changes/archive/2026-08-20-scrum-384-reconstruccion-integrada-manifiesto/sync.md`;
- los contratos y fixtures del Prompt 10.

## Incidente que se debe impedir

Durante SCRUM-384, cinco filas satélite se declararon `traceability_only`, sin diff funcional solicitado. Al ejecutar `orchestrate:publish`, el flujo inspeccionó divergencias locales o de ramas preexistentes, las promovió a `implementation_required` y abrió cinco PRs satélite. Esas PRs no representaban trabajo del ticket y debieron cerrarse.

Una divergencia observada en un checkout satélite no es autorización para cambiar el alcance de un ticket, crear commits, publicar ramas ni abrir una PR.

## Objetivo

Convertir el tipo de impacto declarado al iniciar el cambio en una frontera de autorización para `orchestrate:publish`:

```text
impactType declarado al crear el cambio
  ├─ implementation_required -> puede inspeccionar y publicar sólo ese repositorio
  ├─ traceability_only        -> nunca crea branch, commit, push, worktree ni PR satélite
  └─ no_code_change           -> nunca crea branch, commit, push, worktree ni PR satélite
```

La publicación ordinaria de un ticket que sólo modifica `DocuArchiCore` debe producir como máximo la PR coordinadora. Los SHA de los siete repositorios del manifiesto son entradas de reconstrucción y validación; no constituyen una orden de crear PRs en esos repositorios.

## Reglas obligatorias

1. `impactType` debe provenir de la declaración persistida y validada del cambio (`orchestration-state.json` y su proyección coherente en `sync.md`); no se puede inferir ni promover por `git diff`, estado dirty, una rama preexistente, un worktree, texto de PR ni nombre de rama.
2. Para `traceability_only` y `no_code_change`, `orchestrate:publish` debe omitir antes de invocar cualquier helper que materialice, cree worktree, cambie rama, haga commit, push, cambie visibilidad o cree/consulte una PR satélite. Debe dejar la fila como no requerida y registrar un diagnóstico no mutante.
3. Si se detecta una divergencia en un satélite `traceability_only`, informar `OPSXJ_TRACEABILITY_DIVERGENCE_IGNORED` con repo, tipo declarado y siguiente acción: revisar o abrir un ticket independiente para ese cambio. No promocionar la fila ni bloquear o mutar el PR coordinador por esa divergencia ajena.
4. Si ya existe una PR satélite para una fila `traceability_only`, no actualizarla, fusionarla ni crear otra. Informar `OPSXJ_TRACEABILITY_PR_PRESENT` y requerir revisión humana separada; el flujo no debe reinterpretarla como implementación del ticket actual.
5. Sólo una fila declarada inicialmente como `implementation_required` puede llegar a `Invoke-OrchestratedRepoPublish`. Aun así, debe requerir diff funcional real y conservar las validaciones de remote, rama y composición existentes.
6. El intento de cambiar un satélite de `traceability_only` a `implementation_required` durante `orchestrate:publish` debe fallar con código y acción legibles, sin cambios remotos. Ampliar el alcance exige un nuevo ticket/cambio OpenSpec, no una promoción automática.
7. `-Resume`, `-AutoMerge`, `-TemporaryPublicRepos` y los reintentos deben respetar exactamente la misma frontera. La lista de visibilidad temporal no puede incluir satélites no declarados `implementation_required`.
8. Mantener sin cambios la interfaz pública de `opsxj:orchestrate:publish`, `opsxj:orchestrate:new` y los comandos de archive. No alterar el catálogo, la cardinalidad de siete repositorios ni el comportamiento de reconstrucción del Prompt 12.
9. Mantener compatibilidad de lectura con estados 1.0. Si falta la información necesaria para verificar el tipo declarado, detener antes de toda publicación satélite con un código y una acción correctiva; nunca adoptar `implementation_required` como valor por defecto.
10. No usar GitHub real, tokens ni repositorios reales en las pruebas. No crear ramas, worktrees, commits ni PRs fuera de directorios temporales durante las pruebas.

## Pruebas obligatorias

Usar fixtures Git bare locales y dobles explícitos de GitHub. Añadir o extender pruebas focales que demuestren:

- un cambio con `DocuArchiCore=implementation_required` y cinco satélites `traceability_only`, cada uno con una rama divergente real: se publica sólo la PR coordinadora y se crean cero PRs, ramas, commits, worktrees o cambios de visibilidad satélite;
- la misma topología con `-TemporaryPublicRepos`: la lista de repositorios temporales excluye los satélites `traceability_only`;
- una fila `implementation_required` con diff funcional real puede publicar exactamente su PR satélite;
- una fila `implementation_required` sin diff funcional real no publica una PR vacía;
- una fila `traceability_only` con una PR existente produce el diagnóstico correspondiente y no la modifica ni la fusiona;
- un intento de promoción automática desde `traceability_only` falla con código, siguiente acción y cero mutaciones remotas;
- estados 1.0 y nuevos: los incompletos bloquean de forma segura y los válidos conservan el comportamiento autorizado;
- reintento, `-Resume` y `-AutoMerge` no eluden la regla;
- las pruebas existentes de publicación, composición, estado, archive y reconstrucción continúan pasando.

## Criterios de aceptación

1. Un snapshot de siete repositorios nunca genera por sí mismo siete PRs.
2. Una fila `traceability_only` no puede ser promovida automáticamente por `orchestrate:publish`.
3. Ningún helper mutante satélite se ejecuta para `traceability_only` o `no_code_change`.
4. Los diagnósticos distinguen una divergencia ignorada, una PR previa y una declaración inconsistente, con siguiente acción humana concreta.
5. La documentación operativa explica que ampliar el alcance requiere un ticket independiente y que la PR coordinadora no autoriza cambios satélite.
6. Registrar en el cambio OpenSpec los comandos de prueba locales y sus resultados.

## Fuera de alcance

- Rehacer contratos, fixtures o manifiestos entregados por SCRUM-382.
- Rehacer la resolución de dependencias ya entregada por SCRUM-383.
- Rehacer la reconstrucción por manifiesto entregada por SCRUM-384.
- Implementar los Prompts 13 a 16, cambiar CI, atestaciones, gates de merge, archive o lockfiles.
- Cerrar, fusionar, borrar ramas o modificar retrospectivamente las PRs históricas del incidente.
````

## Approach

- El cambio es `single_repo`: solamente modifica el tooling y las pruebas de `DocuArchiCore`.
- `orchestration-state.json` es la declaración persistida de autorización por repositorio. `sync.md` es su proyección legible y debe conservar el mismo `impact` e `impactType` durante publish.
- Antes de resolver worktrees, consultar GitHub, cambiar visibilidad, crear commits, hacer push o crear PRs satélite, `orchestrate:publish` valida que estado y proyección sean completos, sin duplicados y coherentes.
- Sólo las filas declaradas como `implementation_required` pueden invocar `Invoke-OrchestratedRepoPublish`. Una fila `traceability_only` o `no_code_change` se informa y finaliza sin acceder al checkout satélite.
- Una divergencia local no se inspecciona ni altera el alcance. Para trazabilidad se registra `OPSXJ_TRACEABILITY_DIVERGENCE_IGNORED`; una referencia de PR persistida se informa como `OPSXJ_TRACEABILITY_PR_PRESENT` sin consulta ni mutación remota.
- La visibilidad temporal se calcula sobre las entradas autorizadas y contiene únicamente repositorios `implementation_required`, incluido el coordinador cuando aplique.
- La falta de diff de un repositorio autorizado no abre una PR vacía y tampoco cambia su tipo de impacto. Un cambio de tipo exige un ticket nuevo.
- Validar con fixtures Git temporales, mocks explícitos de Jira/GitHub y `openspec.cmd validate scrum-389-publicacion-satelite-impacto --strict`.

## PR Composition Strategy

Strategy: single_repo

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | pruebas focales OPSXJ PASS |
