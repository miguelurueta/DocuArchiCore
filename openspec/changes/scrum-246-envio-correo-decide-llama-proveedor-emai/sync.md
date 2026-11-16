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
