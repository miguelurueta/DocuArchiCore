# Secuencia

```mermaid
sequenceDiagram
  participant L as Login Gestion Documental
  participant P as Proveedor claims ADM
  participant S as Servicio RBAC
  participant R as Repositorio
  participant D as MySQL por DefaultAlias
  L->>P: id_Remit_Dest_Int y alias resueltos por backend
  P->>S: resolver permisos efectivos
  S->>R: usuario y alias
  R->>D: consultas parametrizadas
  D-->>R: relaciones activas
  R-->>S: permisos distintos + disponibilidad
  S-->>P: resultado RBAC
  alt fuente disponible
    P-->>L: claims perm ADM_* distintos
  else fuente no disponible
    P-->>L: cero ADM_* y observabilidad sanitizada
  end
```
