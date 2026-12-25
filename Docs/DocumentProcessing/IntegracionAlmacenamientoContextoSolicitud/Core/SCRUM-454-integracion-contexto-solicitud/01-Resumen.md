# Alcance de SCRUM-454

Conectar la admisión inicial productiva con el indexador y los workers existentes. Hoy la consulta lee asociaciones preparadas y los workers reconcilian contextos admitidos; la búsqueda del método IndexarContextoSolicitudAsync en Services/Api productivos solo encontró interfaz/implementación, sin un invocador. Es un hallazgo de código, no una prueba runtime.

La propuesta registra un evento durable desde el almacenamiento relevante, revalida identidad y finalización física, consume en background y conserva las referencias comunes. Las tablas de contexto y el contrato HTTP ya existen. Se comprueba el esquema desplegado antes de decidir SQL: no se aplica DDL desde este flujo; el usuario aplica los scripts si se requieren.

Documentación propia de esta entrega y baselines en Evidencias. El lector de contexto permanece sin efectos; la preparación/reconciliación ocurre en workers. Datos válidos de ra_respuesta_radicado: ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_AREA. IdRespuestaRadicado sigue opcional.

Estado de pruebas: solo inventario local y revisión de código/documentos; ninguna nueva ejecución de E2E ni certificación de integración en este refinamiento.
