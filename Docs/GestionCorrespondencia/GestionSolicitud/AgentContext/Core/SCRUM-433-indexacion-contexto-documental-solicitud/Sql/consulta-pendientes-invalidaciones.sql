-- Solo lectura. Preparacion de casos pendientes; no acredita E2E.
-- payload_json se proyecta localmente a IDs/origen/radicado/tarea en el inspector.
SELECT c.id AS context_id,c.radicado,c.context_status,c.context_version,c.inventory_complete,c.documents_found,d.id AS association_id,d.id_documento,d.extraction_status,d.fragment_count,d.metadata_json,b.ID AS current_document_id,b.ENLASE AS current_relation,b.ID_INVENTARIO_DOCUMENTAL,b.ID_USUARIO_GESTION FROM ra_contex_solic_context_index c JOIN ra_contex_solic_document_index d ON d.context_id=c.id LEFT JOIN CORRESPO b ON b.ID=d.id_documento WHERE UPPER(d.gabinete)='CORRESPO' AND c.id BETWEEN 1 AND 44 AND d.fragment_count>0 AND d.extraction_status IN ('ready','partial') ORDER BY c.id,d.id LIMIT 80;

SELECT e.id,e.context_id,e.event_status,e.retry_count,e.next_attempt_at,e.error_code,e.payload_json FROM ra_contex_solic_document_event e WHERE e.context_id BETWEEN 1 AND 44 AND e.event_type='solicitud-reconcile' ORDER BY e.context_id,e.id LIMIT 60;

SELECT id_Remit_Dest_Int AS actor_id,Estado_Usuario AS active,Relacion_Da AS da_user_id,Relacion_Workflow AS workflow_user_id,Relacion_Id_Usuario_Radicacion AS radicador_id,Empresa_Gestion_Documental_Id_Empresa AS company_id FROM remit_dest_interno WHERE id_Remit_Dest_Int IN (136,141,194,196) ORDER BY id_Remit_Dest_Int;

SELECT r.USUARIOS_DA_Clave_Usuario AS da_user_id,r.GRUPOS_DA_Clave_Grupo AS group_id FROM relacion_usu_grup r WHERE r.USUARIOS_DA_Clave_Usuario IN (SELECT Relacion_Da FROM remit_dest_interno WHERE id_Remit_Dest_Int IN (136,141,194,196)) ORDER BY r.USUARIOS_DA_Clave_Usuario,r.GRUPOS_DA_Clave_Grupo;

SELECT p.USUARIOS_DA_Clave_Usuario AS da_user_id,p.NOMBRE_GABINETE AS cabinet,p.CONSULTA_IMAGEN AS can_read FROM permisos_usuarios_gabinetes p WHERE p.USUARIOS_DA_Clave_Usuario IN (SELECT Relacion_Da FROM remit_dest_interno WHERE id_Remit_Dest_Int IN (136,141,194,196)) AND UPPER(p.NOMBRE_GABINETE) IN ('CORRESPO','CONTABIL') ORDER BY p.USUARIOS_DA_Clave_Usuario,p.NOMBRE_GABINETE;

SELECT p.GRUPOS_DA_Clave_Grupo AS group_id,p.NOMBRE_GABINETE AS cabinet,p.CONSULTA_IMAGEN AS can_read FROM permisos_grupos_gabinetes p WHERE p.GRUPOS_DA_Clave_Grupo IN (SELECT r.GRUPOS_DA_Clave_Grupo FROM relacion_usu_grup r JOIN remit_dest_interno u ON u.Relacion_Da=r.USUARIOS_DA_Clave_Usuario WHERE u.id_Remit_Dest_Int IN (136,141,194,196)) AND UPPER(p.NOMBRE_GABINETE) IN ('CORRESPO','CONTABIL') ORDER BY p.GRUPOS_DA_Clave_Grupo,p.NOMBRE_GABINETE;

SELECT Usuario_Radicador_id_usuario AS radicador_id,Permiso_Gestion_Respuesta AS can_manage_response FROM perfilar_usuario_radicador WHERE Usuario_Radicador_id_usuario IN (SELECT Relacion_Id_Usuario_Radicacion FROM remit_dest_interno WHERE id_Remit_Dest_Int IN (136,141,194,196)) ORDER BY Usuario_Radicador_id_usuario;
