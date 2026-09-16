# Guía del agente para migrar OPSXJ de multi-repo a monorepo

Fecha: 2026-09-16

## 1. Objetivo

Actualizar OPSXJ sin cambiar su interfaz pública:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XXX
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-XXX -NonInteractive
```

El comportamiento interno debe seleccionarse mediante:

```text
workspace.layout = sibling-repositories | monorepo
```

## 2. Instrucción para el agente

```text
Actúa como arquitecto senior de automatización .NET, PowerShell, Git y GitHub
Actions. Dentro del cambio OpenSpec backend-monorepo-bootstrap, adapta OPSXJ
para soportar layout monorepo sin romper temporalmente sibling-repositories.

Conserva los comandos públicos y sus parámetros. Implementa selección explícita
por workspace.layout. En monorepo debe existir una rama, un repositorio, un PR,
un SHA y un CI. No deben crearse ramas, worktrees, PR, checkouts, cambios de
visibilidad ni estados satélite.

Trabaja mediante tareas OpenSpec atómicas. Antes de modificar código, inspecciona
las funciones, contratos JSON, tests y workflows existentes. Ejecuta pruebas
después de cada responsabilidad modificada. No declares compatibilidad si no fue
probada. Detente antes de push, creación/merge de PR, branch protection, secrets
o cambios de visibilidad.
```

## 3. Archivos centrales a inspeccionar

```text
Tools/jira-open/opsxj.ps1
Tools/jira-open/package.json
Tools/jira-open/test-opsxj-orchestrate-flow.ps1
Tools/jira-open/test-opsxj-orchestrate-publish-flow.ps1
Tools/jira-open/test-opsxj-orchestrate-status.ps1
Tools/jira-open/test-opsxj-orchestrate-archive-flow.ps1
Tools/jira-open/test-repo-catalog.ps1
Tools/jira-open/ci-validation-plan.ps1
Tools/jira-open/ci-validate.ps1
Tools/jira-open/validation-gate.ps1
Tools/jira-open/workspace-reconstruct.ps1
openspec/context/repo-catalog.json
.github/workflows/multirepo-backend-build.yml
.github/workflows/reusable-multirepo-backend-build.yml
```

El agente debe confirmar los nombres existentes con:

```powershell
rg --files Tools/jira-open .github/workflows openspec/context
rg -n 'function Invoke-Orchestrate(New|Publish|Status|Archive)' Tools/jira-open/opsxj.ps1
rg -n 'orchestrate:new|orchestrate:publish|orchestrate:status|orchestrate:archive' Tools/jira-open/package.json
```

## 4. Cambio de catálogo

El catálogo debe distinguir repositorio de proyecto:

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

Los siete componentes continúan registrados como proyectos internos con rutas y dependencias permitidas. En modo monorepo no requieren `remote`, rama ni credencial individual.

Implementar una función central, conceptualmente:

```text
Get-WorkspaceLayout(RepoRoot)
  → sibling-repositories
  → monorepo
```

No dispersar lecturas directas de `workspace.layout` por todo `opsxj.ps1`.

## 5. Comportamiento de `orchestrate:new`

Función actual principal:

```text
Invoke-OrchestrateNew
```

En modo monorepo debe:

1. Validar que se ejecuta desde la raíz del monorepo.
2. Consultar Jira con las reglas actuales.
3. Crear o reutilizar un único cambio OpenSpec.
4. Calcular una sola rama `scrum-xxx-descripcion`.
5. Detectar impacto por ruta/proyecto, no por repositorio remoto.
6. Crear una matriz de proyectos afectados.
7. Generar estado monorepo con un repositorio y un SHA base.
8. Generar manifest con `deployProject` y `buildHosts`.
9. Ejecutar Workspace Guard aplicable.
10. Conservar revisión arquitectónica y revisión OpenSpec.

No debe:

- preparar checkouts satélite;
- crear ramas en otros repositorios;
- crear worktrees externos;
- consultar remotos de proyectos internos;
- clasificar PR satélite;
- cambiar visibilidad;
- solicitar `MULTIREPO_READ_TOKEN`.

## 6. Comportamiento de `orchestrate:publish`

Función actual principal:

```text
Invoke-OrchestratePublish
```

En modo monorepo debe:

1. Resolver el cambio OpenSpec activo.
2. Exigir tareas terminadas.
3. Exigir revisión OpenSpec y arquitectónica vigentes.
4. Ejecutar preflight/validación local configurada.
5. Confirmar que la rama contiene cambios reales.
6. Crear o reutilizar un único PR en el monorepo.
7. Registrar un solo `repository`, `branch`, `headSha` y `pullRequest`.
8. Esperar el CI del PR único.
9. Impedir merge si la atestación no corresponde al SHA funcional.

Debe eliminar del camino monorepo:

- plan de publicación satélite;
- orden de dependencias entre PR;
- apertura temporal de repositorios;
- `-TemporaryPublicRepos`;
- checkout con token multi-repo;
- merge secuencial de satélites.

La compatibilidad legacy puede conservar las funciones existentes, pero el dispatcher debe impedir que se ejecuten en layout monorepo.

## 7. Comportamiento de `orchestrate:status`

Función actual principal:

```text
Invoke-OrchestrateStatus
```

Salida monorepo mínima:

```json
{
  "layout": "monorepo",
  "issueKey": "SCRUM-XXX",
  "changeName": "scrum-xxx-descripcion",
  "branch": "scrum-xxx-descripcion",
  "pullRequest": 123,
  "headSha": "...",
  "validationUnitId": "...",
  "ci": "pending|passed|failed",
  "merge": "pending|merged",
  "nextAction": "..."
}
```

No debe mostrar repositorios o PR satélite en modo monorepo. La salida `-Output json` debe seguir siendo JSON válido sin mensajes adicionales en stdout.

## 8. Comportamiento de `orchestrate:archive`

Función actual principal:

```text
Invoke-OrchestrateArchive
```

En modo monorepo debe:

1. Confirmar que el PR funcional único está mergeado.
2. Confirmar el SHA mergeado.
3. Verificar la atestación correspondiente.
4. Validar tareas y revisiones.
5. Sincronizar specs cuando corresponda.
6. Archivar el cambio OpenSpec.
7. Crear/reutilizar un único PR documental si el flujo lo requiere.
8. Reconciliar el checkout local.
9. Finalizar Jira bajo las reglas actuales.

No debe esperar merges satélite ni reconstruir una matriz de heads.

## 9. Contratos de estado y manifest

El estado debe versionarse. No reinterpretar silenciosamente estados multi-repo existentes.

Ejemplo conceptual:

```json
{
  "schemaVersion": 3,
  "workspaceLayout": "monorepo",
  "repository": "DocuArchiCore",
  "baseBranch": "main",
  "branch": "scrum-xxx-descripcion",
  "headSha": "...",
  "pullRequest": null,
  "affectedProjects": ["MiApp.DTOs", "MiApp.Services", "DocuArchi.Api"]
}
```

Manifest conceptual:

```json
{
  "schemaVersion": "3.0",
  "workspaceLayout": "monorepo",
  "repository": "DocuArchiCore",
  "sha": "...",
  "solution": "DocuArchiBackend.sln",
  "deployProject": "src/DocuArchi.Api/DocuArchi.Api.csproj",
  "buildHosts": [
    "src/DocuArchi.Api/DocuArchi.Api.csproj",
    "src/DocuArchiCore/DocuArchiCore.csproj"
  ],
  "affectedProjects": [],
  "validationProfiles": []
}
```

La versión definitiva debe decidirse en el diseño OpenSpec después de inspeccionar los schemas vigentes. No copiar estos números sin verificar compatibilidad.

## 10. CI monorepo

Crear un workflow con:

```text
Checkout único
→ setup-dotnet
→ setup-node
→ restore --locked-mode
→ build solución
→ tests
→ build API
→ build Core
→ publish API
→ opsxdeploy doctor
→ pruebas OPSXJ
→ pruebas documentales
→ atestación
→ immutable validation gate
```

No debe contener:

```text
MULTIREPO_READ_TOKEN
checkout de satélites
workspace-reconstruct multi-repo
materializedHeads con siete SHA
cambio temporal de visibilidad
```

## 11. Pruebas obligatorias

Crear o actualizar pruebas independientes para ambos layouts.

### `orchestrate:new`

- Monorepo crea una sola rama lógica.
- Registra proyectos afectados.
- No crea satélites ni worktrees externos.
- Segunda ejecución es idempotente.
- Layout desconocido falla con código claro.

### `orchestrate:publish`

- Crea/reutiliza un PR único.
- No invoca visibilidad ni publicación satélite.
- Bloquea tareas incompletas.
- Bloquea revisión ausente o desactualizada.
- Bloquea CI o atestación incompatibles.
- `-Resume` retoma el mismo PR.

### `orchestrate:status`

- Texto y JSON reflejan un único PR.
- `-Output json` no mezcla logs.
- `nextAction` corresponde al estado real.

### `orchestrate:archive`

- Bloquea si el PR no está mergeado.
- Archiva después de validar SHA y atestación.
- No espera satélites.
- Reejecución es idempotente.

### Regresión legacy

- `sibling-repositories` conserva las pruebas existentes.
- Ninguna prueba legacy se elimina para ocultar un fallo.
- Toda variación intencional se documenta en OpenSpec.

Comandos base:

```powershell
npm.cmd --prefix Tools/jira-open test
npm.cmd --prefix Tools/jira-open run opsxj:test-pr
npm.cmd --prefix Tools/jira-open run opsxj:test-archive
npm.cmd --prefix Tools/jira-open run opsxj:test-stability
npm.cmd --prefix Tools/jira-open run opsxj:test-ci-pr-validation
npm.cmd --prefix Tools/jira-open run opsxj:test-validation-gate
npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-manifest
```

El agente debe consultar `package.json` y usar únicamente scripts que realmente existan; si añade scripts, debe añadir también su prueba y documentación.

## 12. Prueba piloto sin efectos remotos

Preparar fixtures/mocks para ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-TEST -NonInteractive
```

Resultado esperado en evidencia de prueba:

```text
layout: monorepo
branches: 1
repositories: 1
pullRequestsPlanned: 1
satelliteWorktrees: 0
visibilityChanges: 0
externalCheckouts: 0
```

No usar un Jira real ni crear ramas remotas durante esta prueba.

## 13. Piloto real después del merge

Con autorización y un SCRUM real de bajo riesgo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XXX -Output json
```

Después de implementar el SCRUM:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive
```

Tras CI y merge:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-XXX -NonInteractive
```

El agente se detiene antes de push, PR, merge y cambios de Jira hasta recibir autorización.

## 14. Gates de aceptación

- Los cuatro comandos públicos conservan nombre y parámetros esenciales.
- `workspace.layout` selecciona el flujo de forma centralizada.
- Monorepo produce una rama, un PR y un SHA.
- No se ejecuta lógica satélite en monorepo.
- El modo legacy conserva sus pruebas durante la transición.
- Estado y manifest tienen schema versionado.
- CI usa checkout único y no requiere token multi-repo.
- Todas las pruebas OPSXJ pasan.
- El piloto simulado demuestra cero efectos satélite.
- El piloto real completa `new → publish → status → archive`.

## 15. Retiro del modo multi-repo

No eliminar `sibling-repositories` en el mismo commit que introduce monorepo.

Retirarlo en un cambio posterior, únicamente cuando:

1. El bootstrap esté mergeado.
2. El CI monorepo sea obligatorio.
3. Al menos un SCRUM piloto haya cerrado correctamente.
4. Los repositorios anteriores estén read-only.
5. No existan SCRUM activos bajo el flujo anterior.
6. El rollback de transición ya no sea necesario.

## 16. Reporte del agente

En cada actualización informar:

```text
Fase:
Tarea OpenSpec:
Funciones modificadas:
Contratos modificados:
Pruebas ejecutadas:
Resultado:
Regresión legacy:
Efectos remotos: ninguno | detalle autorizado
Siguiente gate:
```
