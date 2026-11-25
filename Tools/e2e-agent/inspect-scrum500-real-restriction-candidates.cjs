'use strict';
const C=require('./src/scrum500RealRadicacionNoopCase.cjs');
const name='223-exploracion-restricciones-reales-radicados-acordados.json';
function inspect(){
 C.ensure(!C.fs.existsSync(C.path.join(C.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
 const sourceCheckpointSha256=C.assertProductSources(),storageSourcesUnchanged=C.storageUnchanged();
 const selected="SELECT ID FROM Contabil WHERE ENLASE IN ('2600496700166','2600496700167')";
 const inventories="SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL FROM registro_producion_documental WHERE LOWER(NOMBRE_GABINETE)='contabil' AND ID_DOCUMENTO_DOCUARCHI_ALMACEN IN ("+selected+")";
 const queries=[
  "SELECT ID,ENLASE AS Radicado,ID_INVENTARIO_DOCUMENTAL AS InventoryId,ID_TIPODOCUMENTO AS TypologyId,ID_EXPEDIENTE AS DirectExpedienteId,ESTADO_FIRMA_DIGITAL AS DigitalSignatureState FROM Contabil WHERE ENLASE IN ('2600496700166','2600496700167') ORDER BY ID LIMIT 100",
  "SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL AS InventoryId,ID_DOCUMENTO_DOCUARCHI_ALMACEN AS DocumentId,ID_TIPO_DOCUMENTO AS TypologyId,EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE AS DirectExpedienteId,ESTADO_FIRMA_DIGITAL AS DigitalSignatureState,ESTADO_ELIMINA_PRODUCION_DOCUMENTAL AS DeletedState,ESTADO_ELIMINA_ERROR_ALMACENAMIENTO AS StorageErrorDeletedState FROM registro_producion_documental WHERE LOWER(NOMBRE_GABINETE)='contabil' AND ID_DOCUMENTO_DOCUARCHI_ALMACEN IN ("+selected+") ORDER BY ID_REGISTRO_PRODUCION_DOCUMENTAL LIMIT 100",
  "SELECT id_registro_certificado_archivo AS SignatureId,ra_cert_certificado_id_certificado AS CertificateId,registro_producion_documental_ID_REGISTRO AS InventoryId,id_archivo AS DocumentId,id_registro_version AS VersionId FROM ra_cert_registro_certificado_archivo WHERE registro_producion_documental_ID_REGISTRO IN ("+inventories+") OR (LOWER(nombre_gabinete)='contabil' AND id_archivo IN ("+selected+")) ORDER BY id_registro_certificado_archivo LIMIT 100",
  "SELECT id_registro_version AS VersionId,ID AS DocumentId,ESTADO_ACTIVO_GABINETE AS ActiveState,ESTADO_ELIMINA_VERSION AS DeletedState,ESTADO_FIRMA_DIGITAL AS DigitalSignatureState FROM ra_ver_version_documento WHERE LOWER(nombre_gabinete)='contabil' AND ID IN ("+selected+") ORDER BY id_registro_version LIMIT 100",
  "SELECT id_cert_indice_expediente AS IndexId,registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL AS InventoryId,expediente_archivo_ID_EXPEDIENTE AS ExpedienteId FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL IN ("+inventories+") ORDER BY id_cert_indice_expediente LIMIT 100",
  "SELECT ID_EXPEDIENTE AS ExpedienteId,ESTADO_EXPEDIENTE AS State,estado_expediente_electronico AS ElectronicState FROM expediente_archivo WHERE ID_EXPEDIENTE IN (SELECT EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL IN ("+inventories+")) OR ID_EXPEDIENTE IN (SELECT expediente_archivo_ID_EXPEDIENTE FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL IN ("+inventories+")) ORDER BY ID_EXPEDIENTE LIMIT 100",
  "SELECT ID_RA_CONFIG AS ConfigurationId,tipo_doc_entrante_id_Tipo_Doc_Entrante AS IncomingTramiteId,OBLIGA_LISTA_CHEQUEO AS RequiresTypology FROM ra_dig_config_digitalizacion WHERE tipo_doc_entrante_id_Tipo_Doc_Entrante IN (296,307) ORDER BY ID_RA_CONFIG LIMIT 100",
  "SELECT consecutivo_radicado AS Radicado,id_usuario_radicado AS RadicadorId,tipo_doc_entrante_id_Tipo_Doc_Entrante AS TramiteId FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado IN ('2600496700166','2600496700167') ORDER BY consecutivo_radicado LIMIT 100"
 ];
 const result=C.readSql(queries);
 C.ensure(result.length===queries.length&&result.every(set=>set.rows.length<100),'RESTRICTION_DISCOVERY_INCOMPLETE');
 const keys=['documents','inventories','electronicSignatures','versions','indices','expedientes','withdrawalPolicies','radicacionContexts'];
 const state=Object.fromEntries(keys.map((key,index)=>[key,result[index].rows]));
 C.ensure(state.documents.some(d=>d.ID===16281)&&state.documents.some(d=>d.ID===19263),'AGREED_DOCUMENTS_NOT_FOUND');
 const linked=d=>state.inventories.filter(i=>i.DocumentId===d.ID);
 const signedCandidates=state.documents.filter(d=>d.DigitalSignatureState===1||linked(d).some(i=>i.DigitalSignatureState===1)||state.versions.some(v=>v.DocumentId===d.ID&&v.ActiveState===1&&v.DeletedState===0&&v.DigitalSignatureState===1)||state.electronicSignatures.some(s=>(s.DocumentId===d.ID||linked(d).some(i=>i.InventoryId===s.InventoryId))&&(s.VersionId===null||s.VersionId===0||state.versions.some(v=>v.DocumentId===d.ID&&v.VersionId===s.VersionId&&v.ActiveState===1&&v.DeletedState===0))));
 const closedExpedientes=state.expedientes.filter(e=>e.State!==1);
 const missingInventoryCandidates=state.documents.filter(d=>linked(d).length===0);
 const conclusions={documentCount:state.documents.length,signedCandidateDocumentIds:signedCandidates.map(d=>d.ID),unavailableExpedienteIds:closedExpedientes.map(e=>e.ExpedienteId),missingInventoryCandidateDocumentIds:missingInventoryCandidates.map(d=>d.ID),candidateRequiresFreshAuthorizationAndPreflight:true,noRestrictionCaseExecuted:true};
 const reviewedSources=['../MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/RestriccionesFirmaTipologiaRepository.cs','../MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/ExpedienteActualizacionTipologiaRepository.cs','../MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/PoliticaRetiradaTipologiaRepository.cs'];
 const evidence=C.writeEvidence(name,{phase:'read_only_restriction_candidate_discovery',scope:{cabinet:'CONTABIL',radicados:['2600496700166','2600496700167']},state,conclusions,sourceCheckpointSha256,storageSourcesUnchanged,reviewedSources:reviewedSources.map(path=>({path,sha256:C.hash(C.path.resolve(C.root,path))})),readOnly:true,realLoginExecuted:false,realPatchSent:false,businessStateManufactured:false,fullRealE2EAccepted:false});
 process.stdout.write(JSON.stringify({phase:'read_only_discovery_complete',...conclusions,withdrawalPolicies:state.withdrawalPolicies,evidence})+'\n');
}
try{inspect();}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'RESTRICTION_DISCOVERY_FAILED',...(error.readDiagnostics?{readDiagnostics:error.readDiagnostics}:{}),readOnly:true,realPatchSent:false})+'\n');process.exitCode=1;}
