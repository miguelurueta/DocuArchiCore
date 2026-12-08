-- PREPARADO, NO APLICADO en docuarchi. Autorizar antes de conceder acceso a usuarios reales.
-- Reutiliza ADMIN_SEGURIDAD_RBAC y sus dos capacidades de lectura ya instaladas.
-- No crea un administrador paralelo ni vuelve a definir permisos del catalogo.
-- Archivo autonomo: seleccionar la base y ejecutar completo, sin variables de otros archivos.
-- Cliente con parada al primer error y conexion dedicada sin transacciones pendientes.
-- ENSAYO: termina ROLLBACK. No instala esquema ni modifica usuarios/contrasenas/perfiles existentes.
-- Aplicacion requiere copia revisada con COMMIT final, ventana administrativa y manifiesto del lote.
-- Si hay error: detener y ROLLBACK. No continuar hacia un COMMIT.
SET @e2e_base := 'docuarchi';
SET @e2e_actor := 141;
SET @e2e_lector := 140;
SET @e2e_denegado := 136;
SET @e2e_fecha := UTC_TIMESTAMP();
START TRANSACTION;

SET @e2e_ok := IF(BINARY DATABASE()=BINARY @e2e_base,1,0);
SET @e2e_ok := IF(@e2e_ok=1 AND @e2e_actor<>@e2e_lector
 AND @e2e_actor<>@e2e_denegado AND @e2e_lector<>@e2e_denegado,1,0);
SET @e2e_ok := IF(@e2e_ok=1 AND (SELECT COUNT(*) FROM remit_dest_interno
 WHERE id_Remit_Dest_Int IN (@e2e_actor,@e2e_lector,@e2e_denegado) AND Estado_Usuario=1)=3,1,0);
SET @e2e_ok := IF(@e2e_ok=1 AND (SELECT COUNT(*) FROM information_schema.TABLES
 WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN
 ('adm_perfil','adm_permiso','adm_perfil_permiso','adm_usuario_perfil','remit_dest_interno'))=5,1,0);
-- No reactivar identidades ni sustituir relaciones previas del lector o usuario negativo.
SET @e2e_ok := IF(@e2e_ok=1 AND (SELECT COUNT(*) FROM adm_usuario_perfil
 WHERE id_Remit_Dest_Int IN (@e2e_lector,@e2e_denegado))=0,1,0);
SET @e2e_ok := IF(@e2e_ok=1 AND (SELECT COUNT(*) FROM adm_perfil
 WHERE codigo IN ('E2E_RBAC_CONSULTA_A','E2E_RBAC_CONSULTA_B'))=0,1,0);
SET @e2e_ok := IF(@e2e_ok=1 AND (SELECT COUNT(*) FROM adm_usuario_perfil up
 JOIN adm_perfil pf ON pf.id_perfil=up.id_perfil WHERE up.id_Remit_Dest_Int=@e2e_actor
 AND BINARY pf.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC' AND pf.activo=1 AND up.activo=1)=1,1,0);
SET @e2e_ok := IF(@e2e_ok=1 AND (SELECT COUNT(*) FROM adm_permiso
 WHERE BINARY codigo=BINARY 'ADM_MENU_VER' AND activo=1)=1,1,0);
SET @e2e_ok := IF(@e2e_ok=1 AND (SELECT COUNT(*) FROM adm_permiso
 WHERE codigo IN ('ADM_RBAC_CONSULTAR','ADM_RBAC_AUDITORIA_CONSULTAR')
 AND activo=1 AND BINARY modulo=BINARY 'ADMINISTRADOR')=2,1,0);
SET @e2e_ok := IF(@e2e_ok=1 AND (SELECT COUNT(*) FROM adm_perfil_permiso pp
 JOIN adm_perfil pf ON pf.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso
 WHERE BINARY pf.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC' AND pp.activo=1 AND pe.activo=1
 AND pe.codigo IN ('ADM_RBAC_CONSULTAR','ADM_RBAC_AUDITORIA_CONSULTAR'))=2,1,0);
SELECT @e2e_ok AS precondiciones_ok;

INSERT INTO adm_perfil(codigo,nombre,descripcion,activo,creado_en,creado_por)
SELECT 'E2E_RBAC_CONSULTA_A','E2E lectura RBAC A','Lote manual SCRUM-504',1,@e2e_fecha,@e2e_actor
 FROM DUAL WHERE @e2e_ok=1;

INSERT INTO adm_perfil(codigo,nombre,descripcion,activo,creado_en,creado_por)
SELECT 'E2E_RBAC_CONSULTA_B','E2E lectura RBAC B','Lote manual SCRUM-504',1,@e2e_fecha,@e2e_actor
 FROM DUAL WHERE @e2e_ok=1;

INSERT INTO adm_perfil_permiso(id_perfil,id_permiso,activo,asignado_en,asignado_por)
SELECT pf.id_perfil,pe.id_permiso,1,@e2e_fecha,@e2e_actor
FROM adm_perfil pf CROSS JOIN adm_permiso pe
WHERE @e2e_ok=1 AND (
 (pf.codigo='E2E_RBAC_CONSULTA_A' AND pe.codigo IN ('ADM_MENU_VER','ADM_RBAC_CONSULTAR'))
 OR (pf.codigo='E2E_RBAC_CONSULTA_B' AND pe.codigo='ADM_MENU_VER'));

INSERT INTO adm_usuario_perfil(id_Remit_Dest_Int,id_perfil,activo,asignado_en,asignado_por,motivo)
SELECT @e2e_lector,pf.id_perfil,1,@e2e_fecha,@e2e_actor,'Fixture manual de consultas SCRUM-504'
FROM adm_perfil pf WHERE @e2e_ok=1 AND pf.codigo IN
 ('E2E_RBAC_CONSULTA_A','E2E_RBAC_CONSULTA_B');

SELECT @e2e_ok AS precondiciones_ok,@e2e_fecha AS fecha_lote_utc;
SELECT id_perfil,codigo,creado_en,creado_por FROM adm_perfil
 WHERE codigo IN ('E2E_RBAC_CONSULTA_A','E2E_RBAC_CONSULTA_B') ORDER BY codigo;
-- La identidad negativa no recibe asignaciones. No se tocan las concesiones previas del actor.
SELECT COUNT(*) AS membresias_negativas FROM adm_usuario_perfil WHERE id_Remit_Dest_Int=@e2e_denegado;
ROLLBACK;
