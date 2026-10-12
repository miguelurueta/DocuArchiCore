# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-423`
- Summary: `CORRECCION-EDICION-EXPEDIENTE`
- Coordinator change: `openspec/changes/scrum-423-correccion-edicion-expediente/`
- Baseline funcional protegido: `SCRUM-402` y cambio archivado `correccion-integridad-edicion-expediente`.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | OpenAPI, mapeo HTTP y pruebas de controller/DI del flujo de edición | manual | https://github.com/miguelurueta/DocuArchi.Api/pull/242 | pending | merged (`d787ad8025baf00da0479623d6460b1d4818d058`) |
| DocuArchiCore | yes | implementation_required | Coordinación OpenSpec, documentación canónica y E2E; sin código productivo ni pruebas C# nuevas | done | https://github.com/miguelurueta/DocuArchiCore/pull/688 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | No requiere contratos transversales nuevos | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | Frontend fuera de alcance | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Proyección edit-only para identificación histórica y contrato rowVersion | manual | https://github.com/miguelurueta/MiApp.DTOs/pull/191 | pending | merged (`4ac9701255f65d2c13b3055454a7e55bd573dc89`) |
| MiApp.Services | yes | implementation_required | Mapeo, responsable inválido edit-only, errores y observabilidad | manual | https://github.com/miguelurueta/MiApp.Services/pull/311 | pending | merged (`92453c292ff6f95fe9729027a2695d4e2f4fe7ca`) |
| MiApp.Repository | yes | implementation_required | Resultado estable post-commit y evidencia MySQL de concurrencia/rollback | manual | https://github.com/miguelurueta/MiApp.Repository/pull/199 | pending | merged (`642acbfdfab76f4ca499a435c0eae02e590027b4`) |
| MiApp.Models | no | no_code_change | El baseline ya contiene los modelos internos necesarios | n/a | n/a | n/a | n_a |

## Operating Rule

- Solo los repos marcados `implementation_required` autorizan ramas, commits y PRs funcionales.
- `DocuArchiCore` conserva únicamente OpenSpec, documentación, tooling/E2E y evidencia coordinada.
- La secuencia obligatoria es `MiApp.DTOs` → `MiApp.Repository` → `MiApp.Services` → `DocuArchi.Api` → `DocuArchiCore`.
- `MiApp.Models`, `DocuArchiCore.Abstractions`, `DocuArchiCore.Web` y el repositorio React no deben modificarse.
- No ejecutar implementación desde clones auxiliares detectados por el inventario; usar exclusivamente las rutas canónicas declaradas en `openspec/context/multi-repo-context.md`.

## Publication Record

- Publicación manual autorizada el 2026-10-12 porque `Assert-OpenSpecReviewGate` exige rígidamente `specs/jira-scrum-423/spec.md`, mientras este FIX modifica correctamente la capacidad existente `jira-scrum-402`.
- No se restauró el spec artificial eliminado durante el refinamiento arquitectónico y no se modificó `opsxj` dentro de SCRUM-423.
- Las ramas se publicaron y los cinco PR quedaron abiertos sin auto-merge.
- Los satélites fueron validados y fusionados el 2026-10-12 en el orden declarado: DTOs, Repository, Services y API.
- La reconstrucción completa continúa reservada para el PR final de DocuArchiCore, ya con los cuatro satélites integrados.
- El snapshot final se fija en `build-manifest.json`; no se permite usar por fallback el manifiesto activo de otro cambio.

## Dependency Resolution

Schema version: 1.0
Source: architectural refinement after `opsxj:orchestrate:new`

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
|---|---|---|---|---|---|---|---|
| none | n/a | n/a | n/a | n/a | n/a | n/a | No external repository dependency is pinned during planning |
