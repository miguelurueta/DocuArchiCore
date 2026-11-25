-- Solo fixtures aislados de SCRUM-500. No es una migración de negocio.
CREATE TABLE remit_dest_interno (Id_Remit_Dest_Int INT PRIMARY KEY, Relacion_Workflow INT NULL, Relacion_Id_Usuario_Radicacion INT NULL) ENGINE=InnoDB;
CREATE TABLE rutas_workflow (id_Ruta INT PRIMARY KEY, Nombre_Ruta VARCHAR(64), Estado_Ruta INT) ENGINE=InnoDB;
CREATE TABLE grupos_workflow (Id_Grupo INT PRIMARY KEY, Rutas_Workflow_id_Ruta INT, id_Actividad INT, Estado_Grupo INT) ENGINE=InnoDB;
CREATE TABLE usuario_workflow (idU_suario INT PRIMARY KEY, Relacion_Gestion INT, Grupos_Workflow_Id_Grupo INT, Grupos_Workflow_Rutas_Workflow_id_Ruta INT) ENGINE=InnoDB;
CREATE TABLE inicio_tareas_workflow (id_Tarea BIGINT PRIMARY KEY, Rutas_Workflow_id_Ruta INT) ENGINE=InnoDB;
CREATE TABLE actividades_generales_workflow (Id_Actividad_General INT PRIMARY KEY, Tipo_Actividad VARCHAR(30)) ENGINE=InnoDB;
CREATE TABLE listado_actividades_workflow (Id_Actividad INT PRIMARY KEY, Rutas_Workflow_id_Ruta INT, Actividades_Generales_Workflow_Id_Actividad_General INT) ENGINE=InnoDB;
CREATE TABLE estados_tarea_workflow (
 id_Estado BIGINT PRIMARY KEY, Inicio_Tareas_Workflow_id_Tarea BIGINT,
 Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta INT, Id_Actividad INT, Id_Usuario INT NULL,
 ID_USUARIO_WORKFLOW_FLUJO_TRABAJO INT UNSIGNED NOT NULL DEFAULT 0,
 ESTADO_TAREA INT NULL, ESTADO_ACTIVIDA_MODULO_RAD INT NULL, FECHA_FIN DATETIME NULL, FECHA_SELECCION DATETIME NULL
) ENGINE=InnoDB;
CREATE TABLE configuracion_listado_ruta (Id INT PRIMARY KEY, Rutas_Workflow_id_Ruta INT, Nombre_Campo VARCHAR(64), campo_tramite INT) ENGINE=InnoDB;
CREATE TABLE DAT_ADIC_TARRutaSintetica (INICIO_TAREAS_WORKFLOW_ID_TAREA BIGINT, RADICADO VARCHAR(60), ID_GABINETE INT, estado_modulo_radicado INT, TRAMITE VARCHAR(120)) ENGINE=InnoDB;
CREATE TABLE configuracion_gabinete (id_Gabinete INT PRIMARY KEY, Nombre_Gabinete VARCHAR(64)) ENGINE=InnoDB;
CREATE TABLE tipo_doc_entrante (id_Tipo_Doc_Entrante INT PRIMARY KEY, Descripcion_Doc VARCHAR(120), nombre_tramite VARCHAR(120), tipo_tramite INT, tipo_tramite_entrante_saliente INT NULL, nombre_gabinete_workflow VARCHAR(64)) ENGINE=InnoDB;
CREATE TABLE ra_rad_estados_modulo_radicacion (id_estado INT PRIMARY KEY, consecutivo_radicado VARCHAR(60), id_usuario_radicado INT NULL, tipo_doc_entrante_id_Tipo_Doc_Entrante INT NULL) ENGINE=InnoDB;
INSERT INTO remit_dest_interno VALUES (93,71,81);
INSERT INTO rutas_workflow VALUES (12,'RutaSintetica',1);
INSERT INTO grupos_workflow VALUES (7,12,21,1);
INSERT INTO usuario_workflow VALUES (71,93,7,12);
INSERT INTO inicio_tareas_workflow VALUES (177,12);
INSERT INTO actividades_generales_workflow VALUES (5,'ACTIVIDAD');
INSERT INTO listado_actividades_workflow VALUES (21,12,5);
INSERT INTO estados_tarea_workflow VALUES (2,177,12,21,71,0,0,0,NULL,NULL);
INSERT INTO configuracion_listado_ruta VALUES (4,12,'TRAMITE',1);
INSERT INTO DAT_ADIC_TARRutaSintetica VALUES (177,'RAD-SINTETICO',7,0,'Tramite');
INSERT INTO configuracion_gabinete VALUES (7,'gab_sintetico');
INSERT INTO tipo_doc_entrante VALUES (3,'Tramite','Tramite externo',1,1,'gab_sintetico'),(4,'Tramite saliente','Otro externo',1,2,'gab_sintetico');
INSERT INTO ra_rad_estados_modulo_radicacion VALUES (1,'RAD-SINTETICO',81,3);
