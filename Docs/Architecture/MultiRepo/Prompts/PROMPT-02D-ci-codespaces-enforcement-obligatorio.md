# Prompt 2D - CI/Codespaces enforcement obligatorio

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |
| Tipo | CI/CD, Codespaces, Gobernanza Arquitectonica Multi-Repo |
| Prioridad | Alta |
| Impacto | Pull requests, CI, Codespaces, workspace guard |
| Dependencia | Prompt 2A obligatorio; Prompt 2B recomendado; Prompt 2C recomendado |
| Fase | 2D - Enforcement obligatorio |

## Prompt

````text
Actua como arquitecto senior de plataforma, especialista en GitHub Actions, Codespaces, PowerShell, CI/CD y gobierno multi-repo.

Necesito crear un cambio OpenSpec para activar enforcement obligatorio de:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

en CI y Codespaces.

---

# Objetivo

Hacer que las reglas de gobernanza multi-repo se ejecuten automaticamente en pull requests, CI y ambientes Codespaces, bloqueando deuda nueva y evitando regresiones arquitectonicas.

---

# Dependencias

Debe existir:

```text
openspec/context/repo-catalog.json
openspec/context/workspace-guard-baseline.json
Tools/jira-open/workspace-guard.ps1
opsxj:workspace:guard
```

Recomendado que ya exista:

```text
Prompt 2B - ChangedOnly avanzado + merge-base + output JSON para CI
Prompt 2C - Secret scanner enterprise + baseline avanzado
```

Si 2B no existe, este prompt debe implementar solo full scan en CI.

Si 2C no existe, este prompt no debe activar secret scanning enterprise como bloqueo obligatorio.

---

# No objetivos

No implementar:

```text
reestructuracion de repos
migracion a mono-repo
rotacion automatica de secretos
bootstrap completo
doctor completo
publicacion automatica de PRs
```

---

# Enforcement esperado

En pull requests:

```text
workspace guard debe correr en strict
debe bloquear deuda nueva
debe respetar baseline vigente
debe fallar baseline vencido
debe publicar output legible en logs
debe producir output JSON como artifact si aplica
```

En Codespaces:

```text
workspace guard debe estar disponible
debe ejecutarse como validacion manual documentada
opcionalmente puede ejecutarse en postCreateCommand en modo advisory
no debe romper creacion del Codespace por deuda historica aceptada
```

---

# GitHub Actions

Crear o actualizar workflow:

```text
.github/workflows/workspace-guard.yml
```

Comando recomendado si Prompt 2B existe:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly -BaseRef origin/main -Output json
```

Comando alternativo si Prompt 2B no existe:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json
```

El workflow debe:

```text
checkout con fetch-depth suficiente para merge-base
instalar dependencias minimas si aplica
ejecutar guard
fallar el job si guard falla
publicar resumen humano
guardar JSON como artifact si aplica
```

---

# Codespaces

Actualizar o crear documentacion/configuracion segun exista:

```text
.devcontainer/devcontainer.json
Docs/Architecture/DevWorkflow/Codespaces-MultiRepo-Strategy.md
```

Regla:

```text
No bloquear postCreateCommand por deuda historica aceptada.
```

Recomendado:

```text
postCreateCommand ejecuta advisory o imprime comando manual.
strict queda para PR/CI.
```

---

# Politica de baseline

CI debe fallar si:

```text
baseline invalido
baseline vencido
violacion error no aceptada
repo-catalog invalido
DocuArchiCore.Web queda requerido para backend por error
MiApp.Repository -> MiApp.Services queda permitido por error
```

CI no debe fallar si:

```text
violacion historica esta en baseline vigente
warning aceptado temporalmente
Codespaces advisory encuentra deuda historica
```

---

# Output para CI

Debe producir:

```text
status
mode
comparison
summary
violations
baselineHits
warnings
```

Si `-Output json` esta activo:

```text
stdout debe ser JSON limpio
logs humanos deben estar separados
```

---

# Pruebas obligatorias

Crear pruebas para:

```text
workflow ejecuta comando correcto
workflow usa fetch-depth suficiente
strict falla violacion nueva
strict respeta baseline vigente
strict falla baseline vencido
Codespaces no bloquea por advisory
output JSON queda disponible para artifact
CI no imprime secretos
fallo del guard propaga exit code
```

---

# Entregables OpenSpec

Crear:

```text
proposal.md
design.md
tasks.md
sync.md
```

Specs:

```text
CI runs workspace guard in strict mode
CI blocks new violations
CI respects valid baseline
CI fails expired baseline
Codespaces exposes workspace guard safely
CI stores JSON report
```

---

# Documentacion

Actualizar:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Workspace-Guard-Rules.md
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
Docs/Architecture/DevWorkflow/Codespaces-MultiRepo-Strategy.md
```

Documentar:

```text
cuando corre en CI
cuando corre en Codespaces
comandos manuales
como interpretar fallos
como agregar baseline temporal
politica de expiracion
responsables de baseline
```

---

# Validaciones

Ejecutar local:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json
```

Si Prompt 2B existe:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly -BaseRef origin/main -Output json
```

Ejecutar:

```powershell
openspec validate <CHANGE_ID> --strict
```

Validar workflow sintacticamente si existe herramienta local disponible.

---

# Criterios de aceptacion

```text
workflow workspace-guard.yml existe o queda actualizado
CI corre guard en strict
CI bloquea deuda nueva
CI respeta baseline vigente
CI falla baseline vencido
Codespaces queda documentado/configurado sin bloqueo agresivo
output JSON queda disponible para CI
no se imprimen secretos
DocuArchiCore.Web sigue opcional para backend
MiApp.Repository -> MiApp.Services sigue prohibido
```

---

# Instruccion final

Activar enforcement obligatorio de `opsxj:workspace:guard` en CI y preparar Codespaces de forma segura, bloqueando deuda nueva, respetando baseline vigente y evitando que deuda historica aceptada impida crear ambientes de desarrollo.
````
