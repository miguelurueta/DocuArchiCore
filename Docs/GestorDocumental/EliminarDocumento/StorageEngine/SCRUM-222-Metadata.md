# SCRUM-222 - Metadata

- Jira: `SCRUM-222`
- Título: `IMPLEMENTACION-VALIDAR-PERMISOS-ELIMINAR-GABINETE`
- Change OpenSpec: `scrum-222-implementacion-validar-permisos-eliminar`
- Módulo nuevo: `DA_CONSULTA_LIBRE`
- Regla nueva: `DeleteDocuarchiGabinetePermissionRule`
- Order regla nueva: `35`
- Código de bloqueo: `DELETE_FORBIDDEN_OWNER`
- Política: `GROUP -> USER` con `DENY` por ausencia total
- Repos impactados con código:
  - `DocuArchi.Api`
  - `MiApp.Services`
  - `MiApp.Repository`
  - `MiApp.Models`
  - `DocuArchiCore` (tests y documentación)
