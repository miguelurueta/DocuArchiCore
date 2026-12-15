-- SOLO LECTURA: no crea, migra, concede ni reactiva objetos.
SELECT DATABASE() AS base_actual,VERSION() AS version_motor,@@session.time_zone AS zona_horaria;
SELECT TABLE_NAME,ENGINE,TABLE_COLLATION FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('remit_dest_interno','adm_permiso','adm_perfil','adm_perfil_permiso','adm_usuario_perfil','adm_rbac_serializacion','adm_rbac_evento','adm_rbac_gestion_evento') ORDER BY TABLE_NAME;
SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,EXTRA,CHARACTER_SET_NAME,COLLATION_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('remit_dest_interno','adm_permiso','adm_perfil','adm_perfil_permiso','adm_usuario_perfil') ORDER BY TABLE_NAME,ORDINAL_POSITION;
SELECT TABLE_NAME,INDEX_NAME,NON_UNIQUE,SEQ_IN_INDEX,COLUMN_NAME FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('adm_permiso','adm_perfil','adm_perfil_permiso','adm_usuario_perfil') ORDER BY TABLE_NAME,INDEX_NAME,SEQ_IN_INDEX;
SELECT TABLE_NAME,CONSTRAINT_NAME,COLUMN_NAME,REFERENCED_TABLE_NAME,REFERENCED_COLUMN_NAME FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND REFERENCED_TABLE_NAME IS NOT NULL AND TABLE_NAME IN ('adm_permiso','adm_perfil','adm_perfil_permiso','adm_usuario_perfil') ORDER BY TABLE_NAME,CONSTRAINT_NAME;
SELECT codigo,nombre,descripcion,modulo,activo FROM adm_permiso WHERE codigo IN ('ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR','ADM_OCR_ALMACENAMIENTO_CONSULTA') ORDER BY codigo;
SELECT codigo,nombre,activo FROM adm_perfil ORDER BY codigo;
-- Contrastar SHOW CREATE TABLE y evidencia antes de aplicar. IF NOT EXISTS no valida compatibilidad.
