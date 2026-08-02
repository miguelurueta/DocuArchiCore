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

Endpoint:
- Metodo: `PUT`.
- Ruta: `/api/PlantillaRadicado/terceros/{idRegistro}`.
- Controller: `TercerosPlantillaValidacionController`.
- Caso de uso: editar un tercero/remitente existente identificado por primary key dinamica.

Resumen funcional:
- El backend valida `defaulalias` y permiso `DocuArchiRAClaims.TerceroEditar`.
- El service resuelve metadata por `idScript`, confirma que `idRegistro` existe y no esta duplicado por primary key.
- Crear y editar reutilizan un pipeline compartido para whitelist, `Tipo_Campo`, correo y normalizacion `JsonElement`.
- En editar, los obligatorios se validan contra valores efectivos: registro actual en base mas campos enviados. Por esto un PUT parcial no falla por no reenviar campos obligatorios que ya existen.
- El service detecta campos realmente modificados comparando payload normalizado contra el registro actual.
- Las reglas de duplicidad/homonimia solo se evaluan si alguno de sus campos participa en `camposModificados`.
- El repository persiste unicamente los campos realmente modificados usando `DapperCrudEngine.UpdateDynamicWithValidationAsync` y `QueryOptions`.
- La respuesta retorna `rowTom` recargado desde base para actualizar la opcion seleccionada en frontend.

Actualizacion relacionada SCRUM-360:
- La edicion distingue campos realmente modificados comparando el payload contra el registro actual en base de datos.
- Las reglas de duplicidad/homonimia no se evaluan como si todos los campos hubieran cambiado.
- Un payload completo con datos iguales a base es idempotente: retorna 200 y no ejecuta update.
- Cambios en campos fuera de reglas configuradas, por ejemplo correo o municipio cuando no participan en regla, no disparan duplicidad/homonimia.
- Cambios en campos de regla, por ejemplo identificacion o nombre empresarial, si disparan la regla correspondiente.
- Documentacion puntual: `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-360-edicion-parcial-validacion-reglas-tercero/`.

Fuera de alcance:
- Migrar UI legacy, TomSelect, jQuery, ASMX o estados DOM.
- Cambiar estructura fisica de tablas.
- Permitir busqueda por texto visible o modificar primary key.
