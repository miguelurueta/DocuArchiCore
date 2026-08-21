## Context

- Jira issue key: SCRUM-385
- Jira summary: VALIDACION-CANONICA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-385

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT 13 - Validación local canónica por unidad de integración

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Modelo §5.5, RF-21 a RF-25, RF-28 y etapa 8 |
| Tipo | Perfil local compartido con CI |
| Prioridad | 3 |
| Dependencia | Prompts 10 a 12 |
| Desbloquea | Prompts 14 y 15 |
| Ámbito | `Tools/jira-open`, `Tools/e2e-agent`, pruebas y reportes |

## Prompt

````text
Actúa como implementador senior de PowerShell, .NET, Node y automatización de pruebas. Crea un cambio OpenSpec independiente para convertir la reconstrucción por manifiesto en una validación local canónica. La validación local es preflight: nunca sustituye la atestación remota ni habilita merge.

Lee el perfil generado por el Prompt 12, los contratos del Prompt 10, `workspace-reconstruct.ps1`, `ci-pr-validation.ps1`, `Tools/e2e-agent` y las suites OPSXJ existentes.

## Objetivo

Agregar un único punto de entrada local, por ejemplo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:ci:validate -- `
  -ManifestPath openspec/changes/<cambio>/build-manifest.json `
  -WorkspaceRoot <ruta-integracion-limpia> -Output json
```

El comando debe consumir el mismo plan versionado que utilizará CI, reconstruir por manifiesto y ejecutar exactamente los checks aplicables al perfil. No duplicar comandos ni reglas en scripts paralelos.

## Perfiles y ejecución

- `backend`: restore, build `Release` y pruebas .NET requeridas;
- `opsxj`: suite OPSXJ derivada del plan o del descubrimiento versionado, no una lista fija que omita pruebas nuevas;
- `e2e-node`: `node --test` en `Tools/e2e-agent`, sin API, base de datos real ni secretos;
- `docs`: validación estructural/documental, sin restore/build/pruebas de código.

La unión de perfiles aplica cuando hay varios tipos de cambios. Sólo se permite marcar un check como no aplicable si el plan lo declara explícitamente.

## Reporte

Emitir reporte JSON sanitizado con:

```text
validationUnitId, functionalSha, manifestDigest, materializedHeads,
classifierVersion, profile, SDK, commands, startedAt, duration,
requiredChecks, results, warnings, failureCode
```

No incluir tokens, rutas personales, credenciales, cadenas de conexión ni stack traces crudos. El formato será el insumo de la atestación remota del Prompt 14, pero debe llevar marca explícita `origin=local_preflight` para que nunca sea aceptado por el gate remoto.

## Reglas de seguridad

- Rechazar manifiesto o workspace no válidos antes de restaurar.
- Mantener la materialización dentro del workspace dedicado del Prompt 12.
- No reducir el perfil por fallo, timeout o falta de una herramienta requerida.
- E2E live es otro perfil autorizado y no se infiere automáticamente.

## Pruebas obligatorias

1. Fixture backend genera el mismo `validationUnitId` que el plan esperado.
2. Cambio Node ejecuta `node --test`; cambio OPSXJ ejecuta la suite declarada.
3. Cambio documental no ejecuta build.
4. Mezcla de backend y E2E ejecuta ambas categorías.
5. Una prueba OPSXJ nueva relevante no queda excluida por lista fija.
6. Restore, build o test fallido produce reporte inequívoco y exit code no cero.
7. La atestación local no puede ser usada por una prueba del futuro gate como evidencia remota.

Documentar los comandos, perfiles, artefactos de reporte y diferencias explícitas entre preflight local y CI.
````

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-385-validacion-canonica.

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

Final integration PR: coordinator PR #526 (single-repo tooling change)

Full reconstruct policy: required for manifest/backend profile; docs-only plans may skip build only when explicitly declared.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | implementation | full_reconstruct | none | architecture review + local preflight |
| 1 | pending | pending | pending | pending | pending |
