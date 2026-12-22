-- Solo lectura. Resultado/restauracion real de scrum433-iv-414d333cfc6f4bbe868cbce2c769a758.
SELECT id,context_status,context_version,inventory_complete,documents_found,documents_partial FROM ra_contex_solic_context_index WHERE id=43;

SELECT id,id_documento,extraction_status,source_version,extraction_ref,fragment_count,metadata_json FROM ra_contex_solic_document_index WHERE context_id=43 ORDER BY id;

SELECT f.id,f.fragment_id,f.extraction_ref,f.source_file_ref,f.page_number FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id WHERE d.context_id=43 ORDER BY f.id;

SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key='b1fdbf6abf1badb9ef7427835a7ecef96311ba3682a3a7d7a2d6686b93099802' ORDER BY id;

SELECT id,event_status,retry_count,error_code,lease_owner,lease_until FROM ra_contex_solic_document_event WHERE context_id=43 AND event_type='solicitud-reconcile';

SELECT ID,ENLASE,ID_INVENTARIO_DOCUMENTAL FROM CORRESPO WHERE ID IN (8258,8259) ORDER BY ID;

SELECT USUARIOS_DA_Clave_Usuario,NOMBRE_GABINETE,CONSULTA_IMAGEN FROM permisos_usuarios_gabinetes WHERE USUARIOS_DA_Clave_Usuario=8 AND NOMBRE_GABINETE='CORRESPO';

SELECT p.GRUPOS_DA_Clave_Grupo,p.NOMBRE_GABINETE,p.CONSULTA_IMAGEN FROM permisos_grupos_gabinetes p JOIN relacion_usu_grup r ON r.GRUPOS_DA_Clave_Grupo=p.GRUPOS_DA_Clave_Grupo WHERE r.USUARIOS_DA_Clave_Usuario=8 AND p.NOMBRE_GABINETE='CORRESPO';

SELECT i.id,i.status,i.document_id,i.content_version,i.dedupe_key,d.id AS dispatch_id,d.ocr_job_id FROM ra_docproc_storage_intent i JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id WHERE i.scope_key='scrum433-e2ed-3669a2ee26ff4bb59d365952eb5b1573' ORDER BY d.id;
