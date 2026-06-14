## 1. Discovery

- [x] 1.1 Revisar `Docs/Architecture/Core/Prompts/PROMPT-MultiRepo-CI-GitHub-Actions.md`.
- [x] 1.2 Revisar `Tools/jira-open/workspace-reconstruct.ps1` y confirmar parametros disponibles.
- [x] 1.3 Confirmar repos backend obligatorios y remotes esperados.
- [x] 1.4 Confirmar que `DocuArchiCore.Abstractions` existe en GitHub y contiene `.csproj`.
- [x] 1.5 Confirmar si `dotnet test` puede ejecutarse en CI o si queda documentado como fase posterior por dependencias de configuracion.

## 2. OpenSpec

- [x] 2.1 Completar `proposal.md` con alcance real de CI multi-repo.
- [x] 2.2 Completar `design.md` con arquitectura reusable workflow + callers + seguridad + pruebas.
- [x] 2.3 Completar `specs/jira-scrum-271/spec.md` con requisitos verificables.
- [x] 2.4 Validar OpenSpec con `openspec.cmd validate scrum-271-ci-multi-repo-github`.

## 3. GitHub Actions - DocuArchiCore

- [x] 3.1 Crear `.github/workflows/reusable-multirepo-backend-build.yml`.
- [x] 3.2 Implementar `workflow_call` con inputs `changed_repo`, `changed_ref`, `dotnet_version`, `node_version`.
- [x] 3.3 Declarar secret requerido `MULTIREPO_READ_TOKEN`.
- [x] 3.4 Configurar `windows-latest`.
- [x] 3.5 Configurar .NET `10.0.x`.
- [x] 3.6 Configurar Node `22`.
- [x] 3.7 Configurar Git para clonar repos privados sin imprimir secretos.
- [x] 3.8 Ejecutar `workspace:reconstruct` con `-WorkspaceRoot ${{ github.workspace }}`, `-SyncMode fetch`, `-SkipApiValidation`, `-NonInteractive`.
- [x] 3.9 Aplicar checkout del `changed_repo` al `changed_ref` cuando el cambio venga de un repo satelite.
- [x] 3.10 Ejecutar `dotnet restore DocuArchiCore.sln`.
- [x] 3.11 Ejecutar `dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008`.
- [x] 3.12 Publicar artifacts de reportes OPSXJ y test results con `if: always()`.
- [x] 3.13 Crear `.github/workflows/multirepo-backend-build.yml` como caller local de `DocuArchiCore`.

## 4. Satellite Workflow Template

- [x] 4.1 Crear `Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml`.
- [x] 4.2 Documentar placeholder `<REPO_NAME>`.
- [x] 4.3 Incluir ejemplo para `DocuArchi.Api`.
- [x] 4.4 Incluir ejemplo para `MiApp.Services`.
- [x] 4.5 Documentar que los repos satelite usan workflow autocontenido cuando GitHub bloquea reusable workflows privados entre repos.

## 5. Documentation

- [x] 5.1 Crear `Docs/Architecture/Core/CI/MultiRepo-GitHub-Actions.md`.
- [x] 5.2 Documentar flujo `repo del PR = changed_repo`, repos hermanos = `main`.
- [x] 5.3 Documentar comandos OPSXJ usados.
- [x] 5.4 Documentar contrato de build integrado.
- [x] 5.5 Documentar artifacts y troubleshooting.
- [x] 5.6 Crear `Docs/Architecture/Core/CI/GitHub-Branch-Protection-Guide.md`.
- [x] 5.7 Documentar creacion de `MULTIREPO_READ_TOKEN`.
- [x] 5.8 Documentar branch protection para todos los repos backend.
- [x] 5.9 Documentar required check esperado y como confirmar nombre real en GitHub.
- [x] 5.10 Documentar que `Tools/e2e-agent` queda fuera de alcance en esta fase.

## 6. Local Static Validation

- [x] 6.1 Ejecutar `rg "MULTIREPO_READ_TOKEN" .github Docs/Architecture/Core/CI` y validar que solo existan referencias a secrets.
- [x] 6.2 Ejecutar `rg "C:\\|D:\\|imagenesda" .github Docs/Architecture/Core/CI` y validar que no existan rutas locales hardcodeadas.
- [x] 6.3 Ejecutar `rg "e2e-agent|Tools/e2e-agent|Tools\\e2e-agent" .github Docs/Architecture/Core/CI` y validar que no exista uso en workflows.
- [x] 6.4 Ejecutar `rg "reusable-multirepo-backend-build|multirepo-backend-build" .github Docs/Architecture/Core/CI`.

## 7. GitHub Configuration

- [x] 7.1 Crear/configurar secret `MULTIREPO_READ_TOKEN` en `DocuArchiCore`.
- [x] 7.2 Configurar `MULTIREPO_READ_TOKEN` en repos satelite cuando se copien callers.
- [x] 7.3 Registrar que branch protection en `DocuArchiCore/main` queda bloqueado por plan GitHub actual.
- [x] 7.4 Registrar que branch protection en `DocuArchi.Api/main` queda bloqueado por plan GitHub actual.
- [x] 7.5 Registrar que branch protection en `DocuArchiCore.Abstractions/main` queda bloqueado por plan GitHub actual.
- [x] 7.6 Registrar que branch protection en `MiApp.DTOs/main` queda bloqueado por plan GitHub actual.
- [x] 7.7 Registrar que branch protection en `MiApp.Models/main` queda bloqueado por plan GitHub actual.
- [x] 7.8 Registrar que branch protection en `MiApp.Repository/main` queda bloqueado por plan GitHub actual.
- [x] 7.9 Registrar que branch protection en `MiApp.Services/main` queda bloqueado por plan GitHub actual.

## 8. Real GitHub Tests

- [x] 8.1 Ejecutar run real en `DocuArchiCore`.
- [x] 8.2 Validar que el run de `DocuArchiCore` reconstruye todos los repos y compila `DocuArchiCore.sln`.
- [x] 8.3 Crear PR o draft PR real en `DocuArchiCore` con cambio inocuo y validar check.
- [x] 8.4 Instalar workflow satelite en todos los repos backend.
- [x] 8.4.1 Ejecutar workflows satelite reales en `DocuArchi.Api`, `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` y `MiApp.Services`.
- [x] 8.4.2 Validar que los workflows satelite reconstruyen workspace, ejecutan restore y compilan `DocuArchiCore.sln`.
- [x] 8.5 Crear PR o draft PR real en `MiApp.Services` con cambio inocuo y validar check integrado.
- [x] 8.6 Confirmar en logs que `MiApp.Services` usa la rama/SHA del PR.
- [x] 8.7 Confirmar en logs que repos hermanos usan `main`.
- [x] 8.8 Crear rama temporal de fallo controlado con `ProjectReference` roto.
- [x] 8.9 Confirmar que el workflow falla por build y ejecuta el paso de artifacts.
- [x] 8.10 Registrar que branch protection no puede bloquear merge bajo el plan GitHub actual porque la API devuelve `403`.
- [x] 8.11 Revertir/eliminar la rama temporal de fallo controlado.

## 9. Evidence And Closure

- [x] 9.1 Registrar URL del run real de `DocuArchiCore`.
- [x] 9.1.1 Registrar URLs de runs reales satelite.
- [x] 9.2 Registrar URL del PR/draft PR de `DocuArchiCore`.
- [x] 9.3 Registrar URL del PR/draft PR satelite.
- [x] 9.4 Registrar evidencia del fallo controlado.
- [x] 9.5 Registrar evidencia de branch protection bloqueado por plan GitHub.
- [x] 9.6 Actualizar `sync.md` si cambia el estado de repos satelite.
- [x] 9.7 Confirmar working tree limpio.
- [x] 9.8 Reportar riesgos residuales.
