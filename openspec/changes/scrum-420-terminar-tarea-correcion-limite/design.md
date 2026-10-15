## Context

`TransitionConnectorRepository` construye dos consultas parametrizadas mediante `IDapperCrudEngine`: Ruta filtra por `id_Ruta` y actividad origen; Flujo filtra por workflow y actividad de flujo origen, y restringe el usuario fuente con `@WorkflowUserId`. Ambas asignan hoy `Limit = 2`. Luego `TransitionConnectorResolver` normaliza, deduplica por `(ConnectorSource, IdConector)` y ordena de manera determinista. La ejecucion vuelve a resolver esos datos antes de aceptar el conector del cliente.

El alcance es una correccion de cardinalidad, no un rediseño de Preview ni del motor transaccional.

La topologia y las rutas canonicas vigentes se toman de `openspec/context/multi-repo-context.md`; las reglas backend se toman de `openspec/context/OPSXJ_BACKEND_RULES.md`.

## Goals / Non-Goals

**Goals**

- Recuperar todos los conectores Ruta o Flujo que satisfacen los filtros actuales.
- Permitir que un conector posterior al segundo sea revalidado por el recorrido existente.
- Demostrar que los topes usados como centinela de unicidad permanecen intactos.

**Non-Goals**

- Cambiar contratos HTTP, DTOs, modelos, `tokenVersion`, idempotencia, autorizacion, concurrencia o transaccion.
- Igualar todos los filtros de Preview y ejecucion, modificar frontend o introducir paginacion.
- Refactorizar `DapperCrudEngine`, `QueryOptions` o `TransitionConnectorResolver`.

## Decisions

### D-01 — Ausencia real de limite para colecciones de conectores

En los dos metodos de `TransitionConnectorRepository` se eliminara la asignacion `Limit = 2`. No se asignara `100`, `int.MaxValue` ni otro sustituto. `QueryOptions.Limit` conservara su valor ausente por defecto.

### D-02 — Preservar autoridad y semantica existentes

Se conservaran sin cambios filtros, columnas, tabla resuelta por dialecto, alias y parametro de usuario. `TransitionConnectorResolver` seguira eligiendo una sola fuente, deduplicando por fuente/id y ordenando por prioridad, fuente e id. El request no se convierte en autoridad.

### D-03 — No tocar centinelas de unicidad

Los demas `Limit = 2` de `Workflow/Terminar` quedan fuera del diff funcional. Su consumidor usa hasta dos filas para detectar que una relacion que debe ser unica no cumple `Count == 1`; retirar esos topes ampliaria alcance y costo sin corregir la coleccion de conectores.

### D-04 — Cobertura en el repositorio coordinador

Las pruebas que capturan `QueryOptions`, las regresiones del resolvedor y la seleccion del cuarto conector viviran en `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`. La documentacion se actualizara sobre el componente existente, preferentemente `SCRUM-376-conectores-regla-terminar-tarea`, sin crear una arquitectura paralela.

### D-05 — Integracion multi-repo compatible

`MiApp.Repository` se implementa y valida primero. `DocuArchiCore` depende de ese SHA para compilar las pruebas y contiene el PR final de integracion. Los otros repos son `no_code_change`.

## PR Composition Strategy

Strategy: `multi_repo_compatible_sequence`

Topology template: `none`

Final integration PR: `DocuArchiCore`

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Repository | implementation | repo_build | none | diff limited to the two connector queries |
| 2 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Repository | fourth connector regression and immutable checks pass |

## Risks / Trade-offs

- Una configuracion con muchos conectores devuelve mas filas; se acepta porque el catalogo ya esta acotado por ruta/actividad o flujo/actividad/usuario y no existe maximo funcional.
- Un cambio accidental en otro `Limit = 2` podria debilitar deteccion de duplicidad; se controlara mediante diff focal y evidencia `rg` antes/despues.
- Preview y ejecucion pueden conservar diferencias ajenas a cardinalidad; se registran como deuda separada y no bloquean esta correccion.

## Rollback

Revertir los PR en orden inverso (`DocuArchiCore`, luego `MiApp.Repository`). No hay migracion de datos, cambio de contrato ni estado persistente nuevo.
