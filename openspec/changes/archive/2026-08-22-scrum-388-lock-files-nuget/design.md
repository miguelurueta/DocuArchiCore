## Context

- Jira issue key: SCRUM-388
- Jira summary: LOCK-FILES-NUGET
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-388

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT 16 - Lock files de NuGet y restore bloqueado reproducible

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Modelo RNF-04, matriz de reproducibilidad y fase 6 |
| Tipo | Dependencias .NET reproducibles |
| Prioridad | 6 |
| Dependencia | Prompts 10 a 13; integrar con Prompt 14 en CI |
| Ámbito | Proyectos aplicables, configuración NuGet, CI y documentación |

## Prompt

````text
Actúa como implementador senior de .NET, NuGet y CI reproducible. Crea un cambio OpenSpec independiente para completar la reproducibilidad de dependencias del modelo multi-repo.

Lee `global.json`, `NuGet.config`, todos los proyectos backend requeridos por `repo-catalog.json`, el perfil canónico del Prompt 13 y los workflows del Prompt 14.

## Objetivo

El mismo manifiesto Git y el mismo SDK deben restaurar el mismo grafo de paquetes localmente y en CI. Un lock file desactualizado o una fuente no autorizada debe fallar de manera visible antes de declarar exitosa la integración.

## Reglas

1. Determinar por inspección qué proyectos aplicables requieren `packages.lock.json`; no crear archivos vacíos ni modificar dependencias de negocio sin justificación.
2. Versionar lock files correctos y configurar restore bloqueado mediante una política central compatible con todos los repositorios/proyectos involucrados.
3. Local y CI deben usar el mismo modo bloqueado, fuentes autorizadas y SDK.
4. El cambio intencional de dependencias debe actualizar lock files de forma explícita y revisable.
5. El cache de CI puede acelerar, pero nunca reemplaza el lock file como fuente de verdad.
6. Incluir hash/identidad de los lock files o su política dentro del perfil/reporte de validación cuando corresponda.

## No alcance

- No cambiar feeds privados, secretos ni permisos sin autorización administrativa.
- No publicar paquetes internos ni migrar contratos a NuGet; eso es evolución posterior.
- No ocultar un restore no determinista con `--ignore-failed-sources` u opciones equivalentes.

## Pruebas obligatorias

- restore bloqueado exitoso con lock válido;
- lock desactualizado falla;
- fuente de paquete no autorizada falla;
- local y CI usan el mismo flag/modo;
- cambio de dependencia documentado actualiza lock de forma intencional;
- el perfil backend del Prompt 13 informa el resultado y el Prompt 14 lo publica en la atestación.

Documentar el procedimiento de actualización de dependencias, comandos oficiales y riesgos para repositorios satélite. Entregar el resultado de restore/build de los proyectos afectados y las limitaciones que requieran coordinación con administradores de feeds.
````

## Approach

- Fijar `NuGet.config` en el repositorio coordinador con fuentes autorizadas, sin secretos ni feeds privados.
- Versionar una política MSBuild de lock files en `DocuArchiCore`, `DocuArchi.Api`, `MiApp.Services` y `MiApp.Repository`; el proyecto de pruebas hereda la política de `DocuArchiCore`.
- Generar y revisar los cinco lock files aplicables. `DocuArchiCore.Abstractions`, `MiApp.DTOs` y `MiApp.Models` no tienen `PackageReference`, por lo que quedan explícitamente fuera para no crear archivos vacíos.
- Cambiar el perfil canónico, el preflight local y el workflow reutilizable para ejecutar el mismo restore bloqueado con `NuGet.config` antes de compilar o probar.
- Añadir pruebas deterministas para lock válido, lock obsoleto, fuente no autorizada, paridad local/CI e identidad de lock files en el reporte.
- Documentar el procedimiento de actualización y los riesgos para los repositorios satélite en `Docs/Architecture/Opsxj/Core/SCRUM-388-lock-files-nuget/`.
- Aplicar el estándar `backend-architecture-review` y validar con `openspec.cmd validate scrum-388-lock-files-nuget --strict` antes de publicar.

## Scope and Repository Responsibility

| Repo | Responsibility | Change |
| --- | --- | --- |
| DocuArchiCore | Coordinador, solución, validación local, CI, documentación y dos proyectos con paquetes | `NuGet.config`, política MSBuild, dos lock files, perfil, scripts, pruebas y workflow |
| DocuArchi.Api | Frontera HTTP, sin cambio de API | Política MSBuild y lock file del proyecto |
| MiApp.Services | Servicios, sin cambio funcional | Política MSBuild y lock file del proyecto |
| MiApp.Repository | Persistencia, sin cambio funcional | Política MSBuild y lock file del proyecto |
| DocuArchiCore.Abstractions | Contratos compartidos | Sin `PackageReference`; no lock file |
| MiApp.DTOs | Contratos DTO | Sin `PackageReference`; no lock file |
| MiApp.Models | Modelos internos | Sin `PackageReference`; no lock file |

No se crean controllers, DTOs, modelos de tabla, servicios de negocio, repositorios, registros DI, rutas HTTP ni contratos `AppResponses`; por ello tampoco se requiere estructura de tabla ni E2E live.

## Restore Policy

- El comando canónico es `dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config`.
- La actualización intencional usa `dotnet restore DocuArchiCore.sln --force-evaluate --use-lock-file --configfile NuGet.config`, seguida de revisión de todos los diffs de `packages.lock.json` y de una ejecución bloqueada.
- El cache de CI no es evidencia: la evidencia es el restore bloqueado, los build/test aplicables y las identidades SHA-256 de los lock files.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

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
| 1 | MiApp.Repository | implementation | repo_build | none | policy and lock file committed; locked restore passes |
| 2 | MiApp.Services | implementation | repo_build | none | policy and lock file committed; locked restore passes |
| 3 | DocuArchi.Api | implementation | repo_build | none | policy and lock file committed; locked restore passes |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Repository, MiApp.Services, DocuArchi.Api merged | all applicable locks committed; canonical locked restore, Release build, focal tests, OpenSpec validation and architecture review pass |
