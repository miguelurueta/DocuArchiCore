# Contratos API

## Estado

SCRUM-290 no crea API publica ni administrativa. El incremental no se ejecuta dentro de una request HTTP.

## Contrato Futuro Esperado

Si se aprueba el prompt operativo de API, los endpoints administrativos esperados son:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos
GET  api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado
```

Reglas obligatorias para ese cambio futuro:

- Controller en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/`.
- `[ApiController]`.
- `[Authorize]`.
- Respuesta `AppResponses<T>`.
- Sin SQL en controller.
- Sin acceso directo a repositorios desde controller.
- Delegacion exclusiva a service/use case.
- Swagger/OpenAPI documentado.
- No mezclar estas operaciones con `POST api/GestionCorrespondencia/respuestas/contexto-historico`, que es solo consulta.

## Payload Interno Disponible

El contrato interno del servicio incremental usa `RespuestaHistoricalIncrementalOptions`:

| Campo | Tipo | Requerido | Descripcion |
|---|---|---|---|
| `defaultDbAlias` | `string` | Si | Alias de base de datos. |
| `operationId` | `string` | No | Id de operacion; se genera si llega vacio. |
| `requestId` | `string` | No | Correlacion; se genera si llega vacio. |
| `desdeIdRespuestaRadicado` | `long?` | No | Punto inicial exclusivo para modo por ID. |
| `hastaIdRespuestaRadicado` | `long?` | No | Punto final inclusivo para modo por ID. |
| `desdeUpdatedAt` | `DateTime?` | No | Punto inicial para modo por fecha. |
| `hastaUpdatedAt` | `DateTime?` | No | Punto final para modo por fecha. |
| `batchSize` | `int` | No | 1 a 1000. |
| `dryRun` | `bool` | No | Simula sin persistir. |
| `force` | `bool` | No | Reprocesa documentos existentes. |
| `reason` | `string` | Condicional | Obligatorio cuando `force=true`. |
| `sourceHasReliableUpdatedAt` | `bool` | No | Habilita modo por fecha solo si hay columna aprobada. |
| `updatedAtColumnName` | `string` | Condicional | `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO`. |

El contrato interno de reconciliacion usa `RespuestaHistoricalReconciliationOptions`:

| Campo | Tipo | Requerido | Descripcion |
|---|---|---|---|
| `defaultDbAlias` | `string` | Si | Alias de base de datos. |
| `operationId` | `string` | No | Id de operacion; se genera si llega vacio. |
| `requestId` | `string` | No | Correlacion; se genera si llega vacio. |
| `desdeIdRespuestaRadicado` | `long` | Si | Inicio de ventana. |
| `hastaIdRespuestaRadicado` | `long` | Si | Fin de ventana. |
| `batchSize` | `int` | No | 1 a 1000. |
| `dryRun` | `bool` | No | Simula sin persistir. |
| `force` | `bool` | No | Reprocesa documentos existentes. |
| `reason` | `string` | Condicional | Obligatorio cuando `force=true`. |

