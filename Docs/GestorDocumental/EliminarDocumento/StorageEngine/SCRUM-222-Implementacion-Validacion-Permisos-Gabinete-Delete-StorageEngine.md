# SCRUM-222 - Implementacion Validacion Permisos Gabinete Delete StorageEngine

## Objetivo

Implementar autorizacion de eliminacion para `SourceModule=DA_CONSULTA_LIBRE` con politica legacy:

- prioridad de permiso por grupo,
- fallback a permiso de usuario solo si no existe fila de grupo,
- ausencia total de filas de permisos = bloqueo explicito.

## Componentes modificados

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocuarchiGabinetePermissionRule.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteOwnershipRule.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageGabineteDeletePermission.cs`
- `DocuArchi.Api/Program.cs`

## Flujo funcional

1. Validar `SourceModule` en catálogo oficial.
2. Si módulo no es `DA_CONSULTA_LIBRE`, la regla nueva no aplica (`Allow`).
3. Resolver `IdUsuarioDa` desde claim JWT.
4. Resolver grupo DocuArchi (`relacion_usu_grup`) por `USUARIOS_DA_Clave_Usuario`.
5. Consultar permiso grupo en `permisos_grupos_gabinetes`.
6. Si existe fila de grupo, usarla como decisión final.
7. Si no existe fila de grupo, consultar `permisos_usuarios_gabinetes`.
8. Evaluar `MASTER_ELIMINAR_REGISTRO` o `ELIMINAR_REGISTRO` para permitir.
9. Si no hay filas en grupo y usuario, bloquear.

## Criterios de compatibilidad

- `GD_PRODUCCION`: sin cambios de semántica.
- `WORKFLOW`: sin cambios de semántica.
- `DeleteWorkflowStateRule`: sin cambios.
- Contratos API y `AppResponses`: sin cambios.

## Orden y anti-ambiguedad

- Nueva regla: `Order = 35`.
- Ownership actual: `Order = 30`.
- Workflow state: `Order = 40`.
- `DeleteOwnershipRule` retorna `Allow` para `DA_CONSULTA_LIBRE` para evitar doble causal de bloqueo.

## Seguridad de datos

- Accesos DB nuevos por `DapperCrudEngine + QueryOptions`.
- `nombreGabinete` validado con regex `^[A-Za-z0-9_]+$` antes de uso dinámico.
- Lectura de columnas minima para permisos (`ELIMINAR_REGISTRO`, `MASTER_ELIMINAR_REGISTRO`).
