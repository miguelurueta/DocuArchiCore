# SCRUM-413: contrato resolve y full-save del editor

Se corrigió el ciclo de vida existente del documento Tiptap sin crear endpoints ni fuentes de carga paralelas. `resolve` entrega la plantilla y versión reales; `full-save` obtiene la auditoría del JWT, preserva creador y metadatos en actualización, valida la pertenencia del documento al contexto y conserva la transacción documento + contexto + imágenes.

## Alcance verificado

| Repositorio | Revisión | Cambio funcional |
|---|---|---|
| DocuArchi.Api | Controllers resolve/full-save y DI existente | Sí |
| MiApp.DTOs | DTOs resolve/full-save | Sí |
| MiApp.Services | Resolución, guardado y errores | Sí |
| MiApp.Repository | Repositorios por ID, contexto, guardado e imágenes | No; se reutilizan |
| MiApp.Models | `RaEditorDocument` y contexto | No; la tabla ya contiene los campos |
| DocuArchiCore | Pruebas y documentación | Sí |

No se modificaron rutas públicas ni casing JSON. `createdBy` y `updatedBy` permanecen temporalmente en el request por compatibilidad, pero están obsoletos y se ignoran.

## Documentación histórica relacionada

- [Resolve SCRUM-154](../../../SCRUM-154-Implementacion-Detallada-ResolveEditorDocument.md)
- [Full-save SCRUM-148](../../../SCRUM-148-Implementacion-Detallada-FullSaveEditorDocument.md)

Esta carpeta es la fuente vigente para el contrato conjunto. Los documentos históricos describen las implementaciones originales.

## Corrección posterior SCRUM-415

En modo `initial`, `ServiceInitialContentEditor` transporta desde SCRUM-415 el `TemplateDefinitionId` de la misma selección que produjo `TemplateVersion` y el HTML. `ServiceResolveEditorDocument` consume esa pareja directamente y ya no vuelve a resolver el ID por `TemplateCode`. El detalle y su evidencia están en `../SCRUM-415-correccion-pareja-plantilla-version/`.
