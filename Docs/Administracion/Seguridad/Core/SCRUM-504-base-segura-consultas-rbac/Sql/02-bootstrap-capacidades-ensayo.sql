-- DML AUTONOMO; no depende de SET de 00 ni 01. Solo DBA y ventana sin escrituras RBAC externas.
-- CONFIGURACION EDITABLE: base verificada, actor de Gestion activo y fecha de lote UTC trazable.
SET @rbac_base_esperada := 'REEMPLAZAR_BASE';
SET @rbac_actor_id := NULL;
SET @rbac_fecha_lote := UTC_TIMESTAMP();
-- ENSAYO: este archivo termina ROLLBACK. Para aplicar, revisar una copia con COMMIT final y repetir completa.
-- Cliente debe detenerse al primer error. No continuar ante error ni precondiciones_ok=0.
-- Requiere bootstrap BE-04 previo: perfil ADMIN_SEGURIDAD_RBAC con ADM_RBAC_ASIGNAR/REVOCAR.
-- No crea usuario, perfil nuevo ni membresia; no reactiva nada revocado.
START TRANSACTION;
SET @rbac_ok := IF(BINARY DATABASE()=BINARY @rbac_base_esperada
 AND @rbac_base_esperada<>'REEMPLAZAR_BASE'
 AND (SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@rbac_actor_id AND Estado_Usuario=1)=1
 AND (SELECT COUNT(*) FROM adm_perfil WHERE BINARY codigo=BINARY 'ADMIN_SEGURIDAD_RBAC' AND activo=1)=1,1,0);
SET @rbac_ok := IF(@rbac_ok=1
 AND (SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB'
 AND TABLE_NAME IN ('adm_perfil','adm_permiso','adm_perfil_permiso','adm_usuario_perfil','remit_dest_interno'))=5
 AND (SELECT COUNT(*) FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil
 JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE BINARY p.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC'
 AND pp.activo=1 AND pe.activo=1 AND pe.codigo IN ('ADM_RBAC_ASIGNAR','ADM_RBAC_REVOCAR'))=2,1,0);
SET @rbac_ok := IF(@rbac_ok=1 AND NOT EXISTS (
 SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_CONSULTAR' AND NOT
 (BINARY codigo=BINARY 'ADM_RBAC_CONSULTAR' AND activo=1 AND BINARY modulo=BINARY 'ADMINISTRADOR')),1,0);
SET @rbac_ok := IF(@rbac_ok=1 AND NOT EXISTS (
 SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_AUDITORIA_CONSULTAR' AND NOT
 (BINARY codigo=BINARY 'ADM_RBAC_AUDITORIA_CONSULTAR' AND activo=1 AND BINARY modulo=BINARY 'ADMINISTRADOR')),1,0);
SET @rbac_ok := IF(@rbac_ok=1 AND NOT EXISTS (
 SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_USUARIO_ASIGNAR' AND NOT
 (BINARY codigo=BINARY 'ADM_RBAC_USUARIO_ASIGNAR' AND activo=1 AND BINARY modulo=BINARY 'ADMINISTRADOR')),1,0);
SET @rbac_ok := IF(@rbac_ok=1 AND NOT EXISTS (
 SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_USUARIO_REVOCAR' AND NOT
 (BINARY codigo=BINARY 'ADM_RBAC_USUARIO_REVOCAR' AND activo=1 AND BINARY modulo=BINARY 'ADMINISTRADOR')),1,0);
SET @rbac_ok := IF(@rbac_ok=1 AND NOT EXISTS (
 SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_CREAR' AND NOT
 (BINARY codigo=BINARY 'ADM_RBAC_PERFIL_CREAR' AND activo=1 AND BINARY modulo=BINARY 'ADMINISTRADOR')),1,0);
SET @rbac_ok := IF(@rbac_ok=1 AND NOT EXISTS (
 SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_EDITAR' AND NOT
 (BINARY codigo=BINARY 'ADM_RBAC_PERFIL_EDITAR' AND activo=1 AND BINARY modulo=BINARY 'ADMINISTRADOR')),1,0);
SET @rbac_ok := IF(@rbac_ok=1 AND NOT EXISTS (
 SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_ESTADO' AND NOT
 (BINARY codigo=BINARY 'ADM_RBAC_PERFIL_ESTADO' AND activo=1 AND BINARY modulo=BINARY 'ADMINISTRADOR')),1,0);
SET @rbac_ok := IF(@rbac_ok=1 AND NOT EXISTS (
 SELECT 1 FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil
 JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso
 WHERE BINARY p.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC' AND pe.codigo IN (
 'ADM_RBAC_CONSULTAR','ADM_RBAC_AUDITORIA_CONSULTAR','ADM_RBAC_USUARIO_ASIGNAR','ADM_RBAC_USUARIO_REVOCAR','ADM_RBAC_PERFIL_CREAR','ADM_RBAC_PERFIL_EDITAR','ADM_RBAC_PERFIL_ESTADO') AND pp.activo<>1),1,0);
SELECT @rbac_ok AS precondiciones_ok;

-- No sobrescribir definiciones ni reactivar capacidades o enlaces existentes.
INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_CONSULTAR','Consultar administracion RBAC','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_CONSULTAR');

-- No sobrescribir definiciones ni reactivar capacidades o enlaces existentes.
INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_AUDITORIA_CONSULTAR','Consultar auditoria RBAC','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_AUDITORIA_CONSULTAR');

-- No sobrescribir definiciones ni reactivar capacidades o enlaces existentes.
INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_USUARIO_ASIGNAR','Asignar perfiles a usuarios','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_USUARIO_ASIGNAR');

-- No sobrescribir definiciones ni reactivar capacidades o enlaces existentes.
INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_USUARIO_REVOCAR','Revocar perfiles de usuarios','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_USUARIO_REVOCAR');

-- No sobrescribir definiciones ni reactivar capacidades o enlaces existentes.
INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_PERFIL_CREAR','Crear perfiles administrativos','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_CREAR');

-- No sobrescribir definiciones ni reactivar capacidades o enlaces existentes.
INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_PERFIL_EDITAR','Editar metadatos de perfiles','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_EDITAR');

-- No sobrescribir definiciones ni reactivar capacidades o enlaces existentes.
INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_PERFIL_ESTADO','Activar o desactivar perfiles','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_ESTADO');

INSERT INTO adm_perfil_permiso(id_perfil,id_permiso,activo,asignado_en,asignado_por)
SELECT p.id_perfil,pe.id_permiso,1,@rbac_fecha_lote,@rbac_actor_id
FROM adm_perfil p CROSS JOIN adm_permiso pe
WHERE @rbac_ok=1 AND BINARY p.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC'
AND pe.codigo IN ('ADM_RBAC_CONSULTAR','ADM_RBAC_AUDITORIA_CONSULTAR','ADM_RBAC_USUARIO_ASIGNAR','ADM_RBAC_USUARIO_REVOCAR','ADM_RBAC_PERFIL_CREAR','ADM_RBAC_PERFIL_EDITAR','ADM_RBAC_PERFIL_ESTADO')
AND NOT EXISTS (SELECT 1 FROM adm_perfil_permiso pp WHERE pp.id_perfil=p.id_perfil AND pp.id_permiso=pe.id_permiso);
SELECT @rbac_ok AS precondiciones_finales_ok,@rbac_fecha_lote AS fecha_lote_para_reversion;
ROLLBACK;
