# SCRUM-411 — Cambios técnicos

> Resumen compatible conservado por enlaces existentes. El inventario verificado y la tabla enterprise canónica están en `03-Cambios-Tecnicos.md` y `10-Inventario-Tecnico.md`.

## Repositorios

- `MiApp.Repository`: consulta focal `SolicitaEditorImageContentRepository` con `DapperCrudEngine`, `QueryOptions`, proyección explícita, `DeletedAt IS NULL`, alias empresarial y `Limit=2` para detectar duplicados.
- `MiApp.Services`: validación/normalización, resultado tipado, MIME seguro, integridad, catálogo/factory de errores y sanitización.
- `DocuArchi.Api`: controller autenticado, respuesta binaria, headers, ETag/304 y DI modular.
- `DocuArchiCore`: OpenSpec, pruebas y documentación.

## Decisiones

- Se reutiliza `RaEditorDocumentImage`; no se cambian Models ni DTOs públicos.
- `image/jpg` se normaliza a `image/jpeg`; no se infiere MIME por extensión.
- El tamaño HTTP proviene de `ImageBytes.LongLength`; una divergencia con `FileSize` sólo genera warning sanitizado.
- `GetAllAsync` no ofrece `CancellationToken`; se comprueba cancelación antes y después sin declarar soporte nativo inexistente.
- No hay Range, redirects, filesystem, Base64 ni migración de base de datos.

## Observabilidad

El controller registra inicio y desenlace con `requestId`, `usuarioId` si existe, hash del UID, storage, MIME, tamaños, status, código, etapa, duración y `metaStatus`. Se excluyen UID completo, alias, JWT, bytes, Base64, HTML, SQL y secretos.
