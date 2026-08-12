# Componentes verificados

```mermaid
classDiagram
  ICurrentUserService --> MenuL
  IRbacPermissionService --> MenuL
  MenuL --> RaMenuPrincipal
  AdministracionClaimsProvider --> IRbacPermissionService
  MenuController --> IMenuL
  MenuController --> ICurrentUserService
```
