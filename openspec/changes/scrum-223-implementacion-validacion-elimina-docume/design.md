## Context

- Jira issue key: `SCRUM-223`
- Jira summary: `IMPLEMENTACION-VALIDACION-ELIMINA-DOCUMENTO-COMPARTIDO`
- Jira URL: `https://contasoftcompany.atlassian.net/browse/SCRUM-223`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

El pipeline de eliminación de documentos en StorageEngine no contempla explícitamente la restricción legacy de “documento compartido” como validación pura. Se requiere incorporar esa validación para detectar relación activa de compartidos sin ejecutar side effects en la etapa de reglas.

## Design Goals

- Implementar `DeleteSharedDocumentRule` como regla de validación no destructiva.
- Mantener compatibilidad total con reglas existentes (`DeleteDocumentExistsRule`, ownership, workflow state, signed rules).
- Definir orden de ejecución sin ambigüedad entre reglas globales y por módulo.
- Extender `StorageDeleteSnapshot` para transportar estado de compartido.
- Reusar `provider/repository` existentes y mantener estándar `DapperCrudEngine + QueryOptions`.
- Actualizar documentación técnica vigente de SCRUM-216 en la ruta oficial.

## Non-Goals

- No ejecutar `UPDATE` en `registro_producion_documental` dentro del pipeline.
- No modificar contrato de endpoint delete ni `AppResponses`.
- No cambiar política actual de módulos permitidos.
- No introducir bloqueos HTTP nuevos por esta regla en esta iteración (solo marcar estado).

## Current Architecture (Baseline)

- Pipeline:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/StorageDeleteRestrictionPipeline.cs`
- Reglas actuales:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/*.cs`
- Provider:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
- Repository:
  - `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
- Snapshot:
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteSnapshot.cs`
- API wiring:
  - `Program.cs`

## Proposed Flow

1. Pipeline ordena reglas por `Order` (comportamiento actual).
2. `DeleteDocumentExistsRule` resuelve snapshot base.
3. Nueva `DeleteSharedDocumentRule` evalúa compartido:
   - Busca relación en `ra_cd_doumentos_gabinete_compartidos` por `ID_IMAGEN + NOMBRE_GABINETE`.
   - Si no hay relación: flags en `false` y `allow`.
   - Si hay relación: valida existencia principal en `ra_cd_documentos_compartidos`.
   - Si principal existe: marca `IsSharedDocumentRecordActive=true` y `allow`.
   - Si principal no existe: marca relación huérfana y `allow`.
4. Reglas siguientes consumen el snapshot sin cambio contractual.

## Rule Priority and Ambiguity Policy

- Tipo de regla: **global** (no dependiente de `SourceModule` en este ticket).
- Prioridad recomendada:
  - Después de `DeleteDocumentExistsRule`.
  - Antes de reglas que evalúan permisos/estado por módulo.
- Criterio de no ambigüedad:
  - La regla no bloquea ni pisa decisiones de ownership/workflow/signed.
  - Solo enriquece snapshot.
  - Si una regla posterior bloquea, prevalece el primer `deny` del pipeline según orden.

## Data Model Extension

Extender `StorageDeleteSnapshot` con:

- `HasSharedDocumentRelation`
- `SharedDocumentRecordId`
- `IsSharedDocumentRecordActive`

Semántica:

- `HasSharedDocumentRelation=true`: existe fila en tabla relación gabinete-compartido.
- `SharedDocumentRecordId`: id de tabla principal de compartido (`0` si no aplica).
- `IsSharedDocumentRecordActive=true`: existe fila principal en `ra_cd_documentos_compartidos`.

## Repository and Provider Design

Nuevos contratos en repository:

- `GetSharedDocumentRecordIdByImageAndGabineteAsync(...)`
- `ExistsSharedDocumentRecordAsync(...)`

Nuevos contratos en provider:

- `ResolveSharedDocumentStateAsync(...)` o resolver inline durante `ResolveSnapshotAsync`.

Reglas:

- `try/catch` controlado.
- logging estructurado.
- sin exposición de stacktrace en response.

## Data Access Rules

- Obligatorio: `DapperCrudEngine` + `QueryOptions`.
- Prohibido: `QueryAsync/ExecuteAsync` directos para este cambio.
- Prohibido: SQL concatenado inseguro.
- `nombreGabinete` validado (`trim` + `^[A-Za-z0-9_]+$`) antes de uso en consultas dinámicas.

## Side Effects Boundary

Esta regla es solo de validación:

- No escritura a BD.
- No cambios de estado funcional fuera del snapshot.
- Cualquier acción de compensación/actualización queda fuera del pipeline.

## Error Handling and Observability

- `Information`: inicio evaluación, relación encontrada, principal activo/inactivo, decisión.
- `Warning`: relación huérfana, datos inconsistentes.
- `Error`: error repository/provider/regla.
- Campos mínimos: `requestId`, `sourceModule`, `nombreGabinete`, `idAlmacen`, `sharedRecordId`, `ruleDecision`, `durationMs`.

## Testing Strategy

- Unit tests de `DeleteSharedDocumentRule`.
- Unit tests de provider/repository para casos de relación/no relación/huérfana/error.
- Test de pipeline para validar orden y coexistencia con reglas existentes.
- Pruebas de no regresión para `GD_PRODUCCION` y reglas por módulo.

## Documentation Outputs

Actualizar obligatoriamente:

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`

Contenido mínimo:

- regla nueva y orden de ejecución,
- política de no side effects,
- matriz de coexistencia con otras restricciones,
- evidencia de pruebas.

## Approach

- Refinar `design/spec/tasks` con requerimientos verificables.
- Implementar en capas (Models, Repository, Provider, Rule, DI, Tests).
- Validar con `openspec validate scrum-223-implementacion-validacion-elimina-docume`.
