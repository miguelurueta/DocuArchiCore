# Riesgos y compatibilidad

Compatibilidad:
- No cambia endpoints existentes de creacion, busqueda, detalle, seleccion ni capacidades.
- Agrega endpoints bajo la ruta existente `api/gestion-expedientes`.
- No introduce dependencias a ASMX ni Session legacy.

Riesgos:
- `rowVersion` se deriva de `fecha_registro`; si algun proceso externo actualiza el expediente sin modificar esa columna, no habra deteccion de concurrencia.
- La regla de estado editable falla cerrado: solo `ESTADO_EXPEDIENTE = 1` permite editar.
- Los catalogos usan servicios existentes; cualquier divergencia de datos legacy queda fuera del contrato nuevo.
- Un area historica sin una relacion unica y positiva de organigrama impide precargar un modelo parcial.

Mitigaciones:
- Error funcional `EXPEDIENTE_EDIT_CONCURRENCY`.
- Filtro atomico por `ID_EXPEDIENTE + fecha_registro`; un conflicto no genera `ra_log_expediente`.
- Preservacion explicita del responsable historico cuando el request omite su ID.
- Build integrado multi-repo.
- Documentacion de columnas y reglas legacy preservadas.
