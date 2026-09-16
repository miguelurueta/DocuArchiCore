# Plan operativo detallado de Git, migración monorepo, OPSXJ y nuevo CI

## 1. Propósito

Este documento define todas las actividades necesarias para migrar el backend actualmente distribuido en varios repositorios hacia un monorepo. Conserva dos hosts compilables y una sola unidad de publicación comprobada: `DocuArchi.Api`.

Fuentes AS-IS obligatorias:

- `INVENTARIO-AS-IS-BACKEND-DOTNET.md`.
- `TOPOLOGIA-AS-IS-DESPLIEGUE-IIS.md`.

El plan cubre:

- Preparación y alineación de Git.
- Congelación controlada de repositorios.
- Tags de línea base.
- Importación preservando historial.
- Nueva estructura física.
- Actualización de referencias y solución .NET.
- Adaptación de OPSXJ.
- Creación del nuevo CI monorepo.
- Convivencia temporal con el CI multi-repo.
- Cutover.
- Rollback.
- Retiro de repositorios anteriores.

Este documento es un plan. No autoriza todavía la ejecución de la migración.

## 2. Alcance de repositorios

### 2.1 Repositorio coordinador y monorepo destino

```text
miguelurueta/DocuArchiCore
```

### 2.2 Repositorios backend que serán incorporados

```text
miguelurueta/DocuArchi.Api
miguelurueta/DocuArchiCore.Abstractions
miguelurueta/MiApp.DTOs
miguelurueta/MiApp.Models
miguelurueta/MiApp.Repository
miguelurueta/MiApp.Services
```

### 2.3 Exclusiones definitivas

```text
DocuArchiCore.Front
DocuArchiCore.Web
DocuArchi.Orchestrator.OperationalApi
DocuArchi.Orchestrator.Dashboard
```

Estos componentes no son opcionales ni candidatos para una segunda fase de este plan. Requieren una decisión arquitectónica independiente si alguna vez se propone migrarlos.

## 3. Principios de seguridad de la migración

1. No eliminar repositorios existentes durante la primera etapa.
2. No reescribir la historia de `main`.
3. No importar desde ramas móviles después del corte.
4. Importar desde tags inmutables.
5. No cambiar lógica productiva mientras se reorganizan rutas.
6. No mezclar correcciones funcionales con la migración estructural.
7. Mantener un rollback verificable.
8. Mantener `DocuArchi.Api` como unidad de publicación IIS comprobada.
9. Mantener `DocuArchiCore` como host compilable sin incorporarlo al paquete de API.
10. Ejecutar un solo gate obligatorio por modalidad.
11. No obligar simultáneamente al CI multi-repo y al CI monorepo para un mismo PR.
12. No modificar `C:\AppData\DocuArchiApi` durante ninguna prueba de despliegue.

## 4. Organización y responsables

Antes de iniciar deben asignarse responsables para:

| Responsabilidad | Actividad |
|---|---|
| Responsable Git | Congelación, tags, ramas, protecciones y merges |
| Responsable .NET | Solución, referencias, restore, build y tests |
| Responsable OPSXJ | Catálogo, manifests, comandos y estados |
| Responsable CI | Workflows, secrets, gates y branch protection |
| Responsable API | Validación de `DocuArchi.Api` como host REST y paquete IIS |
| Responsable Core | Validación de `DocuArchiCore` como host compilable y coordinador |
| Responsable QA | Pruebas focales, integración y E2E |
| Responsable de despliegue | Validar artefacto y proceso de publicación |

Una misma persona puede cubrir varios roles, pero cada actividad debe tener un dueño explícito.

## 5. Fase 0: inventario previo

### 5.1 Inventario Git

Para cada repositorio registrar:

- URL remota.
- Rama predeterminada.
- SHA actual de `origin/main`.
- PR abiertos.
- Ramas activas de SCRUM.
- Tags existentes.
- Reglas de protección de `main`.
- Workflows activos.
- Secrets utilizados.
- Releases y artefactos publicados.

Comandos de diagnóstico:

```powershell
git remote -v
git status --short --branch
git fetch origin main --tags
git rev-parse origin/main
git branch --all
git tag --list

gh pr list --state open
gh workflow list
gh repo view --json nameWithOwner,defaultBranchRef,visibility
```

### 5.2 Inventario técnico

Registrar para cada proyecto:

- Archivo `.csproj`.
- `TargetFramework`.
- `AssemblyName`.
- `RootNamespace`.
- `ProjectReference`.
- `PackageReference`.
- Archivos `packages.lock.json`.
- Configuración de publicación.
- Tests que lo cubren.
- Número de `Compile` items resueltos por MSBuild, no solo archivos físicos.
- Condición de host, biblioteca, herramienta o test.

Comandos sugeridos:

```powershell
rg --files -g "*.csproj" -g "*.sln" -g "packages.lock.json"
rg -n "ProjectReference|PackageReference|TargetFramework|AssemblyName|RootNamespace" -g "*.csproj"
dotnet msbuild <proyecto.csproj> -getItem:Compile
```

### 5.3 Inventario CI

Identificar:

- Workflows de cada repositorio satélite.
- Workflow principal multi-repo.
- Workflow reutilizable.
- Checks obligatorios de branch protection.
- Nombres exactos de los jobs.
- Secrets multi-repo.
- Artefactos y atestaciones.

Archivos centrales actuales:

```text
.github/workflows/multirepo-backend-build.yml
.github/workflows/reusable-multirepo-backend-build.yml
Tools/jira-open/ci-validation-plan.ps1
Tools/jira-open/ci-validate.ps1
Tools/jira-open/validation-gate.ps1
Tools/jira-open/workspace-reconstruct.ps1
openspec/context/repo-catalog.json
```

### 5.4 Inventario de cambios activos

No iniciar la congelación sin clasificar todos los PR abiertos:

```text
PR listo para merge
PR que debe migrarse
PR que debe cerrarse
PR de emergencia
PR de otro equipo
```

Cada PR debe tener una decisión explícita. No debe quedar ningún PR satélite en estado ambiguo durante el corte.

### 5.5 Inventario de despliegue

Registrar y volver a verificar inmediatamente antes del cutover:

- sitio y aplicación IIS;
- App Pool, identidad, start mode, preload e idle timeout;
- ruta `C:\inetpub\DocuArchiApi`;
- ruta persistente `C:\AppData\DocuArchiApi`;
- assemblies esperados;
- variables requeridas sin almacenar valores sensibles;
- herramienta `Tools/iis-deploy/opsxdeploy.ps1`;
- paquete de rollback y sus hashes;
- smoke tests HTTP.

El sitio `DocuarchiOrchest:5092` no es Core ni API y no participa en esta migración.

## 6. Fase 1: alineación de repositorios

### 6.1 Actualizar los checkouts locales

En cada repositorio:

```powershell
git status --short --branch
git switch main
git fetch origin main --tags
git pull --ff-only origin main
git status --short --branch
```

Resultado requerido:

```text
Rama: main
Tracking: origin/main
Ahead: 0
Behind: 0
Working tree: clean
```

### 6.2 Detectar divergencias

```powershell
git log --oneline --left-right origin/main...main
```

Si existe divergencia:

- No ejecutar reset destructivo.
- Identificar si hay commits locales legítimos.
- Crear una rama de respaldo.
- Resolver la divergencia antes de etiquetar.

### 6.3 Confirmar compilación base

Compilar cada proyecto en Release y guardar la salida:

```powershell
dotnet build <proyecto.csproj> --configuration Release
```

Después compilar la solución coordinadora actual:

```powershell
dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config
dotnet build DocuArchiCore.sln --configuration Release --no-restore
```

Si la línea base falla:

- Registrar el error como preexistente.
- Decidir si debe corregirse antes de migrar.
- No atribuirlo automáticamente al monorepo.

## 7. Fase 2: congelación coordinada

### 7.1 Ventana de congelación

Definir una ventana corta, idealmente de medio día.

Durante esta ventana:

- No se crean nuevos PR backend.
- No se mergean cambios funcionales.
- Solo se permiten actividades de corte y diagnóstico.
- Las emergencias requieren autorización explícita.

### 7.2 Protección temporal

Opciones:

1. Activar reglas que exijan aprobación adicional.
2. Restringir temporalmente quién puede hacer push.
3. Comunicar explícitamente el freeze al equipo.

No debe archivarse todavía ningún repositorio.

### 7.3 Verificación inmediatamente anterior al corte

Repetir:

```powershell
git fetch origin main --tags
git rev-parse origin/main
gh pr list --state open
```

Los SHA obtenidos se convierten en la fuente oficial de la migración.

## 8. Fase 3: tags de línea base

### 8.1 Nombre del tag

Usar el mismo nombre en todos los repositorios:

```text
monorepo-baseline-YYYY-MM-DD
```

Ejemplo:

```text
monorepo-baseline-2026-09-16
```

### 8.2 Crear tag anotado

En cada repositorio:

```powershell
git switch main
git pull --ff-only origin main
git tag -a monorepo-baseline-2026-09-16 -m "Backend monorepo migration baseline"
git push origin monorepo-baseline-2026-09-16
```

### 8.3 Verificar el tag remoto

```powershell
git ls-remote --tags origin monorepo-baseline-2026-09-16
```

Registrar en una tabla:

| Repositorio | Tag | SHA | Build base | PR abiertos resueltos |
|---|---|---|---|---|

## 9. Fase 4: rama de migración

La rama se crea únicamente en el repositorio destino:

```powershell
cd DocuArchiCore
git switch main
git pull --ff-only origin main
git switch -c architecture/backend-monorepo
git push --set-upstream origin architecture/backend-monorepo
```

Reglas:

- No reutilizar una rama de SCRUM funcional.
- No mezclar la migración con un ticket de negocio.
- Mantener commits pequeños por actividad.
- Evitar squash local para conservar trazabilidad durante la revisión.

## 10. Fase 5: importación Git con historial

### 10.1 Agregar remotos temporales

Ejemplo:

```powershell
git remote add migration-api https://github.com/miguelurueta/DocuArchi.Api.git
git remote add migration-abstractions https://github.com/miguelurueta/DocuArchiCore.Abstractions.git
git remote add migration-dtos https://github.com/miguelurueta/MiApp.DTOs.git
git remote add migration-models https://github.com/miguelurueta/MiApp.Models.git
git remote add migration-repository https://github.com/miguelurueta/MiApp.Repository.git
git remote add migration-services https://github.com/miguelurueta/MiApp.Services.git
```

### 10.2 Fetch de los tags de corte

```powershell
git fetch migration-api tag monorepo-baseline-2026-09-16
git fetch migration-abstractions tag monorepo-baseline-2026-09-16
git fetch migration-dtos tag monorepo-baseline-2026-09-16
git fetch migration-models tag monorepo-baseline-2026-09-16
git fetch migration-repository tag monorepo-baseline-2026-09-16
git fetch migration-services tag monorepo-baseline-2026-09-16
```

### 10.3 Importar mediante `git subtree`

Usar el tag, nunca `main` móvil:

```powershell
git subtree add --prefix=src/DocuArchi.Api migration-api monorepo-baseline-2026-09-16
git subtree add --prefix=src/DocuArchiCore.Abstractions migration-abstractions monorepo-baseline-2026-09-16
git subtree add --prefix=src/MiApp.DTOs migration-dtos monorepo-baseline-2026-09-16
git subtree add --prefix=src/MiApp.Models migration-models monorepo-baseline-2026-09-16
git subtree add --prefix=src/MiApp.Repository migration-repository monorepo-baseline-2026-09-16
git subtree add --prefix=src/MiApp.Services migration-services monorepo-baseline-2026-09-16
```

No utilizar `--squash` si se desea conservar el historial completo visible desde el monorepo.

### 10.4 Verificar cada importación

Después de cada subtree:

```powershell
git status --short
git log --oneline -- src/<proyecto>
git diff --check
```

Publicar checkpoints frecuentes:

```powershell
git push origin architecture/backend-monorepo
```

### 10.5 Eliminar remotos temporales

Solo después de verificar las importaciones:

```powershell
git remote remove migration-api
git remote remove migration-abstractions
git remote remove migration-dtos
git remote remove migration-models
git remote remove migration-repository
git remote remove migration-services
```

Los repositorios originales permanecen intactos en GitHub.

## 11. Fase 6: reorganización del proyecto Core

Mover el proyecto Core actual a:

```text
src/DocuArchiCore
```

Deben actualizarse cuidadosamente:

- Rutas de proyecto.
- Archivos incluidos mediante rutas relativas.
- Scripts que asumen el proyecto en la raíz.
- Rutas usadas por tests.
- Rutas en workflows.
- Rutas en herramientas OPSXJ.
- Rutas en documentación estructural.

La carpeta raíz conserva:

```text
.github
Docs
openspec
Tools
tests
src
global.json
NuGet.config
Directory.Build.props
Directory.Build.targets
DocuArchiBackend.sln
```

Si mover Core en el primer corte aumenta demasiado el riesgo, puede aplicarse una transición:

```text
Core permanece inicialmente en la raíz.
Los demás proyectos se importan bajo src.
Core se mueve en un segundo PR estructural.
```

Esta variante reduce el cambio inicial y acelera el primer build monorepo.

## 12. Fase 7: nueva solución .NET

Crear la solución:

```powershell
dotnet new sln --name DocuArchiBackend
```

Agregar proyectos:

```powershell
dotnet sln DocuArchiBackend.sln add src/DocuArchi.Api/DocuArchi.Api.csproj
dotnet sln DocuArchiBackend.sln add src/DocuArchiCore/DocuArchiCore.csproj
dotnet sln DocuArchiBackend.sln add src/DocuArchiCore.Abstractions/DocuArchiCore.Abstractions.csproj
dotnet sln DocuArchiBackend.sln add src/MiApp.DTOs/MiApp.DTOs.csproj
dotnet sln DocuArchiBackend.sln add src/MiApp.Models/MiApp.Models.csproj
dotnet sln DocuArchiBackend.sln add src/MiApp.Repository/MiApp.Repository.csproj
dotnet sln DocuArchiBackend.sln add src/MiApp.Services/MiApp.Services.csproj
```

Agregar proyectos de pruebas aplicables.

### 12.1 Actualizar `ProjectReference`

Orden de dependencias permitido:

```text
MiApp.DTOs
    ▲
    │
MiApp.Models
    ▲
    │
MiApp.Repository
    ▲
    │
MiApp.Services
    ▲
    │
DocuArchi.Api
```

`DocuArchiCore.Abstractions` puede ser consumido por las capas autorizadas, pero no debe depender de capas superiores.

### 12.2 Validar referencias

```powershell
dotnet list src/DocuArchi.Api/DocuArchi.Api.csproj reference
dotnet list src/MiApp.Services/MiApp.Services.csproj reference
dotnet list src/MiApp.Repository/MiApp.Repository.csproj reference
dotnet list src/MiApp.Models/MiApp.Models.csproj reference
```

No deben existir referencias a rutas externas al monorepo para los proyectos migrados.

## 13. Fase 8: restauración, compilación y pruebas

### 13.1 Restore bloqueado

```powershell
dotnet restore DocuArchiBackend.sln --locked-mode --configfile NuGet.config
```

Si falla:

- No regenerar lock files automáticamente sin revisión.
- Identificar qué proyecto o dependencia difiere.
- Comparar con la línea base.

### 13.2 Build completo

```powershell
dotnet build DocuArchiBackend.sln --configuration Release --no-restore
```

### 13.3 Build explícito de los hosts

```powershell
dotnet build src/DocuArchi.Api/DocuArchi.Api.csproj --configuration Release --no-restore
dotnet build src/DocuArchiCore/DocuArchiCore.csproj --configuration Release --no-restore
```

Este comando es obligatorio aunque la solución ya haya compilado.
Ambos comandos son obligatorios: API valida la unidad publicable y Core conserva su contrato de host compilable.

### 13.4 Tests

```powershell
dotnet test DocuArchiBackend.sln --configuration Release --no-build
```

También ejecutar suites focales por módulo y pruebas documentales.

### 13.5 Ejecución del host

```powershell
dotnet run --project src/DocuArchi.Api/DocuArchi.Api.csproj --configuration Release
```

Validar:

- Inicio correcto.
- Configuración.
- Inyección de dependencias.
- Swagger.
- Health checks disponibles.
- Conectividad solo en ambientes autorizados.

### 13.6 Publicación equivalente a IIS

```powershell
dotnet publish src/DocuArchi.Api/DocuArchi.Api.csproj `
  --configuration Release `
  --no-build `
  --output .tmp/publish-api

powershell -NoProfile -ExecutionPolicy Bypass `
  -File src/DocuArchiCore/Tools/iis-deploy/opsxdeploy.ps1 `
  doctor `
  --publishPath .tmp/publish-api
```

Validar que el paquete incluya API y las seis dependencias internas, que no incluya `DocuArchiCore.dll` y que no contenga valores sensibles.

## 14. Fase 9: actualizar `repo-catalog.json`

Agregar soporte explícito para dos layouts:

```text
sibling-repositories
monorepo
```

Configuración objetivo:

```json
{
  "workspace": {
    "layout": "monorepo",
    "coordinatorRepo": "DocuArchiCore",
    "solution": "DocuArchiBackend.sln",
    "deployProject": "src/DocuArchi.Api/DocuArchi.Api.csproj",
    "buildHosts": [
      "src/DocuArchi.Api/DocuArchi.Api.csproj",
      "src/DocuArchiCore/DocuArchiCore.csproj"
    ],
    "defaultBaseBranch": "main"
  }
}
```

Cada entrada representa un proyecto interno:

```json
{
  "name": "MiApp.Services",
  "role": "application-services",
  "relativePath": "src/MiApp.Services",
  "projectFile": "src/MiApp.Services/MiApp.Services.csproj",
  "requiredForBackendBuild": true
}
```

En modo monorepo no deben ser obligatorios:

- `remoteUrl` por proyecto.
- `allowedBaseBranches` por proyecto.
- Resolución de checkout hermano.
- Worktree por satélite.

## 15. Fase 10: actualizar Workspace Guard

El guard debe resolver el layout antes de validar:

```text
Leer repo-catalog
       ↓
¿layout=monorepo?
       ├── Sí: validar proyectos bajo src
       └── No: validar repositorios hermanos
```

Reglas monorepo:

- Todos los proyectos requeridos existen.
- Ningún `ProjectReference` autorizado sale del repositorio.
- La solución incluye los proyectos requeridos.
- El host declarado existe.
- No existen repositorios Git anidados accidentales bajo `src`.
- No existen rutas absolutas en proyectos o solución.
- La rama coordinadora es la única rama operativa.

## 16. Fase 11: actualizar `opsxj:orchestrate:new`

Comando conservado:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUMXX -NonInteractive
```

### 16.1 Flujo actual que debe conservarse en modo legacy

```text
layout=sibling-repositories
  → impacto por repositorio
  → ramas satélite
  → múltiples SHA
  → múltiples PR
```

### 16.2 Flujo nuevo monorepo

```text
layout=monorepo
  → impacto por proyecto
  → una rama
  → un SHA
  → un manifest
  → un PR
```

### 16.3 Comportamiento detallado

`orchestrate:new` debe:

1. Validar que se ejecuta desde la raíz del monorepo.
2. Leer Jira.
3. Crear el cambio OpenSpec.
4. Crear una sola rama `scrum-xxx-descripcion`.
5. Detectar proyectos afectados por rutas.
6. Generar una matriz de impacto por proyecto.
7. Generar un `build-manifest.json` de un solo repositorio.
8. Seleccionar perfiles de validación.
9. Ejecutar Workspace Guard en modo monorepo.
10. No crear ramas, commits o worktrees satélite.
11. No consultar PR en repositorios externos.
12. Registrar una única publicación coordinadora.

### 16.4 Nuevo `sync.md`

La matriz deja de ser por repositorio:

```text
| Proyecto | Impacta | Tipo | Motivo | Validación | Estado |
```

Ejemplo:

```text
| MiApp.DTOs | yes | implementation | contrato | build | todo |
| MiApp.Services | yes | implementation | servicio | focal_tests | todo |
| DocuArchi.Api | yes | implementation | endpoint | host_build | todo |
```

## 17. Fase 12: actualizar `orchestrate:publish`

En modo monorepo debe:

1. Verificar tareas OpenSpec.
2. Verificar revisión arquitectónica.
3. Verificar manifest y preflight.
4. Confirmar que la rama contiene cambios reales.
5. Crear o reutilizar un único PR en `DocuArchiCore`.
6. No publicar satélites.
7. No cambiar visibilidad de varios repositorios.
8. Registrar el PR único en el estado.
9. Esperar el CI monorepo.
10. Permitir merge solo cuando el gate inmutable pase.

## 18. Fase 13: actualizar `orchestrate:status`

El estado monorepo debe mostrar:

```text
Change
Lifecycle
Branch
PR único
Manifest SHA
Validation unit
Perfiles
Estado del CI
Estado del gate
OpenSpec
Revisión arquitectónica
Siguiente acción
```

No debe listar falsos PR faltantes por cada proyecto interno.

## 19. Fase 14: actualizar `orchestrate:archive`

El archivado monorepo debe:

1. Confirmar que el único PR funcional está mergeado.
2. Verificar la atestación del SHA funcional.
3. Sincronizar specs.
4. Mover el cambio a `openspec/changes/archive`.
5. Crear un PR de archivo en el mismo repositorio.
6. Reutilizar la atestación cuando solo cambie evidencia permitida.
7. Verificar el merge remoto.
8. Reconciliar el checkout local.
9. Finalizar Jira.

## 20. Fase 15: nuevo build manifest

Contrato propuesto:

```json
{
  "schemaVersion": "2.0",
  "workspaceLayout": "monorepo",
  "repository": "DocuArchiCore",
  "sha": "<sha funcional>",
  "solution": "DocuArchiBackend.sln",
  "deployProject": "src/DocuArchi.Api/DocuArchi.Api.csproj",
  "buildHosts": [
    "src/DocuArchi.Api/DocuArchi.Api.csproj",
    "src/DocuArchiCore/DocuArchiCore.csproj"
  ],
  "affectedProjects": [
    "MiApp.DTOs",
    "MiApp.Services",
    "DocuArchi.Api"
  ],
  "validationProfiles": [
    "backend",
    "docs",
    "opsxj"
  ]
}
```

La identidad se calcula con:

```text
repository SHA + manifestDigest + perfiles
```

`materializedHeads` puede conservarse por compatibilidad, pero contendrá únicamente el repositorio monorepo.

## 21. Fase 16: nuevo workflow monorepo

Crear inicialmente un workflow separado:

```text
.github/workflows/monorepo-backend-build.yml
```

No reemplazar inmediatamente el workflow actual.

### 21.1 Eventos

```yaml
pull_request:
  branches: [main]
push:
  branches: [main]
workflow_dispatch:
```

### 21.2 Flujo

```text
Checkout único
      ↓
Detectar rutas/proyectos afectados
      ↓
Crear plan inmutable
      ↓
Setup .NET y Node
      ↓
Install OpenSpec
      ↓
dotnet restore --locked-mode
      ↓
dotnet build DocuArchiBackend.sln
      ↓
dotnet test
      ↓
dotnet build DocuArchi.Api.csproj
      ↓
dotnet build DocuArchiCore.csproj
      ↓
dotnet publish DocuArchi.Api.csproj + opsxdeploy doctor
      ↓
Pruebas OPSXJ
      ↓
Pruebas documentales
      ↓
E2E aplicable
      ↓
Atestación remota
      ↓
Immutable validation gate
      ↓
Resumen
```

### 21.3 Checkout

El nuevo flujo utiliza:

```yaml
- uses: actions/checkout@v4
  with:
    fetch-depth: 0
```

No requiere `MULTIREPO_READ_TOKEN`.

### 21.4 Restore

```powershell
dotnet restore DocuArchiBackend.sln --locked-mode --configfile NuGet.config
```

### 21.5 Build

```powershell
dotnet build DocuArchiBackend.sln --configuration Release --no-restore
```

### 21.6 Host gate

```powershell
dotnet build src/DocuArchi.Api/DocuArchi.Api.csproj `
  --configuration Release `
  --no-restore
```

### 21.7 Tests

Ejecutar:

- Tests de solución.
- Tests focales seleccionados por rutas.
- Tests de OPSXJ.
- Tests documentales.
- E2E no-live dentro de CI.
- E2E live únicamente mediante ambiente y secretos autorizados.

### 21.8 Atestación

Conservar:

- `schemaVersion`.
- `origin=remote`.
- `validationUnitId`.
- `functionalSha`.
- `manifestDigest`.
- `profiles`.
- `requiredChecks`.
- `checkResults`.
- `runId`.
- `snapshotHeadSha`.
- `commands`.

## 22. Fase 17: CI dual temporal

Durante la migración existen dos workflows:

```text
Multi Repo Backend Build
Monorepo Backend Build
```

Regla crítica:

```text
Cada PR utiliza solo uno como gate obligatorio.
```

Selección:

```text
PR de rama legacy o SCRUM iniciado antes del corte
  → Multi Repo Backend Build

PR creado bajo catálogo monorepo
  → Monorepo Backend Build
```

No exigir ambos porque duplicaría tiempo y puede producir resultados contradictorios.

## 23. Fase 18: pruebas de OPSXJ

Agregar pruebas para:

- `orchestrate:new` en modo monorepo.
- Detección de proyectos afectados.
- Manifest de un solo SHA.
- Ausencia de worktrees satélite.
- Ausencia de PR satélite.
- `orchestrate:publish` con PR único.
- `orchestrate:status` con PR único.
- `orchestrate:archive` monorepo.
- Compatibilidad temporal con `sibling-repositories`.
- Rechazo de layout desconocido.
- Workspace Guard monorepo.
- Atestación de un solo repositorio.
- Cambios de evidencia posteriores al snapshot.

## 24. Fase 19: PR de migración

La migración se entrega en un único PR integral. Para mantener revisión y rollback, sus responsabilidades se separan en commits verificables:

```text
Commit 1: evidencia y línea base
Commit 2: importación de proyectos e historial
Commit 3: solución y ProjectReference
Commit 4: catálogo, Workspace Guard y OPSXJ monorepo
Commit 5: workflow CI monorepo, atestación y pruebas
Commit 6: documentación y evidencia de cutover preparado
```

Ningún commit intermedio se mergea por separado. Si GitHub no puede presentar el historial de forma revisable, adjuntar inventarios, hashes y comparación de árboles; no fragmentar `main` en estados no operativos.

## 25. Fase 20: branch protection del monorepo

Configurar `main` para exigir:

- Pull request obligatorio.
- Al menos una aprobación.
- Conversaciones resueltas.
- Rama actualizada antes del merge, si es viable.
- `Monorepo Backend Build` aprobado.
- `Immutable validation gate` aprobado.
- Prohibición de push directo.

No mantener como requerido un check del workflow multi-repo después del cutover.

## 26. Fase 21: cutover

El cutover solo ocurre cuando:

- El monorepo compila en local.
- El CI monorepo pasa remotamente.
- `DocuArchi.Api` inicia correctamente.
- `DocuArchiCore` continúa compilando como host web.
- El paquete de API supera `opsxdeploy doctor`.
- El rollback IIS fue ensayado con un paquete versionado.
- Las pruebas cumplen la línea base.
- OPSXJ funciona en modo monorepo.
- Se completó al menos un ensayo de `orchestrate:new` a `archive`.
- El rollback fue revisado.

Actividades del corte:

1. Merge de la migración a `main`.
2. Activar branch protection monorepo.
3. Declarar `workspace.layout=monorepo` como modo oficial.
4. Deshabilitar la creación de PR satélite desde OPSXJ.
5. Marcar repositorios anteriores como read-only operativo.
6. Comunicar el nuevo comando y flujo.

## 27. Fase 22: tratamiento de SCRUM activos

Cada SCRUM activo debe clasificarse:

### Opción A: finalizar antes del corte

Usar el flujo multi-repo actual hasta el cierre.

### Opción B: migrar al monorepo

1. Identificar commits por repositorio.
2. Aplicarlos sobre la rama monorepo mediante cherry-pick o reimplementación controlada.
3. Cerrar los PR satélite sin merge.
4. Crear un único PR monorepo.
5. Actualizar OpenSpec y trazabilidad.

No deben mantenerse dos PR funcionales paralelos del mismo SCRUM después del cutover.

## 28. Fase 23: repositorios antiguos

Durante estabilización:

- Mantenerlos privados.
- Bloquear merges funcionales.
- Añadir aviso de migración en README.
- Conservar issues, PR e historial.

Después de estabilizar:

- Archivar en GitHub o mantener read-only.
- Eliminar secrets y workflows innecesarios.
- Mantener tags de línea base.
- No borrar repositorios.

## 29. Fase 24: limpieza posterior

Solo después de varios SCRUM exitosos:

- Retirar `sibling-repositories` de OPSXJ.
- Retirar `MULTIREPO_READ_TOKEN`.
- Eliminar reconstrucción multi-repo.
- Eliminar publicación satélite.
- Eliminar lógica de dependencias entre PR.
- Simplificar `orchestration-state.json`.
- Actualizar documentación y ejemplos.
- Eliminar workflows antiguos como gates requeridos.

La eliminación debe hacerse en un cambio separado de la migración inicial.

## 30. Plan de rollback

### 30.1 Condiciones de rollback

- El host API no compila.
- El CI monorepo no puede reproducirse.
- Se pierde una dependencia necesaria.
- El despliegue no puede generar el artefacto esperado.
- El paquete altera `C:\AppData\DocuArchiApi` o cambia inesperadamente la composición de assemblies.
- OPSXJ bloquea el trabajo operativo.

### 30.2 Procedimiento

1. Detener merges en el monorepo.
2. No eliminar la rama de migración.
3. Volver a `workspace.layout=sibling-repositories`.
4. Reactivar el workflow multi-repo.
5. Reactivar permisos de los repositorios anteriores.
6. Restaurar operación desde los tags `monorepo-baseline-*`.
7. Registrar las causas del rollback.

No usar `git reset --hard` contra repositorios compartidos ni reescribir `main`.

## 31. Criterios de aceptación

La migración se considera completa cuando:

- Existe un único repositorio backend operativo.
- Todos los proyectos requeridos están dentro de `src`.
- El historial de origen es trazable.
- `DocuArchiBackend.sln` restaura y compila.
- `DocuArchi.Api` compila y ejecuta.
- `DocuArchiCore` compila sin ser publicado dentro del paquete API.
- El paquete de API es equivalente al contrato IIS documentado.
- Existe `release-info.json` ligado al SHA y al digest del paquete.
- Las pruebas pasan o mantienen únicamente bloqueos preexistentes aceptados.
- El CI utiliza un solo checkout.
- El CI no requiere `MULTIREPO_READ_TOKEN`.
- La atestación corresponde a un único SHA.
- `orchestrate:new` crea una sola rama.
- `orchestrate:publish` crea un solo PR.
- `orchestrate:status` no espera PR satélite.
- `orchestrate:archive` verifica y archiva el PR único.
- Los repositorios anteriores están congelados o archivados.
- Existe rollback documentado y probado.

## 32. Cronograma sugerido revisado

### Días 1 y 2

- Inventario.
- Resolución de PR activos.
- Alineación de `main`.
- Tags de corte.
- Rama de migración.
- Importación inicial.

### Días 3 y 4

- Solución única.
- ProjectReference.
- Restore y build.
- Corrección de rutas estructurales.

### Días 5 a 7

- Catálogo monorepo.
- Workspace Guard.
- `orchestrate:new`, `status` y `publish`.

### Días 8 y 9

- Workflow monorepo.
- Atestación y gate.
- Pruebas OPSXJ.
- Ensayo completo.

### Días 10 a 12

- Estabilización.
- Validación de API.
- Ensayo de publicación y rollback IIS.
- Piloto completo con un SCRUM real.
- Cutover.
- Comunicación y congelación definitiva.

Reservar hasta tres días hábiles adicionales si aparecen divergencias en `main`, branch protection, facturación de Actions o permisos IIS. La ventana razonable total es de 8 a 15 días hábiles; 2 a 4 días solo cubren un prototipo sin cutover productivo.

## 33. Flujo final esperado

```text
opsxj:orchestrate:new SCRUMXX -NonInteractive
                    ↓
Una rama en DocuArchiCore
                    ↓
Cambios en uno o varios proyectos bajo src
                    ↓
Pruebas focales
                    ↓
Manifest de un único SHA
                    ↓
Preflight local
                    ↓
Un PR
                    ↓
Monorepo Backend Build
                    ↓
Restore + build solución + tests + build de ambos hosts
                    ↓
Publish/doctor de DocuArchi.Api
                    ↓
Atestación remota
                    ↓
Immutable validation gate
                    ↓
Un merge
                    ↓
orchestrate:archive
                    ↓
Jira finalizado
```

## 34. Decisión recomendada

Aplicar la migración de forma incremental, mantener temporalmente ambos layouts y convertir el monorepo en fuente única únicamente después de obtener un CI remoto verde y una ejecución completa de OPSXJ.

No crear una aplicación orquestadora adicional. La solución es reducir la cantidad de estados distribuidos, no introducir otro sistema que deba coordinarlos.
