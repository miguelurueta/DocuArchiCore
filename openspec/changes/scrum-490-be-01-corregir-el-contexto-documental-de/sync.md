# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-490`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-490`
- Summary: `BE-01 — Corregir el contexto documental de las tres entradas al workbench`
- Coordinator change: `openspec/changes/scrum-490-be-01-corregir-el-contexto-documental-de/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Catch focal del alta y correlación con logger | done | https://github.com/miguelurueta/DocuArchi.Api/pull/258 | pending | in_review |
| DocuArchiCore | yes | implementation_required | Pruebas, evidencias y documentación integradas | pending | https://github.com/miguelurueta/DocuArchiCore/pull/761 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Contrato aditivo de contexto documental y semántica del trámite | pending | https://github.com/miguelurueta/MiApp.DTOs/pull/204 | pending | merged |
| MiApp.Services | yes | implementation_required | Mapper compartido, contrato documental y errores seguros | done | https://github.com/miguelurueta/MiApp.Services/pull/331 | pending | merged |
| MiApp.Repository | yes | implementation_required | FK concreta, dirección persistida y hechos confirmados del alta | done | https://github.com/miguelurueta/MiApp.Repository/pull/220 | pending | merged |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-490` only in rows with `Impacta? = yes`.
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

## Delta técnico implementado; adopción autorizada

La Impact Matrix refleja la corrección del bootstrap autorizada explícitamente por el usuario con «autorizado» después de revisar la propuesta. El original se conserva en Evidencias/ConciliacionPlan de la carpeta propia SCRUM-490. Identidad y flowRunId conservados; no hay PRs satélite, checks o merges declarados como ejecutados. El PR coordinador #761 se recuperó mediante consulta real de GitHub.

| Repositorio | Responsabilidad y delta local | Commit local | Secuencia prevista |
|---|---|---|---|
| MiApp.DTOs | Contexto y hechos documentales aditivos del alta; semántica del ID | 990452502d1bae180d0f0b19b103a053028bb820 | 1 |
| MiApp.Repository | FK concreta/dirección, diagnóstico de activo y hechos Q08 precommit | 1eead0dd46a16b5357b65e385d6c94945a9ffad0 | 2 tras DTOs |
| MiApp.Services | Mapper común, proyección documental y rechazo de flujo sin inicio completo | c2a9fb14fb1521f4636d073604aeaa67e004369f | 3 tras DTOs/Repository |
| DocuArchi.Api | Catch focal de RegistrarEntrante y correlación con logger | 9fca220fa1214c27dad155313beeab245b40df29 | 4 tras Services |
| DocuArchiCore | Pruebas, documentos y evidencias del cambio | árbol local | 5 integración final |
| MiApp.Models / DocuArchiCore.Abstractions | Contexto de compilación; sin delta funcional | bases en manifiesto | sin PR funcional |

Fuentes aisladas: .tmp/scrum490-workspaces/. Manifiesto: Docs/Radicacion/Tramite/Core/SCRUM-490-contexto-documental-workbench/Evidencias/fuentes-y-checkouts.json. Los checkouts originales conservan su estado inicial observado; las ramas se verificaron además por reflog, sin escrituras.

Para cada traspaso funcional rigen explícitamente [AGENTS](../../../AGENTS.md), [LEG-01..08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Consumidores, contrato, causa/sanitización/correlación Production y evidencia vigente por requisito/miembro están en architecture-review.json y la carpeta propia del SCRUM. No se heredan automáticamente a repos hermanos ni ordenan una migración histórica general.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
