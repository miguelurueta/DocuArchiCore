# Contratos API

## Estado

SCRUM-289 no crea API publica ni administrativa. El backfill no se ejecuta dentro de una request HTTP.

## Contrato Futuro Esperado

Si se aprueba el prompt operativo de API, el endpoint esperado es:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill
```

Reglas obligatorias para ese cambio futuro:

- Controller en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/`.
- `[ApiController]`.
- `[Authorize]`.
- Respuesta `AppResponses<RespuestaHistoricalBackfillBatchResult>`.
- Sin SQL en controller.
- Sin acceso directo a repositorios desde controller.
- Delegacion exclusiva a `IRespuestaHistoricalBackfillService`.
- Swagger/OpenAPI documentado.

## Payload Interno Disponible

El contrato interno del servicio usa `RespuestaHistoricalBackfillOptions`:

| Campo | Tipo | Requerido | Descripcion |
|---|---|---|---|
| `defaultDbAlias` | `string` | Si | Alias de base de datos. |
| `operationId` | `string` | No | Id de operacion; se genera si llega vacio. |
| `requestId` | `string` | No | Correlacion; se genera si llega vacio. |
| `tramiteDocumento` | `string` | No | Filtro opcional por tramite. |
| `desdeIdRespuestaRadicado` | `long?` | No | Punto inicial exclusivo. |
| `hastaIdRespuestaRadicado` | `long?` | No | Punto final inclusivo. |
| `batchSize` | `int` | No | 1 a 1000. |
| `maxRegistros` | `int?` | No | Tope adicional para pruebas o ejecuciones acotadas. |
| `dryRun` | `bool` | No | Simula sin persistir. |
| `force` | `bool` | No | Reprocesa documentos existentes. |
| `reason` | `string` | Condicional | Obligatorio cuando `force=true`. |

