# Workspace Bootstrap & Doctor - Runbook

## Regla De Seguridad

Este runbook es no destructivo.

No use como primer paso:

```powershell
git reset --hard
git clean -fd
Remove-Item -Recurse
```

Primero diagnostique, documente y luego decida.

## Flujo General

1. Ejecutar doctor:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

2. Abrir reporte:

```text
Tools/jira-open/.opsxj/reports/workspace-doctor-report.json
```

3. Si faltan repos, ejecutar bootstrap:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
```

4. Re-ejecutar doctor.

## Decision Tree

### `missing_required_repo`

Problema: falta un repo requerido por `repo-catalog.json`.

Validar:

```powershell
Test-Path ..\DocuArchi.Api
```

Accion segura:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
```

Si falla clone, adjunte `workspace-bootstrap-report.json` al PR/Jira.

### `existing_non_git_folder`

Problema: la ruta esperada existe, pero no es un repo Git.

Validar:

```powershell
Test-Path ..\DocuArchi.Api\.git
```

Accion segura:

- No borrar automaticamente.
- Renombrar o archivar manualmente solo despues de confirmar que no contiene cambios utiles.
- Volver a ejecutar bootstrap.

### `remote_mismatch`

Problema: el origin local no coincide con el catalogo.

Validar:

```powershell
git -C ..\DocuArchi.Api remote get-url origin
```

Comparar con:

```text
openspec/context/repo-catalog.json
```

Accion segura:

- No cambiar remoto automaticamente desde doctor/bootstrap.
- Confirmar si el repo local es historico, fork o clone temporal.
- Corregir manualmente solo con aprobacion del responsable del workspace.

### `dirty_repo`

Problema: el repo tiene cambios locales.

Validar:

```powershell
git -C ..\DocuArchi.Api status --short
```

Accion segura:

- Revisar si son cambios del SCRUM activo.
- Commit, stash o descartar solo por decision del owner.
- Bootstrap no hace pull ni checkout sobre repos sucios.

### `sdk_net10_not_found`

Problema: `dotnet --list-sdks` no muestra SDK 10.

Validar:

```powershell
dotnet --list-sdks
```

Accion segura:

- Instalar SDK requerido.
- Reabrir terminal para refrescar PATH.
- Re-ejecutar doctor.

### `disallowed_project_reference`

Problema: un `.csproj` referencia un proyecto no permitido por `allowedProjectReferences`.

Validar manualmente:

```powershell
Select-String -Path ..\MiApp.Repository\MiApp.Repository.csproj -Pattern "ProjectReference"
```

Accion segura:

- No corregir con referencias cruzadas nuevas.
- Revisar si el contrato debe moverse a `Shared`, `Abstractions`, DTOs o capa aprobada.
- Si se requiere nueva dependencia, actualizar OpenSpec y catalogo con aprobacion arquitectonica.

### `backend_reference_to_web`

Problema: un proyecto backend depende de `DocuArchiCore.Web`.

Accion esperada:

- Remover la referencia.
- Mantener `DocuArchiCore.Web` opcional y fuera del build backend principal.
- Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

### `guard_advisory`

Problema: doctor ejecuto `workspace:guard` y encontro hallazgos.

Accion segura:

- Revisar salida del guard:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

- Si el hallazgo es deuda nueva, no publicar hasta corregir.
- Si es deuda historica, verificar baseline y fecha.

## Evidencia Para PR/Jira

Adjuntar o resumir:

- comando ejecutado;
- `workspaceMode`;
- conteo de warnings/errors;
- ruta del reporte;
- decision tomada.

Ejemplo:

```text
Doctor: WARN
WorkspaceMode: PARTIAL
Warnings: missing_required_repo DocuArchi.Api
Reporte: Tools/jira-open/.opsxj/reports/workspace-doctor-report.json
Accion: se ejecutara workspace:bootstrap.
```

