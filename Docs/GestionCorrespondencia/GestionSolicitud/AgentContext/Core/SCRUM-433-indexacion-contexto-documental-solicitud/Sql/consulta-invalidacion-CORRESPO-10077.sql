-- Solo lectura. Ejecucion real scrum433-m10077-b1e366f001264046a1dbc3c9f67e6dee.
-- La extraccion OCR historica permanece; el indice ya no la referencia.
SELECT ID,DISC,IDEX,PAG,ENLASE FROM CORRESPO WHERE ID=10077;

SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL,ESTADO_ELIMINA_PRODUCION_DOCUMENTAL FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=23367;

SELECT id,context_status,inventory_complete,documents_found,documents_ready,context_version FROM ra_contex_solic_context_index WHERE id=44;

SELECT id,context_id,id_documento,gabinete,extraction_status,source_version,extraction_ref,fragment_count,metadata_json FROM ra_contex_solic_document_index WHERE id=72 AND context_id=44;

SELECT id,fragment_id,page_number,extraction_ref FROM ra_contex_solic_document_fragment WHERE document_context_id=72;

SELECT id,status,revision,content_version,dedupe_key,last_error_code FROM ra_docproc_storage_intent WHERE id=33;

SELECT id,status,error_code FROM ra_ocr_job WHERE id=156;

SELECT id,ocr_job_id,page_number,chunk_index,CHAR_LENGTH(chunk_text) AS characters,chunk_hash FROM ra_ocr_text_chunk WHERE ocr_job_id=156 ORDER BY chunk_index,id;

SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key='077826a2392cb9c1c372239b9a681c62f9e811fe5cf538fc80828810d8999f8b' ORDER BY id;

SELECT id,event_status,retry_count,next_attempt_at,error_code FROM ra_contex_solic_document_event WHERE context_id=44 AND event_type='solicitud-reconcile' ORDER BY id;

SELECT Id_log_docuarchi AS audit_id,id_tran,GABINETE,desc_op,MODULO_REGISTRO,DATE_TRANS,HORA_REGISTRO FROM logdocuarchi WHERE id_tran=10077 AND UPPER(GABINETE)='CORRESPO' ORDER BY Id_log_docuarchi;
