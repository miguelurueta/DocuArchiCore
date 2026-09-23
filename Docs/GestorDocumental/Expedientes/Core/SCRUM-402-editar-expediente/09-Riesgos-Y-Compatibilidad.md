# Riesgos y compatibilidad

Compatibilidad:
- No cambia endpoints existentes de creacion, busqueda, detalle, seleccion ni capacidades.
- Agrega endpoints bajo la ruta existente `api/gestion-expedientes`.
- No introduce dependencias a ASMX ni Session legacy.

Riesgos:
- `rowVersion` se deriva de `fecha_registro`; si algun proceso externo actualiza el expediente sin modificar esa columna, no habra deteccion de concurrencia.
- La regla de estado editable se implementa conservadoramente con estados `0` y `1`.
- Los catalogos usan servicios existentes; cualquier divergencia de datos legacy queda fuera del contrato nuevo.

Mitigaciones:
- Error funcional `EXPEDIENTE_EDIT_CONCURRENCY`.
- Build integrado multi-repo.
- Documentacion de columnas y reglas legacy preservadas.
