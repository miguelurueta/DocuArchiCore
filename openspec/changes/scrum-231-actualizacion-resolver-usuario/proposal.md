## Why

Las APIs documentales que ejecutan operaciones auditables deben registrar el usuario autenticado real. En pruebas E2E de almacenamiento se detecto que el flujo podia llegar al backend con JWT valido, pero el controlador terminaba enviando el fallback `usuario_autenticado` al caso de uso en lugar del login real `LUZ.AGUILERA`.

El problema esta en la resolucion local duplicada de identidad: `AlmacenamientoDocumentalController` y `ReemplazoPdfController` tienen metodos privados `ResolveUsuario()` / `ResolveUsuarioId()` que leen claims distintos al contrato de token actual. El JWT emitido por `TokenService` ya contiene `login`, `usuarioid`, `uid`, `defaulalias` y `name`; por lo tanto el login debe salir de `login` como source-of-truth.

## What Changes

- Evolucionar el servicio central existente `ICurrentUserService` / `CurrentUserService` para resolver identidad autenticada desde JWT.
- Agregar metodos explicitos para resolver:
  - login normalizado desde claim `login`.
  - usuario id desde `usuarioid`, con fallback compatible a `uid` / `ClaimTypes.NameIdentifier`.
  - alias desde `defaulalias`.
  - nombre desde `name`.
- Reemplazar la logica privada duplicada en:
  - `AlmacenamientoDocumentalController`.
  - `ReemplazoPdfController`.
- Mantener compatibilidad de endpoints, contratos `AppResponses`, codigos HTTP, permisos y autorizacion existentes.
- Documentar la regla de resolucion de usuario autenticado y la adopcion inicial.
- Agregar pruebas unitarias/contractuales que demuestren que `login=LUZ.AGUILERA` llega al servicio/caso de uso y no cae en `usuario_autenticado` cuando el JWT tiene login valido.

## Capabilities

### New Capabilities
- None.

### Modified Capabilities
- `jira-scrum-231`: Resolucion centralizada y consistente del usuario autenticado desde JWT.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-231
- OpenSpec change path: `openspec/changes/scrum-231-actualizacion-resolver-usuario/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Runtime paths:
  - `MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs`
  - `DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs`
  - `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs`
  - `DocuArchi.Api/Program.cs`
  - `tests/TramiteDiasVencimiento.Tests/`

## Non-Goals

- No cambiar frontend.
- No cambiar rutas, endpoints ni payloads publicos.
- No cambiar `AppResponses`.
- No cambiar autorizacion, roles ni permisos.
- No consultar base de datos para resolver login cuando el JWT ya lo trae.
- No crear repositorios, modelos ni tablas.
- No introducir otro resolver paralelo si `ICurrentUserService` puede evolucionarse de forma compatible.
