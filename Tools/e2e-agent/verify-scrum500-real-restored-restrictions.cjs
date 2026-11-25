'use strict';
const C=require('./src/scrum500RealWorkflowNoopCase.cjs');
const {untouched}=require('./src/scrum500RealExpedienteCase.cjs');
function run(){
 const name='246-verificacion-restauracion-restricciones-temporales.json';
 C.ensure(!C.fs.existsSync(C.path.join(C.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
 const baseline=C.jsonc(C.path.join(C.evidence,'231-preparacion-estados-temporales-restricciones-autorizadas.json'));
 const clear=C.jsonc(C.path.join(C.evidence,'245-restauracion-flags-firma-19263.json'));
 C.ensure(clear.result.status==='applied'&&clear.result.commitConfirmed,'TEMP_SIGNATURE_RESTORATION_NOT_CONFIRMED');
 const current=C.snapshot();C.validateBefore(current);
 const sets=C.readSql([
  "SELECT * FROM registro_producion_documental WHERE EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=575 OR ID_REGISTRO_PRODUCION_DOCUMENTAL IN (SELECT registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL FROM ra_cert_indice_expediente WHERE expediente_archivo_ID_EXPEDIENTE=575) ORDER BY ID_REGISTRO_PRODUCION_DOCUMENTAL",
  "SELECT * FROM ra_cert_indice_expediente WHERE expediente_archivo_ID_EXPEDIENTE=575 ORDER BY id_cert_indice_expediente"
 ]);
 const sharedScope={inventoryRecords:sets[0].rows.length,indexRecords:sets[1].rows.length,xmlDocuments:current.expedientes[0].xml.documentNodeCount,inventoryRowsSha256:untouched({rows:sets[0].rows}).sha256,indexRowsSha256:untouched({rows:sets[1].rows}).sha256};
 const checks={...C.compare(baseline.before,current),workflowContextUnchanged:JSON.stringify(baseline.before.workflow)===JSON.stringify(current.workflow),sharedInventoriesIndicesAndXmlUnchanged:JSON.stringify(baseline.sharedScope)===JSON.stringify(sharedScope),originalStatesRestored:current.document.ESTADO_FIRMA_DIGITAL===0&&current.inventory.ESTADO_FIRMA_DIGITAL===0&&current.expedientes[0].state===1};
 const passed=Object.values(checks).every(Boolean);
 const evidence=C.writeEvidence(name,{phase:'independent_final_restoration_verification',verdict:passed?'PASS':'FAIL_REQUIRES_REVIEW',current,sharedScope,checks,sourceCheckpointSha256:C.assertProductSources(),storageSourcesUnchanged:C.storageUnchanged(),readOnly:true,thirdPatchSent:false,cryptographicSignatureCreated:false,fullRealE2EAccepted:false});
 process.stdout.write(JSON.stringify({verdict:passed?'PASS':'FAIL_REQUIRES_REVIEW',checks,sharedScope,expedienteState:current.expedientes[0].state,documentSignature:current.document.ESTADO_FIRMA_DIGITAL,inventorySignature:current.inventory.ESTADO_FIRMA_DIGITAL,evidence})+'\n');if(!passed)process.exitCode=1;
}
try{run();}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'FINAL_RESTRICTION_RESTORATION_VERIFICATION_FAILED',...(error.readDiagnostics?{readDiagnostics:error.readDiagnostics}:{}),readOnly:true,realPatchSent:false})+'\n');process.exitCode=1;}
