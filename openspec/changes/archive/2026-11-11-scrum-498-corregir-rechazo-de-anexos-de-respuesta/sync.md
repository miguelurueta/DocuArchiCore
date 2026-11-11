# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-498`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-498`
- Summary: `Corregir rechazo de anexos de respuesta en estado inicial 0`
- Coordinator change: `openspec/changes/scrum-498-corregir-rechazo-de-anexos-de-respuesta/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | done | archived |
| DocuArchiCore | yes | implementation_required | Integración y evidencia SCRUM-498 | done | https://github.com/miguelurueta/DocuArchiCore/pull/768 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | done | archived |
| MiApp.Services | yes | implementation_required | D-01 a D-03 y D-11. Elegibilidad y diagnóstico integrados | done | https://github.com/miguelurueta/MiApp.Services/pull/333 | done | archived |
| MiApp.Repository | yes | implementation_required | D-11. Causa interna de persistencia integrada | done | https://github.com/miguelurueta/MiApp.Repository/pull/222 | done | archived |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | done | archived |

## Operating Rule

Run `opsxj:new SCRUM-498` only in rows with `Impacta? = yes`.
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

## Refinamiento vigente SCRUM-498

Las decisiones iniciales y su trazabilidad se conservan en evidence/initial-plan. D-11 actualiza la secuencia a Repository → Services → Core y mantiene la resolución HTTP observada en H-01. El informe de fase 7 vincula los commits revisados, la entrega development y las pruebas. [Revisión de implementación](architecture-review.json).
## Entrega final de fase 8

Repository #222, Services #333 y Core #768 quedaron integrados en main con CI aprobado. La entrega final verificó los siete checkouts principales y compiló la solución. Los tres archivos locales previos de la API conservaron sus hashes. [Recibo y evidencia final](evidence/final-delivery.json).