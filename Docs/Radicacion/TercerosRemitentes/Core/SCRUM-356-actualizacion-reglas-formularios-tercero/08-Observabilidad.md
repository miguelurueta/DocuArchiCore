# Observabilidad

No se agregan nuevos logs porque el flujo del formulario ya registra:

- `requestId`
- `usuarioId`
- `idScript`
- `modo`
- `durationMs`

## Fases

| Fase | Fuente | Campos |
|---|---|---|
| `api.request` | Controller existente | `requestId`, usuario, endpoint |
| `service.resolve-template` | Service existente | `idScript`, plantilla resuelta |
| `service.map-fields` | Service existente | cantidad de campos visibles |
| `error` | Error factory existente | `requestId`, codigo funcional, `meta.Status` |

Los errores siguen pasando por `TercerosPlantillaValidacionErrorResponseFactory`, con sanitizacion de SQL, rutas y secretos.

## No Loguear

- tokens
- passwords
- connection strings
- SQL sensible
- contenido documental
- datos personales completos
