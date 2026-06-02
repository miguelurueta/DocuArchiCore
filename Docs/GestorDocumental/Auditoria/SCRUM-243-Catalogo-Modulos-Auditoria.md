# SCRUM-243 - Catalogo Centralizado de Modulos de Auditoria

## Objetivo

Centralizar los nombres de modulo usados por auditoria y por `sourceModule` de Delete para que las nuevas escrituras no dependan de texto libre ni de aliases legacy.

## Modulos oficiales

| Modulo oficial | Alias legacy aceptados |
|---|---|
| `DOCUARCHI` | `DOCUARCHI`, `DA_CONSULTA_LIBRE`, `DOCUARCHI CONTENEDOR` |
| `WORKFLOW` | `WORKFLOW`, `Workflow`, `workflow`, `WORKFLOW DOCUMENTAL`, `WF` |
| `PRODUCCION` | `PRODUCCION`, `Produccion`, `produccion`, `GD_PRODUCCION`, `GD PRODUCCION`, `-GD PRODUCCION` |
| `RADICACION` | `RADICACION`, `Radicacion`, `radicacion`, `RADICACIÓN` |

Fuente unica: `MiApp.Models/Models/GestorDocumental/Common/Audit/AuditModuleCatalog.cs`.

## sourceModule vs MODULO_REGISTRO

`sourceModule` es entrada funcional de Delete. Activa reglas de eliminacion.

`MODULO_REGISTRO` es auditoria persistida en `logdocuarchi` o logs equivalentes.

Regla: los aliases legacy pueden recibirse como entrada, pero las nuevas escrituras deben persistir solo el modulo oficial.

## Compatibilidad Delete

| Entrada Delete | Normalizado | Comportamiento |
|---|---|---|
| `DA_CONSULTA_LIBRE` | `DOCUARCHI` | conserva reglas legacy de consulta libre |
| `DOCUARCHI` | `DOCUARCHI` | comportamiento oficial de DocuArchi |
| `GD_PRODUCCION` | `PRODUCCION` | conserva reglas legacy de produccion |
| `PRODUCCION` | `PRODUCCION` | comportamiento oficial de produccion |
| `WORKFLOW`, `Workflow`, `WF`, `WORKFLOW DOCUMENTAL` | `WORKFLOW` | conserva reglas workflow |
| `RADICACION` | `RADICACION` | invalido para Delete |

## Persistencia logdocuarchi

| Flujo | Valor persistido nuevo |
|---|---|
| Almacenamiento workflow | `WORKFLOW` |
| Eliminar desde produccion | `PRODUCCION` |
| Eliminar desde docuarchi/consulta libre | `DOCUARCHI` |
| Eliminar desde workflow | `WORKFLOW` |
| Reemplazo PDF sin modulo | `DOCUARCHI` |
| Reemplazo PDF con alias valido | modulo oficial correspondiente |

`LogDocuarchiRepository` normaliza antes de insertar. Si recibe un modulo explicito invalido, falla de forma controlada y no persiste fila inconsistente.

## AlmacenamientoDocumental

`AlmacenamientoDocumental` no expone `sourceModule` ni `ModuloRegistro` como entrada funcional. La API recibe datos documentales, inventario, TRD, expediente y, opcionalmente, la seccion `Workflow`.

Regla de modulo para almacenamiento:

- Sin seccion `Workflow` o con `Workflow.IdTareaWorkflow <= 0`: es almacenamiento documental normal y no inserta registro workflow en `logdocuarchi`.
- Con `Workflow.IdTareaWorkflow > 0`: se considera almacenamiento de tarea workflow y el registro nuevo en `logdocuarchi.MODULO_REGISTRO` debe persistir `WORKFLOW`.
- `DOCUARCHI`, `PRODUCCION` y `RADICACION` no son valores de entrada aceptados por esta API como modulo de almacenamiento.
- `PRODUCCION` puede estar representado por datos de inventario/radicado, pero eso no convierte el contrato de almacenamiento en un `sourceModule`.

## Reemplazo PDF

`ModuloRegistro` ya no es texto libre efectivo:

- null o vacio: `DOCUARCHI`
- alias valido: modulo oficial
- invalido explicito: error controlado

## Radicacion

Radicacion usa `RADICACION` como modulo oficial de auditoria en sus logs propios. `RADICACION` no habilita reglas de Delete.

## Diagrama

```mermaid
flowchart TD
    A[Input modulo/sourceModule] --> B[AuditModuleCatalog]
    B --> C{Modulo oficial?}
    C -- No --> D[Error controlado]
    C -- Si --> E[Modulo oficial]
    E --> F{Flujo Delete?}
    F -- Si --> G{DOCUARCHI / WORKFLOW / PRODUCCION?}
    G -- No --> H[Rechaza sourceModule]
    G -- Si --> I[Reglas Delete]
    F -- No --> J[Auditoria]
    I --> K[Persistir MODULO_REGISTRO oficial]
    J --> K
```

## Historico

SCRUM-243 no migra registros historicos. Reportes e integraciones deben considerar aliases historicos hasta que exista una migracion de datos separada.

## Pruebas

Cobertura implementada:

- `AuditModuleCatalogTests`
- `DeleteDocumentoControllerTests`
- `DeleteOwnershipRuleTests`
- `DeleteDocuarchiGabinetePermissionRuleTests`
- `DeleteRadicadoInventarioRuleTests`
- `DeleteWorkflowStateRuleTests`
- `StorageDeleteRestrictionPipelineTests`
- `StorageDeleteWriteRepositoryTests`
- `LogDocuarchiRepositoryTests`
- `WorkflowStorageLogBuilderTests`
- `WorkflowStorageLogRepositoryTests`
- `WorkflowStorageLogServiceTests`
- `ReemplazoPdfServiceTests`
- `RegistrarRadicacionEntranteRepositoryTransactionTests`

Evidencia E2E requerida: `Tools/e2e-agent/reports/`.
