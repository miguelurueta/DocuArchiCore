## Why

La validacion actual de expediente cerrado/inactivo durante la eliminacion documental consulta el vinculo de expediente con una llave incorrecta.

`idAlmacen` representa el id del documento en el gabinete (`<gabinete>.ID`), pero la tabla `ra_cert_indice_expediente` referencia `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL`.

Esto genera falsos negativos: documentos vinculados a expedientes cerrados pueden pasar el pipeline y eliminarse.

## What Changes

- Corregir la resolucion de expediente para que use el source-of-truth:
  `idAlmacen + nombreGabinete -> registro_producion_documental -> ra_cert_indice_expediente -> expediente_archivo`.
- Bloquear la eliminacion con `DELETE_EXPEDIENTE_BLOCKED` cuando cualquier expediente vinculado tenga `ESTADO_EXPEDIENTE != 1` o `ESTADO_EXPEDIENTE = NULL`.
- Mantener sin cambios el endpoint, el contrato de respuesta, los codigos existentes y el orden del pipeline.
- Mantener data access mediante `DapperCrudEngine` y `QueryOptions`.
- Agregar pruebas focalizadas y regresiones para reglas relacionadas.

## Capabilities

### New Capabilities
- jira-scrum-236: Correccion de validacion de expediente cerrado/inactivo en Delete StorageEngine.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-236
- OpenSpec change path: openspec/changes/scrum-236-correcion-validacion-expediente-eliminar/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Primary components:
  - `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteExpedienteStateRule.cs`
  - `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/`
