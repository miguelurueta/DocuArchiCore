-- SCRUM-503. Ejecutar en la base documental (alias DA).
-- MySQL 5.1. Ejecutar una sola vez si no existe ninguna de estas columnas.
-- Consultar antes/despues con 02-verificar-permisos-firma.sql.
-- No concede permisos a usuarios; las filas existentes inician en 0.

ALTER TABLE remit_dest_interno_perfil_produccion
    ADD COLUMN UTIL_VER_RA_CONSULTA_VERSION_DOCUMENTO INT NOT NULL DEFAULT 0,
    ADD COLUMN UTIL_VER_COR_CONSULTA_VERSION_DOCUMENTO INT NOT NULL DEFAULT 0,
    ADD COLUMN UTIL_VER_PR_CONSULTA_VERSION_DOCUMENTO INT NOT NULL DEFAULT 0,
    ADD COLUMN UTIL_VER_DA_CONSULTA_VERSION_DOCUMENTO INT NOT NULL DEFAULT 0,
    ADD COLUMN UTIL_VER_MIG_CONSULTA_VERSION_DOCUMENTO INT NOT NULL DEFAULT 0;
