# Propuesta de contrato HTTP y recuperación — SCRUM-500

Estado: P-04 definido técnicamente en el contrato enlazado; P-06 continúa como propuesta pendiente de cierre. No implementa un endpoint, una cola o un protocolo de recuperación. Complementa [la revisión de almacenamiento](03-Revision-Almacenamiento-Expediente.md) y respeta D-14/D-15.

Límite D-16 confirmado por el usuario: almacenamiento existente queda fuera de modificación, incluidos código, contratos, comportamiento, DI/configuración y esquema de soporte. La nueva actualización y recuperación tendrá componentes propios; reutilizar capacidades sin cambiar sus efectos existentes. Los hallazgos de almacenamiento no constituyen tareas de reparación ni condiciones para cerrar este ticket.

## Contrato HTTP definido

La definición vigente está en [06-Contrato-HTTP.md](06-Contrato-HTTP.md): campos y reglas por contexto, binding de presencia/null, DTO de respuesta, códigos/estados, diagnóstico ERR-01..08, compatibilidad y pruebas exigidas. Sustituye la matriz provisional anterior de este documento. El usuario encargó definir el contrato conforme a las normas de las tareas; P-04 ya no espera una selección de códigos HTTP por el usuario. La aceptación runtime y la recuperación P-06 permanecen separadas.

## Recuperación: decisiones técnicas que deben quedar resueltas

La secuencia candidata detallada y su resolución de commit está ahora en [07-Recuperacion-Propia-Tipologia.md](07-Recuperacion-Propia-Tipologia.md). Usa auditoría transaccional existente y material operativo propio, sin una tabla nueva ni modificaciones de almacenamiento. La lista siguiente conserva el resumen; no cierra la condición pendiente de escritores ajenos.

Sin expediente o sin XML aplicable acreditado: actualizar las representaciones SQL aplicables y auditoría en una misma conexión/transacción. Con expediente existente se mantiene su validación de estado aunque no aplique XML. No incrementar folios, orden, fechas o huellas por cambiar tipología.

Con XML aplicable, la propuesta a concretar es:

1. Acreditar todos los documentos/expedientes y un orden determinista de exclusión entre operaciones del recorrido nuevo. Comprobar su interacción con los escritores existentes sin modificarlos ni exigir que adopten el nuevo protocolo. Un semáforo privado de la API nueva no coordina al almacenamiento existente; cualquier alternativa que requiera cambiarlo queda descartada por D-16.
2. Abrir transacción y revalidar identidad, inventario, relaciones, contexto, restricciones y valores anteriores. Si cambió el conjunto de expedientes, replanificar bajo exclusión o rechazar.
3. Cargar los XML aplicables y exigir un único nodo por ID de inventario. Preparar únicamente el cambio de Tipologia_Documental, conservando los demás campos y documentos.
4. Preparar temporales, respaldos y manifiesto propios identificados por operación conforme a 07-Recuperacion-Propia-Tipologia.md, antes de modificar archivos. Debe verificarse la durabilidad/ubicación acreditada del filesystem y su lectura desde un proceso nuevo.
5. Aplicar SQL/auditoría sin commit y reemplazar los XML bajo la exclusión acreditada. No borrar respaldos al terminar el writer.
6. Confirmar SQL solo después de los reemplazos requeridos y acreditar su resultado mediante PK de auditoría de inventario más ID de operación/identidad, después de resolver la transacción anterior, según el candidato 07. No inferir commit del valor de tipología; el recorrido requiere pruebas aisladas.
7. Con commit acreditado, comprobar la coherencia y finalizar la operación. Con no-commit acreditado, restaurar de forma segura los cambios XML y revertir SQL. Con resultado incierto, conservar evidencia/respaldos e impedir operaciones incompatibles hasta reconciliar.

Esta secuencia es candidata, no una garantía de atomicidad distribuida. Debe resolver cómo conservar otros cambios de escritores y qué hacer si el XML ya difiere del esperado; nunca restaurar un respaldo completo a ciegas sobre cambios posteriores. La exclusión, el registro durable y la prueba de commit son dependencias técnicas pendientes, no tareas terminadas. No se propone automáticamente una tabla adicional.

## Capacidad existente y discrepancia comprobada

LogDocuarchiRepository.InsertBeginTransAsync recibe conexión/transacción y exige una fila insertada. Los reemplazos PDF ya registran datos estructurados en CAMPOS; es evidencia de auditoría estructurada, no de un journal recuperable. La tabla logdocuarchi usa InnoDB; Id_log_docuarchi está indexado sin unicidad declarada en los metadatos observados. No asumir identidad inequívoca de operación solo por el nombre de ese campo ni tratar la auditoría actual como cola.

La consulta [27-soporte-recuperacion-readonly.json](Evidencias/27-soporte-recuperacion-readonly.json) verificó metadatos sin mutaciones. ra_log_sotorage_compensacion existe e incluye request_id indexado no único, id_registro_produccion, fecha_evento, acciones_ejecutadas y resultado_compensacion enum OK/PARTIAL/FAILED; nombre_gabinete y usuario son obligatorios sin default.

Los escritores inspeccionados de almacenamiento/eliminación envían ID_REGISTRO_PRODUCCION_DOCUMENTAL, FECHA_LOG, ACCIONES y RESULTADO, y no proporcionan todos los obligatorios del esquema observado. Las diferencias no se explican por mayúsculas/minúsculas: son nombres y campos distintos. Esto identifica incompatibilidad por inspección; no se ejecutó un INSERT para reproducirla. En almacenamiento su auditoría de compensación es best-effort, por lo que no demuestra persistencia durable del resultado. D-16 excluye corregirla o cambiar su esquema en SCRUM-500; el recorrido nuevo no depende de esa reparación ni adapta su compensador.

## Salida pendiente

P-04 tiene contrato técnico definido en 06-Contrato-HTTP.md. P-06 requiere exclusión aplicable, soporte durable, prueba de commit y recuperación por cada ventana de fallo sin modificar almacenamiento. Después se podrá cerrar composición de PR y proponer el plan atómico de implementación. Ninguna definición documental, consulta de metadatos o prueba del almacenamiento anterior certifica la API nueva.
