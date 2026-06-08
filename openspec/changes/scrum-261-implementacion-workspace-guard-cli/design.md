## Context

- Jira issue key: SCRUM-261
- Jira summary: IMPLEMENTACION-WORKSPACE-GUARD-CLI
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-261

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

Prompt 3A - Integrar opsxj:workspace:guard como bloqueo CLI Metadata Campo Valor Fuente Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md Documento base Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md Decision base Conservar multi-repo con guardrails de CLI, catalogo versionado y CI Fecha 2026-06-05 Tipo Gobernanza Arquitectonica Multi-Repo Prioridad Alta Impacto opsxj:orchestrate:new , opsxj:orchestrate:publish , opsxj:orchestrate:archive Dependencia obligatoria Prompt 1 + Prompt 2A Dependencias futuras Prompt 2B, Prompt 2C, Prompt 2D Fase 3A - CLI gates Prompt Actua como arquitecto senior responsable del flujo Jira/OpenSpec/GitHub de DocuArchi, especialista en backend .NET, PowerShell, multi-repo governance y tooling de plataforma.

Necesito crear un cambio OpenSpec para integrar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

como gate oficial del CLI `opsxj`, evitando que el flujo oficial publique o archive cambios que introduzcan nueva deuda arquitectonica multi-repo.

Este prompt implementa la fase:

```text
PROMPT 3A - CLI gates
```

---

# Contexto

La estrategia oficial del ecosistema DocuArchi es:

```text
MULTI-REPO
```

La fuente de verdad oficial del workspace es:

```text
openspec/context/repo-catalog.json
```

El guard base existe desde Prompt 2A:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

El CLI oficial usa:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- <ISSUE-KEY> -NonInteractive
```

Este prompt debe proteger esos flujos sin activar todavia enforcement obligatorio de CI ni Codespaces.

---

# Dependencias obligatorias

Antes de implementar este prompt debe existir:

```text
openspec/context/repo-catalog.json
openspec/context/workspace-guard-baseline.json
Tools/jira-open/workspace-guard.ps1
Tools/jira-open/package.json con script opsxj:workspace:guard
```

Si falta cualquiera de estos elementos:

```text
FAIL
```

y detener la implementacion.

No implementar el guard base dentro de este prompt.

No recrear `repo-catalog.json`.

No recrear `workspace-guard-baseline.json` salvo ajustes menores requeridos por la integracion.

---

# No objetivos

No implementar en esta fase:

```text
CI enforcement obligatorio
Codespaces enforcement obligatorio
secret scanner enterprise
ChangedOnly avanzado con merge-base
output JSON enterprise para CI
bootstrap de repos
doctor de repos
reemplazo completo del catalogo hardcoded usado por todo opsxj
migracion a mono-repo
reestructuracion de repos
```

Estos quedan cubiertos por prompts independientes:

```text
Prompt 2B - ChangedOnly avanzado + merge-base + output JSON para CI
Prompt 2C - Secret scanner enterprise + baseline avanzado
Prompt 2D - CI/Codespaces enforcement obligatorio
Prompt 4  - workspace bootstrap y workspace doctor
```

---

# Objetivo

Agregar gates automaticos dentro del CLI `opsxj`:

```text
orchestrate:new     -> guard advisory, no bloqueante
orchestrate:publish -> guard strict, bloqueante
orchestrate:archive -> guard strict, bloqueante
```

Resultado esperado:

```text
2A detecta reglas.
3A bloquea desde CLI.
2D bloquea desde CI/GitHub en una fase posterior.
```

---

# Principio arquitectonico

`opsxj` no debe duplicar reglas de arquitectura.

El flujo debe ser:

```text
repo-catalog.json
        ↓
opsxj:workspace:guard
        ↓
opsxj:orchestrate:new / publish / archive
```

Prohibido:

```text
duplicar reglas de ProjectReference dentro de orchestrate:publish
duplicar reglas de Compile Include dentro de orchestrate:archive
duplicar listas de repos requeridos dentro del gate
implementar validaciones paralelas que contradigan repo-catalog.json
```

Permitido:

```text
invocar opsxj:workspace:guard
capturar exit code
capturar output humano o JSON
registrar resultado en logs OpenSpec/opsxj
bloquear publish/archive si el guard falla
```

---

# Modos de workspace

Definir oficialmente dentro de esta integracion:

## FULL

Todos los repos requeridos por `repo-catalog.json` estan presentes.

Permite:

```text
validacion completa
validacion ProjectReference
validacion .sln
validacion de repos requeridos
```

## PARTIAL

Solo algunos repos estan presentes.

Permite:

```text
validacion de repos existentes
warnings por repos requeridos faltantes
validacion de catalogo y baseline
```

Regla:

```text
orchestrate:new puede continuar en PARTIAL con advisory.
orchestrate:publish debe fallar en PARTIAL si los archivos cambiados requieren repos ausentes.
orchestrate:archive debe fallar en PARTIAL salvo cambio catalog-only/documentacion validado.
```

## CATALOG_ONLY

Solo se puede validar:

```text
repo-catalog.json
workspace-guard-baseline.json
OpenSpec/documentacion
```

Regla:

```text
orchestrate:new puede continuar con warning.
orchestrate:publish solo puede continuar si el cambio es documentacion/catalogo y no toca codigo, csproj, sln, Tools/jira-open ni scripts ejecutables.
orchestrate:archive solo puede continuar para cambios documentales/catalog-only ya validados.
```

---

# Comportamiento si falta repo-catalog.json

Como este prompt depende de Prompt 1:

```text
orchestrate:new     -> warning y continuar solo si el comando esta en fase exploratory; en flujo normal registrar error de precondicion
orchestrate:publish -> FAIL
orchestrate:archive -> FAIL
```

El mensaje debe indicar:

```text
repo-catalog.json is required. Run Prompt 1 before enabling CLI gates.
```

---

# Integracion en orchestrate:new

Comportamiento:

1. Resolver issue y change como lo hace actualmente.
2. Cargar o validar existencia de `repo-catalog.json`.
3. Detectar modo workspace:

```text
FULL
PARTIAL
CATALOG_ONLY
```

4. Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

5. Registrar resultado en logs `opsxj` y, si aplica, en artefactos OpenSpec del cambio.
6. Continuar aunque existan findings advisory no criticos.

No debe bloquear por:

```text
deuda historica aceptada
warnings de workspace parcial
hallazgos advisory sin severidad error
```

Si el guard falla por error runtime irrecuperable:

```text
registrar warning claro
continuar solo si no se esta publicando ni archivando
```

---

# Integracion en orchestrate:publish

Comportamiento:

1. Resolver issue y change.
2. Validar que `opsxj:workspace:guard` existe.
3. Detectar archivos cambiados del cambio actual.
4. Ejecutar guard en strict.

Comando base:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Si Prompt 2B ya existe y el guard soporta `-BaseRef`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly -BaseRef origin/main
```

Si Prompt 2B no existe:

```text
usar ChangedOnly basico de Prompt 2A: HEAD vs working tree local.
```

Si el guard falla:

```text
NO publicar PR
NO hacer push
NO abrir PR
devolver exit code distinto de cero
mostrar Rule, Severity, File, Problem, Expected
registrar resultado en logs opsxj
```

Debe permitir:

```text
deuda historica aceptada en baseline vigente
cambios documentales que no violan reglas
warnings no bloqueantes
```

Debe bloquear:

```text
violacion error no baselined
baseline vencido
repo-catalog invalido
workspace-guard-baseline invalido
DocuArchiCore.Web requerido por error para backend
MiApp.Repository -> MiApp.Services permitido por error
```

---

# Integracion en orchestrate:archive

Comportamiento:

1. Resolver issue y change.
2. Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict
```

3. Si falla:

```text
NO archivar OpenSpec
NO cerrar Jira
NO ejecutar cleanup final
devolver exit code distinto de cero
mostrar Rule, Severity, File, Problem, Expected
registrar resultado en logs opsxj
```

4. Si pasa:

```text
continuar con el flujo existente de archive
```

Advertencia obligatoria:

```text
No asumir que branch ancestry prueba que un cambio fue mergeado.
El flujo de archive debe seguir soportando squash merge.
El guard valida deuda arquitectonica, no reemplaza la validacion de merge multi-repo.
```

---

# Baseline obligatorio en strict

Todos los gates strict deben respetar:

```text
openspec/context/workspace-guard-baseline.json
```

Strict debe diferenciar:

```text
deuda historica aceptada
deuda nueva no aceptada
baseline vencido
baseline invalido
```

Regla:

```text
deuda historica != deuda nueva
```

---

# Observabilidad basica

Crear estructura o registro equivalente:

```text
GuardExecutionContext
```

Campos minimos:

```text
guardRunId
guardMode
workspaceMode
repoCatalogVersion
baselineVersion
guardDurationMs
filesEvaluated
baselineMatches
newViolations
warnings
errors
exitCode
```

No convertir esto en framework pesado.

Puede ser:

```text
hashtable PowerShell
JSON log
linea estructurada en log opsxj
```

---

# Logging

Information:

```text
guard iniciado
catalogo cargado
baseline cargada
workspace mode detectado
guard completado
```

Warning:

```text
repos faltantes en advisory
workspace partial
workspace catalog-only
findings advisory
```

Error:

```text
catalogo invalido
baseline invalida
baseline vencida
deuda nueva
fallo parser
guard exit code != 0 en strict
```

---

# Salida humana esperada

Cuando bloquea:

```text
FAIL workspace:guard

Rule:
no-cross-repo-compile-include

Severity:
error

File:
..\MiApp.Repository\MiApp.Repository.csproj

Problem:
MiApp.Repository compiles source from MiApp.Services.

Expected:
Move file to Repository, Services or approved shared project.
```

---

# Output JSON

Si Prompt 2A ya soporta:

```powershell
-Output json
```

la integracion puede usarlo internamente para parsear resultados.

Formato esperado:

```json
{
  "status": "FAIL",
  "mode": "strict",
  "summary": {
    "violations": 1,
    "baselineHits": 0,
    "warnings": 0
  },
  "violations": []
}
```

Regla:

```text
Si el JSON no es parseable, fallback a output humano y exit code.
No bloquear la implementacion solo porque el contrato JSON aun sea minimo.
```

---

# Pruebas obligatorias

Crear pruebas para:

```text
orchestrate:new ejecuta guard advisory y continua
orchestrate:publish ejecuta guard strict ChangedOnly
orchestrate:publish no publica PR si guard falla
orchestrate:publish permite baseline vigente
orchestrate:publish falla baseline vencido
orchestrate:archive ejecuta guard strict
orchestrate:archive no archiva si guard falla
workspace FULL permite validacion completa
workspace PARTIAL advierte en new
workspace PARTIAL bloquea publish si faltan repos requeridos para archivos cambiados
workspace CATALOG_ONLY permite documentacion/catalogo
workspace CATALOG_ONLY bloquea cambios de codigo
repo-catalog inexistente bloquea publish/archive
repo-catalog invalido bloquea publish/archive
errores del guard quedan en log del issue
squash merge no rompe archive por una validacion de ancestry nueva
```

---

# Pruebas E2E de tooling

Escenarios minimos:

## E2E-001

```text
workspace completo
guard limpio
publish OK
```

## E2E-002

```text
deuda nueva
publish FAIL
```

## E2E-003

```text
deuda historica en baseline vigente
publish OK
```

## E2E-004

```text
deuda nueva
archive FAIL
```

## E2E-005

```text
solo documentacion
publish OK
```

## E2E-006

```text
workspace parcial
new advisory warning
```

---

# Documentacion tecnica obligatoria

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Workspace-Guard-CLI-Gates.md
```

Debe incluir:

```text
orchestrate:new
orchestrate:publish
orchestrate:archive
baseline
workspace modes
changedOnly basico
relacion con Prompt 2B
relacion con Prompt 2D
salida humana
salida JSON
troubleshooting
```

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar:

```text
CLI enforcement pipeline
workspace modes
baseline strategy
publish gate
archive gate
CI queda en Prompt 2D
Codespaces queda en Prompt 2D
```

---

# OpenSpec obligatorio

Crear:

```text
proposal.md
design.md
tasks.md
sync.md
```

## proposal.md

Justificar:

```text
guard como gate CLI
reduccion de deuda nueva
gobernanza multi-repo
compatibilidad con baseline
no activacion de CI todavia
```

## design.md

Definir:

```text
puntos de integracion en opsxj
modos workspace
baseline
strict vs advisory
observabilidad basica
ChangedOnly basico
relacion con Prompt 2B/2C/2D
```

## tasks.md

Debe incluir:

```text
1. validar precondiciones Prompt 1 y Prompt 2A
2. agregar helper para invocar opsxj:workspace:guard
3. detectar workspace mode
4. integrar advisory en orchestrate:new
5. integrar strict ChangedOnly en orchestrate:publish
6. integrar strict en orchestrate:archive
7. registrar GuardExecutionContext
8. agregar pruebas
9. actualizar documentacion
10. validar OpenSpec
```

## sync.md

Impacto:

```text
DocuArchiCore: changed
Tools/jira-open: changed
CI: unchanged
Codespaces: unchanged
Repos satelite: unchanged
```

---

# Build / validacion

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Validar flujo publish con escenario controlado:

```text
publish OK cuando guard pasa
publish FAIL cuando guard falla
```

Validar flujo archive con escenario controlado:

```text
archive OK cuando guard pasa
archive FAIL cuando guard falla
```

Ejecutar:

```powershell
openspec validate <CHANGE_ID> --strict
```

Si no se toca codigo .NET:

```text
documentar que dotnet build no aplica
```

---

# Criterios de aceptacion

El cambio solo se acepta si:

```text
orchestrate:new ejecuta guard advisory sin bloquear trabajo normal
orchestrate:publish bloquea deuda nueva
orchestrate:publish respeta baseline vigente
orchestrate:publish no publica PR si guard strict falla
orchestrate:archive usa guard strict
orchestrate:archive no archiva si guard strict falla
repo-catalog es obligatorio para publish/archive
workspace modes FULL/PARTIAL/CATALOG_ONLY estan soportados
ChangedOnly basico esta definido y usado
errores del guard se muestran con regla/archivo/problema/solucion
no se duplican reglas fuera de workspace-guard
no se activa CI enforcement obligatorio
no se modifica Codespaces
no se implementa secret scanner enterprise
no se rompe squash merge en archive
```

---

# Instruccion final

Integrar `opsxj:workspace:guard` como gate oficial del CLI `opsxj`, bloqueando `orchestrate:publish` y `orchestrate:archive` cuando exista deuda arquitectonica nueva no aceptada por baseline, y ejecutando `orchestrate:new` en modo advisory.

Mantener esta fase limitada a CLI gates. No activar CI/Codespaces enforcement obligatorio, no implementar secret scanner enterprise y no depender de ChangedOnly merge-base salvo que Prompt 2B ya exista.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-261-implementacion-workspace-guard-cli.