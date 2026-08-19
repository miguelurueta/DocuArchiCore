# PROMPT 11 - `orchestrate:new` con resolución inmutable y publicación diferida

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Modelo §5.3, RF-01 a RF-09 y RF-33 a RF-36 |
| Tipo | Flujo OPSXJ y estado de orquestación |
| Prioridad | 1 |
| Dependencia | Prompt 10 |
| Desbloquea | Prompts 12 a 15 |
| Ámbito | `Tools/jira-open/opsxj.ps1`, estado OpenSpec y pruebas focales |

## Prompt

````text
Actúa como implementador senior de PowerShell, GitHub API, OpenSpec y flujos multi-repo. Crea un cambio OpenSpec independiente para corregir quirúrgicamente `opsxj:orchestrate:new`.

Lee el modelo arquitectónico, los contratos/fixtures del Prompt 10, `Tools/jira-open/opsxj.ps1`, `test-opsxj-orchestration-state.ps1`, `test-opsxj-orchestrate-worktree-flow.ps1` y `test-opsxj-orchestrate-publish-flow.ps1` antes de modificar.

## Problema actual que se debe eliminar

El flujo actual delega tempranamente en `Invoke-New`, el cual publica el PR coordinador, y luego persiste estado/sync. Además puede preparar worktrees satélite durante `orchestrate:new`. Eso permite PRs y CI antes de tener una resolución de dependencias completa e inmutable.

## Objetivo

Conservar el comando público:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

pero obligarlo a seguir este orden:

```text
preflight de solo lectura
  -> creación local de artefactos OpenSpec sin publicación
  -> resolución explícita de dependencias
  -> persistencia atómica de dependencyResolution + sync.md
  -> validación OpenSpec
  -> único commit/push/PR coordinador, si el plan es válido
```

## Reglas obligatorias

1. Resolver desde el catálogo y la definición explícita del ticket, no por nombre de rama ni por texto ambiguo de PR.
2. Para cada dependencia registrar repo canónico, remote autorizado, SHA de 40 hex, selección (`merged_base` o `declared_pr`), PR, estado, revisión y `reasonCode`.
3. Una dependencia de PR abierta puede servir al desarrollo, pero nunca al manifiesto funcional final.
4. Si hay dos PR candidatos, SHA inaccesible, remote no permitido, permisos insuficientes o topología contradictoria: detenerse antes de commit, push, PR, Jira o mutación de satélites y entregar código/acción correctiva.
5. `orchestrate:new` no puede ejecutar `fetch`, `pull`, `checkout`, `detach`, clonación ni creación de worktree en repositorios satélite. Sólo planifica e informa el comando de reconstrucción dedicado.
6. El estado nuevo debe ser compatible con lectores 1.0 mediante migración en memoria. No reescribir un estado existente en un reintento idempotente.
7. La publicación se difiere internamente, pero la interfaz y salida compatible de `opsxj:orchestrate:new` se conservan.

## Contrato de salida

Persistir `dependencyResolution` bajo `orchestration-state.json` conforme al contrato del Prompt 10 y proyectar los datos no secretos a `sync.md`. Incluir `schemaVersion`, `resolvedAtUtc`, fuente, entradas y razón. Nunca persistir token, contraseña, URL firmada, ruta local personal ni payload crudo remoto.

## Pruebas obligatorias

- creación exitosa: una sola rama, commit, push y PR coordinador, después de persistir estado válido;
- reintento: no cambia estado/sync, no duplica PR y no repite publicación;
- ambigüedad de PR, remoto inválido, SHA ausente y permiso faltante: cero publicación;
- estado 1.0 y estado nuevo;
- repositorio coordinador dirty y satélite dirty: no se mutan;
- prueba que garantice que `orchestrate:new` no invoca materialización de satélites;
- `-NonInteractive` conserva validaciones y no solicita selección manual.

Usar fixtures locales y mocks explícitos de GitHub. No realizar llamadas reales durante pruebas.

## Entrega

Entregar diagrama antes/después, contrato de estado, archivos cambiados, pruebas ejecutadas y cualquier dependencia administrativa que no pueda resolverse en código.
````
