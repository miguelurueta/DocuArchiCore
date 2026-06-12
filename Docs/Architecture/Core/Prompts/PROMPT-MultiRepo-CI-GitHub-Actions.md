# PROMPT ARQUITECTONICO - DEVOPS / TECHDEBT

# SCRUMCORE-[ID] - CI MULTI-REPO BACKEND CON GITHUB ACTIONS

# (ENTERPRISE FINAL - Reusable Workflow + Integrated Build + Branch Protection + Restore Governance)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto Senior DevOps / .NET Enterprise responsable de disenar e implementar una estrategia CI multi-repo para proteger el build integrado backend de DocuArchiCore.

Tu responsabilidad es crear los workflows GitHub Actions, documentacion tecnica, guia de configuracion y pruebas necesarias para garantizar que cualquier cambio en repos backend criticos valide el workspace completo antes de permitir merge.

Debes preservar:

- arquitectura multi-repo existente
- comandos `opsxj`
- layout oficial del workspace
- contratos de build actuales
- gobernanza de ramas
- seguridad de tokens
- compatibilidad con repos privados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El backend esta dividido en multiples repositorios hermanos:

```text
DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

La solucion que compila el backend vive en:

```text
DocuArchiCore/DocuArchiCore.sln
```

Los proyectos usan `ProjectReference` entre repos hermanos.

Ejemplo:

```text
..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj
..\MiApp.Services\MiApp.Services.csproj
..\MiApp.Repository\MiApp.Repository.csproj
```

Problema actual:

Un repo satelite puede compilar individualmente o parecer correcto, pero romper el build integrado al restaurar el workspace desde Git.

Se requiere que GitHub valide:

```text
Git como fuente de verdad
workspace reconstruible
repos hermanos presentes
ProjectReference validos
dotnet restore/build exitoso
DI construible cuando aplique
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar CI multi-repo con GitHub Actions basado en:

1. Workflow reusable central en `DocuArchiCore`.
2. Workflow caller en `DocuArchiCore`.
3. Plantillas caller para repos satelite.
4. Documentacion tecnica de la arquitectura CI.
5. Guia de configuracion GitHub para secrets y branch protection.
6. Pruebas manuales y criterios de aceptacion.

Resultado esperado:

```text
Todo PR o push a main en repos backend criticos debe validar el build integrado de DocuArchiCore.sln.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRINCIPIO ARQUITECTONICO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Regla obligatoria:

```text
La unidad de validacion backend no es el repo individual.
La unidad de validacion backend es el workspace multi-repo completo.
```

El workflow debe validar:

```text
Repo que dispara PR = rama del PR
Repos hermanos = main
Build final = DocuArchiCore.sln
```

PROHIBIDO:

- validar solo el repo satelite
- depender de rutas locales del desarrollador
- depender de estado no publicado en Git
- subir secrets al repo
- hardcodear tokens
- usar credenciales personales en YAML
- ignorar fallos de restore/build
- hacer push desde CI
- modificar codigo fuente funcional en CI

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REPOS AFECTADOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Repos backend obligatorios:

```text
DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

El primer cambio se implementa en:

```text
DocuArchiCore
```

Los repos satelite deben recibir callers posteriormente:

```text
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRUCTURA DE ARCHIVOS ESPERADA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear en `DocuArchiCore`:

```text
.github/workflows/reusable-multirepo-backend-build.yml
.github/workflows/multirepo-backend-build.yml
Docs/Architecture/Core/CI/MultiRepo-GitHub-Actions.md
Docs/Architecture/Core/CI/GitHub-Branch-Protection-Guide.md
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
```

El archivo reusable central debe vivir en:

```text
DocuArchiCore/.github/workflows/reusable-multirepo-backend-build.yml
```

El caller local de `DocuArchiCore` debe vivir en:

```text
DocuArchiCore/.github/workflows/multirepo-backend-build.yml
```

La plantilla para repos satelite debe quedar documentada en:

```text
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## WORKFLOW REUSABLE - REQUISITOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El workflow reusable debe soportar:

```yaml
on:
  workflow_call:
    inputs:
      changed_repo:
        required: true
        type: string
      changed_ref:
        required: false
        type: string
      dotnet_version:
        required: false
        type: string
      node_version:
        required: false
        type: string
    secrets:
      MULTIREPO_READ_TOKEN:
        required: true
```

Valores default recomendados:

```text
dotnet_version = 10.0.x
node_version = 22
changed_ref = github.ref
```

Debe ejecutar en:

```yaml
runs-on: windows-latest
```

Debe usar shell:

```yaml
shell: pwsh
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CHECKOUT / MATERIALIZACION MULTI-REPO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El workflow debe:

1. Configurar Git para clonar repos privados usando:

```text
MULTIREPO_READ_TOKEN
```

2. Clonar `DocuArchiCore` en:

```text
${{ github.workspace }}/DocuArchiCore
```

3. Ejecutar el reconstruct desde `DocuArchiCore`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -SyncMode fetch `
  -SkipApiValidation `
  -NonInteractive
```

4. Si `changed_repo` no es `DocuArchiCore`, reemplazar o checkout del repo satelite afectado con la rama/ref del PR.

Regla esperada:

```text
changed_repo = repo del PR
changed_ref = rama o SHA del PR
repos restantes = origin/main
```

Implementacion permitida:

- usar `actions/checkout` para el repo caller en una ruta temporal
- usar `git fetch` + `git checkout` dentro del repo satelite
- usar token en URL mediante `insteadOf`

PROHIBIDO:

- usar rutas absolutas de Windows locales
- asumir `C:\imagenesda` o `D:\imagenesda`
- hacer `git pull` sin control
- hacer merge dentro del workflow
- modificar archivos versionados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## BUILD OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El workflow debe ejecutar:

```powershell
dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln --configuration Release --no-restore
```

Ubicacion:

```text
${{ github.workspace }}/DocuArchiCore
```

El build debe fallar si:

- falta un repo hermano requerido
- falta un `.csproj`
- hay `ProjectReference` invalido
- falla restore
- falla compilacion
- falta SDK requerido
- falla resolucion de paquetes

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIONES OPSXJ OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar como minimo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -Output json
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -Output json
```

Si `workspace:doctor` falla por API validation no disponible en CI, documentar y usar:

```text
workspace:reconstruct -SkipApiValidation
dotnet restore
dotnet build
```

como validacion minima bloqueante.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## TESTS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

ALCANCE DE ESTA FASE:

```text
No incluir Tools/e2e-agent en este ticket.
```

Razon:

```text
Este CI gobierna restauracion multi-repo, ProjectReference, restore y build integrado.
Los E2E requieren API levantada, base de datos, secrets, usuarios de prueba y datos semilla.
Se dejan fuera para evitar fragilidad inicial del gate obligatorio.
```

Si el repo tiene tests disponibles y restaurables en CI, ejecutar:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj `
  --configuration Release `
  --no-build `
  --logger "trx;LogFileName=test-results.trx"
```

Si el entorno CI no tiene configuracion/secrets para tests de integracion, permitir fase inicial sin tests completos, pero documentar:

```text
tests omitidos por falta de configuracion CI
build integrado obligatorio activo
plan posterior para test suites focales
```

No ocultar fallos de tests si se ejecutan.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS REALES OBLIGATORIAS EN GITHUB

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ademas de validar YAML localmente, se deben ejecutar pruebas reales en GitHub.

Estas pruebas son obligatorias antes de considerar cerrado el cambio.

### 1. Workflow dispatch real en DocuArchiCore

Ejecutar manualmente:

```text
DocuArchiCore
Actions
Multi Repo Backend Build
Run workflow
branch: main
```

Validar:

- el workflow inicia correctamente
- configura .NET
- configura Node
- configura token para repos privados
- reconstruye workspace multi-repo
- encuentra todos los repos obligatorios
- encuentra `DocuArchiCore.Abstractions.csproj`
- ejecuta `dotnet restore`
- ejecuta `dotnet build`
- publica artifacts de diagnostico

### 2. PR real o draft PR en DocuArchiCore

Crear un PR real o draft PR con un cambio inocuo de documentacion.

Validar:

- se dispara `pull_request`
- `changed_repo = DocuArchiCore`
- se usa la rama/SHA del PR para `DocuArchiCore`
- repos hermanos se reconstruyen desde `main`
- build integrado pasa
- artifacts quedan disponibles

### 3. PR real o draft PR en un repo satelite

Usar como minimo un repo satelite critico:

```text
MiApp.Services
```

Crear PR real o draft PR con un cambio inocuo de documentacion o comentario no funcional.

Validar:

- se dispara el caller del repo satelite
- llama el reusable de `DocuArchiCore`
- `changed_repo = MiApp.Services`
- se usa la rama/SHA del PR para `MiApp.Services`
- `DocuArchiCore`, `DocuArchi.Api`, `MiApp.Models`, `MiApp.DTOs`, `MiApp.Repository` y `DocuArchiCore.Abstractions` usan `main`
- build integrado de `DocuArchiCore.sln` pasa

### 4. Validacion de fallo controlado por ProjectReference

Crear una rama temporal de prueba.

Introducir un cambio controlado que rompa un `ProjectReference`, por ejemplo apuntar temporalmente a un `.csproj` inexistente.

Validar:

- el workflow falla
- el log muestra fallo de restore/build por referencia invalida
- artifacts de diagnostico se publican
- el PR queda bloqueado por status check fallido

Luego revertir el cambio en la rama de prueba.

PROHIBIDO:

- mergear la rama de fallo controlado
- dejar el `ProjectReference` roto
- hacer push de secretos o rutas locales

### 5. Validacion de branch protection

Despues de configurar branch protection:

Validar en cada repo protegido:

- GitHub exige PR antes de merge
- GitHub exige status check exitoso
- GitHub bloquea merge si `Multi Repo Backend Build` falla
- GitHub permite merge cuando el check pasa

Required check esperado:

```text
Multi Repo Backend Build / multirepo-build
```

Si GitHub muestra otro nombre exacto, documentarlo en la guia.

### 6. Evidencia obligatoria

Documentar en el entregable final:

```text
workflow run URL DocuArchiCore workflow_dispatch
PR URL DocuArchiCore
PR URL repo satelite
workflow run URL repo satelite
resultado de fallo controlado
captura o descripcion del branch protection bloqueando merge
artifacts publicados
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ARTIFACTS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Publicar artifacts cuando existan:

```text
Tools/jira-open/.opsxj/reports/*.json
**/TestResults/*.trx
```

Nombre recomendado:

```text
multirepo-build-reports
```

Debe ejecutarse con:

```yaml
if: always()
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## WORKFLOW CALLER - DOCUARCHICORE

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
.github/workflows/multirepo-backend-build.yml
```

Debe dispararse en:

```yaml
on:
  pull_request:
    branches: [ main ]
  push:
    branches: [ main ]
  workflow_dispatch:
```

Debe llamar el reusable:

```yaml
jobs:
  multirepo-build:
    uses: ./.github/workflows/reusable-multirepo-backend-build.yml
    with:
      changed_repo: DocuArchiCore
      changed_ref: ${{ github.sha }}
    secrets:
      MULTIREPO_READ_TOKEN: ${{ secrets.MULTIREPO_READ_TOKEN }}
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## WORKFLOW CALLER - REPOS SATELITE

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear plantilla:

```text
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
```

La plantilla debe ser copiable a:

```text
DocuArchi.Api/.github/workflows/multirepo-backend-build.yml
DocuArchiCore.Abstractions/.github/workflows/multirepo-backend-build.yml
MiApp.DTOs/.github/workflows/multirepo-backend-build.yml
MiApp.Models/.github/workflows/multirepo-backend-build.yml
MiApp.Repository/.github/workflows/multirepo-backend-build.yml
MiApp.Services/.github/workflows/multirepo-backend-build.yml
```

Patron esperado:

```yaml
name: Multi Repo Backend Build

on:
  pull_request:
    branches: [ main ]
  push:
    branches: [ main ]
  workflow_dispatch:

jobs:
  multirepo-build:
    uses: miguelurueta/DocuArchiCore/.github/workflows/reusable-multirepo-backend-build.yml@main
    with:
      changed_repo: <REPO_NAME>
      changed_ref: ${{ github.sha }}
    secrets:
      MULTIREPO_READ_TOKEN: ${{ secrets.MULTIREPO_READ_TOKEN }}
```

Reemplazar `<REPO_NAME>` por:

```text
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## SECRET OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear en GitHub:

```text
MULTIREPO_READ_TOKEN
```

Tipo recomendado:

```text
Fine-grained personal access token
```

Permisos minimos:

```text
Contents: Read
Metadata: Read
```

Repos autorizados:

```text
DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

PROHIBIDO:

- usar token en texto plano
- imprimir token en logs
- usar permisos de escritura si no son necesarios
- usar token sin expiracion salvo decision explicita

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## BRANCH PROTECTION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Documentar configuracion para cada repo:

```text
Settings
Branches
Branch protection rules
main
Require a pull request before merging
Require status checks to pass before merging
Require branches to be up to date before merging
Require conversation resolution before merging
Do not allow bypassing the above settings
```

Required check:

```text
Multi Repo Backend Build / multirepo-build
```

Si el nombre exacto del check difiere, documentar como obtenerlo desde un PR ejecutado.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION TECNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
Docs/Architecture/Core/CI/MultiRepo-GitHub-Actions.md
```

Debe incluir:

- objetivo
- contexto multi-repo
- diagrama textual del flujo
- repos obligatorios
- workflow reusable
- workflows caller
- estrategia `changed_repo`
- uso de `workspace:reconstruct`
- build integrado
- artifacts
- limitaciones conocidas
- troubleshooting

Crear:

```text
Docs/Architecture/Core/CI/GitHub-Branch-Protection-Guide.md
```

Debe incluir:

- creacion de secret `MULTIREPO_READ_TOKEN`
- permisos minimos del token
- donde configurar secrets por repo
- branch protection por repo
- required checks
- prueba con `workflow_dispatch`
- prueba con PR
- procedimiento de rollback

Actualizar si aplica:

```text
Docs/Architecture/MultiRepo/*
Docs/Opsxj/*
```

No duplicar documentacion si ya existe una guia oficial; enlazarla o actualizarla.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS MANUALES OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Estas pruebas complementan las pruebas reales en GitHub.

Validar en GitHub:

1. Ejecutar `workflow_dispatch` en `DocuArchiCore`.
2. Confirmar que clona o reconstruye todos los repos.
3. Confirmar que `DocuArchiCore.Abstractions.csproj` existe.
4. Confirmar `dotnet restore`.
5. Confirmar `dotnet build`.
6. Confirmar artifacts publicados.
7. Confirmar que un error de `ProjectReference` falla el workflow.
8. Confirmar que branch protection bloquea merge si el check falla.

Para repos satelite:

1. Copiar caller desde template.
2. Configurar secret.
3. Ejecutar `workflow_dispatch`.
4. Abrir PR de prueba.
5. Confirmar que `changed_repo` usa el repo satelite del PR.
6. Confirmar que repos hermanos usan `main`.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIONES LOCALES OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de commit:

```powershell
rg "MULTIREPO_READ_TOKEN" .github Docs/Architecture/Core/CI
```

Validar que el token solo aparece como referencia a secret, nunca como valor.

```powershell
rg "C:\\|D:\\|imagenesda" .github Docs/Architecture/Core/CI
```

No debe haber rutas locales hardcodeadas en workflows.

```powershell
rg "reusable-multirepo-backend-build|multirepo-backend-build" .github Docs/Architecture/Core/CI
```

Debe encontrar workflows y documentacion.

Validar que no se incluya `e2e-agent` en esta fase:

```powershell
rg "e2e-agent|Tools/e2e-agent|Tools\\e2e-agent" .github Docs/Architecture/Core/CI
```

Resultado esperado:

```text
0 coincidencias en workflows.
Solo se permite mencion documental indicando que queda fuera de alcance.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- Workflow reusable creado en `DocuArchiCore`.
- Workflow caller creado para `DocuArchiCore`.
- Template caller creado para repos satelite.
- Documentacion tecnica creada.
- Guia de configuracion GitHub creada.
- No hay tokens hardcodeados.
- No hay rutas locales hardcodeadas.
- Workflow usa `windows-latest`.
- Workflow configura .NET 10.
- Workflow configura Node 22.
- Workflow usa `workspace:reconstruct`.
- Workflow ejecuta restore/build integrado.
- Workflow dispatch real ejecutado.
- PR real o draft PR en DocuArchiCore validado.
- PR real o draft PR en un repo satelite validado.
- Fallo controlado por ProjectReference validado.
- Branch protection validado.
- Artifacts publicados.
- `Tools/e2e-agent` queda fuera de alcance en esta fase.
- Branch protection documentado.
- Repos satelite documentados.
- Pruebas manuales documentadas.
- Riesgos residuales documentados.
- Working tree limpio.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLE FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Entregar:

- archivos creados/modificados
- resumen de arquitectura CI
- repos cubiertos
- como configurar `MULTIREPO_READ_TOKEN`
- como activar branch protection
- comandos/acciones de prueba
- evidencias de pruebas reales en GitHub
- evidencia de fallo controlado
- resultado de validaciones locales
- riesgos residuales
- siguientes pasos para copiar callers a repos satelite

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar una estrategia CI multi-repo en GitHub Actions basada en workflow reusable central de `DocuArchiCore`, workflows caller para `DocuArchiCore` y repos satelite, validacion integrada de `DocuArchiCore.sln`, documentacion tecnica, guia de configuracion de GitHub, artifacts de diagnostico y criterios de aceptacion que impidan merges que rompan la restauracion o compilacion del workspace backend desde Git como fuente de verdad.
