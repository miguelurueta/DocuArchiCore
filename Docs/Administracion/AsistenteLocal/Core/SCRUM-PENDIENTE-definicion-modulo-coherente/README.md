# Definición coherente al crear un módulo

Corrección local del recorrido de plantillas. El selector «Un módulo nuevo» conservaba OCR hasta pulsar Cargar definición; los campos escritos en el constructor podían ignorarse si no se pulsaba Agregar. El SQL privado revisado contiene precisamente el paquete OCR, sin la opción personalizada. No se han copiado las grabaciones ni el SQL del usuario a esta documentación.

Ahora el punto de partida se carga al seleccionarlo. Un módulo nuevo comienza con cero opciones. Agregar a la definición incorpora cada grupo/pantalla; el asistente bloquea descarga y avance cuando hay campos pendientes. Descartar campos de esta opción abandona el borrador sin eliminar los nodos incorporados. Los perfiles pendientes requieren Incluir perfil o No incluir perfil. La importación se identifica como tal y un fallo de validación conserva la propuesta anterior.

El archivo SQL descargado antes de esta corrección conserva OCR: debe regenerarse desde una sesión nueva y revisar los códigos del grupo/pantalla antes de aplicarlo. Este cambio genera e inspecciona SQL; no lo ejecuta.

- [Contrato, inventario, diagramas y casos](01-Contrato-Inventario-Y-Diagramas.md).
- [Evidencia funcional de diez casos](evidencias/aceptacion-definicion-modulo.json).
- [Revisión local de fuentes, documentos y regresiones](evidencias/revision-local.json).
- [Manual para la persona que diligencia los campos](../../../../../Tools/administracion-local/ayuda-perfiles.html#ejemplo-modulo-nuevo).
- OpenSpec: `openspec/changes/asistente-local-definicion-modulo-coherente`.

Antecedentes: [selector de padre](../SCRUM-PENDIENTE-selector-padre-destino/README.md), [perfil opcional](../SCRUM-PENDIENTE-perfil-opcional-explicito/README.md), [ayuda visible](../SCRUM-PENDIENTE-ayuda-visible-perfiles/README.md) y [SQL separado](../SCRUM-PENDIENTE-sql-prevalidacion-separada/README.md). Se conserva su historia; esta carpeta documenta solamente la corrección actual.

Validación: diez casos nuevos y treinta y dos regresiones de ayuda, perfiles, ubicación y bloqueo SQL. Navegador y servidor reales en configuración Production con snapshot sintético QA, sin conexión DB, aplicación SQL, API principal compilada ni publicación. Revisión documental manual JS con hashes actuales: no es certificación Roslyn DOC v1, ni prueba de acceso final en React o de despliegue productivo.
