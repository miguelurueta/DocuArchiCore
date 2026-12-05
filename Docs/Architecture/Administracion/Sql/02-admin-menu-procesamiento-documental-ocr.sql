-- PASO 2: ejecutar DESPUES de 00-admin-menu-procesamiento-documental-ocr-prevalidacion.sql.
-- MISMA CONEXION, pareja de archivos actual, detenerse al primer error.
-- Solo dos nodos OCR, un permiso y dos vinculos; sin perfiles, usuarios ni reordenacion.
-- MySQL genera los IDs nuevos. Padres y relaciones se resuelven por codigos unicos.
-- Ensayo: ROLLBACK. Para aplicar, revisar copia con COMMIT final y repetir AMBOS pasos completos.
-- Tras COMMIT, consultar 04-admin-menu-procesamiento-documental-ocr-verificacion.sql.

SET @menu_precondiciones_ok := IF(@menu_precondiciones_ok=1 AND
    (BINARY @menu_plan_validado <=> BINARY CONCAT('admin-menu-ocr:v2|',DATABASE(),'|',@menu_id_operador_gestion)),1,0);
SELECT @menu_precondiciones_ok AS precondiciones_ok;

INSERT INTO adm_permiso (
    `nombre`, `descripcion`, `codigo`, `activo`, `modulo`, `creado_en`, `creado_por`
)
SELECT 'Ver menu OCR de almacenamiento', 'Visibilidad del menu OCR; no sustituye autorizacion de las APIs storage', 'ADM_OCR_ALMACENAMIENTO_CONSULTA', 1, 'PROCESAMIENTO_DOCUMENTAL', NOW(), @menu_id_operador_gestion
FROM DUAL WHERE @menu_precondiciones_ok=1
  AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA');

INSERT INTO ra_menu_principal (
    `NombreModulo`, `ValueNode`, `ToltipNode`, `UrlNode`, `PageName`, `VisibleNode`, `NodoPlantillaRadicado`, `TipoPlantilla`, `IdPlantilla`, `UrlExterna`, `UrlContent`, `ValueContent`, `ValueCard`, `ValueCardConten`, `TIpoModulo`, `AcesoDirecto`, `IdPadre`, `Orden`, `Icono`
)
SELECT 'Procesamiento documental', 'ADM-PDOC-01', 'Administracion del procesamiento documental', '', '', 1, '', '', 0, '', '', '', '', '', 'ADM', 0, (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PR-00'), 10, 'fa-solid fa-gears'
FROM DUAL WHERE @menu_precondiciones_ok=1
  AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-01');

INSERT INTO ra_menu_principal (
    `NombreModulo`, `ValueNode`, `ToltipNode`, `UrlNode`, `PageName`, `VisibleNode`, `NodoPlantillaRadicado`, `TipoPlantilla`, `IdPlantilla`, `UrlExterna`, `UrlContent`, `ValueContent`, `ValueCard`, `ValueCardConten`, `TIpoModulo`, `AcesoDirecto`, `IdPadre`, `Orden`, `Icono`
)
SELECT 'OCR de almacenamiento', 'ADM-PDOC-OCR-01', 'Politicas, documentos y operaciones OCR de almacenamiento', '/dashboard/administrador/procesamiento-documental/ocr-almacenamiento', '', 1, '', '', 0, '', '', '', 'ADM-PDOC-OCR-01_card_boton', '', 'ADM', 1, (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-01'), 10, 'fa-solid fa-file-lines'
FROM DUAL WHERE @menu_precondiciones_ok=1
  AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-OCR-01');

INSERT INTO adm_menu_permiso (
    `id_menu_principal`, `id_permiso`, `activo`, `creado_en`, `creado_por`
)
SELECT (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-01'), (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA'), 1, NOW(), @menu_id_operador_gestion
FROM DUAL WHERE @menu_precondiciones_ok=1
  AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-01') AND id_permiso=(SELECT id_permiso FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA'));

INSERT INTO adm_menu_permiso (
    `id_menu_principal`, `id_permiso`, `activo`, `creado_en`, `creado_por`
)
SELECT (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-OCR-01'), (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA'), 1, NOW(), @menu_id_operador_gestion
FROM DUAL WHERE @menu_precondiciones_ok=1
  AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso WHERE id_menu_principal=(SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode=BINARY 'ADM-PDOC-OCR-01') AND id_permiso=(SELECT id_permiso FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA'));

SET @menu_plan_validado := NULL;
SET @menu_precondiciones_ok := 0;
ROLLBACK;
