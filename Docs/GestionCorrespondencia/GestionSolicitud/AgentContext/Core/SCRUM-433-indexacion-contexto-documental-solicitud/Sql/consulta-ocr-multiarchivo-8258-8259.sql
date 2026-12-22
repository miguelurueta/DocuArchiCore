-- Solo lectura. Ejecución real scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649. Sin DDL.
SELECT id,radicado,id_tarea_wf,context_status,inventory_complete,documents_found,documents_ready,documents_partial,documents_pending,context_version FROM ra_contex_solic_context_index WHERE id=42;

SELECT id,context_id,id_documento,gabinete,extraction_status,fragment_count,source_version,extraction_ref FROM ra_contex_solic_document_index WHERE context_id=42 ORDER BY id_documento;

SELECT f.id,f.document_context_id,f.fragment_id,f.source_file_ref,f.page_number,f.extraction_ref FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id WHERE d.context_id=42 ORDER BY d.id_documento,f.selection_order,f.id;

SELECT i.id AS intent_id,i.document_id,f.id AS manifest_file_id,f.ordinal,f.logical_file_id,f.file_hash,f.size_bytes,d.docproc_job_id,d.ocr_job_id,j.status AS job_status FROM ra_docproc_storage_intent i JOIN ra_docproc_storage_manifest_file f ON f.manifest_id=i.manifest_id JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id AND d.manifest_file_id=f.id JOIN ra_ocr_job j ON j.id=d.ocr_job_id WHERE i.id IN (29,30) ORDER BY i.document_id,f.ordinal;

SELECT id,ocr_job_id,chunk_index,page_number,char_start,char_end,CHAR_LENGTH(chunk_text) AS text_characters,chunk_hash FROM ra_ocr_text_chunk WHERE ocr_job_id IN (148,149,150,151) ORDER BY ocr_job_id,chunk_index,id;

SELECT id,document_id,status,content_version,dedupe_key FROM ra_docproc_storage_intent WHERE id IN (29,30) ORDER BY document_id;

SELECT id,event_status,retry_count,lease_owner,lease_until,processed_at,error_code FROM ra_contex_solic_document_event WHERE context_id=42 AND event_type='solicitud-reconcile';

-- Texto real por archivo y página; page_number es local al archivo, no la posición global del conjunto.
SELECT ocr_job_id,chunk_index,page_number,chunk_text FROM ra_ocr_text_chunk WHERE ocr_job_id IN (148,149,150,151) ORDER BY ocr_job_id,chunk_index,id;
