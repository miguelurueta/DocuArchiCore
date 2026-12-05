-- PASO 1 de 2: prevalidacion del menu OCR; no crea registros.
-- Fuente funcional: Tools/administracion-local/catalogo/administracion-ocr.json.
-- Ejecutar con 02-admin-menu-procesamiento-documental-ocr.sql EN LA MISMA CONEXION.
-- Conexion DBA dedicada, sin cambios administrativos concurrentes y parada al primer error.
-- No ejecutar sobre una transaccion previa. Si falla: ROLLBACK y detenerse.
-- MySQL 5.1+ (sintaxis objetivo); comprobar version/esquema real antes de aplicar.

SET @menu_bd_esperada := 'REEMPLAZAR_BASE';
SET @menu_id_operador_gestion := NULL; -- responsable del destino: remit_dest_interno.id_Remit_Dest_Int

START TRANSACTION;
SET @menu_precondiciones_ok := 0;
SET @menu_plan_validado := NULL;

-- Solo dependencias de la navegacion solicitada. No requiere perfiles,
-- Contexto Historico ni Homonimia. No reserva IDs y no reactiva concesiones.
-- Comparacion funcional de equivalentes: auditoria existente no se sobrescribe.
SET @menu_precondiciones_ok := IF(
    BINARY DATABASE()=BINARY @menu_bd_esperada
    AND @menu_bd_esperada <> 'REEMPLAZAR_BASE'
    AND @menu_id_operador_gestion > 0
    AND (SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@menu_id_operador_gestion)=1
    AND (SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN ('ra_menu_principal','remit_dest_interno','adm_permiso','adm_menu_permiso'))=4
    AND (SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND COLUMN_NAME='IdMenuPrincipal' AND DATA_TYPE='int' AND EXTRA LIKE '%auto_increment%')=1
    AND (SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' AND COLUMN_NAME='id_permiso' AND EXTRA LIKE '%auto_increment%')=1
    AND EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='IdMenuPrincipal' AND MAX(SUB_PART) IS NULL)
    AND EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='ValueNode' AND MAX(SUB_PART) IS NULL)
    AND EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo' AND MAX(SUB_PART) IS NULL)
    AND EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_menu_permiso' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=2 AND SUM(COLUMN_NAME='id_menu_principal')=1 AND SUM(COLUMN_NAME='id_permiso')=1 AND MAX(SUB_PART) IS NULL)
    AND (SELECT COUNT(*) FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PR-00' AND IdPadre=0 AND TIpoModulo='ADM' AND VisibleNode=1 AND UrlNode='' AND IdMenuPrincipal BETWEEN 1 AND 2147483647)=1
    AND (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_MENU_VER' AND activo=1)=1
    AND (SELECT COUNT(*) FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PR-00'))=1
    AND (SELECT COUNT(*) FROM adm_menu_permiso mp JOIN adm_permiso p ON p.id_permiso=mp.id_permiso WHERE mp.id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PR-00') AND BINARY p.codigo=BINARY 'ADM_MENU_VER' AND mp.activo=1 AND p.activo=1)=1
    AND (SELECT AUTO_INCREMENT FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal') BETWEEN 1 AND 2147483645
    AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_OCR_ALMACENAMIENTO_CONSULTA' AND NOT (BINARY codigo <=> BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA'))
    AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA' AND NOT (BINARY `codigo` <=> BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA' AND BINARY `nombre` <=> BINARY 'Ver menu OCR de almacenamiento' AND BINARY `descripcion` <=> BINARY 'Visibilidad del menu OCR; no sustituye autorizacion de las APIs storage' AND BINARY `modulo` <=> BINARY 'PROCESAMIENTO_DOCUMENTAL' AND `activo` <=> 1))
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE ValueNode='ADM-PDOC-01' AND NOT (BINARY ValueNode <=> BINARY 'ADM-PDOC-01'))
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-01' AND NOT (
        BINARY `NombreModulo` <=> BINARY 'Procesamiento documental'
        AND BINARY `ValueNode` <=> BINARY 'ADM-PDOC-01'
        AND BINARY `ToltipNode` <=> BINARY 'Administracion del procesamiento documental'
        AND BINARY `UrlNode` <=> BINARY ''
        AND BINARY `PageName` <=> BINARY ''
        AND `VisibleNode` <=> 1
        AND BINARY `NodoPlantillaRadicado` <=> BINARY ''
        AND BINARY `TipoPlantilla` <=> BINARY ''
        AND `IdPlantilla` <=> 0
        AND BINARY `UrlExterna` <=> BINARY ''
        AND BINARY `UrlContent` <=> BINARY ''
        AND BINARY `ValueContent` <=> BINARY ''
        AND BINARY `ValueCard` <=> BINARY ''
        AND BINARY `ValueCardConten` <=> BINARY ''
        AND BINARY `TIpoModulo` <=> BINARY 'ADM'
        AND `AcesoDirecto` <=> 0
        AND `IdPadre` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PR-00')
        AND `Orden` <=> 10
        AND BINARY `Icono` <=> BINARY 'fa-solid fa-gears'
        AND IdMenuPrincipal BETWEEN 1 AND 2147483647))
    AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso mp LEFT JOIN adm_permiso p ON p.id_permiso=mp.id_permiso WHERE mp.id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-01') AND NOT (mp.activo <=> 1 AND BINARY p.codigo <=> BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA' AND p.activo <=> 1))
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE ValueNode='ADM-PDOC-OCR-01' AND NOT (BINARY ValueNode <=> BINARY 'ADM-PDOC-OCR-01'))
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-OCR-01' AND NOT (
        BINARY `NombreModulo` <=> BINARY 'OCR de almacenamiento'
        AND BINARY `ValueNode` <=> BINARY 'ADM-PDOC-OCR-01'
        AND BINARY `ToltipNode` <=> BINARY 'Politicas, documentos y operaciones OCR de almacenamiento'
        AND BINARY `UrlNode` <=> BINARY '/dashboard/administrador/procesamiento-documental/ocr-almacenamiento'
        AND BINARY `PageName` <=> BINARY ''
        AND `VisibleNode` <=> 1
        AND BINARY `NodoPlantillaRadicado` <=> BINARY ''
        AND BINARY `TipoPlantilla` <=> BINARY ''
        AND `IdPlantilla` <=> 0
        AND BINARY `UrlExterna` <=> BINARY ''
        AND BINARY `UrlContent` <=> BINARY ''
        AND BINARY `ValueContent` <=> BINARY ''
        AND BINARY `ValueCard` <=> BINARY 'ADM-PDOC-OCR-01_card_boton'
        AND BINARY `ValueCardConten` <=> BINARY ''
        AND BINARY `TIpoModulo` <=> BINARY 'ADM'
        AND `AcesoDirecto` <=> 1
        AND `IdPadre` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-01')
        AND `Orden` <=> 10
        AND BINARY `Icono` <=> BINARY 'fa-solid fa-file-lines'
        AND IdMenuPrincipal BETWEEN 1 AND 2147483647
        AND (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-01') IS NOT NULL))
    AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso mp LEFT JOIN adm_permiso p ON p.id_permiso=mp.id_permiso WHERE mp.id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-OCR-01') AND NOT (mp.activo <=> 1 AND BINARY p.codigo <=> BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA' AND p.activo <=> 1))
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE UrlNode='/dashboard/administrador/procesamiento-documental/ocr-almacenamiento' AND NOT (BINARY ValueNode <=> BINARY 'ADM-PDOC-OCR-01')), 1, 0);

SET @menu_plan_validado := IF(@menu_precondiciones_ok=1,
    CONCAT('admin-menu-ocr:v2|',DATABASE(),'|',@menu_id_operador_gestion), NULL);
SELECT @menu_precondiciones_ok AS precondiciones_ok,
    CASE WHEN @menu_precondiciones_ok=1 THEN 'APTO: ejecutar 02 en esta misma conexion'
         ELSE 'BLOQUEADO: revisar destino, esquema, raiz y conflictos; ejecutar ROLLBACK'
    END AS diagnostico;
-- La transaccion queda abierta para 02. No continuar si precondiciones_ok<>1.
