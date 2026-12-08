-- Bootstrap MANUAL, sobre tablas existentes. No ejecutar desde startup ni API.
-- MySQL 5.1+ / InnoDB; comprobar version y esquema en cada destino.
-- Cambiar solo parametros del destino. No hay IDs copiados de una base origen.
-- Cliente: detener al primer error y ROLLBACK. Ventana sin cambios RBAC concurrentes.
-- Ensayo por defecto. Para aplicar, revisar una COPIA con COMMIT final y repetirla completa.
-- Un COMMIT despues de este ensayo revertido no aplica sus cambios.

SET @rbac_base_esperada := 'REEMPLAZAR_BASE';
SET @rbac_operador_gestion_id := NULL;
-- Opcional: primer operador. No se asigna nadie mientras esta bandera sea 0.
SET @rbac_habilitar_primer_usuario := 0;
SET @rbac_primer_usuario_id := NULL;
SET @rbac_motivo_bootstrap := 'Habilitacion inicial autorizada de administracion RBAC';

SET @rbac_perfil_codigo := 'ADMIN_SEGURIDAD_RBAC';
SET @rbac_perfil_nombre := 'Administracion de seguridad RBAC';
SET @rbac_perfil_descripcion := 'Bootstrap restringido para gestionar permisos de perfiles; sin acceso documental implicito.';
SET @rbac_asignar_codigo := 'ADM_RBAC_ASIGNAR';
SET @rbac_revocar_codigo := 'ADM_RBAC_REVOCAR';
SET @rbac_asignar_nombre := 'Asignar permisos administrativos a perfiles';
SET @rbac_revocar_nombre := 'Revocar permisos administrativos de perfiles';
SET @rbac_asignar_descripcion := 'Autoriza asignar o reactivar permisos delegables de perfiles por la API RBAC.';
SET @rbac_revocar_descripcion := 'Autoriza revocar permisos delegables de perfiles por la API RBAC.';

-- Capacidades de lectura de SCRUM-504; no se conceden otras capacidades futuras.
SET @rbac_consultar_codigo := 'ADM_RBAC_CONSULTAR';
SET @rbac_auditoria_codigo := 'ADM_RBAC_AUDITORIA_CONSULTAR';
SET @rbac_consultar_nombre := 'Consultar administracion RBAC';
SET @rbac_auditoria_nombre := 'Consultar auditoria RBAC';
SET @rbac_consultar_descripcion := 'Capacidad reservada de gestion RBAC';
SET @rbac_auditoria_descripcion := 'Capacidad reservada de gestion RBAC';

START TRANSACTION;

-- Se permite conservar solo definiciones equivalentes activas. No sobrescribir
-- metadatos ni reactivar relaciones revocadas; el perfil admite solo estas cuatro capacidades.
SET @rbac_precondiciones_ok := IF(
    BINARY DATABASE() <=> BINARY @rbac_base_esperada
    AND @rbac_base_esperada <> 'REEMPLAZAR_BASE'
    AND @rbac_operador_gestion_id > 0
    AND @rbac_habilitar_primer_usuario IN (0,1)
    AND (SELECT COUNT(*) FROM information_schema.TABLES
         WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB'
         AND TABLE_NAME IN ('adm_perfil','adm_permiso','adm_perfil_permiso',
                            'adm_usuario_perfil','remit_dest_interno'))=5
    AND (SELECT COUNT(*) FROM remit_dest_interno
         WHERE id_Remit_Dest_Int=@rbac_operador_gestion_id)=1
    AND (
        NOT EXISTS (SELECT 1 FROM adm_perfil WHERE codigo=@rbac_perfil_codigo)
        OR (SELECT COUNT(*) FROM adm_perfil WHERE BINARY codigo=BINARY @rbac_perfil_codigo
            AND BINARY nombre=BINARY @rbac_perfil_nombre
            AND BINARY descripcion=BINARY @rbac_perfil_descripcion AND activo=1)=1
    )
    AND (
        NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo=@rbac_asignar_codigo)
        OR (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY @rbac_asignar_codigo
            AND BINARY nombre=BINARY @rbac_asignar_nombre
            AND BINARY descripcion=BINARY @rbac_asignar_descripcion
            AND BINARY modulo=BINARY 'ADMINISTRADOR' AND activo=1)=1
    )
    AND (
        NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo=@rbac_revocar_codigo)
        OR (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY @rbac_revocar_codigo
            AND BINARY nombre=BINARY @rbac_revocar_nombre
            AND BINARY descripcion=BINARY @rbac_revocar_descripcion
            AND BINARY modulo=BINARY 'ADMINISTRADOR' AND activo=1)=1
    )
    AND (
        NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo=@rbac_consultar_codigo)
        OR (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY @rbac_consultar_codigo
            AND BINARY nombre=BINARY @rbac_consultar_nombre
            AND BINARY descripcion=BINARY @rbac_consultar_descripcion
            AND BINARY modulo=BINARY 'ADMINISTRADOR' AND activo=1)=1
    )
    AND (
        NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo=@rbac_auditoria_codigo)
        OR (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY @rbac_auditoria_codigo
            AND BINARY nombre=BINARY @rbac_auditoria_nombre
            AND BINARY descripcion=BINARY @rbac_auditoria_descripcion
            AND BINARY modulo=BINARY 'ADMINISTRADOR' AND activo=1)=1
    )
    AND NOT EXISTS (
        SELECT 1 FROM adm_perfil_permiso pp
        JOIN adm_perfil p ON p.id_perfil=pp.id_perfil
        JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso
        WHERE p.codigo=@rbac_perfil_codigo
        AND (pe.codigo NOT IN (@rbac_asignar_codigo,@rbac_revocar_codigo,@rbac_consultar_codigo,@rbac_auditoria_codigo) OR pp.activo<>1)
    )
    AND (
        @rbac_habilitar_primer_usuario=0
        OR (
            @rbac_primer_usuario_id > 0
            AND CHAR_LENGTH(TRIM(@rbac_motivo_bootstrap)) BETWEEN 1 AND 250
            AND (SELECT COUNT(*) FROM remit_dest_interno
                 WHERE id_Remit_Dest_Int=@rbac_primer_usuario_id)=1
            AND NOT EXISTS (
                SELECT 1 FROM adm_usuario_perfil up JOIN adm_perfil p ON p.id_perfil=up.id_perfil
                WHERE up.id_Remit_Dest_Int=@rbac_primer_usuario_id
                AND p.codigo=@rbac_perfil_codigo AND up.activo<>1
            )
        )
    ),1,0);

SELECT DATABASE() AS base_actual, @rbac_base_esperada AS base_esperada,
       @rbac_precondiciones_ok AS precondiciones_ok;
-- precondiciones_ok=0 significa RECHAZADO, aunque el cliente no reporte error SQL.

INSERT INTO adm_permiso (codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT @rbac_asignar_codigo,@rbac_asignar_nombre,@rbac_asignar_descripcion,
       'ADMINISTRADOR',1,UTC_TIMESTAMP(),@rbac_operador_gestion_id
FROM DUAL WHERE @rbac_precondiciones_ok=1
AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo=@rbac_asignar_codigo);

INSERT INTO adm_permiso (codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT @rbac_revocar_codigo,@rbac_revocar_nombre,@rbac_revocar_descripcion,
       'ADMINISTRADOR',1,UTC_TIMESTAMP(),@rbac_operador_gestion_id
FROM DUAL WHERE @rbac_precondiciones_ok=1
AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo=@rbac_revocar_codigo);

INSERT INTO adm_permiso (codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT @rbac_consultar_codigo,@rbac_consultar_nombre,@rbac_consultar_descripcion,
       'ADMINISTRADOR',1,UTC_TIMESTAMP(),@rbac_operador_gestion_id
FROM DUAL WHERE @rbac_precondiciones_ok=1
AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo=@rbac_consultar_codigo);

INSERT INTO adm_permiso (codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT @rbac_auditoria_codigo,@rbac_auditoria_nombre,@rbac_auditoria_descripcion,
       'ADMINISTRADOR',1,UTC_TIMESTAMP(),@rbac_operador_gestion_id
FROM DUAL WHERE @rbac_precondiciones_ok=1
AND NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo=@rbac_auditoria_codigo);

INSERT INTO adm_perfil (codigo,nombre,descripcion,activo,creado_en,creado_por)
SELECT @rbac_perfil_codigo,@rbac_perfil_nombre,@rbac_perfil_descripcion,
       1,UTC_TIMESTAMP(),@rbac_operador_gestion_id
FROM DUAL WHERE @rbac_precondiciones_ok=1
AND NOT EXISTS (SELECT 1 FROM adm_perfil WHERE codigo=@rbac_perfil_codigo);

INSERT INTO adm_perfil_permiso (id_perfil,id_permiso,activo,asignado_en,asignado_por)
SELECT p.id_perfil,pe.id_permiso,1,UTC_TIMESTAMP(),@rbac_operador_gestion_id
FROM adm_perfil p JOIN adm_permiso pe
  ON pe.codigo IN (@rbac_asignar_codigo,@rbac_revocar_codigo,@rbac_consultar_codigo,@rbac_auditoria_codigo)
WHERE @rbac_precondiciones_ok=1 AND p.codigo=@rbac_perfil_codigo
AND NOT EXISTS (SELECT 1 FROM adm_perfil_permiso pp
                WHERE pp.id_perfil=p.id_perfil AND pp.id_permiso=pe.id_permiso);

-- Esta instruccion es bootstrap opcional de una PERSONA, no una API implementada.
INSERT INTO adm_usuario_perfil
    (id_Remit_Dest_Int,id_perfil,activo,asignado_en,asignado_por,motivo)
SELECT @rbac_primer_usuario_id,p.id_perfil,1,UTC_TIMESTAMP(),
       @rbac_operador_gestion_id,@rbac_motivo_bootstrap
FROM adm_perfil p
WHERE @rbac_precondiciones_ok=1 AND @rbac_habilitar_primer_usuario=1
AND p.codigo=@rbac_perfil_codigo
AND NOT EXISTS (SELECT 1 FROM adm_usuario_perfil up
                WHERE up.id_Remit_Dest_Int=@rbac_primer_usuario_id AND up.id_perfil=p.id_perfil);

-- Verificacion de definiciones y enlaces durante la misma transaccion.
SELECT p.codigo AS perfil,pe.codigo AS permiso,pp.activo,pp.asignado_por
FROM adm_perfil p JOIN adm_perfil_permiso pp ON pp.id_perfil=p.id_perfil
JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso
WHERE p.codigo=@rbac_perfil_codigo ORDER BY pe.codigo;
SELECT COUNT(*) AS miembros_activos_del_perfil
FROM adm_usuario_perfil up JOIN adm_perfil p ON p.id_perfil=up.id_perfil
WHERE p.codigo=@rbac_perfil_codigo AND up.activo=1;

-- Nuevo login requerido para emitir claims. Las politicas se aplican en el backend.
-- Este SQL no instala APIs, no crea menu y no concede acceso documental.
ROLLBACK;
