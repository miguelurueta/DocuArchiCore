# SCRUM-334 - Editar tercero/remitente

SCRUM: SCRUM-334
Modulo: Radicacion / TercerosRemitentes
Objetivo: exponer una API REST para editar terceros/remitentes existentes en la plantilla de validacion asociada a `idScript`.

Repos impactados:
- DocuArchi.Api
- MiApp.DTOs
- MiApp.Services
- MiApp.Repository
- DocuArchiCore

Contratos afectados:
- `PUT /api/PlantillaRadicado/terceros/{idRegistro}`
- `AppResponses<TerceroOperacionResponseDto>`

Resumen funcional:
- El backend valida `defaulalias` y permiso `DocuArchiRAClaims.TerceroEditar`.
- El service resuelve metadata por `idScript`, confirma que `idRegistro` existe y no esta duplicado por primary key.
- Crear y editar reutilizan un pipeline compartido para whitelist, obligatorios, `Tipo_Campo`, correo y normalizacion `JsonElement`.
- El repository actualiza usando `DapperCrudEngine.UpdateDynamicWithValidationAsync` y `QueryOptions`.
- La respuesta retorna `rowTom` recargado desde base para actualizar la opcion seleccionada en frontend.

Actualizacion relacionada SCRUM-360:
- La edicion debe distinguir campos realmente modificados comparando el payload contra el registro actual en base de datos.
- Las reglas de duplicidad/homonimia no deben evaluarse como si todos los campos hubieran cambiado.
- Documentacion puntual: `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-360-edicion-parcial-validacion-reglas-tercero/`.

Fuera de alcance:
- Migrar UI legacy, TomSelect, jQuery, ASMX o estados DOM.
- Cambiar estructura fisica de tablas.
- Permitir busqueda por texto visible o modificar primary key.
