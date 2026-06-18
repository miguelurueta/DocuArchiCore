# Documento técnico frontend

## Impacto
No hay cambio funcional requerido para frontend.

## Endpoint metadata
Método: `GET`
Ruta: `/api/workflow/usuarios/firma-temporal`
Headers:
- `Authorization: Bearer <jwt>`

Response success: igual a SCRUM-201.

## Endpoint descarga
Método: `GET`
Ruta: `/api/workflow/usuarios/firma-temporal/download/{token}`
Headers:
- `Authorization: Bearer <jwt>`

Response success:
- Blob PNG.

Response error:
- `400` si el claim `IdUsuarioWorkflow` no es válido.
- `404` si token/archivo no está disponible.

## Reglas para UI
- Puede descargar varias veces durante el TTL.
- Debe tratar `404` como recurso temporal expirado y solicitar metadata de nuevo.
- No debe asumir persistencia del `RelativePath`.
- No debe mostrar path físico.

## Loading y errores
- Mantener loading durante metadata y descarga.
- Ante `404` en descarga, reintentar desde metadata si el usuario sigue en contexto.
- Ante `400`, cerrar flujo y solicitar nueva sesión/autenticación.
