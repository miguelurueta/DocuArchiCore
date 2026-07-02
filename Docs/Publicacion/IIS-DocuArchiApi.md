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
