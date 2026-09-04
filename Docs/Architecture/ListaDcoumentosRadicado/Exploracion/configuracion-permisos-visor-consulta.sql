-- ============================================================
-- Implementacion de visor PDF para sourceModule CONSULTA
-- Motor objetivo: MySQL 5.1 / InnoDB
--
-- Politica:
--   - Default universal: solamente pdf.view.
--   - Perfil LECTOR: pdf.view + pdf.zoom.
--   - No se asigna el perfil masivamente a usuarios.
--   - Todo permiso no declarado queda denegado (fail-closed).
--
-- Prerrequisitos:
--   - Tablas ra_vis_per_* existentes.
--   - Catalogo ra_vis_per_permiso previamente poblado.
-- ============================================================

START TRANSACTION;

SET @p_codigo_impl := 'consulta';
SET @p_id_empresa := 0;
SET @p_codigo_perfil := 'LECTOR';

-- 1. Crear o actualizar la implementacion CONSULTA.
INSERT INTO ra_vis_per_implementacion
(
    codigo_impl,
    nombre_impl,
    descripcion,
    estado,
    id_empresa,
    fecha_creacion
)
VALUES
(
    @p_codigo_impl,
    'Consulta',
    'Visor PDF reutilizable en contexto de solo consulta',
    1,
    @p_id_empresa,
    NOW()
)
ON DUPLICATE KEY UPDATE
    id_impl = LAST_INSERT_ID(id_impl),
    nombre_impl = VALUES(nombre_impl),
    descripcion = VALUES(descripcion),
    estado = 1;

SET @p_id_impl := LAST_INSERT_ID();

-- Respaldo para drivers que no preserven LAST_INSERT_ID como se espera.
SELECT id_impl INTO @p_id_impl
FROM ra_vis_per_implementacion
WHERE codigo_impl = @p_codigo_impl
  AND id_empresa = @p_id_empresa
  AND estado = 1
LIMIT 1;

-- 2. Defaults universales de la implementacion.
-- Todo usuario autenticado obtiene solamente apertura del visor,
-- incluso si no tiene una asignacion en ra_vis_per_usuario_perfil.
INSERT INTO ra_vis_per_impl_perm_default
(
    id_impl,
    id_perm,
    permitido
)
SELECT
    @p_id_impl,
    p.id_perm,
    CASE
        WHEN p.codigo_perm = 'pdf.view' THEN 1
        ELSE 0
    END
FROM ra_vis_per_permiso p
WHERE p.estado = 1
ON DUPLICATE KEY UPDATE
    permitido = VALUES(permitido);

-- 3. Crear o actualizar el perfil LECTOR propio de CONSULTA.
-- Los perfiles pertenecen a una implementacion; no se reutiliza el id_perfil
-- LECTOR de workflow o gestion_correspondencia.
INSERT INTO ra_vis_per_perfil
(
    id_impl,
    codigo_perfil,
    nombre_perfil,
    descripcion,
    estado
)
VALUES
(
    @p_id_impl,
    @p_codigo_perfil,
    'Lector',
    'Solo lectura y navegacion basica para la implementacion consulta',
    1
)
ON DUPLICATE KEY UPDATE
    id_perfil = LAST_INSERT_ID(id_perfil),
    nombre_perfil = VALUES(nombre_perfil),
    descripcion = VALUES(descripcion),
    estado = 1;

SET @p_id_perfil := LAST_INSERT_ID();

SELECT id_perfil INTO @p_id_perfil
FROM ra_vis_per_perfil
WHERE id_impl = @p_id_impl
  AND codigo_perfil = @p_codigo_perfil
  AND estado = 1
LIMIT 1;

-- 4. Matriz completa del perfil LECTOR.
-- Se escriben tanto permisos permitidos como denegados para que la politica
-- permanezca explicita cuando se agreguen permisos al catalogo antes de
-- volver a ejecutar este seed.
INSERT INTO ra_vis_per_perfil_permiso
(
    id_perfil,
    id_perm,
    permitido
)
SELECT
    @p_id_perfil,
    p.id_perm,
    CASE
        WHEN p.codigo_perm IN ('pdf.view', 'pdf.zoom') THEN 1
        ELSE 0
    END
FROM ra_vis_per_permiso p
WHERE p.estado = 1
ON DUPLICATE KEY UPDATE
    permitido = VALUES(permitido);

COMMIT;

-- ============================================================
-- Verificacion posterior
-- ============================================================

SELECT
    i.id_impl,
    i.codigo_impl,
    i.nombre_impl,
    i.id_empresa,
    i.estado
FROM ra_vis_per_implementacion i
WHERE i.codigo_impl = @p_codigo_impl
  AND i.id_empresa = @p_id_empresa;

SELECT
    p.codigo_perm,
    d.permitido
FROM ra_vis_per_impl_perm_default d
INNER JOIN ra_vis_per_permiso p
    ON p.id_perm = d.id_perm
WHERE d.id_impl = @p_id_impl
ORDER BY p.codigo_perm;

SELECT
    pf.codigo_perfil,
    p.codigo_perm,
    pp.permitido
FROM ra_vis_per_perfil pf
INNER JOIN ra_vis_per_perfil_permiso pp
    ON pp.id_perfil = pf.id_perfil
INNER JOIN ra_vis_per_permiso p
    ON p.id_perm = pp.id_perm
WHERE pf.id_impl = @p_id_impl
  AND pf.codigo_perfil = @p_codigo_perfil
ORDER BY p.codigo_perm;

-- No se insertan registros en ra_vis_per_usuario_perfil.
-- Los defaults de implementacion cubren automaticamente usuarios actuales
-- y futuros. El perfil LECTOR queda disponible para asignaciones explicitas.

-- IMPORTANTE:
-- ra_vis_per_usuario_override tiene precedencia sobre perfil y defaults.
-- La garantia estricta de solo lectura debe completarse en backend mediante
-- una allowlist para codigo_impl = 'consulta' y bloqueos en APIs de mutacion.
