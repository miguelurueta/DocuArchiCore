# Referencia Extendida - opsxdeploy

Este archivo queda como indice extendido para evitar duplicar el runbook.

Fuentes de verdad:

- Operacion IIS: `Docs/Publicacion/IIS-DocuArchiApi.md`
- Referencia tecnica corta: `Docs/Publicacion/Manual-tecnico-opsxdeploy-publish-package.md`
- Tooling: `Tools/iis-deploy/opsxdeploy.ps1`
- Pruebas: `Tools/iis-deploy/test-opsxdeploy-flow.ps1`

## Arquitectura del Tool

`opsxdeploy` separa tres responsabilidades:

- `doctor`: inspeccion y bloqueo temprano.
- `prepare`: preparacion del host IIS y rutas runtime.
- `publish-package`: construccion de paquete limpio.

Esta separacion evita mezclar compilacion, permisos y copia al sitio en un unico comando opaco.

## Decisiones

- El runtime mutable vive fuera de `C:\inetpub`.
- DataProtection usa `C:\AppData\DocuArchiApi\dataprotection-keys`.
- El paquete listo para IIS es una salida derivada, no el publish bruto.
- Los secretos se reemplazan por `__SET_IN_IIS__` en el paquete final.
- `prepare -AppPoolName` aplica permisos una vez por servidor/App Pool.

## Contratos

`prepare`:

```powershell
opsxdeploy.ps1 prepare -SitePath <site> -DataPath <data> [-AppPoolName <pool>] [-WhatIf]
```

`publish-package`:

```powershell
opsxdeploy.ps1 publish-package (-ProjectPath <csproj> | -PublishPath <publish>) -OutputPath <ready> [-ProjectConfiguration Release] [-AllowSecrets] [-WhatIf]
```

`doctor`:

```powershell
opsxdeploy.ps1 doctor -PublishPath <path> [-AllowSecrets]
```

## Evidencia

Validacion del tool:

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:test
```

La prueba cubre:

- `doctor` con y sin `web.config`.
- `prepare` con carpetas runtime y simulacion de permisos.
- `publish-package` desde `PublishPath`.
- `publish-package` desde `ProjectPath`.
- saneamiento de secretos.
- placeholders esperados de `web.config`, incluyendo DataProtection.
