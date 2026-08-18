## Context

- Jira: `SCRUM-374 — POLITICA-TERMINACION-RADICADO`.
- Fuente funcional: `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/00-politica-terminacion-radicacion.md`.
- Evidencia legacy de sólo lectura: `D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\`.
- Referencias de gobierno: `openspec/context/OPSXJ_BACKEND_RULES.md`, `openspec/context/multi-repo-context.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.

El estado `ra_rad_estados_modulo_radicacion` ya conserva plantilla, usuario radicador, tipo de trámite y tarea Workflow. Las convenciones actuales permiten resolver el usuario radicador relacionado desde `IRemitDestInternoR` y realizar lecturas parametrizadas con `IDapperCrudEngine` y `QueryOptions`.

Los módulos Workflow/Terminar previstos por los Prompts 01–03 no existen aún en los repositorios satélite. Esta decisión impide habilitar la experiencia de usuario final de los dos modos Workflow, pero no impide construir el contrato, autorización, lectura de datos DA y frontera de integración.

## Decisions

### D-01 — Radicación sólo adapta la política

`Radicacion/Terminar` resuelve datos de Radicación y devuelve una política. No contiene reglas de conectores, resolución de ruta/actividad Workflow, selección de destinatario ni escritura. El controller delega al servicio y no accede a repositorios.

### D-02 — Rutas y responsabilidades

| Repo | Ruta | Responsabilidad |
|---|---|---|
| `DocuArchi.Api` | `Controllers/Radicacion/Terminar/` e `Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs` | HTTP, claims, feature gate y composición. |
| `MiApp.DTOs` | `DTOs/Radicacion/Terminar/` | Contratos HTTP de política. |
| `MiApp.Models` | `Models/Radicacion/Terminar/` | Modelos internos de lectura y puerto Workflow. |
| `MiApp.Services` | `Service/Radicacion/Terminar/` | Caso de uso, selección de modo, errores y mapeo. |
| `MiApp.Repository` | `Repositorio/Radicacion/Terminar/` | Lectura parametrizada de estado/configuración. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/Radicacion/Terminar/` y `Docs/Radicacion/Terminar/Core/SCRUM-374-politica-terminacion-radicado/` | Pruebas, OpenSpec y documentación. |

Se justifica usar `Radicacion` en el nuevo repositorio, aunque piezas históricas usen `Radicador`: el nuevo componente sigue la nomenclatura del dominio público y no mueve código existente.

### D-03 — Matriz de modo y contrato

El servicio recibe únicamente `idEstadoRadicado`, `idUsuarioGestion`, alias DA, alias Workflow opcional y `requestId`. Revalida la relación del usuario de gestión con el usuario radicador y carga una sola fila de estado con su configuración efectiva.

| Configuración | Política | Resultado seguro |
|---|---|---|
| Módulo 2 / respuesta 1 | `WorkflowManagedDestination` | Delega la resolución al puerto Workflow; si no hay capacidad, devuelve error funcional. |
| Módulo 2 / otra respuesta | `WorkflowConnectorSelection` | El puerto confirma tarea activa; se entrega sólo la URI canónica de preview. |
| Módulo 3 | `CloseRadication` | Se devuelve acción declarativa sin ejecutar ni inventar comando. |
| Otro valor o datos incoherentes | Ninguno | Error cerrado. |

`RadicationCompletionPolicy` tiene `policyVersion`, `mode`, `action`, bloque `workflow` opcional y `nextAction` opcional. Los identificadores o tokens que requieran los comandos futuros son opacos.

### D-04 — Puerto de Workflow y comportamiento temporal

Se define un puerto tipado consumido por Radicación para: validar que la tarea esté activa/visible y resolver, cuando corresponda, un preview de destino gestionado. Su implementación real pertenece a Workflow/Terminar y será aportada por los Prompts 01–03.

La implementación inicial usa un adaptador de capacidad no disponible únicamente con la feature deshabilitada por defecto. No genera destinos, conectores ni URIs ficticias. Al habilitar la feature se exige reemplazar el adaptador por la implementación Workflow, y aprobar pruebas de integración de los tres modos.

### D-05 — Errores y seguridad

Los errores se centralizan en catálogo/factory del módulo y siempre contienen `Code`, `UserMessage` y `requestId`. Los códigos mínimos son:

- `RADICACION_COMPLETION_POLICY_DISABLED`
- `RADICACION_COMPLETION_POLICY_NOT_CONFIGURED`
- `RADICACION_COMPLETION_POLICY_CONFLICT`
- `RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE`
- `RADICACION_COMPLETION_ACCESS_DENIED`
- `WORKFLOW_TASK_NOT_ACTIVE`
- `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`
- `WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID`

La política falla cerrada y sanitiza excepciones, SQL, aliases y rutas físicas.

### D-06 — Gate de activación

`FeatureFlags:RADICACION_TERMINATION_POLICY` será `false` de forma predeterminada. Para habilitarla se requiere evidencia de:

1. Prompt 01 y 02 desplegados con preview real y autorización de tarea.
2. Prompt 03 desplegado con terminación normal y resolución de destino gestionado.
3. Pruebas integradas de las tres ramas y ausencia de escrituras durante la lectura.
4. Aprobación funcional y operacional del piloto por tenant/ruta.

## Request Flow

```text
GET política + claims confiables
  -> feature flag
  -> validar usuario/alias/idEstadoRadicado
  -> resolver usuario radicador relacionado
  -> repository DA: estado + plantilla + tipo de trámite
  -> validar visibilidad y estado seleccionable
  -> seleccionar modo
  -> puerto Workflow cuando el modo lo exige
  -> RadicationCompletionPolicy o AppResponses de error sanitizado
```

No hay `BEGIN`, update, auditoría, idempotencia, outbox, notificación ni invocación legacy en este flujo.

## Risks and Rollback

- Sin Prompt 01–03, una activación prematura rompería el flujo Workflow; el flag permanece apagado.
- El rollback es deshabilitar la flag. Como el endpoint es de lectura, no requiere compensación ni reversión de datos.
- El comando de cierre de Radicación está fuera de alcance y no debe habilitarse desde esta API.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Final integration PR: DocuArchiCore coordinator PR #510

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | contrato compilado y pruebas focales. |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs | modelos/puerto compilados. |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | lecturas parametrizadas y pruebas focales. |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | política, sanitización y pruebas unitarias. |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.Services | controller, DI, flag y pruebas de contrato. |
| 6 | DocuArchiCore | final_integration | full_reconstruct | PRs satélite fusionados | build multi-repo, OpenSpec, documentación y revisión aprobados. |
