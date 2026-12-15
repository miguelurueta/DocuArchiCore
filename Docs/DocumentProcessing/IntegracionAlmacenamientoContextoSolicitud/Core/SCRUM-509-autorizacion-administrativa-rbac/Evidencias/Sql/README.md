# Ensayos SQL reales de SCRUM-509

Los subdirectorios contienen ejecuciones reales de MySQL local sobre bases `scrum509_sql_<uuid>` creadas para el ensayo y eliminadas al terminar. Son fixtures sintéticos de integración SQL; no constituyen E2E sobre datos existentes ni aplicación del incremental en la base de negocio.

`resultado.json` conserva SQL efectivo de entrada, respuestas por sentencia, snapshots anteriores y posteriores obtenidos por conexiones independientes y resultado de limpieza. Los cambios deliberados de estado/metadatos son preparación de casos negativos dentro de la base propia. No contienen credenciales.

- `2026-12-15T16-41-04-352Z-d4f52c39`: ejecución FALLIDA. El conector no permitía variables de usuario. Los cuatro rechazos iniciales ocurrieron antes de la guarda esperada; sus marcas individuales no sirven como evidencia de precondiciones. El caso ROLLBACK detectó el defecto del ejecutor. Limpieza aprobada.
- `2026-12-15T16-43-18-798Z-85dab3b5`: ejecución APROBADA, 19 casos en MySQL 5.1.37-community. El ejecutor habilita variables de usuario y exige en cada rechazo la sentencia PREPARE prevista y el error de tabla centinela. Incluye COMMIT observado desde otra conexión, ROLLBACK, repetición sin duplicados/cambios de metadatos, base/actor inválidos, incompatibilidades, concesión de un subconjunto explícito y rechazo de relaciones/perfiles inactivos. Limpieza aprobada.

Comando público reproducible: `node Tools/e2e-agent/test/scrum509SqlMigration.live.test.cjs --live`, con `SCRUM509_MYSQL_ADMIN_CONNECTION` recibido por entorno privado. En esta sesión se utilizó `node .tmp/run-scrum509-sql.cjs` para cargar esa variable desde configuración local sin imprimirla ni pasarla por argumentos. Las fuentes y helper efectivamente ejecutados están identificados por SHA256 en el resultado.

- `2026-12-15T20-08-11-742Z-bc28f412`: repetición APROBADA de los 19 casos con el ejecutor actual; limpieza aprobada. Esta es la evidencia vigente enlazada por el manifiesto SQL. Sin `--live`, el descubrimiento de Node registra un caso omitido expresamente: no abre conexión ni acredita integración.
