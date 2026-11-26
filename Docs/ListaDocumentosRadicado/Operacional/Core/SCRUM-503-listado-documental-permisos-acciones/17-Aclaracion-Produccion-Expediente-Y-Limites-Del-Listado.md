# SCRUM-503 — Producción con expediente y validaciones por módulo

Decisión vigente por instrucción expresa del usuario: «produccion siempre requiere de un expediente», «cada modulo hace sus vakldiaciones» y «esta api solo evia los datos para mostrar este menu». Se mantiene la grabación ya inspeccionada en [14](14-Ajuste-Menu-Cinco-Opciones.md) y evidencia 020; no se requiere volver a aportarla.

## Corrección de la interpretación anterior

La pregunta del agente sobre autorizar Producción sin expediente partía de una condición incorrecta. Se retira como pendiente y como bloqueo de 1.2. La regla de otros recorridos que admiten documentos sin expediente no se generaliza a Producción. Que una columna sea nullable en el esquema histórico tampoco demuestra que el flujo de Producción admita ese caso.

Producción llega con su contexto de expediente establecido y validado por el módulo de origen. El resolutor del listado identifica las referencias persistidas de expediente, registro, gabinete y documento que correspondan. Esta corrección no añade una regla de negocio de expediente, un campo obligatorio nuevo al contrato público ni un evaluador de permisos al listado.

## Responsabilidad del listado

- Entregar documentos/referencias y los cinco descriptores acordados: Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento y Reemplazar documento, en el orden del video para el recorrido operacional.
- Mantener la autenticación, aislamiento de lectura, compatibilidad y validaciones técnicas existentes, incluido el contrato histórico CanDelete/DELETE. No relajar la seguridad existente ni convertir CanDelete en condición de las otras entradas.
- Conservar las referencias necesarias para que el frontend encamine cada opción a su módulo. Mostrar una entrada no concede su ejecución.
- No duplicar reglas de expediente, niveles, propiedad, firma, historial, reemplazo u otros permisos de negocio de los módulos. Las fuentes legadas de esas reglas se conservan como antecedentes; su hallazgo no implica trasladarlas al listado.

Cada módulo valida su contexto y permisos en su propio flujo. Se mantienen los resolutores PR/DA/MIG ya aprobados para identificar el contexto; esa aprobación no amplía el listado a implementar los módulos completos o sus políticas de acción.

## Verificación aplicable

Para Producción, utilizar un contexto real con expediente y comprobar que se devuelven el gabinete, documento y referencias correctos, sin ampliar el conjunto mediante filtros del cliente. Retirar el escenario de consulta válida de Producción sin expediente y la solicitud de definir un permiso para él. Las pruebas de reglas de negocio o de autorización de acciones corresponden a sus módulos.

La corrección afecta refinamiento, diseño, RQ-13, tareas y documentación de integración. No cambia código productivo, SQL, concesiones, almacenamiento ni resultados históricos. No certifica nuevas pruebas ni cierra las tareas pendientes. Las versiones anteriores se conservan en [manifest](Refinamiento-Historico/2026-11-25-antes-aclaracion-produccion-expediente/manifest.json); evidencia de la reconciliación en [024](Evidencias/024-aclaracion-produccion-expediente.json).
