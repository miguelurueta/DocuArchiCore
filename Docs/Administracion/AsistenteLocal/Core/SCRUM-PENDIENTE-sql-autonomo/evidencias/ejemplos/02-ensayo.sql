-- ARCHIVO AUTONOMO: configurar y ejecutar completo, sin ejecutar 00 previamente.
-- ENSAYO: termina en ROLLBACK y revierte los cambios. No los guarda.
-- Usar una conexion dedicada sin transacciones pendientes y un cliente con parada al primer error.
-- Este archivo inicia su transaccion y vuelve a comprobar personas, esquema y estado del plan.
-- Si hay error, detenerse y ejecutar ROLLBACK; no continuar hasta COMMIT.
-- Solo es editable el bloque de configuracion; no mezclar fragmentos de otros archivos.
-- Plan: f76d4669e9764e8abf00559a247032a3 / revision 1
-- CONFIGURACION EDITABLE: ajustar estos dos SET antes de ejecutar ESTE archivo completo.
-- Responsable: autor de nuevas auditorias; no es el usuario de conexion MySQL.
-- Destinatario: solo para una asignacion ya solicitada; en otro caso conservar NULL.
SET @responsable_id := 101;
SET @usuario_destinatario_id := NULL;
START TRANSACTION;
SET @asistente_aplicar := 1;
SET @asistente_fallos := '';

-- Comprobacion C0001: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((BINARY DATABASE() <=> BINARY 'perfil_a'),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0001'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0002: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((BINARY VERSION() <=> BINARY '5.7.44'),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0002'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0003: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN ('adm_perfil','adm_perfil_permiso','adm_permiso','adm_rbac_evento','remit_dest_interno'))=5),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0003'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0004: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_perfil'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY 'auto_increment'
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0004'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0005: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 80
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'codigo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(80)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0005'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0006: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 120
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'nombre'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(120)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0006'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0007: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 250
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'descripcion'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(250)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0007'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0008: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'activo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'tinyint(1)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0008'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0009: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'creado_en'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0009'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0010: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'creado_por'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0010'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0011: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'actualizado_en'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0011'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0012: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'actualizado_por'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0012'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0013: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_perfil'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0013'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0014: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_permiso'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0014'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0015: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'activo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'tinyint(1)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0015'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0016: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'asignado_en'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0016'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0017: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'asignado_por'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_perfil_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0017'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0018: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_permiso'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY 'auto_increment'
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0018'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0019: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 120
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'codigo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(120)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0019'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0020: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 160
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'nombre'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(160)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0020'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0021: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 250
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'descripcion'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(250)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0021'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0022: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 80
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'modulo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(80)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0022'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0023: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'activo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'tinyint(1)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0023'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0024: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'creado_en'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0024'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0025: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'creado_por'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0025'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0026: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'actualizado_en'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0026'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0027: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'actualizado_por'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0027'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0028: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_evento'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'bigint(20) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY 'auto_increment'
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0028'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0029: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 36
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'ascii'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'clave_idempotencia'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'char(36)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0029'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0030: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 64
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'ascii'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'huella_solicitud'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'char(64)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0030'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0031: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_perfil'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0031'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0032: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_permiso'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0032'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0033: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 80
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'perfil_codigo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(80)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0033'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0034: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 120
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'permiso_codigo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(120)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0034'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0035: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_actor'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0035'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0036: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 12
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'ascii'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'operacion'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(12)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0036'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0037: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 8
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'ascii'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'estado_anterior'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(8)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0037'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0038: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 8
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'ascii'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'estado_actual'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(8)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0038'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0039: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'cambio_aplicado'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'tinyint(1)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0039'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0040: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 250
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'motivo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(250)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0040'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0041: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'usuarios_afectados'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0041'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0042: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 64
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'ascii'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'request_id'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(64)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0042'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0043: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'fecha_utc'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_rbac_evento'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0043'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0044: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_Remit_Dest_Int'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'remit_dest_interno'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0044'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0045: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 120
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'Login_Usuario'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(120)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'remit_dest_interno'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0045'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0046: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'Estado_Usuario'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(11)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'remit_dest_interno'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0046'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0047: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo'),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0047'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0048: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_perfil' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo'),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0048'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0049: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_perfil WHERE (BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'))=0 OR ((SELECT COUNT(*) FROM adm_perfil WHERE (BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'))=1 AND (SELECT COUNT(*) FROM adm_perfil WHERE (BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO') AND (`activo` <=> 1
    AND BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'
    AND `creado_en` IS NOT NULL
    AND `creado_por` <=> @responsable_id
    AND BINARY CONVERT(`descripcion` USING utf8mb4) <=> BINARY 'Descripcion QA'
    AND BINARY CONVERT(`nombre` USING utf8mb4) <=> BINARY 'Perfil QA nuevo'))=1)),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0049'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0050: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_permiso WHERE (`activo` <=> 1
    AND `actualizado_en` IS NULL
    AND `actualizado_por` IS NULL
    AND BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER'
    AND BINARY CONVERT(`creado_en` USING utf8mb4) <=> BINARY '2026-12-05 15:27:31'
    AND `creado_por` IS NULL
    AND BINARY CONVERT(`descripcion` USING utf8mb4) <=> BINARY 'Permite visualizar el modulo Administrador'
    AND `id_permiso` <=> 1
    AND BINARY CONVERT(`modulo` USING utf8mb4) <=> BINARY 'ADMINISTRADOR'
    AND BINARY CONVERT(`nombre` USING utf8mb4) <=> BINARY 'Ver modulo administrador'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0050'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0051: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=0 OR ((SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1 AND (SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')) AND (`activo` <=> 1
    AND `asignado_en` IS NOT NULL
    AND `asignado_por` <=> @responsable_id
    AND `id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1)),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0051'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0052: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY '1b05a2b8-e472-48d3-95ad-dc053e61bd1d'))=0 OR ((SELECT COUNT(*) FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY '1b05a2b8-e472-48d3-95ad-dc053e61bd1d'))=1 AND (SELECT COUNT(*) FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY '1b05a2b8-e472-48d3-95ad-dc053e61bd1d') AND (`cambio_aplicado` <=> 1
    AND BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY '1b05a2b8-e472-48d3-95ad-dc053e61bd1d'
    AND BINARY CONVERT(`estado_actual` USING utf8mb4) <=> BINARY 'ACTIVO'
    AND BINARY CONVERT(`estado_anterior` USING utf8mb4) <=> BINARY 'AUSENTE'
    AND `fecha_utc` IS NOT NULL
    AND BINARY CONVERT(`huella_solicitud` USING utf8mb4) <=> BINARY 'eaf32c830112ce5f49a64b45971646cb1f8f62b79823344dab1a8ed9933a8740'
    AND `id_actor` <=> @responsable_id
    AND `id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')
    AND BINARY CONVERT(`motivo` USING utf8mb4) <=> BINARY 'Preparacion QA perfil'
    AND BINARY CONVERT(`operacion` USING utf8mb4) <=> BINARY 'asignar'
    AND BINARY CONVERT(`perfil_codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'
    AND BINARY CONVERT(`permiso_codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER'
    AND BINARY CONVERT(`request_id` USING utf8mb4) <=> BINARY 'f7273056c5ff4214a617b2cc1ca2ceea'
    AND `usuarios_afectados` <=> 0))=1)),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0052'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0053: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_perfil_permiso WHERE id_perfil=(SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO'))=0+(SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0053'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0054: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((((SELECT COUNT(*) FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY '1b05a2b8-e472-48d3-95ad-dc053e61bd1d'))=0 AND ((SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=0)) OR ((SELECT COUNT(*) FROM adm_rbac_evento WHERE (`cambio_aplicado` <=> 1
    AND BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY '1b05a2b8-e472-48d3-95ad-dc053e61bd1d'
    AND BINARY CONVERT(`estado_actual` USING utf8mb4) <=> BINARY 'ACTIVO'
    AND BINARY CONVERT(`estado_anterior` USING utf8mb4) <=> BINARY 'AUSENTE'
    AND `fecha_utc` IS NOT NULL
    AND BINARY CONVERT(`huella_solicitud` USING utf8mb4) <=> BINARY 'eaf32c830112ce5f49a64b45971646cb1f8f62b79823344dab1a8ed9933a8740'
    AND `id_actor` <=> @responsable_id
    AND `id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')
    AND BINARY CONVERT(`motivo` USING utf8mb4) <=> BINARY 'Preparacion QA perfil'
    AND BINARY CONVERT(`operacion` USING utf8mb4) <=> BINARY 'asignar'
    AND BINARY CONVERT(`perfil_codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'
    AND BINARY CONVERT(`permiso_codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER'
    AND BINARY CONVERT(`request_id` USING utf8mb4) <=> BINARY 'f7273056c5ff4214a617b2cc1ca2ceea'
    AND `usuarios_afectados` <=> 0))=1 AND ((SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`activo` <=> 1
    AND `asignado_en` IS NOT NULL
    AND `asignado_por` <=> @responsable_id
    AND `id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1))),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0054'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0055: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='clave_idempotencia' AND MAX(SUB_PART) IS NULL),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0055'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0056: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND COLUMN_NAME='id_perfil' AND REFERENCED_TABLE_NAME='adm_perfil' AND REFERENCED_COLUMN_NAME='id_perfil')=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0056'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0057: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND COLUMN_NAME='id_permiso' AND REFERENCED_TABLE_NAME='adm_permiso' AND REFERENCED_COLUMN_NAME='id_permiso')=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0057'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0058: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND COLUMN_NAME='id_actor' AND REFERENCED_TABLE_NAME='remit_dest_interno' AND REFERENCED_COLUMN_NAME='id_Remit_Dest_Int')=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0058'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0059: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((@usuario_destinatario_id IS NULL),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0059'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0060: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((@responsable_id REGEXP '^[1-9][0-9]*$' AND @responsable_id BETWEEN 1 AND 4294967295),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0060'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0061: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@responsable_id AND Estado_Usuario=1)=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0061'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);
SELECT @asistente_aplicar AS precondiciones_ok;
SELECT @asistente_fallos AS comprobaciones_fallidas FROM DUAL WHERE @asistente_aplicar=0;

INSERT INTO adm_perfil (
  `nombre`, `descripcion`, `codigo`, `activo`,
  `creado_en`, `creado_por`
) SELECT
  'Perfil QA nuevo', 'Descripcion QA', 'QA_AUTONOMO', 1,
  NOW(), @responsable_id
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_perfil WHERE (BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'));

INSERT INTO adm_perfil_permiso (
  `id_perfil`, `id_permiso`, `activo`, `asignado_en`,
  `asignado_por`
) SELECT
  (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO'), (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER'), 1, NOW(),
  @responsable_id
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')));

INSERT INTO adm_rbac_evento (
  `estado_anterior`, `usuarios_afectados`, `operacion`, `cambio_aplicado`,
  `id_actor`, `fecha_utc`, `request_id`, `estado_actual`,
  `id_permiso`, `huella_solicitud`, `permiso_codigo`, `clave_idempotencia`,
  `perfil_codigo`, `motivo`, `id_perfil`
) SELECT
  'AUSENTE', 0, 'asignar', 1,
  @responsable_id, UTC_TIMESTAMP(), 'f7273056c5ff4214a617b2cc1ca2ceea', 'ACTIVO',
  (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER'), 'eaf32c830112ce5f49a64b45971646cb1f8f62b79823344dab1a8ed9933a8740', 'ADM_MENU_VER', '1b05a2b8-e472-48d3-95ad-dc053e61bd1d',
  'QA_AUTONOMO', 'Preparacion QA perfil', (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY '1b05a2b8-e472-48d3-95ad-dc053e61bd1d'));

SET @asistente_condicion_ok := NULL;
SET @asistente_fallos := NULL;
SET @asistente_aplicar := 0;
ROLLBACK;