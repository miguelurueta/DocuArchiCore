## Why

Los consumidores de Radicación necesitan resolver la tabla de una plantilla y la identidad de un documento sin asumir rad_gestion, reemplazar históricos por la predeterminada vigente ni confiar únicamente en la tabla declarada por el registro general. El precedente de relacionados del alta contrasta índice/fila, pero está acoplado al repositorio de escritura y no contrasta la tabla con la configuración de la plantilla.

SCRUM-496 entregó el selector operativo por dirección. SCRUM-491 lo reutiliza y entrega la capacidad interna compartida para SCRUM-492..495.

## What Changes

- Separar resolución de tabla por ID explícito, identidad persistida y selección operativa delegada a SCRUM-496.
- Validar tabla/plantilla/contexto e identidad completa; distinguir ausencia, ambigüedad, huérfana, inconsistencia y fallo técnico.
- Conservar conexión/transacción, bloqueos y causa disponible; declarar la cancelación realmente soportada.
- Añadir contratos internos Models, repositorio Radicador, servicio Radicación y DI modular, con pruebas y documentación propias.

## Capabilities

### New Capabilities

- `jira-scrum-491`: resolución documental interna compartida por configuración e identidad persistida.

### Modified Capabilities

- Ninguna API pública se crea ni modifica por este refinamiento. La adopción de consultas, acciones, copia y autocomplete corresponde a SCRUM-492..495.

## Impact

- MiApp.Models: contratos internos; sin DTO público ni DDL.
- MiApp.Repository: Repositorio/Radicador/ResolucionDocumental/.
- MiApp.Services: Service/Radicacion/ResolucionDocumental/.
- DocuArchi.Api: composición modular de Consulta Previa, sin endpoint nuevo.
- DocuArchiCore: pruebas/OpenSpec y Docs/Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/.
- MiApp.DTOs: trazabilidad; Abstractions y Web: sin cambio.

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-491. Fuente funcional: Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-01-resolucion-documental-compartida.md.

Referencias: openspec/context/multi-repo-context.md, openspec/context/OPSXJ_BACKEND_RULES.md y las normas LEG/ERR/DOC enlazadas en design.md. No incluye el incidente del PDF grande. Este refinamiento no acredita implementación, pruebas runtime ni aprobación arquitectónica del código.
