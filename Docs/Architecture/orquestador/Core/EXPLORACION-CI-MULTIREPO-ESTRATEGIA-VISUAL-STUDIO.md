# Exploración — CI multi-repo con estrategia de compilación de Visual Studio

## Propósito

Reducir el tiempo del flujo OPSXJ sin perder la validación de integración que hoy ofrece Visual Studio. Esta exploración no propone migrar todavía a monorepo: primero corrige los reinicios artificiales de CI en el modelo multi-repo.

## Hallazgo principal

Visual Studio ya compila correctamente porque no compila por repositorio; carga `DocuArchiCore.sln` y resuelve sus `ProjectReference` en una topología local estable.

```text
GestorDocumental/
├─ DocuArchiCore/                 <- contiene DocuArchiCore.sln
├─ DocuArchi.Api/
├─ DocuArchiCore.Abstractions/
├─ MiApp.DTOs/
├─ MiApp.Models/
├─ MiApp.Repository/
└─ MiApp.Services/
```

La solución contiene referencias relativas a los repositorios hermanos, por ejemplo `..\MiApp.DTOs\MiApp.DTOs.csproj`. El CI debe materializar esa misma topología y compilar la misma solución; no debe sustituir la integración por builds aislados.

## Estado actual

El workflow reutilizable `.github/workflows/reusable-multirepo-backend-build.yml` ya reconstruye el workspace multi-repo y ejecuta:

```powershell
dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln --configuration Release --no-restore
dotnet test DocuArchiCore.sln --configuration Release --no-build
```

Por tanto, la compilación de integración coincide conceptualmente con la de Visual Studio. El problema de tiempo se origina en la orquestación:

```text
PR funcional pasa CI
    ↓
publish --resume actualiza state/sync y hace commit/push
    ↓
CI vuelve a iniciar sobre el mismo código funcional
    ↓
evidencia arquitectónica se actualiza en otro commit/push
    ↓
CI vuelve a iniciar
    ↓
archive abre otro PR y valida nuevamente
```

En SCRUM-370 se observaron tres ciclos de CI para el PR funcional, más una validación de archive. También se identificó un defecto de idempotencia: el reintento de `orchestrate:archive -Finalize` no reconoció el cambio ya archivado en el worktree y buscó artefactos en la ruta activa.

## Diseño objetivo

### 1. Un SHA funcional por PR

Una vez que un PR funcional entra a CI, `publish -Resume` no puede cambiar su SHA por snapshots, métricas, `sync.md` ni evidencia operacional.

```text
PR funcional
  └─ código + OpenSpec inicial + manifest de compilación
       └─ una CI funcional

GitHub
  └─ fuente de verdad de PR, checks, SHA y merge

Archive PR
  └─ state final + evidencia versionada + specs sincronizadas + métricas iniciales
       └─ una CI liviana de archive
```

### 2. Manifest reproducible de compilación

Antes de abrir el PR, OPSXJ debe producir un manifest inmutable con la solución y los SHA de todos los repositorios que Visual Studio tendría materializados localmente.

```json
{
  "solution": "DocuArchiCore/DocuArchiCore.sln",
  "repos": {
    "DocuArchiCore": "<sha-del-pr>",
    "DocuArchi.Api": "<sha-validado>",
    "DocuArchiCore.Abstractions": "<sha-validado>",
    "MiApp.DTOs": "<sha-validado>",
    "MiApp.Models": "<sha-validado>",
    "MiApp.Repository": "<sha-validado>",
    "MiApp.Services": "<sha-validado>"
  }
}
```

El workflow hace checkout de esos SHA y ejecuta `dotnet build` sobre la solución. Así no compila accidentalmente contra la versión más reciente de un satélite publicada después de abrir el PR.

### 3. `publish -Resume` operativo y de solo lectura para el PR

`publish -Resume` consulta GitHub y devuelve estado estructurado, pero no realiza `git commit` ni `git push` en la rama funcional.

- GitHub es la fuente de verdad para PR, checks, merge SHA y timestamps.
- El cache local y los logs pueden conservar snapshots para diagnóstico.
- El estado y la evidencia versionados se consolidan una sola vez dentro del PR de archive.
- Un reintento no crea una CI adicional si el SHA funcional no cambió.

### 4. Evidencia arquitectónica ligada al código

Separar los conceptos:

- `reviewedImplementationSha`: SHA funcional revisado.
- `operationalSnapshot`: datos de CI, PR, merge y métricas.

La compuerta arquitectónica valida el SHA funcional. No exige renovar la revisión cuando cambian únicamente estado remoto, métricas, `sync.md` o evidencia de operación.

La evidencia final versionada viaja en el archive y referencia el SHA funcional validado.

### 5. Archive idempotente

`orchestrate:archive -Resume` debe:

1. Encontrar un PR de archive existente por issue/branch.
2. Validar el contenido en `openspec/changes/archive/<fecha>-<change>/` si ya fue preparado.
3. No volver a exigir `proposal.md`, `tasks.md` ni specs en la ruta activa.
4. Consultar checks requeridos del PR de archive.
5. Con checks válidos, fusionar, verificar `origin/main` y solo entonces actualizar Jira.
6. Reintentar sin crear worktree, rama, commit, PR ni CI duplicados.

El defecto observado en SCRUM-370 corresponde exactamente al paso 3.

### 6. Métricas sin commits post-merge

`flow-metrics.json` en el archive guarda el snapshot conocido al momento de crear el PR de archive. Las métricas terminales —merge y Jira— se calculan en `orchestrate:status -Output json` a partir de GitHub, Jira y logs.

No se debe crear un commit posterior al merge solo para completar una duración: reiniciaría CI o dejaría otra rama sin integrar.

## Clasificación de cambios en CI

El workflow debe clasificar el commit entrante, no el diff acumulado del PR. GitHub evalúa filtros `paths` del PR contra el diff completo base/head; por eso un commit posterior de evidencia vuelve a disparar trabajos si el PR ya incluyó cambios de tooling.

| Cambio entrante | Validación requerida |
|---|---|
| `.cs`, `.csproj`, `.sln`, NuGet, `Directory.Build.*`, lock files | Workspace completo + restore + build de `DocuArchiCore.sln` |
| `Tools/jira-open/**` | Suite OPSXJ; build completo solo si cambia reconstrucción, manifest o workflow |
| `.github/workflows/**` de build | Workspace completo + build de solución |
| `Docs/**`, `openspec/**`, métricas y evidencia | OpenSpec/docs; sin restore ni build .NET |
| Snapshot de `publish -Resume` | No se hace push a la rama funcional |

La clasificación debe tener una allowlist explícita. Un cambio de workflow o de manifest siempre requiere integración completa.

## Archivos previstos

| Archivo | Cambio |
|---|---|
| `Tools/jira-open/opsxj.ps1` | Resume sin commit/push funcional; state/evidencia final en archive; archive reanudable. |
| `Tools/jira-open/ci-pr-validation.ps1` | Clasificación por commit entrante y manifest de SHA. |
| `.github/workflows/multirepo-backend-build.yml` | Detección precisa de cambios y concurrencia por PR. |
| `.github/workflows/reusable-multirepo-backend-build.yml` | Checkout por manifest y compilación de la solución. |
| `.github/workflows/opsxj-tooling-tests.yml` | Concurrencia y pruebas de tooling sin build innecesario. |
| `global.json` | Fijar el SDK .NET común entre Visual Studio y CI. |
| `Tools/jira-open/test-opsxj-*.ps1` | Pruebas de no-push en Resume, idempotencia archive y topología reproducible. |

## Concurrencia y cache

Mantener cache NuGet. Agregar concurrencia por PR para cancelar ejecuciones obsoletas de cambios funcionales rápidos:

```yaml
concurrency:
  group: backend-${{ github.event.pull_request.number || github.ref }}
  cancel-in-progress: true
```

La concurrencia no es suficiente por sí sola: si un snapshot hace push, cancela el build anterior y genera otro. Primero se deben eliminar los pushes operacionales del PR funcional.

## Criterios de aceptación y pruebas

1. `publish -Resume` no cambia `HEAD`, no hace push y no crea ejecución CI adicional.
2. Un cambio exclusivamente operacional no ejecuta restore ni `dotnet build`.
3. Un cambio C# o de referencias reconstruye todos los repositorios y compila `DocuArchiCore.sln`.
4. El runner utiliza los SHA definidos por el manifest de compilación.
5. El archive preparado finaliza con `-Resume -AutoMerge` sin exigir artefactos activos.
6. Un reintento de archive no crea worktree, branch, commit, PR o CI adicional.
7. Máximo una CI funcional y una CI liviana de archive por SCRUM.
8. Los checks `SKIPPED` no bloquean cuando el detector declara que el build no aplica.

## Secuencia recomendada

1. Diseñar y probar primero `publish -Resume` sin mutación de la rama funcional.
2. Implementar manifest reproducible y clasificación por commit entrante.
3. Corregir archive reanudable y consolidación final de evidencia/specs.
4. Agregar métricas derivadas de consultas remotas, sin commits post-merge.
5. Medir el flujo con los criterios anteriores antes de considerar una migración a monorepo.

## Decisión arquitectónica

El multi-repo puede conservarse temporalmente: Visual Studio y el CI ya pueden compilar el mismo grafo. La mejora determinante es separar cambios funcionales de estado operacional. Migrar a monorepo reduciría aún más la coordinación, pero no reemplaza esta corrección.
