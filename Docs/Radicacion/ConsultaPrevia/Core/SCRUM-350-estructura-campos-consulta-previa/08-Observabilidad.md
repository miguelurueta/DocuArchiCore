# Observabilidad

Logs estructurados requeridos:

| Campo | Uso |
|---|---|
| `requestId` | correlacion API-service-repository |
| `usuarioId` | trazabilidad de usuario |
| `defaultDbAlias` | alias de base de datos usado |
| `idPlantilla` | plantilla consultada |
| `tipo` | entrante/saliente |
| `stage` | fase: claims, validation, repository, mapping, response |
| `durationMs` | duracion por fase |
| `errorCode` | codigo funcional si falla |
| `metaStatus` | estado funcional |
| `cantidadCampos` | cantidad retornada |

No registrar tokens, passwords, connection strings, SQL sensible, rutas fisicas, contenido documental ni valores completos de identificacion personal.

