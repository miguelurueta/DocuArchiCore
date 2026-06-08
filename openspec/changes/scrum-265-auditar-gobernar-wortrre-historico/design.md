## Context

- Jira issue key: SCRUM-265
- Jira summary: AUDITAR-GOBERNAR-WORTRRE-HISTORICO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-265

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT 8 - AUDITAR Y GOBERNAR CLONES/WORKTREES HISTORICOS SCRUM-XXX - Workspace Hygiene Governance Enterprise Acotado - Non-Destructive Workspace Hygiene + Clone Governance + Worktree Governance Metadata Campo Valor Fuente Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md Documento base Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md Decision base Conservar multi-repo con guardrails de CLI, catalogo versionado y CI Fecha 2026-06-05 Tipo Workspace Governance Prioridad Alta Dependencia Prompt 1/SCRUM-259 ( repo-catalog.json ), Prompt 4 ( workspace:bootstrap / workspace:doctor ) opcional/condicional Impacto Workspace completo, tooling local, diagnostico, onboarding Prompt Actua como Arquitecto Senior de Flujo Git Multi-Repo.

Especialidades:

- Multi-Repo Governance
- Git Worktrees
- Workspace Hygiene
- PowerShell Tooling
- Runtime Validation
- Developer Experience
- Repository Lifecycle Management
- Codespaces
- Diagnostico no destructivo

Necesito crear un cambio OpenSpec para auditar y gobernar clones/worktrees historicos del workspace, sin eliminar, mover ni modificar carpetas automaticamente.

---

# CONTEXTO

Actualmente pueden existir carpetas historicas o ambiguas como:

```text
DocuArchi.Api.scrum110
DocuArchi.Api.scrum111
DocuArchi.Api.scrum126-clean
MiApp.Services.scrum87
.tmp/opsxj
```

Problemas:

- confusion para Visual Studio;
- busquedas `rg`/`findstr` contaminadas;
- scripts que recorren carpetas no oficiales;
- bootstrap puede clonar o diagnosticar mal;
- doctor puede reportar falsos positivos;
- onboarding local se vuelve ambiguo;
- Codespaces puede montar layout inconsistente.

---

# OBJETIVO

Implementar gobernanza no destructiva de:

- clones;
- worktrees;
- carpetas temporales;
- repos duplicados;
- repos ambiguos;
- repos fuera del layout oficial.

Resultado esperado:

- detectar;
- clasificar;
- reportar;
- recomendar accion manual;
- generar reporte auditable;
- no eliminar automaticamente nada.

---

# PRINCIPIO ARQUITECTONICO

La fuente de verdad de repos oficiales debe seguir siendo:

```text
openspec/context/repo-catalog.json
```

La politica de layout permitida puede vivir en:

```text
openspec/context/workspace-layout-policy.json
```

Regla:

- `repo-catalog.json` define repos oficiales, rutas relativas, remotos y roles.
- `workspace-layout-policy.json` define patrones de carpetas auxiliares permitidas, ubicaciones temporales y worktrees gestionados.

PROHIBIDO:

- duplicar la lista de repos oficiales en `workspace-layout-policy.json`;
- tratar `workspace-layout-policy.json` como reemplazo de `repo-catalog.json`;
- borrar carpetas;
- mover carpetas;
- ejecutar `git clean`;
- ejecutar `git reset`;
- ejecutar `git worktree prune`;
- ejecutar `Remove-Item`;
- modificar remotos;
- hacer checkout/switch automatico.

---

# COMPATIBILIDAD CON PROMPTS PREVIOS Y FUTUROS

Debe respetar:

- Prompt 1/SCRUM-259: `repo-catalog.json`.
- Prompt 4: bootstrap/doctor, si ya existe.
- Prompt 7: secrets/config governance, sin limpiar archivos sensibles.
- Prompt 9: reconstruccion completa desde Git, no implementarla aqui.

Este prompt NO debe implementar:

- bootstrap completo;
- doctor completo;
- cleanup destructivo;
- CI enforcement;
- sincronizacion de repos;
- eliminacion de worktrees;
- migracion de carpetas.

Integracion condicional:

- Si `opsxj:workspace:doctor` existe, puede invocar hygiene con `-CheckAmbiguousClones`.
- Si `opsxj:workspace:bootstrap` existe, puede consultar policy antes de clonar.
- Si no existen, implementar comando standalone y dejar contrato documentado para integracion futura.

---

# COMANDO OFICIAL

Crear comando standalone:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
```

Opciones:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -CheckOnlineRemotes
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore
```

Integracion opcional si doctor existe:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -CheckAmbiguousClones
```

---

# WORKSPACE LAYOUT POLICY

Crear:

```text
openspec/context/workspace-layout-policy.json
```

Formato minimo:

```json
{
  "schemaVersion": "1.0",
  "policyVersion": "2026.06.XX",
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

Reglas:

- los repos oficiales se obtienen de `repo-catalog.json`;
- la policy solo define auxiliares y patrones;
- no debe contener URLs remotas ni secretos;
- no debe contener rutas absolutas locales.

---

# REGLAS OFICIALES

Permitido:

- repos activos declarados en `repo-catalog.json`;
- carpetas auxiliares declaradas en `workspace-layout-policy.json`;
- worktrees gestionados bajo raices permitidas;
- reportes bajo `Tools/jira-open/.opsxj/reports/`.

Detectar:

- `*.scrum*`;
- `*.clean*`;
- `*.local*`;
- repos duplicados;
- mismo origin en multiples carpetas;
- repos fuera del workspace;
- worktrees huerfanos;
- clones ambiguos;
- repos no declarados;
- carpetas que parecen repo Git pero no estan en catalogo ni policy.

---

# CLASIFICACION DE HALLAZGOS

Crear tipos:

## ambiguous-clone

Carpeta con nombre historico o ambiguo que parece clone de un repo oficial.

## duplicate-origin

Dos o mas carpetas Git apuntan al mismo `origin`.

## orphan-worktree

Worktree listado por Git cuyo repo principal no existe o no puede resolverse.

## invalid-location

Repo ubicado fuera de rutas permitidas por catalogo/policy.

## unknown-repository

Repo Git que no corresponde a ningun repo declarado en catalogo.

## unmanaged-worktree

Worktree valido pero fuera de raices gestionadas.

## policy-violation

Carpeta auxiliar o patron no permitido por `workspace-layout-policy.json`.

---

# SEVERIDADES

Soportar:

```text
error
warning
info
```

Regla de severidad:

- `warning` por defecto para clones ambiguos, duplicados y deuda historica;
- `error` solo para catalogo invalido, policy invalida, workspace root invalido o fallos que impiden analizar;
- `info` para hallazgos permitidos o worktrees gestionados.

No bloquear por deuda historica salvo que se configure explicitamente en el futuro.

---

# RUNTIME VALIDATION OBLIGATORIA

Validar:

- workspace root invalido;
- catalogo inexistente;
- catalogo invalido;
- policy inexistente;
- policy invalida;
- git inexistente;
- repo corrupto;
- worktree roto;
- carpeta sin `.git` que parece repo;
- remote invalido;
- origin duplicado;
- repoName duplicado;
- repo declarado ausente;
- repo no declarado;
- path que escapa del workspace.

Resultado:

- warning o error controlado;
- no eliminar;
- no modificar;
- mensaje accionable.

---

# DETECCION DE ORIGIN DUPLICADO

Para cada carpeta Git detectada:

```powershell
git remote get-url origin
```

Normalizar:

- trailing slash;
- sufijo `.git`;
- casing donde aplique;
- formatos HTTPS/SSH si es razonable documentarlo.

Regla:

Si dos carpetas apuntan al mismo origin y una no esta declarada como ruta oficial:

```text
duplicate-origin / ambiguous-clone
```

---

# RED Y REMOTOS

Por defecto:

- no validar red;
- no hacer fetch;
- no contactar remotos;
- solo inspeccionar configuracion local.

Opcional:

```powershell
-CheckOnlineRemotes
```

Con ese flag se puede validar accesibilidad remota.

Si falla red:

- warning;
- no bloquear salvo que el usuario haya pedido chequeo estricto futuro;
- no modificar remotos.

---

# REGLA DE NO DESTRUCCION

PROHIBIDO:

- delete automatico;
- `git clean`;
- `git reset`;
- `git checkout`;
- `git switch`;
- `git worktree prune`;
- `rm`;
- `Remove-Item`;
- mover carpetas;
- renombrar carpetas;
- comprimir carpetas;
- tocar cambios no commiteados.

El sistema:

- detecta;
- reporta;
- recomienda.

Nunca destruye.

---

# INTEGRACION CON BOOTSTRAP

Si `workspace:bootstrap` existe:

- debe consultar `workspace-layout-policy.json` antes de clonar;
- si detecta una carpeta ambigua como `DocuArchi.Api.scrum127`, debe reportar warning;
- no debe clonar encima;
- debe continuar controladamente o pedir accion manual segun riesgo.

Si bootstrap no existe:

- dejar contrato documentado;
- no bloquear este prompt.

---

# INTEGRACION CON DOCTOR

Si `workspace:doctor` existe:

- integrar opcion `-CheckAmbiguousClones`;
- doctor debe invocar `workspace:hygiene`;
- mostrar resumen de warnings;
- no bloquear por hallazgos warning.

Si doctor no existe:

- implementar solo `opsxj:workspace:hygiene`;
- documentar integracion futura.

---

# OUTPUT HUMANO

Ejemplo:

```text
WARNING workspace:hygiene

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

---

# OUTPUT JSON

Soportar:

```powershell
-Output json
```

Formato minimo:

```json
{
  "status": "WARN",
  "workspaceMode": "full",
  "reposDetected": [],
  "reposCatalogued": [],
  "ambiguousClones": [],
  "duplicateOrigins": [],
  "orphanWorktrees": [],
  "warnings": [],
  "errors": []
}
```

---

# REPORTE OBLIGATORIO

Generar:

```text
Tools/jira-open/.opsxj/reports/workspace-hygiene-report.json
```

Contenido:

- repos validos;
- repos ambiguos;
- duplicate origins;
- worktrees validos;
- worktrees huerfanos;
- repos desconocidos;
- acciones sugeridas;
- timestamp;
- runId.

No generar reportes en la raiz.

---

# OBSERVABILIDAD OBLIGATORIA

Campos minimos:

- runId;
- workspaceMode;
- policyVersion;
- catalogVersion;
- reposDetected;
- reposCatalogued;
- ambiguousClones;
- duplicateOrigins;
- orphanWorktrees;
- durationMs;
- warnings;
- errors.

Logs:

Information:

- catalogo cargado;
- policy cargada;
- analisis completado;
- reporte generado.

Warning:

- clones ambiguos;
- repos duplicados;
- worktrees huerfanos;
- repos desconocidos.

Error:

- catalogo invalido;
- policy invalida;
- workspace root invalido;
- git no disponible.

---

# PRUEBAS OBLIGATORIAS

Crear pruebas PowerShell:

```text
Tools/jira-open/test-workspace-hygiene.ps1
```

Agregar script npm:

```json
"opsxj:test-workspace-hygiene": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-workspace-hygiene.ps1"
```

Casos:

- repo valido;
- repo duplicado;
- origin duplicado;
- repo desconocido;
- clone ambiguo por patron;
- worktree valido;
- worktree huerfano;
- catalogo invalido;
- catalogo inexistente;
- policy invalida;
- policy inexistente;
- output json;
- reporte generado;
- no se ejecutan comandos destructivos;
- no se requiere red por defecto.

Las pruebas deben usar:

- carpetas temporales;
- repos Git locales;
- remotos locales o bare repos;
- fixtures controlados.

No usar GitHub real en pruebas.

---

# PRUEBAS E2E DE TOOLING

## E2E-001

Workspace limpio.

Resultado:

```text
PASS
```

## E2E-002

Clone ambiguo.

Resultado:

```text
WARNING
```

## E2E-003

Origin duplicado.

Resultado:

```text
WARNING
```

## E2E-004

Worktree huerfano.

Resultado:

```text
WARNING
```

## E2E-005

Repo fuera catalogo.

Resultado:

```text
WARNING
```

## E2E-006

Catalogo invalido.

Resultado:

```text
FAIL
```

## E2E-007

Policy invalida.

Resultado:

```text
FAIL
```

---

# OPENSPEC OBLIGATORIO

Crear:

```text
proposal.md
design.md
tasks.md
sync.md
```

## proposal.md

Justificar:

- higiene workspace;
- onboarding;
- troubleshooting;
- gobernanza no destructiva;
- reduccion de ambiguedad multi-repo.

## design.md

Definir:

- layout policy;
- clasificacion;
- deteccion;
- reportes;
- integracion condicional con bootstrap;
- integracion condicional con doctor;
- no destruccion;
- offline by default.

## tasks.md

Debe incluir:

1. layout policy;
2. parser catalogo;
3. parser policy;
4. deteccion clones;
5. deteccion worktrees;
6. reportes;
7. output JSON;
8. tests;
9. documentacion.

## sync.md

Impacto esperado:

| Repo | Impacto esperado |
| --- | --- |
| DocuArchiCore | implementation_required |
| Tools/jira-open | implementation_required |
| bootstrap | conditional_integration |
| doctor | conditional_integration |
| CI | no_code_change |
| Codespaces | documentation_only |

No modificar repos satelite.

---

# SPECS OBLIGATORIAS

Agregar escenarios:

- `workspace:hygiene` detecta clon ambiguo;
- `workspace:hygiene` no elimina carpetas;
- `workspace:hygiene` distingue repo activo vs worktree gestionado;
- salida indica ruta y accion sugerida;
- salida JSON es estable;
- reporte se genera en `Tools/jira-open/.opsxj/reports/`;
- catalogo invalido falla;
- policy invalida falla;
- no se requiere red por defecto;
- doctor integra hygiene solo si existe.

---

# DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Workspace-Hygiene.md
```

Debe incluir:

- clones validos;
- worktrees validos;
- layout permitido;
- `workspace-layout-policy.json`;
- troubleshooting;
- limpieza segura manual;
- ejemplos;
- reportes;
- no destruccion;
- integracion condicional con bootstrap/doctor.

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar:

- workspace hygiene;
- layout policy;
- clones ambiguos;
- worktrees;
- estrategia no destructiva.

---

# BUILD / VALIDACION

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-hygiene
```

```powershell
openspec.cmd validate <change-name> --strict
```

Build .NET completo no aplica si solo se toca tooling/documentacion/contexto OpenSpec.

---

# ENTREGABLES

Codigo:

- `workspace-hygiene.ps1`;
- script npm `opsxj:workspace:hygiene`;
- `workspace-layout-policy.json`;
- reportes;
- observabilidad;
- pruebas.

OpenSpec:

- proposal;
- design;
- tasks;
- sync;
- specs.

Documentacion:

- hygiene;
- troubleshooting;
- layout policy;
- limpieza manual segura.

Reporte:

- hallazgos;
- riesgos;
- recomendaciones;
- pruebas ejecutadas.

---

# CRITERIOS DE ACEPTACION

- No elimina carpetas.
- No mueve carpetas.
- No modifica remotos.
- No ejecuta comandos destructivos.
- Detecta clones ambiguos.
- Detecta worktrees huerfanos.
- Detecta repos duplicados.
- Usa `repo-catalog.json` como fuente de verdad de repos.
- Usa `workspace-layout-policy.json` solo para layout auxiliar.
- Genera reportes.
- Soporta output JSON.
- No requiere red por defecto.
- Integra bootstrap de forma condicional si existe.
- Integra doctor de forma condicional si existe.
- Documentacion actualizada.
- OpenSpec completo y valido.

---

# INSTRUCCION FINAL

Implementar gobernanza no destructiva de higiene del workspace para detectar clones ambiguos, worktrees historicos y repositorios fuera de la politica oficial, utilizando `repo-catalog.json` para repos oficiales y `workspace-layout-policy.json` para layout auxiliar, sin realizar eliminaciones automaticas, sin depender de red por defecto y generando reportes auditables para local, Codespaces y diagnostico futuro.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-265-auditar-gobernar-wortrre-historico.