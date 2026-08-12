## Context

- Jira issue key: SCRUM-372
- Jira summary: CI-MULTI-REPO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-372

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-10 - CI multi-repo reproducible y flujo OPSXJ inmutable

## Rol esperado

Actua como arquitecto e implementador senior de PowerShell, GitHub Actions, OpenSpec y OPSXJ. Implementa esta actualizacion en cambios pequenos, compatibles, medibles y cubiertos por pruebas. El alcance es exclusivamente tooling, CI y documentacion tecnica; no modificar codigo de negocio ni crear APIs.

## Contexto obligatorio

Lee antes de modificar:

- `Docs/Architecture/orquestador/Core/EXPLORACION-CI-MULTIREPO-ESTRATEGIA-VISUAL-STUDIO.md`
- `Docs/Architecture/orquestador/PROMPT-07-ESTADO-PERSISTIDO-ORCHESTRATE-NEW.md`
- `Docs/Architecture/orquestador/PROMPT-08-PUBLISH-RESUME-Y-RECONCILIACION-REMOTA.md`
- `Docs/Architecture/orquestador/PROMPT-09-ARCHIVE-IDEMPOTENTE-EVIDENCIA-Y-METRICAS.md`
- `openspec/context/repo-catalog.json`
- `.github/workflows/multirepo-backend-build.yml`
- `.github/workflows/reusable-multirepo-backend-build.yml`
- `Tools/jira-open/opsxj.ps1`
- `Tools/jira-open/ci-pr-validation.ps1`

La solucion `DocuArchiCore.sln` resuelve `ProjectReference` hacia repositorios hermanos. CI debe conservar esa topologia y compilar la solucion completa, pero con los SHA exactos que pertenecen al cambio validado.

## Problemas que se deben resolver

1. `publish -Resume` actualiza `orchestration-state.json` y `sync.md`, hace commit/push sobre la rama funcional y reinicia CI sin que cambie el codigo funcional.
2. La reconstruccion multi-repo consulta los satelites pero no fija sus SHA; puede compilar contra una punta publicada despues de abrir el PR.
3. En un PR, el detector actual compara `base...HEAD`; un commit posterior solo de evidencia vuelve a activar la compilacion por el diff acumulado.
4. Todo `push` a `main` fuerza `full_reconstruct`, incluso el merge de un archive de solo evidencia.
5. Archive preparado vuelve a ejecutar gates que buscan artefactos activos. Ademas, los checks con conclusion `skipped` se tratan universalmente como fallo aunque el modo de validacion los haya declarado no aplicables.

## Objetivo

Separar el flujo en tres capas:

```text
Plan funcional inmutable + manifest de compilacion
                    |
                    v
Estado remoto derivado de GitHub (PR, checks, merge SHA, fechas)
                    |
                    v
Evidencia y metricas versionadas una vez en el PR de archive
```

El resultado esperado es una CI completa por manifest funcional distinto y una CI liviana por archive. Un reintento operativo nunca debe crear una compilacion completa adicional.

## Decisiones de diseno obligatorias

### 1. Manifest reproducible

Crear un manifest versionado dentro del cambio OpenSpec antes de abrir el PR de integracion final. Debe incluir como minimo:

```json
{
  "schemaVersion": 1,
  "solution": "DocuArchiCore.sln",
  "coordinator": { "repo": "DocuArchiCore", "sha": "<40-hex>" },
  "repositories": [
    { "repo": "MiApp.DTOs", "remote": "https://github.com/...", "sha": "<40-hex>" }
  ]
}
```

- Generarlo desde `repo-catalog.json`; incluir todos los repos backend `requiredForBackendBuild=true` y excluir `DocuArchiCore.Web` por ser opcional.
- Validar schema, nombres canonicos, URL remota, SHA de 40 caracteres, ausencia de duplicados y que cada SHA exista en el remoto autorizado.
- El runner debe clonar/materializar la topologia hermana, hacer `fetch` y `checkout --detach` de **cada** SHA del manifest, imprimir los HEAD reales y luego ejecutar `dotnet restore` y `dotnet build DocuArchiCore.sln`.
- El manifest es inmutable para ese SHA funcional. Una modificacion funcional posterior crea otro manifest y justifica una nueva CI completa.
- Agregar `global.json` con la version exacta de SDK acordada con Visual Studio y CI; no usar solo un rango `10.0.x` como contrato reproducible.

### 2. Publicacion y reanudacion

- `orchestrate:publish` conserva la operacion inicial y explicitamente mutante de crear ramas/PR cuando corresponda.
- `orchestrate:publish -Resume` es una reconciliacion de **solo lectura**: consulta GitHub por la branch determinista (`changeName`) y devuelve PR, checks, SHA de merge, dependencias y siguiente accion en JSON.
- `-Resume` no puede ejecutar `git add`, `commit`, `push`, rerun de Actions, crear PR ni auto-merge. Las acciones mutantes deben ser comandos o banderas explicitamente separados.
- Usar el plan inicial inmutable para impacto, dependencias, branch y modo de validacion; reconstruir el estado operacional desde GitHub. Cache/log local puede servir de diagnostico, nunca de fuente de verdad.
- Este prompt sustituye, solo en este aspecto, cualquier instruccion previa que obligue a que `-Resume` actualice `sync.md` o haga commit/push funcional.

### 3. Clasificacion de CI

- No usar filtros `paths` para decidir si se crea el workflow requerido.
- El workflow siempre debe crear el job detector y aplicar una condicion de job para la validacion pesada; un job omitido debe ser visible como `skipped` exitoso.
- Para `pull_request` clasificar el diff del commit entrante `before..after` desde el payload del evento, no `base...HEAD`. Tratar `opened`, `reopened`, `synchronize`, reintentos y `workflow_dispatch` de forma segura: si no se puede establecer el rango, elegir `full_reconstruct`.
- Clasificar tambien el commit entrante de `push` a `main`: una fusion de archive/docs no debe ejecutar restore/build; un cambio de codigo, manifest, solucion, referencias, NuGet o workflow de build debe ejecutar integracion completa.
- Mantener allowlist explicita. `Tools/jira-open/**` ejecuta la suite OPSXJ y solo exige reconstruccion completa si afecta manifest, reconstruccion o workflow.
- Agregar concurrencia con grupo unico por workflow y PR/ref, cancelando unicamente ejecuciones obsoletas del mismo flujo.

### 4. Checks y archive

- Un check `skipped` solo se acepta cuando el clasificador emitio el modo que lo hace no aplicable. No aceptar `skipped` de forma global ni aceptar checks inexistentes.
- Antes de gates de cambio activo, archive debe consultar `origin/main`, branch y PR de archive. Si el cambio ya esta archivado, validar la ruta de archive y reutilizar el PR; no volver a exigir `proposal.md`, `tasks.md` ni specs activas.
- Antes de auto-merge, consultar los checks requeridos del PR de archive. Solo despues de merge y verificacion remota actualizar Jira.
- Versionar `operationalSnapshot` y `flow-metrics.json` en el archive. `orchestrate:status -Output json` debe calcular datos terminales desde GitHub, Jira y logs, sin commit post-merge.

## Archivos esperados

- `Tools/jira-open/opsxj.ps1`
- `Tools/jira-open/ci-pr-validation.ps1`
- `Tools/jira-open/workspace-reconstruct.ps1` o un helper pequeno dedicado al manifest
- `.github/workflows/multirepo-backend-build.yml`
- `.github/workflows/reusable-multirepo-backend-build.yml`
- `.github/workflows/opsxj-tooling-tests.yml`
- `global.json`
- Pruebas focales `Tools/jira-open/test-opsxj-*.ps1`
- Documentacion bajo `Docs/Architecture/orquestador/Core/SCRUM-[ID]-ci-multirepo-reproducible/`

No modificar repositorios satelite ni codigo de negocio. Si se requiere una regla de proteccion o `CODEOWNERS` que no este versionada, reportarla como dependencia de administracion de GitHub; no simularla en codigo.

## Pruebas obligatorias

1. El manifest fija los siete SHA backend y CI usa exactamente esos HEAD aunque una rama `main` satelite avance despues.
2. Manifest invalido, SHA ausente o repositorio fuera del catalogo bloquea antes del build.
3. Un cambio de `.cs`, `.csproj`, `.sln`, NuGet, `Directory.Build.*`, lock file, manifest o workflow de build ejecuta reconstruccion completa.
4. Un commit entrante solo de docs/OpenSpec/archive omite restore/build, sin dejar checks requeridos pendientes.
5. Un `push` a `main` por merge de archive no ejecuta build completo; un push de codigo si lo ejecuta.
6. `publish -Resume` deja sin cambios `HEAD`, `git status`, branch remota y archivos versionados; tampoco crea PR, merge ni nueva ejecucion CI.
7. `publish -Resume` reconstruye correctamente PRs fusionados, checks y SHA desde GitHub usando el plan inicial.
8. Archive preparado se reanuda sin buscar artefactos activos, no duplica worktree/rama/PR/commit y no actualiza Jira sin checks y verificacion remota.
9. `skipped` solo es aceptado para el modo de validacion declarado como no aplicable; pending, missing o failed bloquean.
10. Las suites existentes de publish, archive, estado, evidencia, CI validation y workspace siguen pasando.

## Restricciones criticas

- No hacer push directo a `main`, force push, reset, clean, stash, restore o checkout destructivo sobre checkouts del usuario.
- No registrar tokens, secretos, URLs firmadas, SQL, stack traces ni excepciones crudas.
- No reducir una validacion por timeout, ausencia de metadata o error de clasificacion: aplicar `full_reconstruct` como modo seguro.
- No tratar como evidencia de integracion el build aislado de un satelite.
- No modificar artefactos del PR funcional despues de que su manifest haya sido validado.

## Entrega esperada

Entregar:

1. Diagrama de flujo final y contrato JSON del manifest.
2. Archivos modificados y motivo de cada uno.
3. Tabla de modos de validacion, paths permitidos y conclusiones de checks aceptadas.
4. Resultados de build y todas las pruebas focales.
5. Evidencia de que `Resume` no muta la rama funcional y de que el archive es idempotente.
6. Riesgos residuales, incluida cualquier configuracion de GitHub que requiera intervencion administrativa.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-372-ci-multi-repo.

## Implementation Decisions

### Functional snapshot versus manifest commit

Git cannot contain its own resulting commit SHA inside a tracked file: changing the manifest changes the commit hash. Therefore `coordinator.sha` identifies the immediately preceding **functional** commit and the manifest is committed afterward as an evidence-only commit. CI builds that functional SHA plus the pinned satellite SHAs. The classifier treats a later manifest edit as build-relevant, and any later functional edit requires a new manifest. This preserves immutable functional snapshots without pretending to solve a cryptographic self-reference.

### Compatibility

The manifest path is optional only for legacy branches that predate this change; their CI preserves the current safe `full_reconstruct` behavior. OPSXJ-created final integration changes must include a manifest and CI rejects an invalid supplied manifest. `publish -Resume` never creates a compatibility manifest because it is read-only.

### Non-applicable backend rules

`openspec/context/OPSXJ_BACKEND_RULES.md` and the architecture-review standard were reviewed. Controller, DTO, model, service, repository, DI, HTTP error-contract and E2E tasks are not applicable because SCRUM-372 changes no business API or data flow. The applicable controls are safe error messages, no secrets in logs, deterministic topology, focused tooling tests and technical documentation.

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

Final integration PR: DocuArchiCore coordinator PR #499

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | Manifest validado y Multi Repo Backend Build exitoso |
