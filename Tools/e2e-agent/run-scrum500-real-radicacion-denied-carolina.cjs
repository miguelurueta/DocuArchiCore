'use strict';
const C=require('./src/scrum500RealRadicacionDeniedCase.cjs');
const {login}=require('./src/auth');
const {createHttpClient}=require('./src/httpClient');
const phase=process.argv[2]||'preflight';
const deniedCode='TIPDOC-UPD-ACCESS-DENIED';
function publicContract(body){
 return !!body&&body.success===false&&body.message===deniedCode&&body.data===null
  &&Array.isArray(body.errors)&&body.errors.length===1&&body.errors[0].Code===deniedCode&&typeof body.errors[0].UserMessage==='string'&&body.errors[0].UserMessage.length>0
  &&body.meta?.Status==='error'&&/^[A-Za-z0-9._:\-]{1,100}$/.test(body.meta.RequestId||'')
  &&body.meta.Metadata?.Stage==='auth'&&body.meta.Metadata.Operation==='AutorizarActualizacionTipologia'
  &&body.meta.Metadata.TechnicalCode===null&&body.meta.Metadata.TechnicalDetail==='No se acreditó el permiso de módulo o el acceso al recurso.';
}
async function authenticate(){
 const cfg=C.authConfig();cfg.auth.transportRetryAttempts=1;
 C.ensure(cfg.baseUrl==='http://localhost:5001','DENIED_API_HOST_OUT_OF_SCOPE');
 const client=createHttpClient(cfg),authentication=await login(cfg,client);
 const claims=JSON.parse(Buffer.from(authentication.token.split('.')[1],'base64url').toString('utf8'));
 const permissions=(Array.isArray(claims.perm)?claims.perm:[claims.perm]).map(value=>String(value).trim().toLowerCase());
 const settings=C.privateSettings(),alias=String(claims.defaulalias||''),aliasWf=String(claims.defaulaliaswf||'');
 const sameDestination=(actual,expected)=>{
  const key=Object.keys(settings.connections).find(k=>k.toUpperCase()==='MYSQLCONNECTION_'+actual.toUpperCase());
  return !!key&&C.dbDestination(settings.connections[key])===C.dbDestination(settings.connections[expected]);
 };
 const identity={gestionId:Number(claims.usuarioid||claims.uid),radicadorId:Number(claims.IdUsuarioRadicador),workflowId:Number(claims.IdUsuarioWorkflow),documentalAlias:alias,workflowAlias:aliasWf,hasRadicacionPermission:permissions.includes('ra.documentos.cambiar-tipologia'),hasWorkflowPermission:permissions.includes('wf.documentos.cambiar-tipologia'),documentalDatabaseVerified:sameDestination(alias,'MySqlConnection_DA'),workflowDatabaseVerified:sameDestination(aliasWf,'MySqlConnection_WF')};
 C.ensure(identity.gestionId===136&&identity.radicadorId===30&&identity.workflowId===139&&!identity.hasRadicacionPermission&&identity.hasWorkflowPermission&&identity.documentalDatabaseVerified&&identity.workflowDatabaseVerified,'DENIED_REAL_LOGIN_CAPABILITIES_DIFFER');
 return {cfg,client,authentication,identity};
}
async function run(){
 C.ensure(['preflight','execute','verify'].includes(phase),'DENIED_PHASE_INVALID');
 const sourceCheckpointSha256=C.assertProductSources(),storageSourcesUnchanged=C.storageUnchanged();
 if(phase==='preflight'){
  const name='309-preflight-real-radicacion-sin-permiso-carolina.json';
  C.ensure(!C.fs.existsSync(C.path.join(C.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
  let credentialAvailable=false;try{C.authConfig();credentialAvailable=true;}catch(error){C.ensure(error.safeCode==='CAROLINA_REAL_LOGIN_CREDENTIAL_REQUIRED','CAROLINA_AUTH_CONFIGURATION_INVALID');}const before=C.snapshot();C.validateBefore(before);
  const record={caseId:'REAL-RA-03-PERMISO',phase:'real_radicacion_permission_denial_preflight',status:'ready',readyScope:'SQL_SOURCE_BINARY_ONLY_LOGIN_SEPARATELY_REQUIRED',credentialAvailable,before,request:C.request,expected:{httpStatus:403,code:deniedCode,success:false,allRepresentationsUnchanged:true,newTypologyChangeAudits:0},sourceCheckpointSha256,storageSourcesUnchanged,realLoginExecuted:false,realPatchSent:false};
  const evidence=C.writeEvidence(name,record);
  C.fs.mkdirSync(C.scratch,{recursive:true});C.fs.writeFileSync(C.path.join(C.scratch,'preflight-ready.json'),JSON.stringify({name,sha256:C.hash(C.path.join(C.evidence,name))})+'\n',{flag:'wx'});
  process.stdout.write(JSON.stringify({status:'ready',credentialAvailable,request:C.request,expected:record.expected,deniedActor:before.deniedActor,realPatchSent:false,evidence})+'\n');return;
 }
 const preflight=C.readPin();
 const host=C.jsonc(C.path.join(C.scratch,'host.json'));
 C.ensure(preflight.sourceCheckpointSha256===sourceCheckpointSha256&&host.sourceCheckpointSha256===sourceCheckpointSha256&&host.environment==='Production'&&host.baseUrl==='http://localhost:5001'&&C.hash(host.apiDll)===host.apiDllSha256,'DENIED_HOST_OR_PRODUCT_VERSION_CHANGED');
 if(phase==='verify'){
  const execution=C.jsonc(C.path.join(C.evidence,'311-e2e-real-radicacion-sin-permiso-carolina-resultado.json'));
  C.ensure(execution.verdict==='PASS'&&execution.http.statusCode===403&&publicContract(execution.http.body),'DENIED_HTTP_RESULT_NOT_VERIFIED');
  const current=C.snapshot();C.validateBefore(current);const checks=C.compare(execution.before,current);
  C.ensure(Object.values(checks).every(Boolean),'DENIED_INDEPENDENT_STATE_CHANGED');
  const requestId=execution.http.body.meta.RequestId;
  const line=C.fs.readFileSync(C.path.join(C.scratch,'api.stdout.log'),'utf8').split(/\r?\n/).find(s=>s.includes('tipologias.actualizacion requestId='+requestId+' '));
  const parsed=line?.match(/requestId=([A-Za-z0-9._:\-]+) stage=(\w+) operation=(\w+) errorCode=([A-Z0-9-]+) metaStatus=(\w+) durationMs=(\d+) usuarioId=(\d+)/);
  C.ensure(parsed&&parsed[1]===requestId&&parsed[2]==='auth'&&parsed[3]==='AutorizarActualizacionTipologia'&&parsed[4]===deniedCode&&parsed[5]==='error'&&Number(parsed[7])===136,'DENIED_HTTP_LOG_CORRELATION_MISSING');
  const evidence=C.writeEvidence('312-e2e-real-radicacion-sin-permiso-carolina-verificacion.json',{caseId:'REAL-RA-03-PERMISO',phase:'independent_permission_denial_verification',verdict:'PASS',current,checks,newTypologyChangeAudits:0,xmlNotApplicable:true,sourceCheckpointSha256,storageSourcesUnchanged,logCorrelation:{requestId:parsed[1],stage:parsed[2],operation:parsed[3],errorCode:parsed[4],metaStatus:parsed[5],durationMs:Number(parsed[6]),userId:Number(parsed[7])},readOnly:true,secondPatchSent:false,fullRadicacionE2EAccepted:false});
  process.stdout.write(JSON.stringify({verdict:'PASS',httpStatus:403,code:deniedCode,checks,requestId,newTypologyChangeAudits:0,evidence})+'\n');return;
 }
 C.ensure(process.argv.includes('--supervised'),'ACTIVE_USER_SUPERVISION_REQUIRED');
 C.ensure(!C.fs.existsSync(C.path.join(C.scratch,'patch-attempt.json')),'DENIED_PREVIOUS_ATTEMPT_REQUIRES_VERIFICATION');
 const {cfg,client,authentication,identity}=await authenticate();
 const before=C.snapshot();C.validateBefore(before);
 C.ensure(Object.values(C.compare(preflight.before,before)).every(Boolean),'DENIED_BASELINE_CHANGED_BEFORE_PATCH');
 process.stdout.write(JSON.stringify({phase:'real_login_and_pre_request_checks_passed',identity,request:C.request,expectedHttpStatus:403,expectedCode:deniedCode})+'\n');
 C.fs.writeFileSync(C.path.join(C.scratch,'patch-attempt.json'),JSON.stringify({caseId:'REAL-RA-03-PERMISO',startedAtUtc:new Date().toISOString(),request:C.request,automaticRetryAllowed:false})+'\n',{flag:'wx'});
 const response=await client.request({method:'PATCH',url:cfg.baseUrl+C.request.path,headers:{Accept:'application/json','Content-Type':'application/json',Authorization:'Bearer '+authentication.token},data:C.request.body,maxRedirects:0});
 const contractMatches=publicContract(response.data);
 const serialized=JSON.stringify(response.data)||'';
 const privateValues=[authentication.token,cfg.auth.body.Password,...Object.values(C.privateSettings().connections)].filter(v=>typeof v==='string'&&v.length>=6);
 const noConfiguredSecrets=privateValues.every(value=>!serialized.includes(value));
 const noRawTechnicalPayload=!/stackTrace|connectionString|SELECT\s|UPDATE\s|INSERT\s|DELETE\s|[A-Z]:[\\/]/i.test(serialized);
 const publicBody=contractMatches&&noConfiguredSecrets&&noRawTechnicalPayload?response.data:{expectedContractMatched:contractMatches,configuredSecretDetected:!noConfiguredSecrets,rawTechnicalPayloadDetected:!noRawTechnicalPayload};
 process.stdout.write(JSON.stringify({phase:'http_response_received',statusCode:response.statusCode,durationMs:response.durationMs,expectedContractMatched:contractMatches,code:contractMatches?deniedCode:null})+'\n');
 let after=null,readFailure=null;try{after=C.snapshot();}catch(error){readFailure=error.safeCode||'DENIED_POST_REQUEST_READ_FAILED';}
 const checks={...C.compare(before,after),expectedPublicErrorContract:contractMatches,noConfiguredSecretsInResponse:noConfiguredSecrets,noRawTechnicalPayload};
 const passed=response.statusCode===403&&Object.values(checks).every(Boolean);
 const record={caseId:'REAL-RA-03-PERMISO',phase:'real_supervised_radicacion_permission_denial',verdict:passed?'PASS':'FAIL_OR_PENDING',environment:host.environment,identity,request:{...C.request,attemptCount:1},http:{statusCode:response.statusCode,durationMs:response.durationMs,body:publicBody},before,after,readFailure,checks,sourceCheckpointSha256,storageSourcesUnchanged,realPatchSent:true,automaticRetryAllowed:false,permissionsModified:false,fullRadicacionE2EAccepted:false};
 const evidence=C.writeEvidence('311-e2e-real-radicacion-sin-permiso-carolina-resultado.json',record);
 process.stdout.write(JSON.stringify({verdict:record.verdict,httpStatus:response.statusCode,code:contractMatches?deniedCode:null,checks,evidence})+'\n');if(!passed)process.exitCode=1;
}
run().catch(error=>{
 const intentExists=C.fs.existsSync(C.path.join(C.scratch,'patch-attempt.json'));
 process.stdout.write(JSON.stringify({status:'blocked',phase,code:error.safeCode||'REAL_RADICACION_DENIAL_FAILED',...(error.readDiagnostics?{readDiagnostics:error.readDiagnostics}:{}),patchOutcomeRequiresVerification:intentExists,...(!intentExists?{realPatchSent:false}:{}),automaticRetryAllowed:false})+'\n');process.exitCode=1;
});
