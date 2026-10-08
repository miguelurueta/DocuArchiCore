## Why

El contrato actual del editor no permite completar con seguridad el ciclo `resolve -> full-save -> resolve`: `resolve` omite `templateVersion`, representa una plantilla ausente con `0` y `full-save` confía en `createdBy`/`updatedBy` enviados por el cliente. Además, una actualización que omite metadatos puede borrar la plantilla persistida.

## What Changes

- Extender `EditorResolveDocumentResponseDto` con `templateVersion` y hacer nullable la pareja de plantilla.
- Devolver en `initial` y `existing` el ID y versión reales, sin valores mágicos.
- Obtener el actor de auditoría exclusivamente del claim JWT `usuarioid`; `defaulalias` conserva únicamente su responsabilidad de seleccionar empresa/base.
- Preservar `CreatedBy`, `TemplateId` y `TemplateVersion` en actualizaciones; rechazar cambios de plantilla no autorizados y documentos ajenos al contexto.
- Estandarizar errores con `Code`, `UserMessage`, `requestId` y estado HTTP funcional, sin propagar excepciones crudas.
- Agregar pruebas de controller, service y serialización para los contratos corregidos y documentar la integración frontend.

## Capabilities

### Modified Capabilities

- `editor-document-resolve-contract`: resolve expone documento, plantilla y versión persistidos o resueltos de forma coherente.
- `editor-document-full-save-contract`: full-save usa identidad autenticada, conserva metadatos y mantiene la escritura atómica.

## Impact

- Jira: `SCRUM-413`.
- `DocuArchi.Api`: controllers existentes de resolve y full-save.
- `MiApp.DTOs`: DTOs existentes de respuesta resolve y request full-save.
- `MiApp.Services`: servicios existentes y catálogo de errores del ciclo del documento.
- `DocuArchiCore`: pruebas y documentación técnica.
- `MiApp.Repository` y `MiApp.Models`: revisados; no requieren cambios de código.
- Reglas: `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Contexto multi-repo: `openspec/context/multi-repo-context.md`.
