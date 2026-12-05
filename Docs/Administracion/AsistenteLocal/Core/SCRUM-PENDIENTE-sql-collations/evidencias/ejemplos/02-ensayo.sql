-- ARCHIVO AUTONOMO: configurar y ejecutar completo, sin ejecutar 00 previamente.
-- ENSAYO: termina en ROLLBACK y revierte los cambios. No los guarda.
-- Usar una conexion dedicada sin transacciones pendientes y un cliente con parada al primer error.
-- Este archivo inicia su transaccion y vuelve a comprobar personas, esquema y estado del plan.
-- Si hay error, detenerse y ejecutar ROLLBACK; no continuar hasta COMMIT.
-- Solo es editable el bloque de configuracion; no mezclar fragmentos de otros archivos.
-- Plan: 6c02b54c52804c5c8dd0e59c42036b2c / revision 1
-- CONFIGURACION EDITABLE: ajustar estos dos SET antes de ejecutar ESTE archivo completo.
-- Responsable: autor de nuevas auditorias; no es el usuario de conexion MySQL.
-- Destinatario: solo para una asignacion ya solicitada; en otro caso conservar NULL.
SET @responsable_id := 101;
SET @usuario_destinatario_id := NULL;
START TRANSACTION;
SET @asistente_aplicar := 0;
SET @asistente_comprobadas := 0;
SET @asistente_fallos := _binary'';
SET @asistente_comprobadas := @asistente_comprobadas + IF((BINARY DATABASE() <=> BINARY 'perfil_a'),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0001')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF((BINARY VERSION() <=> BINARY '5.7.44'),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0002')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN ('adm_perfil','adm_perfil_permiso','adm_permiso','adm_rbac_evento','remit_dest_interno'))=5),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0003')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COALESCE(SUM(BINARY CONCAT_WS(_binary':',IFNULL(BINARY HEX(CONVERT(COLUMN_TYPE USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(IS_NULLABLE USING utf8mb4)), _binary'~'),IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~'),IFNULL(BINARY HEX(CONVERT(CHARACTER_SET_NAME USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(EXTRA USING utf8mb4)), _binary'~')) <=> BINARY CASE BINARY COLUMN_NAME
    WHEN BINARY 'id_perfil' THEN '696E742831302920756E7369676E6564:4E4F:~:~:6175746F5F696E6372656D656E74'
    WHEN BINARY 'codigo' THEN '7661726368617228383029:4E4F:80:6C6174696E31:'
    WHEN BINARY 'nombre' THEN '766172636861722831323029:4E4F:120:6C6174696E31:'
    WHEN BINARY 'descripcion' THEN '766172636861722832353029:594553:250:6C6174696E31:'
    WHEN BINARY 'activo' THEN '74696E79696E74283129:4E4F:~:~:'
    WHEN BINARY 'creado_en' THEN '6461746574696D65:4E4F:~:~:'
    WHEN BINARY 'creado_por' THEN '696E742831302920756E7369676E6564:594553:~:~:'
    WHEN BINARY 'actualizado_en' THEN '6461746574696D65:594553:~:~:'
    WHEN BINARY 'actualizado_por' THEN '696E742831302920756E7369676E6564:594553:~:~:'
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'adm_perfil')=9),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0004')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COALESCE(SUM(BINARY CONCAT_WS(_binary':',IFNULL(BINARY HEX(CONVERT(COLUMN_TYPE USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(IS_NULLABLE USING utf8mb4)), _binary'~'),IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~'),IFNULL(BINARY HEX(CONVERT(CHARACTER_SET_NAME USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(EXTRA USING utf8mb4)), _binary'~')) <=> BINARY CASE BINARY COLUMN_NAME
    WHEN BINARY 'id_perfil' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'id_permiso' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'activo' THEN '74696E79696E74283129:4E4F:~:~:'
    WHEN BINARY 'asignado_en' THEN '6461746574696D65:4E4F:~:~:'
    WHEN BINARY 'asignado_por' THEN '696E742831302920756E7369676E6564:594553:~:~:'
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'adm_perfil_permiso')=5),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0005')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COALESCE(SUM(BINARY CONCAT_WS(_binary':',IFNULL(BINARY HEX(CONVERT(COLUMN_TYPE USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(IS_NULLABLE USING utf8mb4)), _binary'~'),IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~'),IFNULL(BINARY HEX(CONVERT(CHARACTER_SET_NAME USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(EXTRA USING utf8mb4)), _binary'~')) <=> BINARY CASE BINARY COLUMN_NAME
    WHEN BINARY 'id_permiso' THEN '696E742831302920756E7369676E6564:4E4F:~:~:6175746F5F696E6372656D656E74'
    WHEN BINARY 'codigo' THEN '766172636861722831323029:4E4F:120:6C6174696E31:'
    WHEN BINARY 'nombre' THEN '766172636861722831363029:4E4F:160:6C6174696E31:'
    WHEN BINARY 'descripcion' THEN '766172636861722832353029:594553:250:6C6174696E31:'
    WHEN BINARY 'modulo' THEN '7661726368617228383029:4E4F:80:6C6174696E31:'
    WHEN BINARY 'activo' THEN '74696E79696E74283129:4E4F:~:~:'
    WHEN BINARY 'creado_en' THEN '6461746574696D65:4E4F:~:~:'
    WHEN BINARY 'creado_por' THEN '696E742831302920756E7369676E6564:594553:~:~:'
    WHEN BINARY 'actualizado_en' THEN '6461746574696D65:594553:~:~:'
    WHEN BINARY 'actualizado_por' THEN '696E742831302920756E7369676E6564:594553:~:~:'
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'adm_permiso')=10),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0006')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COALESCE(SUM(BINARY CONCAT_WS(_binary':',IFNULL(BINARY HEX(CONVERT(COLUMN_TYPE USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(IS_NULLABLE USING utf8mb4)), _binary'~'),IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~'),IFNULL(BINARY HEX(CONVERT(CHARACTER_SET_NAME USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(EXTRA USING utf8mb4)), _binary'~')) <=> BINARY CASE BINARY COLUMN_NAME
    WHEN BINARY 'id_evento' THEN '626967696E742832302920756E7369676E6564:4E4F:~:~:6175746F5F696E6372656D656E74'
    WHEN BINARY 'clave_idempotencia' THEN '6368617228333629:4E4F:36:6173636969:'
    WHEN BINARY 'huella_solicitud' THEN '6368617228363429:4E4F:64:6173636969:'
    WHEN BINARY 'id_perfil' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'id_permiso' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'perfil_codigo' THEN '7661726368617228383029:4E4F:80:6C6174696E31:'
    WHEN BINARY 'permiso_codigo' THEN '766172636861722831323029:4E4F:120:6C6174696E31:'
    WHEN BINARY 'id_actor' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'operacion' THEN '7661726368617228313229:4E4F:12:6173636969:'
    WHEN BINARY 'estado_anterior' THEN '76617263686172283829:4E4F:8:6173636969:'
    WHEN BINARY 'estado_actual' THEN '76617263686172283829:4E4F:8:6173636969:'
    WHEN BINARY 'cambio_aplicado' THEN '74696E79696E74283129:4E4F:~:~:'
    WHEN BINARY 'motivo' THEN '766172636861722832353029:4E4F:250:6C6174696E31:'
    WHEN BINARY 'usuarios_afectados' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'request_id' THEN '7661726368617228363429:4E4F:64:6173636969:'
    WHEN BINARY 'fecha_utc' THEN '6461746574696D65:4E4F:~:~:'
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'adm_rbac_evento')=16),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0007')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COALESCE(SUM(BINARY CONCAT_WS(_binary':',IFNULL(BINARY HEX(CONVERT(COLUMN_TYPE USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(IS_NULLABLE USING utf8mb4)), _binary'~'),IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~'),IFNULL(BINARY HEX(CONVERT(CHARACTER_SET_NAME USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(EXTRA USING utf8mb4)), _binary'~')) <=> BINARY CASE BINARY COLUMN_NAME
    WHEN BINARY 'id_Remit_Dest_Int' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'Login_Usuario' THEN '766172636861722831323029:4E4F:120:6C6174696E31:'
    WHEN BINARY 'Estado_Usuario' THEN '696E7428313129:4E4F:~:~:'
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'remit_dest_interno')=3),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0008')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo'),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0009')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_perfil' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo'),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0010')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_perfil WHERE (BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'))=0 OR ((SELECT COUNT(*) FROM adm_perfil WHERE (BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'))=1 AND (SELECT COUNT(*) FROM adm_perfil WHERE (BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO') AND (`activo` <=> 1 AND BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO' AND `creado_en` IS NOT NULL
    AND `creado_por` <=> @responsable_id AND BINARY CONVERT(`descripcion` USING utf8mb4) <=> BINARY 'Descripcion QA' AND BINARY CONVERT(`nombre` USING utf8mb4) <=> BINARY 'Perfil QA nuevo'))=1)),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0011')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_permiso WHERE (`activo` <=> 1 AND `actualizado_en` IS NULL AND `actualizado_por` IS NULL
    AND BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER' AND BINARY CONVERT(`creado_en` USING utf8mb4) <=> BINARY '2026-12-05 17:47:55' AND `creado_por` IS NULL
    AND BINARY CONVERT(`descripcion` USING utf8mb4) <=> BINARY 'Permite visualizar el modulo Administrador' AND `id_permiso` <=> 1 AND BINARY CONVERT(`modulo` USING utf8mb4) <=> BINARY 'ADMINISTRADOR'
    AND BINARY CONVERT(`nombre` USING utf8mb4) <=> BINARY 'Ver modulo administrador'))=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0012')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=0 OR ((SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1 AND (SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')) AND (`activo` <=> 1 AND `asignado_en` IS NOT NULL AND `asignado_por` <=> @responsable_id
    AND `id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1)),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0013')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY 'cd74c37b-6ef2-4c38-ada2-a958ad2a384f'))=0 OR ((SELECT COUNT(*) FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY 'cd74c37b-6ef2-4c38-ada2-a958ad2a384f'))=1 AND (SELECT COUNT(*) FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY 'cd74c37b-6ef2-4c38-ada2-a958ad2a384f') AND (`cambio_aplicado` <=> 1 AND BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY 'cd74c37b-6ef2-4c38-ada2-a958ad2a384f' AND BINARY CONVERT(`estado_actual` USING utf8mb4) <=> BINARY 'ACTIVO'
    AND BINARY CONVERT(`estado_anterior` USING utf8mb4) <=> BINARY 'AUSENTE' AND `fecha_utc` IS NOT NULL AND BINARY CONVERT(`huella_solicitud` USING utf8mb4) <=> BINARY 'eaf32c830112ce5f49a64b45971646cb1f8f62b79823344dab1a8ed9933a8740'
    AND `id_actor` <=> @responsable_id AND `id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')
    AND BINARY CONVERT(`motivo` USING utf8mb4) <=> BINARY 'Preparacion QA perfil' AND BINARY CONVERT(`operacion` USING utf8mb4) <=> BINARY 'asignar' AND BINARY CONVERT(`perfil_codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'
    AND BINARY CONVERT(`permiso_codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER' AND BINARY CONVERT(`request_id` USING utf8mb4) <=> BINARY '34035f8a665749549550562bcbc6dceb' AND `usuarios_afectados` <=> 0))=1)),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0014')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_perfil_permiso WHERE id_perfil=(SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO'))=0+(SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0015')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF((((SELECT COUNT(*) FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY 'cd74c37b-6ef2-4c38-ada2-a958ad2a384f'))=0 AND ((SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=0)) OR ((SELECT COUNT(*) FROM adm_rbac_evento WHERE (`cambio_aplicado` <=> 1 AND BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY 'cd74c37b-6ef2-4c38-ada2-a958ad2a384f' AND BINARY CONVERT(`estado_actual` USING utf8mb4) <=> BINARY 'ACTIVO'
    AND BINARY CONVERT(`estado_anterior` USING utf8mb4) <=> BINARY 'AUSENTE' AND `fecha_utc` IS NOT NULL AND BINARY CONVERT(`huella_solicitud` USING utf8mb4) <=> BINARY 'eaf32c830112ce5f49a64b45971646cb1f8f62b79823344dab1a8ed9933a8740'
    AND `id_actor` <=> @responsable_id AND `id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')
    AND BINARY CONVERT(`motivo` USING utf8mb4) <=> BINARY 'Preparacion QA perfil' AND BINARY CONVERT(`operacion` USING utf8mb4) <=> BINARY 'asignar' AND BINARY CONVERT(`perfil_codigo` USING utf8mb4) <=> BINARY 'QA_AUTONOMO'
    AND BINARY CONVERT(`permiso_codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER' AND BINARY CONVERT(`request_id` USING utf8mb4) <=> BINARY '34035f8a665749549550562bcbc6dceb' AND `usuarios_afectados` <=> 0))=1 AND ((SELECT COUNT(*) FROM adm_perfil_permiso WHERE (`activo` <=> 1 AND `asignado_en` IS NOT NULL AND `asignado_por` <=> @responsable_id
    AND `id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1))),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0016')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='clave_idempotencia' AND MAX(SUB_PART) IS NULL),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0017')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND COLUMN_NAME='id_perfil' AND REFERENCED_TABLE_NAME='adm_perfil' AND REFERENCED_COLUMN_NAME='id_perfil')=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0018')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND COLUMN_NAME='id_permiso' AND REFERENCED_TABLE_NAME='adm_permiso' AND REFERENCED_COLUMN_NAME='id_permiso')=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0019')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND COLUMN_NAME='id_actor' AND REFERENCED_TABLE_NAME='remit_dest_interno' AND REFERENCED_COLUMN_NAME='id_Remit_Dest_Int')=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0020')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF((@usuario_destinatario_id IS NULL),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0021')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF((@responsable_id REGEXP '^[1-9][0-9]*$' AND @responsable_id BETWEEN 1 AND 4294967295),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0022')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@responsable_id AND Estado_Usuario=1)=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0023')) IS NOT NULL,1,0));
SET @asistente_aplicar := IF(@asistente_comprobadas=23 AND @asistente_fallos=_binary'',1,0);
SELECT @asistente_aplicar AS precondiciones_ok;
SELECT @asistente_fallos AS comprobaciones_fallidas,@asistente_comprobadas AS comprobaciones_realizadas,23 AS comprobaciones_esperadas FROM DUAL WHERE @asistente_aplicar=0;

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
  AND NOT EXISTS (SELECT 1 FROM adm_perfil_permiso WHERE (`id_perfil` <=> (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')));

INSERT INTO adm_rbac_evento (
  `estado_anterior`, `usuarios_afectados`, `operacion`, `cambio_aplicado`,
  `id_actor`, `fecha_utc`, `request_id`, `estado_actual`,
  `id_permiso`, `huella_solicitud`, `permiso_codigo`, `clave_idempotencia`,
  `perfil_codigo`, `motivo`, `id_perfil`
) SELECT
  'AUSENTE', 0, 'asignar', 1,
  @responsable_id, UTC_TIMESTAMP(), '34035f8a665749549550562bcbc6dceb', 'ACTIVO',
  (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER'), 'eaf32c830112ce5f49a64b45971646cb1f8f62b79823344dab1a8ed9933a8740', 'ADM_MENU_VER', 'cd74c37b-6ef2-4c38-ada2-a958ad2a384f',
  'QA_AUTONOMO', 'Preparacion QA perfil', (SELECT id_perfil FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO')
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_rbac_evento WHERE (BINARY CONVERT(`clave_idempotencia` USING utf8mb4) <=> BINARY 'cd74c37b-6ef2-4c38-ada2-a958ad2a384f'));

SET @asistente_fallos := NULL;
SET @asistente_comprobadas := NULL;
SET @asistente_aplicar := 0;
ROLLBACK;