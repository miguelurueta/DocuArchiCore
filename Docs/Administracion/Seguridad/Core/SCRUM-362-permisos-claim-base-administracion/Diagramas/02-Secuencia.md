# Secuencia de login

```mermaid
sequenceDiagram
  participant C as Cliente
  participant L as Login Gestion Documental
  participant O as Orquestador
  participant P as Proveedor ADM
  participant R as Repository RBAC
  participant DB as DB por alias
  participant J as JWT
  C->>L: credenciales/modulo
  L->>O: modelos legacy + id_Remit_Dest_Int + alias backend
  O->>P: resolver ADM_*
  P->>R: userId, DefaultAlias
  R->>DB: QueryOptions parametrizados
  alt fuente disponible
    DB-->>R: permisos activos
    R-->>P: disponible + permisos
    P-->>O: claims perm ADM_*
  else fuente no disponible
    DB-->>R: error/esquema ausente
    R-->>P: no disponible
    P-->>O: cero ADM_* + log sanitizado
  end
  O-->>L: claims legacy + ADM_*
  L->>J: firmar token
  J-->>C: JWT
```
