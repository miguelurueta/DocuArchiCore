'use strict';
const C=require('./src/scrum500RealWorkflowNoopCase.cjs');
const {login}=require('./src/auth');
const {createHttpClient}=require('./src/httpClient');
const phase=process.argv[2]||'preflight';
async function authenticate(){
 const cfg=C.authConfig();cfg.auth.transportRetryAttempts=1;
 C.ensure(cfg.baseUrl==='http://localhost:5001','NOOP_API_HOST_OUT_OF_SCOPE');
 const client=createHttpClient(cfg);
 const authentication=await login(cfg,client);
 const claims=JSON.parse(Buffer.from(authentication.token.split('.')[1],'base64url').toString('utf8'));
 const permissions=Array.isArray(claims.perm)?claims.perm:[claims.perm];
 const settings=C.privateSettings();
 const alias=String(claims.defaulalias||''),aliasWf=String(claims.defaulaliaswf||'');
 const sameDestination=(actual,expected)=>{
  const key=Object.keys(settings.connections).find(k=>k.toUpperCase()==='MYSQLCONNECTION_'+actual.toUpperCase());
  return !!key&&C.dbDestination(settings.connections[key])===C.dbDestination(settings.connections[expected]);
 };
 const identity={gestionId:Number(claims.usuarioid||claims.uid),workflowId:Number(claims.IdUsuarioWorkflow),documentalAlias:alias,workflowAlias:aliasWf,hasPermission:permissions.includes('wf.documentos.cambiar-tipologia'),documentalDatabaseVerified:sameDestination(alias,'MySqlConnection_DA'),workflowDatabaseVerified:sameDestination(aliasWf,'MySqlConnection_WF')};
 C.ensure(identity.gestionId===32&&identity.workflowId===63&&identity.hasPermission&&identity.documentalDatabaseVerified&&identity.workflowDatabaseVerified,'NOOP_REAL_LOGIN_IDENTITY_OR_PERMISSION_DIFFERS');
 return {cfg,client,authentication,identity};
}
async function run(){
 C.ensure(['preflight','execute','verify'].includes(phase),'NOOP_PHASE_INVALID');
 const sourceCheckpointSha256=C.assertProductSources();
 const storageSourcesUnchanged=C.storageUnchanged();
 if(phase==='preflight'){
  C.authConfig();
  const name='194-preflight-real-workflow-misma-factura.json';
  C.ensure(!C.fs.existsSync(C.path.join(C.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
  const before=C.snapshot();C.validateBefore(before);
  C.fs.mkdirSync(C.scratch,{recursive:true});
  const record={caseId:'REAL-WF-02',phase:'real_workflow_noop_preflight',status:'ready',before,request:C.request,sourceCheckpointSha256,storageSourcesUnchanged,expected:{httpStatus:200,cambioAplicado:false,newTypologyChangeAudits:0,allRepresentationsUnchanged:true},realLoginExecuted:false,realPatchSent:false};
  const evidence=C.writeEvidence(name,record);
  C.fs.writeFileSync(C.path.join(C.scratch,'preflight-ready.json'),JSON.stringify({name,sha256:C.hash(C.path.join(C.evidence,name))})+'\n',{flag:'wx'});
  process.stdout.write(JSON.stringify({status:'ready',caseId:record.caseId,request:C.request,expected:record.expected,typologyChangeAuditCounts:before.typologyChangeAudits.map(x=>({table:x.table,count:x.rows.length})),xmlDocuments:before.expedientes[0].xml.documentNodeCount,realPatchSent:false,evidence})+'\n');return;
 }
 const preflight=C.readPin();
 C.ensure(preflight.sourceCheckpointSha256===sourceCheckpointSha256,'NOOP_PRODUCT_VERSION_CHANGED');
 const host=C.jsonc(C.path.join(C.scratch,'host.json'));
 C.ensure(host.environment==='Production'&&host.baseUrl==='http://localhost:5001'&&host.sourceCheckpointSha256===sourceCheckpointSha256&&C.hash(host.apiDll)===host.apiDllSha256,'NOOP_HOST_VERSION_UNVERIFIED');
 if(phase==='verify'){
  const execution=C.jsonc(C.path.join(C.evidence,'196-e2e-real-workflow-misma-factura-resultado.json'));
  C.ensure(execution.verdict==='PASS'&&execution.http.statusCode===200&&execution.http.body.data.CambioAplicado===false,'NOOP_PATCH_NOT_VERIFIED');
  const current=C.snapshot();C.validateBefore(current);
  const checks=C.compare(execution.before,current);
  C.ensure(Object.values(checks).every(Boolean),'NOOP_INDEPENDENT_STATE_CHANGED');
  const requestId=execution.http.body.meta.RequestId;
  const log=C.fs.readFileSync(C.path.join(C.scratch,'api.stdout.log'),'utf8');
  const line=log.split(/\r?\n/).find(s=>s.includes('tipologias.actualizacion requestId='+requestId+' '));
  const parsed=line?.match(/requestId=([A-Za-z0-9._:\-]+) stage=(\w+) operation=(\w+) metaStatus=(\w+) durationMs=(\d+) usuarioId=(\d+) cambioAplicado=(true|false)/i);
  C.ensure(parsed&&parsed[1]===requestId&&parsed[2]==='persistence'&&parsed[4]==='ok'&&Number(parsed[6])===32&&parsed[7].toLowerCase()==='false','NOOP_HTTP_LOG_CORRELATION_MISSING');
  const evidence=C.writeEvidence('197-e2e-real-workflow-misma-factura-verificacion.json',{caseId:'REAL-WF-02',phase:'independent_noop_sql_xml_audit_verification',verdict:'PASS',current,checks,sourceCheckpointSha256,storageSourcesUnchanged,newTypologyChangeAudits:0,wholeXmlBytesUnchanged:true,logCorrelation:{requestId:parsed[1],stage:parsed[2],operation:parsed[3],metaStatus:parsed[4],durationMs:Number(parsed[5]),userId:Number(parsed[6]),cambioAplicado:false},readOnly:true,secondPatchSent:false,fullWorkflowE2EAccepted:false});
  process.stdout.write(JSON.stringify({verdict:'PASS',checks,newTypologyChangeAudits:0,xmlBytesUnchanged:true,requestId,evidence})+'\n');return;
 }
 C.ensure(process.argv.includes('--supervised'),'ACTIVE_USER_SUPERVISION_REQUIRED');
 C.ensure(!C.fs.existsSync(C.path.join(C.scratch,'patch-attempt.json')),'NOOP_PREVIOUS_ATTEMPT_REQUIRES_VERIFICATION');
 const {cfg,client,authentication,identity}=await authenticate();
 const before=C.snapshot();C.validateBefore(before);
 C.ensure(Object.values(C.compare(preflight.before,before)).every(Boolean),'NOOP_BASELINE_CHANGED_BEFORE_PATCH');
 process.stdout.write(JSON.stringify({phase:'real_login_and_pre_request_checks_passed',identity,request:C.request,expectedCambioAplicado:false})+'\n');
 C.fs.writeFileSync(C.path.join(C.scratch,'patch-attempt.json'),JSON.stringify({caseId:'REAL-WF-02',startedAtUtc:new Date().toISOString(),request:C.request,automaticRetryAllowed:false})+'\n',{flag:'wx'});
 const response=await client.request({method:'PATCH',url:cfg.baseUrl+C.request.path,headers:{Accept:'application/json','Content-Type':'application/json',Authorization:'Bearer '+authentication.token},data:C.request.body,maxRedirects:0});
 const recognized=response.data&&typeof response.data.success==='boolean'&&/^(OK|TIPDOC-UPD-[A-Z-]+)$/.test(response.data.message||'');
 process.stdout.write(JSON.stringify({phase:'http_response_received',statusCode:response.statusCode,durationMs:response.durationMs,recognizedContract:!!recognized,cambioAplicado:recognized?response.data.data?.CambioAplicado:null})+'\n');
 let after=null,readFailure=null;
 try{after=C.snapshot();}catch(error){readFailure=error.safeCode||'NOOP_POST_REQUEST_READ_FAILED';}
 const checks=C.compare(before,after);
 const target=before.targetRules[0];
 const httpClassification=response.data?.data?.Clasificacion;
 const serializedClassificationMatches=!!httpClassification&&httpClassification.IdArea===target.IdArea&&httpClassification.NombreArea===target.NombreArea&&httpClassification.IdSerie===target.IdSerie&&httpClassification.NombreSerie===target.NombreSerie&&httpClassification.IdSubSerie===target.IdSubSerie&&httpClassification.NombreSubSerie===target.NombreSubSerie&&httpClassification.IdTipologiaDocumental===44&&httpClassification.DescripcionTipologia===target.DescripcionTipologia;
 checks.httpClassificationMatchesPersistedValues=serializedClassificationMatches;
 const passed=response.statusCode===200&&recognized&&response.data.success===true&&response.data.data?.CambioAplicado===false&&response.data.data.IdDocumento===19263&&response.data.data.IdRegistroProduccionDocumental===26393&&response.data.data.NombreGabinete==='CONTABIL'&&response.data.data.Contexto==='WORKFLOW'&&Object.values(checks).every(Boolean);
 const record={caseId:'REAL-WF-02',phase:'real_supervised_workflow_noop',environment:host.environment,identity,sourceCheckpointSha256,storageSourcesUnchanged,request:{...C.request,attemptCount:1},http:{statusCode:response.statusCode,durationMs:response.durationMs,body:recognized?response.data:{contractRecognized:false}},before,after,readFailure,checks,verdict:passed?'PASS':'FAIL_OR_PENDING',realPatchSent:true,automaticRetryAllowed:false,fullWorkflowE2EAccepted:false};
 const evidence=C.writeEvidence('196-e2e-real-workflow-misma-factura-resultado.json',record);
 process.stdout.write(JSON.stringify({verdict:record.verdict,httpStatus:response.statusCode,cambioAplicado:recognized?response.data.data?.CambioAplicado:null,checks,evidence})+'\n');
 if(!passed)process.exitCode=1;
}
run().catch(error=>{
 const intentExists=C.fs.existsSync(C.path.join(C.scratch,'patch-attempt.json'));
 process.stdout.write(JSON.stringify({status:'blocked',phase,code:error.safeCode||'REAL_WORKFLOW_NOOP_FAILED',patchOutcomeRequiresVerification:intentExists,...(!intentExists?{realPatchSent:false}:{}),automaticRetryAllowed:false})+'\n');process.exitCode=1;
});
