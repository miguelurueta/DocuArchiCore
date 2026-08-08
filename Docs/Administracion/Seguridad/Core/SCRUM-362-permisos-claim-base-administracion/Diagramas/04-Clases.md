# Clases y dependencias

```mermaid
classDiagram
  class PermissionClaimsOrchestrator {
    +Build(...)
    +BuildAsync(..., remitDestInternoId, defaultDbAlias)
  }
  class IAdministracionClaimsProvider {
    +BuildAsync(uint, string)
  }
  class AdministracionClaimsProvider
  class IRbacPermissionService {
    +ResolveEffectivePermissionsAsync(uint, string)
  }
  class IRbacPermissionRepository {
    +ResolveEffectivePermissionsAsync(uint, string)
  }
  class EffectivePermissionsResolutionDto {
    +bool SourceAvailable
    +IReadOnlyList Permissions
  }
  PermissionClaimsOrchestrator --> IAdministracionClaimsProvider
  IAdministracionClaimsProvider <|.. AdministracionClaimsProvider
  AdministracionClaimsProvider --> IRbacPermissionService
  IRbacPermissionService --> IRbacPermissionRepository
  IRbacPermissionRepository --> EffectivePermissionsResolutionDto
```
