-- SCRUM-505: cinco capacidades para seis operaciones de perfiles/usuarios.
-- Basado en SCRUM-504-base-segura-consultas-rbac/Sql/02-bootstrap-capacidades-ensayo.sql.
-- Script autonomo: ejecutar completo en una conexion dedicada, sin transacciones pendientes.
-- MySQL 5.1+ / InnoDB. Cliente con parada al primer error; ante error ejecutar ROLLBACK.
-- Ventana sin escrituras RBAC concurrentes. Solo configuracion manual autorizada.
-- Crea faltantes y los vincula a ADMIN_SEGURIDAD_RBAC; beneficia a sus miembros actuales.
-- No crea usuarios/membresias ni sobrescribe o reactiva permisos/vinculos existentes.
-- DESTINO: docuarchi. Responsable de nuevas auditorias: persona de Gestion 141.
-- El responsable no es el usuario de conexion MySQL ni una nueva membresia.
USE docuarchi;
SET @rbac_base_esperada := 'docuarchi';
SET @rbac_actor_id := 141;
SET @rbac_fecha_lote := UTC_TIMESTAMP();
-- APLICACION DEFINITIVA: termina en COMMIT y guarda los cambios.
-- Revisar el ensayo y ejecutar esta copia completa; no mezclar fragmentos de otros archivos.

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
 'ADM_RBAC_USUARIO_ASIGNAR','ADM_RBAC_USUARIO_REVOCAR','ADM_RBAC_PERFIL_CREAR','ADM_RBAC_PERFIL_EDITAR','ADM_RBAC_PERFIL_ESTADO')
 AND pp.activo<>1),1,0);

-- Solo continuar con precondiciones_ok=1; en otro caso detenerse y ejecutar ROLLBACK.
SELECT DATABASE() AS base_actual,@rbac_ok AS precondiciones_ok;

INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_USUARIO_ASIGNAR','Asignar perfiles a usuarios','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_USUARIO_ASIGNAR');

INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_USUARIO_REVOCAR','Revocar perfiles de usuarios','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_USUARIO_REVOCAR');

INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_PERFIL_CREAR','Crear perfiles administrativos','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_CREAR');

INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_PERFIL_EDITAR','Editar metadatos de perfiles','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_EDITAR');

INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_RBAC_PERFIL_ESTADO','Activar o desactivar perfiles','Capacidad reservada de gestion RBAC','ADMINISTRADOR',1,@rbac_fecha_lote,@rbac_actor_id
FROM DUAL WHERE @rbac_ok=1 AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo='ADM_RBAC_PERFIL_ESTADO');

INSERT INTO adm_perfil_permiso(id_perfil,id_permiso,activo,asignado_en,asignado_por)
SELECT p.id_perfil,pe.id_permiso,1,@rbac_fecha_lote,@rbac_actor_id
FROM adm_perfil p CROSS JOIN adm_permiso pe
WHERE @rbac_ok=1 AND BINARY p.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC'
AND pe.codigo IN ('ADM_RBAC_USUARIO_ASIGNAR','ADM_RBAC_USUARIO_REVOCAR','ADM_RBAC_PERFIL_CREAR','ADM_RBAC_PERFIL_EDITAR','ADM_RBAC_PERFIL_ESTADO')
AND NOT EXISTS (SELECT 1 FROM adm_perfil_permiso pp WHERE pp.id_perfil=p.id_perfil AND pp.id_permiso=pe.id_permiso);

-- Resultado esperado: cinco filas con permiso_activo=1 y vinculo_activo=1; COMMIT debe finalizar sin errores.
SELECT pe.codigo,pe.modulo,pe.activo AS permiso_activo,pp.activo AS vinculo_activo
FROM adm_permiso pe
LEFT JOIN adm_perfil p ON BINARY p.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC'
LEFT JOIN adm_perfil_permiso pp ON pp.id_perfil=p.id_perfil AND pp.id_permiso=pe.id_permiso
WHERE pe.codigo IN ('ADM_RBAC_USUARIO_ASIGNAR','ADM_RBAC_USUARIO_REVOCAR','ADM_RBAC_PERFIL_CREAR','ADM_RBAC_PERFIL_EDITAR','ADM_RBAC_PERFIL_ESTADO')
ORDER BY pe.codigo;
SELECT @rbac_ok AS precondiciones_ok,@rbac_fecha_lote AS fecha_lote;
COMMIT;
