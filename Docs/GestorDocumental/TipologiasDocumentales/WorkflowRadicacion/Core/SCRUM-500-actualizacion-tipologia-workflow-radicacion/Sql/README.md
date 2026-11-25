# SQL de SCRUM-500

Ejecutar [01-agregar-permisos-tipologia-mysql51.sql](01-agregar-permisos-tipologia-mysql51.sql): tres ALTER TABLE para agregar los permisos de Workflow, Radicación y Producción como INT NOT NULL DEFAULT 0.

- Ejecutar el bloque Workflow en su base y los otros dos en la base documental. Si comparten base, ejecutar los tres allí.
- Ejecutar cada ALTER una sola vez. Si la columna ya existe, omitir esa sentencia.
- UTIL_MIGRA_UPDATE_TIPOLOGIA conserva sus valores. El script no asigna permisos a usuarios.

[00-inspeccion-esquema.sql](00-inspeccion-esquema.sql) es una consulta separada de estructura para continuar el refinamiento. No es necesario mezclarla con los tres ALTER.

[02-verificar-reglas-tipologia.sql](02-verificar-reglas-tipologia.sql) comprueba, sin cambios de datos, la estructura de las dos tablas de tipologías, las referencias de subserie y si hay varias reglas para el mismo trámite/dirección/ID público. Su resultado permite cerrar V-03 sin suponer duplicados ni equiparar IDs distintos.

SQL preparado y revisado estáticamente por el agente. El usuario informó que ya aplicó los tres campos en la base; no repetir los ALTER. Los cambios adicionales de persistencia siguen pendientes del refinamiento.

[08-convertir-catalogos-workflow-innodb.sql](08-convertir-catalogos-workflow-innodb.sql): solicitado expresamente por el usuario y ejecutado manualmente por él en WF. Convierte solo configuracion_gabinete y actividades_generales_workflow a InnoDB y consulta los motores resultantes. No convierte la tabla de permisos. La evidencia propia 188-preflight-workflow-tras-conversion-innodb.json confirmó independientemente ambos motores InnoDB mediante SELECT. No repetir los ALTER en este ambiente. El agente no realizó la conversión.


Estados temporales autorizados expresamente por el usuario para dos E2E reales: [09 cerrar 575](09-cerrar-temporalmente-expediente-575.sql), [10 restaurar 575](10-restaurar-expediente-575.sql), [11 activar flags de firma](11-activar-flags-firma-prueba-19263.sql) y [12 restaurar flags](12-restaurar-flags-firma-prueba-19263.sql). El agente ya aplicó las transiciones equivalentes mediante el helper acotado y las restauró tras verificar los rechazos; **no repetir estos scripts**. Estado final: expediente 575 abierto (1), flags de 19263/26393 a 0, Factura 44. La activación de flags no creó firmas criptográficas ni certificados. [Resultados y restauración](../24-E2E-Estados-Temporales-Cierre-Y-Firma-19263.md).
