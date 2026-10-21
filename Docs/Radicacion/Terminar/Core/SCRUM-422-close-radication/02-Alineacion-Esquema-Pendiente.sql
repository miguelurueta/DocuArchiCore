-- SCRUM-422: aplicada en la base revisada el 2026-10-21, con autorizacion del usuario.
-- Resultado: evidencias/schema-alignment-execution.json. NO repetir en esa base.
-- Se conserva el nombre original para trazabilidad y revision de otras instalaciones.
-- Solo sobre la base local/QA identificada y expresamente autorizada.
-- El DDL MySQL hace commit implicito: no envolverlo en una transaccion
-- ni prometer rollback. No ejecutar sobre produccion.
--
-- Prerrequisitos operativos obligatorios antes de los ALTER:
-- 1. Identificar base y entorno; detener escritores y procesos de cleanup.
-- 2. Respaldar estructura y datos; comprobar restauracion fuera de esta base.
-- 3. Inspeccionar usos/dependencias de fecha_expiracion y detalle.
-- 4. Consultar conteos y contenido existente bajo acceso autorizado.
--    Si hay datos, definir y aprobar su preservacion antes de eliminar columnas.
-- 5. Obtener autorizacion explicita para estas tres eliminaciones.
--
-- Diferencias observadas (schema-observed.json):
-- fecha_expiracion DATETIME NOT NULL sin default; indice de expiracion;
-- detalle LONGTEXT nullable. El contrato aprobado excluye los tres.
-- No eliminar ni recrear tablas, PK, FK, auditorias o idempotencias.

ALTER TABLE ra_cierre_radicacion_idempotencia
    DROP INDEX IX_ra_cierre_idem_expiracion,
    DROP COLUMN fecha_expiracion;

ALTER TABLE ra_cierre_radicacion_auditoria
    DROP COLUMN detalle;

-- Despues: ejecutar scrum422SchemaPreflight.js y comparar esquema completo
-- con 01-create-close-radication-mysql51.sql. Comprobar conteos e integridad
-- contra respaldo. No declarar listo el runtime solo por eliminar estos campos:
-- faltan permisos efectivos, locks, API y pruebas HTTP reales.
