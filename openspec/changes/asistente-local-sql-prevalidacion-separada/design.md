## Decisions

### D-01 Dos scripts con contexto explícito

00-prevalidacion.sql inicia transacción, limpia variables residuales y comprueba condiciones existentes del alcance. Al aprobar guarda una identidad plan/revisión/fingerprint en variable de sesión. No termina la transacción: debe ejecutarse 02 en la misma conexión. 02 no inicia otra transacción (START podría confirmar la anterior), comprueba únicamente identidad/aprobación, realiza DML solicitado y limpia variables antes de ROLLBACK final. Copia DBA con COMMIT se prepara solo cambiando el final y ejecutando ambos archivos completos. Archivo principal solo, otra conexión, paquete distinto o repetición sin nueva prevalidación no deben escribir.

### D-02 Archivos y claridad

Exportar agrega fileId prevalidacion/nombre 00-prevalidacion.sql; mantiene resumen/ensayo/verificacion/manifiesto e incluye hash/tamaño del archivo adicional. Serialización/errores/status existentes se conservan. Descargar prevalidación exige misma sesión y comprobación de hash. 02 no contiene information_schema ni comparaciones de filas existentes ni SELECTs de diagnóstico posterior; estos últimos ya corresponden a 03. Formatear INSERT en líneas legibles, preservar literales seguros, AUTO_INCREMENT y orden padre/hijo.

### D-03 Solo intención solicitada

Catálogo OCR predeterminado y preset previo omiten reordenamiento de menús existentes. Un ordenExistente explícito importado sigue siendo intención avanzada revisable, no se ignora silenciosamente. Permisos/relaciones de navegación necesarios se conservan; perfiles/asignaciones solo cuando se solicitaron conforme al modo y autorización actuales.

### D-04 Evidencia y versión real

Actualizar runners para concatenar prevalidación + principal al aplicar en la misma conexión; mantener raw bytes para hashes. Nuevas pruebas de principal solo, paquete distinto y variable invalidada, cinco archivos y principal sin schema/reordenamientos. Mantener Docker 5.7.44 y pruebas HTTP Production/causalidad. La versión real comunicada es 5.1.37-community: lectura de esquema ya existente no certifica DML. Si se comprueba su SELECT de precondiciones, registrarlo separadamente sin aplicar SQL ni declarar integración de escritura real verificada.

## Risks

Cliente DBA debe mantener conexión y transacción, no ignorar errores. Una prevalidación aprobada requiere ejecutar el principal o ROLLBACK, sin cerrar/abrir pestañas SQL entre ambos. Se mantienen ventana controlada y comprobaciones acotadas; no se promete exclusión de toda escritura concurrente. Los paquetes antiguos se regeneran en proceso nuevo; no mezclar archivos de paquetes diferentes.
