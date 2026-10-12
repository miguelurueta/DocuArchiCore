## Why

La corrección integrada de edición de expedientes protege estado, autorregistro, organigrama, responsable y concurrencia, pero conserva brechas verificadas: `edit-model` no expone la identificación histórica del responsable, el responsable inválido usa un error genérico, OpenAPI está incompleto y una lectura posterior al commit puede convertir un éxito confirmado en error. También falta evidencia real de concurrencia MySQL, observabilidad segura y documentación coherente con el código as-built.

## What Changes

- Exponer `identificacionResponsable` únicamente en el contrato de frontera de `edit-model`, de forma nullable y aditiva, sin ampliar el endpoint compartido de detalle ni filtrar PII fuera del alcance.
- Incorporar `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` con HTTP 422 exclusivamente para edición, sin alterar la resolución compartida ni el comportamiento de creación.
- Completar OpenAPI para HTTP 422 en `edit-model`, `rowVersion` obligatorio y opaco, y HTTP 409 por concurrencia.
- Construir el resultado exitoso con datos conocidos antes del commit y eliminar toda lectura imprescindible posterior al commit.
- Completar observabilidad estructurada y sanitizada para éxito, error funcional, acceso denegado, concurrencia y fallo técnico.
- Añadir pruebas de contrato y regresión en repositorios propietarios, incluyendo concurrencia y rollback con MySQL desechable, más el E2E focal bajo `Tools/e2e-agent`.
- Actualizar la documentación canónica existente de SCRUM-402; no crear una arquitectura documental paralela.
- Mantener sin cambios rutas, esquema, creación, permisos, estado funcional, autorregistro, identidad contextual de ciclos y atomicidad ya integrada.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `jira-scrum-402`: Completa el contrato observable y la evidencia operativa de la edición de expedientes sin reimplementar ni relajar la corrección ya archivada.

## Impact

- Jira: `SCRUM-423`, corrección diferencial sobre el baseline de `SCRUM-402` y del cambio archivado `correccion-integridad-edicion-expediente`.
- Gobierno: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- Endpoints modificados: `GET /api/gestion-expedientes/{idExpediente}/edit-model` y `PUT /api/gestion-expedientes/{idExpediente}`.
- Repositorios con implementación:
  - `MiApp.DTOs`: proyección de edición específica y documentación del token.
  - `MiApp.Repository`: resultado estable sin lectura posterior al commit y pruebas de persistencia real.
  - `MiApp.Services`: mapeo histórico, validación específica del responsable y observabilidad.
  - `DocuArchi.Api`: contrato OpenAPI, mapeo HTTP y pruebas de controller/contrato.
  - `DocuArchiCore`: coordinación OpenSpec, documentación canónica y E2E; sin código productivo ni pruebas C# nuevas.
- Repositorios explícitamente sin cambio: `MiApp.Models`, `DocuArchiCore.Abstractions` y `DocuArchiCore.Web`.
- Fuera de alcance: frontend React, creación de expedientes, cambios de esquema, nuevas rutas, reapertura/cierre y cualquier trabajo de Editor, Workflow o Radicación.
