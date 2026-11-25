-- SCRUM-500: ejecutar MANUALMENTE en la base Workflow del alias WF.
-- Compatible con la sintaxis de MySQL 5.1.37 inspeccionado.
-- Alcance solicitado: solo estos dos catalogos; conservar columnas y datos.
-- ALTER TABLE reconstruye la tabla y puede bloquear su uso mientras termina.
-- Cada ALTER hace commit implicito: START TRANSACTION no permite revertirlos.

SELECT DATABASE() AS BaseActual;

ALTER TABLE `configuracion_gabinete` ENGINE=InnoDB;
SHOW WARNINGS;

ALTER TABLE `actividades_generales_workflow` ENGINE=InnoDB;
SHOW WARNINGS;

-- Resultado requerido: exactamente estas dos tablas con ENGINE=InnoDB.
SELECT TABLE_NAME, ENGINE
FROM information_schema.TABLES
WHERE TABLE_SCHEMA=DATABASE()
  AND TABLE_NAME IN ('configuracion_gabinete','actividades_generales_workflow')
ORDER BY TABLE_NAME;
