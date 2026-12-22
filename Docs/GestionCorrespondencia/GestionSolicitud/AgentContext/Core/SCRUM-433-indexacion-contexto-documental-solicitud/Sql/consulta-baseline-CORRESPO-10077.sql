-- Solo lectura. Baseline real scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e.
SELECT id,context_status,inventory_complete,documents_found,documents_ready,context_version FROM ra_contex_solic_context_index WHERE id=44;

SELECT id,id_documento,gabinete,extraction_status,source_version,extraction_ref,fragment_count FROM ra_contex_solic_document_index WHERE context_id=44 ORDER BY id;

SELECT f.id,f.document_context_id,f.fragment_id,f.source_file_ref,f.page_number,f.extraction_ref FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id WHERE d.context_id=44 ORDER BY f.id;

SELECT id,status,profile_config_id,error_code FROM ra_ocr_job WHERE id=156;

SELECT id,ocr_job_id,page_number,chunk_index,CHAR_LENGTH(chunk_text) AS characters,chunk_hash FROM ra_ocr_text_chunk WHERE ocr_job_id=156 ORDER BY chunk_index,id;

SELECT id,scope_key,document_id,status,content_version,dedupe_key FROM ra_docproc_storage_intent WHERE id=33;
