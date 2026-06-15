# CI Multi-Repo Backend en GitHub Actions

## Objetivo

El objetivo del CI multi-repo es impedir que un cambio en cualquier repo backend rompa la compilacion integrada de `DocuArchiCore.sln`.

El contrato oficial es:

```text
repo del PR o push = changed_repo en la rama/SHA del cambio
repos hermanos = main
workspace = reconstruido por OPSXJ
gate = dotnet restore + dotnet build
```

## Repositorios Cubiertos

El flujo backend cubre los repos que intervienen en la solucion integrada:

```text
DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

## Archivos Oficiales

```text
.github/workflows/reusable-multirepo-backend-build.yml
.github/workflows/multirepo-backend-build.yml
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
Docs/Architecture/Core/CI/GitHub-Branch-Protection-Guide.md
```

## Flujo en DocuArchiCore

`DocuArchiCore` contiene el reusable workflow y su caller local.

Cuando el PR pertenece a `DocuArchiCore`, el workflow:

1. hace checkout de `DocuArchiCore` usando el SHA del PR;
2. normaliza `origin` de `DocuArchiCore` a la URL canonica del catalogo OPSXJ;
3. valida que exista `MULTIREPO_READ_TOKEN`;
4. instala .NET `10.0.x`;
5. instala Node.js `22`;
6. configura acceso privado a repos hermanos usando `MULTIREPO_READ_TOKEN` mediante `http.extraheader`;
7. ejecuta reconstruccion de workspace;
8. ejecuta restore;
9. ejecuta build;
10. publica artifacts de reportes.

## Flujo en Repos Satelite

Cada repo satelite debe copiar el template:

```text
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
```

hacia:

```text
.github/workflows/multirepo-backend-build.yml
```

y reemplazar:

```text
<REPO_NAME>
```

por el nombre exacto del repo, por ejemplo:

```powershell
$changedRepo = "MiApp.Services"
```

El workflow satelite es autocontenido. No invoca el reusable workflow privado de `DocuArchiCore` porque GitHub puede bloquear reusable workflows privados entre repos segun plan/configuracion:

```text
workflow was not found
See https://docs.github.com/actions/learn-github-actions/reusing-workflows#access-to-reusable-workflows
```

El satelite ejecuta el mismo contrato operativo:

```text
changed_repo = repo satelite del PR
changed_ref = SHA del PR o push
```

Luego reconstruye el workspace, cambia solo el repo satelite afectado al SHA del PR y deja los demas repos en `main`.

## Comando OPSXJ Usado

El workflow ejecuta:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -SyncMode fetch `
  -SkipApiValidation `
  -NonInteractive
```

Notas:

- `-WorkspaceRoot` apunta al workspace efimero de GitHub Actions.
- `-SyncMode fetch` permite traer repos hermanos desde GitHub.
- `-SkipApiValidation` evita exigir Swagger durante el gate de compilacion.
- `-NonInteractive` elimina pasos manuales.

## Contrato de Build

El gate obligatorio ejecuta:

```powershell
dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008
```

Esto valida referencias entre proyectos, paquetes, compilacion C# y coherencia basica de la solucion integrada.

`MSB9008` se trata como error porque MSBuild puede reportar un `ProjectReference` inexistente como warning. Sin esta regla, un repo reconstruido con una referencia de proyecto rota puede quedar en verde.

## Optimizacion Por Metadata OPSXJ

SCRUM-274 permite que el workflow reduzca el costo de PRs intermedios usando metadata declarada por OPSXJ:

```text
.opsxj/pr-validation.json
```

Si el archivo no existe, el workflow conserva el comportamiento anterior: reconstruccion completa del workspace y build de `DocuArchiCore.sln`.

Ejemplo:

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Services",
  "prType": "consumer",
  "validationMode": "repo_build",
  "finalIntegration": false,
  "fullReconstructRequired": false
}
```

Valores permitidos de `validationMode`:

```text
docs_only
fast_check
repo_build
architecture_guard
full_reconstruct
```

Reglas obligatorias:

- `push` a `main` siempre ejecuta `full_reconstruct`.
- `finalIntegration=true` siempre ejecuta `full_reconstruct`.
- `fullReconstructRequired=true` siempre ejecuta `full_reconstruct`.
- JSON invalido falla con `Invalid .opsxj/pr-validation.json`.
- La metadata no puede ejecutar comandos arbitrarios.
- Branch protection y secrets no se modifican automaticamente.

## Matriz De Decision CI

| Evento | Metadata | Condicion | Validacion efectiva |
|---|---|---|---|
| `push` a `main` | cualquiera | siempre | `full_reconstruct` |
| PR | no existe | n/a | comportamiento anterior |
| PR | existe | `validationMode=docs_only` | `docs_only` |
| PR | existe | `validationMode=fast_check` | `fast_check` |
| PR | existe | `validationMode=repo_build` | `repo_build` |
| PR | existe | `validationMode=architecture_guard` | `architecture_guard` |
| PR | existe | `validationMode=full_reconstruct` | `full_reconstruct` |
| PR | existe | `finalIntegration=true` | `full_reconstruct` |
| PR | existe | `fullReconstructRequired=true` | `full_reconstruct` |

## Modos De Validacion

### docs_only

Valida checkout y metadata. No ejecuta `workspace:reconstruct`, `dotnet restore` ni `dotnet build`.

### fast_check

Ejecuta validaciones livianas de repositorio. No ejecuta reconstruccion completa.

### repo_build

Ejecuta restore/build focal del repo declarado cuando el proyecto puede compilar en checkout focal. Si el repo requiere referencias entre repos, debe documentarse y usar `full_reconstruct`.

### architecture_guard

Ejecuta solo guards predefinidos. La metadata puede nombrar guards permitidos, pero no comandos arbitrarios.

Guards iniciales:

```text
models_no_storage_dtos
program_no_storage_di
no_project_reference_missing
```

### full_reconstruct

Conserva el contrato historico de reconstruccion:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -SyncMode fetch `
  -SkipApiValidation `
  -NonInteractive

dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008
```

## Ejemplo SCRUM-269

PR intermedio de cleanup:

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Models",
  "prType": "cleanup",
  "validationMode": "architecture_guard",
  "finalIntegration": false,
  "fullReconstructRequired": false,
  "guards": ["models_no_storage_dtos"]
}
```

PR final de integracion:

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "DocuArchiCore",
  "prType": "final_integration",
  "validationMode": "full_reconstruct",
  "finalIntegration": true,
  "fullReconstructRequired": true
}
```

## Pruebas Reales

El workflow tiene el input opcional:

```yaml
run_tests: true
```

Cuando se activa desde `workflow_dispatch`, ejecuta:

```powershell
dotnet test DocuArchiCore.sln --configuration Release --no-build --logger trx --results-directory TestResults
```

Por defecto queda en `false` para no bloquear la primera adopcion por pruebas que dependan de ambiente, datos, secretos o servicios externos. Si una suite queda estable para CI, debe activarse progresivamente desde el caller correspondiente.

## E2E Fuera de Alcance

`Tools/e2e-agent` queda fuera de alcance de esta fase.

Motivo:

- el objetivo inmediato es evitar merges que rompan restore/build multi-repo;
- E2E puede requerir datos, servicios, puertos, secretos o ambiente funcional completo;
- mezclar E2E en el primer gate aumenta el riesgo de falsos negativos.

La incorporacion de E2E debe hacerse como cambio posterior, con ambiente controlado y criterio de estabilidad propio.

## Artifacts

El workflow publica artifacts con `if: always()`:

```text
multirepo-build-reports
```

Contenido esperado:

```text
DocuArchiCore/Tools/jira-open/.opsxj/reports/*.json
DocuArchiCore/TestResults/*.trx
**/TestResults/*.trx
```

Estos artifacts permiten diagnosticar fallos de reconstruccion, restore, build o pruebas sin depender solo del log plano de GitHub Actions.

## Troubleshooting

### Falta MULTIREPO_READ_TOKEN

Sintoma:

```text
Missing GitHub Actions secret MULTIREPO_READ_TOKEN
Repository not found
Authentication failed
Resource not accessible by integration
```

Accion:

- crear el secret `MULTIREPO_READ_TOKEN`;
- validar que el token tenga acceso de lectura a todos los repos backend;
- confirmar que el secret exista en cada repo que ejecuta el caller.

### remote_mismatch en workspace:reconstruct

Sintoma:

```text
ERROR: remote_mismatch
Repo 'DocuArchiCore' origin differs from catalog
```

Accion:

- no usar `url.insteadOf` para inyectar tokens en GitHub Actions;
- autenticar con `http.https://github.com/.extraheader`;
- limpiar el `http.https://github.com/.extraheader` local que deja `actions/checkout` antes de configurar el header global;
- mantener las URLs remotas iguales al catalogo OPSXJ;
- normalizar `DocuArchiCore` a `https://github.com/miguelurueta/DocuArchiCore.git` antes de `workspace:reconstruct`.

### Falta DocuArchiCore.Abstractions

Sintoma:

```text
NU1104: Unable to find project DocuArchiCore.Abstractions.csproj
```

Accion:

- confirmar que el repo existe en GitHub;
- confirmar que contiene `DocuArchiCore.Abstractions.csproj`;
- confirmar que `workspace:reconstruct` lo materializa en el workspace.

### Falla workspace:reconstruct

Accion:

- revisar artifact `workspace-reconstruction-report.json`;
- revisar si el repo esperado quedo en `main`;
- revisar acceso del token;
- revisar version de catalogo OPSXJ.

### Falla dotnet restore

Accion:

- revisar `ProjectReference`;
- revisar paquetes privados;
- revisar SDK instalado;
- revisar rutas relativas entre repos.

### Falla dotnet build

Accion:

- validar que el cambio compile integrado;
- confirmar que el repo afectado usa el SHA del PR;
- confirmar que los repos hermanos estan en `main`.
- si aparece `MSB9008`, corregir el `ProjectReference`; el workflow lo trata como error.

## Regla Futura

Todo repo backend debe tener el workflow multi-repo antes de activar branch protection.

`DocuArchiCore` mantiene el reusable workflow y su caller local.

Los repos satelite deben usar la plantilla autocontenida mientras los reusable workflows privados entre repos no esten habilitados por plan/configuracion de GitHub.

Ningun repo satelite debe implementar un build integrado con contrato distinto. Si requiere parametros adicionales, debe proponerse un cambio al contrato oficial y reflejarse tanto en el reusable de `DocuArchiCore` como en la plantilla satelite.
