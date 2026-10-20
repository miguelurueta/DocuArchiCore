INSERT INTO ra_tipo_expediente VALUES (1, 1, 'Tipo', 0);
INSERT INTO tipos_unidad_documental VALUES (1, 'Unidad documental');
INSERT INTO ra_registro_instrumento_archivistico VALUES (1, 1, 1, 1);
INSERT INTO ra_de_tipos_ciclos_archivo VALUES (1, 1, 'Gestion');
INSERT INTO registro_organigrama VALUES (1, 1, 'Organigrama');
INSERT INTO areas_depart_radicacion VALUES (1, 1, 1, 1, 'Area');
INSERT INTO series_documentales VALUES (1, 1, 1, 1, 'Serie');
INSERT INTO subseries_documentales VALUES
  (1, 1, 1, 1, 1, 'Subserie valida'),
  (2, 2, 1, 1, 1, 'Otra serie'),
  (3, 1, 2, 1, 1, 'Otro instrumento'),
  (4, 1, 1, 0, 1, 'Inactiva'),
  (5, 1, 1, 1, 0, 'No publica');
INSERT INTO ra_ruta_expediente VALUES (1, '/isolated-test');
INSERT INTO remit_dest_interno VALUES (1, 'Autor', 'Cargo');
INSERT INTO empresa_gestion_documental VALUES (1, 'Entidad');
