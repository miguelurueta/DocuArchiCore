## Context

- Jira issue key: `SCRUM-224`
- Jira summary: `IMPLEMENTACION-VALIDACION-ELIMINAR-DOCUMETO-RADICADO`
- Jira URL: `https://contasoftcompany.atlassian.net/browse/SCRUM-224`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

El pipeline de restricciones de eliminacion no tiene una regla explicita para detectar relacion entre documento en gabinete y registro de produccion/radicado interno usando el patron legacy, sin introducir escrituras en etapa de validacion.

Se requiere extender el flujo de `SCRUM-216` para consultar de forma read-only:

- `registro_producion_documental` por `(ID_DOCUMENTO_DOCUARCHI_ALMACEN, NOMBRE_GABINETE)`.
- `ra_pro_relacion_rad_interno` por `registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL`.

## Design Goals

- Agregar `DeleteProductionRadicadoRule` como validacion no destructiva.
- Mantener compatibilidad total con reglas ya implementadas.
- Evitar ambiguedad entre reglas globales y reglas condicionadas por modulo.
- Extender `StorageDeleteSnapshot` para transportar estado de produccion/radicado.
- Reusar `Repository + Provider + Pipeline` existentes.
- Actualizar documentacion tecnica obligatoria en ruta StorageEngine.

## Non-Goals

- No ejecutar `UPDATE registro_producion_documental` en validacion.
- No cambiar contrato del endpoint delete ni `AppResponses`.
- No modificar politica de modulos permitidos.
- No reemplazar reglas existentes; solo complementar con una nueva.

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
- DI API:
  - `DocuArchi.Api/Program.cs`

## Legacy-to-New Translation

Legacy:

1. Busca `ID_REGISTRO_PRODUCION_DOCUMENTAL` por documento+gabinete.
2. Si existe, busca `RADICADO` relacionado.
3. Si existe radicado, legacy marca `ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1`.

Nueva traduccion en SCRUM-224:

1. Ejecutar pasos 1 y 2 solo lectura.
2. No ejecutar paso 3 en validacion.
3. Persistir el resultado en `Snapshot` para decisiones posteriores.

## Proposed Flow

1. `DeleteDocumentExistsRule` garantiza snapshot base.
2. `DeleteProductionRadicadoRule` evalua relacion produccion/radicado:
   - Sin registro de produccion: `allow`.
   - Con produccion y sin radicado: `allow`.
   - Con produccion y con radicado: `allow` + flags en snapshot.
3. Reglas posteriores mantienen su semantica original.

## Rule Priority and Ambiguity Policy

- Tipo de regla: **global**.
- Orden recomendado:
  - Despues de `DeleteDocumentExistsRule`.
  - Antes de reglas por modulo (`SourceModule`) y antes de reglas finales de consistencia.
- Politica de precedencia:
  - Reglas globales de integridad base primero.
  - Reglas por modulo despues.
  - Primer `deny` del pipeline prevalece por `Order`.
- Esta regla no debe emitir `deny` funcional por estado de radicado en este ticket.

## Data Model Extension

Extender `StorageDeleteSnapshot` con:

- `HasProduccionRecord`
- `ProduccionRecordId`
- `HasRadicadoRelacion`
- `RadicadoRelacionado`

Semantica:

- `HasProduccionRecord=true` solo si existe fila en `registro_producion_documental`.
- `ProduccionRecordId=0` cuando no existe.
- `HasRadicadoRelacion=true` solo si existe relacion en `ra_pro_relacion_rad_interno`.
- `RadicadoRelacionado` se normaliza con `Trim()`.

## Repository and Provider Design

Nuevos metodos en repository:

- `GetProduccionRecordIdByDocumentoGabineteAsync(...)`
- `GetRadicadoByProduccionRecordIdAsync(...)`

Nuevos metodos en provider:

- Resolver estado de produccion/radicado y mapearlo al snapshot.

Reglas:

- `try/catch` controlado.
- Logging estructurado.
- Sin exponer stacktrace a respuesta API.

## Data Access Rules

- Obligatorio: `DapperCrudEngine + QueryOptions`.
- Prohibido: acceso SQL manual inseguro.
- `nombreGabinete` debe validarse antes de uso dinamico.

## Side-Effects Boundary

Etapa de restricciones = validacion pura:

- Sin `INSERT/UPDATE/DELETE`.
- Sin side effects en filesystem.
- Sin compensaciones.

## Compatibility with Existing Restrictions

- No alterar `DeleteOwnershipRule`.
- No alterar `DeleteWorkflowStateRule`.
- No alterar reglas de firma/versiones.
- No alterar contratos de `EliminarDocumentoUseCase`.

## Observability

Information:

- inicio evaluacion produccion/radicado
- produccion encontrada/no encontrada
- radicado relacionado encontrado/no encontrado

Warning:

- inconsistencia de datos (id produccion invalido, radicado vacio con bandera true)

Error:

- error repository/provider/rule

Campos minimos:

- `requestId`, `sourceModule`, `nombreGabinete`, `idAlmacen`
- `produccionRecordId`, `hasProduccionRecord`, `hasRadicadoRelacion`
- `ruleDecision`, `durationMs`

## Testing Strategy

- Unit tests de regla.
- Unit tests de provider/repository.
- Test de orden efectivo en pipeline.
- Prueba de no regresion para reglas existentes.
- Prueba explicita de no side effects en validacion.

## Documentation Outputs

Actualizar obligatoriamente:

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`

Generar documentacion del ticket con la estructura vigente de la carpeta `StorageEngine`:

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-224-Implementacion-Validacion-Eliminar-Documento-Radicado-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-224-Pruebas-Validacion-Eliminar-Documento-Radicado-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-224-Observabilidad-Validacion-Eliminar-Documento-Radicado-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-224-Metadata.md`

Contenido minimo:

- regla nueva y orden de ejecucion
- traduccion legacy -> diseno actual
- frontera sin side effects
- interaccion con otras reglas
- evidencia de pruebas
- matriz de precedencia entre reglas globales y por modulo
- decision explicita de reutilizacion (componentes existentes reutilizados y componentes nuevos)

## Approach

- Refinar `design/spec/tasks` con criterios verificables.
- Implementar por capas (`Models -> Repository -> Provider -> Rule -> DI -> Tests`).
- Validar con `openspec validate scrum-224-implementacion-validacion-eliminar-docum`.
