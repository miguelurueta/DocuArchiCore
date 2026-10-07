# Riesgos y compatibilidad

- Datos históricos con responsable ambiguo producen idResponsable=null deliberadamente.
- Subseries inactivas o no públicas pueden aparecer para contexto, pero nunca como seleccionables.
- Cambiar instrumento o serie en frontend debe invalidar la subserie previa.
- El payload llama idUnidadConservacion a la clave de tipo expuesta como idTipoUnidadConservacion; no confundirla con ID_UNIDAD_CONSERVACION de una caja física.
- No hay cambio de esquema ni migración y los endpoints previos conservan sus rutas.

## Rollback

Revertir los commits de API, Services, Repository y DTO en orden inverso; el cambio no requiere rollback de base de datos.
