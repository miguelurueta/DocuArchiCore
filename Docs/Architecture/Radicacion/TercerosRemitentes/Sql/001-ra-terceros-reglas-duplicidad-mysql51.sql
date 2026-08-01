-- Reglas configurables de duplicidad para terceros/remitentes dinamicos.
-- Motor validado en ambiente local: MySQL 5.1.37-community.
-- Compatible con MySQL 5.1: no usa JSON nativo, CHECK, CTE, columnas generadas
-- ni ADD COLUMN IF NOT EXISTS.
--
-- Acoplamiento real:
--   plantilla_validacion.Id_Plantilla_Validacion
--   campos_plantilla_validacion.Id_campo_Plantilla
--   campos_plantilla_validacion.Unico_campo = 1
--
-- Regla de alcance:
--   Las reglas de duplicidad bloqueante se configuran sobre campos dinamicos
--   marcados como unicos. No se hardcodean nombres fisicos como IDENTIFICACION
--   o Nombre_Remitente.

CREATE TABLE IF NOT EXISTS ra_tercero_duplicidad_normalizador (
  codigo_normalizador VARCHAR(60) NOT NULL,
  nombre_normalizador VARCHAR(160) NOT NULL,
  descripcion VARCHAR(500) NULL,
  activo INT(10) UNSIGNED NOT NULL DEFAULT 1,
  fecha_creacion DATETIME NOT NULL,
  PRIMARY KEY (codigo_normalizador)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

CREATE TABLE IF NOT EXISTS ra_tercero_duplicidad_comparador (
  codigo_comparador VARCHAR(60) NOT NULL,
  nombre_comparador VARCHAR(160) NOT NULL,
  descripcion VARCHAR(500) NULL,
  activo INT(10) UNSIGNED NOT NULL DEFAULT 1,
  fecha_creacion DATETIME NOT NULL,
  PRIMARY KEY (codigo_comparador)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

CREATE TABLE IF NOT EXISTS ra_tercero_regla_duplicidad (
  id_regla_duplicidad INT(10) UNSIGNED NOT NULL AUTO_INCREMENT,
  plantilla_validacion_id_plantilla_validacion INT(10) UNSIGNED NOT NULL,
  codigo_regla VARCHAR(120) NOT NULL,
  nombre_regla VARCHAR(180) NOT NULL,
  tipo_regla VARCHAR(30) NOT NULL DEFAULT 'SIMPLE',
  accion VARCHAR(40) NOT NULL DEFAULT 'BLOQUEAR',
  prioridad INT(10) UNSIGNED NOT NULL DEFAULT 100,
  umbral_score DECIMAL(6,2) NULL,
  evaluar_creacion INT(10) UNSIGNED NOT NULL DEFAULT 1,
  evaluar_edicion INT(10) UNSIGNED NOT NULL DEFAULT 1,
  activo INT(10) UNSIGNED NOT NULL DEFAULT 1,
  mensaje_usuario VARCHAR(500) NULL,
  usuario_creacion VARCHAR(80) NULL,
  fecha_creacion DATETIME NOT NULL,
  usuario_modificacion VARCHAR(80) NULL,
  fecha_modificacion DATETIME NULL,
  PRIMARY KEY (id_regla_duplicidad),
  UNIQUE KEY ux_ra_ter_reg_dup_plantilla_codigo (
    plantilla_validacion_id_plantilla_validacion,
    codigo_regla
  ),
  KEY ix_ra_ter_reg_dup_plantilla_activo (
    plantilla_validacion_id_plantilla_validacion,
    activo
  ),
  KEY ix_ra_ter_reg_dup_tipo_accion (
    tipo_regla,
    accion
  ),
  CONSTRAINT fk_ra_ter_reg_dup_plantilla
    FOREIGN KEY (plantilla_validacion_id_plantilla_validacion)
    REFERENCES plantilla_validacion (Id_Plantilla_Validacion)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

CREATE TABLE IF NOT EXISTS ra_tercero_regla_duplicidad_campo (
  id_regla_duplicidad_campo INT(10) UNSIGNED NOT NULL AUTO_INCREMENT,
  id_regla_duplicidad INT(10) UNSIGNED NOT NULL,
  id_campo_plantilla INT(10) UNSIGNED NOT NULL,
  rol_campo VARCHAR(50) NOT NULL,
  codigo_normalizador VARCHAR(60) NOT NULL,
  codigo_comparador VARCHAR(60) NOT NULL,
  peso DECIMAL(6,2) NOT NULL DEFAULT 100.00,
  orden_llave INT(10) UNSIGNED NOT NULL DEFAULT 1,
  obligatorio_para_regla INT(10) UNSIGNED NOT NULL DEFAULT 1,
  requiere_unico_campo INT(10) UNSIGNED NOT NULL DEFAULT 1,
  activo INT(10) UNSIGNED NOT NULL DEFAULT 1,
  fecha_creacion DATETIME NOT NULL,
  fecha_modificacion DATETIME NULL,
  PRIMARY KEY (id_regla_duplicidad_campo),
  UNIQUE KEY ux_ra_ter_reg_dup_campo_orden (
    id_regla_duplicidad,
    orden_llave
  ),
  KEY ix_ra_ter_reg_dup_campo_regla (
    id_regla_duplicidad,
    activo
  ),
  KEY ix_ra_ter_reg_dup_campo_campo (
    id_campo_plantilla
  ),
  KEY ix_ra_ter_reg_dup_campo_norm (
    codigo_normalizador
  ),
  KEY ix_ra_ter_reg_dup_campo_comp (
    codigo_comparador
  ),
  CONSTRAINT fk_ra_ter_reg_dup_campo_regla
    FOREIGN KEY (id_regla_duplicidad)
    REFERENCES ra_tercero_regla_duplicidad (id_regla_duplicidad)
    ON DELETE CASCADE,
  CONSTRAINT fk_ra_ter_reg_dup_campo_campo
    FOREIGN KEY (id_campo_plantilla)
    REFERENCES campos_plantilla_validacion (Id_campo_Plantilla),
  CONSTRAINT fk_ra_ter_reg_dup_campo_norm
    FOREIGN KEY (codigo_normalizador)
    REFERENCES ra_tercero_duplicidad_normalizador (codigo_normalizador),
  CONSTRAINT fk_ra_ter_reg_dup_campo_comp
    FOREIGN KEY (codigo_comparador)
    REFERENCES ra_tercero_duplicidad_comparador (codigo_comparador)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Catalogos base. Se insertan de forma idempotente para permitir reejecucion.

INSERT INTO ra_tercero_duplicidad_normalizador (
  codigo_normalizador,
  nombre_normalizador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'TEXTO_BASICO', 'Texto basico', 'Trim, mayusculas, limpieza de espacios y caracteres no significativos.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_normalizador WHERE codigo_normalizador = 'TEXTO_BASICO'
);

INSERT INTO ra_tercero_duplicidad_normalizador (
  codigo_normalizador,
  nombre_normalizador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'DOCUMENTO_COLOMBIA', 'Documento Colombia', 'Remueve prefijos, puntos, guiones y espacios para comparar identificaciones.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_normalizador WHERE codigo_normalizador = 'DOCUMENTO_COLOMBIA'
);

INSERT INTO ra_tercero_duplicidad_normalizador (
  codigo_normalizador,
  nombre_normalizador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'NIT_BASE_DV', 'NIT base y digito de verificacion', 'Compara NIT por numero base aunque varie formato o digito de verificacion.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_normalizador WHERE codigo_normalizador = 'NIT_BASE_DV'
);

INSERT INTO ra_tercero_duplicidad_normalizador (
  codigo_normalizador,
  nombre_normalizador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'NOMBRE_TERCERO', 'Nombre de tercero', 'Normaliza razon social o nombre: trim, mayusculas, tildes, puntuacion y espacios.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_normalizador WHERE codigo_normalizador = 'NOMBRE_TERCERO'
);

INSERT INTO ra_tercero_duplicidad_normalizador (
  codigo_normalizador,
  nombre_normalizador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'NOMBRE_SIN_SUFIJO_JURIDICO', 'Nombre sin sufijo juridico', 'Normaliza nombre removiendo sufijos como SA, SAS, LTDA, ESP cuando aplique.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_normalizador WHERE codigo_normalizador = 'NOMBRE_SIN_SUFIJO_JURIDICO'
);

INSERT INTO ra_tercero_duplicidad_normalizador (
  codigo_normalizador,
  nombre_normalizador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'EMAIL', 'Correo electronico', 'Trim y minusculas para correo electronico.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_normalizador WHERE codigo_normalizador = 'EMAIL'
);

INSERT INTO ra_tercero_duplicidad_comparador (
  codigo_comparador,
  nombre_comparador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'EXACTO_NORMALIZADO', 'Exacto normalizado', 'Compara igualdad exacta despues de aplicar normalizador.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_comparador WHERE codigo_comparador = 'EXACTO_NORMALIZADO'
);

INSERT INTO ra_tercero_duplicidad_comparador (
  codigo_comparador,
  nombre_comparador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'BASE_IGUAL', 'Base igual', 'Compara componente base normalizado, util para NIT con o sin digito de verificacion.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_comparador WHERE codigo_comparador = 'BASE_IGUAL'
);

INSERT INTO ra_tercero_duplicidad_comparador (
  codigo_comparador,
  nombre_comparador,
  descripcion,
  activo,
  fecha_creacion
)
SELECT 'TOKENS', 'Coincidencia por tokens', 'Compara palabras relevantes sin depender del orden exacto.', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_tercero_duplicidad_comparador WHERE codigo_comparador = 'TOKENS'
);

-- Seed base desde la metadata real.
-- Solo crea reglas para campos dinamicos con Unico_campo = 1.

INSERT INTO ra_tercero_regla_duplicidad (
  plantilla_validacion_id_plantilla_validacion,
  codigo_regla,
  nombre_regla,
  tipo_regla,
  accion,
  prioridad,
  umbral_score,
  evaluar_creacion,
  evaluar_edicion,
  activo,
  mensaje_usuario,
  usuario_creacion,
  fecha_creacion
)
SELECT
  cpv.Plantilla_Validacion_Id_Plantilla_Validacion,
  CONCAT('UNQ_CAMPO_', cpv.Id_campo_Plantilla, '_NORMALIZADO'),
  CONCAT('Unicidad normalizada campo ', cpv.Nombre_Campo),
  'SIMPLE',
  CASE
    WHEN cpv.Campo_nombre_pqr = 1 THEN 'ADVERTIR'
    ELSE 'BLOQUEAR'
  END,
  CASE
    WHEN cpv.Campo_Iidenti_pqr = 1 THEN 10
    WHEN cpv.Campo_nombre_pqr = 1 THEN 30
    ELSE 100
  END,
  CASE
    WHEN cpv.Campo_nombre_pqr = 1 THEN 70.00
    ELSE 100.00
  END,
  1,
  1,
  1,
  CASE
    WHEN cpv.Campo_Iidenti_pqr = 1 THEN 'Ya existe un tercero con una identificacion equivalente.'
    WHEN cpv.Campo_nombre_pqr = 1 THEN 'Existe un tercero con un nombre equivalente. Revise el candidato antes de crear.'
    ELSE 'Ya existe un tercero con un valor equivalente en un campo unico.'
  END,
  'SQL_BASE',
  NOW()
FROM campos_plantilla_validacion cpv
WHERE cpv.Unico_campo = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad r
    WHERE r.plantilla_validacion_id_plantilla_validacion = cpv.Plantilla_Validacion_Id_Plantilla_Validacion
      AND r.codigo_regla = CONCAT('UNQ_CAMPO_', cpv.Id_campo_Plantilla, '_NORMALIZADO')
  );

INSERT INTO ra_tercero_regla_duplicidad_campo (
  id_regla_duplicidad,
  id_campo_plantilla,
  rol_campo,
  codigo_normalizador,
  codigo_comparador,
  peso,
  orden_llave,
  obligatorio_para_regla,
  requiere_unico_campo,
  activo,
  fecha_creacion
)
SELECT
  r.id_regla_duplicidad,
  cpv.Id_campo_Plantilla,
  CASE
    WHEN cpv.Campo_Iidenti_pqr = 1 THEN 'IDENTIFICACION'
    WHEN cpv.Campo_nombre_pqr = 1 THEN 'NOMBRE'
    WHEN cpv.Campo_correo_electrnico_pqr = 1 THEN 'CORREO'
    ELSE 'CAMPO_UNICO'
  END,
  CASE
    WHEN cpv.Campo_Iidenti_pqr = 1 THEN 'DOCUMENTO_COLOMBIA'
    WHEN cpv.Campo_nombre_pqr = 1 THEN 'NOMBRE_TERCERO'
    WHEN cpv.Campo_correo_electrnico_pqr = 1 THEN 'EMAIL'
    ELSE 'TEXTO_BASICO'
  END,
  'EXACTO_NORMALIZADO',
  CASE
    WHEN cpv.Campo_Iidenti_pqr = 1 THEN 100.00
    WHEN cpv.Campo_nombre_pqr = 1 THEN 70.00
    ELSE 100.00
  END,
  1,
  1,
  1,
  1,
  NOW()
FROM campos_plantilla_validacion cpv
INNER JOIN ra_tercero_regla_duplicidad r
  ON r.plantilla_validacion_id_plantilla_validacion = cpv.Plantilla_Validacion_Id_Plantilla_Validacion
 AND r.codigo_regla = CONCAT('UNQ_CAMPO_', cpv.Id_campo_Plantilla, '_NORMALIZADO')
WHERE cpv.Unico_campo = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad_campo rc
    WHERE rc.id_regla_duplicidad = r.id_regla_duplicidad
      AND rc.orden_llave = 1
  );

-- Regla compuesta base: Nombre unico + Identificacion unica en la misma plantilla.
-- No depende de Nombre_Campo fisico; usa Campo_nombre_pqr y Campo_Iidenti_pqr.

INSERT INTO ra_tercero_regla_duplicidad (
  plantilla_validacion_id_plantilla_validacion,
  codigo_regla,
  nombre_regla,
  tipo_regla,
  accion,
  prioridad,
  umbral_score,
  evaluar_creacion,
  evaluar_edicion,
  activo,
  mensaje_usuario,
  usuario_creacion,
  fecha_creacion
)
SELECT DISTINCT
  n.Plantilla_Validacion_Id_Plantilla_Validacion,
  'UNQ_NOMBRE_IDENTIFICACION_NORMALIZADA',
  'Unicidad compuesta nombre e identificacion normalizada',
  'COMPUESTA',
  'BLOQUEAR',
  20,
  160.00,
  1,
  1,
  1,
  'Ya existe un tercero con nombre e identificacion equivalentes.',
  'SQL_BASE',
  NOW()
FROM campos_plantilla_validacion n
INNER JOIN campos_plantilla_validacion i
  ON i.Plantilla_Validacion_Id_Plantilla_Validacion = n.Plantilla_Validacion_Id_Plantilla_Validacion
WHERE n.Unico_campo = 1
  AND i.Unico_campo = 1
  AND n.Campo_nombre_pqr = 1
  AND i.Campo_Iidenti_pqr = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad r
    WHERE r.plantilla_validacion_id_plantilla_validacion = n.Plantilla_Validacion_Id_Plantilla_Validacion
      AND r.codigo_regla = 'UNQ_NOMBRE_IDENTIFICACION_NORMALIZADA'
  );

INSERT INTO ra_tercero_regla_duplicidad_campo (
  id_regla_duplicidad,
  id_campo_plantilla,
  rol_campo,
  codigo_normalizador,
  codigo_comparador,
  peso,
  orden_llave,
  obligatorio_para_regla,
  requiere_unico_campo,
  activo,
  fecha_creacion
)
SELECT
  r.id_regla_duplicidad,
  n.Id_campo_Plantilla,
  'NOMBRE',
  'NOMBRE_SIN_SUFIJO_JURIDICO',
  'EXACTO_NORMALIZADO',
  60.00,
  1,
  1,
  1,
  1,
  NOW()
FROM ra_tercero_regla_duplicidad r
INNER JOIN campos_plantilla_validacion n
  ON n.Plantilla_Validacion_Id_Plantilla_Validacion = r.plantilla_validacion_id_plantilla_validacion
WHERE r.codigo_regla = 'UNQ_NOMBRE_IDENTIFICACION_NORMALIZADA'
  AND n.Unico_campo = 1
  AND n.Campo_nombre_pqr = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad_campo rc
    WHERE rc.id_regla_duplicidad = r.id_regla_duplicidad
      AND rc.orden_llave = 1
  );

INSERT INTO ra_tercero_regla_duplicidad_campo (
  id_regla_duplicidad,
  id_campo_plantilla,
  rol_campo,
  codigo_normalizador,
  codigo_comparador,
  peso,
  orden_llave,
  obligatorio_para_regla,
  requiere_unico_campo,
  activo,
  fecha_creacion
)
SELECT
  r.id_regla_duplicidad,
  i.Id_campo_Plantilla,
  'IDENTIFICACION',
  'NIT_BASE_DV',
  'BASE_IGUAL',
  100.00,
  2,
  1,
  1,
  1,
  NOW()
FROM ra_tercero_regla_duplicidad r
INNER JOIN campos_plantilla_validacion i
  ON i.Plantilla_Validacion_Id_Plantilla_Validacion = r.plantilla_validacion_id_plantilla_validacion
WHERE r.codigo_regla = 'UNQ_NOMBRE_IDENTIFICACION_NORMALIZADA'
  AND i.Unico_campo = 1
  AND i.Campo_Iidenti_pqr = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad_campo rc
    WHERE rc.id_regla_duplicidad = r.id_regla_duplicidad
      AND rc.orden_llave = 2
  );

-- Validacion posterior esperada.
SELECT
  r.id_regla_duplicidad,
  r.plantilla_validacion_id_plantilla_validacion,
  pv.Nombre_Plantilla,
  r.codigo_regla,
  r.tipo_regla,
  r.accion,
  r.activo
FROM ra_tercero_regla_duplicidad r
INNER JOIN plantilla_validacion pv
  ON pv.Id_Plantilla_Validacion = r.plantilla_validacion_id_plantilla_validacion
ORDER BY r.plantilla_validacion_id_plantilla_validacion, r.prioridad, r.codigo_regla;

SELECT
  r.codigo_regla,
  rc.orden_llave,
  cpv.Nombre_Campo,
  cpv.Unico_campo,
  rc.rol_campo,
  rc.codigo_normalizador,
  rc.codigo_comparador,
  rc.peso
FROM ra_tercero_regla_duplicidad r
INNER JOIN ra_tercero_regla_duplicidad_campo rc
  ON rc.id_regla_duplicidad = r.id_regla_duplicidad
INNER JOIN campos_plantilla_validacion cpv
  ON cpv.Id_campo_Plantilla = rc.id_campo_plantilla
ORDER BY r.plantilla_validacion_id_plantilla_validacion, r.prioridad, r.codigo_regla, rc.orden_llave;

-- Rollback manual, ejecutar solo si se confirma que ninguna implementacion depende de estas tablas:
-- DROP TABLE IF EXISTS ra_tercero_regla_duplicidad_campo;
-- DROP TABLE IF EXISTS ra_tercero_regla_duplicidad;
-- DROP TABLE IF EXISTS ra_tercero_duplicidad_comparador;
-- DROP TABLE IF EXISTS ra_tercero_duplicidad_normalizador;

-- =====================================================================
-- APARTADO COMPLEMENTARIO: HOMONIMIA EMPRESARIAL REVISABLE
-- =====================================================================
-- Regla generica para detectar nombres empresariales equivalentes
-- ignorando sufijos juridicos como SA, SAS, LTDA y ESP.
--
-- Esta regla NO depende de nombres fisicos como Nombre_Remitente ni de
-- valores concretos como EMSA. Se aplica a cualquier plantilla que tenga
-- un campo de nombre marcado como Campo_nombre_pqr = 1 y Unico_campo = 1.
--
-- Accion esperada:
--   PERMITIR_CON_CONFIRMACION
--
-- Nota operativa:
--   Requiere soporte backend para tratar esta accion como revision
--   confirmable por el usuario. Sin ese soporte, el motor actual la
--   puede devolver como conflicto de candidato a revision.

INSERT INTO ra_tercero_regla_duplicidad (
  plantilla_validacion_id_plantilla_validacion,
  codigo_regla,
  nombre_regla,
  tipo_regla,
  accion,
  prioridad,
  umbral_score,
  evaluar_creacion,
  evaluar_edicion,
  activo,
  mensaje_usuario,
  usuario_creacion,
  fecha_creacion
)
SELECT
  cpv.Plantilla_Validacion_Id_Plantilla_Validacion,
  'HOMONIMIA_NOMBRE_EMPRESARIAL',
  'Homonimia empresarial por nombre sin sufijo juridico',
  'HOMONIMIA',
  'PERMITIR_CON_CONFIRMACION',
  25,
  100.00,
  1,
  1,
  1,
  'Existe un tercero con nombre empresarial equivalente. Revise los candidatos antes de continuar.',
  'SQL_BASE',
  NOW()
FROM campos_plantilla_validacion cpv
WHERE cpv.Unico_campo = 1
  AND cpv.Campo_nombre_pqr = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad r
    WHERE r.plantilla_validacion_id_plantilla_validacion = cpv.Plantilla_Validacion_Id_Plantilla_Validacion
      AND r.codigo_regla = 'HOMONIMIA_NOMBRE_EMPRESARIAL'
  );

INSERT INTO ra_tercero_regla_duplicidad_campo (
  id_regla_duplicidad,
  id_campo_plantilla,
  rol_campo,
  codigo_normalizador,
  codigo_comparador,
  peso,
  orden_llave,
  obligatorio_para_regla,
  requiere_unico_campo,
  activo,
  fecha_creacion
)
SELECT
  r.id_regla_duplicidad,
  cpv.Id_campo_Plantilla,
  'NOMBRE',
  'NOMBRE_SIN_SUFIJO_JURIDICO',
  'EXACTO_NORMALIZADO',
  100.00,
  1,
  1,
  1,
  1,
  NOW()
FROM ra_tercero_regla_duplicidad r
INNER JOIN campos_plantilla_validacion cpv
  ON cpv.Plantilla_Validacion_Id_Plantilla_Validacion = r.plantilla_validacion_id_plantilla_validacion
WHERE r.codigo_regla = 'HOMONIMIA_NOMBRE_EMPRESARIAL'
  AND cpv.Unico_campo = 1
  AND cpv.Campo_nombre_pqr = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad_campo rc
    WHERE rc.id_regla_duplicidad = r.id_regla_duplicidad
      AND rc.orden_llave = 1
  );
