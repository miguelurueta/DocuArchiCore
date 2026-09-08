# Criterios De Aceptacion

- Existen los endpoints `anexar-expediente` y `relacionar`.
- Ambos retornan `AppResponses<T>`.
- Ambos exigen `[Authorize]`, `defaulalias`, `usuarioid` y permisos backend.
- Los requests no aceptan controles WebForms.
- Las mutaciones confirmadas son transaccionales.
- Los errores usan `ConsultaPreviaRadicadoErrorCatalog` y `ConsultaPreviaRadicadoErrorResponseFactory`.
- Repository usa `DapperCrudEngine + QueryOptions` para lecturas y conexión transaccional existente para escrituras.
- E2E real valida datos desde `rad_gestion` y genera evidencia JSON.

