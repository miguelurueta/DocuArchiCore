# SCRUM-296 - Permisos operativos de indexacion

## Objetivo

Implementar permisos operativos reales para la API administrativa de indexacion del contexto historico de respuestas. La autorizacion final debe salir del flujo existente de perfiles de produccion y claims JWT `perm`, no de roles genericos ni claims legacy.

## Alcance

- Agregar tres columnas de permisos a `remit_dest_interno_perfil_produccion`.
- Exponer esas columnas en el modelo `RemitDestInternoPerfilProduccion`.
- Emitir claims `perm` desde `GestionDocumentalClaimsBuilder`.
- Autorizar cada endpoint de `RespuestaHistoricalContextIndexacionController` segun su riesgo operativo.
- Actualizar SQL, documentacion tecnica, E2E manual y pruebas focales.

## Repos Impactados

| Repo | Alcance |
|---|---|
| `MiApp.Models` | Modelo de perfil de produccion con nuevas columnas. |
| `MiApp.Services` | Catalogo de permisos y builder de claims. |
| `DocuArchi.Api` | Validacion de permisos por endpoint. |
| `DocuArchiCore` | SQL, docs, OpenSpec, E2E runner y tests. |

## Contrato Final De Permisos

| Columna BD | Claim JWT `perm` | Uso |
|---|---|---|
| `UTIL_GCOR_CTX_HIST_INDEX_ESTADO` | `gcor.ctxhist.index.estado` | Consulta de estado. |
| `UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR` | `gcor.ctxhist.index.reindexar` | Reindexacion puntual. |
| `UTIL_GCOR_CTX_HIST_INDEX_OPERAR` | `gcor.ctxhist.index.operar` | Backfill, reconciliacion, reintento de fallidos y extraccion documental operativa cuando exista. |

## Fuera De Alcance

- No crea permisos para consulta tool-calling del agente.
- No crea un cuarto permiso para extraccion documental.
- No modifica DTOs publicos de la API.
- No crea repositorios nuevos.
- No reemplaza el login ni el flujo de emision de JWT.

## Documentos Relacionados

- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Operativa-Indexacion-Contexto-Historico.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Permisos-Indexacion-Contexto-Historico.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql`
