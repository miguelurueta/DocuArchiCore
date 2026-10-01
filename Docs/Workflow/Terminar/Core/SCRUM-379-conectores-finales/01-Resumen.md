# SCRUM-379 — Conectores finales

## Objetivo

SCRUM-379 incorpora la operación `Final` al endpoint existente de terminación Workflow. La clasificación la realiza el servidor únicamente cuando el destino del conector seleccionado coincide con la única actividad de la ruta marcada con `listado_actividades_workflow.actividad_final = 1`.

La tarea conserva su identidad. Se cierra el estado activo y se inserta otro registro en `estados_tarea_workflow` con el mismo `Inicio_Tareas_Workflow_id_Tarea`, la actividad final canónica, usuario nulo y contexto de flujo en cero. No se crea una tarea sucesora.

El comportamiento reproduce `EnviaTareaFInalWorflowArchivaRespuesta` del repositorio legado. La transición Normal permanece compatible.

## Alcance

Backend, contratos aditivos, persistencia multi-motor, regresión y E2E real del endpoint existente. No incluye rediseño del módulo Workflow ni cambios de interfaz visual.
