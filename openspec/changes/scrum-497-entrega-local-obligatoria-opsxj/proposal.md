## Why

SCRUM-490 se integró y validó en copias aisladas mientras los repositorios habituales conservaban código anterior; el frontend terminó consultando una API sin el contrato corregido. El cierre actual finaliza Jira antes de conciliar localmente y admite `completed` con pendientes locales.

## What Changes

- Activar automáticamente una política persistente de entrega local en `orchestrate:new`, sin materializar satélites durante la planificación.
- Añadir un checkpoint reanudable de entrega local para desarrollo y cierre, con respaldo privado, actualización segura y conservación de cambios locales.
- Verificar los siete destinos del catálogo y compilar usando sus referencias habituales; registrar evidencia ligada al contenido efectivo, invalidándola cuando cambia.
- Exigir el checkpoint en el arranque gestionado de API para cambios que adoptan la política, y antes del cierre del SCRUM; exponer pendientes en status.
- **BREAKING**: un archivo remoto integrado con conciliación local pendiente ya no finaliza Jira ni informa una entrega completada.
- Mantener los comandos existentes y la lectura de estados anteriores; ofrecer una operación explícita de reanudación local.

## Capabilities

### New Capabilities

- `opsxj-local-delivery`: destino local obligatorio, conservación de trabajo, comprobación efectiva, reanudación y cierre condicionado.

### Modified Capabilities

Ninguna; el nuevo contrato complementa los estados de integración existentes.

## Impact

- Repositorio modificado: DocuArchiCore (`Tools/jira-open`, pruebas y documentación propia).
- Repositorios hermanos: destinos operativos del catálogo; no se modifica su código productivo como parte de esta implementación.
- Contexto: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`. La reconstrucción limpia y CI conservan sus responsabilidades.
- LEG-01..08 y ERR-01..08: no aplican a código C# o APIs de negocio porque el alcance es tooling CLI. No se alteran contratos HTTP ni se emiten nuevas afirmaciones de cumplimiento de APIs.
