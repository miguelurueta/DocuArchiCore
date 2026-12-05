-- OPCIONAL: asignacion individual de un perfil EXISTENTE elegido expresamente.
-- 02 solo crea menu/permiso; no crea el perfil. Prepararlo previamente con el asistente.
-- Ejecucion DBA revisada para prueba local, misma BD
-- que el alias de sesion. No usar el ID de Workflow/Radicacion/DocuArchi.
-- Requiere menu y perfil ya aplicados con COMMIT previamente.
-- Completar parametros y ejecutar en una conexion con parada al primer error.
-- Por defecto ROLLBACK; cambiar SOLO el final a COMMIT para persistir.

SET @menu_bd_esperada := 'REEMPLAZAR_BASE';
SET @menu_id_usuario_gestion := NULL; -- remit_dest_interno.id_Remit_Dest_Int
SET @menu_id_operador_gestion := NULL; -- responsable real del cambio, misma tabla
SET @menu_codigo_perfil := NULL; -- codigo del perfil existente elegido; sin valor no asigna
SET @menu_confirmar_permisos_adicionales := 0; -- 1 solo tras revisar TODOS los permisos activos del perfil
SET @menu_reactivar_asignacion := 0; -- 1 solo si se aprueba revertir una revocacion
SET @menu_motivo := 'Habilitacion individual del menu administrativo - referencia cambio';

START TRANSACTION;

-- Revisar antes de asignar: no basta con que el perfil incluya OCR.
-- Un perfil puede conceder otros accesos. Este script no los retira ni modifica.
SELECT perfil.codigo AS perfil, permiso.codigo AS permiso, pp.activo
FROM adm_perfil perfil
JOIN adm_perfil_permiso pp ON pp.id_perfil=perfil.id_perfil
JOIN adm_permiso permiso ON permiso.id_permiso=pp.id_permiso
WHERE BINARY perfil.codigo=BINARY @menu_codigo_perfil
ORDER BY permiso.codigo;

SET @menu_asignacion_ok := IF(
    BINARY DATABASE() = BINARY @menu_bd_esperada
    AND @menu_bd_esperada <> 'REEMPLAZAR_BASE'
    AND @menu_id_usuario_gestion > 0 AND @menu_id_operador_gestion > 0
    AND @menu_reactivar_asignacion IN (0, 1)
    AND @menu_confirmar_permisos_adicionales IN (0, 1)
    AND CHAR_LENGTH(TRIM(@menu_codigo_perfil)) BETWEEN 2 AND 80
    AND CHAR_LENGTH(TRIM(@menu_motivo)) BETWEEN 1 AND 250
    AND (SELECT COUNT(*) FROM remit_dest_interno
         WHERE id_Remit_Dest_Int = @menu_id_usuario_gestion) = 1
    AND (SELECT COUNT(*) FROM remit_dest_interno
         WHERE id_Remit_Dest_Int = @menu_id_operador_gestion) = 1
    AND (SELECT COUNT(*) FROM adm_perfil
         WHERE BINARY codigo = BINARY @menu_codigo_perfil AND activo = 1) = 1
    AND (SELECT COUNT(*) FROM adm_perfil_permiso pp
         JOIN adm_perfil perfil ON perfil.id_perfil = pp.id_perfil AND perfil.activo = 1
         JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso AND permiso.activo = 1
         WHERE BINARY perfil.codigo = BINARY @menu_codigo_perfil AND pp.activo = 1
         AND BINARY permiso.codigo IN (BINARY 'ADM_MENU_VER',
             BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA')) = 2
    AND (@menu_confirmar_permisos_adicionales=1 OR NOT EXISTS (SELECT 1 FROM adm_perfil_permiso pp
         JOIN adm_perfil perfil ON perfil.id_perfil = pp.id_perfil
         JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso
         WHERE BINARY perfil.codigo = BINARY @menu_codigo_perfil
         AND pp.activo=1 AND permiso.activo=1
         AND BINARY permiso.codigo NOT IN (BINARY 'ADM_MENU_VER',
             BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA')))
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
WHERE @menu_asignacion_ok = 1 AND BINARY perfil.codigo = BINARY @menu_codigo_perfil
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
  AND BINARY perfil.codigo = BINARY @menu_codigo_perfil AND up.activo = 0;

SELECT up.id_Remit_Dest_Int, perfil.codigo, up.activo,
       up.asignado_en, up.asignado_por, up.revocado_en, up.revocado_por, up.motivo
FROM adm_usuario_perfil up
JOIN adm_perfil perfil ON perfil.id_perfil = up.id_perfil
WHERE up.id_Remit_Dest_Int = @menu_id_usuario_gestion
  AND BINARY perfil.codigo = BINARY @menu_codigo_perfil;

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
