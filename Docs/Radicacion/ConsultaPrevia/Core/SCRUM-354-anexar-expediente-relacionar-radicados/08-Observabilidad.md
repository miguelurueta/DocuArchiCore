# Observabilidad

Logs estructurados agregados en `ConsultaPreviaRadicadoActionService`:

| Campo | Descripción |
|---|---|
| `requestId` | Trazabilidad HTTP |
| `usuarioId` | Usuario autenticado |
| `defaultAlias` | Alias lógico de DB |
| `radicadoOrigenHash` | Hash SHA-256 truncado |
| `radicadoDestinoHash` | Hash SHA-256 truncado |
| `modo` | `agrega` o `remplaza` |
| `tipoRelacion` | tipo solicitado |
| `aplicado` | persistencia efectiva |
| `duplicadoEvitado` | idempotencia |
| `elapsedMs` | duración |

No se registran tokens, passwords, connection strings, SQL sensible, rutas físicas ni contenido documental.

