# Prompt 2B - ChangedOnly avanzado + merge-base + output JSON para CI

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |
| Tipo | Gobernanza Arquitectonica Multi-Repo |
| Prioridad | Alta |
| Impacto | CI, PR validation, workspace guard |
| Dependencia | Prompt 2A - Implementar opsxj:workspace:guard base |
| Fase | 2B - ChangedOnly avanzado |

## Prompt

````text
Actua como arquitecto senior de plataforma y desarrollador PowerShell experto en Git, CI y validaciones incrementales.

Necesito crear un cambio OpenSpec para extender:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

con soporte avanzado de:

```text
ChangedOnly
merge-base
output JSON estable para CI
```

Este prompt depende de que ya exista la fase 2A:

```text
opsxj:workspace:guard base
```

---

# Objetivo

Hacer que `opsxj:workspace:guard -- -ChangedOnly` pueda ejecutarse de forma confiable en:

```text
workspace local
pull request
CI
Codespaces futuro
```

sin analizar todo el workspace cuando solo se requiere validar archivos afectados por el cambio.

---

# No objetivos

No implementar en esta fase:

```text
secret scanner enterprise
CI enforcement obligatorio
Codespaces enforcement obligatorio
bootstrap de repos
doctor de repos
modificacion de orchestrate:new
modificacion de orchestrate:publish
```

---

# Comandos esperados

Local:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

CI con base explicita:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly -BaseRef origin/main -Output json
```

CI con SHAs explicitos:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly -BaseSha <base> -HeadSha <head> -Output json
```

---

# Definiciones obligatorias

## ChangedOnly local

Si no se entrega `BaseRef`, `BaseSha` ni `HeadSha`:

```text
comparar HEAD contra working tree local
```

Debe incluir:

```text
modified
added
deleted
renamed
untracked relevantes
```

## ChangedOnly CI con BaseRef

Si se entrega:

```text
-BaseRef origin/main
```

usar:

```powershell
git merge-base HEAD origin/main
```

y comparar:

```text
merge-base..HEAD
```

## ChangedOnly CI con BaseSha/HeadSha

Si se entregan ambos:

```text
-BaseSha
-HeadSha
```

comparar:

```text
BaseSha..HeadSha
```

## Precedencia

Orden obligatorio:

```text
1. BaseSha + HeadSha
2. BaseRef
3. HEAD vs working tree local
```

---

# Reglas de expansion

Aunque ChangedOnly analice archivos cambiados, debe expandir contexto cuando sea necesario:

```text
si cambia repo-catalog.json -> validar catalogo completo
si cambia workspace-guard-baseline.json -> validar baseline completo
si cambia una .sln -> validar proyectos referenciados por esa .sln
si cambia un .csproj -> validar ProjectReference e Include de ese .csproj
si cambia package.json de Tools/jira-open -> validar script opsxj:workspace:guard
si cambia workspace-guard.ps1 -> ejecutar suite focalizada del guard
```

---

# Output JSON estable para CI

El output JSON debe ser estable y parseable por tooling.

Formato minimo:

```json
{
  "schemaVersion": "1.0",
  "status": "PASS",
  "mode": "strict",
  "changedOnly": true,
  "comparison": {
    "strategy": "merge-base",
    "baseRef": "origin/main",
    "baseSha": "",
    "headSha": ""
  },
  "summary": {
    "filesChanged": 0,
    "filesAnalyzed": 0,
    "violations": 0,
    "baselineHits": 0,
    "warnings": 0
  },
  "violations": []
}
```

Reglas:

```text
stdout debe contener solo JSON cuando -Output json esta activo
logs humanos deben ir a stderr o omitirse
exit code debe corresponder a status
JSON no debe incluir secretos
rutas deben ser relativas al workspace
orden de violaciones debe ser deterministico
```

---

# Runtime validation

Validar:

```text
git no disponible
repo no es git
BaseRef inexistente
BaseSha invalido
HeadSha invalido
merge-base no resoluble
working tree con renames
archivo eliminado
archivo movido entre repos
repo-catalog cambiado
baseline cambiado
```

---

# Pruebas obligatorias

Crear pruebas para:

```text
ChangedOnly local HEAD vs working tree
ChangedOnly con BaseRef
ChangedOnly con BaseSha y HeadSha
precedencia BaseSha/HeadSha sobre BaseRef
repo-catalog cambiado expande validacion completa
baseline cambiado expande validacion completa
csproj cambiado valida referencias
sln cambiada valida proyectos
archivo eliminado no rompe el guard
archivo renombrado conserva ruta reportada
Output json no mezcla logs humanos
Output json tiene schemaVersion
Exit code 0 en PASS
Exit code distinto de cero en FAIL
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
guard supports ChangedOnly local
guard supports merge-base ChangedOnly
guard supports explicit sha comparison
guard emits deterministic JSON for CI
guard expands validation when catalog changes
guard expands validation when baseline changes
```

---

# Documentacion

Actualizar:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Workspace-Guard-Rules.md
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Documentar:

```text
estrategia local
estrategia CI
precedencia de parametros
limitaciones conocidas
ejemplos de comandos
contrato JSON
```

---

# Validaciones

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly -BaseRef origin/main -Output json
```

Ejecutar:

```powershell
openspec validate <CHANGE_ID> --strict
```

---

# Criterios de aceptacion

```text
ChangedOnly local funciona
merge-base funciona
BaseSha/HeadSha funciona
output JSON es estable
output JSON no mezcla logs
exit codes son correctos
repo-catalog cambiado expande validacion
baseline cambiado expande validacion
no se activa CI enforcement obligatorio en esta fase
```

---

# Instruccion final

Implementar ChangedOnly avanzado para `opsxj:workspace:guard` con comparacion local, merge-base y SHAs explicitos, generando output JSON estable para CI, sin activar enforcement obligatorio todavia.
````
