-- Solo lectura. Instancia local, base docuarchi, alias de aplicación DA.
USE docuarchi;

-- Los dos documentos originales siguen almacenados y con intención ready.
SELECT ID FROM CORRESPO WHERE ID IN (10043,10047,10050);
SELECT id,scope_key,cabinet,document_id,status,manifest_id,request_id
FROM ra_docproc_storage_intent
WHERE cabinet='CORRESPO' AND document_id IN (10043,10047,10050)
ORDER BY id;

-- OCR solicitado explícitamente para el documento escaneado 10050.
-- Los documentos 10043 y 10047 no tenían jobs al comprobarlos.
SELECT j.id AS docproc_job_id,j.stored_alias,j.stored_gabinete,
       j.stored_id_documento,j.status AS docproc_status,j.input_file_path,
       j.processor_job_id AS ocr_job_id,o.status AS ocr_status,o.error_code
FROM ra_docproc_job j
LEFT JOIN ra_ocr_job o ON o.id=j.processor_job_id
WHERE j.stored_gabinete='CORRESPO'
  AND j.stored_id_documento IN (10043,10047,10050)
ORDER BY j.id;

SELECT id,artifact_type,artifact_path,size_bytes,artifact_hash
FROM ra_ocr_artifact WHERE ocr_job_id=129 ORDER BY id;

SELECT artifact_id,chunk_index,chunk_text
FROM ra_ocr_text_chunk WHERE ocr_job_id=129 ORDER BY chunk_index;

-- La solicitud manual no enlaza ni despacha las intenciones originales.
SELECT l.intent_id,l.docproc_job_id,l.docproc_artifact_id
FROM ra_docproc_storage_extraction_link l
JOIN ra_docproc_storage_intent i ON i.id=l.intent_id
WHERE i.cabinet='CORRESPO' AND i.document_id IN (10043,10047,10050);
