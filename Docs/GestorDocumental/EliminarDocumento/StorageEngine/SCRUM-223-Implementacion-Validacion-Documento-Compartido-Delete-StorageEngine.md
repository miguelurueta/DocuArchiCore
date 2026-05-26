# SCRUM-223 - Implementación Validación Documento Compartido (Delete StorageEngine)

## Objetivo

Implementar la restricción de documento compartido como validación pura en el pipeline de eliminación, sin side effects.

## Archivos impactados

- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteSnapshot.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSharedDocumentRule.cs`
- `DocuArchi.Api/Program.cs`

## Regla nueva

- `DeleteSharedDocumentRule`
- `Order = 25`
- `Code = DELETE_SHARED_ACTIVE`
- Comportamiento: permite paso y enriquece `Snapshot`; no bloquea por relación compartida activa en esta etapa.

## Resolución funcional

1. Busca relación en `ra_cd_doumentos_gabinete_compartidos` por:
- `ID_IMAGEN = idAlmacen`
- `NOMBRE_GABINETE = nombreGabinete`

2. Si existe relación, valida principal en `ra_cd_documentos_compartidos` por:
- `ID_RA_CD_DOCUMENTOS_COMPARTIDOS = sharedRecordId`

3. Actualiza snapshot con:
- `HasSharedDocumentRelation`
- `SharedDocumentRecordId`
- `IsSharedDocumentRecordActive`

## Frontera de seguridad y arquitectura

- Sin `UPDATE/INSERT/DELETE` en validación.
- Uso de `DapperCrudEngine + QueryOptions`.
- Validaciones defensivas de `idAlmacen`, `nombreGabinete`, `defaultDbAlias`.
- `try/catch` controlado en provider/repository/rule.

## Coexistencia con reglas vigentes

- No modifica semántica de:
  - `DeleteOwnershipRule`
  - `DeleteWorkflowStateRule`
  - `DeleteSignedDocumentRule`
  - `DeleteSignedVersionsRule`
- Mantiene precedencia por `Order`.

## Referencias de documentación base actualizada

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`
