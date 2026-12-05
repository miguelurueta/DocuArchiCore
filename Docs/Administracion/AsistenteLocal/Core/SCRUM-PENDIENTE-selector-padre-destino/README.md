# Selección de ubicación desde el menú del destino

Implementación local en DocuArchiCore; SCRUM pendiente de asignación. Cambio OpenSpec `asistente-local-selector-padre-destino`. Incremento sobre [ayuda visible y manual](../SCRUM-PENDIENTE-ayuda-visible-perfiles/README.md) y [plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md). Sus evidencias históricas se conservan; la evidencia vigente de este incremento está en esta carpeta.

En **Agregar una opción personalizada**:

1. Elegir **Instalación para consultar ubicaciones**.
2. Pulsar **Consultar grupos de la base de datos**.
3. Elegir el grupo por su nombre/ruta en **¿Dónde desea agregar esta opción?**.
4. Revisar sus opciones actuales/propuestas. El código padre se completa automáticamente.
5. Seleccionar **Pantalla** o **Contenedor**, completar el resto y agregar a la definición.

La misma conexión se conserva en Destino y allí se consulta nuevamente. Cambiar de conexión retira la lista anterior; falla o respuesta parcial no habilitan grupos de ese destino. Administrador y los grupos de la definición siguen disponibles para preparar una plantilla sin conexión DB. El código manual permanece como opción avanzada y se comprueba en backend al preparar el plan.

El [manual HTML](../../../../../Tools/administracion-local/ayuda-perfiles.html) explica estos pasos en el ejemplo de módulo existente y en la ayuda visible de 29 controles. Contiene diez acciones y tres ejemplos; permisos de ancestros se revisan por separado. Una ubicación no crea ni autoriza la pantalla de negocio.

- [Contrato, inventario, casos y diagramas](01-Contrato-Inventario-Y-Diagramas.md).
- [Resultados/revisión local con hashes](evidencias/revision-local.json).
- [Prueba del selector](evidencias/aceptacion-selector.json).
- [Lectura de base real](evidencias/consulta-real-selector.json): solo conteos y banderas, sin catálogo, nombres de personas, credenciales o destino persistidos.
- [Tareas](../../../../../openspec/changes/asistente-local-selector-padre-destino/tasks.md).

No se alteran API principal, C#, esquema, SQL del paquete, CI o repos hermanos. El asistente consulta/genera archivos; no ejecuta DML. Sin commit/merge/publicación. Las pruebas con fixtures no se presentan como E2E de login/OCR ni como aplicación en la DB real.
