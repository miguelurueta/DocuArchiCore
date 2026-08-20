## Context

- Jira issue: SCRUM-382 — CONTRATO-INTEGRACION-MULTI-REPO.
- Fuente: `Docs/Architecture/orquestador/07-Modelo-Requerimientos-Decision-Arquitectonica-Integracion-Multirepo.md`.
- Dependencias: catálogo versionado, Prompt 1 y Prompt 9.
- Desbloquea: Prompts 11 a 16.

El repositorio ya contiene una implementación parcial de manifiesto y la resolución
inmutable de SCRUM-383. Esta entrega no cambia esos flujos: fija el lenguaje común
con el que las entregas posteriores los completarán.

## Design

Los contratos y muestras viven bajo `Tools/jira-open/fixtures/multirepo-contracts`.
No contienen tokens, rutas personales, fechas operativas ni payloads remotos. Las
URLs de ejemplo usan `example.invalid`; las pruebas las sustituyen en memoria por
remotes bare temporales reales.

`multirepo-contracts.ps1` es un helper de prueba interno, no un nuevo comando
público. Normaliza objetos de manera recursiva: ordena claves y colecciones
contractualmente no ordenadas, normaliza SHA/remotes, y excluye propiedades
volátiles/sensibles del cálculo. Calcula:

```text
manifestDigest = sha256(canonical(build-manifest))
validationUnitId = sha256(canonical(
  functionalSha, manifestDigest, seven repository SHAs, profile,
  classifierVersion
))
```

La validación de manifiesto distingue una selección `declared_pr` abierta de
`dependencyResolution` (admisible durante desarrollo) de una selección final
(prohibida). La prueba de Git no usa mocks: crea siete bare repositories locales,
publica un commit en cada uno y verifica SHA accesible/inaccesible contra esos
remotes.

## Contract boundary

Esta entrega valida fixtures y helpers. Los consumidores quedan definidos así:

| Consumidor | Contrato |
|---|---|
| Prompt 11 | `dependency-resolution` y estados 1.0/1.1 |
| Prompt 12 | `build-manifest`, digest y repos bare |
| Prompt 13 | `validation-plan`, perfiles y `validationUnitId` |
| Prompt 14 | clasificación, plan y `validation-attestation` remoto |
| Prompt 15 | atestación compatible y allowlist de evidencia |
| Prompt 16 | perfil/reportes de validación |

## PR Composition Strategy

Strategy: single_repo

Topology template: none

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | validation required by branch policy |

## Verification

La suite nueva valida JSON, invariantes, clasificación y Git local. También ejecuta
las suites existentes de manifest, reconstrucción, CI y estado. No se crea worktree,
rama ni PR fuera de directorios temporales durante las pruebas.

### Execution record

All commands ran locally on the SCRUM-382 branch and completed successfully:

```text
npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-contracts
npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-manifest
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct
npm.cmd --prefix Tools/jira-open run opsxj:test-ci-pr-validation
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestration-state
openspec.cmd validate scrum-382-contrato-integracion-multi-repo --strict
```

The first command exercised seven local bare remotes and an inaccessible SHA; the
four existing suites and strict OpenSpec validation passed.
