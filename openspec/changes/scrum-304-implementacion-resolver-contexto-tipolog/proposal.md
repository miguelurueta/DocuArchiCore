## Why

SCRUM-303 dejo el endpoint de tipologias documentales operando con los contextos canonicos `PRODUCCION`, `RADICACION`, `WORKFLOW`, `TRD_SERIE`, `TRD_SUBSERIE` y `MIGRACION`, pero `RADICACION` y `WORKFLOW` dependen hoy de recibir `IdTipoTramite` explicito.

Ese supuesto no cubre radicados externos ni integraciones: hay tramites que no nacen en la plantilla de radicacion y deben resolverse desde workflow, relaciones externas, cache SII o expediente. El cambio debe cerrar esa brecha sin romper el contrato publico actual `AppResponses<List<ResponseDropdownDto>>`.

## What Changes

- Extender el request de tipologias para admitir datos de resolucion externa: `IdTareaWf`, `IdRutaWf`, `Radicado`, `RadicadoExterno`, `Matricula` y `NombreGabinete`. `NombreRutaWorkflow` queda solo como compatibilidad opcional; frontend no debe enviarlo porque backend lo resuelve desde `rutas_workflow` por `IdRutaWf`.
- Incorporar un resolver de contexto previo al dispatch de tipologias.
- Mantener compatibilidad con consultas directas por `IdTipoTramite`, `IdExpediente`, `IdSerie` e `IdSubSerie`.
- Reutilizar providers/repositorios existentes de almacenamiento documental cuando ya resuelvan expediente externo o SII.
- Refactorizar accesos de datos tocados hacia `DapperCrudEngine + QueryOptions`.
- Centralizar la resolucion y validacion de tablas dinamicas `dat_adic_tar{NombreRutaWorkflow}` y columnas dinamicas antes de construir `QueryOptions`.
- Agregar observabilidad estructurada para fuente de resolucion, contexto final, errores funcionales y conteos.
- Agregar pruebas unitarias/focales y E2E viva opt-in con datos reales.
- Crear documentacion tecnica completa en la ruta de SCRUM-304 y actualizar la documentacion existente afectada por SCRUM-303 y provider RADICACION.

## Capabilities

### New Capabilities
- `jira-scrum-304`: Resolver contexto documental para tipologias externas antes de consultar tipologias.
- `tipologias-context-resolver`: Resolucion de `WORKFLOW`, externos, SII/cache y expediente con fallback controlado a `PRODUCCION`.
- `dynamic-table-query-options`: Pieza reutilizable para tabla dinamica segura compatible con `DapperCrudEngine + QueryOptions`.

### Modified Capabilities
- `tipologias-documentales`: El endpoint actual conserva contrato, pero acepta parametros adicionales y deja de exigir `IdTipoTramite` cuando puede resolverlo por contexto.
- `almacenamiento-documental-provider-radicacion`: Se reutilizan o documentan fuentes de expediente externo/SII para resolver tipologias.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-304
- OpenSpec change path: `openspec/changes/scrum-304-implementacion-resolver-contexto-tipolog/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Backend architecture review standard: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- Repos con implementacion esperada:
  - `DocuArchi.Api`
  - `MiApp.DTOs`
  - `MiApp.Services`
  - `MiApp.Repository`
  - `DocuArchiCore`
- Repo solo condicional:
  - `MiApp.Models`, solo si se requiere modelo compartido; preferir modelos internos privados si no hay contrato cross-repo.

## Non Goals

- No crear endpoint paralelo.
- No cambiar el DTO publico de respuesta.
- No exponer IDs legacy de lista de chequeo.
- No introducir Dapper directo nuevo.
- No convertir E2E en mocks ni pruebas unitarias disfrazadas.
