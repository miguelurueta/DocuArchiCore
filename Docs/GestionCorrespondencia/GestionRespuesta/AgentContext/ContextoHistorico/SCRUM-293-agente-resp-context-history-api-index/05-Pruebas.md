# Pruebas

## Build

Comando:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: PASS, 0 errores. Hay advertencias preexistentes de nulabilidad/obsolescencia en varios proyectos.

## Tests focales

Comando:

```powershell
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter RespuestaHistorical
```

Resultado: PASS, 17 tests superados, 0 fallidos.

## Cobertura focal agregada

- DI registra service administrativo, backfill, incremental y repositorios source.
- `StartBackfillAsync` rechaza `force=true` sin `reason` sin invocar backfill.

## E2E real contra API viva

Archivo:

```text
Tools/e2e-agent/test/scrum293ContextHistoryIndexacion.live.e2e.test.js
```

Comando:

```powershell
$env:RUN_SCRUM293_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:SCRUM293_FROM_ID='1'
$env:SCRUM293_TO_ID='14'
$env:SCRUM293_REINDEX_ID='14'
node D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\test\scrum293ContextHistoryIndexacion.live.e2e.test.js
```

Prerequisitos:

- `DocuArchi.Api` levantada en la `baseUrl` de `Tools/e2e-agent/config.local.json` o en `E2E_BASE_URL`.
- Login activo por `/api/accout/ValidaUserAplicacion`.
- `.env` del agente E2E con `E2E_USER` y `E2E_PASSWORD`.
- Usuario con claims `defaulalias=DA`, `usuarioid` y `perm=gcor.ctxhist.index.operar`.
- El permiso debe salir de `remit_dest_interno_perfil_produccion.UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1` mediante `GestionDocumentalClaimsBuilder`; despues de asignarlo se requiere login nuevo para regenerar el JWT.

Guia manual:

```text
Tools/e2e-agent/docs/SCRUM-293-E2E-MANUAL.md
```

Escenarios reales:

- Login real para obtener JWT.
- `GET estado` antes de mutaciones.
- `POST backfill` sobre rango `1..14` con `dryRun=true`.
- `POST reindexar` sobre `idRespuestaRadicado=14`.
- `POST reconciliar` sobre rango `1..14` con `dryRun=true`.
- `POST reconciliar` sobre rango `1..14` con `dryRun=false`.
- `GET estado` despues de mutaciones.
- `POST reintentar-fallidos` limitado a `maxRegistros=1`.
- Verificacion de `AppResponses<T>`, HTTP 2xx, `operationId` y payload sin datos sensibles.

### Resumen de tablas afectadas para rango 1..14

| Tabla | Tipo | Uso en E2E | Impacto esperado |
|---|---|---|---|
| `ra_respuesta_radicado` | Fuente | Backfill, reindexacion y reconciliacion leen respuestas con `ID_RESPUESTA_RADICADO` en rango `1..14` | Solo lectura |
| Tabla documental principal resuelta por gabinete `IMP03GESTIONTMP` | Fuente documental | Resolver documento principal desde `ID_IMAGEN_RESPUESTA` cuando exista | Solo lectura |
| Tabla de anexos de respuesta usada por `ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository` | Fuente documental | Resolver anexos asociados a respuestas del rango | Solo lectura |
| `ra_context_history_context_index` | Read model | Insercion/consulta del contexto historico por respuesta | Escritura/lectura durante reindexacion y reconciliacion efectiva |
| `ra_context_history_document_index` | Read model documental | Insercion/actualizacion de indice documental cuando hay documentos | Escritura/lectura segun documentos encontrados |
| `ra_context_history_document_fragment` | Fragmentos documentales | Insercion de fragmentos preparados cuando el extractor entrega fragmentos | Escritura condicionada |
| `ra_context_history_context_events` | Auditoria/eventos | Registro de eventos `reindexed`, `retry_failed` y errores por operacion | Escritura/lectura |
| `ra_context_history_index_operation` | Auditoria operativa | Registro/resumen de cada ejecucion administrativa | Escritura/lectura |
| `ra_context_history_context_checkpoint` | Checkpoints | Consulta y avance de checkpoint cuando aplica | Lectura/escritura segun operacion efectiva |

### Ejecucion real local

Comando ejecutado:

```powershell
$env:RUN_SCRUM293_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:SCRUM293_FROM_ID='1'
$env:SCRUM293_TO_ID='14'
$env:SCRUM293_REINDEX_ID='14'
$env:E2E_BASE_URL='http://localhost:5000'
node D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\test\scrum293ContextHistoryIndexacion.live.e2e.test.js
```

Resultado SCRUM-293 historico: PASS con permiso emulado localmente.

Evidencia:

- Login real PASS contra `http://localhost:5000/api/accout/ValidaUserAplicacion`.
- JWT contiene `usuarioid=141` y `defaulalias=DA`.
- La corrida historica emulo solo el permiso tecnico local con `SCRUM293_EMULATE_PERMISSION=1`; no imprimio token ni cabeceras.
- `GET estado`, `POST backfill`, `POST reindexar`, `POST reconciliar` dry-run, `POST reconciliar` efectivo, `GET estado` y `POST reintentar-fallidos` retornaron HTTP 2xx y `AppResponses<T>`.
- Salida del runner: `pass 1`, `fail 0`, duracion aproximada `1094 ms`.
- Durante la ejecucion real se corrigio el acceso SQL a la fuente legacy `ra_respuesta_radicado` para usar columnas fisicas reales: `ID_RESPUESTA_RADICADO`, `FECHA_RESPUETA`, `UPDATED_AT`.

Actualizacion SCRUM-296:

- El prompt de permisos operativos queda implementado por SCRUM-296.
- La E2E final debe ejecutarse sin `SCRUM293_EMULATE_PERMISSION`.
- SQL de permisos: `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql`.
- Documento de permisos: `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Permisos-Indexacion-Contexto-Historico.md`.

## Pruebas no ejecutadas

- Corrida completa del E2E vivo con permiso real emitido por login: pendiente de aplicar SQL/asignar `UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1` en el ambiente E2E y hacer login nuevo.
- Validacion Swagger runtime: cubierta parcialmente por build y atributos `ProducesResponseType`; queda pendiente prueba sobre instancia viva si el pipeline lo exige.
