# CI obligatorio de SCRUM-431

La instrucción vigente del usuario reemplaza la política anterior sin CI. Los seis repositorios con código (MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api y DocuArchiCore) deben ejecutar CI remoto y obtener success en el SHA revisado antes del merge.

Se reutiliza multirepo-backend-build.yml. Los satélites se validan en orden DTOs/Models → Repository → Services → API; Core valida la reconstrucción coordinada. El manifiesto versionado de SCRUM-431 fija siete SHA, incluido Abstractions como dependencia sin cambios propios. Las ramas de integración publicadas se usan explícitamente; no se valida otra solicitud ni se escogen referencias arbitrarias.

Los seis repositorios terminaron CI en success. Cada ejecución individual se consultó por el SHA revisado antes de integrar su PR. Los runId, URL, SHA y conclusiones se conservan en [resultado.json](Evidencias/CI/resultado.json) y [politica.json](Evidencias/CI/politica.json). La revisión documental DOC permanece local y no se añaden nuevos jobs documentales.

| Repositorio | CI remoto aprobado | PR |
|---|---|---|
| MiApp.DTOs | [50235093320](https://github.com/miguelurueta/MiApp.DTOs/actions/runs/50235093320) | [215 integrado](https://github.com/miguelurueta/MiApp.DTOs/pull/215) |
| MiApp.Models | [50235252731](https://github.com/miguelurueta/MiApp.Models/actions/runs/50235252731) | [156 integrado](https://github.com/miguelurueta/MiApp.Models/pull/156) |
| MiApp.Repository | [50236941233](https://github.com/miguelurueta/MiApp.Repository/actions/runs/50236941233) | [240 integrado](https://github.com/miguelurueta/MiApp.Repository/pull/240) |
| MiApp.Services | [50314961512](https://github.com/miguelurueta/MiApp.Services/actions/runs/50314961512) | [351 integrado](https://github.com/miguelurueta/MiApp.Services/pull/351) |
| DocuArchi.Api | [50316801375](https://github.com/miguelurueta/DocuArchi.Api/actions/runs/50316801375) | [278 integrado](https://github.com/miguelurueta/DocuArchi.Api/pull/278) |
| DocuArchiCore | [50320097094: reconstrucción final](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50320097094) | [817 integrado](https://github.com/miguelurueta/DocuArchiCore/pull/817) |

La primera reconstrucción aprobó los siete SHA del manifiesto de ese momento: unidad `ae9bddf0e3fee31e2137762d3639221655ca9a5cc99618ce775cef5151e82c2b`, SHA funcional `e04c4aad7de3ab4605ac554b13d377b568357d05` y HEAD enviado `6e494ebd096db7e6b8496b831e34b19fbb4708bc`. Su [plan](Evidencias/CI/validation-plan-50237466800.json) y [atestación](Evidencias/CI/validation-attestation-50237466800.json) se conservan como historia. La unidad final y los artefactos vigentes se identifican abajo; no se atribuye el manifiesto nuevo a la ejecución inicial.

La evidencia E2E con login y datos reales se conserva separada de los jobs remotos; no se atribuyen esos datos a GitHub Actions. Los seis PR de implementación ya están integrados. El archivo continúa sujeto a su propio CI y a la entrega local del flujo.

Historial conservado: tooling de Core falló antes de las pruebas por rutas largas en checkout (50236536177 y 50236544641). Se habilitó core.longpaths antes del checkout; las nuevas ejecuciones aprobaron. La reconstrucción 50236544669 se canceló como reemplazada y no se presenta como PASS. La suite orquestada incluye los nueve casos específicos del guard; no se amplió el baseline ni se alteraron las configuraciones personales.

El gate 50319434345 bloqueó un HEAD de metadatos: tasks.md cambió para registrar tareas completadas y ese archivo no permite reutilizar la atestación anterior. Se fijó otro snapshot y se ejecutó la reconstrucción completa final, conservando este fallo y los éxitos previos.

La reconstrucción final [50320097094](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50320097094) pasó sobre el snapshot funcional `05a21ce784fb74b7ef3e37e8f6ed5c2339283f2f`, HEAD enviado `dd40719b370bcb37363a38e7ee527795b7220175`, unidad `sha256:e5214da975852bf86a7256ea69c369de1a2d7eb304eec59f68e78da5bb2af172`. Tooling [50320096843](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50320096843) también pasó. La atestación y el plan principales corresponden a esta unidad; los iniciales se conservan con el sufijo 50237466800. Esta nueva reconstrucción resuelve el bloqueo por tasks.md sin ampliar el allowlist.

El último HEAD del PR 817, `a95123ae96c3ec3e608a6d7ca9c85d51f0c917f7`, aprobó [gate 50323400911](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50323400911) y [tooling 50323400967](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50323400967). Se integró el 18 de diciembre a las 15:26:11 UTC en `d941de7ec8e570e85e79b824fdd257d9045c95e8`; el árbol integrado coincide con el revisado. La ampliación posterior de la guía frontend es documental y se publica con su propia validación, sin cambiar los SHA productivos del manifiesto.
