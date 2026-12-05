# SQL limitado a la operación

Cambio `asistente-local-sql-alcance-acotado`, SCRUM pendiente. Antecedentes: [menús AUTO_INCREMENT](../SCRUM-PENDIENTE-menus-auto-increment/README.md) y [plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md). La comparación global de snapshots documentada allí es histórica: la revalidación actual usa la operación y sus dependencias.

El ensayo del operador medía 145435 bytes: 139205 eran precondiciones para cinco INSERT y dos UPDATE del catálogo OCR. No se copia ni modifica ese archivo ni sus datos reales. Se actualiza el generador para que los paquetes nuevos no incluyan todas las filas y metadatos del catálogo administrativo.

## Comportamiento vigente

- Revisa las filas de la operación, sus padres/ancestros, rutas ocupadas, permisos, perfiles y relaciones pertinentes.
- Si se amplían permisos de un perfil compartido, comprueba los IDs de miembros activos revisados sin volcar su auditoría o datos personales.
- Cambios de un perfil ajeno no bloquean exportación ni ensayo. Un cambio de dependencia, una ruta ocupada, un vínculo extra o un miembro no revisado siguen bloqueando.
- Las columnas se comprueban por tablas involucradas mediante una comparación agrupada; no se usa GROUP_CONCAT ni se depende de límites de truncado.
- ASCII imprimible usa literales SQL legibles con comillas escapadas. Barras inversas, controles y Unicode conservan codificación hexadecimal segura, también con NO_BACKSLASH_ESCAPES.
- Se conservan AUTO_INCREMENT, padres antes de hijos, transacción, confirmaciones, auditoría e idempotencia. El ensayo termina en ROLLBACK y no registra cambios permanentes al ejecutarse tal cual.

El catálogo que se haya seleccionado conserva su intención: OCR completo sigue proponiendo sus dos menús y reordenamientos; una opción personalizada debe prepararse desde Un módulo nuevo. Este cambio reduce las precondiciones, no recorta silenciosamente las operaciones solicitadas.

## Uso

Abra la instancia nueva del asistente, prepare y revise otra propuesta y vuelva a generar el paquete. Los archivos ya descargados conservan el contenido anterior. Los procesos anteriores tienen los módulos PS en memoria; no basta refrescar HTML para actualizar el generador del servidor. No se trasladan automáticamente planes de otra sesión.

Los cuatro archivos siguen siendo resumen, ensayo, verificación y manifiesto. El DBA revisa el ensayo y, cuando corresponda, prepara una copia con COMMIT final y la ejecuta completa, en ventana controlada y con cliente que se detiene al primer error. COMMIT después de un ROLLBACK ya ejecutado no aplica el ensayo previo.

Documentación: [contratos/arquitectura/casos](01-Contrato-Y-Arquitectura.md), [inventario y pruebas](02-Inventario-Y-Pruebas.md), [revisión arquitectónica y ERR](../../../../../openspec/changes/asistente-local-sql-alcance-acotado/architecture-review.json). Las mediciones exactas del ejemplo sintético están en evidencias/aceptacion-alcance-docker.json; no representan la regeneración del archivo privado del operador.

Sin DML en bases reales, modificación del archivo de Downloads, API principal/C#, CI, commit, merge o APIs BE-04.
