-- Asignacion individual del perfil creado por 02. Ejecucion manual, misma BD
-- que el alias de sesion. No usar el ID de Workflow/Radicacion/DocuArchi.
-- Requiere ejecutar 02 con COMMIT previamente.
-- Completar parametros y ejecutar en una conexion con parada al primer error.
-- Por defecto ROLLBACK; cambiar SOLO el final a COMMIT para persistir.

SET @menu_bd_esperada := 'REEMPLAZAR_BASE';
SET @menu_id_usuario_gestion := NULL; -- remit_dest_interno.id_Remit_Dest_Int
SET @menu_id_operador_gestion := NULL; -- responsable real del cambio, misma tabla
SET @menu_reactivar_asignacion := 0; -- 1 solo si se aprueba revertir una revocacion
SET @menu_motivo := 'Habilitacion individual del menu administrativo - referencia cambio';

START TRANSACTION;

SET @menu_asignacion_ok := IF(
    DATABASE() = @menu_bd_esperada
    AND @menu_bd_esperada <> 'REEMPLAZAR_BASE'
    AND @menu_id_usuario_gestion > 0 AND @menu_id_operador_gestion > 0
    AND @menu_reactivar_asignacion IN (0, 1)
    AND CHAR_LENGTH(TRIM(@menu_motivo)) BETWEEN 1 AND 250
    AND (SELECT COUNT(*) FROM remit_dest_interno
         WHERE id_Remit_Dest_Int = @menu_id_usuario_gestion) = 1
    AND (SELECT COUNT(*) FROM remit_dest_interno
         WHERE id_Remit_Dest_Int = @menu_id_operador_gestion) = 1
    AND (SELECT COUNT(*) FROM adm_perfil
         WHERE codigo = 'ADMIN_MENU_CONSULTA' AND activo = 1) = 1
    AND (SELECT COUNT(*) FROM adm_perfil_permiso pp
         JOIN adm_perfil perfil ON perfil.id_perfil = pp.id_perfil AND perfil.activo = 1
         JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso AND permiso.activo = 1
         WHERE perfil.codigo = 'ADMIN_MENU_CONSULTA' AND pp.activo = 1
         AND permiso.codigo IN ('ADM_MENU_VER', 'ADM_CTX_HIST_CONSULTA',
             'ADM_TERCEROS_HOMONIMIA_CONSULTA', 'ADM_OCR_ALMACENAMIENTO_CONSULTA')) = 4
    AND NOT EXISTS (SELECT 1 FROM adm_perfil_permiso pp
         JOIN adm_perfil perfil ON perfil.id_perfil = pp.id_perfil
         JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso
         WHERE perfil.codigo = 'ADMIN_MENU_CONSULTA'
         AND (pp.activo <> 1 OR permiso.codigo NOT IN ('ADM_MENU_VER',
             'ADM_CTX_HIST_CONSULTA', 'ADM_TERCEROS_HOMONIMIA_CONSULTA',
             'ADM_OCR_ALMACENAMIENTO_CONSULTA')))
    AND (SELECT COUNT(*) FROM information_schema.TABLES
         WHERE TABLE_SCHEMA = DATABASE() AND ENGINE = 'InnoDB'
         AND TABLE_NAME IN ('adm_usuario_perfil', 'adm_perfil', 'adm_permiso',
             'adm_perfil_permiso', 'remit_dest_interno')) = 5, 1, 0);

SELECT @menu_asignacion_ok AS asignacion_ok,
       @menu_id_usuario_gestion AS usuario_gestion,
       @menu_id_operador_gestion AS operador_gestion;

-- Ya activa: no cambia fechas ni auditoria. No existe: se registra.
INSERT INTO adm_usuario_perfil (
    id_Remit_Dest_Int, id_perfil, activo, asignado_en, asignado_por, motivo
)
SELECT @menu_id_usuario_gestion, perfil.id_perfil, 1, NOW(),
       @menu_id_operador_gestion, @menu_motivo
FROM adm_perfil perfil
WHERE @menu_asignacion_ok = 1 AND perfil.codigo = 'ADMIN_MENU_CONSULTA'
  AND NOT EXISTS (SELECT 1 FROM adm_usuario_perfil up
      WHERE up.id_Remit_Dest_Int = @menu_id_usuario_gestion
        AND up.id_perfil = perfil.id_perfil);

-- Reactivacion deliberada. Respaldar primero el registro revocado completo;
-- no borrar las fechas/responsable de su ultima revocacion.
UPDATE adm_usuario_perfil up
JOIN adm_perfil perfil ON perfil.id_perfil = up.id_perfil
SET up.activo = 1, up.asignado_en = NOW(),
    up.asignado_por = @menu_id_operador_gestion, up.motivo = @menu_motivo
WHERE @menu_asignacion_ok = 1 AND @menu_reactivar_asignacion = 1
  AND up.id_Remit_Dest_Int = @menu_id_usuario_gestion
  AND perfil.codigo = 'ADMIN_MENU_CONSULTA' AND up.activo = 0;

SELECT up.id_Remit_Dest_Int, perfil.codigo, up.activo,
       up.asignado_en, up.asignado_por, up.revocado_en, up.revocado_por, up.motivo
FROM adm_usuario_perfil up
JOIN adm_perfil perfil ON perfil.id_perfil = up.id_perfil
WHERE up.id_Remit_Dest_Int = @menu_id_usuario_gestion
  AND perfil.codigo = 'ADMIN_MENU_CONSULTA';

-- Esta consulta reproduce las relaciones activas que conceden permisos.
-- Incluye los demas perfiles del usuario: este script NO los revoca.
SELECT DISTINCT permiso.codigo
FROM adm_usuario_perfil up
JOIN adm_perfil perfil ON perfil.id_perfil = up.id_perfil AND perfil.activo = 1
JOIN adm_perfil_permiso pp ON pp.id_perfil = perfil.id_perfil AND pp.activo = 1
JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso AND permiso.activo = 1
WHERE up.id_Remit_Dest_Int = @menu_id_usuario_gestion AND up.activo = 1
ORDER BY permiso.codigo;

-- ENSAYO. Para aplicar: asignacion_ok = 1, asignacion activa, cero errores;
-- sustituir por COMMIT. Cerrar sesion e iniciar sesion de nuevo despues.
ROLLBACK;
