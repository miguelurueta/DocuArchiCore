# SCRUM-396 — Listado de series

> Vigencia SCRUM-424: [actualización as-built](SCRUM-424-Actualizacion-As-Built.md).

## Objetivo

Documento base de implementación verificado contra `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs` y `DocuArchiCore`. El endpoint implementado es `GET /api/instrumentos-archivisticos/{idInstrumento}/series`; no recibe `areaId` porque el backend calcula el alcance.

Un manager obtiene todas las series del instrumento. Un usuario restringido obtiene solo las series cuya área pertenece a la unión de su área principal y sus áreas adicionales permitidas, intersectada con el organigrama activo. No existe permiso directo por serie. TRD y TVD usan la misma política.

Las tablas consultadas son `ra_registro_instrumento_archivistico`, `registro_organigrama`, `remit_dest_interno`, `ra_area_departamento_permitida_usuario_gestion`, `areas_depart_radicacion` y `series_documentales`. La existencia física y los datos se validan únicamente al ejecutar el E2E vivo; el código no contiene un esquema DDL versionado.

Resultados: `400` ID inválido, `401` sin autenticación, `403` restringido sin áreas aplicables, `404` instrumento inexistente o invisible, `200 Data=[]` sin coincidencias, `200` con filas autorizadas y `500` sanitizado ante fallo inesperado.
