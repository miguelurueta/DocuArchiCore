# Cambios técnicos

| Repo | Ubicación | Pieza | Responsabilidad | Entrada | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | `Models/Radicacion/Terminar` | request interno | Transportar contexto confiable | IDs y alias backend | modelo tipado | No HTTP |
| MiApp.Services | `Service/Radicacion/Terminar` | gateway | Revalidar Workflow y Radicación | contexto interno | resolución tipada | Sólo lectura |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | DI | Componer gateway real y fallback gestionado | servicios modulares | grafo scoped | Sin `Program.cs` |
| DocuArchiCore | `tests`, `Docs`, `openspec` | pruebas/evidencia | Proteger contrato y regresiones | código integrado | pass/fail | Sin código productivo |

No existe diff en DTOs, Repository, Abstractions ni frontend. El gateway depende de
`IWorkflowPreviewAuthorizationService`, `IWorkflowTaskPreviewRepository` e
`IWorkflowRadicacionPreparationRepository`; no contiene SQL ni recibe stores de escritura.

Flujo: validar request interno → resolver identidad única → consultar una tarea seleccionada activa
→ validar propietario efectivo → resolver una relación Radicación única en estado `0` → comparar
`IdEstadoRadicado` → devolver URI de preview o delegar el modo gestionado.
