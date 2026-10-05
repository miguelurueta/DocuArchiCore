# SCRUM-411 — Lectura autenticada de imágenes del editor

## Objetivo

Mantener una descripción verificable del endpoint binario y de sus componentes reales, sin atribuir capacidades ausentes al código.

## Resultado implementado

`GET /api/gestor-documental/editor/images/{imageUid}/content` recupera los bytes de una imagen activa almacenada en `ra_editor_document_images`. El endpoint requiere `[Authorize]`, obtiene `defaulalias` mediante `IClaimValidationService`, consulta sólo la base de esa empresa y devuelve PNG, JPEG o WebP como binario. El éxito no usa JSON ni Base64.

## Alcance de esta revisión

### Repos

| Repositorio | Área revisada | Papel |
|---|---|---|
| `DocuArchi.Api` | Controller y extensión DI de Gestor Documental | Frontera HTTP, claim, headers, ETag, logging y composición |
| `MiApp.Services` | Service, resultados y errores de ImageContent; claim validation reutilizado | Normalización, reglas, catálogo/factory y sanitización |
| `MiApp.Repository` | Repository ImageContent y contratos focales de DapperCrudEngine | QueryOptions, proyección, alias, activo y duplicados |
| `MiApp.Models` | `RaEditorDocumentImage` | Modelo persistente reutilizado, sin modificación |
| `MiApp.DTOs` | `AppResponses<T>`, `AppMeta`, `AppError` | Envelope de error reutilizado, sin modificación |
| `DocuArchiCore` | OpenSpec, documentación, pruebas y workflow CI | Evidencia y validación documental |

## Límites verificados

- No se modificaron upload, full-save, resolve, limpieza, DTOs compartidos ni Models.
- No existe autorización por vínculo/propietario en esta implementación; la frontera es empresa + UID opaco.
- No existe soporte Range, filesystem, redirect ni URL pública.
- `IDapperCrudEngine.GetAllAsync<T>` no acepta `CancellationToken`; repository y service sólo verifican cancelación antes y después.
- El controller declara `403`, pero no agrega una política específica; sólo pudo verificarse `[Authorize]` y la configuración existente.
- El E2E real encontró y permitió corregir que la base empresarial usa columnas `snake_case`: el repository focal ahora proyecta alias C# desde esos nombres reales.
- La base probada no contenía una imagen activa reutilizable; el E2E crea una fila marcada reversible, verifica cero modificaciones durante las lecturas y confirma su eliminación.
- La prueba documental valida estructura y firmas compiladas, no demuestra por sí sola fidelidad conductual completa ni cobertura de todos los casos de uso.

## Flujo compatible

### Endpoint

`guardar-imagen → imageUid → Tiptap conserva metadata → full-save sincroniza UIDs → resolve recupera HTML/metadata → GET content recupera Blob autenticado`.

## Documentos de referencia

- Casos de uso y requisitos: `02-Modelo-De-Requerimientos.md`.
- Inventario completo: `10-Inventario-Tecnico.md`.
- Contrato de diagramas: `Diagramas/diagram-contract.json`.
- Evidencia de pruebas: `07-Pruebas.md`.
