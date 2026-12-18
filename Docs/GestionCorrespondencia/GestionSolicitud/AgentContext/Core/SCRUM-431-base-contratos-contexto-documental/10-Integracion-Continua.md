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
| DocuArchiCore | [50320097094: reconstrucción final](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50320097094) | [817 pendiente de integración final](https://github.com/miguelurueta/DocuArchiCore/pull/817) |

Core reconstruyó los siete SHA exactos del manifiesto. La unidad `ae9bddf0e3fee31e2137762d3639221655ca9a5cc99618ce775cef5151e82c2b` aprobó backend-build, docs-structure, node-e2e y opsxj-tests. El SHA funcional de Core es `e04c4aad7de3ab4605ac554b13d377b568357d05`; el HEAD enviado fue `6e494ebd096db7e6b8496b831e34b19fbb4708bc`. Se conservan [plan](Evidencias/CI/validation-plan.json) y [atestación remota](Evidencias/CI/validation-attestation.json). Los commits posteriores actualizan metadatos; su gate verifica la aplicabilidad de la atestación antes del merge. También pasó tooling en el último HEAD remoto observado `821c57d30fe9ae7c34a561a12863eb5585d17fa1` ([50315816830](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50315816830)); el HEAD final volverá a comprobarse.

La evidencia E2E con login y datos reales se conserva separada de los jobs remotos; no se atribuyen esos datos a GitHub Actions. El merge y el archivo continúan pendientes hasta superar los controles.

Historial conservado: tooling de Core falló antes de las pruebas por rutas largas en checkout (50236536177 y 50236544641). Se habilitó core.longpaths antes del checkout; las nuevas ejecuciones aprobaron. La reconstrucción 50236544669 se canceló como reemplazada y no se presenta como PASS. La suite orquestada incluye los nueve casos específicos del guard; no se amplió el baseline ni se alteraron las configuraciones personales.

El gate 50319434345 bloqueó el HEAD final de metadatos: tasks.md cambió para registrar tareas completadas y ese archivo no está permitido para reutilizar una atestación anterior. Se fija un nuevo snapshot y se ejecuta otra reconstrucción completa, conservando este fallo y los éxitos anteriores. El resultado de esa nueva unidad es condición del merge final de Core.

La reconstrucción final [50320097094](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50320097094) pasó sobre el snapshot funcional `05a21ce784fb74b7ef3e37e8f6ed5c2339283f2f`, HEAD enviado `dd40719b370bcb37363a38e7ee527795b7220175`, unidad `sha256:e5214da975852bf86a7256ea69c369de1a2d7eb304eec59f68e78da5bb2af172`. Tooling [50320096843](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50320096843) también pasó. La atestación y el plan principales corresponden a esta unidad; los iniciales se conservan con el sufijo 50237466800. Esta nueva reconstrucción resuelve el bloqueo por tasks.md sin ampliar el allowlist.
