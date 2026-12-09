-- SOLO LECTURA. Ejecutar independientemente de otros archivos en la base elegida por DBA.
-- Contrastar base/servidor/motor/columnas antes de aprobar DDL. No acredita aislamiento por sí solo.
SELECT DATABASE() AS base_actual, VERSION() AS version_motor;
SELECT TABLE_NAME, ENGINE, TABLE_COLLATION FROM information_schema.TABLES
WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN
('adm_perfil','adm_permiso','adm_perfil_permiso','adm_usuario_perfil','remit_dest_interno',
 'adm_rbac_evento','adm_rbac_gestion_evento','adm_rbac_serializacion');
SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,CHARACTER_SET_NAME,COLLATION_NAME
FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE()
AND TABLE_NAME IN ('adm_rbac_evento','adm_rbac_gestion_evento','adm_rbac_serializacion')
ORDER BY TABLE_NAME,ORDINAL_POSITION;
SELECT TABLE_NAME,INDEX_NAME,NON_UNIQUE,COLUMN_NAME,SEQ_IN_INDEX FROM information_schema.STATISTICS
WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('adm_perfil','adm_permiso','adm_rbac_evento','adm_rbac_gestion_evento')
ORDER BY TABLE_NAME,INDEX_NAME,SEQ_IN_INDEX;
