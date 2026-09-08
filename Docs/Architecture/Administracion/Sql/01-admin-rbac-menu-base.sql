-- Administracion - RBAC y menu base extensible.
-- Motor objetivo: MySQL/MariaDB compatible con el esquema legacy.
--
-- Objetivo:
--   1. No modificar remit_dest_interno salvo usar su PK como FK.
--   2. No romper /api/Menu/inicioMenu ni el shape RawMenuItem[].
--   3. Permitir que ra_menu_principal siga siendo la fuente de menu.
--   4. Agregar control declarativo menu -> permiso.
--   5. Emitir permisos como claims "perm" desde un modelo normalizado.
--
-- Tablas existentes integradas:
--   remit_dest_interno(id_Remit_Dest_Int)
--   ra_menu_principal(IdMenuPrincipal)

CREATE TABLE IF NOT EXISTS adm_perfil (
    id_perfil INT(10) UNSIGNED NOT NULL AUTO_INCREMENT,
    codigo VARCHAR(80) NOT NULL,
    nombre VARCHAR(120) NOT NULL,
    descripcion VARCHAR(250) DEFAULT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    creado_en DATETIME NOT NULL,
    creado_por INT(10) UNSIGNED DEFAULT NULL,
    actualizado_en DATETIME DEFAULT NULL,
    actualizado_por INT(10) UNSIGNED DEFAULT NULL,
    PRIMARY KEY (id_perfil),
    UNIQUE KEY ux_adm_perfil_codigo (codigo),
    KEY ix_adm_perfil_activo (activo),
    KEY ix_adm_perfil_creado_por (creado_por),
    KEY ix_adm_perfil_actualizado_por (actualizado_por),
    CONSTRAINT fk_adm_perfil_creado_por
        FOREIGN KEY (creado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int),
    CONSTRAINT fk_adm_perfil_actualizado_por
        FOREIGN KEY (actualizado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

CREATE TABLE IF NOT EXISTS adm_permiso (
    id_permiso INT(10) UNSIGNED NOT NULL AUTO_INCREMENT,
    codigo VARCHAR(120) NOT NULL,
    nombre VARCHAR(160) NOT NULL,
    descripcion VARCHAR(250) DEFAULT NULL,
    modulo VARCHAR(80) NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    creado_en DATETIME NOT NULL,
    creado_por INT(10) UNSIGNED DEFAULT NULL,
    actualizado_en DATETIME DEFAULT NULL,
    actualizado_por INT(10) UNSIGNED DEFAULT NULL,
    PRIMARY KEY (id_permiso),
    UNIQUE KEY ux_adm_permiso_codigo (codigo),
    KEY ix_adm_permiso_modulo (modulo),
    KEY ix_adm_permiso_activo (activo),
    KEY ix_adm_permiso_creado_por (creado_por),
    KEY ix_adm_permiso_actualizado_por (actualizado_por),
    CONSTRAINT fk_adm_permiso_creado_por
        FOREIGN KEY (creado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int),
    CONSTRAINT fk_adm_permiso_actualizado_por
        FOREIGN KEY (actualizado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

CREATE TABLE IF NOT EXISTS adm_usuario_perfil (
    id_Remit_Dest_Int INT(10) UNSIGNED NOT NULL,
    id_perfil INT(10) UNSIGNED NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    asignado_en DATETIME NOT NULL,
    asignado_por INT(10) UNSIGNED DEFAULT NULL,
    revocado_en DATETIME DEFAULT NULL,
    revocado_por INT(10) UNSIGNED DEFAULT NULL,
    motivo VARCHAR(250) DEFAULT NULL,
    PRIMARY KEY (id_Remit_Dest_Int, id_perfil),
    KEY ix_adm_usuario_perfil_perfil (id_perfil),
    KEY ix_adm_usuario_perfil_activo (activo),
    KEY ix_adm_usuario_perfil_asignado_por (asignado_por),
    KEY ix_adm_usuario_perfil_revocado_por (revocado_por),
    CONSTRAINT fk_adm_usuario_perfil_usuario
        FOREIGN KEY (id_Remit_Dest_Int)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int),
    CONSTRAINT fk_adm_usuario_perfil_perfil
        FOREIGN KEY (id_perfil)
        REFERENCES adm_perfil (id_perfil),
    CONSTRAINT fk_adm_usuario_perfil_asignado_por
        FOREIGN KEY (asignado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int),
    CONSTRAINT fk_adm_usuario_perfil_revocado_por
        FOREIGN KEY (revocado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

CREATE TABLE IF NOT EXISTS adm_perfil_permiso (
    id_perfil INT(10) UNSIGNED NOT NULL,
    id_permiso INT(10) UNSIGNED NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    asignado_en DATETIME NOT NULL,
    asignado_por INT(10) UNSIGNED DEFAULT NULL,
    PRIMARY KEY (id_perfil, id_permiso),
    KEY ix_adm_perfil_permiso_permiso (id_permiso),
    KEY ix_adm_perfil_permiso_activo (activo),
    KEY ix_adm_perfil_permiso_asignado_por (asignado_por),
    CONSTRAINT fk_adm_perfil_permiso_perfil
        FOREIGN KEY (id_perfil)
        REFERENCES adm_perfil (id_perfil),
    CONSTRAINT fk_adm_perfil_permiso_permiso
        FOREIGN KEY (id_permiso)
        REFERENCES adm_permiso (id_permiso),
    CONSTRAINT fk_adm_perfil_permiso_asignado_por
        FOREIGN KEY (asignado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

CREATE TABLE IF NOT EXISTS adm_menu_permiso (
    id_menu_principal INT(11) NOT NULL,
    id_permiso INT(10) UNSIGNED NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    creado_en DATETIME NOT NULL,
    creado_por INT(10) UNSIGNED DEFAULT NULL,
    PRIMARY KEY (id_menu_principal, id_permiso),
    KEY ix_adm_menu_permiso_permiso (id_permiso),
    KEY ix_adm_menu_permiso_activo (activo),
    KEY ix_adm_menu_permiso_creado_por (creado_por),
    CONSTRAINT fk_adm_menu_permiso_menu
        FOREIGN KEY (id_menu_principal)
        REFERENCES ra_menu_principal (IdMenuPrincipal),
    CONSTRAINT fk_adm_menu_permiso_permiso
        FOREIGN KEY (id_permiso)
        REFERENCES adm_permiso (id_permiso),
    CONSTRAINT fk_adm_menu_permiso_creado_por
        FOREIGN KEY (creado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Seeds base idempotentes.
-- No asignan usuarios automaticamente. La asignacion del usuario administrador
-- debe hacerse de forma controlada por ambiente.

INSERT INTO adm_perfil (codigo, nombre, descripcion, activo, creado_en)
SELECT 'ADMINISTRADOR',
       'Administrador',
       'Perfil administrador del sistema',
       1,
       NOW()
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM adm_perfil WHERE codigo = 'ADMINISTRADOR'
);

INSERT INTO adm_permiso (codigo, nombre, descripcion, modulo, activo, creado_en)
SELECT 'ADM_MENU_VER',
       'Ver modulo administrador',
       'Permite visualizar el modulo Administrador',
       'ADMINISTRADOR',
       1,
       NOW()
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo = 'ADM_MENU_VER');

INSERT INTO adm_permiso (codigo, nombre, descripcion, modulo, activo, creado_en)
SELECT 'ADM_CTX_HIST_CONSULTA',
       'Consultar Contexto Historico',
       'Permite consultar panel administrativo de Contexto Historico',
       'CONTEXTO_HISTORICO',
       1,
       NOW()
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo = 'ADM_CTX_HIST_CONSULTA');

INSERT INTO adm_permiso (codigo, nombre, descripcion, modulo, activo, creado_en)
SELECT 'ADM_CTX_HIST_CONFIG',
       'Consultar configuracion Contexto Historico',
       'Permite consultar configuracion efectiva OCR, Office, workers y storage',
       'CONTEXTO_HISTORICO',
       1,
       NOW()
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo = 'ADM_CTX_HIST_CONFIG');

INSERT INTO adm_permiso (codigo, nombre, descripcion, modulo, activo, creado_en)
SELECT 'ADM_CTX_HIST_AUDITORIA',
       'Auditar Contexto Historico',
       'Permite consultar snapshots, drift y auditoria de configuracion',
       'CONTEXTO_HISTORICO',
       1,
       NOW()
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo = 'ADM_CTX_HIST_AUDITORIA');

INSERT INTO adm_permiso (codigo, nombre, descripcion, modulo, activo, creado_en)
SELECT 'ADM_CTX_HIST_OPERAR',
       'Operar Contexto Historico',
       'Permite ejecutar operaciones administrativas controladas de Contexto Historico',
       'CONTEXTO_HISTORICO',
       1,
       NOW()
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM adm_permiso WHERE codigo = 'ADM_CTX_HIST_OPERAR');

INSERT INTO adm_permiso (codigo, nombre, descripcion, modulo, activo, creado_en)
SELECT 'ADM_TERCEROS_HOMONIMIA_CONSULTA',
       'Consultar indice de homonimia de terceros',
       'Permite consultar estado, diagnostico y progreso del indice de homonimia',
       'TERCEROS_HOMONIMIA',
       1,
       NOW()
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM adm_permiso
    WHERE codigo = 'ADM_TERCEROS_HOMONIMIA_CONSULTA'
);

INSERT INTO adm_permiso (codigo, nombre, descripcion, modulo, activo, creado_en)
SELECT 'ADM_TERCEROS_HOMONIMIA_OPERAR',
       'Operar indice de homonimia de terceros',
       'Permite iniciar y reanudar procesos administrativos del indice de homonimia',
       'TERCEROS_HOMONIMIA',
       1,
       NOW()
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM adm_permiso
    WHERE codigo = 'ADM_TERCEROS_HOMONIMIA_OPERAR'
);

-- Asignar permisos base al perfil ADMINISTRADOR.
INSERT INTO adm_perfil_permiso (id_perfil, id_permiso, activo, asignado_en)
SELECT p.id_perfil, pe.id_permiso, 1, NOW()
FROM adm_perfil p
JOIN adm_permiso pe ON pe.codigo IN (
    'ADM_MENU_VER',
    'ADM_CTX_HIST_CONSULTA',
    'ADM_CTX_HIST_CONFIG',
    'ADM_CTX_HIST_AUDITORIA',
    'ADM_CTX_HIST_OPERAR',
    'ADM_TERCEROS_HOMONIMIA_CONSULTA',
    'ADM_TERCEROS_HOMONIMIA_OPERAR'
)
WHERE p.codigo = 'ADMINISTRADOR'
  AND NOT EXISTS (
      SELECT 1
      FROM adm_perfil_permiso pp
      WHERE pp.id_perfil = p.id_perfil
        AND pp.id_permiso = pe.id_permiso
  );

-- Menu base y opciones iniciales: Contexto Historico y Homonimia de terceros.
-- Ajustar IDs si el ambiente reserva otro rango.
-- El script evita duplicar por ValueNode.

SET @ADM_MENU_ID := 900000;
SET @ADM_CTX_HIST_MENU_ID := 900001;
SET @ADM_TERCEROS_MENU_ID := 900002;
SET @ADM_TERCEROS_HOMONIMIA_MENU_ID := 900003;

INSERT INTO ra_menu_principal (
    IdMenuPrincipal,
    NombreModulo,
    ValueNode,
    ToltipNode,
    UrlNode,
    PageName,
    VisibleNode,
    NodoPlantillaRadicado,
    TipoPlantilla,
    IdPlantilla,
    UrlExterna,
    UrlContent,
    ValueContent,
    ValueCard,
    ValueCardConten,
    TIpoModulo,
    AcesoDirecto,
    IdPadre,
    Orden,
    Icono
)
SELECT @ADM_MENU_ID,
       'Administrador',
       'ADM-PR-00',
       'Administracion del sistema',
       '',
       '',
       1,
       '',
       '',
       0,
       '',
       '',
       '',
       '',
       '',
       'ADM',
       0,
       0,
       90,
       'fa-solid fa-shield-halved'
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM ra_menu_principal WHERE ValueNode = 'ADM-PR-00'
);

INSERT INTO ra_menu_principal (
    IdMenuPrincipal,
    NombreModulo,
    ValueNode,
    ToltipNode,
    UrlNode,
    PageName,
    VisibleNode,
    NodoPlantillaRadicado,
    TipoPlantilla,
    IdPlantilla,
    UrlExterna,
    UrlContent,
    ValueContent,
    ValueCard,
    ValueCardConten,
    TIpoModulo,
    AcesoDirecto,
    IdPadre,
    Orden,
    Icono
)
SELECT @ADM_CTX_HIST_MENU_ID,
       'Contexto Historico',
       'ADM-CTX-HIST-01',
       'Administracion y auditoria de Contexto Historico',
       '/dashboard/administrador/contexto-historico',
       '',
       1,
       '',
       '',
       0,
       '',
       '',
       '',
       'ADM-CTX-HIST-01_card_boton',
       '',
       'ADM',
       1,
       COALESCE(
           (SELECT parent.IdMenuPrincipal
            FROM ra_menu_principal parent
            WHERE parent.ValueNode = 'ADM-PR-00'
            LIMIT 1),
           @ADM_MENU_ID
       ),
       1,
       'fa-solid fa-clock-rotate-left'
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM ra_menu_principal WHERE ValueNode = 'ADM-CTX-HIST-01'
);

INSERT INTO ra_menu_principal (
    IdMenuPrincipal,
    NombreModulo,
    ValueNode,
    ToltipNode,
    UrlNode,
    PageName,
    VisibleNode,
    NodoPlantillaRadicado,
    TipoPlantilla,
    IdPlantilla,
    UrlExterna,
    UrlContent,
    ValueContent,
    ValueCard,
    ValueCardConten,
    TIpoModulo,
    AcesoDirecto,
    IdPadre,
    Orden,
    Icono
)
SELECT @ADM_TERCEROS_MENU_ID,
       'Terceros',
       'ADM-TER-01',
       'Administracion de terceros',
       '',
       '',
       1,
       '',
       '',
       0,
       '',
       '',
       '',
       '',
       '',
       'ADM',
       0,
       COALESCE(
           (SELECT parent.IdMenuPrincipal
            FROM ra_menu_principal parent
            WHERE parent.ValueNode = 'ADM-PR-00'
            LIMIT 1),
           @ADM_MENU_ID
       ),
       2,
       'fa-solid fa-users'
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM ra_menu_principal WHERE ValueNode = 'ADM-TER-01'
);

INSERT INTO ra_menu_principal (
    IdMenuPrincipal,
    NombreModulo,
    ValueNode,
    ToltipNode,
    UrlNode,
    PageName,
    VisibleNode,
    NodoPlantillaRadicado,
    TipoPlantilla,
    IdPlantilla,
    UrlExterna,
    UrlContent,
    ValueContent,
    ValueCard,
    ValueCardConten,
    TIpoModulo,
    AcesoDirecto,
    IdPadre,
    Orden,
    Icono
)
SELECT @ADM_TERCEROS_HOMONIMIA_MENU_ID,
       'Indice de homonimia',
       'ADM-TER-HOM-01',
       'Administracion del indice de homonimia de terceros',
       '/dashboard/administrador/terceros/homonimia',
       '',
       1,
       '',
       '',
       0,
       '',
       '',
       '',
       'ADM-TER-HOM-01_card_boton',
       '',
       'ADM',
       1,
       COALESCE(
           (SELECT parent.IdMenuPrincipal
            FROM ra_menu_principal parent
            WHERE parent.ValueNode = 'ADM-TER-01'
            LIMIT 1),
           @ADM_TERCEROS_MENU_ID
       ),
       1,
       'fa-solid fa-building-circle-check'
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM ra_menu_principal WHERE ValueNode = 'ADM-TER-HOM-01'
);

-- Asociar permisos al menu.
INSERT INTO adm_menu_permiso (id_menu_principal, id_permiso, activo, creado_en)
SELECT m.IdMenuPrincipal, p.id_permiso, 1, NOW()
FROM ra_menu_principal m
JOIN adm_permiso p ON p.codigo = 'ADM_MENU_VER'
WHERE m.ValueNode = 'ADM-PR-00'
  AND NOT EXISTS (
      SELECT 1
      FROM adm_menu_permiso mp
      WHERE mp.id_menu_principal = m.IdMenuPrincipal
        AND mp.id_permiso = p.id_permiso
  );

INSERT INTO adm_menu_permiso (id_menu_principal, id_permiso, activo, creado_en)
SELECT m.IdMenuPrincipal, p.id_permiso, 1, NOW()
FROM ra_menu_principal m
JOIN adm_permiso p ON p.codigo = 'ADM_CTX_HIST_CONSULTA'
WHERE m.ValueNode = 'ADM-CTX-HIST-01'
  AND NOT EXISTS (
      SELECT 1
      FROM adm_menu_permiso mp
      WHERE mp.id_menu_principal = m.IdMenuPrincipal
        AND mp.id_permiso = p.id_permiso
  );

INSERT INTO adm_menu_permiso (id_menu_principal, id_permiso, activo, creado_en)
SELECT m.IdMenuPrincipal, p.id_permiso, 1, NOW()
FROM ra_menu_principal m
JOIN adm_permiso p ON p.codigo = 'ADM_TERCEROS_HOMONIMIA_CONSULTA'
WHERE m.ValueNode IN ('ADM-TER-01', 'ADM-TER-HOM-01')
  AND NOT EXISTS (
      SELECT 1
      FROM adm_menu_permiso mp
      WHERE mp.id_menu_principal = m.IdMenuPrincipal
        AND mp.id_permiso = p.id_permiso
  );

-- Verificacion.
SELECT codigo, nombre, activo
FROM adm_perfil
WHERE codigo = 'ADMINISTRADOR';

SELECT codigo, modulo, activo
FROM adm_permiso
WHERE codigo IN (
    'ADM_MENU_VER',
    'ADM_CTX_HIST_CONSULTA',
    'ADM_CTX_HIST_CONFIG',
    'ADM_CTX_HIST_AUDITORIA',
    'ADM_CTX_HIST_OPERAR',
    'ADM_TERCEROS_HOMONIMIA_CONSULTA',
    'ADM_TERCEROS_HOMONIMIA_OPERAR'
)
ORDER BY codigo;

SELECT IdMenuPrincipal, NombreModulo, ValueNode, UrlNode, IdPadre, VisibleNode, AcesoDirecto, TIpoModulo
FROM ra_menu_principal
WHERE ValueNode IN ('ADM-PR-00', 'ADM-CTX-HIST-01', 'ADM-TER-01', 'ADM-TER-HOM-01')
ORDER BY IdMenuPrincipal;

SELECT m.ValueNode, p.codigo AS permiso
FROM adm_menu_permiso mp
JOIN ra_menu_principal m ON m.IdMenuPrincipal = mp.id_menu_principal
JOIN adm_permiso p ON p.id_permiso = mp.id_permiso
WHERE m.ValueNode IN ('ADM-PR-00', 'ADM-CTX-HIST-01', 'ADM-TER-01', 'ADM-TER-HOM-01')
ORDER BY m.ValueNode, p.codigo;

-- Asignacion controlada de usuario administrador.
-- Reemplazar <ID_USUARIO_GESTION_ADMIN> por remit_dest_interno.id_Remit_Dest_Int.
-- Despues de asignar, cerrar sesion y hacer login nuevo para emitir claims actualizados.
--
-- INSERT INTO adm_usuario_perfil (id_Remit_Dest_Int, id_perfil, activo, asignado_en, motivo)
-- SELECT <ID_USUARIO_GESTION_ADMIN>, p.id_perfil, 1, NOW(), 'Habilitacion modulo Administrador'
-- FROM adm_perfil p
-- WHERE p.codigo = 'ADMINISTRADOR'
--   AND NOT EXISTS (
--       SELECT 1
--       FROM adm_usuario_perfil up
--       WHERE up.id_Remit_Dest_Int = <ID_USUARIO_GESTION_ADMIN>
--         AND up.id_perfil = p.id_perfil
--   );
