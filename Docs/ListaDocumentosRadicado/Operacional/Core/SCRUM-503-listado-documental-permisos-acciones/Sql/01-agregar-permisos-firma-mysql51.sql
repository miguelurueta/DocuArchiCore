-- SCRUM-503. Base documental (alias DA), donde existen ambas tablas.
-- MySQL 5.1. Ejecutar cada ALTER una sola vez, si sus columnas no existen.
-- No concede permisos a usuarios; las filas existentes inician en 0.

ALTER TABLE perfilar_usuario_radicador
    ADD COLUMN FIRMA_DIGITAL_DOCUMENTO_RA INT NOT NULL DEFAULT 0;

ALTER TABLE remit_dest_interno_perfil_produccion
    ADD COLUMN FIRMA_DIGITAL_DOCUMENTO_MIG INT NOT NULL DEFAULT 0,
    ADD COLUMN FIRMA_DIGITAL_DOCUMENTO_COR INT NOT NULL DEFAULT 0;
