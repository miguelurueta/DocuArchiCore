## Why

Delete StorageEngineV2 elimina el documento y sus registros operativos principales, pero el alcance de Jira SCRUM-251 indica que aun puede quedar una relacion funcional huerfana en `ra_anexos_respuesta` cuando el documento eliminado esta asociado como anexo de respuesta de un radicado.

La eliminacion debe cerrar esa brecha dentro de la misma transaccion de base de datos para mantener atomicidad, rollback y trazabilidad auditable.

## What Changes

- Extender Delete StorageEngineV2 para resolver y limpiar `ra_anexos_respuesta` usando `id_imagen_gabinete = idAlmacen` y `nombre_gabinete = nombreGabinete`.
- Ejecutar la limpieza con `DapperCrudEngine`, `QueryOptions` y la transaccion compartida del coordinador de Delete StorageEngine.
- Reportar filas encontradas/eliminadas y fallos de limpieza en `StorageDeleteMutationReport`.
- Manejar escenarios sin relacion, relacion unica, multiples relaciones, datos inconsistentes y fallo de cleanup con rollback total.
- Actualizar pruebas unitarias, integracion/contract cuando aplique, y documentacion tecnica de StorageEngine.

## Capabilities

### New Capabilities
- jira-scrum-251: Limpieza transaccional de relaciones `ra_anexos_respuesta` durante Delete StorageEngineV2.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-251
- OpenSpec change path: openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Primary implementation repos expected by tests/docs: `MiApp.Repository`, `MiApp.Services`, `MiApp.Models`, `DocuArchi.Api`.
- Coordinator repo role: this repo keeps OpenSpec, tests/documentation references and PR traceability; concrete implementation paths must be confirmed in the satellite repos before code edits.
