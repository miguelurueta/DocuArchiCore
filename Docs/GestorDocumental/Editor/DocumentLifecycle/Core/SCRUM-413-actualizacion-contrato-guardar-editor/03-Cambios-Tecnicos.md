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

## Persistencia

No cambia el esquema. Se reutilizan `ra_editor_documents`, `ra_editor_document_context`, `ra_editor_document_images` y `ra_editor_document_image_links`. El repositorio especializado sigue siendo apropiado porque las operaciones comparten una transacción compuesta; no corresponde reemplazarlo por CRUD independiente.

## Política de actualización

- Pareja solicitada diferente: conflicto.
- Pareja omitida: se hidrata desde el documento existente.
- Pareja persistida parcial: conflicto de integridad.
- `CreatedBy`: se conserva.
- `UpdatedBy`: `usuarioid` autenticado.

