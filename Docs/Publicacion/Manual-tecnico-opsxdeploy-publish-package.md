# Referencia Tecnica - opsxdeploy

Referencia breve del contrato del tooling. El procedimiento operativo vive en `Docs/Publicacion/IIS-DocuArchiApi.md`.

## Comandos

- `doctor`: valida una carpeta publish.
- `prepare`: crea sitio, carpetas runtime y permisos opcionales.
- `publish-package`: genera paquete limpio listo para IIS.

## prepare

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:prepare -- -SitePath <site> -DataPath <data> [-AppPoolName <pool>] [-WhatIf]
```

Crea:

```text
<data>\temp
<data>\uploads
<data>\avatars
<data>\exports
<data>\logs
<data>\dataprotection-keys
```

Con `-AppPoolName` ejecuta permisos:

```text
RX -> SitePath
M  -> DataPath
```

## publish-package

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:publish-package -- -ProjectPath <csproj> -OutputPath <ready>
```

Alternativa:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:publish-package -- -PublishPath <publish> -OutputPath <ready>
```

Reglas:

- `OutputPath` es obligatorio.
- Usar solo uno: `ProjectPath` o `PublishPath`.
- `ProjectConfiguration` por defecto es `Release`.
- El paquete final excluye `appsettings.Development.json` y `Tools\`.
- El paquete final sanea secretos conocidos en `appsettings.json`.

## web.config

`publish-package` genera o completa `environmentVariables`.

Variables operativas esperadas:

```text
ASPNETCORE_ENVIRONMENT
ConnectionStrings__MySqlConnection_DA
ConnectionStrings__MySqlConnection_WFR
ConnectionStrings__MySqlConnection_WF
Jwt__Key
Jwt__Issuer
Jwt__Audience
StoragePaths__Temp
StoragePaths__Uploads
StoragePaths__Avatars
StoragePaths__Exports
StoragePaths__Logs
RuntimePaths__Root
RuntimePaths__DataProtectionKeys
DataProtection__KeysPath
DocumentProcessing__OcrWorker__*
DocumentProcessing__OfficeWorker__*
RespuestaHistoricalContext__DocumentExtraction__Ocr__*
RespuestaHistoricalContext__DocumentExtraction__Office__*
ContextoHistorico__DocumentExtraction__Office__*
```

## doctor

Valida:

- runtime minimo: `*.dll`, `*.deps.json`, `*.runtimeconfig.json`.
- ausencia de artefactos de desarrollo.
- secretos obvios.
- XML y estructura minima de `web.config`.

## Limites

- No crea App Pool ni sitio IIS.
- No copia al sitio final.
- `ProjectPath + WhatIf` no simula todo el flujo porque no genera staging real.
