# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-508`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-508`
- Summary: `PROMPT ARQUITECTÓNICO — Preferencias personales del sidebar`
- Coordinator change: `openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoints autenticados, frontera de errores, DI y OpenAPI | done | https://github.com/miguelurueta/DocuArchi.Api/pull/276 | done | archived |
| DocuArchiCore | yes | implementation_required | coordinacion, pruebas integradas y documentacion SCRUM-508 | done | https://github.com/miguelurueta/DocuArchiCore/pull/813 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos aditivos fusionados y verificados | done | https://github.com/miguelurueta/MiApp.DTOs/pull/214 | done | archived |
| MiApp.Services | yes | implementation_required | propietario acreditado, validacion y caso de uso de preferencias | done | https://github.com/miguelurueta/MiApp.Services/pull/349 | done | archived |
| MiApp.Repository | yes | implementation_required | vinculos de identidad y persistencia transaccional de revision | done | https://github.com/miguelurueta/MiApp.Repository/pull/239 | done | archived |
| MiApp.Models | yes | implementation_required | modelo interno de preferencia vinculado al usuario de Gestion | done | https://github.com/miguelurueta/MiApp.Models/pull/155 | done | archived |

## Operating Rule

Run `opsxj:new SCRUM-508` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope


## Legibilidad en traspasos

- Incluir AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) en cada traspaso a repos hermanos; no se heredan automaticamente. Exigir nombres descriptivos en espanol, XML util, validacion del codigo y codeReadabilityReview vigente por miembro.

- Para documentacion aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08); el coordinador valida localmente las fuentes del alcance al cierre, sin tareas nuevas en CI.

## Dependency Resolution

Schema version: 1.0
Source: scrum-508-refinement

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DocuArchi.Api | development_dependency | merged_base | https://github.com/miguelurueta/DocuArchi.Api.git | d91993e76f9ce940cf92753b3bf0744cfeff6248 | n/a | merged | MERGED_BASELINE |
| MiApp.DTOs | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.DTOs.git | afb0e0942f75dd24fe21c86056278bfdea377c3a | n/a | merged | MERGED_BASELINE |
| MiApp.Models | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Models.git | b70aa224a1fde396d353fef5a6f92fc04d1f55f3 | n/a | merged | MERGED_BASELINE |
| MiApp.Repository | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Repository.git | 58fa487a3edc1a12194a9eda84d4885ad931cc1d | n/a | merged | MERGED_BASELINE |
| MiApp.Services | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Services.git | ba921b0f4ca50227eb589360bb0f4ccaaa731790 | n/a | merged | MERGED_BASELINE |
## Unidad final integrada

Las filas de Dependency Resolution conservan la selección histórica congelada del plan. El manifiesto final fija los merges reales de las dependencias; Core usa el último commit funcional y permite únicamente documentación/metadata posterior. Véase [integración final](../../../Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/10-Integracion.md). Full_reconstruct de esta unidad aprobado en el run 49407526446; atestacion descargada y contrastada contra los siete SHA. El merge Core espera los checks de la actualizacion exclusivamente operativa.
## Cierre verificado antes de archivo

Core #813 fusionado en 03210d16f0a68df50c0ff6d8a279ebf558562604, full_reconstruct 49407526446 aprobado y siete destinos locales verificados con build exit 0. Las tareas 10.4/10.5 se completan después de esos hechos. El PR de archivo, su CI y Jira se verifican remotamente por el flujo canónico.
