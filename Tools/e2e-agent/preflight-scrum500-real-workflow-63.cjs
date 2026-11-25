'use strict';
const C=require('./src/scrum500RealWorkflowCase.cjs');
try{
 const args=process.argv.slice(2);
 C.ensure(args.length===0||(args.length===2&&args[0]==='--evidence'),'PREFLIGHT_ARGUMENTS_INVALID');
 const name=args.length?args[1]:'181-preflight-real-workflow-63-cuenta-a-factura.json';
 C.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(name),'EVIDENCE_NAME_INVALID');
 C.ensure(!C.fs.existsSync(C.path.join(C.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
 const sourceCheckpointSha256=C.assertProductSources();
 const workflow=C.workflowContext();
 const blockers=[...workflow.blockers];
 let localCredentialConfigured=false;
 try{C.authConfig();localCredentialConfigured=true;}
 catch(error){blockers.push(error.safeCode||'WORKFLOW_63_AUTH_CONFIG_UNAVAILABLE');}
 let before=null;
 if(!blockers.length){before=C.snapshot();C.validateBefore(before);}
 const request={method:'PATCH',path:'/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/19263',body:{Contexto:'WORKFLOW',NombreGabinete:'CONTABIL',IdTareaWf:1149,IdRutaWf:9,Radicado:'2600496700167',IdTipologiaDocumental:44}};
 const record={caseId:'REAL-WF-EXP-01',phase:'real_workflow_63_readiness',status:blockers.length?'prerequisites_pending':'ready',workflow,localCredentialConfigured,blockers,before,request,sourceCheckpointSha256,realLoginExecuted:false,realPatchSent:false,automaticRetryAllowed:false,fullWorkflowE2EAccepted:false};
 const file=C.writeEvidence(name,record);
 if(record.status==='ready'){
  C.fs.mkdirSync(C.scratch,{recursive:true});
  C.fs.writeFileSync(C.path.join(C.scratch,'preflight-ready.json'),JSON.stringify({name,sha256:C.hash(C.path.join(C.evidence,name))})+'\n',{flag:'wx'});
 }
 process.stdout.write(JSON.stringify({status:record.status,permissionRows:workflow.permissions,activeStates:workflow.activeStates,targetRules:workflow.targetRules,unsupportedTables:workflow.unsupportedTables,localCredentialConfigured,blockers,request,realLoginExecuted:false,realPatchSent:false,evidence:file})+'\n');
}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'WORKFLOW_63_PREFLIGHT_FAILED',realLoginExecuted:false,realPatchSent:false})+'\n');process.exitCode=1;}
