-- Solo para CTX creado y validado por el fixture SCRUM-496.
-- El ejecutor sustituye ESQUEMA_DA_PROPIO por el nombre exacto del esquema sintético propio.
INSERT IGNORE INTO tipo_doc_entrante SELECT * FROM {{ESQUEMA_DA_PROPIO}}.tipo_doc_entrante;
UPDATE tipo_doc_entrante SET system_plantilla_radicado_id_plantilla=19001 WHERE id_Tipo_Doc_Entrante=9001;
UPDATE tipo_doc_entrante SET system_plantilla_radicado_id_plantilla=19999 WHERE id_Tipo_Doc_Entrante=9999;
