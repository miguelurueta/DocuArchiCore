-- VERIFICACION AUTONOMA: puede ejecutarse en una conexion nueva; no modifica datos.
-- Configure en ESTE archivo los mismos valores de personas usados al aplicar.
-- No acredita login ni pantalla React. HTTP sigue comparando el plan original y puede informar divergencia.
-- CONFIGURACION EDITABLE: ajustar estos dos SET antes de ejecutar ESTE archivo completo.
-- Responsable: autor de nuevas auditorias; no es el usuario de conexion MySQL.
-- Destinatario: solo para una asignacion ya solicitada; en otro caso conservar NULL.
SET @responsable_id := 101;
SET @usuario_destinatario_id := NULL;
SELECT @responsable_id AS responsable_configurado,@usuario_destinatario_id AS destinatario_configurado;
SELECT clave_idempotencia,perfil_codigo,permiso_codigo,operacion,estado_anterior,estado_actual,request_id,id_actor FROM adm_rbac_evento WHERE clave_idempotencia='cd74c37b-6ef2-4c38-ada2-a958ad2a384f';
SELECT id_perfil,codigo,nombre,activo,creado_por FROM adm_perfil WHERE BINARY codigo <=> BINARY 'QA_AUTONOMO';
SELECT p.codigo AS perfil,pe.codigo AS permiso,pp.activo,pp.asignado_por FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE BINARY p.codigo <=> BINARY 'QA_AUTONOMO';
SELECT codigo,activo,creado_por FROM adm_permiso WHERE BINARY codigo <=> BINARY 'ADM_MENU_VER';