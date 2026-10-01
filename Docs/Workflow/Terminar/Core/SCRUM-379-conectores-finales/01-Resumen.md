# SCRUM-379 — Conectores finales

## Resultado implementado

El endpoint existente clasifica en servidor una terminación como `Final` cuando el destino del conector manual seleccionado coincide con la única actividad de la ruta que tiene `listado_actividades_workflow.actividad_final = 1`. Cierra el estado activo e inserta otro registro en `estados_tarea_workflow` bajo el mismo `Inicio_Tareas_Workflow_id_Tarea`; no crea una tarea sucesora ni una nueva cabecera en `inicio_tareas_workflow`.

La respuesta Final informa `idTareaSucesora = null`, `idEstadoCreado = <estado final>` y `tipo = "Final"`. El camino Normal conserva el contrato histórico y también expone `idEstadoCreado`.

## Alcance revisado

| Repositorio | Módulos revisados | Motivo |
|---|---|---|
| `DocuArchi.Api` | controller y composición DI de `Workflow/Terminar` | contrato HTTP, autorización y dependencias activas |
| `MiApp.Services` | preparación, servicio, eventos, mapping y errores | clasificación y orquestación |
| `MiApp.Repository` | metadata, estado, tarea, auditoría, idempotencia, eventos y UoW | lecturas y mutaciones atómicas |
| `MiApp.Models` | modelos de terminación y eventos | comando, operación y resultado |
| `MiApp.DTOs` | DTOs de terminación | entrada/salida HTTP |
| `DocuArchiCore` | documentación, pruebas, OpenSpec y CI | evidencia y contrato documental |

La revisión exhaustiva se limita a los archivos trazados en `Diagramas/diagram-contract.json` y a sus dependencias directas de ejecución. No se declara cobertura del módulo Workflow completo, del frontend ni de funciones legadas ajenas a terminar tarea.

## Fuente histórica

Se contrastó la semántica con `D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/ClassWorkflow.vb`, especialmente `EnviaTareaFInalWorflowArchivaRespuesta`: la identidad de la tarea se conserva y se crea un estado final. El código .NET actual es la fuente normativa de esta documentación.
