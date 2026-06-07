## Context

- Jira issue key: SCRUM-260
- Jira summary: IMPLEMENTACION-WORKSPACE-GUARD
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-260

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

Prompt 2A - Implementar opsxj:workspace:guard base Metadata Campo Valor Fuente Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md Documento base Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md Decision base Conservar multi-repo con guardrails de CLI, catalogo versionado y CI Fecha 2026-06-05 Tipo Gobernanza Arquitectonica Multi-Repo Prioridad Alta Impacto Workspace local, CLI opsxj, validacion arquitectonica Dependencia Prompt 1 - Crear catalogo multi-repo versionado Fase 2A - Guard base local/advisory/strict Prompt Actua como arquitecto senior y desarrollador de tooling PowerShell para `opsxj`.

Necesito crear un cambio OpenSpec para implementar la primera version segura del comando:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

El objetivo es evitar que la deuda tecnica multi-repo siga creciendo, sin introducir enforcement agresivo de CI todavia y sin modificar el comportamiento runtime de `orchestrate:new`, `orchestrate:publish` ni `orchestrate:archive`.

Este prompt implementa la fase:

```text
PROMPT 2A - workspace guard base
```

Las fases posteriores quedan separadas en prompts independientes:

```text
PROMPT 2B - ChangedOnly avanzado + merge-base + output JSON para CI
PROMPT 2C - Secret scanner enterprise + baseline avanzado
PROMPT 2D - CI/Codespaces enforcement obligatorio
```

---

# Contexto

- Se conserva arquitectura multi-repo.
- `DocuArchiCore` es el repo coordinador.
- La fuente de verdad oficial del workspace debe ser:

```text
openspec/context/repo-catalog.json
```

- `repo-catalog.json` debe haber sido creado por el Prompt 1.
- `DocuArchiCore.Web` existe fisicamente, pero no pertenece al build backend principal y solo debe materializarse cuando exista impacto UI explicito.
- El guard debe integrarse como script npm en `Tools/jira-open/package.json`.
- El comando debe ser seguro para ejecucion local, CI futura y Codespaces futuro.

---

# Precondicion obligatoria

Antes de implementar el guard, validar que existe:

```text
openspec/context/repo-catalog.json
```

Si no existe:

```text
FAIL
```

y detener el cambio.

No recrear ni inferir el catalogo dentro de este prompt.

El catalogo es responsabilidad del Prompt 1.

---

# Principio arquitectonico

El guard:

```text
NO define reglas de arquitectura del workspace.
```

El guard:

```text
CONSUME reglas desde repo-catalog.json.
```

Prohibido:

```text
duplicar matrices de repos hardcoded
duplicar relaciones permitidas entre proyectos
inferir repos requeridos desde nombres de carpetas
permitir reglas divergentes entre opsxj y repo-catalog.json
```

Permitido:

```text
validaciones genericas de integridad
validaciones genericas de XML/JSON
validaciones genericas anti path local absoluto
validaciones genericas anti referencia cruzada
```

---

# No objetivos

No implementar en esta fase:

```text
CI enforcement obligatorio
Codespaces enforcement obligatorio
secret scanner enterprise completo
ChangedOnly avanzado contra merge-base
integracion obligatoria con pull requests
reemplazo del catalogo hardcoded usado por orchestrate:new
cambios de comportamiento en orchestrate:new
cambios de comportamiento en orchestrate:publish
cambios de comportamiento en orchestrate:archive
bootstrap completo de repos
doctor completo de repos
```

---

# Comandos esperados

Implementar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json
```

`ChangedOnly` puede existir en esta fase solo como modo basico local:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Definicion obligatoria para 2A:

```text
ChangedOnly en 2A compara HEAD contra working tree local.
```

No implementar todavia merge-base ni PR-base en 2A.

---

# Modos

## advisory

Debe:

```text
reportar violaciones
mostrar deuda historica
mostrar baseline hits
no fallar por violaciones no criticas
devolver exit code 0 salvo error runtime irrecuperable
```

Errores runtime irrecuperables que si pueden fallar en advisory:

```text
repo-catalog.json inexistente
repo-catalog.json invalido
baseline invalido si existe
csproj corrupto que impide parseo
sln corrupta que impide parseo
```

## strict

Debe:

```text
fallar con exit code distinto de cero ante violaciones no aceptadas por baseline
fallar si el baseline esta vencido
fallar si el catalogo es invalido
fallar si una regla error no esta aceptada
```

---

# Catalogo obligatorio

Consumir:

```text
openspec/context/repo-catalog.json
```

Validar minimo:

```text
schemaVersion
workspace
repos
repo.name
repo.role
repo.relativePath
repo.requiredForBackendBuild
repo.optional
repo.materializeOnlyOnExplicitImpact
allowedProjectReferences
```

Validar regla critica:

```text
MiApp.Repository no debe tener permitido depender de MiApp.Services.
```

Validar regla critica:

```text
DocuArchiCore.Web debe tener:
requiredForBackendBuild = false
optional = true
materializeOnlyOnExplicitImpact = true
```

---

# Baseline formal obligatorio

Crear:

```text
openspec/context/workspace-guard-baseline.json
```

Formato base:

```json
{
  "schemaVersion": "1.0",
  "entries": []
}
```

Cada entrada debe tener:

```json
{
  "rule": "no-cross-repo-compile-include",
  "file": "../MiApp.Repository/MiApp.Repository.csproj",
  "reason": "Deuda historica aceptada temporalmente.",
  "owner": "architecture",
  "acceptedUntil": "2026-07-31",
  "severity": "error"
}
```

Campos obligatorios:

```text
rule
file
reason
owner
acceptedUntil
severity
```

Severidades soportadas:

```text
error
warning
info
```

Reglas baseline:

```text
owner no puede estar vacio
reason no puede estar vacio
acceptedUntil debe ser fecha ISO yyyy-MM-dd
acceptedUntil vencido debe fallar en strict
severity debe ser error, warning o info
rule debe coincidir con una regla emitida por el guard
file debe normalizarse a ruta relativa al workspace
```

---

# Reglas obligatorias de 2A

Implementar las siguientes reglas:

## 1. no-disallowed-project-reference

No permitir:

```xml
<ProjectReference>
```

fuera de la matriz:

```text
allowedProjectReferences
```

de `repo-catalog.json`.

## 2. no-cross-repo-compile-include

No permitir:

```xml
<Compile Include="..\OtroRepo\...">
```

salvo allowlist declarada en el catalogo.

## 3. no-cross-repo-none-include

No permitir:

```xml
<None Include="..\OtroRepo\...">
```

salvo allowlist declarada en el catalogo.

## 4. no-cross-repo-content-include

No permitir:

```xml
<Content Include="..\OtroRepo\...">
```

salvo allowlist declarada en el catalogo.

## 5. no-cross-repo-link

No permitir:

```xml
<Link>
```

que materialice archivos desde otro repo sin allowlist.

## 6. no-backend-reference-to-web

No permitir referencias desde backend activo hacia:

```text
DocuArchiCore.Web
```

## 7. no-missing-sln-project

No permitir:

```text
.sln -> proyecto inexistente
```

## 8. no-missing-required-repo

No permitir repos requeridos ausentes segun:

```text
requiredForBackendBuild = true
```

## 9. no-satellite-tools-jira-open-copy

No permitir nuevas copias de:

```text
Tools/jira-open
```

en repos satelite si `DocuArchiCore` es la fuente de verdad.

## 10. no-obvious-secret-marker

En 2A implementar solo deteccion basica de marcadores obvios.

Detectar en modo advisory:

```text
password
connectionString
ClientSecret
AccessToken
ApiKey
Bearer
PrivateKey
```

No bloquear todavia por secretos salvo coincidencias de alta confianza claramente versionadas.

El scanner enterprise queda para Prompt 2C.

---

# Runtime validation basica

Validar y reportar:

```text
repo-catalog inexistente
repo-catalog invalido
workspace-guard-baseline inexistente
workspace-guard-baseline invalido
schemaVersion invalida
repo desconocido
csproj corrupto
sln corrupta
owner vacio en baseline
acceptedUntil invalido
acceptedUntil vencido
severity invalida
allowedProjectReferences invalido
DocuArchiCore.Web mal declarado
MiApp.Repository -> MiApp.Services permitido por error
```

El baseline inexistente debe inicializarse con:

```json
{
  "schemaVersion": "1.0",
  "entries": []
}
```

solo si el OpenSpec de este cambio lo declara como entregable.

---

# Parsing tecnico

Para `.csproj`:

```text
usar parser XML de PowerShell
no depender exclusivamente de regex
conservar numero de linea si es razonablemente posible
normalizar rutas con Resolve-Path cuando el archivo exista
normalizar rutas relativas cuando el archivo no exista
```

Para `.sln`:

```text
leer entradas Project(...)
extraer rutas relativas de proyectos
validar existencia
no modificar la solucion
```

Para JSON:

```powershell
Get-Content <path> -Raw | ConvertFrom-Json
```

---

# Output humano

Formato minimo:

```text
FAIL workspace:guard

Rule:
no-cross-repo-compile-include

Severity:
error

File:
..\MiApp.Repository\MiApp.Repository.csproj

Line:
25

Problem:
MiApp.Repository compiles source from MiApp.Services.

Expected:
Move file to Repository, Services, or approved shared project.
```

---

# Output JSON

Soportar:

```powershell
-Output json
```

Formato minimo:

```json
{
  "status": "FAIL",
  "mode": "strict",
  "summary": {
    "violations": 1,
    "baselineHits": 0,
    "warnings": 0
  },
  "violations": [
    {
      "rule": "no-cross-repo-compile-include",
      "severity": "error",
      "file": "../MiApp.Repository/MiApp.Repository.csproj",
      "line": 25,
      "problem": "MiApp.Repository compiles source from MiApp.Services.",
      "expected": "Move file to Repository, Services, or approved shared project.",
      "baseline": false
    }
  ]
}
```

El output JSON no debe mezclar logs humanos con JSON.

---

# Entregables de codigo

Crear o actualizar:

```text
Tools/jira-open/workspace-guard.ps1
Tools/jira-open/package.json
openspec/context/workspace-guard-baseline.json
```

El script npm sugerido:

```json
{
  "scripts": {
    "opsxj:workspace:guard": "powershell -NoProfile -ExecutionPolicy Bypass -File ./workspace-guard.ps1"
  }
}
```

---

# Entregables OpenSpec

Crear cambio OpenSpec con:

```text
proposal.md
design.md
tasks.md
sync.md
```

Specs minimas:

```text
guard detects disallowed ProjectReference
guard detects cross repo Compile Include
guard detects cross repo None Include
guard detects cross repo Content Include
guard detects backend reference to DocuArchiCore.Web
guard detects missing required repo
guard validates baseline schema
guard fails expired acceptedUntil in strict
guard supports severity error warning info
guard emits valid JSON output
guard does not change orchestrate runtime behavior
```

---

# Documentacion tecnica obligatoria

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Workspace-Guard-Rules.md
```

Debe incluir:

```text
regla
severidad
descripcion
ejemplo
solucion
excepciones permitidas
baseline
modo advisory
modo strict
limitaciones de 2A
roadmap 2B/2C/2D
```

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar:

```text
workspace guard
repo-catalog como source of truth
baseline
severity
expiracion acceptedUntil
runtime validation basica
output JSON
limite: sin CI enforcement obligatorio en 2A
```

---

# Pruebas obligatorias

Crear pruebas focalizadas para:

```text
repo-catalog valido
repo-catalog inexistente
repo-catalog invalido
baseline valido
baseline invalido
acceptedUntil vencido
severity invalida
Compile Include cruzado
ProjectReference prohibido
Content Include cruzado
None Include cruzado
DocuArchiCore.Web referenciado desde backend
repo requerido faltante
sln con proyecto inexistente
output JSON valido
ChangedOnly local HEAD vs working tree
```

---

# Validaciones obligatorias

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json
```

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Ejecutar:

```powershell
openspec validate <CHANGE_ID> --strict
```

Si se toca solo tooling/documentacion y no codigo .NET, documentar si `dotnet build` no aplica.

---

# Criterios de aceptacion

El cambio solo se acepta si:

```text
repo-catalog.json existe y es obligatorio
workspace-guard-baseline.json existe y es valido
baseline soporta severity
baseline soporta expiracion acceptedUntil
strict falla por baseline vencido
advisory reporta sin bloquear deuda historica
strict falla deuda nueva no aceptada
output JSON es valido y limpio
runtime validation basica esta implementada
DocuArchiCore.Web queda bloqueado desde backend activo
MiApp.Repository -> MiApp.Services no queda permitido
orchestrate:new no cambia comportamiento
orchestrate:publish no cambia comportamiento
orchestrate:archive no cambia comportamiento
CI enforcement queda documentado como Prompt 2D, no activado en 2A
```

---

# Instruccion final

Implementar `opsxj:workspace:guard` como guard base de gobernanza multi-repo, consumiendo `repo-catalog.json` como fuente de verdad, con baseline formal, severity, expiracion, output JSON y runtime validation basica.

Mantener el cambio seguro: no activar enforcement obligatorio de CI, no reemplazar el flujo runtime de `opsxj` y no introducir automatizacion invasiva en esta fase.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-260-implementacion-workspace-guard.