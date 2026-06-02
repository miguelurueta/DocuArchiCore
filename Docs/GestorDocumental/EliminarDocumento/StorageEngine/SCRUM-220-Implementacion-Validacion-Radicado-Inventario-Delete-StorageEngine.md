# SCRUM-220 - Implementacion Validacion Radicado Inventario Delete StorageEngine

## Objetivo
Implementar una nueva restriccion de eliminacion documental para `GD_PRODUCCION` que bloquee cuando el documento del gabinete esta relacionado a inventario con radicado, preservando el comportamiento de reglas existentes y sin side-effects en fase de validacion.

## Alcance funcional
- Aplica solo a `SourceModule = GD_PRODUCCION`.
- No aplica a otros modulos.
- No modifica contratos HTTP existentes.
- No ejecuta `UPDATE/INSERT/DELETE` en la fase de restricciones.

## Componentes implementados

### Nueva regla
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteRadicadoInventarioRule.cs`
  - `Order = 45`
  - `Code = DELETE_RADICADO_INVENTORY_BLOCKED`

### Provider (extension)
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
  - `HasMasterDeleteByGabineteAsync(...)`
  - `GetInventarioIdByDocumentAsync(...)`
  - `GetRadicadoByInventarioIdAsync(...)`

### Repository (extension)
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
  - `HasMasterDeleteByGabineteAsync(...)`
  - `GetInventarioIdByDocumentAsync(...)`
  - `GetRadicadoByInventarioIdAsync(...)`

### API wiring
- `DocuArchi.Api/Program.cs`
  - Registro DI de `DeleteRadicadoInventarioRule`.

### UseCase mapping
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`
  - `DELETE_RADICADO_INVENTORY_BLOCKED -> meta.status = business`.

## Flujo de decision de la regla
1. Si `context` o `context.Snapshot` es nulo: `Allow()`.
2. Si `SourceModule` no es `GD_PRODUCCION`: `Allow()`.
3. Si el snapshot trae relacion workflow funcional resuelta por SCRUM-238: `Allow()` para evitar ambiguedad con `DeleteWorkflowStateRule`.
4. Consultar `MASTER_ELIMINAR_REGISTRO` por `usuarioId + nombreGabinete`.
5. Si tiene master delete: `Allow()`.
6. Consultar `ID_INVENTARIO_DOCUMENTAL` en tabla del gabinete por `ID = idAlmacen`.
7. Si inventario es nulo o `<= 0`: `Allow()`.
8. Consultar `RADICADO_DOCUMENTO` en `registro_producion_documental` por `ID_REGISTRO_PRODUCION_DOCUMENTAL = idInventario`.
9. Si `RADICADO_DOCUMENTO` tiene valor: `Block(DELETE_RADICADO_INVENTORY_BLOCKED)`.
10. Si no tiene valor: `Allow()`.

## Fuentes de verdad y compatibilidad
- `permisos_usuarios_gabinetes.MASTER_ELIMINAR_REGISTRO`
- `<gabinete>.ID_INVENTARIO_DOCUMENTAL`
- `registro_producion_documental.RADICADO_DOCUMENTO`

Reglas de compatibilidad:
- `DeleteOwnershipRule`: sin cambios de semantica.
- `DeleteWorkflowStateRule`: sigue siendo la responsable del bloqueo por relacion workflow funcional, no por `logdocuarchi.ID_TAREA_WF` solamente.
- `DeleteExpedienteStateRule`: sin cambios.
- `DeleteSignedDocumentRule` y `DeleteSignedVersionsRule`: sin cambios.

## Seguridad tecnica
- Validacion de `nombreGabinete` con regex de identificador SQL antes de usar como `TableName`.
- Acceso DB usando `DapperCrudEngine + QueryOptions`.
- Sin SQL concatenado inseguro.
- Fase de validacion read-only.

## Documentacion relacionada
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md` (actualizada con detalle de la regla).
