-- Ampliacion del menu existente. MySQL 5.1+ / MariaDB; ejecucion manual.
-- No reemplaza 01-admin-rbac-menu-base.sql ni concede acceso a APIs OCR.
-- Leer el procedimiento en SCRUM-453/Implementacion/Menu-Administrativo/README.md.
-- Ejecutar en una sola conexion, con parada ante el primer error SQL.
-- Por defecto termina en ROLLBACK. Para persistir, revisar y sustituir SOLO
-- el ROLLBACK final por COMMIT. Ante cualquier error: ROLLBACK.

SET @menu_bd_esperada := 'REEMPLAZAR_BASE';
SET @menu_id_operador_gestion := NULL; -- responsable: remit_dest_interno.id_Remit_Dest_Int
-- IDs propuestos: el DBA debe confirmar que el rango esta libre/reservado.
-- Si los ValueNode ya existen, se conservan sus IDs reales.
SET @menu_nuevo_id_proceso := 900004;
SET @menu_nuevo_id_ocr := 900005;

SELECT DATABASE() AS base_actual, @menu_bd_esperada AS base_esperada;
SELECT TABLE_NAME, ENGINE
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME IN (
    'ra_menu_principal', 'remit_dest_interno', 'adm_perfil', 'adm_permiso',
    'adm_usuario_perfil', 'adm_perfil_permiso', 'adm_menu_permiso'
);

START TRANSACTION;

SELECT MIN(IdMenuPrincipal) INTO @menu_id_admin
FROM ra_menu_principal WHERE ValueNode = 'ADM-PR-00';
SELECT MIN(IdMenuPrincipal) INTO @menu_id_historico
FROM ra_menu_principal WHERE ValueNode = 'ADM-CTX-HIST-01';
SELECT MIN(IdMenuPrincipal) INTO @menu_id_terceros
FROM ra_menu_principal WHERE ValueNode = 'ADM-TER-01';
SELECT MIN(IdMenuPrincipal) INTO @menu_id_homonimia
FROM ra_menu_principal WHERE ValueNode = 'ADM-TER-HOM-01';
SELECT COALESCE(MIN(IdMenuPrincipal), @menu_nuevo_id_proceso) INTO @menu_id_proceso
FROM ra_menu_principal WHERE ValueNode = 'ADM-PDOC-01';
SELECT COALESCE(MIN(IdMenuPrincipal), @menu_nuevo_id_ocr) INTO @menu_id_ocr
FROM ra_menu_principal WHERE ValueNode = 'ADM-PDOC-OCR-01';

-- Precondiciones: base correcta, tablas transaccionales, base administrativa
-- completa, IDs sin colisiones y sin reactivar concesiones revocadas.
-- Si falla alguna, TODAS las escrituras de este archivo son omitidas.
SET @menu_precondiciones_ok := IF(
    DATABASE() = @menu_bd_esperada
    AND @menu_bd_esperada <> 'REEMPLAZAR_BASE'
    AND @menu_id_operador_gestion > 0
    AND (SELECT COUNT(*) FROM remit_dest_interno
         WHERE id_Remit_Dest_Int = @menu_id_operador_gestion) = 1
    AND (SELECT COUNT(*) FROM information_schema.TABLES
         WHERE TABLE_SCHEMA = DATABASE() AND ENGINE = 'InnoDB'
         AND TABLE_NAME IN ('ra_menu_principal', 'remit_dest_interno',
             'adm_perfil', 'adm_permiso', 'adm_usuario_perfil',
             'adm_perfil_permiso', 'adm_menu_permiso')) = 7
    AND (SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode = 'ADM-PR-00') = 1
    AND (SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode = 'ADM-CTX-HIST-01') = 1
    AND (SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode = 'ADM-TER-01') = 1
    AND (SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode = 'ADM-TER-HOM-01') = 1
    AND (SELECT COUNT(*) FROM ra_menu_principal
         WHERE (IdMenuPrincipal = @menu_id_admin AND IdPadre = 0)
            OR (IdMenuPrincipal = @menu_id_historico AND IdPadre = @menu_id_admin)
            OR (IdMenuPrincipal = @menu_id_terceros AND IdPadre = @menu_id_admin)
            OR (IdMenuPrincipal = @menu_id_homonimia AND IdPadre = @menu_id_terceros)) = 4
    AND (SELECT COUNT(*) FROM ra_menu_principal
         WHERE IdMenuPrincipal IN (@menu_id_admin, @menu_id_historico,
             @menu_id_terceros, @menu_id_homonimia)
         AND TIpoModulo = 'ADM' AND VisibleNode = 1) = 4
    AND (SELECT COUNT(*) FROM adm_permiso
         WHERE codigo IN ('ADM_MENU_VER', 'ADM_CTX_HIST_CONSULTA',
             'ADM_TERCEROS_HOMONIMIA_CONSULTA') AND activo = 1) = 3
    AND (SELECT COUNT(*) FROM adm_menu_permiso mp
         JOIN adm_permiso p ON p.id_permiso = mp.id_permiso AND p.activo = 1
         WHERE mp.activo = 1 AND (
             (mp.id_menu_principal = @menu_id_admin AND p.codigo = 'ADM_MENU_VER')
             OR (mp.id_menu_principal = @menu_id_historico AND p.codigo = 'ADM_CTX_HIST_CONSULTA')
             OR (mp.id_menu_principal IN (@menu_id_terceros, @menu_id_homonimia)
                 AND p.codigo = 'ADM_TERCEROS_HOMONIMIA_CONSULTA'))) = 4
    AND @menu_id_proceso BETWEEN 1 AND 2147483647
    AND @menu_id_ocr BETWEEN 1 AND 2147483647
    AND @menu_id_proceso <> @menu_id_ocr
    AND (SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode = 'ADM-PDOC-01') <= 1
    AND (SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode = 'ADM-PDOC-OCR-01') <= 1
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal
         WHERE IdMenuPrincipal = @menu_id_proceso AND ValueNode <> 'ADM-PDOC-01')
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal
         WHERE IdMenuPrincipal = @menu_id_ocr AND ValueNode <> 'ADM-PDOC-OCR-01')
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE ValueNode = 'ADM-PDOC-01'
         AND (TIpoModulo <> 'ADM' OR IdPadre IS NULL OR IdPadre <> @menu_id_admin
             OR UrlNode <> '' OR VisibleNode <> 1))
    AND NOT EXISTS (SELECT 1 FROM ra_menu_principal WHERE ValueNode = 'ADM-PDOC-OCR-01'
         AND (TIpoModulo <> 'ADM' OR IdPadre IS NULL OR IdPadre <> @menu_id_proceso
             OR UrlNode <> '/dashboard/administrador/procesamiento-documental/ocr-almacenamiento'
             OR VisibleNode <> 1))
    AND NOT EXISTS (SELECT 1 FROM adm_permiso
         WHERE codigo = 'ADM_OCR_ALMACENAMIENTO_CONSULTA' AND activo <> 1)
    AND NOT EXISTS (SELECT 1 FROM adm_perfil
         WHERE codigo = 'ADMIN_MENU_CONSULTA' AND activo <> 1)
    AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso mp
         JOIN adm_permiso p ON p.id_permiso = mp.id_permiso
         WHERE mp.id_menu_principal IN (@menu_id_proceso, @menu_id_ocr)
         AND (mp.activo <> 1 OR p.codigo <> 'ADM_OCR_ALMACENAMIENTO_CONSULTA'))
    AND NOT EXISTS (SELECT 1 FROM adm_perfil_permiso pp
         JOIN adm_perfil perfil ON perfil.id_perfil = pp.id_perfil
         JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso
         WHERE perfil.codigo = 'ADMIN_MENU_CONSULTA'
         AND (pp.activo <> 1 OR permiso.codigo NOT IN ('ADM_MENU_VER',
             'ADM_CTX_HIST_CONSULTA', 'ADM_TERCEROS_HOMONIMIA_CONSULTA',
             'ADM_OCR_ALMACENAMIENTO_CONSULTA'))), 1, 0);

SELECT @menu_precondiciones_ok AS precondiciones_ok,
    CASE WHEN @menu_precondiciones_ok = 1 THEN 'APTO PARA ENSAYO TRANSACCIONAL'
         ELSE 'BLOQUEADO: revisar base, esquema, nodos, permisos e IDs; no se escribira'
    END AS diagnostico;

INSERT INTO adm_permiso (codigo, nombre, descripcion, modulo, activo, creado_en, creado_por)
SELECT 'ADM_OCR_ALMACENAMIENTO_CONSULTA', 'Ver menu OCR de almacenamiento',
       'Visibilidad del menu OCR; no sustituye autorizacion de las APIs storage',
       'PROCESAMIENTO_DOCUMENTAL', 1, NOW(), @menu_id_operador_gestion
FROM DUAL
WHERE @menu_precondiciones_ok = 1 AND NOT EXISTS (
    SELECT 1 FROM adm_permiso WHERE codigo = 'ADM_OCR_ALMACENAMIENTO_CONSULTA'
);

-- Perfil acotado al menu. No se cambia el perfil ADMINISTRADOR existente,
-- ni se asigna usuario alguno, ni se conceden CONFIG/OPERAR o permisos legacy.
INSERT INTO adm_perfil (codigo, nombre, descripcion, activo, creado_en, creado_por)
SELECT 'ADMIN_MENU_CONSULTA', 'Consulta del menu administrativo',
       'Menu de OCR, Contexto Historico y Homonimia; APIs validan sus propios permisos',
       1, NOW(), @menu_id_operador_gestion
FROM DUAL
WHERE @menu_precondiciones_ok = 1 AND NOT EXISTS (
    SELECT 1 FROM adm_perfil WHERE codigo = 'ADMIN_MENU_CONSULTA'
);

INSERT INTO ra_menu_principal (
    IdMenuPrincipal, NombreModulo, ValueNode, ToltipNode, UrlNode, PageName,
    VisibleNode, NodoPlantillaRadicado, TipoPlantilla, IdPlantilla,
    UrlExterna, UrlContent, ValueContent, ValueCard, ValueCardConten,
    TIpoModulo, AcesoDirecto, IdPadre, Orden, Icono
)
SELECT @menu_id_proceso, 'Procesamiento documental', 'ADM-PDOC-01',
       'Administracion del procesamiento documental', '', '',
       1, '', '', 0, '', '', '', '', '',
       'ADM', 0, @menu_id_admin, 10, 'fa-solid fa-gears'
FROM DUAL
WHERE @menu_precondiciones_ok = 1 AND NOT EXISTS (
    SELECT 1 FROM ra_menu_principal WHERE ValueNode = 'ADM-PDOC-01'
);

INSERT INTO ra_menu_principal (
    IdMenuPrincipal, NombreModulo, ValueNode, ToltipNode, UrlNode, PageName,
    VisibleNode, NodoPlantillaRadicado, TipoPlantilla, IdPlantilla,
    UrlExterna, UrlContent, ValueContent, ValueCard, ValueCardConten,
    TIpoModulo, AcesoDirecto, IdPadre, Orden, Icono
)
SELECT @menu_id_ocr, 'OCR de almacenamiento', 'ADM-PDOC-OCR-01',
       'Politicas, documentos y operaciones OCR de almacenamiento',
       '/dashboard/administrador/procesamiento-documental/ocr-almacenamiento', '',
       1, '', '', 0, '', '', '', 'ADM-PDOC-OCR-01_card_boton', '',
       'ADM', 1, @menu_id_proceso, 10, 'fa-solid fa-file-lines'
FROM DUAL
WHERE @menu_precondiciones_ok = 1 AND NOT EXISTS (
    SELECT 1 FROM ra_menu_principal WHERE ValueNode = 'ADM-PDOC-OCR-01'
);

-- Solo ordena los tres hijos conocidos. No mueve ni renombra rutas existentes.
-- Respaldar antes sus valores Orden para poder revertirlos exactamente.
UPDATE ra_menu_principal
SET Orden = CASE ValueNode
    WHEN 'ADM-PDOC-01' THEN 10
    WHEN 'ADM-CTX-HIST-01' THEN 20
    WHEN 'ADM-TER-01' THEN 30 END
WHERE @menu_precondiciones_ok = 1
  AND ValueNode IN ('ADM-PDOC-01', 'ADM-CTX-HIST-01', 'ADM-TER-01');

INSERT INTO adm_menu_permiso (id_menu_principal, id_permiso, activo, creado_en, creado_por)
SELECT m.IdMenuPrincipal, p.id_permiso, 1, NOW(), @menu_id_operador_gestion
FROM ra_menu_principal m
JOIN adm_permiso p ON p.codigo = 'ADM_OCR_ALMACENAMIENTO_CONSULTA' AND p.activo = 1
WHERE @menu_precondiciones_ok = 1
  AND m.ValueNode IN ('ADM-PDOC-01', 'ADM-PDOC-OCR-01')
  AND NOT EXISTS (SELECT 1 FROM adm_menu_permiso mp
      WHERE mp.id_menu_principal = m.IdMenuPrincipal AND mp.id_permiso = p.id_permiso);

INSERT INTO adm_perfil_permiso (id_perfil, id_permiso, activo, asignado_en, asignado_por)
SELECT perfil.id_perfil, permiso.id_permiso, 1, NOW(), @menu_id_operador_gestion
FROM adm_perfil perfil
JOIN adm_permiso permiso ON permiso.codigo IN (
    'ADM_MENU_VER', 'ADM_CTX_HIST_CONSULTA', 'ADM_TERCEROS_HOMONIMIA_CONSULTA',
    'ADM_OCR_ALMACENAMIENTO_CONSULTA'
) AND permiso.activo = 1
WHERE @menu_precondiciones_ok = 1 AND perfil.codigo = 'ADMIN_MENU_CONSULTA'
  AND NOT EXISTS (SELECT 1 FROM adm_perfil_permiso pp
      WHERE pp.id_perfil = perfil.id_perfil AND pp.id_permiso = permiso.id_permiso);

-- Resultado esperado: seis nodos, dos asociaciones OCR y cuatro permisos
-- activos en ADMIN_MENU_CONSULTA. Otros dominios existentes no se eliminan.
SELECT m.IdMenuPrincipal, m.NombreModulo, m.ValueNode, m.IdPadre,
       m.Orden, m.VisibleNode, m.TIpoModulo, m.UrlNode
FROM ra_menu_principal m
WHERE m.ValueNode IN ('ADM-PR-00', 'ADM-PDOC-01', 'ADM-PDOC-OCR-01',
    'ADM-CTX-HIST-01', 'ADM-TER-01', 'ADM-TER-HOM-01')
ORDER BY m.IdPadre, m.Orden;

SELECT m.ValueNode, p.codigo, mp.activo
FROM adm_menu_permiso mp
JOIN ra_menu_principal m ON m.IdMenuPrincipal = mp.id_menu_principal
JOIN adm_permiso p ON p.id_permiso = mp.id_permiso
WHERE m.ValueNode IN ('ADM-PDOC-01', 'ADM-PDOC-OCR-01');

SELECT perfil.codigo AS perfil, permiso.codigo AS permiso, pp.activo
FROM adm_perfil_permiso pp
JOIN adm_perfil perfil ON perfil.id_perfil = pp.id_perfil
JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso
WHERE perfil.codigo = 'ADMIN_MENU_CONSULTA'
ORDER BY permiso.codigo;

-- ENSAYO: revierte los cambios. Cambiar por COMMIT solo para aplicar,
-- con precondiciones_ok = 1, resultados correctos y cero errores SQL.
ROLLBACK;
