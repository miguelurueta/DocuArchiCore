# Cambios técnicos

`CompleteWorkflowTaskService` valida el comando ligado a servidor, resuelve conector y
reglas antes de abrir la UoW y pide la compuerta `IWorkflowAtomicTopologyGate`. Dentro
de `IWorkflowTransitionUnitOfWork` reserva idempotencia, bloquea la tarea, verifica
token/usuario/ruta/actividad, cierra una fila, crea la sucesora, actualiza DA si aplica,
persiste auditoría y termina el resultado canónico.

Los repositorios especializados reciben `WorkflowTransitionScope`; ninguno abre otra
conexión ni confirma por separado. Dapper parametrizado se emplea para la transición
compuesta, ya que un CRUD genérico no expresa `FOR UPDATE`, CAS ni conteos exactos.
El bloqueo de tarea exige además `FECHA_SELECCION IS NOT NULL`: una tarea pendiente pero
no tomada no es una tarea activa terminable.

`AddWorkflowTerminar` concentra la composición. El controller no accede a repositorios,
SQL, alias ni esquemas. Los esquemas provienen solamente de la compuerta después de
resolver aliases configurados y verificar la instancia MySQL común.
