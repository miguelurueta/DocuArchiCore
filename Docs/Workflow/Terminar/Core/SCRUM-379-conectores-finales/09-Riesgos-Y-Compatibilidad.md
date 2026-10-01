# Riesgos y compatibilidad

## Hallazgos vigentes

- El request admite formalmente selección gestionada, pero `WorkflowTerminationPreparationResolver` actual solo ejecuta selección manual. Documentarla como operativa produciría una expectativa falsa.
- La final única se resuelve antes de clasificar el conector; una ruta sin final o con más de una bloquea también una transición que habría sido Normal.
- El composition root registra catálogo/outbox deshabilitados. Habilitar eventos posteriores exige registrar repositorios persistentes y verificar su infraestructura; no se hizo en esta revisión.
- `WorkflowOutboxDispatcher` existe, pero no se invoca en el request de terminación.
- Algunos comentarios XML aún hablan solo de “Normal”; son deuda descriptiva en código productivo. No se modificaron porque el alcance autorizado excluye lógica/código productivo.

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

## Elementos no verificados en esta revisión

- Ejecución viva de frontend consumidor.
- Activación real de eventos/outbox Dapper, porque DI usa implementaciones deshabilitadas.
- Prueba física SQL Server; la evidencia histórica estaba condicionada a Docker.
- Cobertura exhaustiva de módulos Workflow ajenos a los archivos trazados en el contrato documental.
