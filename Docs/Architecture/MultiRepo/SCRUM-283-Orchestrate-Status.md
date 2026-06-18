# SCRUM-283 - Orchestrate Status OPSXJ

## Objetivo

SCRUM-283 agrega un comando liviano para diagnosticar el estado de un cambio orquestado sin modificar Jira, GitHub, Git ni OpenSpec:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XXX
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XXX -Output json
npm.cmd --silent --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XXX -Output json
```

El comando reduce perdida de contexto entre agentes y humanos al mostrar en un solo lugar el estado de artefactos OpenSpec, `tasks.md`, `sync.md`, `PR Composition Strategy`, revision OpenSpec y PRs registrados.

## Regla Arquitectonica

`orchestrate:status` separa observabilidad de bloqueo:

- no ejecuta build;
- no ejecuta `api:run`;
- no publica PRs;
- no archiva;
- no transiciona Jira;
- no escribe logs ni cambia artefactos OpenSpec.

Los gates obligatorios siguen viviendo en `orchestrate:publish` y `orchestrate:archive`.

## Estados

| Estado | Significado |
|---|---|
| `NOT_STARTED` | No existe cambio OpenSpec activo para el ticket. |
| `BLOCKED` | Falta un artefacto o gate requerido para avanzar. |
| `WARN` | Hay informacion incompleta, normalmente por datos externos no verificables. |
| `PASS` | No hay bloqueantes conocidos para el siguiente paso sugerido. |
| `UNKNOWN` | No se pudo determinar el estado por falta de informacion. |

## Salida

La salida textual muestra:

- ticket;
- change;
- estado global;
- `Next action`;
- checks;
- repos impactados y estado de PR.

La salida JSON usa una estructura estable para agentes y CI:

```json
{
  "issueKey": "SCRUM-XXX",
  "changeName": "scrum-xxx-example",
  "status": "BLOCKED",
  "nextAction": "Completar PR Composition Strategy en design.md.",
  "checks": [],
  "repos": []
}
```

Cuando se invoca mediante npm, usar `npm.cmd --silent` si el consumidor requiere JSON crudo sin el banner de `npm run`.

## Limitacion Intencional

El comando no reemplaza evidencia de build/API ni ejecuta validaciones pesadas. Si en una fase futura se requiere bloqueo por evidencia local, debe agregarse como modo explicito de `orchestrate:publish`, no como comportamiento por defecto de `status`.
