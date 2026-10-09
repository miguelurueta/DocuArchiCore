# Cambios técnicos

| Repositorio | Archivo | Cambio |
|---|---|---|
| MiApp.DTOs | `DTOs/GestorDocumental/Editor/EditorResolveDocumentResponseDto.cs` | ID nullable y nueva versión nullable |
| MiApp.DTOs | `DTOs/GestorDocumental/Editor/FullSaveEditorDocumentRequestDto.cs` | Auditoría del body marcada obsoleta |
| DocuArchi.Api | `Controllers/GestorDocumental/Editor/ResolveEditorDocumentController.cs` | requestId, cancelación y HTTP desde catálogo |
| DocuArchi.Api | `Controllers/GestorDocumental/Editor/FullSaveEditorDocumentController.cs` | validación separada de alias/actor |
| MiApp.Services | `Service/GestorDocumental/Editor/ServiceResolveEditorDocument.cs` | propaga plantilla/versión reales |
| MiApp.Services | `Service/GestorDocumental/Editor/ServiceFullSaveEditorDocument.cs` | carga previa, pertenencia, auditoría y preservación |
| MiApp.Services | `Service/GestorDocumental/Editor/EditorDocumentErrors.cs` | catálogo y factory de errores seguros |
| MiApp.Repository | `Repositorio/GestorDocumental/Editor/GuardaEditorDocumentRepository.cs` | SQL de insert/update/relectura alineado a columnas físicas `snake_case` |
| MiApp.Repository | `Repositorio/GestorDocumental/Editor/GuardaEditorDocumentContextRepository.cs` | validación de existencia por `document_id` real |
| MiApp.Repository | `Repositorio/GestorDocumental/Editor/SincronizaEditorDocumentImagesRepository.cs` | consultas y enlaces de imágenes alineados a columnas físicas `snake_case` |
| MiApp.Models | `Models/GestorDocumental/Editor/RaEditorDocument*.cs` | atributos de columna físicos y nombres JSON camelCase del documento |
| DocuArchiCore | `Tools/e2e-agent/test/scrum413EditorDocumentLifecycle.live.e2e.test.js` | E2E real, validaciones QA, commit/rollback y limpieza |
| MiApp.DTOs (SCRUM-415) | `DTOs/GestorDocumental/Editor/EditorInitialContentResponseDto.cs` | Transporta el ID exacto de la definición seleccionada |
| MiApp.Services (SCRUM-415) | `Service/GestorDocumental/Editor/ServiceInitialContentEditor.cs` | Devuelve ID, código, versión y HTML de una sola selección |
| MiApp.Services (SCRUM-415) | `Service/GestorDocumental/Editor/ServiceResolveEditorDocument.cs` | Elimina la segunda resolución por código en modo initial |

## Persistencia

No cambia el esquema. Se reutilizan `ra_editor_documents`, `ra_editor_document_context`, `ra_editor_document_images` y `ra_editor_document_image_links`. La E2E real detectó SQL heredado con nombres PascalCase incompatibles con las columnas físicas `snake_case`; se corrigieron los mapeos existentes. El repositorio especializado sigue siendo apropiado porque las operaciones comparten una transacción compuesta; no corresponde reemplazarlo por CRUD independiente.

## Política de actualización

- Pareja solicitada diferente: conflicto.
- Pareja omitida: se hidrata desde el documento existente.
- Pareja persistida parcial: conflicto de integridad.
- `CreatedBy`: se conserva.
- `UpdatedBy`: `usuarioid` autenticado.
