## Why

Las acciones persistentes de Consulta Previa todavía buscan origen/destino y actualizan expediente sobre `rad_gestion`, aunque SCRUM-491 ya resuelve la tabla e identidad documental real. Las verificaciones de duplicados están fuera de la transacción y el rollback pierde sus fallos secundarios; corregir sólo listado/detalle en SCRUM-492 no corrige estas escrituras.

## What Changes

- Adoptar resolución documental compartida para ambos extremos de anexar expediente y relacionar radicados.
- Revalidar identidad/expediente bajo los recursos de la escritura y limitar cambios y conteos al ámbito acreditado.
- Conservar confirmación, agrega/remplaza, tipos, permisos, contratos y consumidores existentes; diagnosticar causa primaria y secundarios de forma segura.
- Acreditar transacciones, compatibilidad HTTP Production e integración real con fixtures propios y MySQL local.

## Capabilities

### New Capabilities
- `jira-scrum-493`: garantías de identidad, atomicidad y aceptación de las acciones existentes corregidas por BE-03.

### Modified Capabilities
- `jira-scrum-354`: reemplazar el requisito que fija validación en rad_gestion por identidad documental persistida, conservando sus escenarios originales de acciones.

## Impact

- MiApp.Models: contexto interno aditivo de identidades de acción; sin DTOs públicos nuevos.
- MiApp.Repository: lecturas de acción, actualización de expediente, vínculos y transacción.
- MiApp.Services: validación/orquestación y proyección compatible del diagnóstico de acciones.
- DocuArchi.Api: fronteras de los dos POST y pruebas de composición; DI sólo modular si requiere cambios.
- DocuArchiCore: pruebas, E2E, documentación y coordinación. MiApp.DTOs sólo trazabilidad; Abstractions y Web sin cambios.

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-493. Dependencia SCRUM-491 finalizada. Referencias: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`. Los HEAD actuales se registran en la evidencia propia, pues el contexto global conserva una captura histórica.

La implementación React está fuera del alcance. No hay APIs nuevas, migración de datos históricos, implementación de copia SCRUM-494 ni aprobación E2E heredada de SCRUM-492. Este refinamiento describe trabajo por ejecutar; no lo declara implementado.
