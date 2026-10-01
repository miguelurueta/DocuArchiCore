# Inventario técnico

Repositorios impactados:

- `MiApp.Models`: operación y resultado neutral.
- `MiApp.DTOs`: respuesta aditiva.
- `MiApp.Repository`: metadata final, creación neutral, auditoría, idempotencia y outbox.
- `MiApp.Services`: preparación, clasificación y ejecución Final.
- `DocuArchi.Api`: controller y composición DI.
- `DocuArchiCore`: pruebas, OpenSpec, documentación y E2E.

Referencia legado: `D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/ClassWorkflow.vb`, función `EnviaTareaFInalWorflowArchivaRespuesta`. La evidencia relevante actualiza el estado abierto e inserta el estado final con el mismo id de tarea.

Runner vivo: `Tools/e2e-agent/run-scrum379-real.ps1`. El inventario lo descubre con `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-379 --format json`.

