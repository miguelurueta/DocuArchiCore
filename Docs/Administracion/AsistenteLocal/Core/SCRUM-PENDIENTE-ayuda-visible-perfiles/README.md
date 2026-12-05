# Ayuda visible para construir menús y perfiles

SCRUM pendiente de asignación. Implementación local en DocuArchiCore, cambio OpenSpec `asistente-local-ayuda-visible-perfiles`. Los contratos de navegación, permisos, consultas y SQL pertenecen a los antecedentes; este incremento añade ayuda al diligenciar y manual consultable.

- [Manual de usuario HTML](../../../../../Tools/administracion-local/ayuda-perfiles.html): abrir directamente en navegador conservando `ayuda-campos.js` en la misma carpeta; también disponible desde el enlace del formulario.
- [Contrato, inventario y diagramas](01-Contrato-Inventario-Y-Diagramas.md).
- [Revisión y evidencia](evidencias/revision-local.json).
- [Cambio OpenSpec](../../../../../openspec/changes/asistente-local-ayuda-visible-perfiles/tasks.md).

Antecedentes: [prevalidación separada](../SCRUM-PENDIENTE-sql-prevalidacion-separada/README.md), [plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md) y [manual RBAC de base](../../../../Architecture/Administracion/Core/MANUAL-PASO-A-PASO-PERFIL-RBAC-MENU-OCR-ALMACENAMIENTO.md). No se reemplazan sus evidencias históricas por esta revisión.

La ayuda comparte contenido entre pantalla y manual, explica 27 controles (incluida área de trabajo), nueve acciones y cinco archivos. Incluye tres ejemplos: perfil OCR con catálogo reutilizable, creación desde **Un módulo nuevo** de Contratos con pantalla/perfil y ampliación de **Terceros existente** con pantalla directa/subgrupo/pantalla anidada. Los ejemplos detallan valores por campo y requisitos de ruta/pantalla; sus enlaces están visibles en Definición. La ampliación explica cómo obtener el código padre y comprobar permisos de los ancestros, sin recrear el módulo existente. Se muestra ayuda debajo del campo, con `aria-describedby` y enlace contextual en pestaña nueva. Las opciones/perfil/asignación siguen siendo opcionales según el recorrido existente; explicar un control no lo activa.

El recorrido de módulo nuevo se comprobó introduciendo los valores de las tablas del manual en el constructor real con snapshot sintético: dos opciones, tres permisos del perfil, JSON descargable y paquete de cinco archivos sin asignar personas ni aplicar SQL. [Resultado local](evidencias/ejemplo-modulo-nuevo.json).

La ampliación se comprobó con el mismo enfoque: padre existente conservado y tres inserciones de menú (pantalla directa, subgrupo y pantalla anidada), cero UPDATE y cinco archivos. [Resultado local](evidencias/ejemplo-modulo-existente.json). Esto verifica configuración propuesta, no acceso efectivo por login ni implementación de las pantallas de ejemplo.

El manual admite impresión/PDF del navegador. No tiene dependencias externas, consultas DB ni almacenamiento de respuestas. Requiere JavaScript local para el inventario de campos; `noscript` explica esa condición y el ejemplo principal sigue siendo legible.

Entrega sin commit/merge/publicación, API principal, C#, cambios de permisos o SQL ejecutado. El ensayo continúa terminando en ROLLBACK. Los límites de asignación productiva permanecen en el ticket correspondiente.
