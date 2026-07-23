# Clases

```mermaid
classDiagram
  class TercerosPlantillaValidacionController {
    +ObtenerFormulario(request)
    +AutocompleteCampo(request)
    +Crear(request)
    +Actualizar(idRegistro, request)
    +Eliminar(idRegistro, request)
  }

  class ITercerosPlantillaValidacionPermissionService {
    +ObtenerPermisos() TerceroPermisosDto
    +ValidarFormulario(request, requestId)
    +ValidarAutocomplete(requestId)
    +ValidarCrear(requestId)
    +ValidarEditar(requestId)
    +ValidarEliminar(requestId)
  }

  class TerceroPermisosDto {
    +bool PuedeAdicionar
    +bool PuedeEditar
    +bool PuedeEliminar
  }

  class ICurrentUserService {
    +Permisos List~string~
    +HasPermission(permission) bool
  }

  TercerosPlantillaValidacionController --> ITercerosPlantillaValidacionPermissionService
  ITercerosPlantillaValidacionPermissionService --> ICurrentUserService
  ITercerosPlantillaValidacionPermissionService --> TerceroPermisosDto
```
