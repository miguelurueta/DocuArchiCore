'use strict';
const C=require('./src/scrum500RealExpedienteCase.cjs');
try{
 C.fs.mkdirSync(C.scratch,{recursive:true});
 C.assertProductSources();
 const before=C.snapshot();
 let readiness='ready',reason=null;try{C.validateBefore(before);}catch(error){readiness='blocked';reason=error.safeCode||'CASE_REQUIRES_REVIEW';}
 const file=C.writeEvidence('162-preflight-real-ra-19263-expediente.json',{phase:'real_read_only_case_preflight',caseId:'REAL-RA-EXP-01',status:readiness,reason,before,realPatchSent:false,rawXmlPersisted:false,absoluteXmlPathsPublished:false});
 process.stdout.write(JSON.stringify({status:readiness,reason,document:before.document,inventoryId:before.inventory.ID_REGISTRO_PRODUCION_DOCUMENTAL,targetRules:before.targetRules,indices:before.indices.map(i=>({id:i.id,expedienteId:i.expedienteId,typology:i.typology})),expedientes:before.expedientes.map(e=>({id:e.id,state:e.state,electronicState:e.electronicState,appliesXml:e.appliesXml,xmlExists:e.xml?.exists,targetMatches:e.xml?.targetMatches,targetTypology:e.xml?.targetTypologyText,documentNodeCount:e.xml?.documentNodeCount})),evidence:file})+'\n');
 if(readiness!=='ready')process.exitCode=1;
}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'REAL_EXPEDIENTE_PREFLIGHT_FAILED',realPatchSent:false})+'\n');process.exitCode=1;}
