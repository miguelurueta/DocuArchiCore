CREATE TABLE `system1` (
  `IDENTI` varchar(100) DEFAULT '0',
  `DISCO` int(11) DEFAULT '0',
  `PROXID` int(11) DEFAULT '0',
  `NOMBRE` varchar(128) NOT NULL DEFAULT '',
  `FECHA` varchar(100) NOT NULL DEFAULT '0000-00-00',
  `PAG` int(11) NOT NULL DEFAULT '0',
  `TAMDISC` varchar(100) NOT NULL DEFAULT '',
  `RUTBUSCA` varchar(100) DEFAULT '',
  `RUTALMA` varchar(100) DEFAULT '',
  `NUMCARP` int(11) NOT NULL DEFAULT '0',
  `TIPOGABINETE` varchar(100) DEFAULT NULL,
  `NUMPAG_CARP` int(11) NOT NULL DEFAULT '1',
  `INVENTARIO_DOCUMENTAL` int(11) NOT NULL DEFAULT '0',
  `APLICA_TRD` int(11) NOT NULL DEFAULT '0',
  `ASIGNA_UNIDAD` int(11) NOT NULL DEFAULT '0',
  `id_gabinete` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `UTIL_MIGRA_DOCUMENTO` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id_gabinete`),
  UNIQUE KEY `NOMBRE` (`NOMBRE`)
) ENGINE=InnoDB AUTO_INCREMENT=43 DEFAULT CHARSET=utf8; 

CREATE TABLE `disco_detalle` (
  `GABINETE` varchar(20) NOT NULL DEFAULT '',
  `DISCO` int(11) NOT NULL DEFAULT '0',
  `TAMAÃO` varchar(100) NOT NULL DEFAULT '',
  `CANTIDAD_CARPETA` int(11) NOT NULL DEFAULT '0',
  `ULTICARP` int(11) NOT NULL DEFAULT '0',
  `FECHACREACION` date DEFAULT NULL,
  `NUMERO_IMAGENES` int(11) NOT NULL,
  `NUMPAG_CARP` int(11) NOT NULL DEFAULT '1'
) ENGINE=InnoDB DEFAULT CHARSET=utf8; 
//EJEMPLO GABINETE DINAMICO
CREATE TABLE `mercantil` (
  `ID` int(11) NOT NULL,
  `DISC` int(11) NOT NULL,
  `PAG` int(11) NOT NULL,
  `DBT` int(11) NOT NULL,
  `IDEX` int(11) NOT NULL,
  `USER` varchar(40) NOT NULL,
  `DATE1` date NOT NULL,
  `TIME1` varchar(20) NOT NULL,
  `TIPODOCUMENT` int(11) DEFAULT NULL,
  `DESCRIPCION` varchar(40) DEFAULT NULL,
  `MATRICULA` int(11) DEFAULT NULL,
  `RAZONSOCIAL` varchar(120) DEFAULT NULL,
  `NITCEDULA` varchar(20) DEFAULT NULL,
  `LIBRO` int(11) DEFAULT NULL,
  `INSCRIPCION` int(11) DEFAULT NULL,
  `FECHAREGISTR` date DEFAULT NULL,
  `NUMERODOCUME` int(11) DEFAULT NULL,
  `DESCRIDOCUME` varchar(40) DEFAULT NULL,
  `FECHADOCUME` date DEFAULT NULL,
  `ACTO` int(11) DEFAULT NULL,
  `DESCRIACTO` varchar(40) DEFAULT NULL,
  `LIBROARCHIVO` int(11) DEFAULT NULL,
  `CAJAARCHIVO` int(11) DEFAULT NULL,
  `DIGITADOR` varchar(20) DEFAULT NULL,
  `ALAMACENADOR` varchar(20) DEFAULT NULL,
  `FECHAALAMCEN` date DEFAULT NULL,
  `RECIBOCAJA` varchar(20) DEFAULT NULL,
  `SECUENCIADOC` int(11) DEFAULT NULL,
  `CODBARRAS` varchar(20) DEFAULT NULL,
  `ENLASE` varchar(20) DEFAULT NULL,
  `AUXILIAR` varchar(20) DEFAULT NULL,
  `ACTOWF` varchar(20) DEFAULT NULL,
  `ID_INVENTARIO_DOCUMENTAL` int(11) DEFAULT NULL,
  `FECHAELABORACION` date DEFAULT NULL,
  `ID_AREA` int(11) DEFAULT NULL,
  `ID_SERIE` int(11) DEFAULT NULL,
  `ID_SUB_SERIE` int(11) DEFAULT NULL,
  `ID_TIPODOCUMENTO` int(11) DEFAULT NULL,
  `ID_USUARIO_GESTION` int(11) DEFAULT NULL,
  `NOMBRESERIE` varchar(255) DEFAULT NULL,
  `NOMBRESUBSERIE` varchar(255) DEFAULT NULL,
  `TIPODOCUMENTO` varchar(120) DEFAULT NULL,
  `ID_EXPEDIENTE` int(11) DEFAULT NULL,
  `ID_TIPO_EXPEDIENTE` int(11) DEFAULT NULL,
  `ID_UNIDAD_CONSERVACION` int(11) DEFAULT NULL,
  `ID_TIPO_UNIDAD_CONSERVACION` int(11) DEFAULT NULL,
  `ID_TIPO_UNIDAD_DOCUMENTAL` int(11) DEFAULT NULL,
  `ID_CLASE_DOCUMENTO` int(11) DEFAULT NULL,
  `EXPEDIENTE` varchar(120) DEFAULT NULL,
  `UNIDADCONSERVA` varchar(120) DEFAULT NULL,
  `CLASEDOCUMENTO` varchar(120) DEFAULT NULL,
  `ESTADO_FIRMA_DIGITAL` int(10) unsigned NOT NULL DEFAULT '0',
  `DA_MIG` int(11) NOT NULL DEFAULT '0',
  `CTRL_ACES` int(11) NOT NULL DEFAULT '0',
  `ID_PROP` int(11) NOT NULL DEFAULT '0',
  `ID_REGISTRO_VERSION` bigint(20) NOT NULL DEFAULT '0',
  `ID_VERSION_DOC` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`ID`),
  UNIQUE KEY `ID` (`ID`),
  KEY `MERCANTIL_01_index1680` (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1; 
CREATE TABLE `registro_producion_documental` (
  `ID_REGISTRO_PRODUCION_DOCUMENTAL` bigint(20) unsigned NOT NULL AUTO_INCREMENT,
  `remit_dest_interno_idremit_dest_interno` int(10) unsigned NOT NULL,
  `ID_USUARIO_GESTION` int(10) unsigned NOT NULL,
  `FECHA_DOCUMENTO` date NOT NULL,
  `ID_AREA_DEPARTAMENTO` int(10) unsigned DEFAULT NULL,
  `NOMBRE_AREA_DEPARTAMENTO` varchar(255) DEFAULT NULL,
  `ID_SERIE_DOCUMENTO` int(10) unsigned DEFAULT NULL,
  `SERIE_DOCUMENTO` varchar(255) DEFAULT NULL,
  `ID_SUBSERIE_DOCUMENTO` int(10) unsigned DEFAULT NULL,
  `SUBSERIE_DOCUMENTO` varchar(255) DEFAULT NULL,
  `ID_TIPO_DOCUMENTO` int(10) unsigned DEFAULT NULL,
  `CONSECUTIVO_TIPO_DOCUMENTO` int(10) unsigned DEFAULT NULL,
  `DESCRIPCION_TIPO_DOCUMENTO` varchar(255) DEFAULT NULL,
  `SEGUNDO_NOMBRE_DOCUMENTO` varchar(255) DEFAULT NULL,
  `ASUNTO_DOCUMENTO` varchar(255) DEFAULT NULL,
  `TEMA_DOCUMENTO` varchar(255) DEFAULT NULL,
  `FULTEXT_DOCUMENTO` longtext,
  `UBICACION_ARCHIVO` varchar(45) DEFAULT NULL,
  `UBICACION_CARPETA` varchar(45) DEFAULT NULL,
  `UBICACION_CAJA` varchar(45) DEFAULT NULL,
  `UBICACION_STAN` varchar(45) DEFAULT NULL,
  `ID_DOCUMENTO_DOCUARCHI_ALMACEN` int(10) unsigned DEFAULT '0',
  `ID_DOCUMENTO_DOCUARCHI_TEMPORAL` int(10) unsigned DEFAULT '0',
  `ESTADO_DOCUMENTO_ARCHIVO` int(10) unsigned NOT NULL DEFAULT '0',
  `NOMBRE_GABINETE` varchar(45) DEFAULT NULL,
  `RADICADO_DOCUMENTO` varchar(45) DEFAULT NULL,
  `ID_PLANTILLA_RADICADO` int(10) unsigned DEFAULT NULL,
  `NUMERO_FOLIOS` int(11) DEFAULT '1',
  `EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE` int(10) unsigned DEFAULT NULL,
  `CONSECUTIVO_DOCUMENTO` int(10) unsigned DEFAULT NULL,
  `EXPEDIENTE` varchar(80) DEFAULT NULL,
  `ID_TIPO_EXPEDIENTE` int(11) DEFAULT NULL,
  `ID_TIPO_UNIDAD_CONSERVACION` int(11) DEFAULT NULL,
  `ID_UNIDAD_CONSERVACION` int(10) unsigned DEFAULT NULL,
  `UNIDADCONSERVA` varchar(120) DEFAULT NULL,
  `ID_CLASE_DOCUMENTO` int(11) DEFAULT NULL,
  `CLASEDOCUMENTO` varchar(120) DEFAULT NULL,
  `FECHA_ELABORACION` date DEFAULT NULL,
  `ID_TIPO_UNIDAD_DOCUMENTAL` int(11) DEFAULT NULL,
  `ID_EMPRESA_DOCUMENTO` int(10) unsigned NOT NULL DEFAULT '0',
  `DOCUMENTO_PRODUCION_DOCUMENTAL` int(10) unsigned NOT NULL DEFAULT '0',
  `FORMATO` varchar(20) DEFAULT NULL,
  `TAMANO` varchar(120) DEFAULT NULL,
  `ORIGEN` varchar(40) DEFAULT NULL,
  `ESTADO_ELIMINA_PRODUCION_DOCUMENTAL` int(10) unsigned NOT NULL DEFAULT '0',
  `ESTADO_META_DATO` int(10) unsigned NOT NULL DEFAULT '0',
  `TEXT_META_DATO` longtext,
  `id_sistema_meta_datos` int(10) unsigned NOT NULL DEFAULT '0',
  `ESTADO_FIRMA_DIGITAL` int(10) unsigned NOT NULL DEFAULT '0',
  `CERTIFICADO_FIRMA_DIGITAL` int(10) unsigned NOT NULL DEFAULT '0',
  `FECHA_FIRMA_DIGITAL` datetime DEFAULT NULL,
  `ID_REGISTRO_FIRMA_DIGITAL` bigint(20) NOT NULL DEFAULT '0',
  PRIMARY KEY (`ID_REGISTRO_PRODUCION_DOCUMENTAL`,`remit_dest_interno_idremit_dest_interno`),
  KEY `REGISTRO_PRODUCION_DOCUMENTAL_FKIndex1` (`remit_dest_interno_idremit_dest_interno`),
  KEY `EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE` (`EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE`),
  KEY `registro_producion_documental_FKIndex7` (`ID_UNIDAD_CONSERVACION`,`UNIDADCONSERVA`),
  KEY `UNIDADCONSERVA` (`UNIDADCONSERVA`),
  KEY `index_rpd_gabinte` (`NOMBRE_GABINETE`),
  KEY `index_rpd_id_imagen` (`ID_DOCUMENTO_DOCUARCHI_ALMACEN`),
  KEY `index_rpd_id_registro` (`ID_REGISTRO_PRODUCION_DOCUMENTAL`),
  CONSTRAINT `registro_producion_documental_ibfk_1` FOREIGN KEY (`remit_dest_interno_idremit_dest_interno`) REFERENCES `remit_dest_interno` (`id_Remit_Dest_Int`),
  CONSTRAINT `registro_producion_documental_ibfk_3` FOREIGN KEY (`EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE`) REFERENCES `expediente_archivo` (`ID_EXPEDIENTE`) ON UPDATE CASCADE,
  CONSTRAINT `registro_producion_documental_ibfk_4` FOREIGN KEY (`UNIDADCONSERVA`) REFERENCES `unidad_conservacion` (`CODIGO_UNICO`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=22170 DEFAULT CHARSET=latin1; 
CREATE TABLE `expediente_archivo` (
  `ID_EXPEDIENTE` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `UNIDAD_CONSERVACION_ID_UNIDAD_CONSERVACION` int(10) unsigned DEFAULT NULL,
  `CONSECUTIVO_EXPEDIENTE` int(10) unsigned DEFAULT NULL,
  `CODIGO_LARGO` varchar(120) DEFAULT NULL,
  `CODIGO_UNICO` varchar(70) NOT NULL,
  `CONSECUTIVO_EXPEDIENTE_2` int(10) unsigned NOT NULL DEFAULT '1',
  `CONSECUTIVO_DOCUMENTO` int(10) unsigned NOT NULL DEFAULT '0',
  `FECHA_CREACION` date NOT NULL,
  `CODIGO_AREA_TRD` int(10) unsigned NOT NULL,
  `NOMBRE_AREA_TRD` varchar(120) DEFAULT NULL,
  `CODIGO_SERIE_TRD` int(10) unsigned DEFAULT NULL,
  `NOMBRE_SERIE_TRD` varchar(255) DEFAULT NULL,
  `CODIGO_SUB_SERIE_TRD` int(10) unsigned DEFAULT NULL,
  `NOMBRE_SUBSERIE_TRD` varchar(255) DEFAULT NULL,
  `FECHA_EXTREMA_INICIAL` date DEFAULT NULL,
  `FECHA_EXTREMA_FINAL` date DEFAULT NULL,
  `RANGO_EXTREMO_INICIAL` varchar(45) DEFAULT NULL,
  `RANGO_EXTREMO_FINAL` varchar(45) DEFAULT NULL,
  `COMPOSICION_EXPEDIENTE` varchar(45) DEFAULT NULL,
  `MODULO_PRODUCTOR` varchar(45) NOT NULL,
  `NUMERO_FOLIOS_CONTENIDOS` int(10) unsigned NOT NULL,
  `ESTADO_EXPEDIENTE` int(10) unsigned NOT NULL DEFAULT '1',
  `TIPO_EXPEDIENTE` int(10) unsigned NOT NULL,
  `ID_USUARIO_GESTION` int(10) unsigned NOT NULL,
  `ESTADO_ARCHIVO_EXPEDIENTE` int(10) unsigned NOT NULL DEFAULT '0',
  `EXPEDIENTE_PADRE` int(10) unsigned DEFAULT NULL,
  `TEMA_EXPEDIENTE` longtext,
  `ID_EMPRESA_EXPEDIENTE` int(10) unsigned NOT NULL,
  `RA_TIP_EXPE_ID_TIPO_EXPEDIENTE` int(10) unsigned DEFAULT NULL,
  `NUMERO_DIGITALIZADO_CONTENIDO` int(10) unsigned NOT NULL DEFAULT '0',
  `NUMERO_ELECTRONICO_CONTENIDO` int(10) unsigned NOT NULL DEFAULT '0',
  `ASUNTO_EXPEDIENTE` longtext,
  `VOLUMEN_EXPEDIENTE` int(10) unsigned NOT NULL DEFAULT '1',
  `ENTRE_PAÃO_ID_ENTREPAÃO` int(10) unsigned DEFAULT NULL,
  `TIPO_UNIDAD_CONSERVACION` varchar(45) DEFAULT NULL,
  `TIPO_UNIDAD_ID_TIPO` int(10) unsigned DEFAULT NULL,
  `OBSERVACION_EXPEDIENTE` longtext,
  `ID_TIPO_UNIDAD_DOCUMENTAL` int(10) unsigned NOT NULL,
  `NOMBRE_TIPO_UNIDAD_DOCUMENTAL` varchar(60) NOT NULL,
  `ID_SUB_AREA` int(10) unsigned DEFAULT NULL,
  `NOMBRE_SUB_AREA` varchar(100) DEFAULT NULL,
  `RA_DE_REGISTRO_JERARQUIA_ID_REGISTRO_JERARQUIA` int(10) unsigned DEFAULT NULL,
  `Estado_Publico_Sub_Expediente` int(10) unsigned NOT NULL DEFAULT '1',
  `NOMBRE_PERSONA_EXPEDIENTE` longtext,
  `IDENTIFICACION_PERSONA_EXPEDIENTE` varchar(60) DEFAULT NULL,
  `ID_FONDO` int(10) unsigned DEFAULT NULL,
  `NOMBRE_FONDO` varchar(120) DEFAULT NULL,
  `Id_tipos_ciclo_archivo` int(10) unsigned DEFAULT NULL,
  `NOMBRE_CICLO_ARCHIVO` varchar(60) DEFAULT NULL,
  `NOMBRE_RESPONSABLE_EXPEDIENTE` longtext,
  `IDENFICACION_RESPONSABLE_EXPEDIENTE` varchar(120) DEFAULT NULL,
  `ALEAS_EXPEDIENTE` varchar(120) DEFAULT NULL,
  `expediente_relacion_producion` int(11) DEFAULT '0',
  `fecha_registro` datetime DEFAULT NULL,
  `fecha_ret_central` date DEFAULT NULL,
  `fecha_ret_gestion` date DEFAULT NULL,
  `fecha_ret_historico` date DEFAULT NULL,
  `id_instrumento` int(10) unsigned DEFAULT NULL,
  `GABINETE_PRODUCION` varchar(120) NOT NULL DEFAULT 'PRODUCIONDOC',
  `Id_registro_procedimiento` int(10) unsigned DEFAULT NULL,
  `Id_registro_proceso` int(10) unsigned DEFAULT NULL,
  `ID_DISCO` int(10) unsigned NOT NULL DEFAULT '0',
  `ESTADO_FIRMA` int(10) unsigned NOT NULL DEFAULT '0',
  `FECHA_FIRMA` datetime DEFAULT NULL,
  `estado_expediente_electronico` int(10) NOT NULL DEFAULT '0',
  `ORDEN_INDICE` int(10) unsigned NOT NULL DEFAULT '0',
  `ULTIMA_PAGINA_INDICE` int(10) unsigned NOT NULL DEFAULT '0',
  `ra_auto_registro_expediente_id_auto_registro` int(10) unsigned DEFAULT NULL,
  PRIMARY KEY (`ID_EXPEDIENTE`,`CODIGO_UNICO`),
  KEY `EXPEDIENTE_ARCHIVO_FKIndex1` (`UNIDAD_CONSERVACION_ID_UNIDAD_CONSERVACION`),
  KEY `RA_TIPO_EXPEDIENTE_ibfk_12` (`RA_TIP_EXPE_ID_TIPO_EXPEDIENTE`),
  KEY `expediente_area_ibfk_1` (`CODIGO_AREA_TRD`),
  KEY `expediente_tipo_unidad_ibfk_1` (`TIPO_UNIDAD_ID_TIPO`),
  KEY `expediente_Nonbre_tipo_unidad_ibfk_1` (`TIPO_UNIDAD_CONSERVACION`),
  KEY `expediente_tipo_unidad_documental` (`ID_TIPO_UNIDAD_DOCUMENTAL`),
  KEY `expediente_nombre_tipo_unidad_documental` (`NOMBRE_TIPO_UNIDAD_DOCUMENTAL`),
  KEY `cod_sub_area` (`ID_SUB_AREA`),
  KEY `nombre_cod_sub_area_` (`NOMBRE_SUB_AREA`),
  KEY `expediente_archivo_FKIndex_Fondo` (`RA_DE_REGISTRO_JERARQUIA_ID_REGISTRO_JERARQUIA`),
  KEY `expediente_id_tipo_ciclo_archivo_expediente_` (`Id_tipos_ciclo_archivo`),
  KEY `expediente_nombre_ciclo_archivo_expediente_` (`NOMBRE_CICLO_ARCHIVO`),
  KEY `expediente_id_fondo_documental` (`ID_FONDO`),
  KEY `expediente_nombre_fondo_documental` (`NOMBRE_FONDO`),
  KEY `expediente_archivo_FKIndex1_proces_1` (`Id_registro_proceso`),
  KEY `expediente_archivo_FKIndex2_proceso` (`Id_registro_procedimiento`),
  KEY `tipo_doc_entrante_FKIndex_auto_registro_exp` (`ra_auto_registro_expediente_id_auto_registro`),
  CONSTRAINT `cod_sub_area` FOREIGN KEY (`ID_SUB_AREA`) REFERENCES `sub_areas_depart_radicacion` (`ID_SUB_AREA`),
  CONSTRAINT `expediente_archivo_ibfk_1` FOREIGN KEY (`UNIDAD_CONSERVACION_ID_UNIDAD_CONSERVACION`) REFERENCES `unidad_conservacion` (`ID_UNIDAD_CONSERVACION`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `expediente_archivo_ibfk_2` FOREIGN KEY (`Id_registro_proceso`) REFERENCES `ra_registro_proceso` (`Id_registro_proceso`),
  CONSTRAINT `expediente_archivo_ibfk_3` FOREIGN KEY (`Id_registro_procedimiento`) REFERENCES `ra_registro_procedimiento` (`Id_registro_procedimiento`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `expediente_archivo_ibfk_4` FOREIGN KEY (`ra_auto_registro_expediente_id_auto_registro`) REFERENCES `ra_auto_registro_expediente` (`id_auto_registro`) ON DELETE NO ACTION ON UPDATE SET NULL,
  CONSTRAINT `expediente_area_ibfk_1` FOREIGN KEY (`CODIGO_AREA_TRD`) REFERENCES `areas_depart_radicacion` (`Codigo_Area`),
  CONSTRAINT `expediente_id_fondo_documental` FOREIGN KEY (`ID_FONDO`) REFERENCES `ra_de_fondo_documental` (`Id_fondo_documental`) ON UPDATE CASCADE,
  CONSTRAINT `expediente_id_tipo_ciclo_archivo_expediente_` FOREIGN KEY (`Id_tipos_ciclo_archivo`) REFERENCES `ra_de_tipos_ciclos_archivo` (`Id_tipos_ciclo_archivo`) ON UPDATE CASCADE,
  CONSTRAINT `expediente_nombre_ciclo_archivo_expediente_` FOREIGN KEY (`NOMBRE_CICLO_ARCHIVO`) REFERENCES `ra_de_tipos_ciclos_archivo` (`Nombre_Tipo_ciclo_archivo`) ON UPDATE CASCADE,
  CONSTRAINT `expediente_nombre_fondo_documental` FOREIGN KEY (`NOMBRE_FONDO`) REFERENCES `ra_de_fondo_documental` (`Nombre_fondo_documental`) ON UPDATE CASCADE,
  CONSTRAINT `expediente_nombre_tipo_unidad_documental` FOREIGN KEY (`NOMBRE_TIPO_UNIDAD_DOCUMENTAL`) REFERENCES `tipos_unidad_documental` (`NOMBRE_TIPO_UNIDAD_DOCUMENTAL`) ON UPDATE CASCADE,
  CONSTRAINT `expediente_Nonbre_tipo_unidad_ibfk_1` FOREIGN KEY (`TIPO_UNIDAD_CONSERVACION`) REFERENCES `tipo_unidad_conservacion` (`NOMBRE_TIPO_UNIDAD`) ON UPDATE CASCADE,
  CONSTRAINT `expediente_tipo_unidad_documental` FOREIGN KEY (`ID_TIPO_UNIDAD_DOCUMENTAL`) REFERENCES `tipos_unidad_documental` (`ID_TIPO_UNIDAD_DOCUMENTAL`) ON UPDATE CASCADE,
  CONSTRAINT `expediente_tipo_unidad_ibfk_1` FOREIGN KEY (`TIPO_UNIDAD_ID_TIPO`) REFERENCES `tipo_unidad_conservacion` (`ID_TIPO_UNIDAD`) ON UPDATE CASCADE,
  CONSTRAINT `nombre_cod_sub_area_` FOREIGN KEY (`NOMBRE_SUB_AREA`) REFERENCES `sub_areas_depart_radicacion` (`Nombre_Area`),
  CONSTRAINT `RA_TIPO_EXPEDIENTE_ibfk_12` FOREIGN KEY (`RA_TIP_EXPE_ID_TIPO_EXPEDIENTE`) REFERENCES `ra_tipo_expediente` (`ID_TIPO_EXPEDIENTE`)
) ENGINE=InnoDB AUTO_INCREMENT=576 DEFAULT CHARSET=latin1; 
CREATE TABLE `unidad_conservacion` (
  `ID_UNIDAD_CONSERVACION` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `ENTRE_PAÃO_ID_ENTREPAÃO` int(10) unsigned DEFAULT NULL,
  `CONSECUTIVO_UNIDAD_CONSERVACION` int(10) unsigned NOT NULL,
  `CONSECUTIVO_EXPEDIENTE` int(10) unsigned NOT NULL DEFAULT '0',
  `CONSECUTIVO_DOCUMENTO` int(10) unsigned NOT NULL DEFAULT '0',
  `CODIGO_CORTO` varchar(45) NOT NULL,
  `CODIGO_UNICO` varchar(120) NOT NULL,
  `TIPO_UNIDAD_CONSERVACION` int(10) unsigned NOT NULL,
  `NUMERO_FOLIO_UNIDAD_CONSERVACION` int(10) unsigned NOT NULL DEFAULT '0',
  `ID_USUARIO_GESTION` int(10) unsigned NOT NULL,
  `FECHA_CREACION` date DEFAULT NULL,
  `CODIGO_AREA_TRD` int(10) unsigned DEFAULT NULL,
  `NOMBRE_AREA` varchar(45) DEFAULT NULL,
  `CODIGO_SERIE` int(10) unsigned DEFAULT NULL,
  `NOMBRE_SERIE` varchar(255) DEFAULT NULL,
  `CODIGO_SUBSERIE` int(10) unsigned DEFAULT NULL,
  `NOMBRE_SUBSERIE` varchar(255) DEFAULT NULL,
  `ESTADO_UNIDAD_CONSERVACION` int(10) unsigned NOT NULL DEFAULT '1',
  `ESTADO_ARCHIVO_INIDAD` int(10) unsigned NOT NULL DEFAULT '0',
  `ID_TIPO_UNIDAD_CONSERVACION` int(10) unsigned NOT NULL,
  `FECHA_EXTREMA_INICIAL` date DEFAULT NULL,
  `FECHA_EXTREMA_FINAL` date DEFAULT NULL,
  `RANGO_EXTREMO_INICIAL` varchar(45) DEFAULT NULL,
  `RANGO_EXTREMO_FINAL` varchar(45) DEFAULT NULL,
  `TEMA_UNIDAD_CONSERVACION` varchar(120) DEFAULT NULL,
  `DESCRIPCION_UNIDAD_CONSERVACION` varchar(240) DEFAULT NULL,
  `CODIGO_BARRAS_UNIDAD` varchar(240) NOT NULL,
  `NUMERO_DIGITALIZADO_CONTENIDO` int(10) unsigned NOT NULL DEFAULT '0',
  `NUMERO_ELECTRONICO_CONTENIDO` int(10) unsigned NOT NULL DEFAULT '0',
  `VOLUMEN_UNIDAD_CONSERVACION` int(10) unsigned NOT NULL DEFAULT '1',
  `ID_UNIDAD_CONSERVACION_TOPLOGICA` int(10) unsigned DEFAULT NULL,
  `ID_EMPRESA_UNIDAD` int(10) unsigned NOT NULL,
  `UNIDAD_PADRE` int(10) unsigned DEFAULT NULL,
  `CONSECUTIVO_UNIDAD_CONSERVACION_2` int(10) unsigned NOT NULL DEFAULT '0',
  `ID_SUB_AREA` int(10) unsigned DEFAULT NULL,
  `NOMBRE_SUB_AREA` varchar(100) DEFAULT NULL,
  `fecha_registro` datetime DEFAULT NULL,
  `id_instrumento` int(10) unsigned DEFAULT NULL,
  PRIMARY KEY (`ID_UNIDAD_CONSERVACION`,`CODIGO_UNICO`),
  UNIQUE KEY `CODIGO_UNICO` (`CODIGO_UNICO`,`TIPO_UNIDAD_CONSERVACION`,`ID_TIPO_UNIDAD_CONSERVACION`,`VOLUMEN_UNIDAD_CONSERVACION`,`ID_EMPRESA_UNIDAD`),
  KEY `UNIDAD_CONSERVACION_FKIndex1` (`ENTRE_PAÃO_ID_ENTREPAÃO`),
  KEY `cod_sub_area_unidad` (`ID_SUB_AREA`),
  KEY `nombre_cod_sub_area_unidad` (`NOMBRE_SUB_AREA`),
  CONSTRAINT `cod_sub_area_unidad` FOREIGN KEY (`ID_SUB_AREA`) REFERENCES `sub_areas_depart_radicacion` (`ID_SUB_AREA`),
  CONSTRAINT `nombre_cod_sub_area_unidad` FOREIGN KEY (`NOMBRE_SUB_AREA`) REFERENCES `sub_areas_depart_radicacion` (`Nombre_Area`),
  CONSTRAINT `unidad_conservacion_ibfk_1` FOREIGN KEY (`ENTRE_PAÃO_ID_ENTREPAÃO`) REFERENCES `entre_paÃ±o` (`ID_ENTREPAÃO`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=59 DEFAULT CHARSET=latin1; 
CREATE TABLE `ra_cert_indice_expediente` (
  `id_cert_indice_expediente` bigint(20) NOT NULL AUTO_INCREMENT,
  `registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL` bigint(20) unsigned NOT NULL,
  `expediente_archivo_ID_EXPEDIENTE` int(10) unsigned NOT NULL,
  `Nombre_documento` varchar(250) NOT NULL,
  `Tipologia_documental` varchar(250) NOT NULL,
  `fecha_declaracion_documento` date NOT NULL,
  `fecha_incorporacion_documento` date NOT NULL,
  `valor_huella` longtext NOT NULL,
  `Funcion_resumen` varchar(20) NOT NULL,
  `orden_documento_expedicion` int(10) unsigned NOT NULL,
  `pagina_inicial` int(10) unsigned NOT NULL,
  `pagina_final` int(10) unsigned NOT NULL,
  `formato` varchar(50) NOT NULL,
  `dimension_kb` longtext NOT NULL,
  `origen` varchar(250) NOT NULL,
  `ruta_documento` longtext NOT NULL,
  `numero_folios` int(11) NOT NULL,
  `segundo_nombre` varchar(250) NOT NULL,
  PRIMARY KEY (`id_cert_indice_expediente`),
  KEY `ra_cert_indice_expediente_FKIndex1` (`expediente_archivo_ID_EXPEDIENTE`),
  KEY `ra_cert_indice_expediente_FKIndex2` (`registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL`),
  CONSTRAINT `ra_cert_indice_expediente_ibfk_1` FOREIGN KEY (`expediente_archivo_ID_EXPEDIENTE`) REFERENCES `expediente_archivo` (`ID_EXPEDIENTE`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `ra_cert_indice_expediente_ibfk_2` FOREIGN KEY (`registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL`) REFERENCES `registro_producion_documental` (`ID_REGISTRO_PRODUCION_DOCUMENTAL`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4113 DEFAULT CHARSET=latin1; 
CREATE TABLE `logdocuarchi` (
  `id_tran` int(11) NOT NULL DEFAULT '0',
  `desc_op` varchar(100) NOT NULL DEFAULT '',
  `USER_OPER` varchar(120) DEFAULT NULL,
  `DATE_TRANS` date NOT NULL DEFAULT '0000-00-00',
  `RUT_DOCU` varchar(250) DEFAULT NULL,
  `GABINETE` varchar(250) DEFAULT NULL,
  `CAMPOS` text,
  `IP_TRANS` text,
  `HORA_REGISTRO` varchar(50) NOT NULL DEFAULT '00:00:00',
  `MODULO_REGISTRO` varchar(120) NOT NULL DEFAULT 'DOCUARCHI',
  `Id_log_docuarchi` bigint(20) unsigned NOT NULL AUTO_INCREMENT,
  `RADICADO` varchar(60) DEFAULT NULL,
  `ID_TAREA_WF` bigint(20) NOT NULL DEFAULT '0',
  `ID_RUTA_WF` bigint(20) NOT NULL DEFAULT '0',
  `USER_PROPIETARIO` varchar(120) DEFAULT NULL,
  `TIPOLOGIA_DOCUMENTAL` varchar(200) DEFAULT NULL,
  KEY `Id_log_docuarchi` (`Id_log_docuarchi`)
) ENGINE=InnoDB AUTO_INCREMENT=53173 DEFAULT CHARSET=utf8; 

-- REFERENCIA TRD PARA DESCRIPTIVOS DE GABINETE:
-- NOMBRESERIE y NOMBRESUBSERIE

CREATE TABLE `series_documentales` (
  `Id_Series` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Areas_Depart_Radicacion_Codigo_Area` int(10) unsigned NOT NULL,
  `Consecutivo_Serie` int(10) unsigned NOT NULL,
  `Nombre_Serie` varchar(255) NOT NULL,
  `Estado_Serie` int(10) unsigned NOT NULL,
  `Consecutivo_subserie` int(10) unsigned NOT NULL,
  `Consecutivo_Tip_Doc` int(10) unsigned NOT NULL,
  `Tiempo_Ret_Arch_Central` int(11) NOT NULL,
  `Tiempo_Ret_Archivo_Historico` int(11) NOT NULL,
  `Conservacion_Total` int(10) unsigned NOT NULL,
  `Eliminacion` int(10) unsigned NOT NULL,
  `Microfilm` int(10) unsigned NOT NULL,
  `Seleccion` int(10) unsigned NOT NULL,
  `observaciones` text,
  `Tiempo_Ret_Arch_Gestion` int(11) NOT NULL DEFAULT '0',
  `ESTADO_DESICION` int(10) unsigned NOT NULL DEFAULT '1',
  `Estado_Publico_Serie` int(10) unsigned NOT NULL DEFAULT '1',
  `Proceso` varchar(80) DEFAULT NULL,
  `Procedimiento` varchar(80) DEFAULT NULL,
  `Medio_soporte` varchar(20) DEFAULT NULL,
  `Codigo_Arbitrario` varchar(80) DEFAULT NULL,
  `Ra_registro_instrumento_archivistico_id_instrumento` int(10) unsigned DEFAULT NULL,
  `ra_m_sistema_meta_datos_id_sistema_meta_datos` int(10) unsigned DEFAULT NULL,
  PRIMARY KEY (`Id_Series`,`Areas_Depart_Radicacion_Codigo_Area`),
  KEY `Series_Documentales_FKIndex1` (`Areas_Depart_Radicacion_Codigo_Area`),
  KEY `series_documentales_FKIndex_index` (`Ra_registro_instrumento_archivistico_id_instrumento`),
  KEY `series_documentales_FKIndex1_system_meta` (`ra_m_sistema_meta_datos_id_sistema_meta_datos`),
  CONSTRAINT `series_documentales_ibfk_1` FOREIGN KEY (`Ra_registro_instrumento_archivistico_id_instrumento`) REFERENCES `ra_registro_instrumento_archivistico` (`id_instrumento`) ON UPDATE CASCADE,
  CONSTRAINT `series_documentales_ibfk_2` FOREIGN KEY (`ra_m_sistema_meta_datos_id_sistema_meta_datos`) REFERENCES `ra_m_sistema_meta_datos` (`id_sistema_meta_datos`) ON UPDATE CASCADE,
  CONSTRAINT `series_documentales_ibfk_3` FOREIGN KEY (`ra_m_sistema_meta_datos_id_sistema_meta_datos`) REFERENCES `ra_m_sistema_meta_datos` (`id_sistema_meta_datos`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=25 DEFAULT CHARSET=latin1;

CREATE TABLE `subseries_documentales` (
  `Id_SubSeries` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Series_Documentales_Id_Series` int(10) unsigned NOT NULL,
  `Nombre_Subserie` varchar(255) NOT NULL,
  `Consecutivo_Subserie` int(10) unsigned NOT NULL,
  `Estado_SubSerie` int(10) unsigned NOT NULL,
  `Consecutivo_Tip_Doc` int(10) unsigned NOT NULL,
  `TIEMPO_RET_ARCH_CENTRAL` int(11) NOT NULL,
  `TIEMPO_RET_ARCH_HISTORICO` int(11) NOT NULL,
  `TIEMPO_RET_ARCH_GESTION` int(11) NOT NULL,
  `ELIMINACION` int(10) unsigned NOT NULL DEFAULT '0',
  `MICROFILM` int(10) unsigned NOT NULL DEFAULT '0',
  `DIGITALIZACION` int(10) unsigned NOT NULL DEFAULT '0',
  `SELECCION` int(10) unsigned NOT NULL DEFAULT '0',
  `observaciones` text,
  `ESTADO_DESICION` int(10) unsigned NOT NULL DEFAULT '0',
  `CONSERVACION_TOTAL` int(10) unsigned NOT NULL DEFAULT '0',
  `Estado_Publico_Sub_Serie` int(10) unsigned NOT NULL DEFAULT '1',
  `Proceso` varchar(80) DEFAULT NULL,
  `Procedimiento` varchar(80) DEFAULT NULL,
  `Medio_soporte` varchar(20) DEFAULT NULL,
  `Codigo_Arbitrario` varchar(80) DEFAULT NULL,
  `Ra_registro_instrumento_archivistico_id_instrumento` int(10) unsigned DEFAULT NULL,
  PRIMARY KEY (`Id_SubSeries`,`Series_Documentales_Id_Series`),
  UNIQUE KEY `Series_Documentales_Id_Series` (`Series_Documentales_Id_Series`,`Nombre_Subserie`),
  KEY `SubSeries_Documentales_FKIndex1` (`Series_Documentales_Id_Series`),
  KEY `series_documentales_FKIndex_index` (`Ra_registro_instrumento_archivistico_id_instrumento`),
  CONSTRAINT `subseries_documentales_ibfk_1` FOREIGN KEY (`Ra_registro_instrumento_archivistico_id_instrumento`) REFERENCES `ra_registro_instrumento_archivistico` (`id_instrumento`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=23 DEFAULT CHARSET=latin1;

-- REFERENCIA PARA CLASEDOCUMENTO / UNIDADCONSERVA
CREATE TABLE `ra_tipo_documento` (
  `ID_TIPO_DOCUMENTO` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `DOCUMENTO` varchar(120) NOT NULL,
  `AYUDA_DOCUMENTO` text,
  `ESTADO_DOCUMENTO` int(11) NOT NULL DEFAULT '1',
  `UNIDAD_CONSERVA` varchar(120) DEFAULT NULL,
  PRIMARY KEY (`ID_TIPO_DOCUMENTO`),
  UNIQUE KEY `Nombre_Script` (`DOCUMENTO`)
) ENGINE=InnoDB AUTO_INCREMENT=31 DEFAULT CHARSET=utf8;

-- REFERENCIA PARA TIPODOCUMENTO (DESCRIPTIVO TRD)
CREATE TABLE `tipos_doc_subseries` (
  `Id_Tipos_Doc_SubSeries` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `SubSeries_Documentales_Id_SubSeries` int(10) unsigned NOT NULL,
  `Consecutivo_Tip_Doc` varchar(45) NOT NULL,
  `Descripcion_Documento` varchar(100) NOT NULL,
  `Fecha_Creacion` datetime NOT NULL,
  `Estado_Tipo` int(10) unsigned NOT NULL,
  `PLANTILLA` text,
  `EXTENSION_ARCHIVO` varchar(20) NOT NULL DEFAULT '.DOCX',
  `tipo_doc_trasversal` int(10) unsigned NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id_Tipos_Doc_SubSeries`,`SubSeries_Documentales_Id_SubSeries`),
  UNIQUE KEY `SubSeries_Documentales_Id_SubSeries` (`SubSeries_Documentales_Id_SubSeries`,`Descripcion_Documento`),
  KEY `Tipos_Doc_SubSeries_FKIndex1` (`SubSeries_Documentales_Id_SubSeries`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=latin1;

-- REGLAS DE HOMOLOGACION FUNCIONAL (SCRUM-200)
-- 1) GABINETE DINAMICO (ej. CONTABIL)
-- ID      <- IdAlmacen reservado en system1
-- DISC    <- disco asignado por allocator
-- PAG     <- paginas declaradas/resueltas del documento
-- DBT     <- DA_EXTENSION.ESTADO_NORMAL por extension real
-- IDEX    <- carpeta asignada
-- USER    <- usuario autenticado
-- DATE1   <- fecha transaccion
-- TIME1   <- hora transaccion
--
-- 2) REGISTRO_PRODUCION_DOCUMENTAL
-- DESCRIPCION_TIPO_DOCUMENTO <- TIPODOCUMENTO homologado (TRD/gabinete)
-- NOMBRE_AREA_DEPARTAMENTO, SERIE_DOCUMENTO, SUBSERIE_DOCUMENTO
--   <- request o fallback por metadata TRD (ids)
-- UNIDADCONSERVA <- NULL cuando no exista codigo FK-compatible
--
-- 3) RA_CERT_INDICE_EXPEDIENTE
-- Nombre_documento    <- nombre final fisico (DIG########.EXT)
-- Tipologia_documental<- mismo valor de TIPODOCUMENTO homologado
-- ruta_documento      <- ruta final de almacenamiento (no temporal)

-- =========================================================
-- 001_create_ra_email_tables.sql
-- DDL - Email Dispatch Engine
-- Proyecto: DocuArchiCore
-- Compatible MySQL antiguo
-- =========================================================

SET NAMES utf8;
SET FOREIGN_KEY_CHECKS = 0;

-- =========================================================
-- 1. ra_email_proveedor
-- =========================================================
CREATE TABLE ra_email_proveedor (
 id_email_proveedor INT UNSIGNED NOT NULL AUTO_INCREMENT,
 codigo VARCHAR(50) NOT NULL,
 descripcion_proveedor VARCHAR(150) NOT NULL,
 detalle_proveedor VARCHAR(500) DEFAULT NULL,
 permite_certificado INT NOT NULL DEFAULT 0,
 estado INT NOT NULL DEFAULT 1,
 orden INT DEFAULT 0,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_proveedor),
 UNIQUE KEY uq_email_proveedor_codigo (codigo)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 2. ra_email_tipo_envio
-- =========================================================
CREATE TABLE ra_email_tipo_envio (
 id_email_tipo_envio INT UNSIGNED NOT NULL AUTO_INCREMENT,
 codigo VARCHAR(50) NOT NULL,
 descripcion_tipo_envio VARCHAR(150) NOT NULL,
 detalle_tipo_envio VARCHAR(500) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 orden INT DEFAULT 0,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_tipo_envio),
 UNIQUE KEY uq_email_tipo_envio_codigo (codigo)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 3. ra_email_estado_catalogo
-- =========================================================
CREATE TABLE ra_email_estado_catalogo (
 id_email_estado_catalogo INT UNSIGNED NOT NULL AUTO_INCREMENT,
 codigo VARCHAR(50) NOT NULL,
 descripcion_estado VARCHAR(150) NOT NULL,
 detalle_estado VARCHAR(500) DEFAULT NULL,
 es_estado_final INT NOT NULL DEFAULT 0,
 estado INT NOT NULL DEFAULT 1,
 orden INT DEFAULT 0,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_estado_catalogo),
 UNIQUE KEY uq_email_estado_catalogo_codigo (codigo)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 4. ra_email_proceso
-- =========================================================
CREATE TABLE ra_email_proceso (
 id_email_proceso INT UNSIGNED NOT NULL AUTO_INCREMENT,
 codigo VARCHAR(80) NOT NULL,
 descripcion_proceso VARCHAR(150) NOT NULL,
 detalle_proceso VARCHAR(500) DEFAULT NULL,
 proveedor_envio_defecto VARCHAR(50) NOT NULL DEFAULT 'AZURE_ACS',
 tipo_envio_defecto VARCHAR(50) NOT NULL DEFAULT 'NORMAL',
 requiere_certificado INT NOT NULL DEFAULT 0,
 requiere_radicado INT NOT NULL DEFAULT 0,
 referencia_principal VARCHAR(50) DEFAULT NULL,
 entidad_negocio_sugerida VARCHAR(100) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 orden INT DEFAULT 0,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_proceso),
 UNIQUE KEY uq_email_proceso_codigo (codigo),
 KEY idx_email_proceso_proveedor (proveedor_envio_defecto),
 KEY idx_email_proceso_tipo_envio (tipo_envio_defecto),
 CONSTRAINT fk_email_proceso_proveedor_codigo
  FOREIGN KEY (proveedor_envio_defecto)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT,
 CONSTRAINT fk_email_proceso_tipo_envio
  FOREIGN KEY (tipo_envio_defecto)
  REFERENCES ra_email_tipo_envio (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 5. ra_email_outbox
-- =========================================================
CREATE TABLE ra_email_outbox (
 id_email_outbox INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_proceso INT UNSIGNED DEFAULT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 idempotency_key VARCHAR(180) DEFAULT NULL,
 proveedor_envio VARCHAR(50) NOT NULL DEFAULT 'AZURE_ACS',
 tipo_envio VARCHAR(50) NOT NULL DEFAULT 'NORMAL',
 requiere_certificado INT NOT NULL DEFAULT 0,
 from_email VARCHAR(255) NOT NULL,
 from_name VARCHAR(255) DEFAULT NULL,
 to_emails TEXT NOT NULL,
 cc_emails TEXT DEFAULT NULL,
 bcc_emails TEXT DEFAULT NULL,
 subject VARCHAR(500) NOT NULL,
 html_body LONGTEXT DEFAULT NULL,
 text_body LONGTEXT DEFAULT NULL,
 estado_envio VARCHAR(50) NOT NULL DEFAULT 'EN_COLA',
 intento INT NOT NULL DEFAULT 0,
 provider_message_id VARCHAR(150) DEFAULT NULL,
 queued_at DATETIME DEFAULT NULL,
 last_attempt_at DATETIME DEFAULT NULL,
 sent_at DATETIME DEFAULT NULL,
 delivered_at DATETIME DEFAULT NULL,
 failed_at DATETIME DEFAULT NULL,
 error_code VARCHAR(120) DEFAULT NULL,
 error_message TEXT DEFAULT NULL,
 id_email_outbox_origen INT UNSIGNED DEFAULT NULL,
 message_id_origen VARCHAR(80) DEFAULT NULL,
 tipo_operacion VARCHAR(30) NOT NULL DEFAULT 'ENVIO',
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_outbox),
 UNIQUE KEY uq_email_outbox_message_id (message_id),
 KEY idx_email_outbox_correlation_id (correlation_id),
 KEY idx_email_outbox_numero_radicado (numero_radicado),
 KEY idx_email_outbox_entidad (entidad_negocio, id_entidad_negocio),
 KEY idx_email_outbox_referencia_funcional (referencia_funcional),
 KEY idx_email_outbox_codigo_proceso (codigo_proceso),
 KEY idx_email_outbox_estado_envio (estado_envio),
 KEY idx_email_outbox_idempotency_key (idempotency_key),
 KEY idx_email_outbox_proceso (id_email_proceso),
 KEY idx_email_outbox_origen (id_email_outbox_origen),
 KEY idx_email_outbox_message_origen (message_id_origen),
 KEY idx_email_outbox_tipo_operacion (tipo_operacion),
 CONSTRAINT fk_email_outbox_proceso
  FOREIGN KEY (id_email_proceso)
  REFERENCES ra_email_proceso (id_email_proceso),
 CONSTRAINT fk_email_outbox_origen
  FOREIGN KEY (id_email_outbox_origen)
  REFERENCES ra_email_outbox (id_email_outbox),
 CONSTRAINT fk_email_outbox_proveedor
  FOREIGN KEY (proveedor_envio)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT,
 CONSTRAINT fk_email_outbox_tipo_envio
  FOREIGN KEY (tipo_envio)
  REFERENCES ra_email_tipo_envio (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 6. ra_email_idempotencia
-- =========================================================
CREATE TABLE ra_email_idempotencia (
 id_email_idempotencia INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED DEFAULT NULL,
 idempotency_key VARCHAR(180) NOT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_idempotencia),
 UNIQUE KEY uq_email_idempotencia_key (idempotency_key),
 KEY idx_email_idempotencia_outbox (id_email_outbox),
 KEY idx_email_idempotencia_message_id (message_id),
 KEY idx_email_idempotencia_correlation_id (correlation_id),
 KEY idx_email_idempotencia_numero_radicado (numero_radicado),
 KEY idx_email_idempotencia_entidad (entidad_negocio, id_entidad_negocio),
 CONSTRAINT fk_email_idempotencia_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 7. ra_email_estado
-- =========================================================
CREATE TABLE ra_email_estado (
 id_email_estado INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED DEFAULT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 estado_envio VARCHAR(50) NOT NULL,
 proveedor_envio VARCHAR(50) DEFAULT NULL,
 tipo_envio VARCHAR(50) DEFAULT NULL,
 provider_message_id VARCHAR(150) DEFAULT NULL,
 intento INT DEFAULT NULL,
 error_code VARCHAR(120) DEFAULT NULL,
 error_message TEXT DEFAULT NULL,
 observacion VARCHAR(500) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_estado),
 KEY idx_email_estado_outbox (id_email_outbox),
 KEY idx_email_estado_message_id (message_id),
 KEY idx_email_estado_correlation_id (correlation_id),
 KEY idx_email_estado_numero_radicado (numero_radicado),
 KEY idx_email_estado_entidad (entidad_negocio, id_entidad_negocio),
 KEY idx_email_estado_referencia_funcional (referencia_funcional),
 KEY idx_email_estado_estado_envio (estado_envio),
 CONSTRAINT fk_email_estado_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox),
 CONSTRAINT fk_email_estado_proveedor
  FOREIGN KEY (proveedor_envio)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT,
 CONSTRAINT fk_email_estado_tipo_envio
  FOREIGN KEY (tipo_envio)
  REFERENCES ra_email_tipo_envio (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 8. ra_email_dlq
-- =========================================================
CREATE TABLE ra_email_dlq (
 id_email_dlq INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED DEFAULT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 proveedor_envio VARCHAR(50) DEFAULT NULL,
 tipo_envio VARCHAR(50) DEFAULT NULL,
 payload LONGTEXT NOT NULL,
 intento INT NOT NULL DEFAULT 0,
 error_code VARCHAR(120) DEFAULT NULL,
 error_message TEXT DEFAULT NULL,
 fallido_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 reprocesado INT NOT NULL DEFAULT 0,
 reprocesado_at DATETIME DEFAULT NULL,
 reprocesado_by VARCHAR(50) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at DATETIME DEFAULT NULL,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_dlq),
 KEY idx_email_dlq_outbox (id_email_outbox),
 KEY idx_email_dlq_message_id (message_id),
 KEY idx_email_dlq_correlation_id (correlation_id),
 KEY idx_email_dlq_numero_radicado (numero_radicado),
 KEY idx_email_dlq_entidad (entidad_negocio, id_entidad_negocio),
 KEY idx_email_dlq_reprocesado (reprocesado),
 CONSTRAINT fk_email_dlq_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox),
 CONSTRAINT fk_email_dlq_proveedor
  FOREIGN KEY (proveedor_envio)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT,
 CONSTRAINT fk_email_dlq_tipo_envio
  FOREIGN KEY (tipo_envio)
  REFERENCES ra_email_tipo_envio (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 9. ra_email_evidencia_certificada
-- =========================================================
CREATE TABLE ra_email_evidencia_certificada (
 id_email_evidencia_certificada INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED DEFAULT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 certimail_message_id VARCHAR(150) DEFAULT NULL,
 destinatario_original VARCHAR(255) NOT NULL,
 destinatario_certificado VARCHAR(300) NOT NULL,
 ruta_acuse_pdf VARCHAR(500) DEFAULT NULL,
 ruta_cadena_custodia_xml VARCHAR(500) DEFAULT NULL,
 hash_acuse_pdf VARCHAR(128) DEFAULT NULL,
 hash_cadena_custodia_xml VARCHAR(128) DEFAULT NULL,
 fecha_envio DATETIME DEFAULT NULL,
 fecha_entrega DATETIME DEFAULT NULL,
 fecha_apertura DATETIME DEFAULT NULL,
 fecha_estampado_legal DATETIME DEFAULT NULL,
 estado_traza_smtp VARCHAR(120) DEFAULT NULL,
 estado_evidencia VARCHAR(50) NOT NULL DEFAULT 'PENDIENTE',
 observacion VARCHAR(500) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_evidencia_certificada),
 KEY idx_email_evidencia_outbox (id_email_outbox),
 KEY idx_email_evidencia_message_id (message_id),
 KEY idx_email_evidencia_correlation_id (correlation_id),
 KEY idx_email_evidencia_numero_radicado (numero_radicado),
 KEY idx_email_evidencia_entidad (entidad_negocio, id_entidad_negocio),
 KEY idx_email_evidencia_certimail (certimail_message_id),
 KEY idx_email_evidencia_estado (estado_evidencia),
 CONSTRAINT fk_email_evidencia_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- =========================================================
-- 10. ra_email_webhook_evento
-- Control de duplicidad de eventos externos
-- EMAIL-09
-- =========================================================
CREATE TABLE ra_email_webhook_evento (
 id_email_webhook_evento INT UNSIGNED NOT NULL AUTO_INCREMENT,
 proveedor_envio VARCHAR(50) NOT NULL,
 event_id VARCHAR(150) NOT NULL,
 event_type VARCHAR(150) DEFAULT NULL,
 message_id VARCHAR(80) DEFAULT NULL,
 correlation_id VARCHAR(120) DEFAULT NULL,
 provider_message_id VARCHAR(150) DEFAULT NULL,
 certimail_message_id VARCHAR(150) DEFAULT NULL,
 estado_externo VARCHAR(100) DEFAULT NULL,
 estado_interno VARCHAR(50) DEFAULT NULL,
 payload LONGTEXT DEFAULT NULL,
 procesado INT NOT NULL DEFAULT 0,
 procesado_at DATETIME DEFAULT NULL,
 error_code VARCHAR(120) DEFAULT NULL,
 error_message TEXT DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_webhook_evento),
 UNIQUE KEY uq_email_webhook_evento_provider_event (proveedor_envio, event_id),
 KEY idx_email_webhook_message_id (message_id),
 KEY idx_email_webhook_correlation_id (correlation_id),
 KEY idx_email_webhook_provider_message (provider_message_id),
 KEY idx_email_webhook_certimail (certimail_message_id),
 KEY idx_email_webhook_estado_interno (estado_interno),
 CONSTRAINT fk_email_webhook_proveedor
  FOREIGN KEY (proveedor_envio)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

SET FOREIGN_KEY_CHECKS = 1;

-- =========================================================
-- 002_seed_ra_email_catalogos.sql
-- Seed base - Email Dispatch Engine
-- Proyecto: DocuArchiCore
-- =========================================================

SET NAMES utf8;

-- =========================================================
-- 1. ra_email_proveedor
-- =========================================================
INSERT INTO ra_email_proveedor
(
 codigo,
 descripcion_proveedor,
 detalle_proveedor,
 permite_certificado,
 estado,
 orden,
 created_by
)
VALUES
(
 'AZURE_ACS',
 'Azure Communication Services',
 'Proveedor de correos electronicos transaccionales mediante Azure Communication Services.',
 0,
 1,
 1,
 'system'
),
(
 'CERTIMAIL',
 'Certimail',
 'Proveedor de correo electronico certificado con acuse PDF, XML de cadena de custodia y trazabilidad SMTP.',
 1,
 1,
 2,
 'system'
)
ON DUPLICATE KEY UPDATE
 descripcion_proveedor = VALUES(descripcion_proveedor),
 detalle_proveedor = VALUES(detalle_proveedor),
 permite_certificado = VALUES(permite_certificado),
 estado = VALUES(estado),
 orden = VALUES(orden),
 updated_at = NOW();

-- =========================================================
-- 2. ra_email_tipo_envio
-- =========================================================
INSERT INTO ra_email_tipo_envio
(
 codigo,
 descripcion_tipo_envio,
 detalle_tipo_envio,
 estado,
 orden,
 created_by
)
VALUES
(
 'NORMAL',
 'Correo normal',
 'Correo electronico transaccional sin certificacion probatoria.',
 1,
 1,
 'system'
),
(
 'CERTIFICADO',
 'Correo certificado',
 'Correo electronico certificado con evidencia probatoria y trazabilidad legal.',
 1,
 2,
 'system'
)
ON DUPLICATE KEY UPDATE
 descripcion_tipo_envio = VALUES(descripcion_tipo_envio),
 detalle_tipo_envio = VALUES(detalle_tipo_envio),
 estado = VALUES(estado),
 orden = VALUES(orden),
 updated_at = NOW();

-- =========================================================
-- 3. ra_email_estado_catalogo
-- =========================================================
INSERT INTO ra_email_estado_catalogo
(
 codigo,
 descripcion_estado,
 detalle_estado,
 es_estado_final,
 estado,
 orden,
 created_by
)
VALUES
(
 'EN_COLA',
 'En cola',
 'Correo recibido por el sistema y pendiente de procesamiento.',
 0,
 1,
 1,
 'system'
),
(
 'ENVIANDO',
 'Enviando',
 'El Worker tomo el mensaje e inicio el envio.',
 0,
 1,
 2,
 'system'
),
(
 'ENVIADO',
 'Enviado',
 'El proveedor acepto el correo para envio.',
 0,
 1,
 3,
 'system'
),
(
 'ENTREGADO',
 'Entregado',
 'El proveedor confirmo entrega al destinatario.',
 1,
 1,
 4,
 'system'
),
(
 'ABIERTO',
 'Abierto',
 'El destinatario abrio el correo.',
 1,
 1,
 5,
 'system'
),
(
 'RECHAZADO',
 'Rechazado',
 'El proveedor o destinatario rechazo el correo.',
 1,
 1,
 6,
 'system'
),
(
 'REBOTADO',
 'Rebotado',
 'El servidor destino devolvio el correo.',
 1,
 1,
 7,
 'system'
),
(
 'REINTENTO',
 'Reintento',
 'El envio fallo temporalmente y sera reprocesado.',
 0,
 1,
 8,
 'system'
),
(
 'FALLIDO',
 'Fallido',
 'El envio fallo definitivamente.',
 1,
 1,
 9,
 'system'
),
(
 'DLQ',
 'DLQ',
 'Correo enviado a cola de fallos definitivos.',
 1,
 1,
 10,
 'system'
)
ON DUPLICATE KEY UPDATE
 descripcion_estado = VALUES(descripcion_estado),
 detalle_estado = VALUES(detalle_estado),
 es_estado_final = VALUES(es_estado_final),
 estado = VALUES(estado),
 orden = VALUES(orden),
 updated_at = NOW();

-- =========================================================
-- 4. ra_email_proceso
-- =========================================================
INSERT INTO ra_email_proceso
(
 codigo,
 descripcion_proceso,
 detalle_proceso,
 proveedor_envio_defecto,
 tipo_envio_defecto,
 requiere_certificado,
 requiere_radicado,
 referencia_principal,
 entidad_negocio_sugerida,
 estado,
 orden,
 created_by
)
VALUES
(
 'LOGIN_OTP',
 'Inicio de sesion OTP',
 'Envio de codigo OTP para autenticacion.',
 'AZURE_ACS',
 'NORMAL',
 0,
 0,
 'ID_USUARIO',
 'usuarios',
 1,
 1,
 'system'
),
(
 'RECUPERACION_CLAVE',
 'Recuperacion de contrasena',
 'Correo para recuperacion o cambio de contrasena.',
 'AZURE_ACS',
 'NORMAL',
 0,
 0,
 'ID_USUARIO',
 'usuarios',
 1,
 2,
 'system'
),
(
 'NOTIFICACION_TAREA_WORKFLOW',
 'Notificacion tarea workflow',
 'Notificacion de asignacion o movimiento de tarea workflow.',
 'AZURE_ACS',
 'NORMAL',
 0,
 0,
 'ID_TAREA_WF',
 'workflow_tarea',
 1,
 3,
 'system'
),
(
 'ALERTA_VENCIMIENTO',
 'Alerta de vencimiento',
 'Alerta preventiva de vencimiento de tarea o termino.',
 'AZURE_ACS',
 'NORMAL',
 0,
 0,
 'ID_TAREA_WF',
 'workflow_tarea',
 1,
 4,
 'system'
),
(
 'RESPUESTA_CORRESPONDENCIA',
 'Respuesta correspondencia',
 'Respuesta oficial de correspondencia.',
 'CERTIMAIL',
 'CERTIFICADO',
 1,
 1,
 'RADICADO',
 'ra_respuesta_radicado',
 1,
 5,
 'system'
),
(
 'RADICACION_ENTRADA',
 'Radicacion entrada',
 'Confirmacion de radicacion de entrada.',
 'AZURE_ACS',
 'NORMAL',
 0,
 1,
 'RADICADO',
 'ra_radicado_entrada',
 1,
 6,
 'system'
),
(
 'RADICACION_SALIDA',
 'Radicacion salida',
 'Notificacion de radicacion de salida.',
 'CERTIMAIL',
 'CERTIFICADO',
 1,
 1,
 'RADICADO',
 'ra_radicado_salida',
 1,
 7,
 'system'
),
(
 'ENVIO_DOCUMENTO_OFICIAL',
 'Envio documento oficial',
 'Envio de documentos oficiales con trazabilidad probatoria.',
 'CERTIMAIL',
 'CERTIFICADO',
 1,
 1,
 'RADICADO',
 'documento_oficial',
 1,
 8,
 'system'
)
ON DUPLICATE KEY UPDATE
 descripcion_proceso = VALUES(descripcion_proceso),
 detalle_proceso = VALUES(detalle_proceso),
 proveedor_envio_defecto = VALUES(proveedor_envio_defecto),
 tipo_envio_defecto = VALUES(tipo_envio_defecto),
 requiere_certificado = VALUES(requiere_certificado),
 requiere_radicado = VALUES(requiere_radicado),
 referencia_principal = VALUES(referencia_principal),
 entidad_negocio_sugerida = VALUES(entidad_negocio_sugerida),
 estado = VALUES(estado),
 orden = VALUES(orden),
 updated_at = NOW();
