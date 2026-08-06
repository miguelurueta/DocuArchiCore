# Clases

```mermaid
classDiagram
  IRbacPermissionService <|.. RbacPermissionService
  IRbacPermissionRepository <|.. RbacPermissionRepository
  RbacPermissionService --> IRbacPermissionRepository
  RbacPermissionRepository --> EffectivePermissionDto
  RbacPermissionRepository --> MenuPermissionRequirementDto
```
