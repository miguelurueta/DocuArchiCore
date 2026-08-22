# Funciones y comandos

## Validación canónica

`Tools/jira-open/ci-validate.ps1` recibe manifiesto, plan y workspace materializado. Cuando el perfil incluye `backend`, ejecuta el restore bloqueado, falla con código `OPSXJ_CI_VALIDATE_LOCKED_RESTORE_FAILED` si no es reproducible y agrega las identidades SHA-256 de los locks al reporte.

## Actualización intencional de dependencias

Después de aprobar el cambio de dependencia, ejecutar desde `DocuArchiCore`:

```powershell
dotnet restore DocuArchiCore.sln --force-evaluate --use-lock-file --configfile NuGet.config
dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config
```

Revisar todos los diffs de `packages.lock.json`, versionarlos con el cambio de dependencia y nunca usar `--ignore-failed-sources` para ocultar un fallo.
