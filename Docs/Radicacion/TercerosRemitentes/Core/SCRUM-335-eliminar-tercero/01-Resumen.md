# SCRUM-335 - Eliminar tercero/remitente

SCRUM: SCRUM-335
Modulo: Radicacion / TercerosRemitentes
Objetivo: exponer una API REST para eliminar un tercero/remitente de la plantilla de validacion resuelta por `idScript`.
Repos impactados: DocuArchi.Api, MiApp.DTOs, MiApp.Services, MiApp.Repository, DocuArchiCore.

## Alcance

- Endpoint `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`.
- Seguridad backend con claim `defaulalias` y permiso `ra.interna.tercero.eliminar`.
- Resolucion de plantilla activa y primary key desde metadata existente.
- Lectura previa del registro para construir `rowTom`.
- Eliminacion mediante `DapperCrudEngine` y `QueryOptions`.
- Respuesta `AppResponses<TerceroOperacionResponseDto>`.

## Fuera De Alcance

- Migrar UI legacy, jQuery, TomSelect, ASMX o estados globales.
- Cambiar tablas, nombres fisicos o estructura de base de datos.
- Eliminar por nombre, documento o texto visible.
