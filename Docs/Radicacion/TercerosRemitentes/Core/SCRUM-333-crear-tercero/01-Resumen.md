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

Endpoint:
- Metodo: `POST`.
- Ruta: `/api/PlantillaRadicado/terceros`.
- Controller: `TercerosPlantillaValidacionController`.
- Caso de uso: crear un tercero/remitente nuevo en una tabla dinamica resuelta por `idScript`.

Resumen funcional:
- El backend valida `defaulalias` y permiso `DocuArchiRAClaims.TerceroAdicionar`.
- El service resuelve metadata por `idScript`, tabla dinamica, campos configurados y primary key.
- El service valida campos permitidos, bloquea primary key enviada, valida obligatorios, tipos, longitud, correo y normaliza valores `JsonElement`.
- La creacion evalua todas las reglas configurables de duplicidad/homonimia aplicables, porque no existe registro previo ni lista de campos modificados.
- Las reglas se cargan desde configuracion de duplicidad/homonimia y se comparan contra candidatos reales antes de persistir.
- La homonimia empresarial puede requerir revision; solo se permite crear si la confirmacion incluye codigo de regla y candidatos revisados validos.
- El repository persiste usando `DapperCrudEngine` y `QueryOptions`.
- La respuesta retorna `rowTom` con `idValue` basado en primary key y `texValue` compuesto desde identificacion/nombre.

Fuera de alcance:
- Migrar UI legacy, TomSelect, jQuery, ASMX o estados DOM.
- Cambiar estructura fisica de tablas.
- Crear modelos fijos para tablas dinamicas de plantilla.
- Filtrar reglas por campos modificados; eso aplica a editar, no a crear.

