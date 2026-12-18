# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-431`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-431`
- Summary: `AGENTE-REDACTOR-RESPUESTA-CONTRATOS`
- Coordinator change: `openspec/changes/scrum-431-agente-redactor-respuesta-contratos/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | base HTTP y E2E real aprobados; publicación pendiente | pending | https://github.com/miguelurueta/DocuArchi.Api/pull/278 | pending | merged |
| DocuArchiCore | yes | implementation_required | OpenSpec y refinamiento SCRUM-431 | done | https://github.com/miguelurueta/DocuArchiCore/pull/817 | pending | pr_created |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/215 | pending | merged |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/351 | pending | merged |
| MiApp.Repository | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Repository/pull/240 | pending | merged |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/156 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-431` only in rows with `Impacta? = yes`.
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
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |

## Implementación y validación local actual

Contrato HTTP concretado con idRespuestaRadicado opcional y fuentes RA/WF/respuesta. 132 pruebas aprobadas y 11 intercambios E2E reales con un login. Ámbito persistido existente reutilizado, sin nueva clave ni DDL. La entrega parcial del adaptador (commit 4f9b052) y los intentos previos se conservan en evidencias históricas; ya no representan bloqueos vigentes. Publicación/merge/archivo aún pendientes.

Commits locales: DocuArchi.Api `3c3ab157dbfb39736f8a01b08bd9dc1f5a34f813`; MiApp.DTOs `77d66d1559bac087c4544ee1e71bb3c6146c0219`; MiApp.Models `c1f7d627b62e8403a361211a2f9811423b174730`; MiApp.Repository `07acd0c6d8b3bf03be514858ae0527d5525f41aa`; MiApp.Services `d46f8481e89e9206aae79fe17348304539d7068c`.