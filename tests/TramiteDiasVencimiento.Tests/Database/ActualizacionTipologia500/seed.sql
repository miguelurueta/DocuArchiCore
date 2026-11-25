-- IDs y textos sintéticos. La subserie del catálogo difiere intencionalmente de la regla.
INSERT INTO ra_dig_config_digitalizacion VALUES (7,3,NULL,0),(8,NULL,4,1);
INSERT INTO ra_dig_tipos_docum_lista_chequeo VALUES (71,3,NULL,8,45,10,45,1,1);
INSERT INTO tipo_doc_series VALUES (45,8,'Tipologia sintetica',99),(45,9,'Otro catalogo',NULL),(46,8,'Tipologia sintetica',NULL);
INSERT INTO series_documentales VALUES (8,2,'Serie sintetica');
INSERT INTO areas_depart_radicacion VALUES (2,'Area sintetica');
INSERT INTO subseries_documentales VALUES (10,8,'Subserie de regla'),(99,8,'Subserie del catalogo');
INSERT INTO tipos_doc_subseries VALUES (45,10,'Subtipologia sintetica');
INSERT INTO system1 VALUES (7,'gab_sintetico');
INSERT INTO gab_sintetico VALUES (123,'RAD-SINTETICO',2,'Area sintetica',8,'Serie sintetica',10,'Subserie de regla',45,'Tipologia sintetica',0);
INSERT INTO registro_producion_documental VALUES (456,123,'gab_sintetico',2,'Area sintetica',8,'Serie sintetica',10,'Subserie de regla',45,'Tipologia sintetica',NULL,0,0,0);
