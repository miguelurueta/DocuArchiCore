## Why

Las imágenes cargadas por el editor Tiptap se almacenan en `ra_editor_document_images`, pero el frontend no dispone de un contrato autenticado para recuperar sus bytes. El `imageUid` identifica el recurso y no es una URL; usar `publicUrl ?? imageUid` produce imágenes rotas y puede inducir una exposición pública incorrecta.

## What Changes

- Agregar `GET /api/gestor-documental/editor/images/{imageUid}/content` con autenticación JWT y aislamiento por el claim `defaulalias`.
- Consultar una única imagen activa por `ImageUid` mediante `DapperCrudEngine` y `QueryOptions`, detectando duplicados y fallos de infraestructura.
- Devolver bytes originales con MIME seguro, headers de protección, ETag y soporte condicional `304`, sin Base64 ni envelope JSON en éxito.
- Mantener los contratos actuales de upload, full-save y resolve, incluido `PublicUrl = null` para almacenamiento DB protegido.
- Incorporar catálogo/factory de errores sanitizados, observabilidad sin datos sensibles, pruebas automatizadas y documentación de consumo con Blob/ObjectURL.
- Mantener un inventario técnico y cuatro diagramas trazables a archivos y símbolos compilados mediante una prueba documental integrada al perfil CI `docs`.
- Incorporar un E2E live reproducible con JWT, base empresarial y concurrencia; registrar como fallo cualquier divergencia real de esquema o contrato sin sustituirla por mocks.

## Capabilities

### New Capabilities

- `editor-image-content`: lectura autenticada y multiempresa del contenido binario de imágenes activas del editor.

### Modified Capabilities

- `editor-image-upload`: se corrige únicamente la guía de consumo; el contrato de upload no cambia.
- `editor-document-resolve`: se documenta que el HTML/metadata se resuelve por separado de los bytes protegidos.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-411
- Implementación: `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`.
- Sin cambio contractual: `MiApp.DTOs`, `MiApp.Models`, upload, full-save y resolve.
- Pruebas, OpenSpec y documentación: `DocuArchiCore`.
- Validación documental: `tests/TramiteDiasVencimiento.Tests/Scrum411DocumentationContractTests.cs`, contrato explícito `Diagramas/diagram-contract.json` y filtro del workflow reutilizable.
- Referencias obligatorias: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
