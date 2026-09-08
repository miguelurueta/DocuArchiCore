## Why

`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` expone `Meta.DocumentId`, pero no el contrato completo que el frontend necesita para invocar la eliminación documental real. Como resultado, `eliminar_item` no puede construir el DELETE estricto y el endpoint `action` puede informar una eliminación que no ocurrió.

## What Changes

- El frontend enviará `SourceModule` explícitamente en el body de `query`.
- El backend normalizará ese valor con el catálogo de DELETE y publicará por fila `Meta.IdAlmacen`, `Meta.NombreGabinete`, `Meta.SourceModule` y `Meta.CanDelete`.
- `DocumentId` se conserva para compatibilidad de visualización.
- La acción `eliminar_item` declarará el mapeo de los tres parámetros hacia el DELETE existente y el endpoint `action` dejará de devolver `Operation=deleted` ficticio.

## Capabilities

### New Capabilities
- jira-scrum-368: Corrección compatible del contrato de eliminación de ListaDocumentosRadicados.

### Modified Capabilities
- None.

## Security boundary

El valor enviado por frontend solamente aporta el contexto de origen de la pantalla. El backend lo normaliza antes de incluirlo en la metadata y el endpoint DELETE vuelve a ejecutar sus validaciones de autorización, ownership y reglas de negocio; la metadata nunca concede permiso para borrar.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-368
- OpenSpec change path: openspec/changes/scrum-368-fix-contrato-lista-documentos-radicados/
- Multi-repo context reference: openspec/context/multi-repo-context.md
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
