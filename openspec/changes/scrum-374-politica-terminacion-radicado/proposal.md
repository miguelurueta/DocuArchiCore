## Why

Radicación necesita que el servidor determine qué terminación puede presentar para cada `idEstadoRadicado`. Hoy esa decisión permanece distribuida en el legado y el cliente no debe reconstruirla a partir de campos administrativos.

Los módulos reutilizables de Workflow/Terminar de los Prompts 01–03 aún no están implementados. Por tanto, este cambio construye el adaptador de lectura y su contrato, pero mantiene la capacidad deshabilitada por defecto hasta que las dependencias Workflow estén disponibles.

## What Changes

- Crear `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`, autenticado y de sólo lectura.
- Resolver en servidor la pertenencia del estado, su plantilla, tipo de trámite y la matriz `util_tipo_modulo_envio` / `requiere_respuesta`.
- Devolver `RadicationCompletionPolicy` sin exponer SQL, aliases, campos internos ni destinos técnicos.
- Establecer una frontera de servicio hacia Workflow/Terminar. Mientras los Prompts 01–03 no estén desplegados, los modos Workflow no se habilitan para usuarios y el modo gestionado falla con un código funcional controlado si se consulta en un ambiente de integración.
- Mantener `CloseRadication` separado: esta API no cierra el radicado ni fabrica una URI de comando.
- Incorporar la documentación técnica, pruebas unitarias/focales y el gate de activación por feature flag.

## Capabilities

### New Capabilities

- `radicacion-termination-policy`: política de lectura autorizada para presentar una sola acción de terminación de Radicación.

### Modified Capabilities

- None.

## Impact

- Repositorios con código: `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Services` y `MiApp.Repository`.
- Repositorio coordinador: `DocuArchiCore` para OpenSpec, documentación y pruebas focales.
- Dependencias de activación: Prompt 01/02 para preview y conectores; Prompt 03 para tarea activa, destino gestionado y comando de terminación.
- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-374
