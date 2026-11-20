# Borradores publicados y estado de CI

Se completa 1.4 con cinco PR satelite y la coordinadora 756 en borrador; sus SHA se verificaron contra GitHub. Las protecciones y ramas main se conservan, sin force push, merges ni despliegue.

| Repositorio | PR |
|---|---|
| MiApp.Models | https://github.com/miguelurueta/MiApp.Models/pull/144 |
| MiApp.DTOs | https://github.com/miguelurueta/MiApp.DTOs/pull/205 |
| MiApp.Repository | https://github.com/miguelurueta/MiApp.Repository/pull/227 |
| MiApp.Services | https://github.com/miguelurueta/MiApp.Services/pull/337 |
| DocuArchi.Api | https://github.com/miguelurueta/DocuArchi.Api/pull/263 |
| DocuArchiCore | https://github.com/miguelurueta/DocuArchiCore/pull/756 |

GitHub Actions rechazo los seis jobs iniciales antes de ejecutar pasos: informa pagos fallidos o necesidad de revisar el limite de gasto. Los logs de ejecucion no existen porque los jobs no arrancaron. [Anotaciones reales](Evidencias/release-preparation/ci-initial-annotations.json), [PRs y SHA](Evidencias/release-preparation/published-draft-prs.json).

El titular debe revisar Billing & plans para permitir nuevas ejecuciones. No se cambian ajustes financieros ni se relajan checks. La reconstruccion local desde SHA remotos y las pruebas operativas no sustituyen CI remota. Se incorporan tambien los ensayos posteriores de PDF 4 MiB y DECRETO 1080, con confirmaciones del usuario y sin adjuntar sus copias privadas al repositorio.
