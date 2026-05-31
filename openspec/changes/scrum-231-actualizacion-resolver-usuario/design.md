## Context

- Jira issue key: SCRUM-231
- Jira summary: ACTUALIZACION-RESOLVER-USUARIO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-231

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

Los controladores `AlmacenamientoDocumentalController` y `ReemplazoPdfController` resuelven usuario con metodos privados que revisan `User.Identity.Name`, claim `usuario` y claim `sub`. El token actual emitido por `TokenService` no usa esos campos como login funcional; emite `login`, `usuarioid`, `uid`, `defaulalias` y `name`.

Cuando `ResolveUsuario()` no encuentra los claims que espera, devuelve `usuario_autenticado`. Ese valor puede quedar en auditoria, inventario o operaciones documentales aunque el JWT trae el login real.

## Current Findings

- `TokenService.CrearToken(...)` emite:
  - `login`: login real del usuario.
  - `usuarioid`: id numerico del usuario.
  - `uid`: id numerico compatible.
  - `ClaimTypes.NameIdentifier`: id numerico compatible.
  - `defaulalias`: alias de base/modulo.
  - `name`: nombre descriptivo.
- `CurrentUserService` ya existe y esta registrado en `Program.cs` como `ICurrentUserService`.
- `ClaimValidationService` ya depende de `ICurrentUserService.GetClaimValue(...)`.
- El cambio debe evolucionar el servicio existente para no duplicar resolvers.

## Approach

### Source-of-Truth

La fuente principal para login autenticado es el claim JWT `login`.

Orden de resolucion:

1. `login` -> login funcional, normalizado con `Trim()` y `ToUpperInvariant()`.
2. Fallback legado solo para compatibilidad temporal:
   - `User.Identity.Name`
   - `usuario`
   - `name`
   - `sub`
3. `usuario_autenticado` no debe usarse si existe `login` valido.

Para usuario id:

1. `usuarioid`
2. `uid`
3. `ClaimTypes.NameIdentifier`

Para alias:

1. `defaulalias`

Para nombre descriptivo:

1. `name`

### Service Contract

Extender de forma backward-compatible `ICurrentUserService` en:

```text
MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs
```

Metodos propuestos:

```csharp
string? Login { get; }
int UsuarioIdInt { get; }
string? Alias { get; }
string? Nombre { get; }
string ResolveLoginOrThrow();
int ResolveUsuarioIdOrThrow();
string ResolveAliasOrThrow();
```

Mantener miembros actuales:

```csharp
string? UserId { get; }
List<string> Permisos { get; }
string? uid { get; }
int UserIdInt { get; }
bool HasPermission(string v);
string? GetClaimValue(string claimType);
```

`UsuarioIdInt` puede ser nuevo y mas explicito, pero `UserIdInt` debe conservarse para no romper consumidores actuales.

### Runtime Validation

El resolver debe validar:

- JWT/contexto HTTP ausente cuando una operacion protegida requiere usuario.
- `login` null, vacio o whitespace.
- `usuarioid` / `uid` / `NameIdentifier` no numerico o menor/igual a cero.
- `defaulalias` ausente cuando el endpoint lo requiere.

Comportamiento esperado:

- Para metodos `Resolve*OrThrow`, lanzar `SecurityException` con mensaje funcional controlado.
- No exponer stacktrace.
- Los controladores mantienen sus bloques `try/catch` actuales y devuelven `AppResponses` compatibles.

### Controller Adoption

Actualizar inicialmente:

- `AlmacenamientoDocumentalController`
- `ReemplazoPdfController`

Cambios esperados:

- Inyectar `ICurrentUserService`.
- Reemplazar `ResolveUsuarioId()` por `_currentUserService.ResolveUsuarioIdOrThrow()`.
- Reemplazar `ResolveUsuario()` por `_currentUserService.ResolveLoginOrThrow()`.
- Reutilizar alias desde `IClaimValidationService` o `_currentUserService.ResolveAliasOrThrow()` sin cambiar contrato de respuesta.
- Eliminar metodos privados duplicados si dejan de usarse.

### Observability

Agregar logs estructurados donde ya exista `ILogger`:

- `Information`: usuario resuelto correctamente en endpoints documentales.
- `Warning`: claim requerido faltante o invalido.

Campos recomendados:

- `requestId` si esta disponible.
- `usuarioId`.
- `login`.
- `alias`.
- `resolverSource` (`JWT_LOGIN`, `JWT_USUARIOID`, `LEGACY_FALLBACK`).

No loguear token JWT completo, passwords, cookies ni headers sensibles.

### Documentation

Crear documento tecnico:

```text
Docs/Architecture/CurrentUserResolver/SCRUM-231-Resolver-Usuario-JWT.md
```

Debe explicar:

- problema detectado en pruebas E2E.
- claims oficiales.
- orden de resolucion.
- compatibilidad legacy.
- controladores adoptados.
- pruebas ejecutadas.

## Alternatives Considered

### Crear `ICurrentUserResolver` nuevo

Descartado para este SCRUM como primera opcion porque ya existe `ICurrentUserService`, esta registrado en DI y es usado por varios servicios. Crear un resolver paralelo aumentaria duplicacion. Solo se justifica si al implementar se demuestra que extender `ICurrentUserService` rompe consumidores existentes.

### Cambiar `TokenService`

Descartado. El token ya emite `login` y `usuarioid`; el error esta en consumidores que no usan esos claims como fuente principal.

### Resolver usuario desde base de datos

Descartado. Para este caso el JWT es source-of-truth suficiente. Consultar BD agregaria latencia, acoplamiento y posibles inconsistencias.

## Testing Strategy

- Unit tests para `CurrentUserService`:
  - login valido desde `login` retorna `LUZ.AGUILERA`.
  - login se normaliza con trim y uppercase invariant.
  - login faltante lanza `SecurityException` en `ResolveLoginOrThrow`.
  - usuario id valido desde `usuarioid`.
  - fallback compatible a `uid`.
  - fallback compatible a `ClaimTypes.NameIdentifier`.
  - usuario id invalido lanza `SecurityException`.
  - alias valido desde `defaulalias`.
- Controller tests:
  - `AlmacenamientoDocumentalController` envia login resuelto al use case.
  - `ReemplazoPdfController` envia login resuelto al servicio.
  - con JWT login valido no se envia `usuario_autenticado`.
- Regression:
  - endpoints mantienen `AppResponses`.
  - errores de claims siguen clasificados como validacion/seguridad.

## Risks

- `ICurrentUserService` ya tiene consumidores existentes; cualquier cambio debe ser aditivo y backward-compatible.
- Algunos tests existentes pueden mockear `ICurrentUserService`; al extender la interface se deben actualizar mocks afectados.
- Si algun flujo legacy dependia del fallback `usuario_autenticado`, debe quedar documentado y no debe afectar los dos controladores objetivo.
