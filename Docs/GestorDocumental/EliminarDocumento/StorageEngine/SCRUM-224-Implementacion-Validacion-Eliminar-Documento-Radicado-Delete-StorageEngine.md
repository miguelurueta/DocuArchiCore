# SCRUM-224 - Implementación Validación Eliminar Documento Radicado (StorageEngine)

## Objetivo

Agregar una validación read-only en el pipeline de eliminación para detectar relación legacy entre:

- `registro_producion_documental`
- `ra_pro_relacion_rad_interno`

sin generar side effects durante la etapa de reglas.

## Componentes actualizados

### Regla nueva

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteProductionRadicadoRule.cs`
  - `Order = 27`
  - `Code = DELETE_PRODUCCION_RADICADO_RELATED`
  - política: `allow` con enriquecimiento de snapshot; bloqueo solo ante error técnico de validación.

### Snapshot extendido

- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteSnapshot.cs`
  - `HasProduccionRecord`
  - `ProduccionRecordId`
  - `HasRadicadoRelacion`
  - `RadicadoRelacionado`

### Provider extendido

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
  - `ResolveProductionRadicadoStateAsync(...)`
  - `StorageProductionRadicadoRestrictionState`

### Repository extendido

- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
  - `GetProduccionRecordIdByDocumentoGabineteAsync(...)`
  - `GetRadicadoByProduccionRecordIdAsync(...)`

### DI

- `DocuArchi.Api/Program.cs`
  - registro de `DeleteProductionRadicadoRule` dentro de `IStorageDeleteRestriction`.

## Flujo funcional

1. `DeleteDocumentExistsRule` resuelve snapshot base.
2. `DeleteSharedDocumentRule` (`Order 25`) enriquece estado de compartidos.
3. `DeleteProductionRadicadoRule` (`Order 27`) consulta producción/radicado y enriquece snapshot.
4. Continúa flujo normal con reglas por módulo (`Order >= 30`).

## Consultas de validación (read-only)

1. Producción por documento+gabinete:
   - tabla: `registro_producion_documental`
   - filtros:
     - `ID_DOCUMENTO_DOCUARCHI_ALMACEN = idAlmacen`
     - `NOMBRE_GABINETE = nombreGabinete`
   - columna: `ID_REGISTRO_PRODUCION_DOCUMENTAL`

2. Radicado por id producción:
   - tabla: `ra_pro_relacion_rad_interno`
   - filtro:
     - `registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL = idRegistroProduccion`
   - columna: `RADICADO`

## Reutilización aplicada

- Se reutiliza arquitectura existente:
  - `StorageDeleteRestrictionPipeline`
  - `IStorageDeleteRestrictionDataProvider`
  - `IStorageDeleteLookupRepository`
  - `StorageDeleteSnapshot`
- No se crea stack paralelo de validación.
- No se altera semántica de reglas existentes.

## No ambigüedad con restricciones existentes

- `DeleteProductionRadicadoRule` no bloquea por estado de radicado en esta iteración.
- No reemplaza causal de:
  - ownership (`DeleteOwnershipRule`)
  - workflow (`DeleteWorkflowStateRule`)
  - firma (`DeleteSignedDocumentRule`, `DeleteSignedVersionsRule`)
- Precedencia explícita:
  - globales de integridad/estado: `10, 20, 25, 27`
  - reglas por módulo/permisos: `30, 35, 40, ...`

## Frontera de side effects

En SCRUM-224 no se ejecuta:

- `UPDATE registro_producion_documental`
- `INSERT/DELETE` en tablas de negocio
- cambios físicos de archivos

La validación solo consulta y marca estado en snapshot.
