# Pruebas

## Unitarias / Contract

Comando esperado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~SolicitaEstructuraConfiguracionUpload" --logger "console;verbosity=minimal"
```

Cobertura:

- Controller valida claim `defaulalias`.
- Controller valida `nameProceso`.
- Controller retorna `AppResponses<List<ConfiguracionUploadResponseDto>>`.
- Service mapea `RaConfiguracionUploadModel` a `ConfiguracionUploadResponseDto`.
- Repository usa `QueryOptions.RawSelect` con aliases explicitos.

Resultado local:

```text
pass 20
fail 0
skipped 0
```

## Build

Comando:

```powershell
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

Resultado:

```text
Compilacion correcta
errores 0
advertencias 8
```

Las advertencias reportadas pertenecen a deuda previa en `DocuArchiCore` y no bloquean SCRUM-315.

## E2E Real

Archivo:

```text
Tools/e2e-agent/test/configuracionUpload.live.e2e.test.js
```

Comando:

```powershell
$env:RUN_CONFIG_UPLOAD_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:CONFIG_UPLOAD_NAME_PROCESO='CORRESPO'
npm.cmd --prefix Tools/e2e-agent test -- test/configuracionUpload.live.e2e.test.js
```

Evidencia:

```text
Tools/e2e-agent/reports/configuracion-upload-live/summary.json
```

La evidencia no debe guardar JWT, header `Authorization`, password ni connection strings.

Resultado local:

```text
fail 1
pass 0
skipped 0
error: Login failed with HTTP 0
baseUrl: http://localhost:5000
```

El fallo ocurrio antes de invocar `configuracion-upload`: el login real no alcanzo el API local configurada en `Tools/e2e-agent/config.local.json`. Se persistio evidencia en `Tools/e2e-agent/reports/configuracion-upload-live/summary.json`.
