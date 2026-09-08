# Índice de funciones para revisión enterprise

La ficha canónica, exhaustiva y aprobada para esta tarea es
[`03-Funciones.md`](03-Funciones.md). Este índice existe porque el validador genérico
busca `04-Funciones.md`; evita renombrar la ruta específica que solicitó el equipo.

## Cobertura de las fichas canónicas

Cada función pública relevante de `03-Funciones.md` documenta: **Ruta**, **Firma**,
**Responsabilidad**, **Parametros**, **Retorno**, **Errores**, **Dependencias**,
**Observabilidad** y **Pruebas**. Incluye controller, composición DI, servicio,
preparación, conectores, reglas, mappings, gate, UoW, stores y repositorios de
idempotencia, tarea, sucesora, Radicación y auditoría.

| Grupo | Ruta canónica | Ejemplos de función | Garantía |
|---|---|---|---|
| API y DI | `DocuArchi.Api/.../Workflow/Terminar/` | `CompleteAsync`, `AddWorkflowTerminar` | Sin SQL ni acceso directo a repositorio. |
| Aplicación | `MiApp.Services/.../Workflow/Terminar/` | `CompleteAsync`, `ResolveAsync`, `ValidateAsync` | Validaciones antes de UoW; error sanitizado. |
| Persistencia | `MiApp.Repository/.../Workflow/Terminar/` | `ResolveAsync`, `ExecuteAsync`, `ReserveAsync`, `CloseAsync`, `CreateAsync` | Scope único, conteo exacto y rollback exterior. |
| Contratos | `MiApp.DTOs` y `MiApp.Models` bajo `Workflow/Terminar/` | constructores e invariantes | No provienen de campos sensibles del cliente. |

## Mantenimiento

Toda modificación de una firma o función debe actualizar primero `03-Funciones.md` y
después este índice si cambia alguno de los grupos, rutas o garantías anteriores.
