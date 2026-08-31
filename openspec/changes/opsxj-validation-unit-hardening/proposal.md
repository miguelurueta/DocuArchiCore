## Why

La corrida de SCRUM-391 confirmó que el cambio funcional estaba correcto, pero
el flujo OPSXJ/CI podía inferir un manifiesto ajeno, ejecutar perfiles sin su
bootstrap, mezclar pruebas no relacionadas y cerrar con estado y evidencia
incompletos. Esos errores no son independientes: faltaba una identidad única,
inmutable y verificable que uniera cambio, manifiesto, PR, checks, evidencia y
archive.

## What Changes

- Introducir la **unidad de validación inmutable**: contrato versionado que
  identifica exactamente un `changeName`, manifiesto, SHA funcional, perfiles,
  selectores focales y evidencia de la integración final.
- Eliminar toda selección heurística de manifests: CI solo aceptará un
  manifiesto explícitamente ligado al rango entrante; nunca buscará ni usará un
  manifiesto de `changes/archive` como fallback.
- Separar ejecución focal y regresión global, arrancar determinísticamente cada
  runtime (incluido `npm ci` para E2E Node) y publicar resultados por perfil.
- Añadir `orchestrate:reconcile` idempotente y auditado para proyectar el
  estado remoto de GitHub a `orchestration-state.json` y `sync.md`.
- Hacer que archive derive evidencia del merge-base validado, exija métricas
  completas y marque reglas activas no aplicables como `N/A`.
- Retirar **BREAKING** `-TemporaryPublicRepos`: la capacidad de CI vendrá de
  cuota aprobada o runners privados/autoalojados, nunca de cambiar visibilidad.
- Formalizar un waiver acotado, aprobable y expirable que el gate use como
  excepción explícita, sin ocultar el check original fallido.
- Dividir el alta del flujo en contratos persistidos: `discover → propose →
  apply → publish → reconcile → archive`.
- Eliminar el gitlink residual `.tmp/DocuArchiCore.Front` del índice y prevenir
  nuevos submódulos no declarados.

## Capabilities

### New Capabilities

- `immutable-validation-unit`: Identidad, selección y evidencia causal de una
  validación multi-repo.
- `opsxj-profile-execution`: Perfiles focales/regresión, bootstrap y resultados
  estructurados de CI.
- `opsxj-lifecycle-reconciliation`: Fases persistidas, reconciliación remota y
  métricas terminales de archive.
- `opsxj-governed-waiver`: Excepciones de merge limitadas, auditables y
  verificables por CI.

### Modified Capabilities

- `opsxj-orchestrated-flow`: Cambia el contrato de publicación y archive para
  usar una unidad de validación explícita, reconciliar estado y no depender de
  visibilidad pública temporal.

## Impact

- Repositorio ejecutor: `DocuArchiCore` — `Tools/jira-open`, workflows de
  GitHub Actions, `.gitignore`, índice Git y pruebas de tooling.
- Repositorios leídos: `DocuArchi.Api`, `DocuArchiCore.Abstractions`,
  `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` y `MiApp.Services`, según
  el catálogo y los SHAs del manifiesto; no habrá cambios de código en ellos.
- No cambia APIs, DTOs, SQL ni comportamiento de producto. La deuda de fixture
  JWT sin `defaulalias` y `CancellationToken` legacy se registra como trabajo
  de producto separado.
- Referencias de gobierno: `openspec/context/multi-repo-context.md` y
  `openspec/context/OPSXJ_BACKEND_RULES.md`.
