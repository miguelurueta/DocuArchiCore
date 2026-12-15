# Atributos y operaciones — CurrentUserService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["CurrentUserService [code]"]
  code_Clase : - IHttpContextAccessor _httpContextAccessor
  code_Clase : + CurrentUserService(accessor IHttpContextAccessor)
  code_Clase : + GetClaimValue(claimType string) string?
  code_Clase : - GetFirstClaimValue(params claimTypes string[]) string?
  code_Clase : + HasPermission(permission string) bool
  code_Clase : - NormalizeLogin(value string?) string?
  code_Clase : - NormalizeText(value string?) string?
  code_Clase : + ResolveAliasOrThrow() string
  code_Clase : - ResolveLegacyLogin() string?
  code_Clase : + ResolveLoginOrThrow() string
  code_Clase : - ResolveUsuarioIdOrDefault() int
  code_Clase : + ResolveUsuarioIdOrThrow() int
  code_Clase : + string? Alias
  code_Clase : + string? Login
  code_Clase : + string? Nombre
  code_Clase : + List~string~ Permisos
  code_Clase : + string? uid
  code_Clase : + string? UserId
  code_Clase : + int UserIdInt
  code_Clase : + int UsuarioIdInt
```
