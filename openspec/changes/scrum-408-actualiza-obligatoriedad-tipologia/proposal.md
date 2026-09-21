## Why

SCRUM-393 incorporo la politica global de obligatoriedad, las banderas `Obligatorio`/`Unico` y el contrato V2 del endpoint existente de Tipologias Documentales. La implementacion conserva, sin embargo, dos ambiguedades: cualquier `idTareaWf` puede activar resolucion Workflow aunque el consumidor declare `RADICACION`, y una Radicacion V2 sin direccion se interpreta silenciosamente como entrante.

SCRUM-408 actualiza quirurgicamente esa capacidad. Separa el contexto funcional consumidor, la direccion documental y la clave de resolucion; agrega `GESTION_RESPUESTA` como contexto explicito; y reemplaza las reglas centrales crecientes por estrategias registradas, sin reimplementar ni alterar la obligatoriedad entregada por SCRUM-393.

## What Changes

- Mantener sin cambios de forma el contrato V1 y el objeto V2 de SCRUM-393.
- Hacer `contexto` autoritativo: los identificadores Workflow no cambian el contexto declarado.
- Exigir direccion canonica en `RADICACION` V2 y rechazar ausencia o valor invalido con `400` sanitizado.
- Preservar la resolucion Workflow de SCRUM-304/SCRUM-309, incluida la ruta opcional y verificable desde la tarea.
- Incorporar `GESTION_RESPUESTA` como contexto publico propio, reutilizando la resolucion interna por tarea/ruta sin exponerlo como alias de Workflow.
- Seleccionar validacion y resolucion mediante estrategias registradas por DI modular.
- Conservar `PRODUCCION`, `TRD_SERIE`, `TRD_SUBSERIE` y `MIGRACION` sin regresiones.
- Actualizar pruebas, E2E live, OpenAPI y la documentacion canonica de SCRUM-393, ademas de crear la trazabilidad especifica de SCRUM-408.

## Capabilities

### New Capabilities

- `tipologias-contextos-explicitos`: seleccion autoritativa y extensible del contexto consumidor.
- `tipologias-gestion-respuesta`: resolucion explicita de tipologias para Gestion Respuesta.

### Modified Capabilities

- `jira-scrum-408`: trazabilidad del cambio con Jira SCRUM-408.
- `tipologias-obligatoriedad-scrum-393`: validacion de direccion y resolucion de contexto sin modificar su contrato V2.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-408
- Antecedente funcional: `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-393-obligatoriedad-tipologias-documentales/`.
- Fuente de requisitos: `Docs/Architecture/GestorDocumental/TipologiasDocumentales/Core/contextos-explicitos-extensibles/`.
- Contexto multi-repo: `openspec/context/multi-repo-context.md`.
- Reglas backend: `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Repos con implementacion prevista: `MiApp.Services`, `DocuArchi.Api` y `DocuArchiCore`.
- `MiApp.DTOs` solo cambia si la implementacion demuestra una necesidad contractual; no se agregan campos especulativos.
- `MiApp.Repository` solo cambia si la evidencia demuestra que los providers actuales no bastan.
- Fuera de alcance: almacenamiento documental, terminacion Workflow y cambios de tablas/modelos persistentes.
