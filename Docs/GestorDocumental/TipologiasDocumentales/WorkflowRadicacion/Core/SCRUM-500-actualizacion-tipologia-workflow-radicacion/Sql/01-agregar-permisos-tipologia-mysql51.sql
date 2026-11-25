-- SCRUM-500. Ejecutar cada ALTER una sola vez, si la columna no existe.

-- Base de Workflow:
ALTER TABLE permisos_usuario_workflow
    ADD COLUMN UTIL_WF_UPDATE_TIPOLOGIA INT NOT NULL DEFAULT 0;

-- Base documental (Radicacion y Produccion):
ALTER TABLE perfilar_usuario_radicador
    ADD COLUMN UTIL_RA_UPDATE_TIPOLOGIA INT NOT NULL DEFAULT 0;

ALTER TABLE remit_dest_interno_perfil_produccion
    ADD COLUMN UTIL_PR_UPDATE_TIPOLOGIA INT NOT NULL DEFAULT 0;
