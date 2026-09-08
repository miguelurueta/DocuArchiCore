# Cambios técnicos

| Repo | Archivos | Responsabilidad |
| --- | --- | --- |
| DocuArchiCore | `NuGet.config`, `Directory.Build.props`, dos locks, `Tools/jira-open`, workflow y pruebas | Fuente autorizada, política, validación y reporte de identidades. |
| DocuArchi.Api | `Directory.Build.props`, `packages.lock.json` | Grafo bloqueado de la frontera HTTP sin cambiar API. |
| MiApp.Services | `Directory.Build.props`, `packages.lock.json` | Grafo bloqueado de servicios sin cambio funcional. |
| MiApp.Repository | `Directory.Build.props`, `packages.lock.json` | Grafo bloqueado de persistencia sin cambio de SQL. |

`NuGet.config` elimina fuentes implícitas y autoriza sólo `nuget.org` mediante `packageSourceMapping`. El perfil canónico y `ci-validate.ps1` usan `dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config`; CI invoca el preflight antes del build `--no-restore`.

El reporte `local_preflight` contiene `lockFiles[].path` y `lockFiles[].sha256`; ambos son relativos al repositorio materializado y no exponen rutas locales ni credenciales.
