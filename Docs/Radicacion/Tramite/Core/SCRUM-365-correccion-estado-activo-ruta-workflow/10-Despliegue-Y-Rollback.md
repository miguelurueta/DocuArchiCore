# Despliegue y rollback

## Orden de despliegue

1. `MiApp.DTOs`
2. `MiApp.Models`
3. `MiApp.Repository`
4. `MiApp.Services`
5. `DocuArchi.Api`
6. Reconstrucción e integración en `DocuArchiCore`

El orden conserva la compatibilidad de referencias entre repositorios. No se requieren
migraciones, configuración nueva ni modificaciones de tablas.

## Verificación posterior

- Consultar el endpoint con estado activo y tarea conocida.
- Comparar `idRutaWorkflow` con `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta` usando el
  alias Workflow autorizado.
- Confirmar que no se produjo ningún cambio de estado ni creación de tarea.

## Rollback

Revertir los commits de la secuencia en orden inverso y volver a desplegar API después de
Services, Repository, Models y DTOs. Los campos JSON adicionales pueden ser ignorados por
clientes durante una reversión.
