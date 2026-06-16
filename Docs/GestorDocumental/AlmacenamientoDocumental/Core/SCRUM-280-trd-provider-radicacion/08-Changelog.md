# Changelog

## SCRUM-280

### Agregado

- `RadicacionCabinetIndexProvider`.
- Registro DI del provider en `AddStorageEngine(...)`.
- Tests unitarios focales del provider RADICACION.
- Test DI para validar registro del provider.
- Documentacion tecnica del cambio.

### Modificado

- `CabinetIndexProviderExecutionContext` agrega `DefaultDbAlias`.
- `CabinetIndexProviderExecutionContextBuilder` propaga `DefaultDbAlias`.

### Sin cambios

- Controllers.
- DTOs publicos.
- Swagger.
- SQL.
- Repositories.
- `Program.cs`.
- Contratos HTTP/JSON.

