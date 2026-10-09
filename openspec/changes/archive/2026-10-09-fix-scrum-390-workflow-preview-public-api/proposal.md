## Why

SCRUM-390 implementó el preview de transiciones en `DocuArchiCore`, pero el host público real es `DocuArchi.Api`; por ello el endpoint no forma parte del ensamblado, Swagger ni middleware de autenticación de la API desplegable. La corrección publica el contrato existente en el host correcto sin proxy, sin duplicar lógica y sin cambiar reglas Ruta/Flujo.

## What Changes

- Mover `WorkflowTransitionPreviewController` desde `DocuArchiCore` a `DocuArchi.Api` y conservar ruta, autorización, contrato, cancelación y traducción HTTP.
- Integrar el grafo preview en `DocuArchi.Api.Infrastructure.DependencyInjection.WorkflowTerminarServiceCollectionExtensions`, reutilizando `ICurrentUserService` y el dialecto seleccionado por `DbEngine`.
- Retirar de `DocuArchiCore` el controller, la composición DI exclusiva y su invocación en `Program.cs`.
- Actualizar pruebas de contrato, assembly, DI, Swagger/autorización y ausencia de duplicados.
- Corregir documentación y contratos de diagramas de SCRUM-390 para señalar el controller de `DocuArchi.Api`.
- No cambiar DTOs, modelos, servicios, repositorios, SQL, reglas Ruta/Flujo, `tokenVersion` ni el POST de terminación.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `jira-scrum-390`: especificar que el endpoint autenticado de preview y su composición se publican exclusivamente desde `DocuArchi.Api`, sin proxy ni controller ejecutable duplicado en `DocuArchiCore`.

## Impact

- Contexto obligatorio: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.
- `DocuArchi.Api`: controller público y registros DI del grafo preview.
- `DocuArchiCore`: retiro del host incorrecto, actualización de pruebas, documentación y OpenSpec.
- `MiApp.DTOs`, `MiApp.Models`, `MiApp.Services`, `MiApp.Repository` y `DocuArchiCore.Abstractions`: sin cambios de código; se reutilizan contratos e implementaciones existentes.
- API pública: conserva `GET /api/workflow/tareas/{idTarea}/transiciones`; cambia únicamente el assembly/host que la publica.
