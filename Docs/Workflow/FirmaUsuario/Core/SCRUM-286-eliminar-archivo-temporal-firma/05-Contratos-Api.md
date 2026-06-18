# Contratos API

## GET /api/workflow/usuarios/firma-temporal
Controller: `FirmaTemporalUsuarioWorkflowController`
Autenticación: `[Authorize]`
Claims requeridos:
- `defaulaliaswf`
- `IdUsuarioWorkflow`

Response success: `AppResponses<FirmaTemporalUsuarioWorkflowDto?>`

Campos relevantes:
- `FileName`
- `ContentType`
- `RelativePath`
- `UrlTemporal`
- `ExpiresAt`

Compatibilidad: sin cambios en SCRUM-286.

## GET /api/workflow/usuarios/firma-temporal/download/{token}
Controller: `FirmaTemporalUsuarioWorkflowController`
Autenticación: `[Authorize]`
Claims requeridos:
- `IdUsuarioWorkflow`

Response success:
- Binario `image/png`
- `FileDownloadName` del temporal generado

Errores:
- `400`: claim inválido o faltante.
- `404`: token inexistente, vencido, de otro usuario o archivo físico inexistente.

Compatibilidad:
- La descarga sigue siendo reutilizable durante el TTL.
- SCRUM-286 no convierte el token en one-shot.
- SCRUM-286 no cambia Swagger/OpenAPI funcional porque no modifica ruta, método, request ni response.
