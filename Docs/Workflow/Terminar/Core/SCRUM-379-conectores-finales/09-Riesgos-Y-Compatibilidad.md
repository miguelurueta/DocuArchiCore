# Riesgos y compatibilidad

## Rollback

Toda falla desde la reserva hasta completar idempotencia revierte la UoW. La matriz unitaria induce fallos por etapa y la ejecución física MySQL valida commit, replay, rollback y competencia sobre esquemas desechables.

- Una ruta sin final única se rechaza antes de escribir.
- Final no crea `inicio_tareas_workflow`; cualquier consumidor que interprete `idEstadoCreado` como tarea debe corregirse.
- `idTareaSucesora` permanece por compatibilidad y es nulo en Final.
- Los nombres físicos `id_tarea_sucesora` y `successor_task_id` se conservan, pero almacenan la identidad neutral del estado creado cuando aplica.
- El E2E usa un clon técnico aislado, ejecuta cleanup por IDs exactos y verifica ausencia de residuos.
- La matriz MySQL se ejecutó físicamente mediante la conexión administrativa configurada: 6 aprobadas y 0 fallos. SQL Server permanece condicionado a un entorno Docker saludable y registra un skip reproducible cuando no está disponible.
- Los deadlocks/timeout de lock conocidos de MySQL y SQL Server se traducen a conflicto de concurrencia sanitizado; cualquier otro error de proveedor conserva el tratamiento de fallo inesperado y rollback.
- Persiste una advertencia preexistente NU1903 para `Microsoft.OpenApi 2.3.0`; no fue introducida por SCRUM-379.
