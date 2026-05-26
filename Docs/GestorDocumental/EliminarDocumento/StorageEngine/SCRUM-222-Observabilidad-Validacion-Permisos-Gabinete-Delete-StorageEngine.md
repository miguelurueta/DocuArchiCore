# SCRUM-222 - Observabilidad Validacion Permisos Gabinete Delete StorageEngine

## Eventos recomendados

### Information

- inicio validacion permisos gabinete (`sourceModule=DA_CONSULTA_LIBRE`)
- grupo DocuArchi resuelto
- fuente de permiso efectiva (`GROUP`, `USER`, `NONE`)
- decision final (`ALLOW` / `DENY`)

### Warning

- claim `IdUsuarioDa` faltante o invalido
- ausencia total de filas de permisos (group/user)
- deny por flags de permiso (`ELIMINAR_REGISTRO=0`, `MASTER_ELIMINAR_REGISTRO=0`)

### Error

- error resolviendo grupo en `RelacionUsuGrupR`
- error consultando permisos de grupo/usuario

## Campos sugeridos

- `requestId`
- `sourceModule`
- `nombreGabinete`
- `idAlmacen`
- `usuarioId`
- `idUsuarioDa`
- `idGrupoDocuarchi`
- `permissionSource`
- `canDeleteByPerm`
- `durationMs`

## Semántica de bloqueo

- Código funcional de autorización: `DELETE_FORBIDDEN_OWNER`
- Mapeo HTTP: `403` (sin cambios de contrato)
