# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-506`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-506`
- Summary: `RBAC-BE-04 — Asignar y revocar permisos de perfiles (2 APIs)`
- Coordinator change: `openspec/changes/scrum-506-rbac-be-04-asignar-y-revocar-permisos-de/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Dos POST R10/R11, DI modular y pruebas HTTP/MySQL | done | https://github.com/miguelurueta/DocuArchi.Api/pull/274 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/809 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Contrato cerrado y resultado publico R10/R11 | done | https://github.com/miguelurueta/MiApp.DTOs/pull/213 | pending | merged |
| MiApp.Services | yes | implementation_required | Casos de uso de concesiones y mapping publico | done | https://github.com/miguelurueta/MiApp.Services/pull/348 | pending | merged |
| MiApp.Repository | yes | implementation_required | Repositorio de concesiones y lista cerrada de insercion | done | https://github.com/miguelurueta/MiApp.Repository/pull/238 | pending | merged |
| MiApp.Models | yes | implementation_required | Estado interno transaccional de concesion | done | https://github.com/miguelurueta/MiApp.Models/pull/154 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-506` only in rows with `Impacta? = yes`.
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

## Implementación local revisada

Las ramas oficiales del ticket contienen los commits locales registrados en `Docs/Architecture/Administracion/Core/SCRUM-506-api-permisos-perfil/evidencias/commits-implementacion.json`. Los estados `pending/todo` de arriba describen publicación/archivo; no sustituyen evidencia de implementación ni significan que se hayan creado PRs satélite.

Contrato y dependencias reales: Models y DTOs aditivos; Repository consume Models; Services consume DTOs/Models/Repository; API consume los cuatro; Core integra. La secuencia compatible y los gates previstos constan en PR Plan del diseño; todavía no se ha ejecutado publicación remota de estos commits.

Validación: build API sin errores; 258/258 pruebas administrativas con dos fixtures MySQL 5.1.37 independientes, 22 solicitudes TCP Production con login real y cinco controles del runner. DOC local: 59 símbolos, cuatro diagramas, dos casos; LEG: 20 miembros por hash. Revisión final ERR/DOC/LEG y commits en `architecture-review.json`; evidencia DOC final en `evidencias/documentacion-local-final.json`, fuera del árbol Docs revisado. Se preservaron tres archivos locales ajenos y se cerraron los recursos temporales.

## Recorrido real autorizado posterior

Login real 141, docuarchi:3306, perfil E2E_RBAC_CONSULTA_A (6), permiso ADM_MENU_VER (1), un miembro. R11/replay y R10/replay: cuatro POST 200; tres GET 200, 24 comprobaciones aprobadas, eventos 14/15, cierre activo con fecha de asignación renovada y otras tablas RBAC sin cambios por hash. El verificador se reanudó por SHA1 binario, conservando claves; la pausa y recuperación constan en el informe. Host temporal detenido. Evidencia propia: Docs/Architecture/Administracion/Core/SCRUM-506-api-permisos-perfil/07-E2E-Base-Real-Autorizada.md y evidencias/recorrido-real-final.json. No acredita React ni despliegue remoto; publicación continúa pendiente.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
