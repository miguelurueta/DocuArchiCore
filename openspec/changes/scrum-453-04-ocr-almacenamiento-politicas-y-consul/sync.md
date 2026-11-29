# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-453`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-453`
- Summary: `04 - OCR almacenamiento: politicas y consulta autorizada`
- Coordinator change: `openspec/changes/scrum-453-04-ocr-almacenamiento-politicas-y-consul/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | rutas nuevas administrativas y consulta autorizada con DI modular | done | https://github.com/miguelurueta/DocuArchi.Api/pull/271 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | coordinacion, SQL, pruebas, documentacion y validacion integral | ok | https://github.com/miguelurueta/DocuArchiCore/pull/800 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos publicos aditivos de politica, operaciones y consulta textual | done | https://github.com/miguelurueta/MiApp.DTOs/pull/210 | pending | merged |
| MiApp.Services | yes | implementation_required | administracion, autorizacion vigente y consulta sin extraccion HTTP | done | https://github.com/miguelurueta/MiApp.Services/pull/345 | pending | merged |
| MiApp.Repository | yes | implementation_required | persistencia administrativa idempotente y lecturas autorizadas acotadas | done | https://github.com/miguelurueta/MiApp.Repository/pull/235 | pending | merged |
| MiApp.Models | yes | implementation_required | modelos internos de consulta y comandos administrativos durables | done | https://github.com/miguelurueta/MiApp.Models/pull/151 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-453` only in rows with `Impacta? = yes`.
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
