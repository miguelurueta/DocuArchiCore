# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-380`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-380`
- Summary: `NOTIFICACIONES-DESACOPLADAS`
- Coordinator change: `openspec/changes/scrum-380-notificaciones-desacopladas/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | claim `emp`, respuesta exitosa con alarma y DI modular | pending | pending | pending | todo |
| DocuArchiCore | yes | implementation_required | coordinación OpenSpec, pruebas integradas, documentación y E2E | done | pending | pending | in_progress |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | resultado de notificación retrocompatible y contrato de correo vigente | pending | pending | pending | todo |
| MiApp.Services | yes | implementation_required | composición del correo, llamada poscommit y traducción de alarmas | pending | pending | pending | todo |
| MiApp.Repository | yes | implementation_required | contexto server-side y destinatarios individuales/grupales | pending | pending | pending | todo |
| MiApp.Models | yes | implementation_required | proyección de notificación y resultado durable de terminación | pending | pending | pending | todo |

## Operating Rule

Run `opsxj:new SCRUM-380` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Integration Sequence

1. `MiApp.DTOs` y `MiApp.Models`: contratos compatibles sin retirar campos existentes.
2. `MiApp.Repository`: resolución server-side de contexto y destinatarios sobre los modelos nuevos.
3. `MiApp.Services`: fábrica de solicitud y coordinación poscommit sobre DTOs/Models/Repository.
4. `DocuArchi.Api`: propagación del claim `emp`, mapeo, alarma y DI.
5. `DocuArchiCore`: reconstrucción integrada, pruebas, documentación, preflight y E2E.

No se abre PR funcional para `DocuArchiCore.Abstractions` ni `DocuArchiCore.Web`. No se admiten PR vacíos de trazabilidad.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| MiApp.DTOs | contrato compartido | branch SCRUM-380 desde `main` saneado | origin | pending | pending | pending | requerido por Services/API/tests |
| MiApp.Models | modelo compartido | branch SCRUM-380 desde `main` saneado | origin | pending | pending | pending | requerido por Repository/Services/tests |
| MiApp.Repository | resolución de destinatarios | branch SCRUM-380 desde `main` saneado | origin | pending | pending | pending | depende de Models |
| MiApp.Services | integración poscommit | branch SCRUM-380 desde `main` saneado | origin | pending | pending | pending | depende de DTOs/Models/Repository |
| DocuArchi.Api | claim, DI y respuesta | branch SCRUM-380 desde `main` saneado | origin | pending | pending | pending | depende de DTOs/Services |
