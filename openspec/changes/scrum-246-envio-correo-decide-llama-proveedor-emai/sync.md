# Coordinacion SCRUM-246 — adjuntos opcionales

## Revision local del 16 de noviembre de 2026

Secuencia de publicacion reconciliada en design.md con los cambios de adjuntos: Models/DTOs -> Repository -> Services -> API -> coordinador. Inventario actualizado, HEAD locales y hashes: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/Evidencias/final-local-review/manifest.json. La revision local 8.1 esta completada; no se declaran SHAs remotos de implementacion, PRs, CI ni reconstruccion aislada por una compilacion de los proyectos principales. 1.4 permanece abierta por sus criterios remotos.

Ampliación autorizada del alcance original; sin cambios al gabinete. Se conservan las tareas W01..W10.

| Repositorio | Impacto | Dependencias | Estado |
|---|---|---|---|
| MiApp.Models | implementation_required | none | Local, sin publicar |
| MiApp.DTOs | implementation_required | none | Local, sin publicar |
| MiApp.Repository | implementation_required | MiApp.Models, MiApp.DTOs | Local, sin publicar |
| MiApp.Services | implementation_required | MiApp.Models, MiApp.DTOs, MiApp.Repository | Local, sin publicar |
| DocuArchi.Api | implementation_required | MiApp.Services | Local, sin publicar |
| DocuArchiCore | implementation_required | MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | Local, sin publicar |
| DocuArchiCore.Abstractions | build dependency sin cambios | none | Baseline local |
| DocuArchiCore.Web | no aplica | none | Sin cambios |

Checkouts locales bajo .tmp/scrum246-workspace. Baselines y hashes del código en Evidencias/implementation-manifest.json. Los SHAs corresponden a baselines, no a cambios publicados. No hay SHAs futuros ni dependencias remotas certificadas. No se ejecutó publish, merge ni actualización de Jira. La migración solo se probó en MySQL desechable.

## Continuación en principal — 2026-11-05

Los checkouts activos son el coordinador principal y sus repositorios hermanos; `.tmp/scrum246-workspace` queda como referencia histórica. Los SHAs/ramas locales reales y hashes revisados figuran en `Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/Evidencias/worker-hardening/manifest.json`. No se representan esos HEADs como implementación comprometida o CI remota. Services y API tienen endurecimiento adicional; Repository/Models/DTOs conservan cambios de adjuntos previos.

## Commits preparados y revision vinculada

Cinco satelites y el coordinador tienen commits locales sobre baselines remotos comprobados. Datos en preparedCheckout y Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/Evidencias/release-preparation/prepared-commits.json. La PR coordinadora 756 sigue abierta en su rama original; se reconcilio su commit inicial sin modificar el arbol revisado, permitiendo actualizarla sin force push. La revision arquitectonica real paso en la copia preparada. No se ha publicado ni se certifica CI remota.

## PRs remotas en borrador

- DocuArchi.Api: https://github.com/miguelurueta/DocuArchi.Api/pull/263; SHA publicado eb971b2058e4fa2ed3ce80fc9a80371162b10e56.
- MiApp.DTOs: https://github.com/miguelurueta/MiApp.DTOs/pull/205; SHA publicado 832aa42183e3f6f966ce532f516fd372bf1e7ab8.
- MiApp.Models: https://github.com/miguelurueta/MiApp.Models/pull/144; SHA publicado 0696016bd27684da079e222bcd71c411d64d0665.
- MiApp.Repository: https://github.com/miguelurueta/MiApp.Repository/pull/227; SHA publicado 0c5070a364c5dcfcb1b1f8947a011a96ff62848f.
- MiApp.Services: https://github.com/miguelurueta/MiApp.Services/pull/337; SHA publicado c09666c1a831725d4463cf20783f9886cdc21784.
- DocuArchiCore: https://github.com/miguelurueta/DocuArchiCore/pull/756; SHA publicado 3b56ab92db0c90fa0243dfa6cae523a796036b66.

Los jobs de CI fueron rechazados antes de ejecutar pasos por facturacion o limite de gasto. No se modifican facturacion, protecciones ni credenciales. Los ensayos posteriores de PDF 4 MiB y DECRETO 1080 se agregan a la entrega del coordinador, conservando su evidencia original.

## Reconstruccion desde GitHub completada

Siete repositorios reconstruidos desde SHA remotos: 2e47280236091387108a0033bb4f203011f51e4f como snapshot funcional del coordinador. Manifiesto y validation-plan.json versionados; regresion completa local aprobada, sin mas envios reales. Tarea 8.3 completa: 58/63. Las cinco restantes mantienen gates de CI, publicacion, cierre y despliegue. La evidencia HTTP previa corresponde al entorno principal; la herramienta ahora compila tambien desde el conjunto reconstruido.

## Impact Matrix

| Repo | Impact | Impact Type | Reason | opsx:new | PR | opsx:archive | Status |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Reviewed Email delivery | done | https://github.com/miguelurueta/DocuArchi.Api/pull/263 | pending | in_review |
| DocuArchiCore | yes | implementation_required | Reviewed Email delivery | done | https://github.com/miguelurueta/DocuArchiCore/pull/756 | pending | in_review |
| DocuArchiCore.Abstractions | yes | traceability_only | Reviewed Email delivery | done | n/a | pending | in_review |
| DocuArchiCore.Web | no | traceability_only | Reviewed Email delivery | done | n/a | pending | not_required |
| MiApp.DTOs | yes | implementation_required | Reviewed Email delivery | done | https://github.com/miguelurueta/MiApp.DTOs/pull/205 | pending | in_review |
| MiApp.Services | yes | implementation_required | Reviewed Email delivery | done | https://github.com/miguelurueta/MiApp.Services/pull/337 | pending | in_review |
| MiApp.Repository | yes | implementation_required | Reviewed Email delivery | done | https://github.com/miguelurueta/MiApp.Repository/pull/227 | pending | in_review |
| MiApp.Models | yes | implementation_required | Reviewed Email delivery | done | https://github.com/miguelurueta/MiApp.Models/pull/144 | pending | in_review |
