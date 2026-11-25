'use strict';
// Caso concreto solicitado en la conversación. Default: login/preflight, nunca PATCH automático.
const S=require('./src/scrum500RealSupport.cjs');
const {login}=require('./src/auth');
const {createHttpClient}=require('./src/httpClient');
const mode=process.argv[2]||'check';
const endpoint='/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/16281';
const body={Contexto:'RADICACION',NombreGabinete:'CONTABIL',Radicado:'2600496700166',Tipo:'entrante',IdTipologiaDocumental:44};
function claims(token){return JSON.parse(Buffer.from(token.split('.')[1],'base64url').toString('utf8'));}
function values(c,key){const v=c[key];return v===undefined?[]:Array.isArray(v)?v:[v];}
async function run(){
 S.ensure(['check','execute'].includes(mode),'MODE_INVALID');
 S.fs.mkdirSync(S.scratch,{recursive:true});
 const sourceDigest=S.assertProductSources();
 const host=S.jsonc(S.path.join(S.scratch,'host.json'));
 S.ensure(host.baseUrl==='http://localhost:5001'&&host.sourceCheckpointSha256===sourceDigest,'HOST_VERSION_UNVERIFIED');
 S.ensure(S.hash(host.apiDll)===host.apiDllSha256,'HOST_BINARY_CHANGED');
 const cfg=S.authConfig(),client=createHttpClient(cfg);
 let authentication;
 try{authentication=await login(cfg,client);}catch(error){
  const status=error.details?.response?.statusCode??null;
  const result={phase:'real_login',status:'failed',httpStatus:status,patchSent:false};
  const file=S.writeEvidence('156-login-real-ra-resultado.json',result);process.stdout.write(JSON.stringify({...result,evidence:file})+'\n');process.exitCode=1;return;
 }
 const c=claims(authentication.token);
 const alias=String(c.defaulalias||'');
 const userId=Number(c.usuarioid||c.uid||c['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']);
 const radicadorId=Number(c.IdUsuarioRadicador);
 const canChange=values(c,'perm').some(x=>String(x).trim().toLowerCase()==='ra.documentos.cambiar-tipologia');
 const settings=S.privateSettings();
 const key=Object.keys(settings.connections).find(k=>k.toUpperCase()==='MYSQLCONNECTION_'+alias.toUpperCase());
 const sameDestination=!!key&&S.dbDestination(settings.connections[key])===S.dbDestination(settings.connections.MySqlConnection_DA);
 const identity={usuarioGestionId:userId,idUsuarioRadicador:radicadorId,documentalAlias:alias,hasRadicacionChangePermission:canChange,targetsVerifiedDocumentalDatabase:sameDestination};
 S.ensure(Number.isInteger(userId)&&userId>0&&radicadorId===27&&sameDestination,'REAL_LOGIN_CONTEXT_DIFFERS_FROM_CASE');
 const before=S.snapshot();S.validateBefore(before);
 if(mode==='check'){
  const result={phase:'real_login_and_read_only_preflight',status:canChange?'ready':'permission_denied',environment:host.environment,identity,before,request:{method:'PATCH',path:endpoint,body},patchSent:false};
  const file=S.writeEvidence('156-login-real-ra-resultado.json',result);
  process.stdout.write(JSON.stringify({phase:result.phase,status:result.status,identity,patchSent:false,evidence:file})+'\n');return;
 }
 S.ensure(process.argv.includes('--supervised'),'ACTIVE_USER_SUPERVISION_REQUIRED');
 S.ensure(canChange,'REAL_JWT_HAS_NO_RADICACION_PERMISSION');
 const checked=S.jsonc(S.path.join(S.evidence,'156-login-real-ra-resultado.json'));
 S.ensure(checked.status==='ready'&&checked.identity.usuarioGestionId===userId,'PREVIOUS_REAL_LOGIN_NOT_READY');
 const marker=S.path.join(S.scratch,'patch-attempt.json');
 S.fs.writeFileSync(marker,JSON.stringify({startedAtUtc:new Date().toISOString(),documentId:16281,destinationId:44,automaticRetryAllowed:false})+'\n',{flag:'wx'});
 const response=await client.request({method:'PATCH',url:cfg.baseUrl+endpoint,headers:{Accept:'application/json','Content-Type':'application/json',Authorization:'Bearer '+authentication.token},data:body,maxRedirects:0});
 const publicContract=response.data&&typeof response.data.success==='boolean'&&/^(OK|TIPDOC-UPD-[A-Z-]+)$/.test(response.data.message||'');
 const responseBody=publicContract?response.data:{contractRecognized:false};
 let after=null,readFailure=null;
 try{after=S.snapshot();}catch(error){readFailure=error.safeCode||'POST_REQUEST_SQL_READ_FAILED';}
 const persisted=after&&after.document.ID_TIPODOCUMENTO===44&&after.document.TIPODOCUMENTO.trim()==='Factura'&&after.inventory.ID_TIPO_DOCUMENTO===44&&after.inventory.DESCRIPCION_TIPO_DOCUMENTO.trim()==='Factura';
 const classificationPreserved=after&&after.document.ID_AREA===49&&after.document.ID_SERIE===5&&after.document.ID_SUB_SERIE===9&&after.inventory.ID_AREA_DEPARTAMENTO===49&&after.inventory.ID_SERIE_DOCUMENTO===5&&after.inventory.ID_SUBSERIE_DOCUMENTO===9;
 const noExpediente=after&&after.document.ID_EXPEDIENTE===null&&after.inventory.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE===null&&after.indices===0;
 const auditCounts=after&&after.inventoryAudits===before.inventoryAudits+1&&after.documentAudits===before.documentAudits+1;
 const verified=response.statusCode===200&&publicContract&&response.data.success===true&&response.data.data?.CambioAplicado===true&&persisted&&classificationPreserved&&noExpediente&&auditCounts;
 const result={phase:'real_supervised_patch',environment:host.environment,supervisionContext:'User selected this document and Factura, then explicitly confirmed permission activation in the conversation.',identity,sourceCheckpointSha256:sourceDigest,
  request:{method:'PATCH',path:endpoint,body,attemptCount:1},http:{statusCode:response.statusCode,durationMs:response.durationMs,body:responseBody},before,after,readFailure,
  checks:{persisted:!!persisted,classificationPreserved:!!classificationPreserved,noExpedienteCreated:!!noExpediente,auditCounts:!!auditCounts},patchSent:true,verdict:verified?'PASS':'FAIL_OR_PENDING',automaticRetryAllowed:false};
 const file=S.writeEvidence('157-e2e-real-ra-16281-resultado.json',result);
 process.stdout.write(JSON.stringify({phase:result.phase,httpStatus:response.statusCode,code:publicContract?response.data.message:'UNRECOGNIZED_CONTRACT',requestId:publicContract?response.data.meta?.RequestId:null,checks:result.checks,verdict:result.verdict,evidence:file})+'\n');
 if(!verified)process.exitCode=1;
}
run().catch(error=>{process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'REAL_E2E_EXECUTION_FAILED',automaticRetryAllowed:false})+'\n');process.exitCode=1;});
