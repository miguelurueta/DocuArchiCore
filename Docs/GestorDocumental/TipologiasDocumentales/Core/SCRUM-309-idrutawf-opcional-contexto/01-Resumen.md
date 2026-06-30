# SCRUM-309 - IdRutaWf Opcional En Contexto Workflow

## Objetivo

Permitir que el consumo de tipologias documentales para `contexto=WORKFLOW` no dependa de que frontend conozca `idRutaWf`.

La fuente oficial de la ruta workflow es:

```text
INICIO_TAREAS_WORKFLOW.ID_TAREA = idTareaWf
INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta = idRutaWf efectivo
```

## Regla Final

- Request minimo frontend: `contexto=WORKFLOW&idTareaWf={idTarea}`.
- `idRutaWf` es opcional.
- `idRutaWf=0` se trata como no enviado.
- `idRutaWf > 0` se valida contra la ruta real de la tarea.
- Si no coincide, se retorna `TIPDOC-WF-ROUTE-MISMATCH`.
- Si la tarea no tiene ruta, se retorna `TIPDOC-WF-ROUTE-NOT-RESOLVED`.

## Alcance

No se crea endpoint nuevo. Se actualiza el resolver existente de SCRUM-304 y se conserva el contrato publico:

```http
GET /api/gestor-documental/tipologias-documentales
```

## Repos Impactados

| Repo | Cambio |
|---|---|
| `MiApp.Services` | Resolver workflow, errores funcionales especificos |
| `MiApp.Repository` | Consulta de ruta por tarea con `DapperCrudEngine + QueryOptions` |
| `DocuArchiCore` | Pruebas focales, E2E viva, OpenSpec y documentacion |

