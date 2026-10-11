# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-423`
- Summary: `CORRECCION-EDICION-EXPEDIENTE`
- Coordinator change: `openspec/changes/scrum-423-correccion-edicion-expediente/`
- Baseline funcional protegido: `SCRUM-402` y cambio archivado `correccion-integridad-edicion-expediente`.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | OpenAPI, mapeo HTTP y pruebas de controller/DI del flujo de edición | pending | pending | pending | todo |
| DocuArchiCore | yes | implementation_required | Coordinación OpenSpec, documentación canónica y E2E; sin código productivo ni pruebas C# nuevas | done | https://github.com/miguelurueta/DocuArchiCore/pull/688 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | No requiere contratos transversales nuevos | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | Frontend fuera de alcance | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Proyección edit-only para identificación histórica y contrato rowVersion | pending | pending | pending | todo |
| MiApp.Services | yes | implementation_required | Mapeo, responsable inválido edit-only, errores y observabilidad | pending | pending | pending | todo |
| MiApp.Repository | yes | implementation_required | Resultado estable post-commit y evidencia MySQL de concurrencia/rollback | pending | pending | pending | todo |
| MiApp.Models | no | no_code_change | El baseline ya contiene los modelos internos necesarios | n/a | n/a | n/a | n_a |

## Operating Rule

- Solo los repos marcados `implementation_required` autorizan ramas, commits y PRs funcionales.
- `DocuArchiCore` conserva únicamente OpenSpec, documentación, tooling/E2E y evidencia coordinada.
- La secuencia obligatoria es `MiApp.DTOs` → `MiApp.Repository` → `MiApp.Services` → `DocuArchi.Api` → `DocuArchiCore`.
- `MiApp.Models`, `DocuArchiCore.Abstractions`, `DocuArchiCore.Web` y el repositorio React no deben modificarse.
- No ejecutar implementación desde clones auxiliares detectados por el inventario; usar exclusivamente las rutas canónicas declaradas en `openspec/context/multi-repo-context.md`.

## Dependency Resolution

Schema version: 1.0
Source: architectural refinement after `opsxj:orchestrate:new`

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
|---|---|---|---|---|---|---|---|
| none | n/a | n/a | n/a | n/a | n/a | n/a | No external repository dependency is pinned during planning |
