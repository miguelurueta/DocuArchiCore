# Elección explícita de no incluir perfil

SCRUM pendiente de asignación. Cambio `asistente-local-perfil-opcional-explicito`, implementación frontend local en DocuArchiCore. Antecedentes: [ayuda/manual](../SCRUM-PENDIENTE-ayuda-visible-perfiles/README.md) y [selector de ubicación](../SCRUM-PENDIENTE-selector-padre-destino/README.md); no se reemplazan sus revisiones históricas.

**Definición del perfil** ahora muestra tres opciones en el panel abierto por defecto:

- **No incluir perfil**: predeterminada para catálogos/plantillas sin perfiles. Oculta y deshabilita código/nombre/Incluir perfil. Se puede continuar con menú y permisos de navegación.
- **Crear o conservar equivalente**: habilita datos del perfil; se declara únicamente al pulsar Incluir perfil.
- **Reutilizar perfil existente**: exige código y conserva nombre del destino, con las comprobaciones actuales.

Elegir No incluir perfil elimina todas las declaraciones de perfil de esta propuesta y limpia asignación de prueba pendiente. No elimina/revoca perfiles, permisos o asignaciones ya existentes en la base. Menús/permisos de navegación se conservan. El SQL no contiene DML sobre tablas de perfiles cuando no se declaran. El resumen refleja los perfiles realmente incluidos, diferenciándolos de un borrador de campos.

Importar una plantilla conserva todos sus perfiles y refleja el modo/código/nombre del primero en el formulario; el resto sigue en la definición avanzada y la cantidad total se informa. Solo la elección explícita de ninguno los retira. JSON inválido no provoca omisión silenciosa: se conserva texto para corregir y se restaura el modo declarado previo.

[Manual HTML](../../../../../Tools/administracion-local/ayuda-perfiles.html), [contrato/inventario/diagramas](01-Contrato-Inventario-Y-Diagramas.md), [evidencia actual](evidencias/revision-local.json), [tareas](../../../../../openspec/changes/asistente-local-perfil-opcional-explicito/tasks.md).

Sin cambios API/SQL/C#/esquema/CI, DB real o publicación. Pruebas con navegador/HTTP reales y snapshots sintéticos; paquetes generados/inspeccionados, SQL sin ejecutar. No se certifican login, permisos efectivos de pantalla ni comportamiento OCR.
