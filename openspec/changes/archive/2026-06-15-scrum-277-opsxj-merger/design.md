## Context

- Jira issue key: SCRUM-277
- Jira summary: OPSXJ-MERGER
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-277

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTÓNICO — TECHDEBT SCRUM-[ID] — HARDENING CIERRE POST-MERGE OPSXJ (ENTERPRISE FINAL — Squash Merge Support + Archive Preflight + Branch Safety + Evidence Governance) ROL ESPERADO Actúa como Arquitecto Senior de Tooling DevOps / .NET Enterprise responsable del flujo OPSXJ multi-repo. Tu responsabilidad es endurecer el cierre post-merge del flujo: opsxj:orchestrate:archive

sin romper:

- opsxj:orchestrate:new
- opsxj:orchestrate:publish
- opsxj:archive
- sincronización OpenSpec
- transición Jira
- gates existentes
- compatibilidad con cambios ya archivados

———

## CONTEXTO

El SCRUM-275 expuso deuda técnica en el cierre OPSXJ:

- el guard de tooling depende de metadata frágil en PR/commits;
- archive no distingue PR mergeado vía squash;
- el gate de archive es más estricto que publish y no lo comunica temprano;
- el comando puede dejar cambios parciales si falla a mitad del proceso;
- el manejo de rama activa no está suficientemente controlado;
- la evidencia arquitectónica necesita una regla oficial para commits de evidencia.

Actualmente orchestrate:archive valida merge con:

git merge-base --is-ancestor <change-branch> <main>

Esto falla cuando el PR fue squash-mergeado, aunque GitHub marque el PR como merged.

———

## OBJETIVO

Endurecer el cierre post-merge OPSXJ para que:

1. soporte PR mergeado por squash;
2. valide precondiciones antes de modificar archivos;
3. no deje cambios parciales si falla;
4. obligue ejecución segura desde main;
5. alinee reglas entre publish y archive;
6. formalice architecture-review.json;
7. reduzca dependencia de metadata frágil en PR/commit.

———

## RESTRICCIONES CRÍTICAS

PROHIBIDO:

- reescribir completo opsxj.ps1;
- eliminar gates existentes;
- romper orchestrate:new;
- romper orchestrate:publish;
- romper archive;
- cambiar formato de sync.md sin migración explícita;
- cerrar Jira si archive no completó;
- mover OpenSpec antes de preflight exitoso;
- hacer force push salvo rama cerrada y con --force-with-lease;
- modificar repos satélite sin diff real;
- introducir dependencias externas nuevas sin justificación.

PERMITIDO:

- agregar funciones de preflight;
- agregar soporte GitHub API para detectar PR mergeado;
- agregar validaciones previas;
- mejorar mensajes de error;
- agregar pruebas del tooling;
- documentar reglas nuevas;
- agregar modo dry-run si existe patrón local.

———

## ARCHIVOS AFECTADOS

Principal:

Tools/jira-open/opsxj.ps1

Pruebas:

Tools/jira-open/test-opsxj-orchestrate-archive-flow.ps1
Tools/jira-open/test-opsxj-pr-composition-strategy.ps1
Tools/jira-open/test-opsxj-orchestrated-suite.ps1

Crear si aplica:

Tools/jira-open/test-opsxj-orchestrate-archive-squash-flow.ps1
Tools/jira-open/test-opsxj-architecture-review-evidence.ps1

Documentación:

Docs/Architecture/Core/Opsxj/SCRUM-[ID]-hardening-cierre-post-merge-opsxj/

———

## FASE 1 — PREFLIGHT ARCHIVE OBLIGATORIO

Antes de modificar cualquier archivo, orchestrate:archive debe validar:

- working tree limpio;
- rama actual permitida;
- issue Jira existe;
- PR coordinador existe;
- PR coordinador está mergeado;
- CI requerido exitoso;
- PR Composition Strategy válida para archive;
- OpenSpec artifacts completos;
- tasks completas;
- architecture-review.json vigente si aplica;
- repos impactados consistentes con sync.md.

Crear función:

Assert-OrchestrateArchivePreflight

Debe ejecutarse antes de:

- modificar sync.md;
- mover openspec/changes/<change>;
- sincronizar specs;
- transicionar Jira.

———

## FASE 2 — SOPORTE SQUASH MERGE

Actualizar validación de merge.

Regla actual insuficiente:

git merge-base --is-ancestor changeBranch main

Nueva regla:

1. Primero consultar GitHub PR asociado.
2. Si PR está merged = true, aceptar como merge válido.
3. Registrar si el merge fue:
    - merge commit;
    - squash;
    - rebase;
    - unknown.

4. Si no hay PR o no está mergeado, usar fallback Git:

merge-base --is-ancestor

Crear función:

Assert-ChangeMergedOrPrMerged

Debe devolver:

merged = true/false
source = github_pr | git_ancestor
mergeMode = merge | squash | rebase | unknown
prNumber
prUrl

———

## FASE 3 — CONTROL DE RAMA

orchestrate:archive debe ejecutarse desde rama base:

main

o cambiar de forma segura a main solo si:

- working tree está limpio;
- main existe;
- origin/main está actualizado;
- no hay cambios locales.

Regla:

No commitear archive en rama SCRUM.

Si está en rama SCRUM:

- detener con mensaje claro; o
- cambiar a main automáticamente si es seguro.

Preferencia:

Auto-switch seguro a main con log explícito.

———

## FASE 4 — ARCHIVE TRANSACCIONAL

Evitar cambios parciales.

Antes de tocar archivos:

1. ejecutar preflight completo;
2. calcular plan de cambios;
3. mostrar resumen;
4. solo entonces aplicar:
    - sync specs;
    - mover change a archive;
    - actualizar sync.md;
    - commit;
    - push;
    - Jira finalizado.

Si una operación posterior falla:

- reportar archivos modificados;
- no cerrar Jira;
- no dejar estado ambiguo.

———

## FASE 5 — ALINEAR PUBLISH Y ARCHIVE

Si archive exige:

PR Type = final_integration
Validation Mode = full_reconstruct

entonces orchestrate:publish debe advertir o bloquear antes.

Actualizar Assert-PrCompositionStrategy para que en publish detecte si la estrategia no será
archivable.

Regla:

No permitir que publish pase con una PR Composition Strategy que archive bloqueará después.

———

## FASE 6 — EVIDENCIA ARQUITECTÓNICA OFICIAL

Formalizar patrón:

commit A = cambio revisado
commit B = solo architecture-review.json apuntando a commit A

Validar que si HEAD != commitSha, entonces:

- HEAD debe modificar exclusivamente:

openspec/changes/<change>/architecture-review.json

- padre de HEAD debe ser commitSha.

Documentar y probar.

———

## FASE 7 — TOOLING GUARD MENOS FRÁGIL

El guard actual depende de texto en PR/commits:

opsx:explore
Maria20230126*

Mejorar progresivamente:

- aceptar archivo de evidencia versionado;
- mantener compatibilidad con metadata actual;
- no romper PRs existentes.

Propuesta de archivo:

openspec/changes/<change>/tooling-governance.json

Campos mínimos:

{
  "schemaVersion": "1.0.0",
  "changeName": "<change>",
  "issueKey": "SCRUM-000",
  "mode": "opsx:explore",
  "authorized": true,
  "authorizedBy": "Codex",
  "reason": "Tooling change reviewed",
  "createdAtUtc": "YYYY-MM-DDTHH:mm:ssZ"
}

———

## PRUEBAS OBLIGATORIAS

Agregar pruebas para:

- archive con merge commit;
- archive con squash merge;
- archive bloquea si PR no está mergeado;
- archive no modifica archivos si preflight falla;
- archive se ejecuta desde main;
- archive no commitea en rama SCRUM;
- publish bloquea estrategia no archivable;
- evidencia architecture-review válida;
- evidencia desactualizada falla;
- evidence-only commit pasa;
- tooling guard acepta metadata legacy;
- tooling guard acepta tooling-governance.json.

Ejecutar:

npm.cmd --prefix Tools/jira-open test

Y focales:

npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-archive
npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition

———

## DOCUMENTACIÓN OBLIGATORIA

Crear:

Docs/Architecture/Core/Opsxj/SCRUM-[ID]-hardening-cierre-post-merge-opsxj/

Con:

01-Resumen.md
02-Flujo-Cierre-Post-Merge.md
03-Soporte-Squash-Merge.md
04-Preflight-Archive.md
05-Evidencia-Arquitectonica.md
06-Tooling-Governance.md
07-Pruebas.md

Documentar:

- flujo antes/después;
- decisiones de arquitectura;
- comandos;
- errores esperados;
- rollback manual;
- limitaciones residuales.

———

## CRITERIOS DE ACEPTACIÓN

Debe cumplirse:

- orchestrate:archive soporta squash merge.
- No deja cambios parciales si falla preflight.
- No commitea archive en rama SCRUM.
- PR Composition Strategy se valida antes de publish.
- architecture-review.json tiene regla oficial.
- Tooling guard acepta evidencia versionada.
- Jira solo se cierra si archive completó.
- Tests del tooling pasan.
- Documentación creada.
- Working tree limpio.

———

## ENTREGABLE FINAL

Entregar:

- archivos modificados;
- funciones nuevas;
- pruebas agregadas;
- documentación creada;
- comandos ejecutados;
- resultados de tests;
- riesgos residuales;
- confirmación de no regresión en orchestrate:new, publish y archive.

———

## INSTRUCCIÓN FINAL

Endurece el cierre post-merge OPSXJ sin reescribir el flujo existente. El objetivo es que
orchestrate:archive pueda cerrar correctamente cambios mergeados por squash, validar todo
antes de modificar archivos, mantener commits en main, formalizar evidencia arquitectónica y
evitar dependencia exclusiva de metadata frágil en PR/commits.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-277-opsxj-merger.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR https://github.com/miguelurueta/DocuArchiCore/pull/356

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | tooling tests, multi-repo build and OpenSpec validation |
