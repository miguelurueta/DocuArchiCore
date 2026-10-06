# Estados y salidas

Convención: `[CODE]` identifica estados enumerados compilados; `[EXTERNAL]` y `[CONCEPT]` sólo representan actores o decisiones.

```mermaid
stateDiagram-v2
[*] --> Validacion
state "CODE InvalidTaskId" as InvalidTaskId
state "CODE AccessDenied" as AccessDenied
state "CODE TaskNotFoundOrInactive" as NotFound
state "CODE ConfigurationIncomplete" as Conflict
state "CODE UnexpectedFailure" as Failure
state "CODE Success" as Success
Validacion --> InvalidTaskId: idTarea menor o igual a cero
Validacion --> AccessDenied: contexto o propietario invalido
Validacion --> NotFound: tarea no activa
Validacion --> Conflict: configuracion ambigua
Validacion --> Failure: excepcion inesperada
Validacion --> Success: preview resuelto
InvalidTaskId --> [*]
AccessDenied --> [*]
NotFound --> [*]
Conflict --> [*]
Failure --> [*]
Success --> [*]
```

<!-- CODE-TYPE: MiApp.Services.Service.Workflow.Terminar.WorkflowPreviewServiceStatus -->
