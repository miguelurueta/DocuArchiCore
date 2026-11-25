'use strict';
const C=require('./src/scrum500RealWorkflowNoopCase.cjs');
const {untouched}=require('./src/scrum500RealExpedienteCase.cjs');
function run(){
 const name='231-preparacion-estados-temporales-restricciones-autorizadas.json';
 C.ensure(!C.fs.existsSync(C.path.join(C.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
 const sourceCheckpointSha256=C.assertProductSources(),storageSourcesUnchanged=C.storageUnchanged();
 const before=C.snapshot();C.validateBefore(before);
 const sets=C.readSql([
  "SELECT * FROM registro_producion_documental WHERE EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=575 OR ID_REGISTRO_PRODUCION_DOCUMENTAL IN (SELECT registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL FROM ra_cert_indice_expediente WHERE expediente_archivo_ID_EXPEDIENTE=575) ORDER BY ID_REGISTRO_PRODUCION_DOCUMENTAL",
  "SELECT * FROM ra_cert_indice_expediente WHERE expediente_archivo_ID_EXPEDIENTE=575 ORDER BY id_cert_indice_expediente"
 ]);
 const sharedScope={inventoryRecords:sets[0].rows.length,indexRecords:sets[1].rows.length,xmlDocuments:before.expedientes[0].xml.documentNodeCount,inventoryRowsSha256:untouched({rows:sets[0].rows}).sha256,indexRowsSha256:untouched({rows:sets[1].rows}).sha256};
 const sources=['../MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/RestriccionesFirmaTipologiaRepository.cs','../MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/ExpedienteActualizacionTipologiaRepository.cs','../../Gestion/Class_ra_ver_version_documento.vb'];
 const evidence=C.writeEvidence(name,{phase:'controlled_restrictions_preparation',status:'awaiting_manual_sql',userAuthorizedTemporaryBusinessStates:true,before,sharedScope,original:{expedienteId:575,expedienteState:1,documentId:19263,inventoryId:26393,cabinet:'CONTABIL',radicado:'2600496700167',documentDigitalSignatureState:0,inventoryDigitalSignatureState:0,typologyId:44},sequence:[{step:1,manualSql:'09-cerrar-temporalmente-expediente-575.sql',expectedApiCode:'TIPDOC-UPD-EXPEDIENTE-UNAVAILABLE',expectedHttpStatus:409,signatureFlagsRemain:0},{step:2,manualSql:'10-restaurar-expediente-575.sql',expedienteState:1},{step:3,manualSql:'11-activar-flags-firma-prueba-19263.sql',expectedApiCode:'TIPDOC-UPD-DOCUMENT-SIGNED',expectedHttpStatus:409,expedienteStateRemains:1},{step:4,manualSql:'12-restaurar-flags-firma-prueba-19263.sql',documentDigitalSignatureState:0,inventoryDigitalSignatureState:0}],signatureFlagSimulationOnly:true,cryptographicSignatureCreated:false,sourceCheckpointSha256,storageSourcesUnchanged,reviewedSources:sources.map(path=>({path,sha256:C.hash(C.path.resolve(C.root,path))})),readOnly:true,realSqlWritesExecutedByAgent:false,realLoginExecuted:false,realPatchSent:false,restrictionE2EExecuted:false,fullRealE2EAccepted:false});
 process.stdout.write(JSON.stringify({status:'awaiting_manual_sql',sharedScope,original:{expedienteId:575,expedienteState:1,documentId:19263,inventoryId:26393,signatureFlags:0,typologyId:44},evidence,realPatchSent:false})+'\n');
}
try{run();}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'CONTROLLED_RESTRICTIONS_PREFLIGHT_FAILED',...(error.readDiagnostics?{readDiagnostics:error.readDiagnostics}:{}),readOnly:true,realPatchSent:false})+'\n');process.exitCode=1;}
