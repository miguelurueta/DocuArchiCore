# Permisos de indexacion de contexto historico

## Proposito

Definir permisos especificos para la API operativa de indexacion del contexto historico de respuestas. Estos permisos se integran al flujo existente de `remit_dest_interno_perfil_produccion` y claims JWT `perm`.

## Permisos

| Columna BD | Claim JWT `perm` | Endpoint autorizado | Riesgo |
|---|---|---|---|
| `UTIL_GCOR_CTX_HIST_INDEX_ESTADO` | `gcor.ctxhist.index.estado` | `GET /estado` | Bajo: solo lectura operativa. |
| `UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR` | `gcor.ctxhist.index.reindexar` | `POST /reindexar` | Medio: modifica una respuesta puntual. |
| `UTIL_GCOR_CTX_HIST_INDEX_OPERAR` | `gcor.ctxhist.index.operar` | `POST /backfill`, `POST /reconciliar`, `POST /reintentar-fallidos`; tambien habilita `GET /estado` y `POST /reindexar` | Alto: operaciones batch y checkpoint. |

## Flujo integrado

```text
remit_dest_interno_perfil_produccion
  -> RemitDestInternoPerfilProduccion
  -> GestionDocumentalClaimsBuilder
  -> Claim(DocuArchiClaimTypes.permisos, "gcor.ctxhist.index.*")
  -> JWT claim type "perm"
  -> RespuestaHistoricalContextIndexacionController
```

## SQL

Archivo:

```text
Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql
```

Columnas agregadas:

```sql
UTIL_GCOR_CTX_HIST_INDEX_ESTADO INT(10) NOT NULL DEFAULT 0
UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR INT(10) NOT NULL DEFAULT 0
UTIL_GCOR_CTX_HIST_INDEX_OPERAR INT(10) NOT NULL DEFAULT 0
```

## Reglas de autorizacion por endpoint

| Endpoint | Permiso requerido |
|---|---|
| `GET api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado` | `gcor.ctxhist.index.estado` o `gcor.ctxhist.index.operar` |
| `POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar` | `gcor.ctxhist.index.reindexar` o `gcor.ctxhist.index.operar` |
| `POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill` | `gcor.ctxhist.index.operar` |
| `POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar` | `gcor.ctxhist.index.operar` |
| `POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos` | `gcor.ctxhist.index.operar` |

## Restricciones

- No usar `gd.manager.configuracion` como permiso final para esta API.
- No usar `admin`, `role`, `permission` ni `permissions` como requerimiento principal.
- No permitir operaciones solo con `defaulalias` y `usuarioid`.
- No enviar permisos en body, query string ni headers custom.
- No exponer estas rutas como tools del agente redactor.

## Pruebas esperadas

- Builder emite cada claim cuando la columna correspondiente vale `1`.
- Builder no emite claims cuando las columnas valen `0`.
- Controller permite `estado` con `gcor.ctxhist.index.estado`.
- Controller bloquea mutaciones con solo `gcor.ctxhist.index.estado`.
- Controller permite todo el flujo operativo con `gcor.ctxhist.index.operar`.
- E2E real usa usuario con `UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1`.
