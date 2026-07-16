# API operativa de indexacion del contexto historico

## Proposito

Superficie HTTP interna para operar la construccion del contexto historico de respuestas. No es una API de consulta para tool-calling y no debe ser expuesta como herramienta de IA.

## Ruta base

`api/GestionCorrespondencia/respuestas/contexto-historico/indexacion`

## Endpoints

| Metodo | Ruta | Uso |
|---|---|---|
| POST | `/backfill` | Iniciar o reanudar backfill acotado. |
| POST | `/reindexar` | Reindexar una respuesta especifica. |
| POST | `/reconciliar` | Reconciliar ventana temporal o rango de IDs. |
| GET | `/estado` | Consultar estado operativo sanitizado. |
| POST | `/reintentar-fallidos` | Reintentar fallidos acotados. |

## Seguridad

Requiere JWT/sesion autenticada, claim `defaulalias`, claim `usuarioid` y permiso tecnico emitido como claim `perm` desde `remit_dest_interno_perfil_produccion`.

La autorizacion final no acepta claims genericos `permission`, `permissions`, `role`, `rol`, `admin` ni `gd.manager.configuracion`. Esos valores no sustituyen los permisos nuevos.

Permisos esperados:

| Claim `perm` | Uso |
|---|---|
| `gcor.ctxhist.index.estado` | Consulta de estado operativo. |
| `gcor.ctxhist.index.reindexar` | Reindexacion puntual. |
| `gcor.ctxhist.index.operar` | Backfill, reconciliacion, reintento de fallidos y extraccion documental cuando el endpoint exista; tambien habilita estado y reindexacion. |

Columnas de origen:

| Columna | Claim |
|---|---|
| `UTIL_GCOR_CTX_HIST_INDEX_ESTADO` | `gcor.ctxhist.index.estado` |
| `UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR` | `gcor.ctxhist.index.reindexar` |
| `UTIL_GCOR_CTX_HIST_INDEX_OPERAR` | `gcor.ctxhist.index.operar` |

SQL asociado:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql
```

Despues de aplicar el SQL y actualizar el perfil, se debe hacer login nuevo para que el JWT incluya los nuevos claims `perm`.

## Reglas por endpoint

| Endpoint | Permisos validos |
|---|---|
| `GET /estado` | `gcor.ctxhist.index.estado` o `gcor.ctxhist.index.operar` |
| `POST /reindexar` | `gcor.ctxhist.index.reindexar` o `gcor.ctxhist.index.operar` |
| `POST /backfill` | `gcor.ctxhist.index.operar` |
| `POST /reconciliar` | `gcor.ctxhist.index.operar` |
| `POST /reintentar-fallidos` | `gcor.ctxhist.index.operar` |
| `POST /extraer-documentos` | `gcor.ctxhist.index.operar` si el endpoint esta implementado |

## Diferencia frente a API tool-calling

`POST api/GestionCorrespondencia/respuestas/contexto-historico` sigue siendo solo lectura. La API operativa puede disparar backfill, reconciliacion, reindexacion y reintentos, por lo tanto queda separada bajo `/indexacion/*`.

## Controles de datos sensibles

Las respuestas y logs no deben incluir texto documental completo, bytes, paths fisicos, URLs temporales, tokens, passwords, connection strings ni SQL sensible.

## Persistencia operativa

- `ra_context_history_index_operation`: resumen de ejecucion.
- `ra_context_history_context_events`: eventos detallados correlacionados por `operation_id`.
- `ra_context_history_context_checkpoint`: checkpoint por proceso.

## Evidencia de validacion SCRUM-293

- `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`: PASS.
- `dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter RespuestaHistorical`: PASS, 17 tests.

## Evidencia de validacion SCRUM-296

- `dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~RespuestaHistoricalIndexacionPermissionTests"`: PASS, 14 tests.
- Casos cubiertos: permisos positivos por endpoint, rechazos `403` por permiso insuficiente, claims obligatorios `defaulalias`/`usuarioid`, regla `force=true` sin `reason`, y emision de claims `perm` desde `GestionDocumentalClaimsBuilder`.
