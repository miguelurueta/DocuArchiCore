# Secuencia de autorización

```mermaid
sequenceDiagram
  participant U as Usuario
  participant L as Login
  participant R as RBAC
  participant M as MenuL
  participant A as API
  U->>L: autenticar
  L->>R: resolver permisos activos
  R-->>L: claims perm o fuente no disponible
  L-->>U: JWT (sin secretos en evidencia)
  U->>M: solicitar menú
  M->>R: resolver requisitos por nodo
  R-->>M: requisitos o indisponibilidad
  M-->>U: árbol filtrado
  U->>A: invocar recurso
  A-->>U: permitido o 403
```
