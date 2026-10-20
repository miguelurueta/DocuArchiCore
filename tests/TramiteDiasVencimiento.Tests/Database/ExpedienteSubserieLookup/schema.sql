-- Isolated regression fixture only; not a deployment migration.
CREATE TABLE ra_tipo_expediente (ID_TIPO_EXPEDIENTE INT PRIMARY KEY, ESTADO_TIPO INT, NOMBRE_TIPO_EXPEDIENTE VARCHAR(100), REQUIERE_UNIDAD_CONSERVACION INT);
CREATE TABLE tipos_unidad_documental (ID_TIPO_UNIDAD_DOCUMENTAL INT PRIMARY KEY, NOMBRE_TIPO_UNIDAD_DOCUMENTAL VARCHAR(100));
CREATE TABLE ra_registro_instrumento_archivistico (id_instrumento INT PRIMARY KEY, Estado_instrumento INT, registro_organigrama_ID_ORGANIGRAMA INT, id_tipo_instrumento INT);
CREATE TABLE ra_de_tipos_ciclos_archivo (Id_tipos_ciclo_archivo INT PRIMARY KEY, estado_ciclo_archivo INT, Nombre_Tipo_ciclo_archivo VARCHAR(100));
CREATE TABLE registro_organigrama (ID_ORGANIGRAMA INT PRIMARY KEY, ESTADO_ORGANIGRAMA INT, NOMBRE_ORGANIGRAMA VARCHAR(100));
CREATE TABLE areas_depart_radicacion (Codigo_Area INT PRIMARY KEY, Registro_Organigrama_Id_Organigrama INT, Estado_Area INT, Estado_Publico_Area INT, Nombre_Area VARCHAR(100));
CREATE TABLE series_documentales (Id_Series INT PRIMARY KEY, Ra_registro_instrumento_archivistico_id_instrumento INT, Areas_Depart_Radicacion_Codigo_Area INT, Estado_Publico_Serie INT, NOMBRE_SERIE VARCHAR(100));
CREATE TABLE subseries_documentales (Id_SubSeries INT PRIMARY KEY, Series_Documentales_Id_Series INT, Ra_registro_instrumento_archivistico_id_instrumento INT, Estado_SubSerie INT, Estado_Publico_Sub_Serie INT, Nombre_Subserie VARCHAR(100));
CREATE TABLE ra_ruta_expediente (DISCO INT, RUTA VARCHAR(100));
CREATE TABLE remit_dest_interno (id_Remit_Dest_Int INT PRIMARY KEY, Nombre_Remitente VARCHAR(100), Cargo_Remite VARCHAR(100));
CREATE TABLE empresa_gestion_documental (ID_EMPRESA INT PRIMARY KEY, RAZON_SOCIAL_EMPRESA VARCHAR(100));
