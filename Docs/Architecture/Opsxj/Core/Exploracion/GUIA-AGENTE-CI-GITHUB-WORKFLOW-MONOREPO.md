# Guía del agente para construir el CI y workflow GitHub monorepo

Fecha: 2026-09-16

## 1. Objetivo

Reemplazar la reconstrucción multi-repo por un CI de checkout único, conservando los controles valiosos del flujo actual:

```text
Detect immutable validation plan
→ Validate immutable unit
→ Immutable validation gate
→ CI flow summary
```

El cambio pertenece a `backend-monorepo-bootstrap` y no debe desplegar automáticamente en IIS.

## 2. Instrucción para el agente

```text
Actúa como arquitecto senior de CI/CD para .NET 10, PowerShell, Node.js,
OpenSpec y GitHub Actions. Construye el workflow monorepo dentro del cambio
OpenSpec backend-monorepo-bootstrap.

Inspecciona primero los workflows y scripts existentes. Conserva selección de
perfiles, validación inmutable, atestación, gate, resumen, pruebas OPSXJ, E2E y
documentación. Elimina únicamente reconstrucción de repositorios satélite,
MULTIREPO_READ_TOKEN, múltiples checkouts y materializedHeads multi-repo.

No despliegues a IIS. Solo genera y valida el paquete de DocuArchi.Api. No cambies
branch protection, secrets, visibilidad, runners o checks requeridos sin
autorización. No declares éxito remoto hasta observar una ejecución real verde.
```

## 3. Evidencia actual que debe leerse

```text
.github/workflows/multirepo-backend-build.yml
.github/workflows/reusable-multirepo-backend-build.yml
.github/workflows/opsxj-tooling-tests.yml
Tools/jira-open/ci-validation-plan.ps1
Tools/jira-open/ci-validate.ps1
Tools/jira-open/validation-gate.ps1
Tools/jira-open/workspace-reconstruct.ps1
Tools/jira-open/package.json
global.json
Directory.Build.props
NuGet.config
DocuArchiCore.sln
```

Comandos de inspección:

```powershell
rg --files .github/workflows Tools/jira-open
rg -n '^name:|^on:|^permissions:|^concurrency:|^jobs:|uses:|run:' .github/workflows
rg -n 'MULTIREPO_READ_TOKEN|workspace:reconstruct|materializedHeads|validationUnitId|manifestDigest' .github Tools/jira-open
```

## 4. Decisión estructural

Crear inicialmente un workflow paralelo:

```text
.github/workflows/monorepo-backend-build.yml
```

No sobrescribir ni eliminar el workflow multi-repo hasta que el nuevo workflow tenga una ejecución real verde y el cutover esté autorizado.

Nombre estable recomendado:

```yaml
name: Monorepo Backend Build
```

Jobs requeridos:

```text
detect-plan
validate-unit
validation-gate
ci-summary
```

Nombres de checks recomendados:

```text
Detect immutable validation plan
Validate immutable unit
Immutable validation gate
CI flow summary
```

Mantener nombres estables evita cambios innecesarios en branch protection, pero el agente debe verificar los checks actualmente requeridos antes del cutover.

## 5. Eventos, permisos y concurrencia

Eventos mínimos:

```yaml
on:
  pull_request:
    branches: [main]
  push:
    branches: [main]
  workflow_dispatch:
```

Permisos mínimos:

```yaml
permissions:
  actions: read
  contents: read
```

No agregar `pull-requests: write`, `contents: write` ni permisos administrativos salvo requisito aprobado.

Concurrencia del gate:

```yaml
concurrency:
  group: monorepo-gate-${{ github.repository }}-${{ github.event.pull_request.number || github.ref }}
  cancel-in-progress: true
```

La validación pesada de una unidad inmutable no debe cancelarse por un commit documental posterior si se conserva reutilización de atestaciones. Diseñar una clave basada en `validationUnitId` para ese job.

## 6. Job `detect-plan`

Responsabilidades:

1. Checkout único con historial suficiente.
2. Resolver SHA base y head desde el evento.
3. Calcular archivos modificados.
4. Resolver exactamente un `build-manifest.json` aplicable.
5. Ejecutar `ci-validation-plan.ps1`.
6. Calcular perfiles, `manifestDigest` y `validationUnitId`.
7. Buscar una atestación remota compatible cuando corresponda.
8. Decidir `run`, `reuse_attestation`, `skip` o error según contrato vigente.

Outputs mínimos:

```text
status
decision
reason
failure_code
validation_unit_id
requires_heavy_validation
manifest_path
changed_ref
plan_base64
attestation_base64
```

Cambio monorepo central:

```text
Antes: manifest → siete repositorios y siete SHA
Ahora: manifest → un repositorio y un functionalSha
```

No seleccionar silenciosamente el primer manifest si existen varios cambios activos aplicables. Debe fallar con un código explícito o aplicar la regla aprobada en OpenSpec.

## 7. Job `validate-unit`

Runner inicial recomendado:

```yaml
runs-on: windows-latest
timeout-minutes: 45
```

Windows conserva equivalencia con PowerShell, herramientas actuales y validación de publicación IIS. Cambiar de runner requiere evidencia independiente.

Pasos:

```text
Checkout único del SHA del PR
→ setup-dotnet desde global.json
→ setup-node 22
→ instalar versión fijada de OpenSpec
→ materializar validation-plan.json
→ restore --locked-mode
→ preflight canónico
→ build solución
→ tests
→ build explícito API
→ build explícito Core
→ publish API
→ opsxdeploy doctor
→ perfiles OPSXJ/E2E/docs
→ generar atestación
→ subir artefactos
```

Debe eliminarse:

```text
Configure private repository access
MULTIREPO_READ_TOKEN
Reconstruct manifest workspace
checkout repository: miguelurueta/<satélite>
token personalizado para clones satélite
```

## 8. Restore y build

Comandos objetivo:

```powershell
dotnet restore DocuArchiBackend.sln `
  --locked-mode `
  --configfile NuGet.config

dotnet build DocuArchiBackend.sln `
  --configuration Release `
  --no-restore `
  -warnaserror:MSB9008

dotnet test DocuArchiBackend.sln `
  --configuration Release `
  --no-build `
  --logger trx `
  --results-directory TestResults
```

Hosts explícitos:

```powershell
dotnet build src/DocuArchi.Api/DocuArchi.Api.csproj --configuration Release --no-restore
dotnet build src/DocuArchiCore/DocuArchiCore.csproj --configuration Release --no-restore
```

El agente debe ajustar rutas contra la estructura final real; no debe crear rutas ficticias solo para hacer coincidir esta guía.

## 9. Publicación validada, no despliegue

```powershell
dotnet publish src/DocuArchi.Api/DocuArchi.Api.csproj `
  --configuration Release `
  --no-build `
  --output "$env:RUNNER_TEMP\publish-api"

powershell -NoProfile -ExecutionPolicy Bypass `
  -File src/DocuArchiCore/Tools/iis-deploy/opsxdeploy.ps1 `
  doctor `
  --publishPath "$env:RUNNER_TEMP\publish-api"
```

Validaciones adicionales:

- existe `DocuArchi.Api.dll`;
- existen Abstractions, DTOs, Models, Repository y Services;
- no existe `DocuArchiCore.dll` en el paquete;
- no aparecen secretos;
- existe `web.config` válido;
- se genera `release-info.json` con SHA y digest.

Subir el paquete solo como artefacto de corta retención si la política lo permite. No copiarlo a `C:\inetpub`.

## 10. Perfiles de validación

### Backend

- restore bloqueado;
- build solución;
- tests solución;
- builds explícitos;
- publish/doctor.

### OPSXJ

```powershell
npm.cmd --prefix Tools/jira-open test
```

### E2E Node

```powershell
npm.cmd --prefix Tools/e2e-agent ci
npm.cmd --prefix Tools/e2e-agent test
```

Conservar la selección focal por identificador SCRUM si continúa soportada por los scripts reales.

### Documentación

- comprobar `Docs` y `openspec`;
- restaurar el proyecto de contratos si está fuera de la solución;
- ejecutar las pruebas de diagramas y referencias al código;
- fallar ante diagramas requeridos ausentes o firmas inconsistentes.

## 11. Atestación monorepo

Contrato objetivo conceptual:

```json
{
  "schemaVersion": 3,
  "origin": "remote",
  "workspaceLayout": "monorepo",
  "repository": "DocuArchiCore",
  "validationUnitId": "sha256:...",
  "functionalSha": "...",
  "manifestDigest": "...",
  "profiles": [],
  "requiredChecks": [],
  "checkResults": [],
  "runId": "...",
  "conclusion": "success",
  "commands": []
}
```

La versión final debe derivarse del diseño y de los parsers existentes. No cambiar `schemaVersion` sin actualizar productor, consumidor, tests y compatibilidad.

`materializedHeads` deja de representar siete repositorios. Puede retirarse en una versión nueva o conservarse temporalmente con una única entrada; la decisión debe ser explícita.

Nombre de artefacto:

```text
validation-attestation-<validationUnitId-sin-prefijo>
```

Retención recomendada inicial: 30 días, igual al flujo existente.

## 12. Job `validation-gate`

Debe ejecutarse con `if: always()` cuando el detector haya terminado correctamente.

Entradas:

- plan normalizado;
- atestación nueva o reutilizada;
- estado/conclusión del job pesado;
- SHA funcional;
- `validationUnitId`;
- `manifestDigest`;
- perfiles realmente ejecutados.

Comando central:

```powershell
pwsh Tools/jira-open/validation-gate.ps1 `
  -PlanPath <validation-plan.json> `
  -AttestationPath <validation-attestation.json> `
  -RemoteRunStatus completed `
  -RemoteRunConclusion success `
  -Output json
```

El job falla si el resultado no es `passed`.

## 13. Job `ci-summary`

Debe ejecutarse siempre y publicar:

```text
Run ID
Repository
Functional SHA
Manifest digest
Validation unit
Decision
Profiles
Validate-unit result
Gate result
Failure code
Next action
```

El summary informa; no reemplaza al gate requerido.

## 14. Artefactos

Subir cuando aplique:

- `validation-attestation.json`;
- plan y preflight sanitizados;
- resultados `.trx`;
- logs de pruebas sin secretos;
- `release-info.json`;
- opcionalmente paquete API validado.

Usar `if-no-files-found: error` para la atestación obligatoria y `ignore` únicamente para reportes diagnósticos opcionales.

## 15. Pruebas del workflow

### Validación estática local

```powershell
rg -n 'MULTIREPO_READ_TOKEN|workspace:reconstruct|repository:\s+miguelurueta/' .github/workflows/monorepo-backend-build.yml
```

Resultado esperado: ninguna coincidencia.

Validar YAML con la infraestructura existente. Si `actionlint` no está instalado, no afirmar que la sintaxis fue validada por esa herramienta.

### Pruebas de scripts

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-ci-pr-validation
npm.cmd --prefix Tools/jira-open run opsxj:test-validation-gate
npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-manifest
npm.cmd --prefix Tools/jira-open test
```

La prueba de manifest debe ampliarse o crear una prueba monorepo independiente; no renombrar una prueba sin actualizar `package.json` y el workflow.

### Casos obligatorios

1. Cambio backend ejecuta validación pesada.
2. Cambio OPSXJ ejecuta perfil OPSXJ.
3. Cambio documental ejecuta contratos documentales.
4. Manifest ausente o ambiguo falla claramente.
5. Atestación incompatible no se reutiliza.
6. Atestación compatible puede reutilizarse según política.
7. Build o test fallido bloquea el gate.
8. Paquete inválido bloquea el gate.
9. Summary se publica incluso ante fallo.
10. Ningún job intenta leer repositorios satélite.

## 16. Primera ejecución remota

Después de autorización para push y PR:

```powershell
gh workflow list
gh pr checks <numero-pr> --watch
gh run list --workflow "Monorepo Backend Build" --limit 10
gh run view <run-id> --json status,conclusion,jobs,url
```

Resultado requerido:

```text
Detect immutable validation plan → PASS
Validate immutable unit          → PASS
Immutable validation gate        → PASS
CI flow summary                  → PASS
```

Si GitHub Actions no inicia por facturación, registrar el bloqueo como infraestructura. Una validación local verde no sustituye esta ejecución remota.

## 17. Branch protection y cutover

Solo después de una ejecución remota verde:

1. Añadir los checks monorepo requeridos.
2. Mantener temporalmente los checks anteriores durante observación si no bloquean duplicadamente.
3. Ejecutar un PR piloto con el flujo OPSXJ monorepo.
4. Retirar checks multi-repo.
5. Deshabilitar workflows satélite.
6. Retirar `MULTIREPO_READ_TOKEN` cuando ningún workflow lo consuma.

Estos cambios requieren autorización explícita.

## 18. Rollback

Antes del cutover conservar:

- workflows multi-repo;
- nombres de checks anteriores;
- configuración de branch protection;
- secret multi-repo;
- último run exitoso y sus artefactos.

Si el CI monorepo falla estructuralmente:

1. No cambiar branch protection.
2. Mantener el workflow nuevo como no requerido.
3. Corregir en la rama bootstrap.
4. Si ya ocurrió cutover, restaurar temporalmente los checks multi-repo.
5. No borrar artefactos ni evidencia del fallo.

## 19. Gates de aceptación

- YAML válido.
- Checkout único.
- Sin token ni clones satélite.
- Restore con `--locked-mode`.
- Solución completa compilada.
- Tests ejecutados.
- API y Core compilados explícitamente.
- API publicada y validada sin despliegue.
- Perfiles OPSXJ, E2E y docs preservados.
- Atestación producida.
- Gate inmutable aprobado.
- Summary completo.
- Ejecución remota real verde.
- Branch protection actualizada solo después de autorización.

## 20. Reporte del agente

```text
Workflow:
Commit/SHA validado:
Jobs ejecutados:
Perfiles ejecutados:
Comandos:
Artefactos:
Resultado local:
Resultado remoto:
Run ID y URL:
Checks requeridos:
Bloqueos:
Siguiente gate:
```
