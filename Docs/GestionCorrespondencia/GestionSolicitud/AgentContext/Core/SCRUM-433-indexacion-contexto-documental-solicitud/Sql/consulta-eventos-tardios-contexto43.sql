-- Solo lectura. Ejecución real scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573.
-- Se espera contexto43 partial/revision5, cuatro referencias y checkpoint5.
SELECT id,context_status,inventory_complete,documents_found,documents_ready,documents_partial,context_version FROM ra_contex_solic_context_index WHERE id=43;

SELECT id,id_documento,extraction_status,source_version,extraction_ref,fragment_count FROM ra_contex_solic_document_index WHERE context_id=43 ORDER BY id;

SELECT f.id,f.document_context_id,f.fragment_id,f.source_file_ref,f.page_number,f.extraction_ref FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id WHERE d.context_id=43 ORDER BY f.id;

SELECT id,event_key,event_type,event_status,payload_json FROM ra_contex_solic_document_event WHERE context_id=43 AND event_type='projection' ORDER BY id;

SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key='b1fdbf6abf1badb9ef7427835a7ecef96311ba3682a3a7d7a2d6686b93099802' ORDER BY id;
