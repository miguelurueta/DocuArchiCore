## Why

La política moderna de terminación de Radicación ya distingue `WorkflowConnectorSelection`,
`WorkflowManagedDestination` y `CloseRadication`, pero el composition root registra
`UnavailableWorkflowTerminationPolicyGateway`. Por ello, las modalidades Workflow fallan
cerradas incluso cuando la tarea es válida. SCRUM-417 debe activar un gateway real sin
duplicar reglas de Workflow ni anunciar `Enviar a gestión` mientras su preview y comando
compartidos no sean ejecutables de extremo a extremo.

## What Changes

- Ampliar el contexto interno confiable que Radicación entrega al gateway Workflow.
- Implementar un gateway que reutilice autorización, identidad y lectura de tarea activa.
- Validar de forma única propietario y relación tarea–estado de Radicación.
- Para selección de conector, devolver únicamente la URI canónica de preview.
- Para destino gestionado, delegar en la capacidad compartida; si no existe o no es
  ejecutable, devolver `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`.
- Sustituir el adaptador indisponible como registro productivo predeterminado mediante DI
  modular, manteniendo la consulta de política sin escrituras.
- Incorporar pruebas focales, DI, regresión y documentación técnica canónica.

## Capabilities

### New Capabilities

- `jira-scrum-417`: gateway autorizado entre la política de Radicación y las capacidades de
  Workflow/Terminar.

### Modified Capabilities

- `jira-scrum-374`: la política de terminación resuelve modalidades Workflow mediante un
  gateway real y conserva falla cerrada para capacidades no ejecutables.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-417
- Implementación: `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api`.
- Coordinación, pruebas integradas y documentación: `DocuArchiCore`.
- `MiApp.Repository` ajusta exclusivamente la materialización Dapper de la fila read-only de
  preparación Radicación, sin cambiar consulta ni semántica.
- Sin cambios: `MiApp.DTOs`, `DocuArchiCore.Abstractions`, `DocuArchiCore.Web` y frontend React.
- Sin cambios de esquema, rutas públicas ni semántica de `CloseRadication`.
