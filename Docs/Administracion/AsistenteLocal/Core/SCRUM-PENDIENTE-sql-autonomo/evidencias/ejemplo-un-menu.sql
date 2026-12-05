-- ARCHIVO AUTONOMO: configurar y ejecutar completo, sin ejecutar 00 previamente.
-- ENSAYO: termina en ROLLBACK y revierte los cambios. No los guarda.
-- Usar una conexion dedicada sin transacciones pendientes y un cliente con parada al primer error.
-- Este archivo inicia su transaccion y vuelve a comprobar personas, esquema y estado del plan.
-- Si hay error, detenerse y ejecutar ROLLBACK; no continuar hasta COMMIT.
-- Solo es editable el bloque de configuracion; no mezclar fragmentos de otros archivos.
-- Plan: 0b430fff5fc544f68831e47cdb25b7aa / revision 1
-- CONFIGURACION EDITABLE: ajustar estos dos SET antes de ejecutar ESTE archivo completo.
-- Responsable: autor de nuevas auditorias; no es el usuario de conexion MySQL.
-- Destinatario: solo para una asignacion ya solicitada; en otro caso conservar NULL.
SET @responsable_id := 200;
SET @usuario_destinatario_id := NULL;
START TRANSACTION;
SET @asistente_aplicar := 1;
SET @asistente_fallos := '';

-- Comprobacion C0001: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((BINARY DATABASE() <=> BINARY 'fixture'),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0001'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0002: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((BINARY VERSION() <=> BINARY '5.7.44'),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0002'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0003: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN ('adm_menu_permiso','adm_permiso','ra_menu_principal','remit_dest_interno'))=4),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0003'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0004: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_menu_principal'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_menu_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0004'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0005: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_permiso'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_menu_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0005'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0006: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'activo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'tinyint(1)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_menu_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0006'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0007: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'creado_en'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_menu_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0007'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0008: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'creado_por'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_menu_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0008'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0009: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_permiso'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY 'auto_increment'
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0009'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0010: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 120
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'codigo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(120)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0010'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0011: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 160
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'nombre'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(160)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0011'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0012: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 250
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'descripcion'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(250)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0012'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0013: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 80
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'modulo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(80)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0013'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0014: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'activo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'tinyint(1)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0014'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0015: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'creado_en'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0015'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0016: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'creado_por'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0016'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0017: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'actualizado_en'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'datetime'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0017'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0018: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'actualizado_por'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'adm_permiso'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0018'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0019: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'IdMenuPrincipal'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY 'auto_increment'
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0019'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0020: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 70
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'NombreModulo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(70)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0020'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0021: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 70
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'ValueNode'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(70)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0021'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0022: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 65535
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'ToltipNode'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'text'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0022'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0023: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 300
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'UrlNode'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(300)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0023'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0024: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 60
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'PageName'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(60)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0024'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0025: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'VisibleNode'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0025'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0026: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 60
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'NodoPlantillaRadicado'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(60)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0026'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0027: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 20
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'TipoPlantilla'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(20)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0027'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0028: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'IdPlantilla'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0028'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0029: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 65535
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'UrlExterna'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'text'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0029'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0030: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 65535
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'UrlContent'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'text'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0030'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0031: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 40
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'ValueContent'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(40)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0031'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0032: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 60
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'ValueCard'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(60)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0032'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0033: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 120
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'ValueCardConten'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(120)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0033'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0034: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 20
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'TIpoModulo'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(20)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0034'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0035: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'AcesoDirecto'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0035'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0036: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'IdPadre'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(11)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'YES'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0036'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0037: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'Orden'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0037'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0038: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 120
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'Icono'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(120)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'ra_menu_principal'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0038'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0039: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'id_Remit_Dest_Int'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(10) unsigned'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'remit_dest_interno'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0039'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0040: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` <=> 120
    AND BINARY CONVERT(`CHARACTER_SET_NAME` USING utf8mb4) <=> BINARY 'latin1'
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'Login_Usuario'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'varchar(120)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'remit_dest_interno'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0040'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0041: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (`CHARACTER_MAXIMUM_LENGTH` IS NULL
    AND `CHARACTER_SET_NAME` IS NULL
    AND BINARY CONVERT(`COLUMN_NAME` USING utf8mb4) <=> BINARY 'Estado_Usuario'
    AND BINARY CONVERT(`COLUMN_TYPE` USING utf8mb4) <=> BINARY 'int(11)'
    AND BINARY CONVERT(`EXTRA` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`IS_NULLABLE` USING utf8mb4) <=> BINARY 'NO'
    AND BINARY CONVERT(`TABLE_NAME` USING utf8mb4) <=> BINARY 'remit_dest_interno'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0041'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0042: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND COLUMN_NAME='IdMenuPrincipal' AND EXTRA LIKE '%auto_increment%')=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0042'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0043: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='ValueNode'),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0043'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0044: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo'),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0044'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0045: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM ra_menu_principal WHERE (`AcesoDirecto` <=> 0
    AND BINARY CONVERT(`Icono` USING utf8mb4) <=> BINARY 'fa-solid fa-shield-halved'
    AND `IdMenuPrincipal` <=> 900000
    AND `IdPadre` <=> 0
    AND `IdPlantilla` <=> 0
    AND BINARY CONVERT(`NodoPlantillaRadicado` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`NombreModulo` USING utf8mb4) <=> BINARY 'Administrador'
    AND `Orden` <=> 90
    AND BINARY CONVERT(`PageName` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`TIpoModulo` USING utf8mb4) <=> BINARY 'ADM'
    AND BINARY CONVERT(`TipoPlantilla` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ToltipNode` USING utf8mb4) <=> BINARY 'Administracion del sistema'
    AND BINARY CONVERT(`UrlContent` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`UrlExterna` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`UrlNode` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueCard` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueCardConten` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueContent` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-PR-00'
    AND `VisibleNode` <=> 1))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0045'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0046: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'))=0 OR ((SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'))=1 AND (SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01') AND (`AcesoDirecto` <=> 1
    AND BINARY CONVERT(`Icono` USING utf8mb4) <=> BINARY 'fa-solid fa-file-lines'
    AND `IdPadre` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-PR-00')
    AND `IdPlantilla` <=> 0
    AND BINARY CONVERT(`NodoPlantillaRadicado` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`NombreModulo` USING utf8mb4) <=> BINARY 'Registro d''OBrien'
    AND `Orden` <=> 10
    AND BINARY CONVERT(`PageName` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`TIpoModulo` USING utf8mb4) <=> BINARY 'ADM'
    AND BINARY CONVERT(`TipoPlantilla` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ToltipNode` USING utf8mb4) <=> BINARY 'Registro aislado'
    AND BINARY CONVERT(`UrlContent` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`UrlExterna` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`UrlNode` USING utf8mb4) <=> BINARY '/dashboard/administrador/acotado'
    AND BINARY CONVERT(`ValueCard` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueCardConten` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueContent` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'
    AND `VisibleNode` <=> 1))=1)),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0046'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0047: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_permiso WHERE (`activo` <=> 1
    AND `actualizado_en` IS NULL
    AND `actualizado_por` IS NULL
    AND BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER'
    AND BINARY CONVERT(`creado_en` USING utf8mb4) <=> BINARY '2026-12-05 15:31:41'
    AND `creado_por` IS NULL
    AND BINARY CONVERT(`descripcion` USING utf8mb4) <=> BINARY 'Permite visualizar el modulo Administrador'
    AND `id_permiso` <=> 1
    AND BINARY CONVERT(`modulo` USING utf8mb4) <=> BINARY 'ADMINISTRADOR'
    AND BINARY CONVERT(`nombre` USING utf8mb4) <=> BINARY 'Ver modulo administrador'))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0047'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0048: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`activo` <=> 1
    AND BINARY CONVERT(`creado_en` USING utf8mb4) <=> BINARY '2026-12-05 15:31:41'
    AND `creado_por` IS NULL
    AND `id_menu_principal` <=> 900000
    AND `id_permiso` <=> 1))=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0048'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0049: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=0 OR ((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1 AND (SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')) AND (`activo` <=> 1
    AND `creado_en` IS NOT NULL
    AND `creado_por` <=> @responsable_id
    AND `id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1)),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0049'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0050: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01'))=0+(SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0050'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0051: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-PR-00'))=1+0),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0051'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0052: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM ra_menu_principal WHERE BINARY UrlNode=BINARY '/dashboard/administrador/acotado' AND NOT (BINARY ValueNode=BINARY 'ADM-ACOTADO-01'))=0),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0052'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0053: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((@usuario_destinatario_id IS NULL),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0053'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0054: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF((@responsable_id REGEXP '^[1-9][0-9]*$' AND @responsable_id BETWEEN 1 AND 4294967295),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0054'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);

-- Comprobacion C0055: si falla, revisar esta condicion y regenerar el plan cuando corresponda.
SET @asistente_condicion_ok := IF(((SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@responsable_id AND Estado_Usuario=1)=1),1,0);
SET @asistente_fallos := IF(@asistente_condicion_ok=1,@asistente_fallos,CONCAT_WS(',',NULLIF(@asistente_fallos,''),'C0055'));
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND @asistente_condicion_ok=1,1,0);
SELECT @asistente_aplicar AS precondiciones_ok;
SELECT @asistente_fallos AS comprobaciones_fallidas FROM DUAL WHERE @asistente_aplicar=0;

INSERT INTO ra_menu_principal (
  `NombreModulo`, `ValueNode`, `ToltipNode`, `UrlNode`,
  `PageName`, `VisibleNode`, `NodoPlantillaRadicado`, `TipoPlantilla`,
  `IdPlantilla`, `UrlExterna`, `UrlContent`, `ValueContent`,
  `ValueCard`, `ValueCardConten`, `TIpoModulo`, `AcesoDirecto`,
  `IdPadre`, `Orden`, `Icono`
) SELECT
  'Registro d''OBrien', 'ADM-ACOTADO-01', 'Registro aislado', '/dashboard/administrador/acotado',
  '', 1, '', '',
  0, '', '', '',
  '', '', 'ADM', 1,
  (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-PR-00'), 10, 'fa-solid fa-file-lines'
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'));

INSERT INTO adm_menu_permiso (
  `id_menu_principal`, `id_permiso`, `activo`, `creado_en`,
  `creado_por`
) SELECT
  (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01'), (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER'), 1, NOW(),
  @responsable_id
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01')
    AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')));

SET @asistente_condicion_ok := NULL;
SET @asistente_fallos := NULL;
SET @asistente_aplicar := 0;
ROLLBACK;