-- SCRUM-246: variante compatible con el servidor local MySQL 5.1.37.
-- Aplicada en DA el 2026-11-17, con respaldo y ensayo restaurado previos.
-- NO ejecutar de nuevo si las columnas ya existen.
-- Precondiciones: confirmar destino, detener consumidores/recuperación,
-- respaldar estructura y datos Email y verificar la tabla InnoDB existente.
-- No crea tablas en WF ni cambia remitentes, catálogos o correos históricos.
-- MySQL 5.1 no impone CHECK: las validaciones de manifiesto/integridad
-- corresponden al servicio, repositorio y Worker. No afirmar equivalencia
-- con las restricciones de la variante para MySQL >= 8.0.16.

ALTER TABLE ra_email_outbox
 ADD COLUMN cantidad_adjuntos INT UNSIGNED NOT NULL DEFAULT 0,
 ADD COLUMN hash_manifiesto_adjuntos CHAR(64)
   CHARACTER SET ascii COLLATE ascii_bin DEFAULT NULL;

-- Verificación posterior, de solo lectura:
SHOW COLUMNS FROM ra_email_outbox;
SELECT COUNT(*) AS filas_con_manifiesto_inconsistente
FROM ra_email_outbox
WHERE (cantidad_adjuntos = 0 AND hash_manifiesto_adjuntos IS NOT NULL)
   OR (cantidad_adjuntos > 0 AND hash_manifiesto_adjuntos IS NULL);
