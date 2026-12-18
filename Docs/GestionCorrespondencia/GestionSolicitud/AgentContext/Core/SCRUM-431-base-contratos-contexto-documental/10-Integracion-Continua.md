# CI obligatorio de SCRUM-431

La instrucción vigente del usuario reemplaza la política anterior sin CI. Los seis repositorios con código (MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api y DocuArchiCore) deben ejecutar CI remoto y obtener success en el SHA revisado antes del merge.

Se reutiliza multirepo-backend-build.yml. Los satélites se validan en orden DTOs/Models → Repository → Services → API; Core valida la reconstrucción coordinada. El manifiesto versionado de SCRUM-431 fija siete SHA, incluido Abstractions como dependencia sin cambios propios. Las ramas de integración publicadas se usan explícitamente; no se valida otra solicitud ni se escogen referencias arbitrarias.

DTOs y Models ya tienen CI iniciado; los demás siguen pendientes. Un workflow iniciado, omitido o un PASS local no acreditan CI exitoso. Los runId, URL, SHA, jobs y conclusiones se registran en Evidencias/CI. La revisión documental DOC permanece local y no se añaden nuevos jobs documentales.

La evidencia E2E con login y datos reales se conserva separada de los jobs remotos; no se atribuyen esos datos a GitHub Actions. El merge y el archivo continúan pendientes hasta superar los controles.
