'use strict';
const C=require('./src/scrum500RealExpedienteCase.cjs');
const {login}=require('./src/auth');
const {createHttpClient}=require('./src/httpClient');
const mode=process.argv[2]||'check';
const endpoint='/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/19263';
function comparePreflight(actual,baseline){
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
 C.fs.mkdirSync(C.scratch,{recursive:true});
 const sourceDigest=C.assertProductSources();
 const host=C.jsonc(C.path.join(C.scratch,'host.json'));
 C.ensure(host.sourceCheckpointSha256===sourceDigest&&C.hash(host.apiDll)===host.apiDllSha256,'HOST_VERSION_UNVERIFIED');
 const preflight=C.jsonc(C.path.join(C.evidence,'162-preflight-real-ra-19263-expediente.json'));
 C.ensure(preflight.status==='ready','CASE_PREFLIGHT_NOT_READY');
 const cfg=C.authConfig(),client=createHttpClient(cfg);
 let authentication;
 try{authentication=await login(cfg,client);}catch(error){
  const record={phase:'real_login',httpStatus:error.details?.response?.statusCode??null,status:'failed',realPatchSent:false};
  const file=C.writeEvidence('166-login-real-ra-19263-expediente.json',record);process.stdout.write(JSON.stringify({...record,evidence:file})+'\n');process.exitCode=1;return;
 }
 const claims=JSON.parse(Buffer.from(authentication.token.split('.')[1],'base64url').toString('utf8'));
 const alias=String(claims.defaulalias||''),userId=Number(claims.usuarioid||claims.uid),radicadorId=Number(claims.IdUsuarioRadicador);
 const permissions=Array.isArray(claims.perm)?claims.perm:[claims.perm];
 const hasPermission=permissions.some(p=>String(p).trim().toLowerCase()==='ra.documentos.cambiar-tipologia');
 const settings=C.privateSettings();
 const key=Object.keys(settings.connections).find(k=>k.toUpperCase()==='MYSQLCONNECTION_'+alias.toUpperCase());
 const sameDatabase=!!key&&C.dbDestination(settings.connections[key])===C.dbDestination(settings.connections.MySqlConnection_DA);
 const identity={usuarioGestionId:userId,idUsuarioRadicador:radicadorId,documentalAlias:alias,hasPermission,targetsVerifiedDatabase:sameDatabase};
 C.ensure(userId===141&&radicadorId===27&&hasPermission&&sameDatabase,'REAL_LOGIN_NOT_AUTHORIZED_FOR_SELECTED_CASE');
 const before=C.snapshot();C.validateBefore(before);comparePreflight(before,preflight.before);
 const target=before.targetRules[0];
 const body={Contexto:'RADICACION',NombreGabinete:'CONTABIL',Radicado:'2600496700167',Tipo:before.contexts[0].tipo_tramite_entrante_saliente===1?'entrante':'saliente',IdTipologiaDocumental:target.IdTipologia};
 if(mode==='check'){
  const record={phase:'real_login_and_sql_xml_preflight',status:'ready',identity,before,request:{method:'PATCH',path:endpoint,body},realPatchSent:false};
  const file=C.writeEvidence('166-login-real-ra-19263-expediente.json',record);
  process.stdout.write(JSON.stringify({status:'ready',identity,destinationId:target.IdTipologia,classification:{area:target.IdArea,series:target.IdSerie,subseries:target.IdSubSerie},xmlDocumentCount:before.expedientes.find(e=>e.id===575)?.xml?.documentNodeCount,realPatchSent:false,evidence:file})+'\n');return;
 }
 C.ensure(process.argv.includes('--supervised'),'ACTIVE_USER_SUPERVISION_REQUIRED');
 const checked=C.jsonc(C.path.join(C.evidence,'166-login-real-ra-19263-expediente.json'));
 C.ensure(checked.status==='ready'&&checked.identity.usuarioGestionId===userId,'CHECKED_LOGIN_NOT_READY');
 C.fs.writeFileSync(C.path.join(C.scratch,'patch-attempt.json'),JSON.stringify({startedAtUtc:new Date().toISOString(),documentId:19263,destinationId:target.IdTipologia,automaticRetryAllowed:false})+'\n',{flag:'wx'});
 const response=await client.request({method:'PATCH',url:cfg.baseUrl+endpoint,headers:{Accept:'application/json','Content-Type':'application/json',Authorization:'Bearer '+authentication.token},data:body,maxRedirects:0});
 const recognized=response.data&&typeof response.data.success==='boolean'&&/^(OK|TIPDOC-UPD-[A-Z-]+)$/.test(response.data.message||'');
 let after=null,readFailure=null;try{after=C.snapshot();}catch(error){readFailure=error.safeCode||'POST_REQUEST_READ_FAILED';}
 const persisted=after&&after.document.ID_TIPODOCUMENTO===target.IdTipologia&&after.inventory.ID_TIPO_DOCUMENTO===target.IdTipologia&&after.document.TIPODOCUMENTO===target.DescripcionTipologia&&after.inventory.DESCRIPCION_TIPO_DOCUMENTO===target.DescripcionTipologia;
 const classification=after&&after.document.ID_AREA===target.IdArea&&after.document.ID_SERIE===target.IdSerie&&after.document.ID_SUB_SERIE===target.IdSubSerie&&after.inventory.ID_AREA_DEPARTAMENTO===target.IdArea&&after.inventory.ID_SERIE_DOCUMENTO===target.IdSerie&&after.inventory.ID_SUBSERIE_DOCUMENTO===target.IdSubSerie;
 const otherFields=after&&after.documentOtherFields.sha256===before.documentOtherFields.sha256&&after.inventoryOtherFields.sha256===before.inventoryOtherFields.sha256;
 const indices=after&&after.indices.length===before.indices.length&&after.indices.every(i=>{const old=before.indices.find(x=>x.id===i.id);return old&&old.expedienteId===i.expedienteId&&i.typology===target.DescripcionTipologia&&i.otherFields.sha256===old.otherFields.sha256;});
 const expedientes=after&&after.expedientes.length===before.expedientes.length&&after.expedientes.every(e=>{const old=before.expedientes.find(x=>x.id===e.id);return old&&old.allFields.sha256===e.allFields.sha256&&old.pathHash===e.pathHash;});
 const xml=after&&after.expedientes.filter(e=>e.appliesXml).every(e=>{const old=before.expedientes.find(x=>x.id===e.id);return old&&e.xml?.targetMatches===1&&e.xml?.targetTypologyText===target.DescripcionTipologia&&e.xml.documentNodeCount===old.xml.documentNodeCount&&e.xml.allOtherXmlNodesDigest===old.xml.allOtherXmlNodesDigest;});
 const auditCounts=after&&after.inventoryAudits===before.inventoryAudits+1&&after.documentAudits===before.documentAudits+1;
 const checks={persisted:!!persisted,classificationFromRule:!!classification,otherDocumentInventoryFieldsPreserved:!!otherFields,indicesUpdatedOnlyInTypology:!!indices,expedientesUnchanged:!!expedientes,xmlOnlyTargetTypologyChanged:!!xml,auditCounts:!!auditCounts};
 const passed=response.statusCode===200&&recognized&&response.data.success===true&&response.data.data?.CambioAplicado===true&&Object.values(checks).every(Boolean);
 const record={caseId:'REAL-RA-EXP-01',phase:'real_supervised_patch_with_existing_expediente',environment:host.environment,identity,sourceCheckpointSha256:sourceDigest,
  supervisionContext:'User supplied radicado 2600496700167, document 19263 and requested Cuenta de Cobro with existing expediente; target rule and XML scope were displayed before the only PATCH.',
  request:{method:'PATCH',path:endpoint,body,attemptCount:1},http:{statusCode:response.statusCode,durationMs:response.durationMs,body:recognized?response.data:{contractRecognized:false}},before,after,readFailure,checks,realPatchSent:true,verdict:passed?'PASS':'FAIL_OR_PENDING',automaticRetryAllowed:false};
 const file=C.writeEvidence('167-e2e-real-ra-19263-expediente-resultado.json',record);
 process.stdout.write(JSON.stringify({verdict:record.verdict,httpStatus:response.statusCode,code:recognized?response.data.message:'UNRECOGNIZED_CONTRACT',requestId:recognized?response.data.meta?.RequestId:null,checks,evidence:file})+'\n');
 if(!passed)process.exitCode=1;
}
run().catch(error=>{process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'REAL_EXPEDIENTE_CASE_FAILED',automaticRetryAllowed:false})+'\n');process.exitCode=1;});
