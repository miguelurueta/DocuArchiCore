-- Solo lectura. IDs de la E2E real aprobada; sin DDL ni cambios de datos.
SELECT id,radicado,id_tarea_wf,context_status,inventory_complete,documents_found,documents_ready,documents_failed,context_version FROM ra_contex_solic_context_index WHERE id=38;

SELECT id,context_id,id_documento,gabinete,extraction_status,fragment_count,source_version,extraction_ref FROM ra_contex_solic_document_index WHERE id=61;

SELECT id,fragment_id,page_number,extraction_ref FROM ra_contex_solic_document_fragment WHERE document_context_id=61 ORDER BY selection_order,id;

SELECT id,status,provider,profile_config_id,error_code FROM ra_office_job WHERE id=89;

SELECT id,office_job_id,artifact_id,chunk_index,char_start,char_end,CHAR_LENGTH(chunk_text) AS text_characters,chunk_hash FROM ra_office_text_chunk WHERE office_job_id=89 ORDER BY chunk_index,id;

SELECT id,status,profile_key,profile_version,last_error_code FROM ra_docproc_storage_intent WHERE id=24;

SELECT id,event_status,retry_count,lease_owner,lease_until,processed_at,error_code FROM ra_contex_solic_document_event WHERE context_id=38 AND event_type='solicitud-reconcile';

-- Texto real extraído (puede contener información privada):
SELECT id,chunk_index,chunk_text FROM ra_office_text_chunk WHERE office_job_id=89 ORDER BY chunk_index,id;
