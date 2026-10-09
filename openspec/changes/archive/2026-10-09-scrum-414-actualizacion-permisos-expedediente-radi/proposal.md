## Why

`GET /api/gestion-expedientes/capabilities` publica valores fijos que contradicen los permisos efectivos de creación, edición y alcance archivístico. Este FIX debe proyectar los claims del usuario autenticado y el scope resuelto por la política vigente, sin duplicar autorización ni consultar la tabla legacy en cada solicitud.

## What Changes

- Convertir la capacidad existente a flujo asíncrono con propagación de `CancellationToken`.
- Resolver identidad, alias y claims mediante `ICurrentUserService`.
- Mapear `gd.exp.registrar`, `gd.exp.editar` y `gd.manager.gestion` a los booleanos existentes.
- Obtener `scopeInstrumentos` de `IInstrumentoArchivisticoScopePolicy.ResolveAsync(alias).ScopeEfectivo`.
- Conservar `AppResponses<ExpedienteCapabilitiesDto>` y agregar catálogo de errores seguro, requestId y observabilidad estructurada.
- Actualizar documentación existente de SCRUM-394 y crear documentación verificable de SCRUM-414.
- Cubrir matriz de claims, contrato HTTP, DI, documentación y E2E real.

## Capabilities

### Modified Capabilities
- `jira-scrum-414`: las capacidades generales de expedientes reflejan claims y alcance reales.

### New Capabilities
- Ninguna ruta o capacidad funcional nueva.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-414
- Repositorios modificados: `MiApp.DTOs`, `MiApp.Services`, `DocuArchi.Api` y `DocuArchiCore`.
- Repositorios revisados sin cambios: `MiApp.Repository`, `MiApp.Models` y `DocuArchiCore.Abstractions`.
- Reglas: `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Compatibilidad: misma ruta, wrapper y nombres JSON; cambian los valores para representar la autorización real.
