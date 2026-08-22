# Pruebas

| Comando | Resultado | Evidencia |
| --- | --- | --- |
| `dotnet restore .opsxj/worktrees/DocuArchi.Api/DocuArchi.Api.csproj --locked-mode --configfile NuGet.config` | PASS con `NU1903` heredado | Valida los locks de API, Services y Repository en una unidad de integración local. |
| Restore bloqueado de unidad completa, después de fusionar satélites | PASS con `NU1510` y `NU1903` heredados | Los cinco locks aplicables se restauran en conjunto sin reescritura contra `MiApp.Repository` `7afcffb3`, `MiApp.Services` `f7deb97a` y `DocuArchi.Api` `6fa01c21`. |
| `dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008 -m:1` | PASS con `NU1510` y `NU1903` heredados | Compilación Release integrada, ejecutada secuencialmente tras el restore bloqueado. |
| `powershell.exe -File Tools/jira-open/test-ci-validate.ps1` | PASS | Verifica restore bloqueado, fuente configurada e identidad SHA-256 sanitizada. |
| `powershell.exe -File Tools/jira-open/test-multirepo-contract-fixtures.ps1` | PASS | Rechaza perfil sin `--locked-mode`. |
| `powershell.exe -File Tools/jira-open/test-ci-pr-validation.ps1` | PASS | Verifica que el workflow reutilizable delega al preflight canónico. |
| `openspec.cmd validate scrum-388-lock-files-nuget --strict` | PASS | Especificación válida antes de la implementación final. |

| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --no-restore` | BLOCKED | Las pruebas referencian tipos de Radicación ausentes en los commits `main` de API, Services y Repository; no los modifica SCRUM-388. |

La ejecución paralela inicial observó un bloqueo transitorio de archivos de salida de `MiApp.Repository`; la misma compilación secuencial (`-m:1`) completó correctamente. Permanece pendiente la atestación remota y la resolución del bloqueo basal de la prueba focal.

No aplica E2E live: no hay API, datos, seguridad ni flujo funcional afectado.
