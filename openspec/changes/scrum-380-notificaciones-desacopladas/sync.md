# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-380`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-380`
- Summary: `NOTIFICACIONES-DESACOPLADAS`
- Coordinator change: `openspec/changes/scrum-380-notificaciones-desacopladas/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | claim `emp`, respuesta con alarma y DI | done | https://github.com/miguelurueta/DocuArchi.Api/pull/232 | pending | merged |
| DocuArchiCore | yes | implementation_required | coordinación OpenSpec, pruebas integradas, documentación y E2E | done | https://github.com/miguelurueta/DocuArchiCore/pull/646 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/179 | pending | merged |
| MiApp.Services | yes | implementation_required | composición, despacho poscommit y alarmas | done | https://github.com/miguelurueta/MiApp.Services/pull/299 | pending | merged |
| MiApp.Repository | yes | implementation_required | contexto server-side y destinatarios individuales/grupales | done | https://github.com/miguelurueta/MiApp.Repository/pull/191 | pending | merged |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/126 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-380` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

El 2026-10-04 se autorizó explícitamente publicar, mergear, archivar y transicionar Jira mediante el flujo orquestado. Esta autorización no habilita `EmailDispatch:EnableDispatchService`: el rollout continúa apagado y el E2E real documentado sigue siendo un gate operativo obligatorio previo a su activación.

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
| MiApp.DTOs | contrato compartido | checkout local `scrum-380-notificaciones-desacopladas` | origin | `9fd45380a0f3907e2e494d9f8d1e5b488e45af41` | https://github.com/miguelurueta/MiApp.DTOs/pull/179 | merged | requerido por Services/API/tests |
| MiApp.Models | modelo compartido | checkout local `scrum-380-notificaciones-desacopladas` | origin | `8328ba562da08ac93ab0dca58a0f419cc5f442b5` | https://github.com/miguelurueta/MiApp.Models/pull/126 | merged | requerido por Repository/Services/tests |
| MiApp.Repository | resolución de destinatarios | checkout local `scrum-380-notificaciones-desacopladas` | origin | `e19baf4b79858bdd301cb96b19cae560a13f4492` | https://github.com/miguelurueta/MiApp.Repository/pull/191 | merged | depende de Models |
| MiApp.Services | coordinación poscommit y correo | checkout local `scrum-380-notificaciones-desacopladas` | origin | `f26cba08d8cee42eeda63a6180ff02884f771002` | https://github.com/miguelurueta/MiApp.Services/pull/299 | merged | depende de DTOs/Models/Repository |
| DocuArchi.Api | claim empresarial, mapping y DI | checkout local `scrum-380-notificaciones-desacopladas` | origin | `ee557a93bfd8a695d666eb3ec8cef6ce53289e97` | https://github.com/miguelurueta/DocuArchi.Api/pull/232 | merged | depende de Services y contratos compartidos |

## Local Materialization

Los checkouts canónicos —no los worktrees temporales de preparación— quedaron posicionados en `scrum-380-notificaciones-desacopladas`:

| Repo | Ruta local | Evidencia |
|---|---|---|
| DocuArchiCore | `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore` | OpenSpec, documentación y pruebas focales accesibles desde la raíz |
| DocuArchi.Api | `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api` | HEAD `ee557a93` |
| MiApp.DTOs | `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs` | HEAD `9fd45380` |
| MiApp.Models | `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models` | HEAD `8328ba56` |
| MiApp.Repository | `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository` | HEAD `e19baf4b` |
| MiApp.Services | `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services` | HEAD `f26cba0d` |

La implementación local está completa y autorizada para publicación remota mediante el orquestador. El E2E real fue trasladado al gate operativo obligatorio de `13-Gate-Operativo-Pendiente.md`; publicar y mergear no habilita el rollout.
