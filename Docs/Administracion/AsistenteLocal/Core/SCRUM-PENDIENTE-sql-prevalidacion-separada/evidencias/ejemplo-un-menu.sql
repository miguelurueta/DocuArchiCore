-- Paso 1: ejecutar en una conexion DBA dedicada y mantenerla para 02-ensayo.sql.
-- Este archivo valida y deja la transaccion abierta; no crea menus.
-- Si precondiciones_ok=0 o hay error, detenerse y ejecutar ROLLBACK.
-- Plan: 01da67f99cf34efcb9cf50fc2dfc4925 / revision 1
START TRANSACTION;
SET @asistente_aplicar := 0;
SET @asistente_plan_validado := NULL;
SET @asistente_aplicar := IF(1=1 AND (BINARY DATABASE() <=> BINARY 'fixture')
 AND (BINARY VERSION() <=> BINARY '5.7.44')
 AND ((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN ('adm_menu_permiso','adm_permiso','ra_menu_principal','remit_dest_interno'))=4)
 AND ((SELECT COUNT(*) FROM information_schema.COLUMNS c JOIN (SELECT 'id_menu_principal' AS n,'int(10) unsigned' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'id_permiso' AS n,'int(10) unsigned' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'activo' AS n,'tinyint(1)' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'creado_en' AS n,'datetime' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'creado_por' AS n,'int(10) unsigned' AS t,'YES' AS r,NULL AS l,NULL AS s,'' AS x) e ON BINARY c.COLUMN_NAME=BINARY e.n AND BINARY c.COLUMN_TYPE=BINARY e.t AND c.IS_NULLABLE=e.r AND c.CHARACTER_MAXIMUM_LENGTH<=>e.l AND c.CHARACTER_SET_NAME<=>e.s AND BINARY c.EXTRA<=>BINARY e.x WHERE c.TABLE_SCHEMA=DATABASE() AND c.TABLE_NAME='adm_menu_permiso')=5)
 AND ((SELECT COUNT(*) FROM information_schema.COLUMNS c JOIN (SELECT 'id_permiso' AS n,'int(10) unsigned' AS t,'NO' AS r,NULL AS l,NULL AS s,'auto_increment' AS x
 UNION ALL SELECT 'codigo' AS n,'varchar(120)' AS t,'NO' AS r,120 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'nombre' AS n,'varchar(160)' AS t,'NO' AS r,160 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'descripcion' AS n,'varchar(250)' AS t,'YES' AS r,250 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'modulo' AS n,'varchar(80)' AS t,'NO' AS r,80 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'activo' AS n,'tinyint(1)' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'creado_en' AS n,'datetime' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'creado_por' AS n,'int(10) unsigned' AS t,'YES' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'actualizado_en' AS n,'datetime' AS t,'YES' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'actualizado_por' AS n,'int(10) unsigned' AS t,'YES' AS r,NULL AS l,NULL AS s,'' AS x) e ON BINARY c.COLUMN_NAME=BINARY e.n AND BINARY c.COLUMN_TYPE=BINARY e.t AND c.IS_NULLABLE=e.r AND c.CHARACTER_MAXIMUM_LENGTH<=>e.l AND c.CHARACTER_SET_NAME<=>e.s AND BINARY c.EXTRA<=>BINARY e.x WHERE c.TABLE_SCHEMA=DATABASE() AND c.TABLE_NAME='adm_permiso')=10)
 AND ((SELECT COUNT(*) FROM information_schema.COLUMNS c JOIN (SELECT 'IdMenuPrincipal' AS n,'int(10) unsigned' AS t,'NO' AS r,NULL AS l,NULL AS s,'auto_increment' AS x
 UNION ALL SELECT 'NombreModulo' AS n,'varchar(70)' AS t,'NO' AS r,70 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'ValueNode' AS n,'varchar(70)' AS t,'NO' AS r,70 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'ToltipNode' AS n,'text' AS t,'NO' AS r,65535 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'UrlNode' AS n,'varchar(300)' AS t,'NO' AS r,300 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'PageName' AS n,'varchar(60)' AS t,'NO' AS r,60 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'VisibleNode' AS n,'int(10)' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'NodoPlantillaRadicado' AS n,'varchar(60)' AS t,'NO' AS r,60 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'TipoPlantilla' AS n,'varchar(20)' AS t,'NO' AS r,20 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'IdPlantilla' AS n,'int(10)' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'UrlExterna' AS n,'text' AS t,'NO' AS r,65535 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'UrlContent' AS n,'text' AS t,'NO' AS r,65535 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'ValueContent' AS n,'varchar(40)' AS t,'NO' AS r,40 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'ValueCard' AS n,'varchar(60)' AS t,'NO' AS r,60 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'ValueCardConten' AS n,'varchar(120)' AS t,'NO' AS r,120 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'TIpoModulo' AS n,'varchar(20)' AS t,'NO' AS r,20 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'AcesoDirecto' AS n,'int(10)' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'IdPadre' AS n,'int(11)' AS t,'YES' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'Orden' AS n,'int(10)' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'Icono' AS n,'varchar(120)' AS t,'NO' AS r,120 AS l,'latin1' AS s,'' AS x) e ON BINARY c.COLUMN_NAME=BINARY e.n AND BINARY c.COLUMN_TYPE=BINARY e.t AND c.IS_NULLABLE=e.r AND c.CHARACTER_MAXIMUM_LENGTH<=>e.l AND c.CHARACTER_SET_NAME<=>e.s AND BINARY c.EXTRA<=>BINARY e.x WHERE c.TABLE_SCHEMA=DATABASE() AND c.TABLE_NAME='ra_menu_principal')=20)
 AND ((SELECT COUNT(*) FROM information_schema.COLUMNS c JOIN (SELECT 'id_Remit_Dest_Int' AS n,'int(10) unsigned' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x
 UNION ALL SELECT 'Login_Usuario' AS n,'varchar(120)' AS t,'NO' AS r,120 AS l,'latin1' AS s,'' AS x
 UNION ALL SELECT 'Estado_Usuario' AS n,'int(11)' AS t,'NO' AS r,NULL AS l,NULL AS s,'' AS x) e ON BINARY c.COLUMN_NAME=BINARY e.n AND BINARY c.COLUMN_TYPE=BINARY e.t AND c.IS_NULLABLE=e.r AND c.CHARACTER_MAXIMUM_LENGTH<=>e.l AND c.CHARACTER_SET_NAME<=>e.s AND BINARY c.EXTRA<=>BINARY e.x WHERE c.TABLE_SCHEMA=DATABASE() AND c.TABLE_NAME='remit_dest_interno')=3)
 AND ((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND COLUMN_NAME='IdMenuPrincipal' AND EXTRA LIKE '%auto_increment%')=1)
 AND EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='ValueNode')
 AND EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo')
 AND ((SELECT COUNT(*) FROM ra_menu_principal WHERE (`AcesoDirecto` <=> 0 AND BINARY CONVERT(`Icono` USING utf8mb4) <=> BINARY 'fa-solid fa-shield-halved' AND `IdMenuPrincipal` <=> 900000 AND `IdPadre` <=> 0 AND `IdPlantilla` <=> 0 AND BINARY CONVERT(`NodoPlantillaRadicado` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`NombreModulo` USING utf8mb4) <=> BINARY 'Administrador' AND `Orden` <=> 90 AND BINARY CONVERT(`PageName` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`TIpoModulo` USING utf8mb4) <=> BINARY 'ADM' AND BINARY CONVERT(`TipoPlantilla` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ToltipNode` USING utf8mb4) <=> BINARY 'Administracion del sistema' AND BINARY CONVERT(`UrlContent` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`UrlExterna` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`UrlNode` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueCard` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueCardConten` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueContent` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-PR-00' AND `VisibleNode` <=> 1))=1)
 AND ((SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'))=0 OR ((SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01'))=1 AND (SELECT COUNT(*) FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01') AND (`AcesoDirecto` <=> 1 AND BINARY CONVERT(`Icono` USING utf8mb4) <=> BINARY 'fa-solid fa-file-lines' AND `IdPadre` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-PR-00') AND `IdPlantilla` <=> 0 AND BINARY CONVERT(`NodoPlantillaRadicado` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`NombreModulo` USING utf8mb4) <=> BINARY 'Registro d''OBrien' AND `Orden` <=> 10 AND BINARY CONVERT(`PageName` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`TIpoModulo` USING utf8mb4) <=> BINARY 'ADM' AND BINARY CONVERT(`TipoPlantilla` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ToltipNode` USING utf8mb4) <=> BINARY 'Registro aislado' AND BINARY CONVERT(`UrlContent` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`UrlExterna` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`UrlNode` USING utf8mb4) <=> BINARY '/dashboard/administrador/acotado' AND BINARY CONVERT(`ValueCard` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueCardConten` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueContent` USING utf8mb4) <=> BINARY '' AND BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-ACOTADO-01' AND `VisibleNode` <=> 1))=1))
 AND ((SELECT COUNT(*) FROM adm_permiso WHERE (`activo` <=> 1 AND `actualizado_en` IS NULL AND `actualizado_por` IS NULL AND BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'ADM_MENU_VER' AND BINARY CONVERT(`creado_en` USING utf8mb4) <=> BINARY '2026-12-02 13:08:54' AND `creado_por` IS NULL AND BINARY CONVERT(`descripcion` USING utf8mb4) <=> BINARY 'Permite visualizar el modulo Administrador' AND `id_permiso` <=> 1 AND BINARY CONVERT(`modulo` USING utf8mb4) <=> BINARY 'ADMINISTRADOR' AND BINARY CONVERT(`nombre` USING utf8mb4) <=> BINARY 'Ver modulo administrador'))=1)
 AND ((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`activo` <=> 1 AND BINARY CONVERT(`creado_en` USING utf8mb4) <=> BINARY '2026-12-02 13:08:55' AND `creado_por` IS NULL AND `id_menu_principal` <=> 900000 AND `id_permiso` <=> 1))=1)
 AND ((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=0 OR ((SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1 AND (SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')) AND (`activo` <=> 1 AND `creado_en` IS NOT NULL AND `creado_por` <=> 200 AND `id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')))=1))
 AND ((SELECT COUNT(*) FROM remit_dest_interno WHERE (`Estado_Usuario` <=> 1 AND `id_Remit_Dest_Int` <=> 200 AND BINARY CONVERT(`Login_Usuario` USING utf8mb4) <=> BINARY 'QA.OPERADOR'))=1)
 AND ((SELECT COUNT(*) FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01'))=0+(SELECT COUNT(*) FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER'))))
 AND ((SELECT COUNT(*) FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-PR-00'))=1+0)
 AND ((SELECT COUNT(*) FROM ra_menu_principal WHERE BINARY UrlNode=BINARY '/dashboard/administrador/acotado' AND NOT (BINARY ValueNode=BINARY 'ADM-ACOTADO-01'))=0),1,0);
SET @asistente_plan_validado := IF(@asistente_aplicar=1,'01da67f99cf34efcb9cf50fc2dfc4925:1:d2b6d8000b1d0cecafb4f7a937c21b4655ceb01161ba4685e13d9c818a00d446',NULL);
SELECT @asistente_aplicar AS precondiciones_ok;
-- Con resultado 1, ejecutar 02-ensayo.sql de este paquete EN ESTA MISMA CONEXION.
-- Paso 2: ejecutar DESPUES de 00-prevalidacion.sql, en la MISMA CONEXION.
-- Creacion solicitada y relaciones necesarias. MySQL genera los IDs nuevos.
-- Ensayo: ROLLBACK. Para aplicar, revisar copia con COMMIT final y ejecutar ambos archivos completos.
-- Plan: 01da67f99cf34efcb9cf50fc2dfc4925 / revision 1
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND (BINARY @asistente_plan_validado <=> BINARY '01da67f99cf34efcb9cf50fc2dfc4925:1:d2b6d8000b1d0cecafb4f7a937c21b4655ceb01161ba4685e13d9c818a00d446'),1,0);
SELECT @asistente_aplicar AS precondiciones_ok;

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
  200
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-ACOTADO-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER')));

SET @asistente_plan_validado := NULL;
SET @asistente_aplicar := 0;
ROLLBACK;