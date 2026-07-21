# SCRUM-333 - Crear tercero/remitente

SCRUM: SCRUM-333
Modulo: Radicacion / TercerosRemitentes
Objetivo: exponer una API REST para crear terceros/remitentes en la plantilla de validacion asociada a `idScript`.

Repos impactados:
- DocuArchi.Api
- MiApp.DTOs
- MiApp.Services
- MiApp.Repository
- DocuArchiCore

Contratos afectados:
- `POST /api/PlantillaRadicado/terceros`
- `AppResponses<TerceroOperacionResponseDto>`

Resumen funcional:
- El backend valida `defaulalias` y permiso `DocuArchiRAClaims.TerceroAdicionar`.
- El service resuelve metadata por `idScript`, valida campos permitidos, obligatorios y unicidad.
- El repository persiste usando `DapperCrudEngine` y `QueryOptions`.
- La respuesta retorna `rowTom` con `idValue` basado en primary key y `texValue` compuesto desde identificacion/nombre.

Fuera de alcance:
- Migrar UI legacy, TomSelect, jQuery, ASMX o estados DOM.
- Cambiar estructura fisica de tablas.
- Crear modelos fijos para tablas dinamicas de plantilla.

