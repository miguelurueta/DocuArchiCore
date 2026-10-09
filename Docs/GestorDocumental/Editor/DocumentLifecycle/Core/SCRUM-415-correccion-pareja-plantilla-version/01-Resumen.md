# SCRUM-415 — Corrección de pareja plantilla/versión

## Objetivo

Garantizar que la identidad de plantilla entregada por resolve corresponda exactamente a la versión y al HTML seleccionados.

## Alcance revisado

Repositorios incluidos: `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Services`, `MiApp.Repository` y `DocuArchiCore`. `MiApp.Models` se verificó como dependencia sin cambios. La implementación funcional está limitada al DTO interno y a los servicios de contenido inicial/resolución; endpoints, repositorios y tablas no cambian.

## Resultado

En modo `initial`, la definición, la versión y el HTML proceden ahora de una sola selección. `ServiceInitialContentEditor.GetInitialContentAsync` transporta `TemplateDefinitionId` junto con `TemplateVersion`; `ServiceResolveEditorDocument.ResolveAsync` copia esa pareja sin volver a buscar la definición por código.

La respuesta pública conserva `templateDefinitionId` y `templateVersion`. El frontend debe enviar esos valores sin alterarlos como `templateId` y `templateVersion` a `full-save`.

## Fuera de alcance

No se crean endpoints, tablas, migraciones ni lógica frontend; tampoco se corrigen datos históricos. La auditoría SQL documentada es sólo lectura.
