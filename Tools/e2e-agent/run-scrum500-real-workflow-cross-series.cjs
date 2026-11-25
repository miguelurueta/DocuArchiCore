'use strict';
const C=require('./src/scrum500RealWorkflowCrossSeriesCase.cjs');
const {login}=require('./src/auth');
const {createHttpClient}=require('./src/httpClient');
const mode=process.argv[2]||'check';
const endpoint='/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/15398';
function comparePreflight(actual,baseline){
 if(baseline.protectedSql?.completeCabinetCoverage)C.ensure(C.protectedSqlUnchanged(baseline,actual),'OTHER_EXPEDIENTE_SQL_ROWS_CHANGED_BEFORE_PATCH');
 C.ensure(JSON.stringify(actual.document)===JSON.stringify(baseline.document)&&JSON.stringify(actual.inventory)===JSON.stringify(baseline.inventory),'CASE_CLASSIFICATION_OR_IDENTITY_CHANGED_BEFORE_PATCH');
 C.ensure(actual.documentOtherFields.sha256===baseline.documentOtherFields.sha256&&actual.inventoryOtherFields.sha256===baseline.inventoryOtherFields.sha256,'CASE_OTHER_FIELDS_CHANGED_BEFORE_PATCH');
 C.ensure(actual.document.ID_AREA===baseline.document.ID_AREA&&actual.document.ID_SERIE===baseline.document.ID_SERIE&&actual.document.ID_SUB_SERIE===baseline.document.ID_SUB_SERIE,'CASE_CLASSIFICATION_CHANGED_BEFORE_PATCH');
 C.ensure(JSON.stringify(actual.targetRules)===JSON.stringify(baseline.targetRules),'CASE_RULE_CHANGED_BEFORE_PATCH');
 C.ensure(JSON.stringify(actual.indices)===JSON.stringify(baseline.indices),'CASE_INDICES_CHANGED_BEFORE_PATCH');
 C.ensure(actual.expedientes.length===baseline.expedientes.length&&actual.expedientes.every(e=>{
  const old=baseline.expedientes.find(x=>x.id===e.id);
  return old&&old.allFields.sha256===e.allFields.sha256&&old.pathHash===e.pathHash&&(!e.appliesXml||old.xml.rawSha256===e.xml.rawSha256);
 }),'CASE_EXPEDIENTE_OR_XML_CHANGED_BEFORE_PATCH');
}
async function run(){
 C.ensure(['check','execute'].includes(mode),'MODE_INVALID');
 if(mode==='execute'){C.ensure(process.argv.includes('--supervised'),'ACTIVE_USER_SUPERVISION_REQUIRED');C.ensure(!C.fs.existsSync(C.path.join(C.scratch,'patch-attempt.json')),'PRIOR_PATCH_ATTEMPT_REQUIRES_READ_ONLY_VERIFICATION');}
 C.fs.mkdirSync(C.scratch,{recursive:true});
 const sourceDigest=C.assertProductSources();
 C.ensure(C.fs.existsSync(C.path.join(C.scratch,'preflight-ready.json')),'WORKFLOW_PREFLIGHT_NOT_READY');
 C.ensure(C.fs.existsSync(C.path.join(C.scratch,'host.json')),'WORKFLOW_HOST_NOT_STARTED');
 const host=C.jsonc(C.path.join(C.scratch,'host.json'));
 C.ensure(host.sourceCheckpointSha256===sourceDigest&&C.hash(host.apiDll)===host.apiDllSha256,'HOST_VERSION_UNVERIFIED');
 const pin=C.jsonc(C.path.join(C.scratch,'preflight-ready.json'));
 C.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(pin.name)&&C.hash(C.path.join(C.evidence,pin.name))===pin.sha256,'WORKFLOW_PREFLIGHT_PIN_INVALID');
 const preflight=C.jsonc(C.path.join(C.evidence,pin.name));
 C.ensure(preflight.status==='ready','CASE_PREFLIGHT_NOT_READY');
 const cfg=C.authConfig();cfg.auth.transportRetryAttempts=1;const client=createHttpClient(cfg);
 let authentication;
 try{authentication=await login(cfg,client);}catch(error){
  const record={phase:'real_login',httpStatus:error.details?.response?.statusCode??null,status:'failed',realPatchSent:false};
  const file=C.writeEvidence('322-login-real-workflow-cruce-15398.json',record);process.stdout.write(JSON.stringify({...record,evidence:file})+'\n');process.exitCode=1;return;
 }
 const claims=JSON.parse(Buffer.from(authentication.token.split('.')[1],'base64url').toString('utf8'));
 const alias=String(claims.defaulalias||''),userId=Number(claims.usuarioid||claims.uid),workflowId=Number(claims.IdUsuarioWorkflow),workflowAlias=String(claims.defaulaliaswf||'');
 const permissions=Array.isArray(claims.perm)?claims.perm:[claims.perm];
 const hasPermission=permissions.some(p=>String(p).trim().toLowerCase()==='wf.documentos.cambiar-tipologia');
 const settings=C.privateSettings();
 const key=Object.keys(settings.connections).find(k=>k.toUpperCase()==='MYSQLCONNECTION_'+alias.toUpperCase());
 const sameDatabase=!!key&&C.dbDestination(settings.connections[key])===C.dbDestination(settings.connections.MySqlConnection_DA);
 const workflowKey=Object.keys(settings.connections).find(k=>k.toUpperCase()==='MYSQLCONNECTION_'+workflowAlias.toUpperCase());
 const sameWorkflowDatabase=!!workflowKey&&C.dbDestination(settings.connections[workflowKey])===C.dbDestination(settings.connections.MySqlConnection_WF);
 const identity={usuarioGestionId:userId,idUsuarioWorkflow:workflowId,documentalAlias:alias,workflowAlias,hasPermission,targetsVerifiedDatabase:sameDatabase,targetsVerifiedWorkflowDatabase:sameWorkflowDatabase};
 C.ensure(userId===32&&workflowId===63&&hasPermission&&sameDatabase&&sameWorkflowDatabase,'REAL_LOGIN_NOT_AUTHORIZED_FOR_SELECTED_WORKFLOW_CASE');
 const before=C.snapshot();C.validateBefore(before);comparePreflight(before,preflight.before);
 const target=before.targetRules[0];
 const body={Contexto:'WORKFLOW',NombreGabinete:'CONTABIL',IdTareaWf:931,IdRutaWf:9,Radicado:'2500466700033',IdTipologiaDocumental:target.IdTipologia};
 if(mode==='check'){
  const record={phase:'real_login_and_sql_xml_preflight',status:'ready',identity,before,request:{method:'PATCH',path:endpoint,body},realPatchSent:false};
  const file=C.writeEvidence('322-login-real-workflow-cruce-15398.json',record);
  process.stdout.write(JSON.stringify({status:'ready',identity,destinationId:target.IdTipologia,classification:{area:target.IdArea,series:target.IdSerie,subseries:target.IdSubSerie},xmlDocumentCount:before.expedientes.find(e=>e.id===526)?.xml?.documentNodeCount,realPatchSent:false,evidence:file})+'\n');return;
 }
 C.ensure(process.argv.includes('--supervised'),'ACTIVE_USER_SUPERVISION_REQUIRED');
 const checked=C.jsonc(C.path.join(C.evidence,'322-login-real-workflow-cruce-15398.json'));
 comparePreflight(before,checked.before);
 C.ensure(checked.identity.idUsuarioWorkflow===63&&JSON.stringify(checked.request.body)===JSON.stringify(body),'CHECKED_WORKFLOW_REQUEST_CHANGED');
 C.ensure(checked.status==='ready'&&checked.identity.usuarioGestionId===userId,'CHECKED_LOGIN_NOT_READY');
 C.fs.writeFileSync(C.path.join(C.scratch,'patch-attempt.json'),JSON.stringify({startedAtUtc:new Date().toISOString(),documentId:15398,destinationId:target.IdTipologia,automaticRetryAllowed:false})+'\n',{flag:'wx'});
 const response=await client.request({method:'PATCH',url:cfg.baseUrl+endpoint,headers:{Accept:'application/json','Content-Type':'application/json',Authorization:'Bearer '+authentication.token},data:body,maxRedirects:0});
 process.stdout.write(JSON.stringify({phase:'http_response_received',statusCode:response.statusCode,durationMs:response.durationMs})+'\n');
 const recognized=response.data&&typeof response.data.success==='boolean'&&/^(OK|TIPDOC-UPD-[A-Z-]+)$/.test(response.data.message||'');
 let after=null,readFailure=null;try{after=C.snapshot();}catch(error){readFailure=error.safeCode||'POST_REQUEST_READ_FAILED';}
 const persisted=after&&after.document.ID_TIPODOCUMENTO===target.IdTipologia&&after.inventory.ID_TIPO_DOCUMENTO===target.IdTipologia&&after.document.TIPODOCUMENTO===target.DescripcionTipologia&&after.inventory.DESCRIPCION_TIPO_DOCUMENTO===target.DescripcionTipologia;
 const classification=after&&after.document.ID_AREA===target.IdArea&&(!after.cabinetIncludesNombreArea||after.document.NOMBREAREA===target.NombreArea)&&after.document.ID_SERIE===target.IdSerie&&after.document.NOMBRESERIE===target.NombreSerie&&after.document.ID_SUB_SERIE===target.IdSubSerie&&after.document.NOMBRESUBSERIE===target.NombreSubSerie&&after.inventory.ID_AREA_DEPARTAMENTO===target.IdArea&&after.inventory.NOMBRE_AREA_DEPARTAMENTO===target.NombreArea&&after.inventory.ID_SERIE_DOCUMENTO===target.IdSerie&&after.inventory.SERIE_DOCUMENTO===target.NombreSerie&&after.inventory.ID_SUBSERIE_DOCUMENTO===target.IdSubSerie&&after.inventory.SUBSERIE_DOCUMENTO===target.NombreSubSerie;
 const otherFields=after&&after.documentOtherFields.sha256===before.documentOtherFields.sha256&&after.inventoryOtherFields.sha256===before.inventoryOtherFields.sha256;
 const indices=after&&after.indices.length===before.indices.length&&after.indices.every(i=>{const old=before.indices.find(x=>x.id===i.id);return old&&old.expedienteId===i.expedienteId&&i.typology===target.DescripcionTipologia&&i.otherFields.sha256===old.otherFields.sha256;});
 const expedientes=after&&after.expedientes.length===before.expedientes.length&&after.expedientes.every(e=>{const old=before.expedientes.find(x=>x.id===e.id);return old&&old.allFields.sha256===e.allFields.sha256&&old.pathHash===e.pathHash;});
 const xml=after&&after.expedientes.filter(e=>e.appliesXml).every(e=>{const old=before.expedientes.find(x=>x.id===e.id);return old&&e.xml?.targetMatches===1&&e.xml?.targetTypologyText===target.DescripcionTipologia&&e.xml.documentNodeCount===old.xml.documentNodeCount&&e.xml.allOtherXmlNodesDigest===old.xml.allOtherXmlNodesDigest;});
 const auditCounts=after&&after.inventoryAudits===before.inventoryAudits+1&&after.documentAudits===before.documentAudits+1;
 const checks={protectedSqlRepresentationsUnchanged:C.protectedSqlUnchanged(before,after),persisted:!!persisted,classificationFromRule:!!classification,otherDocumentInventoryFieldsPreserved:!!otherFields,indicesUpdatedOnlyInTypology:!!indices,expedientesUnchanged:!!expedientes,xmlOnlyTargetTypologyChanged:!!xml,auditCounts:!!auditCounts};
 const serialized=JSON.stringify(response.data)||'';
 const secrets=[authentication.token,cfg.auth.body.Password,...Object.values(C.privateSettings().connections)].filter(v=>typeof v==='string'&&v.length>=6);
 const safeResponse=secrets.every(v=>!serialized.includes(v))&&!/stackTrace|connectionString|SELECT\s|UPDATE\s|INSERT\s|DELETE\s|[A-Z]:[\\/]/i.test(serialized);
 checks.safeHttpResponse=safeResponse;
 const data=response.data?.data;
 checks.httpIdentityAndClassification=!!data&&data.IdDocumento===15398&&data.NombreGabinete?.toUpperCase()==='CONTABIL'&&data.IdRegistroProduccionDocumental===21182&&data.Contexto==='WORKFLOW'&&data.Clasificacion?.IdArea===49&&data.Clasificacion.IdSerie===5&&data.Clasificacion.IdSubSerie===9&&data.Clasificacion.IdTipologiaDocumental===44&&data.Clasificacion.DescripcionTipologia==='Factura';
 const passed=safeResponse&&response.statusCode===200&&recognized&&response.data.success===true&&response.data.data?.CambioAplicado===true&&Object.values(checks).every(Boolean);
 const record={caseId:'REAL-WF-01-CROSS-SERIES',phase:'real_supervised_patch_with_existing_expediente',environment:host.environment,identity,sourceCheckpointSha256:sourceDigest,
  supervisionContext:'User selected radicado 2500466700033 to change Informe Del Contratista 200 to Factura 44; series/subseries 13/18 to 5/9 through WORKFLOW, task 931 route 9, assigned to Workflow 63 / Gestion 32; one supervised PATCH only.',
  request:{method:'PATCH',path:endpoint,body,attemptCount:1},http:{statusCode:response.statusCode,durationMs:response.durationMs,body:recognized&&safeResponse?response.data:{contractRecognized:recognized,safeResponse}},before,after,readFailure,checks,realPatchSent:true,verdict:passed?'PASS':'FAIL_OR_PENDING',automaticRetryAllowed:false};
 const file=C.writeEvidence('323-e2e-real-workflow-cruce-15398-resultado.json',record);
 process.stdout.write(JSON.stringify({verdict:record.verdict,httpStatus:response.statusCode,code:recognized?response.data.message:'UNRECOGNIZED_CONTRACT',requestId:recognized?response.data.meta?.RequestId:null,checks,evidence:file})+'\n');
 if(!passed)process.exitCode=1;
}
run().catch(error=>{
 const intentExists=C.fs.existsSync(C.path.join(C.scratch,'patch-attempt.json'));
 process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'REAL_WORKFLOW_CASE_FAILED',patchOutcomeRequiresVerification:intentExists,...(!intentExists?{realPatchSent:false}:{}),automaticRetryAllowed:false})+'\n');process.exitCode=1;
});
