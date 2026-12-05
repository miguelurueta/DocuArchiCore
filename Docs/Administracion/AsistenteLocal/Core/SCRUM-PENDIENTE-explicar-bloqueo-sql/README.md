# Explicar el bloqueo de generación SQL

Cambio `asistente-local-explicar-bloqueo-sql`; SCRUM pendiente. Antecedentes: [plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md), [campos](../SCRUM-PENDIENTE-validacion-campos/README.md) y [sesión](../SCRUM-PENDIENTE-recuperacion-sesion-local/README.md). Esta carpeta conserva la revisión incremental y evidencia propias.

La grabación muestra Generar paquete SQL deshabilitado con la revisión marcada. El bloqueo corresponde a un plan borrador: en el motor de plantillas, un menú nuevo sin ID reservado hace `aplicable=false`. Confirmar revisión no reemplaza la reserva. La UI mostraba ese estado al comienzo de la revisión, pero junto al botón faltaba una explicación y un camino claro para corregirlo. El indicador cuentaLectura=false, por sí solo, no determina este bloqueo: el fixture reproduce el recorrido con ese valor sin cambiar permisos.

## Cómo continuar

1. Junto al botón ahora se indica si faltan reservas o confirmaciones. Si faltan reservas, aparecen los menús con nombre y código.
2. Pulse **Completar reservas de ID**. Vuelve al destino y enfoca el primer ID pendiente; conserva responsable, motivo y reservas ya capturadas.
3. Registre el ID y la referencia de la reserva obtenida mediante el procedimiento DBA de **ese destino**. No copiar IDs de otra base ni calcular MAX+1. El asistente no reserva IDs automáticamente.
4. Pulse **Preparar propuesta** nuevamente. Se consulta/revalida con el procedimiento existente y las confirmaciones se reinician.
5. Confirme revisión y, si aparecen, impacto compartido/reactivación. Solo un plan aplicable y confirmado permite **Generar paquete SQL**.

El paquete mantiene cuatro archivos: resumen HTML, ensayo SQL, verificación SQL y manifiesto. Generar archivos no aplica cambios en la DB. El ensayo termina en ROLLBACK; la operación DBA y sus reglas existentes siguen en el [manual previo](../SCRUM-PENDIENTE-plantillas-portables-rbac/04-Operacion.md).

## Alcance y comprobación

Única fuente de uso normal modificada: `Tools/administracion-local/plantillas.js`. Se reutilizan arbol[].proposed/id/name/code, aplicable y confirmacionesRequeridas del contrato existente. Si falta detalle de un plan no aplicable, se explica sin inventar menús pendientes. El contenido se inserta mediante textContent. No se cambia servidor, estados/mensajes HTTP, serialización, SQL, asignaciones, cuenta root, DB real, C#, CI o API principal.

Prueba ejecutada: `node Tools/administracion-local/tests/bloqueo-sql.mjs`, ocho casos con navegador/HTTP, módulos normales y exportación real de archivos. Solo la lectura del snapshot se sustituye por datos sintéticos dentro de `servidor-bloqueo-sql.ps1`; no hay conexión DB ni aplicación SQL. Se observa rechazo HTTP directo del borrador con 409 y de confirmación faltante con 400, reserva parcial, preservación de valores, cuatro archivos descargables, SQL ROLLBACK e impacto compartido obligatorio. Regresión: `node Tools/administracion-local/tests/validacion-campos.mjs`, 15 casos.

Resultados propios en evidencias: aceptacion-bloqueo-sql.json, regresion-campos.json, borrador-explicado.png y revision-local.json. Captura sintética sin usuarios reales; no se versiona la grabación. [Inventario y diagramas](01-Inventario-Y-Diagramas.md), [revisión arquitectónica](../../../../../openspec/changes/asistente-local-explicar-bloqueo-sql/architecture-review.json). ERR-01..08 y LEG C# no aplican a este cambio frontend sin alteración de contrato/manejo de errores HTTP ni métodos C#. DOC: revisión manual incremental JS, sin afirmar certificación Roslyn/DOC v1, fidelidad total del módulo ni aprobación actual de evidencias históricas.
