# SCRUM-221 - Implementacion Validacion Ownership Workflow Delete StorageEngine

## Objetivo
Implementar validacion de ownership para `SourceModule=WORKFLOW` en delete documental usando como fuente de verdad la tabla real del gabinete, preservando comportamiento de `GD_PRODUCCION`.

## Alcance
- Soporte `WORKFLOW` en `DeleteSourceModuleCatalog`.
- Rama WORKFLOW en `DeleteOwnershipRule`.
- Consulta de master delete por gabinete.
- Consulta de propietario por `ID` en gabinete.
- Comparación `login` claim vs propietario (case-insensitive).

## No alcance
- Cambios de contrato endpoint delete.
- Cambios de semántica en `DeleteWorkflowStateRule`.
- Side-effects DB en fase de validación.

## Rutas de implementación

### MiApp.Services
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteOwnershipRule.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`

### MiApp.Repository
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`

### Tests (DocuArchiCore)
- `tests/TramiteDiasVencimiento.Tests/DeleteOwnershipRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`

## Flujo de decisión (WORKFLOW)
1. Normalizar `sourceModule`.
2. Si no es WORKFLOW, aplicar lógica existente por módulo.
3. Si el snapshot marca relacion workflow funcional, permitir en ownership cuando corresponda y delegar el bloqueo de relacion/reemplazo a `DeleteWorkflowStateRule`.
4. Verificar `MASTER_ELIMINAR_REGISTRO` por usuario+gabinete.
5. Si master=1 => allow.
6. Resolver `login` actual desde claim `login`.
7. Resolver propietario desde `<gabinete>.USER` por `ID=idAlmacen`.
8. Si login==owner => allow.
9. En caso contrario => block `DELETE_FORBIDDEN_OWNER`.

## Prioridad de ejecución (índice)
- Se mantiene el orden del pipeline por `Order`.
- `DeleteOwnershipRule` (`Order=30`) se ejecuta antes de `DeleteWorkflowStateRule` (`Order=40`).
- Control anti-ambigüedad aplicado: la relacion workflow funcional queda centralizada en la regla workflow.

## Fuente de verdad
- `permisos_usuarios_gabinetes.MASTER_ELIMINAR_REGISTRO`
- `<gabinete>.USER`

No permitido como fuente de verdad de ownership WORKFLOW:
- `logdocuarchi`

## Seguridad
- Validación de `nombreGabinete` con regex de identificador SQL antes de `TableName` dinámico.
- Acceso DB con `DapperCrudEngine + QueryOptions`.
- Sin SQL concatenado inseguro.
