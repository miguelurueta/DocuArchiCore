## Context

- Jira issue key: SCRUM-384
- Jira summary: RECONSTRUCCION-INTEGRADA-MANIFIESTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-384

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT 12 - Manifiesto funcional y reconstrucción integrada segura

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Modelo §5.4, RF-12 a RF-25 y RNF-03/RNF-04 |
| Tipo | Reproducibilidad, manifest y workspace dedicado |
| Prioridad | 2 |
| Dependencia | Prompts 10 y 11; reutiliza Prompt 9 |
| Desbloquea | Prompts 13 a 15 |
| Ámbito | `multirepo-manifest.ps1`, `workspace-reconstruct.ps1`, pruebas y documentación |

## Prompt

````text
Actúa como implementador senior de Git multi-repo, PowerShell y .NET. Crea un cambio OpenSpec independiente que complete el manifiesto de integración y la reconstrucción segura. Reutiliza los comandos existentes; no crees un bootstrap paralelo.

Lee Prompt 9, los contratos del Prompt 10, la salida de `orchestrate:new` del Prompt 11, `openspec/context/repo-catalog.json`, `Tools/jira-open/multirepo-manifest.ps1`, `workspace-reconstruct.ps1` y sus pruebas.

## Objetivo

Un snapshot funcional debe quedar serializado en:

```text
openspec/changes/<cambio>/build-manifest.json
```

y poder materializarse únicamente en un workspace limpio, dedicado y explícitamente indicado. Dado el mismo manifiesto, local y CI deben obtener los mismos siete commits backend.

## Contrato obligatorio

El manifiesto debe contener exactamente los siete repositorios backend requeridos por catálogo, con nombre canónico, remote permitido y SHA de 40 caracteres. Debe incluir coordinador, solución, `catalogVersion` y `snapshotKind=functional_commit`.

El generador debe:

- resolver sólo commits fusionados o una rama formal de integración aprobada;
- validar alcanzabilidad de cada SHA desde su remote autorizado;
- rechazar duplicados, faltantes, repos adicionales y dependencias de PR transitorias;
- calcular digest JSON normalizado conforme al Prompt 10;
- impedir más de un manifiesto candidato por cambio.

## Reconstrucción

Extender `opsxj:workspace:reconstruct` para consumir el manifiesto sin alterar el workspace de desarrollo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -ManifestPath openspec/changes/<cambio>/build-manifest.json `
  -WorkspaceRoot <ruta-limpia-dedicada> -NonInteractive
```

Reglas:

1. Exigir una ruta dedicada, distinta del workspace activo y validada como limpia/gestionada para integración.
2. No hacer `checkout --detach`, `fetch`, clonación ni worktree sobre rutas de desarrollo.
3. `-DryRun` no puede crear directorios, clonar, hacer fetch ni modificar Git.
4. Materializar cada repo por SHA, verificar el HEAD real y emitir reporte sanitizado.
5. Fallar si workspace, remote, SHA, catálogo, solución o topología no coinciden.
6. Mantener `DocuArchiCore.Web` fuera del conjunto backend obligatorio salvo solicitud explícita del catálogo.

## Perfil integrado compartido

Definir un contrato versionado de perfil que será consumido por el Prompt 13 y CI:

- SDK desde `global.json`;
- `dotnet restore` contra fuentes autorizadas;
- `dotnet build DocuArchiCore.sln --configuration Release --no-restore`;
- plan de pruebas recibido, no una lista duplicada de scripts.

No convertir aún la validación local completa en un comando nuevo: deja el perfil disponible y probado para el Prompt 13.

## Pruebas obligatorias

- manifiesto válido materializa exactamente siete SHA locales;
- manifiesto con SHA, remote, nombre o cardinalidad inválida falla antes de build;
- `main` satélite puede avanzar sin modificar la materialización del manifiesto;
- workspace activo dirty permanece idéntico;
- ruta de integración dirty o no dedicada se rechaza;
- `DryRun` no muta;
- reporte contiene digest, SHA materializados, SDK y perfil, sin secretos.

No usar GitHub real en pruebas. Documentar la ruta oficial de reconstrucción y los límites frente al Prompt 9.
````

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-384-reconstruccion-integrada-manifiesto.

## PR Composition Strategy

Strategy: pending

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

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |