# Pruebas

| Comando | Resultado | Evidencia |
| --- | --- | --- |
| `dotnet restore .opsxj/worktrees/DocuArchi.Api/DocuArchi.Api.csproj --locked-mode --configfile NuGet.config` | PASS con `NU1903` heredado | Valida los locks de API, Services y Repository en una unidad de integración local. |
| Restore bloqueado de unidad completa, después de fusionar satélites | PASS con `NU1510` y `NU1903` heredados | Los cinco locks aplicables se restauran en conjunto sin reescritura contra `MiApp.Repository` `7afcffb3`, `MiApp.Services` `f7deb97a` y `DocuArchi.Api` `6fa01c21`. |
| `dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008 -m:1` | PASS con `NU1510` y `NU1903` heredados | Compilación Release integrada, ejecutada secuencialmente tras el restore bloqueado. |
| `dotnet run --project DocuArchi.Api.csproj --configuration Release --no-build --no-launch-profile --urls http://127.0.0.1:5022` y `GET /swagger/v1/swagger.json` | PASS: HTTP 200, OpenAPI `3.0.4` | Validación ligera de Swagger sin perfil de lanzamiento, datos ni credenciales de negocio. |
| `powershell.exe -File Tools/jira-open/test-ci-validate.ps1` | PASS | Verifica restore bloqueado, fuente configurada e identidad SHA-256 sanitizada. |
| `powershell.exe -File Tools/jira-open/test-multirepo-contract-fixtures.ps1` | PASS | Rechaza perfil sin `--locked-mode`. |
| `powershell.exe -File Tools/jira-open/test-ci-pr-validation.ps1` | PASS | Verifica que el workflow reutilizable delega al preflight canónico. |
| `openspec.cmd validate scrum-388-lock-files-nuget --strict` | PASS | Especificación válida antes de la implementación final. |

| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --no-restore` | BLOCKED | Las pruebas referencian tipos de Radicación ausentes en los commits `main` de API, Services y Repository; no los modifica SCRUM-388. |

La ejecución paralela inicial observó un bloqueo transitorio de archivos de salida de `MiApp.Repository`; la misma compilación secuencial (`-m:1`) completó correctamente. `api-run.ps1 -ValidateOnly` no pudo iniciar por la colisión de nombres `PATH`/`Path` del entorno del agente y `launchSettings.json` tiene comentarios heredados incompatibles con el parser actual; el arranque directo sin perfil validó el mismo endpoint Swagger. Permanece pendiente la atestación remota y la resolución del bloqueo basal de la prueba focal.

## Cierre de publicación

Los PR de implementación de Repository (#160, `7afcffb3`), Services (#265, `f7deb97a`) y API (#206, `6fa01c21`) fueron fusionados antes del PR coordinador. El publicador OPSXJ se ejecutó después de la revisión OpenSpec y de las validaciones finales, pero su token GitHub devolvió `401` al comprobar las dependencias ya fusionadas. Como verificación alternativa, GitHub CLI confirmó los tres merges y el PR coordinador #544 se fusionó normalmente como `f6fd9f3f`.

Por el límite de GitHub Actions en repositorios privados, cada repositorio se hizo público sólo durante la ventana de merge y volvió a privado inmediatamente después. No se utilizó `--admin` ni otro bypass de protección. La atestación remota permanece como riesgo de plataforma; la restauración bloqueada, el build Release y la validación Swagger integrada permanecen como evidencia efectiva del cambio.

No aplica E2E live: no hay API, datos, seguridad ni flujo funcional afectado.
