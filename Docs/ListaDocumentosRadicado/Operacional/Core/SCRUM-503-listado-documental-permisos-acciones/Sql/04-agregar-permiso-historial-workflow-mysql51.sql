-- SCRUM-503. Ejecutar en la base Workflow (alias WF).
-- MySQL 5.1. Ejecutar una sola vez si la columna no existe.
-- Consultar antes/despues con 02-verificar-permisos-firma.sql.
-- No concede permisos a usuarios; las filas existentes inician en 0.

ALTER TABLE permisos_usuario_workflow
    ADD COLUMN UTIL_VER_WF_CONSULTA_VERSION_DOCUMENTO INT NOT NULL DEFAULT 0;
