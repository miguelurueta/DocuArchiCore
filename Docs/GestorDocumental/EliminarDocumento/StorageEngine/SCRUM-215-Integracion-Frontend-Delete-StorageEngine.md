# SCRUM-215 - Integracion Frontend Delete StorageEngine (API Boundary)

## Endpoint
- `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`

## Request esperado
- Header:
  - `Authorization: Bearer <token>`
  - `X-Request-Id: <opcional>`
- Claims JWT requeridos:
  - `defaulalias`
  - `usuarioid`
- Body:
  - no se envía payload

## Respuestas relevantes de esta fase

### 400 Validation
- `idAlmacen` inválido
- claim faltante
- claim `usuarioid` no numérico
- feature toggle deshabilitado (`feature_disabled`)

### 409 Business
- fase de ejecución delete aún no implementada:
  - código funcional `DELETE_NOT_IMPLEMENTED`

### 500 Error
- error no controlado en endpoint/use case

## Recomendaciones de cliente
- Tratar `409 DELETE_NOT_IMPLEMENTED` como capacidad no habilitada en runtime.
- Mostrar `requestId` al usuario técnico para trazabilidad.
- No asumir eliminación física/DB en SCRUM-215.
