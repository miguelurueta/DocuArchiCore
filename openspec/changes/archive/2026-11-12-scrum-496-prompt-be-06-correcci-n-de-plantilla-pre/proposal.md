## Why

El selector de plantilla predeterminada consulta únicamente `util_default_radicado=1`, ordena por ID descendente y devuelve una fila. Con una plantilla entrante y otra saliente puede elegir la dirección equivocada; tampoco detecta dos activas de la misma dirección. Diez servicios consumen esa selección y tres convierten su fallo en éxito vacío.

SCRUM-496 corrige esa selección en el flujo entrante existente y entrega el contrato interno que después reutilizará SCRUM-491. El refinamiento describe una implementación pendiente; no acredita corrección ni despliegue.

## What Changes

- Resolver una única plantilla activa de la dirección solicitada internamente y comprobar su marca default. Rechazar cero o varias activas, marca incoherente, dirección desconocida y metadata inválida.
- Adaptar los diez consumidores de BE-06 y sus once combinaciones HTTP sin agregar parámetros públicos, cambiar DTOs de transporte ni exigir cambios React.
- Conservar contexto autenticado, identidad documental, vacío legítimo y autorización; propagar los errores del selector con diagnóstico seguro y correlación.
- Revalidar en la conexión/transacción del alta antes de consumir consecutivos o escribir. Conservar exclusión de activo, rollback y compensación de pendientes/Workflow.
- Entregar a SCRUM-491 el selector único, sus contratos internos, DI y garantías de transacción. La resolución por ID explícito e históricos corresponde a BE-01.
- Exigir pruebas PD-01..10 y E2E-PD-01..14, compatibilidad HTTP y documentación propia de SCRUM-496 con evidencia local.

## Capabilities

### New Capabilities

- `jira-scrum-496`: selección operativa de plantilla activa por dirección, integración compatible en el flujo entrante y garantías observables de error, identidad y transacción.

### Modified Capabilities

Ninguna especificación existente se modifica en este refinamiento. Se conserva el identificador de capacidad generado para el ticket y se reemplaza su contenido genérico por requisitos funcionales verificables.

## Impact

- Jira: [SCRUM-496](https://contasoftcompany.atlassian.net/browse/SCRUM-496). Fuente funcional: [BE-06](../../../Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-06-correccion-plantilla-predeterminada.md), política 7.1 y auditoría allí enlazadas.
- `MiApp.Repository`: selector, diagnóstico y revalidación transaccional del alta.
- `MiApp.Services`: diez consumidores, propagación y proyección segura de errores.
- `MiApp.Models`: contrato interno de dirección, sin cambio de esquema persistido.
- `DocuArchi.Api`: composición modular y fronteras HTTP afectadas por propagación/correlación.
- `MiApp.DTOs`: inspección de compatibilidad; reutilizar contratos existentes, sin cambios públicos previstos.
- `DocuArchiCore`: OpenSpec, pruebas, runners existentes y documentación técnica en `Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/`.
- Contexto y reglas: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- Normas de implementación y traspasos: `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` (LEG-01..08), `REGLA-DIAGNOSTICO-ERRORES-API.md` (ERR-01..08) y `REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` (DOC-01..08), dentro de `Docs/Architecture/Core/`.

Quedan fuera la administración/activación de plantillas, migración de datos, flujo saliente completo, BE-01..05, nuevas rutas HTTP y cambios frontend. No se ejecutan CI, workflows, pruebas live ni publicación como parte del refinamiento.
