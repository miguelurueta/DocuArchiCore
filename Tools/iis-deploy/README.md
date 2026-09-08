# opsxdeploy

Tool interno para preparar publicaciones ASP.NET Core orientadas a IIS.

Fuente operativa canonica:
- `Docs/Publicacion/IIS-DocuArchiApi.md`

## Comandos

Validar una carpeta publish:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:doctor -- -PublishPath C:\SalidaApiCore
```

Preparar sitio, carpetas runtime y permisos del App Pool:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:prepare -- -SitePath C:\inetpub\DocuArchiApi -DataPath C:\AppData\DocuArchiApi -AppPoolName DocuArchiApiPool
```

Generar paquete desde una carpeta publish:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:publish-package -- -PublishPath C:\SalidaApiCore -OutputPath C:\publis\publis-ready
```

Generar paquete directo desde el proyecto:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:publish-package -- -ProjectPath D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -OutputPath C:\publis\publis-ready
```

## Responsabilidades

- `doctor`: valida estructura minima, `web.config`, artefactos prohibidos y secretos obvios.
- `prepare`: crea `SitePath`, `DataPath`, subcarpetas runtime y, con `-AppPoolName`, permisos NTFS.
- `publish-package`: ejecuta o consume `dotnet publish`, sanea salida, normaliza `web.config` y genera paquete listo para copiar a IIS.

`prepare` crea:

```text
C:\AppData\DocuArchiApi\temp
C:\AppData\DocuArchiApi\uploads
C:\AppData\DocuArchiApi\avatars
C:\AppData\DocuArchiApi\exports
C:\AppData\DocuArchiApi\logs
C:\AppData\DocuArchiApi\dataprotection-keys
C:\AppData\DocuArchiApi\ocr-artifacts
C:\AppData\DocuArchiApi\office-artifacts
```

Con `-AppPoolName DocuArchiApiPool` aplica:

```text
RX -> C:\inetpub\DocuArchiApi
M  -> C:\AppData\DocuArchiApi
```

## Regla Operativa

No copiar un publish bruto a IIS. Copiar siempre la salida de `publish-package`.

`prepare -AppPoolName` se ejecuta una vez por servidor/App Pool, o cuando cambie la identidad del App Pool.
