# Atributos y operaciones — ICurrentUserService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["ICurrentUserService [code]"]
  code_Clase : + GetClaimValue(claimType string) string?
  code_Clase : + HasPermission(v string) bool
  code_Clase : + ResolveAliasOrThrow() string
  code_Clase : + ResolveLoginOrThrow() string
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
