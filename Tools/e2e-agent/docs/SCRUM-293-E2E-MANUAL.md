# SCRUM-293 E2E manual - API operativa de indexacion

## Proposito

Ejecutar una prueba E2E real contra `DocuArchi.Api` para la API administrativa:

```text
api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/*
```

Esta prueba no usa servidor simulado. Hace login real, obtiene JWT real y llama endpoints reales.

## Archivo

```text
Tools/e2e-agent/test/scrum293ContextHistoryIndexacion.live.e2e.test.js
Tools/e2e-agent/test/scrum293ContextHistoryFullPipeline.live.e2e.test.js
```

## Prerrequisitos

- `DocuArchi.Api` viva en `E2E_BASE_URL` o en `Tools/e2e-agent/config.local.json`.
- `.env` del agente con `E2E_USER` y `E2E_PASSWORD`.
- Usuario E2E con `defaulalias=DA`.
- Usuario E2E con `usuarioid` valido.
- Permiso operativo nuevo emitido en JWT como:

```text
perm=gcor.ctxhist.index.operar
```

Este permiso debe salir del flujo:

```text
remit_dest_interno_perfil_produccion.UTIL_GCOR_CTX_HIST_INDEX_OPERAR = 1
  -> GestionDocumentalClaimsBuilder
  -> Claim("perm", "gcor.ctxhist.index.operar")
```

## Comando

```powershell
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent

$env:RUN_SCRUM293_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:SCRUM293_FROM_ID='1'
$env:SCRUM293_TO_ID='14'
$env:SCRUM293_REINDEX_ID='14'
$env:SCRUM293_DOC_EXTRACTION_ID='615'
$env:SCRUM293_REQUIRED_PERMISSION='gcor.ctxhist.index.operar'

node .\test\scrum293ContextHistoryFullPipeline.live.e2e.test.js
```

Opcional si la API no usa la URL de `config.local.json`:

```powershell
$env:E2E_BASE_URL='http://localhost:5000'
```

## Emulacion local de permiso

Mientras el permiso real no este emitido por el JWT de login, la prueba puede emularlo solo para ambiente local:

```powershell
$env:SCRUM293_EMULATE_PERMISSION='1'
```

Con esta bandera el flujo sigue haciendo login real, toma el JWT obtenido y firma un token local con la configuracion `Jwt` de `DocuArchi.Api/appsettings.json` o con estas variables:

```powershell
$env:SCRUM293_JWT_KEY='<clave-local>'
$env:SCRUM293_JWT_ISSUER='DocuArchiCore'
$env:SCRUM293_JWT_AUDIENCE='DocuArchiCore.Client'
```

El token emulado agrega solo el permiso final:

```text
perm=gcor.ctxhist.index.operar
```

Esta emulacion existe para ejecutar la prueba real antes de asignar el permiso en `remit_dest_interno_perfil_produccion`. No reemplaza la prueba final con el permiso real emitido desde base de datos y `GestionDocumentalClaimsBuilder`.

## Flujo validado

1. Login real por `/api/accout/ValidaUserAplicacion`.
2. Validacion local de que el JWT contiene `perm=gcor.ctxhist.index.operar`.
3. `GET /estado`.
4. `POST /backfill` con rango `1..14` y `dryRun=true`.
5. `POST /reindexar` con `idRespuestaRadicado=14`.
6. `POST /reconciliar` con rango `1..14` y `dryRun=true`.
7. `POST /reconciliar` con rango `1..14` y `dryRun=false`.
8. `GET /estado` con filtros por rango.
9. `POST /extraer-documentos` con `idRespuestaRadicado=SCRUM293_DOC_EXTRACTION_ID`.
10. `GET /estado` por respuesta y validacion de `documentosPendientes=0`.
11. `POST /reintentar-fallidos` con `maxRegistros=1`.
12. `POST /reintentar-fallidos` con `scope=document_extraction`.

## Validaciones

- Todos los pasos deben retornar HTTP 2xx.
- Todos los pasos deben cumplir `AppResponses<T>`.
- Operaciones mutables deben retornar `operationId`.
- `extraer-documentos` debe retornar `operationId`.
- Despues de `extraer-documentos` con `dryRun=false`, los documentos seleccionados no deben quedar en `pending`.
- Si hay TXT/PDF extraible, debe existir `ready` y `fragmentCount > 0`.
- Si todos los documentos son imagenes o formatos no soportados, se valida `pending_ocr` o `unsupported` sin fragmentos.
- No debe aparecer contenido sensible en payloads:
  - tokens
  - passwords
  - connection strings
  - SQL
  - rutas fisicas
  - URLs temporales
  - contenido documental completo

## Bloqueos esperados

Si el permiso nuevo aun no esta implementado o asignado, la prueba falla antes de mutar con:

```text
JWT debe contener perm=gcor.ctxhist.index.operar
```

Si el controller aun no valida `perm`, pero el usuario no tiene permisos antiguos, el primer endpoint real devolvera:

```text
HTTP 403
CTX_HIST_INDEX_FORBIDDEN
```

## Referencia SCRUM-296

El SQL y la documentacion final de permisos estan en:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Permisos-Indexacion-Contexto-Historico.md
```

## Referencia SCRUM-297

La documentacion tecnica de extraccion documental operativa queda en:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-297-agente-resp-context-history-extraccion-operativa/
```

## Referencia SCRUM-298

La extraccion Office mantiene el mismo flujo E2E `scrum293ContextHistoryFullPipeline.live.e2e.test.js`. Para validar un caso real Office, use una respuesta que tenga `.docx`, `.xlsx` o `.doc` en `ra_context_history_document_index` y ejecute con JWT real y permiso `gcor.ctxhist.index.operar`.

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-298-agente-resp-context-history-extraccion-office/
```
