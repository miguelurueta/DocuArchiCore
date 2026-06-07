## Context

- Jira issue key: SCRUM-259
- Jira summary: CREAR-CATALOGO-MULTIREPO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-259

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT 1 — CREAR CATÁLOGO MULTI-REPO VERSIONADO SIN REGRESIÓN DE CÓDIGO Metadata Campo Valor | Fuent | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.m | Documento bas | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.m | Decisión bas | Conservar multi-repo con guardrails de CLI, catálogo versionado y C | Fech | 2026-06-0 | Tip | Gobierno técnico multi-rep | Priorida | Alt | Impact | Plataforma, CLI opsxj, CI, Codespaces, bootstrap, doctor, guar | Riesg | Bajo si se limita a catálogo + validación; medio si modifica flujo runtime de opsx CONTEXTO Actúa como arquitecto senior y mantenedor de plataforma interna para el ecosistema DocuArchi. El proyecto conserva una arquitectura multi-repo. No se desea migrar a mono-repo en este momento. Actualmente existe deuda técnica porque el conocimiento del workspace backend está distribuido en varios lugares: scripts; documentación; lógica hardcoded en Tools/jira-open/opsxj.ps1 ; comandos manuales; conocimiento tribal del equipo; configuración implícita del workspace local; referencias entre proyectos en la solución. Esto genera riesgo de: clonar repos incompletos; traer repos innecesarios; materializar DocuArchiCore.Web cuando no corresponde; romper builds locales; incrementar acoplamientos entre repos; duplicar reglas en bootstrap, doctor, guard, CI y Codespaces; que cada desarrollador tenga un workspace distinto. El objetivo es introducir una fuente de verdad versionada para describir el workspace multi-repo backend. ESTADO ACTUAL CONOCIDO Repo coordinador: DocuArchiCore

Solución principal:

DocuArchiCore/DocuArchiCore.sln

Repos backend principales:

DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services

Repo UI existente pero no requerido para build backend principal:

DocuArchiCore.Web

Regla actual validada:

DocuArchiCore.Web existe físicamente,
pero está fuera del build backend principal
y solo debe materializarse cuando un ticket tenga impacto UI explícito.

La solución backend principal no debe requerir DocuArchiCore.Web.

———

# OBJETIVO

Crear:

openspec/context/repo-catalog.json

como catálogo multi-repo versionado y fuente de verdad del workspace backend.

Este catálogo debe poder ser consumido en el futuro por:

- opsxj;
- CI;
- Codespaces;
- bootstrap local;
- doctor;
- guardrails;
- documentación;
- validaciones de referencias entre proyectos.

———

# OBJETIVO TÉCNICO PRINCIPAL

El catálogo debe declarar de forma explícita:

- nombre canónico del repo;
- rol arquitectónico;
- ruta relativa esperada;
- URL remota esperada;
- proyecto .csproj si aplica;
- si es requerido para build backend;
- si es opcional;
- si debe materializarse solo cuando existe impacto explícito;
- ramas base permitidas;
- comandos de validación por repo;
- dependencias de proyecto permitidas;
- reglas de consumo futuro por CLI;
- reglas de no regresión.

———

# REGLA CRÍTICA DE NO REGRESIÓN

Este cambio NO debe modificar todavía el comportamiento runtime de:

Tools/jira-open/opsxj.ps1

Salvo para agregar validaciones pasivas o funciones auxiliares que no cambien el flujo actual.

Prohibido en este ticket:

❌ cambiar cómo opsxj detecta repos afectados
❌ cambiar cómo opsxj clona o materializa repos
❌ cambiar cómo opsxj crea ramas
❌ cambiar cómo opsxj publica PRs
❌ cambiar cómo opsxj ejecuta orchestrate:new
❌ cambiar bootstrap real
❌ cambiar CI productivo
❌ cambiar builds existentes
❌ cambiar referencias de proyectos
❌ mover proyectos
❌ renombrar repos
❌ modificar DocuArchiCore.sln salvo que sea estrictamente necesario para una prueba pasiva

Permitido en este ticket:

✔ crear repo-catalog.json
✔ agregar documentación OpenSpec
✔ agregar validación de JSON
✔ agregar prueba mínima de integridad del catálogo
✔ agregar script pasivo de validación
✔ documentar cómo opsxj lo consumirá en un ticket posterior
✔ mantener convivencia con el catálogo hardcoded actual

———

# PRINCIPIO DE COMPATIBILIDAD

El catálogo debe convivir con el estado actual.

Actualmente opsxj.ps1 puede tener un catálogo hardcoded o reglas internas para detectar repos afectados.

Este cambio NO debe reemplazar esa lógica todavía.

Debe dejar preparado el contrato para un ticket posterior donde:

opsxj hardcoded repo catalog
        ↓
opsxj reads openspec/context/repo-catalog.json

Pero en este ticket solo se crea la fuente versionada y sus validaciones mínimas.

———

# ARCHIVO A CREAR

Crear:

openspec/context/repo-catalog.json

———

# ESTRUCTURA RECOMENDADA DEL JSON

El archivo debe tener una estructura similar a:

{
  "schemaVersion": "1.0.0",
  "workspace": {
    "name": "DocuArchi Backend Workspace",
    "layout": "sibling-repositories",
    "coordinatorRepo": "DocuArchiCore",
    "solution": "DocuArchiCore.sln",
    "solutionRelativePath": "DocuArchiCore.sln",
    "defaultBaseBranch": "main"
  },
  "repos": [
    {
      "name": "DocuArchiCore",
      "canonicalName": "DocuArchiCore",
      "role": "coordinator-api-core",
      "relativePath": ".",
      "remoteUrl": "REPLACE_WITH_EXPECTED_REMOTE_URL",
      "projectFile": "DocuArchiCore.csproj",
      "requiredForBackendBuild": true,
      "optional": false,
      "materializeOnlyOnExplicitImpact": false,
      "allowedBaseBranches": ["main"],
      "validationCommands": [
        "dotnet build DocuArchiCore.csproj --no-restore"
      ],
      "allowedProjectReferences": [
        "DocuArchi.Api",
        "DocuArchiCore.Abstractions",
        "MiApp.DTOs",
        "MiApp.Models",
        "MiApp.Repository",
        "MiApp.Services"
      ]
    }
  ]
}

IMPORTANTE:

- No usar secretos.
- No incluir tokens.
- No incluir credenciales.
- No incluir rutas absolutas de máquina local.
- No incluir valores dependientes de un usuario específico.
- Si no se conoce una URL remota exacta, usar un valor explícito temporal como:

TODO_REMOTE_URL

y documentarlo como deuda controlada.

———

# REPOS A DECLARAR OBLIGATORIAMENTE

El catálogo debe declarar como mínimo:

DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
DocuArchiCore.Web

———

# REGLA ESPECÍFICA PARA DOCUARCHICORE.WEB

DocuArchiCore.Web debe quedar declarado así:

{
  "name": "DocuArchiCore.Web",
  "requiredForBackendBuild": false,
  "optional": true,
  "materializeOnlyOnExplicitImpact": true
}

Además, la documentación debe indicar:

DocuArchiCore.Web no forma parte del backend build principal.
Solo debe descargarse/materializarse cuando el ticket tenga impacto UI explícito.

———

# REGLA DE LAYOUT MULTI-REPO

El catálogo debe representar el layout actual de repos hermanos.

Ejemplo conceptual:

GestorDocumental/
  DocuArchiCore/
    DocuArchiCore/
      DocuArchiCore.sln
  DocuArchi.Api/
  DocuArchiCore.Abstractions/
  MiApp.DTOs/
  MiApp.Models/
  MiApp.Repository/
  MiApp.Services/
  DocuArchiCore.Web/

No cambiar este layout en este ticket.

———

# REGLA DE DEPENDENCIAS PERMITIDAS

El catálogo debe tener una sección explícita de:

allowedProjectReferences

Debe modelar las referencias permitidas entre repos/proyectos.

Ejemplo conceptual:

"allowedProjectReferences": [
  {
    "from": "DocuArchiCore",
    "to": [
      "DocuArchi.Api",
      "DocuArchiCore.Abstractions",
      "MiApp.DTOs",
      "MiApp.Models",
      "MiApp.Repository",
      "MiApp.Services"
    ]
  },
  {
    "from": "MiApp.Services",
    "to": [
      "MiApp.Repository",
      "MiApp.DTOs",
      "MiApp.Models",
      "DocuArchiCore.Abstractions"
    ]
  },
  {
    "from": "MiApp.Repository",
    "to": [
      "MiApp.DTOs",
      "MiApp.Models",
      "DocuArchiCore.Abstractions"
    ]
  }
]

Regla crítica:

MiApp.Repository no debe depender de MiApp.Services.

Debe quedar representado directa o indirectamente en el catálogo.

———

# COMPATIBILIDAD CON POWERSHELL

El JSON debe ser consumible desde PowerShell mediante:

Get-Content openspec/context/repo-catalog.json -Raw | ConvertFrom-Json

Validar que:

✔ ConvertFrom-Json funciona
✔ schemaVersion existe
✔ workspace existe
✔ repos existe
✔ cada repo tiene name
✔ cada repo tiene role
✔ cada repo tiene relativePath
✔ cada repo tiene requiredForBackendBuild
✔ cada repo tiene optional
✔ cada repo tiene materializeOnlyOnExplicitImpact

———

# VALIDACIÓN AUTOMÁTICA MÍNIMA

Agregar un script pasivo, por ejemplo:

Tools/jira-open/test-repo-catalog.ps1

o integrar una validación equivalente si ya existe un patrón local.

La validación debe comprobar:

✔ repo-catalog.json existe
✔ es JSON válido
✔ no contiene secretos obvios
✔ declara todos los repos backend requeridos
✔ declara DocuArchiCore.Web como opcional
✔ declara requiredForBackendBuild = false para DocuArchiCore.Web
✔ declara materializeOnlyOnExplicitImpact = true para DocuArchiCore.Web
✔ declara allowedProjectReferences
✔ MiApp.Repository no tiene permitido depender de MiApp.Services
✔ no existen rutas absolutas locales tipo D:\ o C:\
✔ no existen tokens, passwords, secrets, api keys ni connection strings

———

# SCRIPT NPM OPCIONAL

Si el repo usa Tools/jira-open/package.json como punto de entrada de validaciones, agregar un script:

{
  "scripts": {
    "opsxj:test-repo-catalog": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-repo-catalog.ps1"
  }
}

Solo agregarlo si encaja con los patrones existentes.

———

# VALIDACIONES OBLIGATORIAS

Ejecutar:

Get-Content openspec/context/repo-catalog.json -Raw | ConvertFrom-Json

Ejecutar el script de validación del catálogo:

npm.cmd --prefix Tools/jira-open run opsxj:test-repo-catalog

si se crea el script npm.

Ejecutar OpenSpec:

openspec validate <CHANGE_ID> --strict

Ejecutar build de no regresión si el cambio toca scripts o package.json:

dotnet build DocuArchiCore.sln --no-restore

Si no se toca código .NET, documentar explícitamente:

Build .NET no requerido porque el cambio solo agrega catálogo JSON, documentación y validación pasiva.

———

# OPENSPEC OBLIGATORIO

Crear un cambio OpenSpec para este trabajo.

Nombre sugerido:

scrum-xxx-catalogo-multirepo-versionado

Debe incluir:

proposal.md
design.md
tasks.md
sync.md

———

# proposal.md

Debe explicar:

Problema:
El conocimiento del workspace multi-repo está duplicado e implícito.

Impacto:
Los desarrolladores pueden clonar repos incompletos, traer repos innecesarios o romper builds locales.

Decisión:
Conservar multi-repo, pero crear un catálogo versionado como fuente de verdad.

No objetivo:
No migrar a mono-repo.
No modificar todavía el comportamiento runtime de opsxj.
No reemplazar todavía el catálogo hardcoded.
No implementar bootstrap completo.
No implementar guard completo.

———

# design.md

Debe definir:

✔ estructura JSON
✔ schemaVersion
✔ workspace metadata
✔ repos
✔ roles arquitectónicos
✔ requiredForBackendBuild
✔ optional
✔ materializeOnlyOnExplicitImpact
✔ allowedProjectReferences
✔ validaciones mínimas
✔ reglas anti-secretos
✔ compatibilidad con PowerShell
✔ convivencia temporal con lógica hardcoded de opsxj
✔ plan futuro de migración de opsxj al catálogo

Debe explicar por qué el cambio es compatible con el código actual:

El catálogo es pasivo.
No cambia referencias.
No cambia builds.
No cambia comandos actuales.
No cambia detección actual de repos.
No cambia materialización actual.

———

# tasks.md

Debe contener tareas detalladas:

1. Crear repo-catalog.json.
2. Declarar schemaVersion y workspace.
3. Declarar repos backend requeridos.
4. Declarar DocuArchiCore.Web como opcional.
5. Declarar allowedProjectReferences.
6. Agregar validación JSON.
7. Agregar validación anti-secretos.
8. Agregar validación de Web opcional.
9. Agregar validación de boundary MiApp.Repository -> MiApp.Services prohibido.
10. Documentar convivencia con opsxj actual.
11. Ejecutar validaciones.
12. Reportar resultados.

———

# sync.md

Debe indicar impacto por repo:

DocuArchiCore:
  status: changed
  reason: contiene OpenSpec, catálogo y validación pasiva

DocuArchi.Api:
  status: unchanged
  reason: solo será declarado en catálogo

DocuArchiCore.Abstractions:
  status: unchanged

MiApp.DTOs:
  status: unchanged

MiApp.Models:
  status: unchanged

MiApp.Repository:
  status: unchanged

MiApp.Services:
  status: unchanged

DocuArchiCore.Web:
  status: unchanged
  reason: declarado como opcional y no requerido para backend build

———

# SPECS OBLIGATORIAS

Agregar specs OpenSpec con escenarios:

## Repo Catalog Exists

WHEN se consulta openspec/context/repo-catalog.json
THEN el archivo existe
AND es JSON válido
AND tiene schemaVersion
AND tiene workspace
AND tiene repos

## Required Backend Repos Are Declared

WHEN se valida el catálogo
THEN declara DocuArchiCore
AND declara DocuArchi.Api
AND declara DocuArchiCore.Abstractions
AND declara MiApp.DTOs
AND declara MiApp.Models
AND declara MiApp.Repository
AND declara MiApp.Services

## Web Repo Is Optional

WHEN se valida DocuArchiCore.Web
THEN requiredForBackendBuild es false
AND optional es true
AND materializeOnlyOnExplicitImpact es true

## Allowed Project References Are Declared

WHEN se valida el catálogo
THEN existe allowedProjectReferences
AND MiApp.Repository no tiene MiApp.Services como dependencia permitida

## Catalog Has No Secrets

WHEN se inspecciona repo-catalog.json
THEN no contiene tokens
AND no contiene passwords
AND no contiene connection strings
AND no contiene rutas absolutas locales

## Catalog Is Passive

WHEN se introduce el catálogo
THEN no cambia el comportamiento runtime de opsxj
AND no cambia el build backend
AND no cambia las referencias entre proyectos
AND no obliga a materializar DocuArchiCore.Web

———

# CRITERIOS DE ACEPTACIÓN

El cambio se considera correcto solo si:

✔ existe openspec/context/repo-catalog.json
✔ el JSON es válido
✔ el catálogo declara todos los repos backend principales
✔ DocuArchiCore.Web queda opcional
✔ DocuArchiCore.Web no es requerido para backend build
✔ allowedProjectReferences existe
✔ MiApp.Repository no puede depender de MiApp.Services según catálogo
✔ no hay secretos
✔ no hay rutas absolutas locales
✔ PowerShell puede leer el JSON con ConvertFrom-Json
✔ se agrega validación pasiva
✔ OpenSpec valida en modo strict
✔ no se modifica comportamiento runtime de opsxj
✔ no se modifican referencias entre proyectos
✔ no se rompe build existente

———

# ENTREGABLES

Código/configuración:

✔ openspec/context/repo-catalog.json
✔ script de validación pasiva si aplica
✔ script npm si aplica

OpenSpec:

✔ proposal.md
✔ design.md
✔ tasks.md
✔ sync.md
✔ specs

Reporte final:

✔ archivos creados/modificados
✔ validaciones ejecutadas
✔ resultado de validación JSON
✔ resultado OpenSpec
✔ confirmación de que opsxj runtime no fue alterado
✔ confirmación de que DocuArchiCore.Web queda opcional
✔ riesgos remanentes
✔ próximos tickets recomendados

———

# RIESGOS A DOCUMENTAR

Documentar explícitamente:

Riesgo 1:
El catálogo aún no gobierna opsxj runtime.
Mitigación:
Convivencia temporal. Ticket posterior migrará opsxj a lectura del catálogo.

Riesgo 2:
Las URLs remotas pueden requerir ajuste si no están normalizadas.
Mitigación:
Usar TODO_REMOTE_URL o validar contra git remote en ticket posterior.

Riesgo 3:
El catálogo puede quedar desactualizado si no se conecta a CI.
Mitigación:
Ticket posterior debe hacer que CI ejecute opsxj:test-repo-catalog.

Riesgo 4:
Bootstrap todavía puede depender de reglas manuales.
Mitigación:
Ticket posterior para bootstrap desde catálogo.

Riesgo 5:
Los desarrolladores aún pueden clonar repos incompletos.
Mitigación:
Ticket posterior para comando doctor/bootstrap que compare workspace físico contra catálogo.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-259-crear-catalogo-multirepo.