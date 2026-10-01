# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | Models/Workflow/Terminar | Domain | Modelar Final y estado neutral | operación y estado | resultado tipado | aditivo |
| MiApp.DTOs | DTOs/Workflow/Terminar | DTO | Exponer respuesta | resultado | JSON | aditivo |
| MiApp.Repository | Repositorio/Workflow/Terminar | Repository | Resolver y persistir | ruta, tarea, UoW | estado/auditoría | multi-motor |
| MiApp.Services | Service/Workflow/Terminar | Service | Preparar y ejecutar | comando confiable | resultado | atómico |
| DocuArchi.Api | Controllers/Workflow/Terminar | Controller / DI | Validar HTTP y componer | request/JWT | AppResponses | endpoint existente |
| DocuArchiCore | tests y Docs | Tests / Docs | Verificar y documentar | código integrado | evidencia | regresión/E2E |

La implementación agrega `WorkflowTransitionOperation.Final` y `CreatedStateId`. `SuccessorTaskId` sigue disponible: contiene el estado creado para Normal y es nulo para Final.

El repositorio de metadata busca la marca final por ruta con límite dos. El resolver compara el destino del conector con esa actividad; no infiere Final por nombres, scripts, ausencia de grupo o fin de flujo.

El contrato neutral `CreateStateAsync` inserta el nuevo estado bajo la tarea existente. Auditoría, idempotencia y outbox usan `CreatedStateId`, aunque las columnas físicas históricas con nombre `*_sucesora` se conservan para evitar migraciones destructivas.

El servicio selecciona las fases de eventos según la operación y compone la intención idempotente Final en servidor después de preparar la transición confiable.
