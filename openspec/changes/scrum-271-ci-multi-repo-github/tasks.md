## 1. Discovery

- [ ] 1.1 Revisar `Docs/Architecture/Core/Prompts/PROMPT-MultiRepo-CI-GitHub-Actions.md`.
- [ ] 1.2 Revisar `Tools/jira-open/workspace-reconstruct.ps1` y confirmar parametros disponibles.
- [ ] 1.3 Confirmar repos backend obligatorios y remotes esperados.
- [ ] 1.4 Confirmar que `DocuArchiCore.Abstractions` existe en GitHub y contiene `.csproj`.
- [ ] 1.5 Confirmar si `dotnet test` puede ejecutarse en CI o si queda documentado como fase posterior por dependencias de configuracion.

## 2. OpenSpec

- [ ] 2.1 Completar `proposal.md` con alcance real de CI multi-repo.
- [ ] 2.2 Completar `design.md` con arquitectura reusable workflow + callers + seguridad + pruebas.
- [ ] 2.3 Completar `specs/jira-scrum-271/spec.md` con requisitos verificables.
- [ ] 2.4 Validar OpenSpec con `openspec.cmd validate scrum-271-ci-multi-repo-github`.

## 3. GitHub Actions - DocuArchiCore

- [ ] 3.1 Crear `.github/workflows/reusable-multirepo-backend-build.yml`.
- [ ] 3.2 Implementar `workflow_call` con inputs `changed_repo`, `changed_ref`, `dotnet_version`, `node_version`.
- [ ] 3.3 Declarar secret requerido `MULTIREPO_READ_TOKEN`.
- [ ] 3.4 Configurar `windows-latest`.
- [ ] 3.5 Configurar .NET `10.0.x`.
- [ ] 3.6 Configurar Node `22`.
- [ ] 3.7 Configurar Git para clonar repos privados sin imprimir secretos.
- [ ] 3.8 Ejecutar `workspace:reconstruct` con `-WorkspaceRoot ${{ github.workspace }}`, `-SyncMode fetch`, `-SkipApiValidation`, `-NonInteractive`.
- [ ] 3.9 Aplicar checkout del `changed_repo` al `changed_ref` cuando el cambio venga de un repo satelite.
- [ ] 3.10 Ejecutar `dotnet restore DocuArchiCore.sln`.
- [ ] 3.11 Ejecutar `dotnet build DocuArchiCore.sln --configuration Release --no-restore`.
- [ ] 3.12 Publicar artifacts de reportes OPSXJ y test results con `if: always()`.
- [ ] 3.13 Crear `.github/workflows/multirepo-backend-build.yml` como caller local de `DocuArchiCore`.

## 4. Satellite Workflow Template

- [ ] 4.1 Crear `Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml`.
- [ ] 4.2 Documentar placeholder `<REPO_NAME>`.
- [ ] 4.3 Incluir ejemplo para `DocuArchi.Api`.
- [ ] 4.4 Incluir ejemplo para `MiApp.Services`.
- [ ] 4.5 Asegurar que el caller use `miguelurueta/DocuArchiCore/.github/workflows/reusable-multirepo-backend-build.yml@main`.

## 5. Documentation

- [ ] 5.1 Crear `Docs/Architecture/Core/CI/MultiRepo-GitHub-Actions.md`.
- [ ] 5.2 Documentar flujo `repo del PR = changed_repo`, repos hermanos = `main`.
- [ ] 5.3 Documentar comandos OPSXJ usados.
- [ ] 5.4 Documentar contrato de build integrado.
- [ ] 5.5 Documentar artifacts y troubleshooting.
- [ ] 5.6 Crear `Docs/Architecture/Core/CI/GitHub-Branch-Protection-Guide.md`.
- [ ] 5.7 Documentar creacion de `MULTIREPO_READ_TOKEN`.
- [ ] 5.8 Documentar branch protection para todos los repos backend.
- [ ] 5.9 Documentar required check esperado y como confirmar nombre real en GitHub.
- [ ] 5.10 Documentar que `Tools/e2e-agent` queda fuera de alcance en esta fase.

## 6. Local Static Validation

- [ ] 6.1 Ejecutar `rg "MULTIREPO_READ_TOKEN" .github Docs/Architecture/Core/CI` y validar que solo existan referencias a secrets.
- [ ] 6.2 Ejecutar `rg "C:\\|D:\\|imagenesda" .github Docs/Architecture/Core/CI` y validar que no existan rutas locales hardcodeadas.
- [ ] 6.3 Ejecutar `rg "e2e-agent|Tools/e2e-agent|Tools\\e2e-agent" .github Docs/Architecture/Core/CI` y validar que no exista uso en workflows.
- [ ] 6.4 Ejecutar `rg "reusable-multirepo-backend-build|multirepo-backend-build" .github Docs/Architecture/Core/CI`.

## 7. GitHub Configuration

- [ ] 7.1 Crear/configurar secret `MULTIREPO_READ_TOKEN` en `DocuArchiCore`.
- [ ] 7.2 Configurar `MULTIREPO_READ_TOKEN` en repos satelite cuando se copien callers.
- [ ] 7.3 Activar branch protection en `DocuArchiCore/main`.
- [ ] 7.4 Activar branch protection en `DocuArchi.Api/main`.
- [ ] 7.5 Activar branch protection en `DocuArchiCore.Abstractions/main`.
- [ ] 7.6 Activar branch protection en `MiApp.DTOs/main`.
- [ ] 7.7 Activar branch protection en `MiApp.Models/main`.
- [ ] 7.8 Activar branch protection en `MiApp.Repository/main`.
- [ ] 7.9 Activar branch protection en `MiApp.Services/main`.

## 8. Real GitHub Tests

- [ ] 8.1 Ejecutar `workflow_dispatch` real en `DocuArchiCore`.
- [ ] 8.2 Validar que el run de `DocuArchiCore` reconstruye todos los repos y compila `DocuArchiCore.sln`.
- [ ] 8.3 Crear PR o draft PR real en `DocuArchiCore` con cambio inocuo y validar check.
- [ ] 8.4 Copiar caller a un repo satelite critico, minimo `MiApp.Services`.
- [ ] 8.5 Crear PR o draft PR real en `MiApp.Services` con cambio inocuo y validar check integrado.
- [ ] 8.6 Confirmar en logs que `MiApp.Services` usa la rama/SHA del PR.
- [ ] 8.7 Confirmar en logs que repos hermanos usan `main`.
- [ ] 8.8 Crear rama temporal de fallo controlado con `ProjectReference` roto.
- [ ] 8.9 Confirmar que el workflow falla por restore/build y publica artifacts.
- [ ] 8.10 Confirmar que branch protection bloquea merge cuando falla el check.
- [ ] 8.11 Revertir/eliminar la rama temporal de fallo controlado.

## 9. Evidence And Closure

- [ ] 9.1 Registrar URL del run `workflow_dispatch` de `DocuArchiCore`.
- [ ] 9.2 Registrar URL del PR/draft PR de `DocuArchiCore`.
- [ ] 9.3 Registrar URL del PR/draft PR satelite.
- [ ] 9.4 Registrar evidencia del fallo controlado.
- [ ] 9.5 Registrar evidencia de branch protection.
- [ ] 9.6 Actualizar `sync.md` si cambia el estado de repos satelite.
- [ ] 9.7 Confirmar working tree limpio.
- [ ] 9.8 Reportar riesgos residuales.
