-- ARCHIVO AUTONOMO: configurar y ejecutar completo, sin ejecutar 00 previamente.
-- ENSAYO: termina en ROLLBACK y revierte los cambios. No los guarda.
-- Usar una conexion dedicada sin transacciones pendientes y un cliente con parada al primer error.
-- Este archivo inicia su transaccion y vuelve a comprobar personas, esquema y estado del plan.
-- Si hay error, detenerse y ejecutar ROLLBACK; no continuar hasta COMMIT.
-- Solo es editable el bloque de configuracion; no mezclar fragmentos de otros archivos.
-- Plan: 74896016439f4b74b02f1d3aa8169007 / revision 1
-- CONFIGURACION EDITABLE: ajustar estos dos SET antes de ejecutar ESTE archivo completo.
-- Responsable: autor de nuevas auditorias; no es el usuario de conexion MySQL.
-- Destinatario: solo para una asignacion ya solicitada; en otro caso conservar NULL.
SET @responsable_id := 200;
SET @usuario_destinatario_id := NULL;
START TRANSACTION;
SET @asistente_aplicar := 0;
SET @asistente_comprobadas := 0;
SET @asistente_fallos := _binary'';
SET @asistente_comprobadas := @asistente_comprobadas + IF((BINARY DATABASE() <=> BINARY 'fixture'),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0001')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF((BINARY VERSION() <=> BINARY '5.7.44'),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0002')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN ('adm_menu_permiso','adm_permiso','ra_menu_principal','remit_dest_interno'))=4),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0003')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COALESCE(SUM(BINARY CONCAT_WS(_binary':',IFNULL(BINARY HEX(CONVERT(COLUMN_TYPE USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(IS_NULLABLE USING utf8mb4)), _binary'~'),IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~'),IFNULL(BINARY HEX(CONVERT(CHARACTER_SET_NAME USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(EXTRA USING utf8mb4)), _binary'~')) <=> BINARY CASE BINARY COLUMN_NAME
    WHEN BINARY 'id_menu_principal' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'id_permiso' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'activo' THEN '74696E79696E74283129:4E4F:~:~:'
    WHEN BINARY 'creado_en' THEN '6461746574696D65:4E4F:~:~:'
    WHEN BINARY 'creado_por' THEN '696E742831302920756E7369676E6564:594553:~:~:'
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'adm_menu_permiso')=5),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0004')) IS NOT NULL,1,0));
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
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'adm_permiso')=10),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0005')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COALESCE(SUM(BINARY CONCAT_WS(_binary':',IFNULL(BINARY HEX(CONVERT(COLUMN_TYPE USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(IS_NULLABLE USING utf8mb4)), _binary'~'),IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~'),IFNULL(BINARY HEX(CONVERT(CHARACTER_SET_NAME USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(EXTRA USING utf8mb4)), _binary'~')) <=> BINARY CASE BINARY COLUMN_NAME
    WHEN BINARY 'IdMenuPrincipal' THEN '696E742831302920756E7369676E6564:4E4F:~:~:6175746F5F696E6372656D656E74'
    WHEN BINARY 'NombreModulo' THEN '7661726368617228373029:4E4F:70:6C6174696E31:'
    WHEN BINARY 'ValueNode' THEN '7661726368617228373029:4E4F:70:6C6174696E31:'
    WHEN BINARY 'ToltipNode' THEN '74657874:4E4F:65535:6C6174696E31:'
    WHEN BINARY 'UrlNode' THEN '766172636861722833303029:4E4F:300:6C6174696E31:'
    WHEN BINARY 'PageName' THEN '7661726368617228363029:4E4F:60:6C6174696E31:'
    WHEN BINARY 'VisibleNode' THEN '696E7428313029:4E4F:~:~:'
    WHEN BINARY 'NodoPlantillaRadicado' THEN '7661726368617228363029:4E4F:60:6C6174696E31:'
    WHEN BINARY 'TipoPlantilla' THEN '7661726368617228323029:4E4F:20:6C6174696E31:'
    WHEN BINARY 'IdPlantilla' THEN '696E7428313029:4E4F:~:~:'
    WHEN BINARY 'UrlExterna' THEN '74657874:4E4F:65535:6C6174696E31:'
    WHEN BINARY 'UrlContent' THEN '74657874:4E4F:65535:6C6174696E31:'
    WHEN BINARY 'ValueContent' THEN '7661726368617228343029:4E4F:40:6C6174696E31:'
    WHEN BINARY 'ValueCard' THEN '7661726368617228363029:4E4F:60:6C6174696E31:'
    WHEN BINARY 'ValueCardConten' THEN '766172636861722831323029:4E4F:120:6C6174696E31:'
    WHEN BINARY 'TIpoModulo' THEN '7661726368617228323029:4E4F:20:6C6174696E31:'
    WHEN BINARY 'AcesoDirecto' THEN '696E7428313029:4E4F:~:~:'
    WHEN BINARY 'IdPadre' THEN '696E7428313129:594553:~:~:'
    WHEN BINARY 'Orden' THEN '696E7428313029:4E4F:~:~:'
    WHEN BINARY 'Icono' THEN '766172636861722831323029:4E4F:120:6C6174696E31:'
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'ra_menu_principal')=20),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0006')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COALESCE(SUM(BINARY CONCAT_WS(_binary':',IFNULL(BINARY HEX(CONVERT(COLUMN_TYPE USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(IS_NULLABLE USING utf8mb4)), _binary'~'),IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~'),IFNULL(BINARY HEX(CONVERT(CHARACTER_SET_NAME USING utf8mb4)), _binary'~'),IFNULL(BINARY HEX(CONVERT(EXTRA USING utf8mb4)), _binary'~')) <=> BINARY CASE BINARY COLUMN_NAME
    WHEN BINARY 'id_Remit_Dest_Int' THEN '696E742831302920756E7369676E6564:4E4F:~:~:'
    WHEN BINARY 'Login_Usuario' THEN '766172636861722831323029:4E4F:120:6C6174696E31:'
    WHEN BINARY 'Estado_Usuario' THEN '696E7428313129:4E4F:~:~:'
    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY 'remit_dest_interno')=3),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0007')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND COLUMN_NAME='IdMenuPrincipal' AND EXTRA LIKE '%auto_increment%')=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0008')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='ValueNode'),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0009')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo'),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0010')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM ra_menu_principal WHERE (`AcesoDirecto` <=> 0 AND BINARY CONVERT(`Icono` USING utf8mb4) <=> BINARY 'fa-solid fa-shield-halved' AND `IdMenuPrincipal` <=> 900000
    AND `IdPadre` <=> 0 AND `IdPlantilla` <=> 0 AND BINARY CONVERT(`NodoPlantillaRadicado` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`NombreModulo` USING utf8mb4) <=> BINARY 'Administrador' AND `Orden` <=> 90 AND BINARY CONVERT(`PageName` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`TIpoModulo` USING utf8mb4) <=> BINARY 'ADM' AND BINARY CONVERT(`TipoPlantilla` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ToltipNode` USING utf8mb4) <=> BINARY 'Administracion del sistema'
    AND BINARY CONVERT(`UrlContent` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`UrlExterna` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`UrlNode` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueCard` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueCardConten` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueContent` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-PR-00' AND `VisibleNode` <=> 1))=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0011')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'))=0 OR ((SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'))=1 AND (SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01') AND (`AcesoDirecto` <=> 1 AND BINARY CONVERT(`Icono` USING utf8mb4) <=> BINARY 'fa-solid fa-file-lines' AND `IdPadre` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-PR-00')
    AND `IdPlantilla` <=> 0 AND BINARY CONVERT(`NodoPlantillaRadicado` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`NombreModulo` USING utf8mb4) <=> BINARY 'Registro d''OBrien'
    AND `Orden` <=> 10 AND BINARY CONVERT(`PageName` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`TIpoModulo` USING utf8mb4) <=> BINARY 'ADM'
    AND BINARY CONVERT(`TipoPlantilla` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ToltipNode` USING utf8mb4) <=> BINARY 'Registro aislado' AND BINARY CONVERT(`UrlContent` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`UrlExterna` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`UrlNode` USING utf8mb4) <=> BINARY '/dashboard/administrador/acotado' AND BINARY CONVERT(`ValueCard` USING utf8mb4) <=> BINARY ''
    AND BINARY CONVERT(`ValueCardConten` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueContent` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'
    AND `VisibleNode` <=> 1))=1)),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0012')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_permiso WHERE (`activo` <=> 1 AND `actualizado_en` IS NULL AND `actualizado_por` IS NULL
    AND BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER' AND BINARY CONVERT(`creado_en` USING utf8mb4) <=> BINARY '2026-12-05 17:49:21' AND `creado_por` IS NULL
    AND BINARY CONVERT(`descripcion` USING utf8mb4) <=> BINARY 'Permite visualizar el modulo Administrador' AND `id_permiso` <=> 1 AND BINARY CONVERT(`modulo` USING utf8mb4) <=> BINARY 'ADMINISTRADOR'
    AND BINARY CONVERT(`nombre` USING utf8mb4) <=> BINARY 'Ver modulo administrador'))=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0013')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`activo` <=> 1 AND BINARY CONVERT(`creado_en` USING utf8mb4) <=> BINARY '2026-12-05 17:49:21' AND `creado_por` IS NULL
    AND `id_menu_principal` <=> 900000 AND `id_permiso` <=> 1))=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0014')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=0 OR ((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1 AND (SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')) AND (`activo` <=> 1 AND `creado_en` IS NOT NULL AND `creado_por` <=> @responsable_id
    AND `id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1)),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0015')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01'))=0+(SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0016')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-PR-00'))=1+0),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0017')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM ra_menu_principal WHERE BINARY UrlNode=BINARY '/dashboard/administrador/acotado' AND NOT (BINARY ValueNode=BINARY 'ADM-ACOTADO-01'))=0),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0018')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF((@usuario_destinatario_id IS NULL),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0019')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF((@responsable_id REGEXP '^[1-9][0-9]*$' AND @responsable_id BETWEEN 1 AND 4294967295),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0020')) IS NOT NULL,1,0));
SET @asistente_comprobadas := @asistente_comprobadas + IF(((SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@responsable_id AND Estado_Usuario=1)=1),1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'C0021')) IS NOT NULL,1,0));
SET @asistente_aplicar := IF(@asistente_comprobadas=21 AND @asistente_fallos=_binary'',1,0);
SELECT @asistente_aplicar AS precondiciones_ok;
SELECT @asistente_fallos AS comprobaciones_fallidas,@asistente_comprobadas AS comprobaciones_realizadas,21 AS comprobaciones_esperadas FROM DUAL WHERE @asistente_aplicar=0;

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
  AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')));

SET @asistente_fallos := NULL;
SET @asistente_comprobadas := NULL;
SET @asistente_aplicar := 0;
ROLLBACK;