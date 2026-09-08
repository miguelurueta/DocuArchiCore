# Runbook Rapido - opsxdeploy IIS

Runbook corto para ejecucion. La fuente canonica completa es `Docs/Publicacion/IIS-DocuArchiApi.md`.

## Comandos

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:prepare -- -SitePath C:\inetpub\DocuArchiApi -DataPath C:\AppData\DocuArchiApi -AppPoolName DocuArchiApiPool
```

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:publish-package -- -ProjectPath D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -OutputPath C:\publis\publis-ready
```

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:doctor -- -PublishPath C:\publis\publis-ready
```

```powershell
Import-Module WebAdministration
Stop-WebAppPool -Name 'DocuArchiApiPool'
Get-ChildItem C:\inetpub\DocuArchiApi -Force | Remove-Item -Recurse -Force
Copy-Item C:\publis\publis-ready\* C:\inetpub\DocuArchiApi -Recurse -Force
Restart-WebAppPool -Name 'DocuArchiApiPool'
```

## Validacion

```powershell
Invoke-WebRequest http://localhost/DocuArchiApi/swagger/index.html -UseBasicParsing
Invoke-WebRequest 'http://localhost/DocuArchiApi/api/accout/SolicitaEstructuraEmpresa?page=1&pageSize=1' -UseBasicParsing
```

## Notas

- `prepare -AppPoolName` crea `dataprotection-keys` y aplica permisos.
- No repetir permisos por cada publish.
- No copiar `C:\publis\publis`; copiar `C:\publis\publis-ready`.
