# Despliegue y rollback

## Orden de despliegue

1. `MiApp.DTOs`
2. `MiApp.Services`
3. `DocuArchi.Api`
4. Reconstrucción e integración en `DocuArchiCore`

El orden conserva la compatibilidad de referencias entre repositorios. No se requieren
migraciones, configuración nueva ni modificaciones de tablas.

## Puerta de publicación

**Corte: 2026-08-07.** El cambio permanece local y no está mergeado. Antes de desplegar:

1. Crear y publicar los commits coordinados de `MiApp.DTOs`, `MiApp.Services` y
   `DocuArchiCore`.
2. Abrir los PRs y aprobar las validaciones CI requeridas por cada repositorio.
3. Hacer merge de DTOs antes de Services y verificar que la integración de la API consuma
   las versiones resultantes.
4. Repetir la E2E y la comprobación Swagger desde el artefacto ya mergeado.

No desplegar a partir de una evidencia local mientras esta puerta no esté completada.

## Verificación posterior

- Consultar el endpoint con estado activo y tarea conocida.
- Comparar `data.IdRutaWorkflow` con `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta` usando el
  alias Workflow autorizado.
- Confirmar que el alias legado anidado coincide con la ruta raíz y que
  `IdRutaWorkflowConfigurada` no se usa como fallback.
- Confirmar que no se produjo ningún cambio de estado ni creación de tarea.

## Rollback

Revertir los commits de la secuencia en orden inverso y volver a desplegar API después de
Services y DTOs. Los campos JSON adicionales pueden ser ignorados por clientes durante una
reversión; no retirar el alias legado sin una migración contractual posterior.
