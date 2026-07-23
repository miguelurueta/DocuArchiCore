# Secuencia

```mermaid
sequenceDiagram
  participant F as Frontend
  participant C as TercerosController
  participant P as PermissionService
  participant S as TercerosService
  participant R as Repository

  F->>C: Request con Bearer JWT
  C->>C: Validar defaulalias
  C->>P: Validar permiso requerido
  alt Sin permiso
    P-->>C: AppResponses error
    C-->>F: 400 TERCEROS_PERMISOS_FORBIDDEN
  else Autorizado
    C->>P: ObtenerPermisos()
    C->>S: Ejecutar caso de uso
    S->>R: Consultar/guardar datos
    R-->>S: Resultado
    S-->>C: AppResponses success
    C-->>F: 200 OK
  end
```
