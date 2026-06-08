# SCRUM-260 - Workspace Guard Rules

## Proposito

SCRUM-260 introduce `opsxj:workspace:guard` como guard base de gobernanza multi-repo para DocuArchi. El guard valida el workspace usando `openspec/context/repo-catalog.json` como unica fuente de verdad y `openspec/context/workspace-guard-baseline.json` como registro formal de deuda historica aceptada.

Este cambio no integra todavia el bloqueo en `orchestrate:publish`, CI o Codespaces. Ese enforcement queda para prompts posteriores. SCRUM-260 entrega el comando base, reglas iniciales, baseline formal, output humano, output JSON y pruebas focalizadas.

Documento complementario de implementacion detallada:

```text
Docs/Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Implementation.md
```

## Comandos

| Comando | Uso | Exit code |
|---|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory` | Reporte local no bloqueante. | Siempre `0` salvo error fatal del proceso PowerShell. |
| `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict` | Validacion estricta del workspace actual. | `1` si hay violaciones `error` nuevas no cubiertas por baseline. |
| `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly` | Validacion estricta de archivos cambiados contra `HEAD` local. | `1` si hay violaciones `error` nuevas en archivos cambiados. |
| `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json` | Salida para tooling. | Igual que `strict`; stdout es JSON limpio. |

## Fuente de Verdad

El guard consume:

```text
openspec/context/repo-catalog.json
```

El script no debe redefinir matrices completas de dependencias. Las dependencias permitidas se toman de:

```json
"allowedProjectReferences": []
```

El guard si valida invariantes criticas que protegen decisiones ya tomadas:

| Invariante | Motivo |
|---|---|
| `MiApp.Repository` no puede permitir `MiApp.Services`. | Evita que Repository absorba reglas de aplicacion. |
| `DocuArchiCore.Web` debe tener `requiredForBackendBuild=false`. | Web queda fuera del build backend principal. |
| `DocuArchiCore.Web` debe tener `optional=true`. | No se materializa si el ticket no tiene impacto UI. |
| `DocuArchiCore.Web` debe tener `materializeOnlyOnExplicitImpact=true`. | Evita dependencias fisicas ocultas desde backend. |

## Baseline

El baseline vive en:

```text
openspec/context/workspace-guard-baseline.json
```

Contrato:

```json
{
  "schemaVersion": "1.0",
  "entries": [
    {
      "rule": "no-cross-repo-compile-include",
      "file": "../MiApp.Repository/MiApp.Repository.csproj",
      "reason": "deuda historica aceptada temporalmente",
      "owner": "architecture",
      "acceptedUntil": "2026-12-31",
      "severity": "error"
    }
  ]
}
```

Reglas:

| Campo | Regla |
|---|---|
| `schemaVersion` | Debe ser `1.0`. |
| `rule` | Obligatorio. Debe coincidir con la regla detectada. |
| `file` | Obligatorio. Se normaliza relativo al workspace cuando aplica. |
| `reason` | Obligatorio. Explica por que se acepta temporalmente. |
| `owner` | Obligatorio. Debe tener responsable real. |
| `acceptedUntil` | Obligatorio. Formato `yyyy-MM-dd`. |
| `severity` | Debe ser `error`, `warning` o `info`. |

En `strict`, cualquier entrada vencida produce `expired-baseline` y falla el guard. Esto evita que el baseline se convierta en una lista permanente de excepciones.

## Reglas Implementadas

| Regla | Severidad | Que detecta | Que corrige | Excepcion |
|---|---:|---|---|---|
| `invalid-repo-catalog` | error | Catalogo incompleto o contrario a invariantes criticas. | Corrige `repo-catalog.json` para respetar el contrato SCRUM-259. | No aplica. |
| `invalid-baseline` | error | Baseline incompleto, severity invalida o fecha invalida. | Corrige `workspace-guard-baseline.json`. | No aplica. |
| `expired-baseline` | error | Deuda aceptada con fecha vencida en modo `strict`. | Resuelve la deuda o extiende fecha con aprobacion de arquitectura. | Solo con nueva fecha justificada. |
| `no-disallowed-project-reference` | error | `.csproj` referencia un proyecto no permitido por `allowedProjectReferences`. | Elimina la referencia o actualiza catalogo solo con aprobacion. | Baseline temporal. |
| `no-cross-repo-compile-include` | error | `<Compile Include="..\OtroRepo\...">`. | Mueve el archivo al repo propietario o a shared aprobado. | Baseline temporal. |
| `no-cross-repo-none-include` | error | `<None Include="..\OtroRepo\...">`. | Evita materializar archivos de otro repo sin contrato. | Baseline temporal. |
| `no-cross-repo-content-include` | error | `<Content Include="..\OtroRepo\...">`. | Reubica contenido o declara paquete/contrato explicito. | Baseline temporal. |
| `no-cross-repo-link` | error | `<Link>` sobre archivo proveniente de otro repo. | Elimina el link y formaliza ownership. | Baseline temporal. |
| `no-backend-reference-to-web` | error | Backend referencia `DocuArchiCore.Web`. | Mantiene Web fuera del build backend. | No recomendada. |
| `no-missing-sln-project` | error | `.sln` apunta a `.csproj` inexistente. | Restaura proyecto o elimina entrada obsoleta. | Baseline temporal solo si la solucion no participa en build. |
| `no-missing-required-repo` | error | Repo requerido por backend no existe en disco. | Materializa el repo requerido o cambia catalogo con aprobacion. | No aplica en workspace completo. |
| `no-satellite-tools-jira-open-copy` | warning | Repos satelite contienen `Tools/jira-open`. | Mantiene tooling centralizado en `DocuArchiCore`. | Baseline si existe copia historica. |
| `no-obvious-secret-marker` | warning | Marcadores basicos como `password`, `connectionString`, `ClientSecret`, `AccessToken`, `ApiKey`, `Bearer`, `PrivateKey`. | Mueve secretos a variables de entorno o archivos locales no versionados. | Prompt 2C implementara scanner enterprise. |
| `runtime-validation` | error | Falla fatal leyendo catalogo, baseline o inputs del guard. | Corrige el archivo o ruta indicada. | No aplica. |

## ChangedOnly 2A

En SCRUM-260, `-ChangedOnly` usa cada repo materializado declarado en el catalogo y consulta localmente:

```text
git diff --name-only HEAD
git ls-files --others --exclude-standard
```

Esto significa:

| Caracteristica | SCRUM-260 |
|---|---|
| Base | `HEAD` local de cada repo materializado. |
| Incluye untracked | Si. |
| Usa merge-base | No. |
| Usa branch remoto | No. |
| Usa metadata de PR | No. |
| Diseñado para CI | No. |

El comportamiento avanzado contra `merge-base`, PR base y CI pertenece al Prompt 2B.

## Output JSON

Contrato:

```json
{
  "status": "PASS",
  "mode": "strict",
  "changedOnly": false,
  "summary": {
    "violations": 0,
    "baselineHits": 0,
    "warnings": 0
  },
  "violations": []
}
```

`-Output json` no debe escribir logs humanos fuera del documento JSON. Esto permite consumo posterior por `orchestrate:publish`, CI o Codespaces sin parseo fragil.

## Limites Del SCRUM-260

| Area | Decision |
|---|---|
| `orchestrate:new` | No se modifica. |
| `orchestrate:publish` | No se modifica ni bloquea todavia. |
| `orchestrate:archive` | No se modifica. |
| CI/Codespaces | No se activa enforcement. |
| Secret scanning enterprise | Diferido a Prompt 2C. |
| ChangedOnly avanzado con merge-base | Diferido a Prompt 2B. |
| Enforcement obligatorio | Diferido a Prompt 2D y Prompt 3. |

## Validacion

Validaciones esperadas del cambio:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard
openspec.cmd validate scrum-260-implementacion-workspace-guard --strict
```

Build .NET no aplica porque SCRUM-260 solo toca tooling PowerShell, OpenSpec, baseline y documentacion. La no regresion de codigo productivo se valida confirmando que no se modifican `.sln` ni `.csproj` productivos.
