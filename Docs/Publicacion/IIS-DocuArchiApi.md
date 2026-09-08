# Publicacion IIS - DocuArchi.Api

Documento canonico operativo para publicar `DocuArchi.Api` en IIS usando `opsxdeploy`.

## Variables

```powershell
$ProjectPath = 'D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj'
$PackagePath = 'C:\publis\publis-ready'
$SitePath = 'C:\inetpub\DocuArchiApi'
$DataPath = 'C:\AppData\DocuArchiApi'
$AppPool = 'DocuArchiApiPool'
```

## Ejemplo Rapido

Reemplazo del comando manual:

```powershell
dotnet publish D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -c Release -o C:\publis\publis
```

Usar este comando desde `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore`:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Tools\iis-deploy\opsxdeploy.ps1 publish-package `
  -ProjectPath "D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj" `
  -ProjectConfiguration "Release" `
  -OutputPath "C:\publis\publis"
```

Preparar IIS una vez, o cuando cambie el App Pool/rutas:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Tools\iis-deploy\opsxdeploy.ps1 prepare `
  -SitePath "C:\inetpub\DocuArchiApi" `
  -DataPath "C:\AppData\DocuArchiApi" `
  -AppPoolName "DocuArchiApiPool"
```

## Ejemplo Multi Sitio

Para publicar otra instancia, por ejemplo `DocuArchiApiCongente`, usar rutas separadas:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Tools\iis-deploy\opsxdeploy.ps1 prepare `
  -SitePath "C:\inetpub\DocuArchiApiCongente" `
  -DataPath "C:\AppData\DocuArchiApiCongente" `
  -AppPoolName "DocuArchiApiCongentePool"
```

Generar paquete para esa instancia:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Tools\iis-deploy\opsxdeploy.ps1 publish-package `
  -ProjectPath "D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj" `
  -ProjectConfiguration "Release" `
  -OutputPath "C:\publis\DocuArchiApiCongente"
```

Copiar luego el contenido de `C:\publis\DocuArchiApiCongente` hacia `C:\inetpub\DocuArchiApiCongente`.

Cada sitio debe tener su propio `DataPath`, porque ahi viven `dataprotection-keys`, `logs`, `temp`, `uploads`, `ocr-artifacts` y `office-artifacts`.

## Prerrequisitos

- IIS instalado.
- ASP.NET Core Hosting Bundle compatible con la version publicada.
- `dotnet` disponible si se usa `-ProjectPath`.
- Node.js/npm para ejecutar el wrapper.
- App Pool con `.NET CLR Version = No Managed Code`.

## Flujo Recomendado

1. Preparar carpetas runtime y permisos:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:prepare -- -SitePath C:\inetpub\DocuArchiApi -DataPath C:\AppData\DocuArchiApi -AppPoolName DocuArchiApiPool
```

Este paso crea `temp`, `uploads`, `avatars`, `exports`, `logs` y `dataprotection-keys`. Tambien aplica:
Desde el ajuste de Document Processing tambien crea `ocr-artifacts` y `office-artifacts`.

```text
RX -> C:\inetpub\DocuArchiApi
M  -> C:\AppData\DocuArchiApi
```

2. Generar paquete limpio:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:publish-package -- -ProjectPath D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -OutputPath C:\publis\publis-ready
```

3. Validar paquete:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:doctor -- -PublishPath C:\publis\publis-ready
```

4. Detener App Pool:

```powershell
Import-Module WebAdministration
Stop-WebAppPool -Name 'DocuArchiApiPool'
```

5. Reemplazar contenido del sitio:

```powershell
Get-ChildItem C:\inetpub\DocuArchiApi -Force | Remove-Item -Recurse -Force
Copy-Item C:\publis\publis-ready\* C:\inetpub\DocuArchiApi -Recurse -Force
```

6. Validar o crear aplicacion IIS:

```powershell
Import-Module WebAdministration

if (-not (Test-Path IIS:\AppPools\DocuArchiApiPool)) {
    New-Item IIS:\AppPools\DocuArchiApiPool
}

Set-ItemProperty IIS:\AppPools\DocuArchiApiPool -Name managedRuntimeVersion -Value ''
Set-ItemProperty IIS:\AppPools\DocuArchiApiPool -Name managedPipelineMode -Value 'Integrated'

if (-not (Get-WebApplication -Site 'Default Web Site' -Name 'DocuArchiApi' -ErrorAction SilentlyContinue)) {
    New-WebApplication -Site 'Default Web Site' -Name 'DocuArchiApi' -PhysicalPath 'C:\inetpub\DocuArchiApi' -ApplicationPool 'DocuArchiApiPool'
}
```

7. Reiniciar App Pool:

```powershell
Restart-WebAppPool -Name 'DocuArchiApiPool'
```

## Configuracion Runtime

Las rutas runtime no deben depender de `C:\inetpub\DocuArchiApi`.

Variables esperadas en `web.config` o entorno IIS:

```text
StoragePaths__Temp=C:\AppData\DocuArchiApi\temp
StoragePaths__Uploads=C:\AppData\DocuArchiApi\uploads
StoragePaths__Avatars=C:\AppData\DocuArchiApi\avatars
StoragePaths__Exports=C:\AppData\DocuArchiApi\exports
StoragePaths__Logs=C:\AppData\DocuArchiApi\logs
RuntimePaths__Root=C:\AppData\DocuArchiApi
RuntimePaths__DataProtectionKeys=C:\AppData\DocuArchiApi\dataprotection-keys
DataProtection__KeysPath=C:\AppData\DocuArchiApi\dataprotection-keys
```

`DataProtection__KeysPath` evita que ASP.NET Core intente escribir llaves bajo `C:\inetpub`.

El comando `publish-package` tambien valida o agrega placeholders para estas familias de variables:

```text
DocumentProcessing__OcrWorker__*
DocumentProcessing__OfficeWorker__*
RespuestaHistoricalContext__DocumentExtraction__Ocr__*
RespuestaHistoricalContext__DocumentExtraction__Office__*
ContextoHistorico__DocumentExtraction__Office__*
```

Las rutas operativas recomendadas son:

```text
RespuestaHistoricalContext__DocumentExtraction__Ocr__ArtifactsRootPath=C:\AppData\DocuArchiApi\ocr-artifacts
RespuestaHistoricalContext__DocumentExtraction__Ocr__ArtifactStorage__RootPath=C:\AppData\DocuArchiApi\ocr-artifacts
RespuestaHistoricalContext__DocumentExtraction__Office__ArtifactsRoot=C:\AppData\DocuArchiApi\office-artifacts
RespuestaHistoricalContext__DocumentExtraction__Office__ArtifactStorage__RootPath=C:\AppData\DocuArchiApi\office-artifacts
ContextoHistorico__DocumentExtraction__Office__ArtifactsRoot=C:\AppData\DocuArchiApi\office-artifacts
ContextoHistorico__DocumentExtraction__Office__ArtifactStorage__RootPath=C:\AppData\DocuArchiApi\office-artifacts
```

## Validacion

```powershell
Invoke-WebRequest http://localhost/DocuArchiApi/swagger/index.html -UseBasicParsing
Invoke-WebRequest 'http://localhost/DocuArchiApi/api/accout/SolicitaEstructuraEmpresa?page=1&pageSize=1' -UseBasicParsing
```

Resultado esperado:

```text
Swagger -> 200
SolicitaEstructuraEmpresa -> 200
```

## Diagnostico Rapido

Validar paquete o sitio:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:doctor -- -PublishPath C:\inetpub\DocuArchiApi
```

Validar `web.config`:

```powershell
[xml](Get-Content C:\inetpub\DocuArchiApi\web.config -Raw) | Out-Null
```

Validar permisos efectivos:

```powershell
icacls C:\inetpub\DocuArchiApi
icacls C:\AppData\DocuArchiApi
```

## Reglas

- No copiar publish bruto a IIS.
- No usar `C:\inetpub\DocuArchiApi` para runtime mutable.
- No repetir `icacls` en cada publish si `prepare -AppPoolName` ya se ejecuto y no cambio el App Pool.
- No borrar `C:\AppData\DocuArchiApi` durante despliegues.
