'use strict';
const C=require('./src/scrum500RealWorkflowCrossSeriesCase.cjs');
try{
 const source=C.assertProductSources();C.authConfig();
 C.ensure(!C.fs.existsSync(C.path.join(C.scratch,'patch-attempt.json')),'PRIOR_CROSS_SERIES_ATTEMPT_REQUIRES_READ_ONLY_VERIFICATION');
 const before=C.snapshot();C.validateBefore(before);
 const binaries=['DocuArchi.Api.dll','MiApp.Services.dll','MiApp.Repository.dll','MiApp.Models.dll','MiApp.DTOs.dll','DocuArchiCore.Abstractions.dll'].map(name=>{
  const api=C.path.join(C.checkout().executionRoot,'bin/Debug/net10.0',name),tested=C.path.join(C.root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0',name);
  C.ensure(C.hash(api)===C.hash(tested),'CROSS_SERIES_BINARY_DIFFERS_FROM_TEST_OUTPUT');return {name,sha256:C.hash(api)};
 });
 const name='320-preflight-real-workflow-cruce-15398.json';
 const record={caseId:'REAL-WF-01-CROSS-SERIES',phase:'real_cross_series_sql_xml_preflight',status:'ready',before,binaries,
  request:{method:'PATCH',path:'/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/15398',body:{Contexto:'WORKFLOW',NombreGabinete:'CONTABIL',IdTareaWf:931,IdRutaWf:9,Radicado:'2500466700033',IdTipologiaDocumental:44}},
  expected:{httpStatus:200,cambioAplicado:true,previousTypology:200,selectedTypology:44,previousSeriesSubseries:[13,18],selectedSeriesSubseries:[5,9],existingXmlDocuments:8,otherXmlDocumentsPreserved:7},
  sourceCheckpointSha256:source,storageSourcesUnchanged:C.storageUnchanged(),credentialAvailable:true,realLoginExecuted:false,realPatchSent:false};
 const file=C.writeEvidence(name,record);C.fs.mkdirSync(C.scratch,{recursive:true});
 C.fs.writeFileSync(C.path.join(C.scratch,'preflight-ready.json'),JSON.stringify({name,sha256:C.hash(C.path.join(C.evidence,name))})+'\n',{flag:'wx'});
 console.log(JSON.stringify({status:'ready',request:record.request,expected:record.expected,workflowBlockers:before.workflow.blockers,protectedSqlRows:Object.fromEntries(Object.entries(before.protectedSql).map(([k,v])=>[k,v.length])),evidence:file,realPatchSent:false}));
}catch(e){console.log(JSON.stringify({status:'blocked',code:e.safeCode||'CROSS_SERIES_PREFLIGHT_FAILED',diagnostics:e.readDiagnostics,realPatchSent:false}));process.exitCode=1;}
