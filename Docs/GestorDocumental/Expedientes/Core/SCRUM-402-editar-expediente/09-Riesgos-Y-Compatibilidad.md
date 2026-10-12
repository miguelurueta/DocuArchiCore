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

Compatibilidad SCRUM-423:
- Cambio JSON aditivo únicamente en `edit-model`; detalle general, `create-model` y POST creación permanecen intactos.
- No cambia esquema, ruta, verbo, wrapper, permisos, regla `ESTADO_EXPEDIENTE = 1`, bloqueo por autorregistro ni identidad `(idInstrumento, idCiclo)`.
- La eliminación de la lectura posterior al commit evita reportar fallo después de una escritura ya confirmada.
- Rollback: si falla la inserción de `ra_log_expediente`, se revierte también el UPDATE; un conflicto de cero filas no inserta log ni confirma éxito.

Riesgos residuales:
- Entre la autorización/precarga y el UPDATE existe TOCTOU sobre referencias auxiliares; la versión de la fila protege el expediente, no congela catálogos externos.
- La prueba Testcontainers apunta a MySQL 5.7 con sintaxis compatible; falta ejecución local/CI y validación exacta contra MySQL 5.1 desechable.
- El E2E de estado/autorregistro se ejecutó sobre un fixture propio en la base local autorizada: precarga readonly, PUT 409 y restauración posterior confirmada. No se usó QA compartida.
- `Microsoft.OpenApi` 2.3.0 reporta NU1903 preexistente y requiere tratamiento separado de dependencias.
