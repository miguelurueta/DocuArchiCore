# SCRUM-148 — Implementación Detallada: Full Save Editor Document (Catálogo)

> Contrato vigente actualizado por SCRUM-413 sobre los endpoints existentes `resolve` y `full-save`.

## Participantes modificados

- `ResolveEditorDocumentController.Resolve(..., CancellationToken)`
- `IServiceResolveEditorDocument.ResolveAsync(..., string? requestId, CancellationToken)`
- `FullSaveEditorDocumentController.FullSave(FullSaveEditorDocumentRequestDto, CancellationToken)`
- `IServiceFullSaveEditorDocument.FullSaveAsync(FullSaveEditorDocumentRequestDto, string defaultDbAlias, string actor, string? requestId, CancellationToken)`
- `EditorResolveDocumentResponseDto`
- `FullSaveEditorDocumentRequestDto`
- `EditorDocumentErrorCatalog` y `EditorDocumentErrorResponseFactory`

Los repositorios y modelos existentes se reutilizan; SCRUM-413 no agrega tablas, endpoints ni repositorios.

## Flujo resolve

1. El controller valida `defaulalias`, parámetros y cancelación.
2. El servicio resuelve la definición activa de `contextCode + entityId`.
3. Si existe documento, devuelve `mode=existing`, `documentId`, plantilla/versión persistidas, HTML e imágenes.
4. Si no existe, construye `mode=initial` con la plantilla y versión realmente resueltas.
5. Una pareja parcial o no positiva falla con `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID`; no se fabrican `0` ni versión `1`.

## Flujo transaccional full-save

1. El controller valida por separado `defaulalias` y el actor JWT `usuarioid`.
2. El servicio abre conexión y transacción y resuelve el catálogo de contexto.
3. En actualización, carga el documento por ID y confirma que pertenece al `contextCode + entityId` activo.
4. Preserva `CreatedBy`; sólo actualiza `UpdatedBy` con el actor autenticado.
5. Si la pareja de plantilla se omite, conserva la persistida; si cambia, rechaza antes de escribir.
6. Guarda el documento con `IGuardaEditorDocumentRepository.GuardaEditorDocumentAsync` y exige `DocumentId > 0`.
7. Guarda la relación de contexto y sincroniza imágenes en la misma transacción.
8. Ejecuta `COMMIT` y relee el documento; cualquier fallo ejecuta `ROLLBACK`.

## Normalización y seguridad

- `ContextCode`: `Trim().ToUpperInvariant()`.
- `ImageUids`: `Trim`, remover vacíos y `Distinct` case-insensitive.
- `createdBy` y `updatedBy` del body son obsoletos e ignorados.
- Los errores exponen código funcional, mensaje seguro, estado HTTP y `requestId`; no exponen SQL, JWT, HTML ni excepciones crudas.
- La cancelación se propaga desde ambos controllers a los servicios modificados.

## Pruebas y detalle

La evidencia, contratos e inventario estructural están en `DocumentLifecycle/Core/SCRUM-413-actualizacion-contrato-guardar-editor/`.

