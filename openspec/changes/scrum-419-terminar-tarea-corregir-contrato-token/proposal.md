## Why

`GET /api/workflow/tareas/{idTarea}/transiciones` publica `tokenVersion` como un hash SHA-256 hexadecimal, mientras `POST /api/workflow/tareas/{idTarea}/terminaciones` exige un `long` y lo compara con el `StateId` activo. El valor del preview no puede reutilizarse en la ejecución y rompe el contrato preview → confirmación.

## What Changes

- Cambiar `WorkflowTransitionPreviewDto.TokenVersion` de `string` a `long`.
- Publicar exactamente el `StateId` positivo de la tarea activa seleccionada.
- Retirar el hash SHA-256 usado exclusivamente como `tokenVersion` del preview.
- Preservar sin reinterpretación el contrato, la revalidación y el bloqueo transaccional del POST.
- Confirmar por regresión que la política de Radicación y `WorkflowManagedDestination` mantienen el mismo `StateId` numérico.
- Corregir el hallazgo bloqueante de la E2E real: `USUARIORESPONSABLE` debe leer el responsable interno desde la columna física histórica `Destinatario_Externo_id_Dest_Ext`, sin fallback por colisión de identificadores.
- Actualizar OpenAPI, pruebas contractuales, continuidad preview → ejecución y documentación canónica.

## Capabilities

### Modified Capabilities

- `jira-scrum-419`: unifica la versión de concurrencia entre preview, política y terminación de Workflow.

### New Capabilities

- None.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-419
- Cambio incompatible y deliberado del response del preview: `tokenVersion` pasa de string hexadecimal a número JSON.
- Repos con cambio productivo esperado: `MiApp.DTOs`, `MiApp.Services` y `MiApp.Repository`.
- Repo coordinador: pruebas, OpenAPI/E2E, documentación y evidencia en `DocuArchiCore`.
- `MiApp.Models` y `DocuArchi.Api`: revisión/regresión. `MiApp.Repository` cambia por evidencia real reproducible del destino responsable incorrecto.
- No se modifica frontend: la auditoría inicial no encontró un consumidor funcional productivo.
- Reglas: `openspec/context/OPSXJ_BACKEND_RULES.md`.
