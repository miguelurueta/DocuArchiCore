-- REVERSION MANUAL AUTONOMA EN ENSAYO. Conserva historia y eventos: sin DROP/DELETE.
-- Configurar con manifiesto revisado de IDs exactos del lote; nunca inferirlo solo de una fecha.
SET @rbac_base_esperada := 'REEMPLAZAR_BASE';
SET @rbac_actor_id := NULL;
SET @rbac_permiso_ids_lote := '';
-- SHA256 del manifiesto de reversion calculado y revisado externamente; no requiere SHA2 de MySQL moderno.
SET @rbac_huella_lote := NULL;
SET @rbac_motivo := 'Reversion autorizada del lote SCRUM-504';
START TRANSACTION;
SET @rbac_ok := IF(BINARY DATABASE()=BINARY @rbac_base_esperada AND @rbac_base_esperada<>'REEMPLAZAR_BASE'
 AND @rbac_permiso_ids_lote REGEXP '^[1-9][0-9]*(,[1-9][0-9]*)*$'
 AND @rbac_huella_lote REGEXP '^[a-f0-9]{64}$'
 AND CHAR_LENGTH(@rbac_motivo) BETWEEN 1 AND 250
 AND (SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@rbac_actor_id AND Estado_Usuario=1)=1,1,0);
SELECT @rbac_ok AS precondiciones_ok;
-- Auditar las relaciones activas del manifiesto antes de revocarlas. DBA acredita procedencia de cada ID.
INSERT INTO adm_rbac_evento(clave_idempotencia,huella_solicitud,id_perfil,id_permiso,perfil_codigo,permiso_codigo,
 id_actor,operacion,estado_anterior,estado_actual,cambio_aplicado,motivo,usuarios_afectados,request_id,fecha_utc)
SELECT UUID(),@rbac_huella_lote,
 p.id_perfil,pe.id_permiso,p.codigo,pe.codigo,@rbac_actor_id,'revocar','activo','inactivo',1,@rbac_motivo,
 (SELECT COUNT(*) FROM adm_usuario_perfil up WHERE up.id_perfil=p.id_perfil AND up.activo=1),
 CONCAT('dba-',UUID()),UTC_TIMESTAMP()
FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso
WHERE @rbac_ok=1 AND BINARY p.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC' AND pp.activo=1
AND FIND_IN_SET(CAST(pe.id_permiso AS CHAR),@rbac_permiso_ids_lote)>0
AND pe.codigo IN ('ADM_RBAC_CONSULTAR','ADM_RBAC_AUDITORIA_CONSULTAR','ADM_RBAC_USUARIO_ASIGNAR',
'ADM_RBAC_USUARIO_REVOCAR','ADM_RBAC_PERFIL_CREAR','ADM_RBAC_PERFIL_EDITAR','ADM_RBAC_PERFIL_ESTADO');
UPDATE adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso
SET pp.activo=0
WHERE @rbac_ok=1 AND BINARY p.codigo=BINARY 'ADMIN_SEGURIDAD_RBAC' AND pp.activo=1
AND FIND_IN_SET(CAST(pe.id_permiso AS CHAR),@rbac_permiso_ids_lote)>0
AND pe.codigo IN ('ADM_RBAC_CONSULTAR','ADM_RBAC_AUDITORIA_CONSULTAR','ADM_RBAC_USUARIO_ASIGNAR',
'ADM_RBAC_USUARIO_REVOCAR','ADM_RBAC_PERFIL_CREAR','ADM_RBAC_PERFIL_EDITAR','ADM_RBAC_PERFIL_ESTADO');
-- Ensayo por defecto. Para aplicar, revisar una copia con COMMIT final y repetir completa.
-- Cliente debe detenerse al primer error; no continuar ni confirmar un prefijo fallido.
ROLLBACK;
