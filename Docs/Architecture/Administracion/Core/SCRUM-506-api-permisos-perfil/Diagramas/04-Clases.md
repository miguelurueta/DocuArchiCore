# Clases, puertos y contratos

Relaciones verificadas de implementación/constructor; colaboradores adicionales constan en el inventario. Sesión/unidad preexistentes se incluyen por compartir el archivo afectado.

```mermaid
classDiagram
class code_controller["RbacPermisosPerfilController [code]"]
class code_service["RbacPermisosPerfilService [code]"]
class code_repo["RbacPermisosPerfilRepository [code]"]
class code_service_port["IRbacPermisosPerfilService [code]"]
class code_repo_port["IRbacPermisosPerfilRepository [code]"]
class code_sesion["RbacSesionRepositorio [code]"]
class code_unidad["RbacUnidadTrabajo [code]"]
class code_unidad_port["IRbacUnidadTrabajo [code]"]
class code_body["RbacCambioPermisoPerfilDto [code]"]
class code_result["RbacResultadoPermisoPerfilDto [code]"]
class code_estado["RbacEstadoPermisoPerfil [code]"]
class code_map["RbacPermisosPerfilMapping [code]"]
class code_di["AdministracionServiceCollectionExtensions [code]"]
code_service ..|> code_service_port
code_repo ..|> code_repo_port
code_unidad ..|> code_unidad_port
code_controller --> code_service_port
code_service --> code_repo_port
```
