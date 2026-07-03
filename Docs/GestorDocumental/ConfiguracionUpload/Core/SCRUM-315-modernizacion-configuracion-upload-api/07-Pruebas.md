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
$env:ASPNETCORE_ENVIRONMENT='Development'
$env:Logging__EventLog__LogLevel__Default='None'
$env:RUN_CONFIG_UPLOAD_LIVE_E2E='1'
$env:E2E_BASE_URL='http://127.0.0.1:5022'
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
pass 1
fail 0
skipped 0
duration_ms 3243.6975
```

Retorno validado:

```json
{
  "success": true,
  "message": "YES",
  "rows": 1,
  "sample": {
    "IdConfigUploadGestion": 3,
    "ExtensionUpload": ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX",
    "LengUpload": 600000000,
    "NameProceso": "CORRESPO",
    "EstadoProceso": 1
  }
}
```

La corrida local requirio silenciar `EventLog` con `Logging__EventLog__LogLevel__Default=None`, porque el equipo local no tiene permisos para escribir en Windows EventLog. La API se levanto en `http://127.0.0.1:5022` y el login real retorno HTTP 200 con token.
