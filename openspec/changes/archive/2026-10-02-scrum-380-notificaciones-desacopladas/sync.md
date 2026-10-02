# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-380`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-380`
- Summary: `NOTIFICACIONES-DESACOPLADAS`
- Coordinator change: `openspec/changes/scrum-380-notificaciones-desacopladas/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | claim `emp`, respuesta exitosa con alarma y DI modular | local branch | not authorized | blocked by E2E | implemented_local |
| DocuArchiCore | yes | implementation_required | coordinación OpenSpec, pruebas integradas, documentación y E2E | done locally | not authorized | blocked by E2E | implemented_local |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | resultado de notificación retrocompatible y contrato de correo vigente | local branch | not authorized | blocked by E2E | implemented_local |
| MiApp.Services | yes | implementation_required | composición del correo, llamada poscommit y traducción de alarmas | local branch | not authorized | blocked by E2E | implemented_local |
| MiApp.Repository | yes | implementation_required | contexto server-side y destinatarios individuales/grupales | local branch | not authorized | blocked by E2E | implemented_local |
| MiApp.Models | yes | implementation_required | proyección de notificación y resultado durable de terminación | local branch | not authorized | blocked by E2E | implemented_local |

## Operating Rule

Run `opsxj:new SCRUM-380` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

La continuación autorizada es exclusivamente local. `PR`, publicación, Jira y archive remoto permanecen sin autorización; `implemented_local` significa que el checkout normal contiene los commits y pasó las verificaciones locales, no que exista un PR o despliegue.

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
| MiApp.DTOs | contrato compartido | checkout local `scrum-380-notificaciones-desacopladas` | local | `9fd45380a0f3907e2e494d9f8d1e5b488e45af41` | not authorized | implemented_local | requerido por Services/API/tests |
| MiApp.Models | modelo compartido | checkout local `scrum-380-notificaciones-desacopladas` | local | `8328ba562da08ac93ab0dca58a0f419cc5f442b5` | not authorized | implemented_local | requerido por Repository/Services/tests |
| MiApp.Repository | resolución de destinatarios | checkout local `scrum-380-notificaciones-desacopladas` | local | `e19baf4b79858bdd301cb96b19cae560a13f4492` | not authorized | implemented_local | depende de Models |
| MiApp.Services | integración poscommit | checkout local `scrum-380-notificaciones-desacopladas` | local | `6662c2c7254155a0bfd45f5458474bd15069d0ca` | not authorized | implemented_local | depende de DTOs/Models/Repository |
| DocuArchi.Api | claim, DI y respuesta | checkout local `scrum-380-notificaciones-desacopladas` | local | `ee557a93bfd8a695d666eb3ec8cef6ce53289e97` | not authorized | implemented_local | depende de DTOs/Services |

## Local Materialization

Los checkouts canónicos —no los worktrees temporales de preparación— quedaron posicionados en `scrum-380-notificaciones-desacopladas`:

| Repo | Ruta local | Evidencia |
|---|---|---|
| DocuArchiCore | `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore` | OpenSpec, documentación y pruebas focales accesibles desde la raíz |
| DocuArchi.Api | `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api` | HEAD `ee557a93` |
| MiApp.DTOs | `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs` | HEAD `9fd45380` |
| MiApp.Models | `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models` | HEAD `8328ba56` |
| MiApp.Repository | `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository` | HEAD `e19baf4b` |
| MiApp.Services | `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services` | HEAD `6662c2c7` |

La implementación local está completa y OpenSpec fue archivado localmente en `openspec/changes/archive/2026-10-02-scrum-380-notificaciones-desacopladas/`. El E2E real fue trasladado al gate operativo obligatorio de `13-Gate-Operativo-Pendiente.md`; la publicación y el archive `opsxj` remoto permanecen no ejecutados y no autorizados. Ninguna de esas acciones habilita el rollout.
