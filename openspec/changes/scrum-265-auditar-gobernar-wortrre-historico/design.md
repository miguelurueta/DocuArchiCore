## Context

- Jira issue key: `SCRUM-265`
- Jira summary: `AUDITAR-GOBERNAR-WORTRRE-HISTORICO`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-265
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-08-limpiar-clones-worktrees-historicos-y-gobernar-workspaces.md`
- Catalogo base: `openspec/context/repo-catalog.json`
- Config governance relacionado: SCRUM-264
- Bootstrap/doctor relacionado: SCRUM-262
- API run relacionado: SCRUM-263

## Problem Statement

El workspace multi-repo puede contener clones historicos y worktrees creados durante SCRUMs anteriores, por ejemplo:

```text
DocuArchi.Api.scrum110
DocuArchi.Api.scrum126-clean
MiApp.Services.scrum87
.tmp/opsxj
.opsxj/worktrees
```

Estos directorios pueden producir:

- falsos positivos en `rg`, doctor y scripts;
- confusion en Visual Studio;
- diagnosticos erroneos en bootstrap;
- duplicidad de origins;
- ambiguedad entre repo oficial y repo temporal;
- onboarding local no reproducible.

El cambio debe auditar y gobernar esos casos sin limpiar automaticamente nada.

## Architectural Decision

`repo-catalog.json` sigue siendo la unica fuente de verdad para repos oficiales. `workspace-layout-policy.json` es una policy auxiliar y no puede duplicar repos, remotos ni ramas.

```text
repo-catalog.json
  -> repos oficiales, rutas esperadas, remotos, roles

workspace-layout-policy.json
  -> carpetas auxiliares permitidas, raices de worktrees gestionados, patrones ambiguos

workspace-hygiene.ps1
  -> deteccion no destructiva, clasificacion, output, reportes
```

## New Policy Contract

Crear `openspec/context/workspace-layout-policy.json` con formato minimo:

```json
{
  "schemaVersion": "1.0",
  "policyVersion": "2026.06.08",
  "allowedAuxiliaryPaths": [
    ".tmp/opsxj",
    ".opsxj/worktrees",
    "Tools/jira-open/.opsxj"
  ],
  "managedWorktreeRoots": [
    ".opsxj/worktrees",
    ".tmp/opsxj"
  ],
  "ambiguousNamePatterns": [
    "*.scrum*",
    "*.clean*",
    "*.local*"
  ],
  "defaultSeverity": "warning"
}
```

Validation rules:

- `schemaVersion` requerido.
- `policyVersion` requerido.
- `allowedAuxiliaryPaths` requerido y relativo.
- `managedWorktreeRoots` requerido y relativo.
- `ambiguousNamePatterns` requerido.
- Prohibidas rutas absolutas.
- Prohibidos `..` que escapen del workspace.
- Prohibidas URLs remotas.
- Prohibidos secretos.
- Prohibida duplicacion de repos oficiales.

## Command Contract

Agregar script npm:

```json
"opsxj:workspace:hygiene": "powershell -NoProfile -ExecutionPolicy Bypass -File ./workspace-hygiene.ps1",
"opsxj:test-workspace-hygiene": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-workspace-hygiene.ps1"
```

Comandos soportados:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -CheckOnlineRemotes
```

`-CheckOnlineRemotes` es opcional. Por defecto el comando no debe contactar red ni GitHub.

## Runtime Model

### Workspace Root

Por defecto:

- Si se ejecuta desde `DocuArchiCore`, el workspace root es el parent que contiene los repos hermanos.
- `-WorkspaceRoot` puede sobrescribirlo.
- Cualquier path inspeccionado debe resolverse con `GetFullPath` y validarse dentro del workspace root.

### Catalog Resolution

El comando debe leer:

```text
openspec/context/repo-catalog.json
```

Desde el repo coordinador. Debe resolver cada repo oficial usando `relativePath`.

### Policy Resolution

El comando debe leer:

```text
openspec/context/workspace-layout-policy.json
```

Si falta o es invalido:

- status `FAIL`;
- severity `error`;
- mensaje accionable;
- no continuar con analisis parcial que pueda ser enganoso.

## Detection Rules

### valid-repository

Repo Git ubicado exactamente en la ruta declarada por `repo-catalog.json`.

### ambiguous-clone

Carpeta cuyo nombre coincide con un patron ambiguo o cuyo origin corresponde a un repo oficial pero esta fuera de la ruta oficial.

### duplicate-origin

Dos o mas carpetas Git apuntan al mismo origin normalizado.

Normalizacion minima:

- trim;
- lower-case para comparacion;
- remover trailing slash;
- remover sufijo `.git`;
- convertir `git@github.com:owner/repo.git` a `https://github.com/owner/repo` cuando sea directo.

### unknown-repository

Carpeta Git con origin que no corresponde a ningun repo del catalogo.

### invalid-location

Repo o carpeta auxiliar fuera de:

- ruta oficial de `repo-catalog.json`;
- `allowedAuxiliaryPaths`;
- `managedWorktreeRoots`.

### managed-worktree

Worktree ubicado bajo una raiz declarada en `managedWorktreeRoots`.

### unmanaged-worktree

Worktree valido pero fuera de raices gestionadas.

### orphan-worktree

Worktree listado por Git cuya ruta no existe, no puede resolverse o apunta a metadata rota.

### policy-violation

Carpeta auxiliar o patron que viola `workspace-layout-policy.json`.

## Severity Rules

- `error`: catalogo invalido, policy invalida, workspace root invalido, Git no disponible si impide inspeccion, path fuera de workspace por escape.
- `warning`: ambiguous clone, duplicate origin, unknown repository, unmanaged worktree, orphan worktree, repo declarado ausente.
- `info`: repo oficial valido, auxiliar permitido, worktree gestionado.

No se bloquea deuda historica por defecto. El comando puede salir con codigo 0 si solo hay warnings. Debe salir distinto de 0 cuando existan errors.

## Non-Destructive Safety Contract

El codigo no puede ejecutar:

```text
Remove-Item
rm
del
rmdir
git clean
git reset
git checkout
git switch
git worktree prune
Move-Item
Rename-Item
```

Excepcion: las pruebas pueden usar `Remove-Item` exclusivamente para limpiar carpetas temporales creadas por el propio test dentro de `%TEMP%`.

El comando productivo solo puede:

- leer archivos;
- ejecutar comandos Git de inspeccion (`status`, `remote get-url origin`, `worktree list --porcelain`, `rev-parse`);
- crear directorio de reportes;
- escribir `workspace-hygiene-report.json`.

## Output

### Human

Debe ser compacto y accionable:

```text
WARN workspace:hygiene

Type:
ambiguous-clone

Repo:
DocuArchi.Api

Path:
D:\...\DocuArchi.Api.scrum126-clean

Origin:
https://github.com/miguelurueta/DocuArchi.Api.git

Suggested Action:
Review manually and archive outside the active workspace if no longer needed.
```

### JSON

Debe ser estable:

```json
{
  "status": "WARN",
  "workspaceMode": "full",
  "catalogVersion": "2026.06.07",
  "policyVersion": "2026.06.08",
  "reposDetected": [],
  "reposCatalogued": [],
  "ambiguousClones": [],
  "duplicateOrigins": [],
  "orphanWorktrees": [],
  "unknownRepositories": [],
  "warnings": [],
  "errors": [],
  "durationMs": 0
}
```

## Report

Generar:

```text
Tools/jira-open/.opsxj/reports/workspace-hygiene-report.json
```

El reporte debe incluir:

- `runId`;
- `timestamp`;
- `workspaceRoot`;
- `workspaceMode`;
- `catalogVersion`;
- `policyVersion`;
- repos oficiales encontrados;
- repos ausentes;
- clones ambiguos;
- duplicate origins;
- worktrees gestionados;
- worktrees no gestionados;
- worktrees huerfanos;
- repos desconocidos;
- recomendaciones.

No se deben generar reportes en la raiz del repo.

## Doctor Integration

`workspace:doctor` ya existe. SCRUM-265 debe agregar una opcion condicional:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -CheckAmbiguousClones
```

Comportamiento:

- invoca o reutiliza la logica de hygiene;
- agrega resumen al reporte del doctor;
- no bloquea por warnings;
- no duplica reglas del catalogo o policy.

## Bootstrap Integration

`workspace:bootstrap` ya existe. En este SCRUM la integracion debe ser ligera:

- antes de clonar, puede consultar la policy si existe;
- si detecta carpeta ambigua para un repo a clonar, debe reportar warning;
- no debe clonar encima;
- no debe limpiar ni renombrar.

Si el impacto resulta mayor, documentar como tarea futura en vez de refactor amplio.

## Testing Strategy

Crear `Tools/jira-open/test-workspace-hygiene.ps1`.

Las pruebas deben:

- crear workspaces temporales;
- usar repos Git locales;
- usar bare repos locales o remotos ficticios;
- no depender de GitHub real;
- no requerir red;
- verificar output JSON;
- verificar reporte;
- verificar que el comando productivo no contiene comandos destructivos.

Casos minimos:

- repo oficial valido;
- catalogo inexistente;
- catalogo invalido;
- policy inexistente;
- policy invalida;
- clone ambiguo por patron;
- duplicate origin;
- unknown repository;
- managed worktree;
- unmanaged worktree;
- orphan worktree o metadata rota si se puede simular;
- output JSON;
- reporte generado;
- red no requerida por defecto.

## Documentation

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-265-Workspace-Hygiene.md
```

Debe explicar:

- que detecta;
- que no hace;
- layout permitido;
- policy;
- comandos;
- ejemplos;
- reporte;
- troubleshooting;
- limpieza manual segura;
- integracion con doctor/bootstrap;
- limitaciones.

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar hallazgo/solucion sobre clones y worktrees historicos.

## Validation

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-hygiene
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
openspec.cmd validate scrum-265-auditar-gobernar-wortrre-historico --strict
```

Build .NET completo no aplica si solo se modifican tooling PowerShell, OpenSpec, docs y context JSON.

## Risks

- Falsos positivos por formatos distintos de remote URL.
- Worktrees con metadata corrupta dificil de simular.
- Workspaces parciales donde repos oficiales faltantes deben ser warning y no error.
- Rutas Windows con casing o separadores mixtos.

Mitigacion:

- normalizacion de paths y origins;
- output con accion sugerida;
- pruebas con fixtures Windows-friendly;
- severidad warning para deuda historica.
