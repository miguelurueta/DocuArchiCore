-- Paso 2: ejecutar DESPUES de 00-prevalidacion.sql, en la MISMA CONEXION.
-- Creacion solicitada y relaciones necesarias. MySQL genera los IDs nuevos.
-- Ensayo: ROLLBACK. Para aplicar, revisar copia con COMMIT final y ejecutar ambos archivos completos.
-- Plan: 895a6dbea7474f6b8bf4311812298266 / revision 1
SET @asistente_aplicar := IF(@asistente_aplicar=1 AND (BINARY @asistente_plan_validado <=> BINARY '895a6dbea7474f6b8bf4311812298266:1:5d6845c2736c67dfc739bce2c0562eecba01692afe02db6a8214634b38ea1560'),1,0);
SELECT @asistente_aplicar AS precondiciones_ok;

INSERT INTO adm_permiso (
  `nombre`, `descripcion`, `codigo`, `activo`,
  `modulo`, `creado_en`, `creado_por`
) SELECT
  'Ver menu OCR de almacenamiento', 'Visibilidad del menu OCR; no sustituye autorizacion de las APIs storage', 'ADM_SEPARADO_MENU_CONSULTA', 1,
  'PROCESAMIENTO_DOCUMENTAL', NOW(), 200
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE (BINARY CONVERT(`codigo` USING utf8mb4) <=> BINARY 'ADM_SEPARADO_MENU_CONSULTA'));

INSERT INTO ra_menu_principal (
  `NombreModulo`, `ValueNode`, `ToltipNode`, `UrlNode`,
  `PageName`, `VisibleNode`, `NodoPlantillaRadicado`, `TipoPlantilla`,
  `IdPlantilla`, `UrlExterna`, `UrlContent`, `ValueContent`,
  `ValueCard`, `ValueCardConten`, `TIpoModulo`, `AcesoDirecto`,
  `IdPadre`, `Orden`, `Icono`
) SELECT
  'Procesamiento documental', 'ADM-SEP-PDOC-01', 'Administracion del procesamiento documental', '',
  '', 1, '', '',
  0, '', '', '',
  '', '', 'ADM', 0,
  (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-PR-00'), 10, 'fa-solid fa-gears'
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-SEP-PDOC-01'));

INSERT INTO ra_menu_principal (
  `NombreModulo`, `ValueNode`, `ToltipNode`, `UrlNode`,
  `PageName`, `VisibleNode`, `NodoPlantillaRadicado`, `TipoPlantilla`,
  `IdPlantilla`, `UrlExterna`, `UrlContent`, `ValueContent`,
  `ValueCard`, `ValueCardConten`, `TIpoModulo`, `AcesoDirecto`,
  `IdPadre`, `Orden`, `Icono`
) SELECT
  'OCR de almacenamiento', 'ADM-SEP-OCR-01', 'Politicas, documentos y operaciones OCR de almacenamiento', '/dashboard/administrador/sql-separado',
  '', 1, '', '',
  0, '', '', '',
  'ADM-SEP-OCR-01_card_boton', '', 'ADM', 1,
  (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-SEP-PDOC-01'), 10, 'fa-solid fa-file-lines'
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE (BINARY CONVERT(`ValueNode` USING utf8mb4) <=> BINARY 'ADM-SEP-OCR-01'));

INSERT INTO adm_menu_permiso (
  `id_menu_principal`, `id_permiso`, `activo`, `creado_en`,
  `creado_por`
) SELECT
  (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-SEP-OCR-01'), (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_SEPARADO_MENU_CONSULTA'), 1, NOW(),
  200
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-SEP-OCR-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_SEPARADO_MENU_CONSULTA')));

INSERT INTO adm_menu_permiso (
  `id_menu_principal`, `id_permiso`, `activo`, `creado_en`,
  `creado_por`
) SELECT
  (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-SEP-PDOC-01'), (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_SEPARADO_MENU_CONSULTA'), 1, NOW(),
  200
FROM DUAL WHERE @asistente_aplicar=1
  AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso WHERE (`id_menu_principal` <=> (SELECT IdMenuPrincipal FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY 'ADM-SEP-PDOC-01') AND `id_permiso` <=> (SELECT id_permiso FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_SEPARADO_MENU_CONSULTA')));

SET @asistente_plan_validado := NULL;
SET @asistente_aplicar := 0;
ROLLBACK;