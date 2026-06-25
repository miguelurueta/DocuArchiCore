# Pruebas

## Build

Comando ejecutado:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado:

```text
PASS
0 errores
```

## Tests Focales

Comando ejecutado:

```powershell
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~RespuestaHistoricalIndexacionPermissionTests"
```

Resultado:

```text
PASS
14 tests superados
0 fallidos
```

## Cobertura

- `GET /estado` permite `gcor.ctxhist.index.estado`.
- `GET /estado` permite `gcor.ctxhist.index.operar`.
- `GET /estado` rechaza usuario sin permisos de contexto historico.
- `POST /reindexar` permite `gcor.ctxhist.index.reindexar`.
- `POST /reindexar` permite `gcor.ctxhist.index.operar`.
- `POST /reindexar` rechaza solo `gcor.ctxhist.index.estado`.
- `POST /backfill` permite `gcor.ctxhist.index.operar`.
- `POST /backfill` rechaza solo `gcor.ctxhist.index.estado`.
- `POST /reconciliar` rechaza solo `gcor.ctxhist.index.reindexar`.
- `POST /reintentar-fallidos` rechaza solo `gcor.ctxhist.index.reindexar`.
- Falta `defaulalias` retorna error de claim.
- Falta `usuarioid` retorna error de claim.
- `force=true` sin `reason` sigue retornando `400` aunque el permiso sea valido.
- `GestionDocumentalClaimsBuilder` emite los tres claims `perm` cuando las columnas valen `1` y no los emite cuando valen `0`.

## E2E

Validacion ejecutada sobre el runner:

```powershell
node --check D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\test\scrum293ContextHistoryIndexacion.live.e2e.test.js
```

Resultado:

```text
PASS
```

La E2E viva real queda pendiente de ambiente porque requiere:

1. Ejecutar el SQL de SCRUM-296.
2. Activar `UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1` para el perfil del usuario E2E.
3. Cerrar sesion y hacer login nuevo.
4. Confirmar localmente que el JWT contiene `perm=gcor.ctxhist.index.operar`.
5. Ejecutar `RUN_SCRUM293_LIVE_E2E=1`.

## OpenSpec

Comando ejecutado:

```powershell
openspec.cmd validate scrum-296-agente-resp-context-history-permisos-ope --strict
```

Resultado:

```text
PASS
```
