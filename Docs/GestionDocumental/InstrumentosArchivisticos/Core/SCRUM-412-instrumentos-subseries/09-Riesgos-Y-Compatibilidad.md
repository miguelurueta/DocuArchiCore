# Riesgos y compatibilidad

- Datos históricos con responsable incompleto conservan únicamente el snapshot textual disponible.
- Subseries inactivas o no públicas pueden aparecer para contexto, pero nunca como seleccionables.
- Cambiar instrumento o serie en frontend debe invalidar la subserie previa.
- El payload llama idUnidadConservacion a la clave de tipo expuesta como idTipoUnidadConservacion; no confundirla con ID_UNIDAD_CONSERVACION de una caja física.
- No hay cambio de esquema ni migración y los endpoints previos conservan sus rutas.
- La validación usa gramáticas deliberadamente restringidas para Mermaid y PlantUML; comprueba la estructura UML de la secuencia, pero no sustituye el renderizado visual en todas las versiones de ambos motores.
- Los contratos estructurales detectan deriva de símbolos y firmas, pero no prueban semántica completa ni cobertura total de ejecución.

## Pendientes de validación

- El endpoint de subseries ya cuenta con ejecución live real 200/400/404/401 y comparación contra base; ciclos, retención y edit-model conservan sus evidencias independientes y no forman parte de esta salida contractual.
- Verificación del selector en el repositorio frontend, que no forma parte del workspace revisado.
- Confirmación con datos históricos de cuántas identificaciones de responsable son ambiguas.
- Renderizado visual Mermaid en el portal de documentación; su estructura y sintaxis restringida sí se validan automáticamente.

## Rollback

Revertir los commits de API, Services, Repository y DTO en orden inverso; el cambio no requiere rollback de base de datos.
