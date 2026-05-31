# SCRUM-231 - Resolver usuario autenticado desde JWT

## Objetivo

Normalizar la resolucion del usuario autenticado para operaciones documentales auditables.

El caso que origino el cambio fue una prueba E2E de almacenamiento donde el JWT era valido, pero el backend terminaba usando `usuario_autenticado` en lugar del login real `LUZ.AGUILERA`.

## Source-of-truth

La fuente principal es el JWT emitido por `TokenService.CrearToken`.

Claims oficiales usados:

- `login`: login funcional del usuario.
- `usuarioid`: id numerico principal.
- `uid`: id numerico compatible.
- `ClaimTypes.NameIdentifier`: id numerico compatible.
- `defaulalias`: alias de modulo/base requerido por endpoints documentales.
- `name`: nombre descriptivo.

## Orden de resolucion

Login:

1. `login`
2. `User.Identity.Name`
3. `usuario`
4. `name`
5. `sub`

Regla: si `login` existe, se usa como fuente principal y se normaliza con `Trim()` + `ToUpperInvariant()`.

Usuario id:

1. `usuarioid`
2. `uid`
3. `ClaimTypes.NameIdentifier`

Alias:

1. `defaulalias`

## Validacion runtime

El servicio central expone metodos estrictos:

```csharp
string ResolveLoginOrThrow();
int ResolveUsuarioIdOrThrow();
string ResolveAliasOrThrow();
```

Si un valor requerido falta o es invalido, se lanza `SecurityException` con mensaje funcional controlado. Los controladores mantienen sus `try/catch` y responden con `AppResponses` compatibles.

## Servicio central

El cambio evoluciona el servicio existente:

```text
MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs
```

No se crea un resolver paralelo porque `ICurrentUserService` ya existe, esta registrado en DI y tiene consumidores actuales.

Miembros compatibles conservados:

- `UserId`
- `uid`
- `UserIdInt`
- `Permisos`
- `HasPermission`
- `GetClaimValue`

Miembros agregados:

- `Login`
- `UsuarioIdInt`
- `Alias`
- `Nombre`
- `ResolveLoginOrThrow`
- `ResolveUsuarioIdOrThrow`
- `ResolveAliasOrThrow`

## Controladores adoptados

Adopcion inicial:

- `AlmacenamientoDocumentalController`
- `ReemplazoPdfController`

Cambios aplicados:

- Inyeccion de `ICurrentUserService`.
- Reemplazo de `ResolveUsuarioId()` privado.
- Reemplazo de `ResolveUsuario()` privado.
- Eliminacion del fallback normal a `usuario_autenticado` para JWT con `login` valido.

## Compatibilidad

No cambia:

- frontend.
- rutas.
- verbos HTTP.
- request DTOs.
- response DTOs.
- `AppResponses`.
- autorizacion.
- roles.
- permisos.
- repositorios.
- modelos.
- base de datos.

## Pruebas

Casos cubiertos:

- `login=LUZ.AGUILERA` se resuelve como `LUZ.AGUILERA`.
- `login` con espacios/minusculas se normaliza.
- login faltante falla de forma controlada.
- `usuarioid` valido se resuelve.
- fallback de usuario id por `uid`.
- fallback de usuario id por `ClaimTypes.NameIdentifier`.
- usuario id invalido falla de forma controlada.
- `defaulalias` valido se resuelve.
- alias faltante falla de forma controlada.
- almacenamiento pasa login real al use case.
- reemplazo PDF pasa login real al service.

## Riesgo residual

El fallback legacy de login se conserva temporalmente para compatibilidad. La regla operacional es que los flujos JWT normales deben usar `login`; `usuario_autenticado` no debe aparecer cuando el token trae login valido.
