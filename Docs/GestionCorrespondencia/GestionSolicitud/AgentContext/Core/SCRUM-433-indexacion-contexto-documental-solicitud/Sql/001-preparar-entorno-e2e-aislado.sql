-- PROPUESTA RETIRADA DE LA RUTA ACTIVA: no aplicar para continuar SCRUM-433.
-- Antecedente no ejecutado; se reutilizan E2E existentes sobre datos reales.
-- SCRUM-433: entorno local aislado para E2E con workers reales.
-- Aplicacion manual por el usuario. El agente no ejecuta este DDL.
-- No es una migracion de producto: ra_contex_solic_* y la tabla de respuesta ya existen.
-- Origen comprobado: docuarchi. Destino exclusivo de pruebas: scrum433_e2e.
-- Copia estructuras existentes; no copia documentos, texto, jobs ni colas de produccion.
-- Las copias de identidad/metadatos se limitan al actor y gabinete usados en el E2E previo.
-- Ejecutar sobre un destino nuevo; una segunda ejecucion debe detenerse por objeto existente.
CREATE DATABASE `scrum433_e2e` CHARACTER SET utf8 COLLATE utf8_bin;
USE `scrum433_e2e`;

CREATE TABLE `correspo` LIKE `docuarchi`.`correspo`;
CREATE TABLE `da_extension` LIKE `docuarchi`.`da_extension`;
CREATE TABLE `detalle_gabienete` LIKE `docuarchi`.`detalle_gabienete`;
CREATE TABLE `disco_detalle` LIKE `docuarchi`.`disco_detalle`;
CREATE TABLE `logdocuarchi` LIKE `docuarchi`.`logdocuarchi`;
CREATE TABLE `permisos_grupos_gabinetes` LIKE `docuarchi`.`permisos_grupos_gabinetes`;
CREATE TABLE `permisos_usuarios_gabinetes` LIKE `docuarchi`.`permisos_usuarios_gabinetes`;
CREATE TABLE `ra_cert_indice_expediente` LIKE `docuarchi`.`ra_cert_indice_expediente`;
CREATE TABLE `ra_contex_solic_checkpoint` LIKE `docuarchi`.`ra_contex_solic_checkpoint`;
CREATE TABLE `ra_contex_solic_context_index` LIKE `docuarchi`.`ra_contex_solic_context_index`;
CREATE TABLE `ra_contex_solic_document_event` LIKE `docuarchi`.`ra_contex_solic_document_event`;
CREATE TABLE `ra_contex_solic_document_fragment` LIKE `docuarchi`.`ra_contex_solic_document_fragment`;
CREATE TABLE `ra_contex_solic_document_index` LIKE `docuarchi`.`ra_contex_solic_document_index`;
CREATE TABLE `ra_docproc_artifact` LIKE `docuarchi`.`ra_docproc_artifact`;
CREATE TABLE `ra_docproc_event` LIKE `docuarchi`.`ra_docproc_event`;
CREATE TABLE `ra_docproc_job` LIKE `docuarchi`.`ra_docproc_job`;
CREATE TABLE `ra_docproc_storage_admin_operation` LIKE `docuarchi`.`ra_docproc_storage_admin_operation`;
CREATE TABLE `ra_docproc_storage_backfill` LIKE `docuarchi`.`ra_docproc_storage_backfill`;
CREATE TABLE `ra_docproc_storage_dispatch` LIKE `docuarchi`.`ra_docproc_storage_dispatch`;
CREATE TABLE `ra_docproc_storage_dispatch_attempt` LIKE `docuarchi`.`ra_docproc_storage_dispatch_attempt`;
CREATE TABLE `ra_docproc_storage_extraction_link` LIKE `docuarchi`.`ra_docproc_storage_extraction_link`;
CREATE TABLE `ra_docproc_storage_intent` LIKE `docuarchi`.`ra_docproc_storage_intent`;
CREATE TABLE `ra_docproc_storage_manifest` LIKE `docuarchi`.`ra_docproc_storage_manifest`;
CREATE TABLE `ra_docproc_storage_manifest_file` LIKE `docuarchi`.`ra_docproc_storage_manifest_file`;
CREATE TABLE `ra_docproc_storage_policy` LIKE `docuarchi`.`ra_docproc_storage_policy`;
CREATE TABLE `ra_docproc_storage_policy_audit` LIKE `docuarchi`.`ra_docproc_storage_policy_audit`;
CREATE TABLE `ra_docproc_storage_retention_reference` LIKE `docuarchi`.`ra_docproc_storage_retention_reference`;
CREATE TABLE `ra_log_sotorage_compensacion` LIKE `docuarchi`.`ra_log_sotorage_compensacion`;
CREATE TABLE `ra_ocr_artifact` LIKE `docuarchi`.`ra_ocr_artifact`;
CREATE TABLE `ra_ocr_engine_config` LIKE `docuarchi`.`ra_ocr_engine_config`;
CREATE TABLE `ra_ocr_job` LIKE `docuarchi`.`ra_ocr_job`;
CREATE TABLE `ra_ocr_profile_config` LIKE `docuarchi`.`ra_ocr_profile_config`;
CREATE TABLE `ra_ocr_text_chunk` LIKE `docuarchi`.`ra_ocr_text_chunk`;
CREATE TABLE `ra_office_artifact` LIKE `docuarchi`.`ra_office_artifact`;
CREATE TABLE `ra_office_engine_config` LIKE `docuarchi`.`ra_office_engine_config`;
CREATE TABLE `ra_office_job` LIKE `docuarchi`.`ra_office_job`;
CREATE TABLE `ra_office_profile_config` LIKE `docuarchi`.`ra_office_profile_config`;
CREATE TABLE `ra_office_text_chunk` LIKE `docuarchi`.`ra_office_text_chunk`;
CREATE TABLE `ra_respuesta_radicado` LIKE `docuarchi`.`ra_respuesta_radicado`;
CREATE TABLE `ra_tipo_documento` LIKE `docuarchi`.`ra_tipo_documento`;
CREATE TABLE `registro_producion_documental` LIKE `docuarchi`.`registro_producion_documental`;
CREATE TABLE `relacion_usu_grup` LIKE `docuarchi`.`relacion_usu_grup`;
CREATE TABLE `remit_dest_interno` LIKE `docuarchi`.`remit_dest_interno`;
CREATE TABLE `system1` LIKE `docuarchi`.`system1`;
CREATE TABLE `system1rut` LIKE `docuarchi`.`system1rut`;
CREATE TABLE `usuarios_da` LIKE `docuarchi`.`usuarios_da`;

ALTER TABLE `CORRESPO` ENGINE=InnoDB;

-- Metadata para fixtures; la ruta fisica se cambia en el runner al directorio temporal propio antes de almacenar.
INSERT INTO `system1` SELECT * FROM `docuarchi`.`system1` WHERE UPPER(NOMBRE)='CORRESPO';
INSERT INTO `system1rut` SELECT * FROM `docuarchi`.`system1rut` WHERE UPPER(gabinete)='CORRESPO';
INSERT INTO `detalle_gabienete` SELECT * FROM `docuarchi`.`detalle_gabienete` WHERE UPPER(GABINETE)='CORRESPO';
INSERT INTO `disco_detalle` SELECT * FROM `docuarchi`.`disco_detalle` WHERE UPPER(GABINETE)='CORRESPO';
INSERT INTO `remit_dest_interno` SELECT * FROM `docuarchi`.`remit_dest_interno` WHERE id_Remit_Dest_Int=141;
INSERT INTO `usuarios_da` SELECT * FROM `docuarchi`.`usuarios_da` WHERE Clave_Usuario=4;
INSERT INTO `relacion_usu_grup` SELECT * FROM `docuarchi`.`relacion_usu_grup` WHERE USUARIOS_DA_Clave_Usuario=4;
INSERT INTO `permisos_usuarios_gabinetes` SELECT * FROM `docuarchi`.`permisos_usuarios_gabinetes` WHERE USUARIOS_DA_Clave_Usuario=4 AND UPPER(NOMBRE_GABINETE)='CORRESPO';
INSERT INTO `permisos_grupos_gabinetes` SELECT * FROM `docuarchi`.`permisos_grupos_gabinetes` WHERE UPPER(NOMBRE_GABINETE)='CORRESPO';
INSERT INTO `da_extension` SELECT * FROM `docuarchi`.`da_extension` WHERE 1=1;
INSERT INTO `ra_tipo_documento` SELECT * FROM `docuarchi`.`ra_tipo_documento` WHERE 1=1;

-- No activar workers hasta que el runner cambie todas las conexiones al destino y las rutas a su directorio propio.
-- No contiene DROP, TRUNCATE, borrados de datos ni ALTER sobre docuarchi.
