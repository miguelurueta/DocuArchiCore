# SCRUM-372 — CI multi-repo reproducible

## Objetivo

Hacer reproducible la integración de `DocuArchiCore.sln` mediante un manifest de siete repositorios backend, clasificar CI por el commit entrante y eliminar mutaciones inesperadas de `publish -Resume` y archive.

## Alcance

| Repo | Alcance |
|---|---|
| DocuArchiCore | Scripts OPSXJ, workflows, OpenSpec, pruebas y documentación. |
| DocuArchi.Api, Abstractions, DTOs, Models, Repository, Services | Solo SHA fijados durante la compilación; sin modificación. |
| DocuArchiCore.Web | Excluido: es opcional para el backend. |

No hay API, DTO, modelo, persistencia, DI, frontend ni E2E de negocio afectados.

## Flujo final

```mermaid
flowchart TD
  F[Commit funcional] --> M[Manifest con SHA funcionales]
  M --> D[Detector before..after]
  D -->|código/build/manifest| B[Checkout detached de 7 SHA + restore/build]
  D -->|Tools/jira-open| T[Suite OPSXJ]
  D -->|docs/archive/OpenSpec| S[Build visible como skipped]
  R[publish -Resume] --> Q[Consulta GitHub de solo lectura]
  A[Archive preparado] --> V[Checks y verificación origin/main]
  V --> J[Jira Done]
```
