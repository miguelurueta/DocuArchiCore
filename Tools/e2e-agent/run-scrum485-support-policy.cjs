'use strict';
// E2E real RQ-20..23: soporte sin solicitud de respuesta, comparado con legacy 2600456700110. Conserva los registros históricos.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api');
const result={status:'pending',scenario:'Canonical backend support: no response request/audit or Workflow task, atomic template flag 7, legacy reference 2600456700110',referenceRadicado:'2600456700110',environment:'Production',checks:[],http:[],created:[],inputDifferences:[],differences:[]};
const get=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())],norm=v=>v==null?v:String(v).trim().toUpperCase();
const hash=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex'),hashValue=v=>crypto.createHash('sha256').update(JSON.stringify(v)).digest('hex');
const literal=v=>'CONVERT(0x'+Buffer.from(String(v),'utf8').toString('hex')+' USING utf8)';
function exigir(ok,code){if(!ok)throw Error('SCRUM485_SUPPORT_'+code);}
function entero(v){const n=Number(v);exigir(Number.isSafeInteger(n)&&n>0,'IDENTIFICADOR_INVALIDO');return n;}
function comprobar(code,ok,detail){result.checks.push({code,status:ok?'passed':'failed',...(detail?{detail}: {})});}
function resumenHttp(operation,response){const metadata=response.data?.meta?.Metadata||{};const diagnostic=Object.fromEntries(['Stage','Operation','TechnicalCode'].filter(k=>typeof metadata[k]==='string'&&/^[A-Za-z0-9_-]{1,100}$/.test(metadata[k])).map(k=>[k,metadata[k]]));return {operation,status:response.statusCode,success:response.data?.success,codes:(response.data?.errors||[]).map(e=>e.Code||e.code).filter(c=>typeof c==='string'&&/^[A-Z][A-Z0-9_]{0,100}$/.test(c)),diagnostic,requestId:response.data?.meta?.RequestId};}
function consultarRegistros(conns,number,task){return [
 ...readBatch(conns.DA,[`SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad=${literal(number)}`,`SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad=${literal(number)}`,`SELECT * FROM ra_respuesta_radicado WHERE RADICADO=${literal(number)}`,`SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado=${literal(number)}`,`SELECT l.* FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO=${literal(number)} ORDER BY l.id_tran`]),
 ...readBatch(conns.WF,[`SELECT h.* FROM INICIO_TAREAS_WORKFLOW h JOIN DAT_ADIC_TARCONTABILIDADCCV d ON d.INICIO_TAREAS_WORKFLOW_ID_TAREA=h.id_Tarea WHERE d.RADICADO=${literal(number)}`,`SELECT s.* FROM ESTADOS_TAREA_WORKFLOW s JOIN DAT_ADIC_TARCONTABILIDADCCV d ON d.INICIO_TAREAS_WORKFLOW_ID_TAREA=s.Inicio_Tareas_Workflow_id_Tarea WHERE d.RADICADO=${literal(number)}`,`SELECT * FROM DAT_ADIC_TARCONTABILIDADCCV WHERE RADICADO=${literal(number)}`])
];}
function compararReferencias(reference,current){
 const names=['RAD_GESTION','ra_registro_general_radicacion','ra_respuesta_radicado','ra_rad_estados_modulo_radicacion','ra_log_respuesta_radicado','INICIO_TAREAS_WORKFLOW','ESTADOS_TAREA_WORKFLOW','DAT_ADIC_TARCONTABILIDADCCV'];
 const generated=new Set(['ID_RADICADO','ID_RADICADO_PLANTILLA','ID_REGISTRO_GENERAL_RADICADO','CONSECUTIVO_RAD','CONSECUTIVO_CODBARRA','RADICADO','CONSECUTIVO_RADICADO','ID_ESTADO_RADICADO','ID_TAREA_WORKFLOW','ID_TAREA','ID_ESTADO','ID_DAT','ID_RESPUESTA_RADICADO','ID_TRAN','INICIO_TAREAS_WORKFLOW_ID_TAREA']);
 result.tables=names.map((table,i)=>({table,referenceRows:reference[i].length,newRows:current[i].length,comparedColumns:reference[i].length===1&&current[i].length===1?Object.keys(reference[i][0]).length:0}));
 for(let i=0;i<names.length;i++){
  if(reference[i].length!==1||current[i].length!==1)continue;
  for(const key of Object.keys(reference[i][0])){const a=get(reference[i][0],key),b=get(current[i][0],key);if(norm(a)===norm(b))continue;
   const k=key.toUpperCase();let category='review_required';
   if(generated.has(k))category='new_identifier';
   else if(k==='ESTADO_ACTIVIDA_MODULO_RAD')category='initial_marker_difference_requires_review';
   else if(k==='ID_ACTIVIDAD_FLUJO_TRABAJO')category='flow_node_difference_requires_review';
   else if(k==='ID_TIPO_FLUJO_WORKFLOW'&&a===0&&b==null)category='reviewed_literal_zero_vs_null_flow_no_workflow';
   else if(k==='ESTADO'&&i===3)category='pending_reference_vs_new_active';
   else if(['TIPORADICADO','IDTIPORADICADO','PLACA'].includes(k))category='declared_input_difference';
   else if(/FECHA|DATE_TRANS|HORA_REGISTRO|UPDATED_AT|DURACION_INICIO_SELECCION/.test(k))category='new_event_or_preserved_modern_selection';
   else if(k==='CAMPOS'&&i===4)category='new_event_audit_description';
   else if(k==='IP_TRANS'&&i===4)category='different_test_client_address';
   else if(k==='LOG_ERROR_WF_ASING'&&a==null&&b==='')category='null_vs_empty_no_error';
   const safe=v=>v==null?v:typeof v==='number'?{valueOmitted:true}:typeof v==='string'?{valueOmitted:true,length:v.length}:undefined;
   result.differences.push({table:names[i],field:key,category,reference:safe(a),modern:safe(b)});
  }
 }
}

async function ejecutarCasoSoporte(){
 exigir(process.argv.includes('--live')&&process.argv.includes('--current-test-db'),'HABILITACION_EXPLICITA_REQUERIDA');
 const probarCierre=process.argv.includes('--exercise-closure');
 const retenerPendiente=process.argv.includes('--leave-pending');
 exigir(!probarCierre||process.argv.includes('--confirm-close-owned-fixture'),'CIERRE_REQUIERE_CONFIRMACION_EXPLICITA');
 exigir(!(probarCierre&&retenerPendiente),'PUNTOS_DE_REVISION_INCOMPATIBLES');
 require('dotenv').config({path:path.join(__dirname,'.env'),quiet:true});
 process.env.SCRUM307_MYSQL_DATA_DLL=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA'])for(const key of ['USER','PASSWORD'])process.env[prefix+'_'+key]=process.env['E2E_'+key];
 const conns={},jwt={};for(const name of ['appsettings.json','appsettings.Development.json']){const txt=fs.readFileSync(path.join(api,name),'utf8');for(const a of ['DA','WF'])conns[a]=configString(txt,'MySqlConnection_'+a)||conns[a];const section=txt.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const k of ['Key','Issuer','Audience'])jwt[k]=configString(section[1],k)||jwt[k];}
 const anterior=JSON.parse(fs.readFileSync(path.join(root,'.tmp/scrum485-flujo/entrada-privada.json'),'utf8'));
 const snapshot=JSON.parse(fs.readFileSync(path.join(root,'.tmp/scrum485-soporte/referencia-110-privada.json'),'utf8'));
 exigir(snapshot.referenceRadicado===result.referenceRadicado,'REFERENCIA_INCORRECTA');
 const initial=consultarRegistros(conns,result.referenceRadicado,0);exigir([0,1,2,3,4].every(i=>initial[i].length===1)&&[5,6,7].every(i=>initial[i].length===0),'REFERENCIA_NO_ES_SOPORTE');
 const docRef=initial[0][0],getRef=k=>get(docRef,k),p=structuredClone(anterior.payload);
 p.IdPlantilla=entero(getRef('System_Plantilla_Radicado_id_Plantilla'));
 p.ASUNTO=String(getRef('Asunto')??'');p.ANEXOS_COR=String(getRef('Anexos_Cor')??'');p.numeroFolios=Number(getRef('Numero_Folios'));p.FECHALIMITERESPUESTA=String(getRef('FECHALIMITERESPUESTA')).slice(0,10);
 p.Remitente={Nombre:String(getRef('Remitente_Cor')),id_Dest_Ext:entero(getRef('Remit_Dest_Interno_id_Remit_Dest_Int'))};p.Destinatario={Destinatario:String(getRef('Destinatario_Cor')),id_Remit_Dest_Int:entero(getRef('Destinatario_Externo_id_Dest_Ext'))};
 p.TipoPlantillaRadicado.IdTipoPlantillaRdicado=Number(getRef('Tipo_radicado_plantilla'))||1;
 p.expedienteRelacionado={Expediente:String(getRef('Expediente')??''),idExpediente:Number(getRef('id_Expediente'))||0};p.radicadoRelacionados=[];
 p.Campos=p.Campos.map(c=>{let v=getRef(c.NombreCampo);if(c.NombreCampo==='Fecha_Documento')v=String(v).slice(0,10);if(c.NombreCampo==='PLACA'&&(v==null||!String(v).trim()))v=c.Valor;return {...c,Valor:v==null?'':String(v)};});
 p.Tipo_tramite={Descripcion:snapshot.types[0].Descripcion_Doc,tipo_doc_entrante:entero(snapshot.typeId)};p.RE_flujo_trabajo={NombreFlujo:'',id_tipo_flujo_workflow:0};
 const [tipos,active,max]=readBatch(conns.DA,['SELECT id_Tipo_Doc_Entrante,tipo_tramite,requiere_respuesta,activo_modulo_respuesta,util_tipo_modulo_envio,id_ruta,ID_WF_FLUJOS_TRABAJO FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante='+entero(p.Tipo_tramite.tipo_doc_entrante),'SELECT id_estado_radicado,consecutivo_radicado FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla='+entero(p.IdPlantilla),'SELECT MAX(id_Radicado) AS MaxId FROM RAD_GESTION']);
 exigir(tipos.length===1&&Number(tipos[0].tipo_tramite)===1&&Number(tipos[0].util_tipo_modulo_envio)===3&&Number(tipos[0].requiere_respuesta)===1,'CONFIGURACION_CAMBIO');
 const screenshot=[['Descripcion_Documento','DEMANDAS'],['Fecha_Documento','2026-11-01'],['FECHALIMITERESPUESTA','2026-11-10'],['Numero_Folios','20'],['Anexos_Cor','nuevo item anexo'],['GRUPOSOCIAL','DESPLAZADO'],['MEDIORECEPCION','CURRIER']];
 exigir(screenshot.every(([field,value])=>norm(String(getRef(field)).slice(0,field==='Fecha_Documento'||field==='FECHALIMITERESPUESTA'?10:undefined))===norm(value)),'REFERENCIA_DIFIERE_IMAGEN');
 result.screenshotAgreement={status:'matched_visible_values',fields:screenshot.map(([f])=>f),subject:'Read complete subject from database; screenshot truncates it.'};
 fs.mkdirSync(owned,{recursive:true});
 const inputPath=path.join(owned,'entrada-110-privada.json');fs.writeFileSync(inputPath,JSON.stringify({actorGestion:anterior.actorGestion,payload:p},null,2)+'\n',{mode:0o600});result.inputSha256=hash(inputPath);result.inputDifferences=anterior.inputDifferences;
 const review=JSON.parse(fs.readFileSync(path.join(root,'openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/architecture-review.json'),'utf8'));
 result.sources=review.sourceEvidence.map(s=>{exigir(hash(path.resolve(root,s.path))===s.sha256,'FUENTES_CAMBIARON');return s;});result.harnessSha256=hash(__filename);
 result.assemblies=['MiApp.Repository','MiApp.Services'].map(name=>{const dll=path.join(api,'bin/Debug/net10.0',name+'.dll'),sha=hash(dll);exigir(sha===hash(path.join(root,'..',name,'bin/Debug/net10.0',name+'.dll'))&&sha===hash(path.join(root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0',name+'.dll')),'BINARIOS_NO_COINCIDEN');return {repository:name,sha256:sha,sourceState:'Current working-tree corrections, identified by source hashes.'};});
 exigir(active.length===0,'OTRO_ACTIVO_NO_SE_MODIFICA');
 result.initialReferenceSha256=hashValue(initial);fs.writeFileSync(path.join(owned,'referencia-original-110-privada.json'),JSON.stringify(initial,null,2)+'\n',{mode:0o600});
 const overrides={ConnectionStrings__MySqlConnection_DA:conns.DA,ConnectionStrings__MySqlConnection_WF:conns.WF,DbEngine:'mysql'};for(const [k,v]of Object.entries(jwt))overrides['Jwt__'+k]=v;
 result.phase='start-production-api';const server=await startApi('support-comparison','Production',overrides);
 const cfg=configForAuthProfile(loadConfig(path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');cfg.baseUrl=server.baseUrl;const client=createHttpClient(cfg);result.phase='real-login';let auth;try{auth=await login(cfg,client);}catch{throw Error('SCRUM485_SUPPORT_LOGIN_FALLIDO');}
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));exigir(Number(claims.usuarioid)===anterior.actorGestion&&claims.defaulalias==='DA'&&claims.defaulaliaswf==='WF','ACTOR_INCORRECTO');const headers={Authorization:'Bearer '+auth.token,'Content-Type':'application/json'};
 const before=consultarRegistros(conns,result.referenceRadicado,0);result.referenceBeforeSha256=hashValue(before);
 const originalWithoutState=structuredClone(initial),preparedWithoutState=structuredClone(before);for(const groups of [originalWithoutState,preparedWithoutState]){const state=groups[3][0];state[Object.keys(state).find(k=>k.toLowerCase()==='estado')]=0;}
 comprobar('REFERENCE_PREPARATION_ONLY_CHANGES_DOCUMENTED_STATE',hashValue(originalWithoutState)===hashValue(preparedWithoutState));
 const workflowCounts=()=>readBatch(conns.WF,['SELECT COUNT(*) AS Total FROM INICIO_TAREAS_WORKFLOW','SELECT COUNT(*) AS Total FROM ESTADOS_TAREA_WORKFLOW','SELECT COUNT(*) AS Total FROM DAT_ADIC_TARCONTABILIDADCCV']).map(g=>Number(g[0].Total));const countsBefore=workflowCounts();
 result.phase='register-support-document';const response=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',headers,data:p});result.http.push(resumenHttp('register',response));exigir(response.statusCode===200&&response.data?.success===true,'ALTA_NO_EXITOSA');
 const r=response.data.data.ReturnRegistraRadicacion,number=String(r.ConsecutivoRadicado),id=entero(r.IdRadicado),state=entero(r.IdEstadoRadicado);exigir(id>Number(max[0].MaxId),'NO_ES_REGISTRO_NUEVO');result.created.push({radicado:number,radicadoId:id,stateId:state,taskId:0,retained:true,finalState:0});
 const current=consultarRegistros(conns,number,0);fs.writeFileSync(path.join(owned,'support-comparison-private.json'),JSON.stringify({reference:before,modern:current},null,2)+'\n',{mode:0o600});compararReferencias(before,current);

 const expected=[1,1,0,1,0,0,0,0];
 comprobar('CARDINALITIES_MATCH_APPROVED_SUPPORT_POLICY',current.every((g,i)=>g.length===expected[i]));
 exigir(current.every((g,i)=>g.length===expected[i]),'CARDINALIDAD_INCORRECTA');
 const [doc,general,,da]=current.map(g=>g[0]);
 result.intentionalLegacyDifferences={responseRequest:{legacy:before[2].length,modern:0},responseRequestAudit:{legacy:before[4].length,modern:0},rule:'User-approved RQ-20, no response request without Workflow in backend module 3. Historical response rows remain unchanged.'};
 comprobar('NO_RESPONSE_REQUEST_OR_REQUEST_AUDIT',current[2].length===0&&current[4].length===0);
 comprobar('NO_WORKFLOW_ROWS_FOR_DOCUMENT',[5,6,7].every(i=>current[i].length===0));
 const countsAfter=workflowCounts();result.workflowGlobalCounts={before:countsBefore,after:countsAfter};
 comprobar('NO_WORKFLOW_INSERTS_DURING_SUPPORT_REGISTRATION',hashValue(countsBefore)===hashValue(countsAfter));
 comprobar('DA_WITHOUT_WORKFLOW_LINK',Number(get(da,'id_tarea_workflow')||0)===0);
 comprobar('CONSECUTIVE_LINKS',[[doc,'Consecutivo_Rad'],[general,'Consecutivo_Rad'],[da,'consecutivo_radicado']].every(([o,k])=>String(get(o,k))===number));
 comprobar('DOCUMENT_LINKS',Number(get(general,'id_Radicado_plantilla'))===id&&Number(get(da,'id_radicado'))===id);
 comprobar('RADICADOR_PRESERVED',Number(get(da,'id_usuario_radicado'))===27);
 comprobar('INITIAL_STATE_ACTIVE',Number(get(da,'estado'))===0);
 comprobar('DOCUMENTARY_DATE_PRESERVED',String(get(doc,'Fecha_Documento')).slice(0,10)===p.Campos.find(c=>c.NombreCampo==='Fecha_Documento').Valor);
 comprobar('DUE_DATE_PRESERVED',String(get(doc,'FECHALIMITERESPUESTA')).slice(0,10)===p.FECHALIMITERESPUESTA);
 comprobar('DOCUMENTARY_FIELDS_MATCH_REFERENCE',['Descripcion_Documento','Numero_Folios','Anexos_Cor','Asunto','IDENTIFICACION_REMITENTE','GRUPOSOCIAL','MEDIORECEPCION','CODIGOCLIENTE','Destinatario_Cor','Remitente_Cor','Id_area_remit_dest_interno','Codigo_Sede'].every(k=>norm(get(doc,k))===norm(get(before[0][0],k))));
 comprobar('CONSECUTIVE_CONTEXT_PREFIX',number.slice(0,-4)===result.referenceRadicado.slice(0,-4));
 comprobar('TEMPLATE_PREPARED_FLAG_MATCHES_LEGACY',Number(get(doc,'Flag_Flow'))===7&&Number(get(before[0][0],'Flag_Flow'))===7);
 comprobar('GENERAL_FLAG_PRESERVED',Number(get(general,'Flag_Flow'))===0);
 comprobar('MODERN_RADICATION_TYPE_PERSISTED',Number(get(doc,'IdTipoRadicado'))===p.TipoRadicado.IdTipoRadicado);
 const [configAfter]=readBatch(conns.DA,['SELECT util_tipo_modulo_envio,requiere_respuesta,activo_modulo_respuesta FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante='+entero(p.Tipo_tramite.tipo_doc_entrante)]);
 comprobar('BACKEND_CONFIGURATION_UNCHANGED',Number(configAfter[0].util_tipo_modulo_envio)===3&&Number(configAfter[0].requiere_respuesta)===1&&Number(configAfter[0].activo_modulo_respuesta)===1);
 const events=fs.readFileSync(server.log,'utf8').split(/\r?\n/).flatMap(line=>{try{return [JSON.parse(line)];}catch{return [];}});
 const warnings=events.filter(e=>e.State?.ErrorCode==='RADICACION_SOPORTE_RESPUESTA_OMITIDA');
 result.warning=warnings.map(e=>Object.fromEntries(['RequestId','Stage','Operation','ErrorCode','MetaStatus','DurationMs','UsuarioId','IdPlantilla','IdTipoTramite','ConfiguredRequiresResponse','EffectiveRequiresResponse'].map(k=>[k,e.State[k]])));
 comprobar('ONE_CORRELATED_NONBLOCKING_WARNING',warnings.length===1&&!!warnings[0].State.RequestId&&Number(warnings[0].State.UsuarioId)===anterior.actorGestion&&warnings[0].State.ConfiguredRequiresResponse===true&&warnings[0].State.EffectiveRequiresResponse===false);

 if(!probarCierre&&!retenerPendiente){
  result.phase='awaiting-joint-document-review';
  result.closeStatus='not_requested';
  result.reviewPoint={state:0,reason:'Retain the new registration assigned to the actor for document attachment. Sending to pending and closure are separate explicitly requested exercises.',pendingExecuted:false,closureExecuted:false};
  comprobar('RETAINED_ASSIGNED_FOR_DOCUMENT_REVIEW',Number(get(da,'estado'))===0&&Number(get(da,'id_usuario_radicado'))===27&&Number(get(da,'id_tarea_workflow')||0)===0);
  result.referenceAfterSha256=hashValue(consultarRegistros(conns,result.referenceRadicado,0));
  comprobar('REFERENCE_UNCHANGED_AT_ASSIGNED_REVIEW_POINT',result.referenceBeforeSha256===result.referenceAfterSha256);
  result.status=result.checks.some(c=>c.status==='failed')?'failed_functional_checks':result.differences.some(d=>d.category==='review_required')?'passed_assigned_review_with_differences':'passed_assigned_document_review';
  if(result.status==='failed_functional_checks')process.exitCode=1;
  return;
 }
 result.phase='own-document-to-pending';
 const pending=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/pendientes/'+state+'/enviar-pendiente',headers,data:{}});
 result.http.push(resumenHttp('own-document-to-pending',pending));
 exigir(pending.statusCode===200&&pending.data?.success===true,'PENDIENTE_NO_EXITOSO');
 let own=consultarRegistros(conns,number,0);
 comprobar('OWN_DOCUMENT_PENDING_WITHOUT_WORKFLOW',Number(get(own[3][0],'estado'))===1&&Number(get(own[3][0],'id_tarea_workflow')||0)===0);
 result.created[0].finalState=Number(get(own[3][0],'estado'));
 if(!probarCierre){
  result.phase='awaiting-joint-document-review';
  result.closeStatus='not_requested';
  result.reviewPoint={state:1,reason:'Pending for joint inspection and subsequent document attachment; closure is a separate explicitly requested exercise.',closureExecuted:false};
  comprobar('RETAINED_PENDING_FOR_DOCUMENT_REVIEW',result.created[0].finalState===1&&Number(get(own[3][0],'id_tarea_workflow')||0)===0);
  comprobar('WORKFLOW_TOTALS_UNCHANGED_AT_REVIEW_POINT',hashValue(countsBefore)===hashValue(workflowCounts()));
  result.referenceAfterSha256=hashValue(consultarRegistros(conns,result.referenceRadicado,0));
  comprobar('REFERENCE_UNCHANGED_AT_REVIEW_POINT',result.referenceBeforeSha256===result.referenceAfterSha256);
  result.status=result.checks.some(c=>c.status==='failed')?'failed_functional_checks':result.differences.some(d=>d.category==='review_required')?'passed_pending_review_with_differences':'passed_pending_document_review';
  if(result.status==='failed_functional_checks')process.exitCode=1;
  return;
 }
 result.phase='take-own-pending';
 const take=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/pendientes/'+state+'/tomar',headers,data:{}});
 result.http.push(resumenHttp('take-own-pending',take));
 exigir(take.statusCode===200&&take.data?.success===true,'TOMA_NO_EXITOSA');
 own=consultarRegistros(conns,number,0);
 comprobar('TAKE_PRESERVES_NO_WORKFLOW_OR_RESPONSE',Number(get(own[3][0],'estado'))===0&&Number(get(own[3][0],'id_tarea_workflow')||0)===0&&own[2].length===0&&own[4].length===0);
 result.created[0].finalState=Number(get(own[3][0],'estado'));
 result.phase='own-document-completion-policy';
 const policy=await client.request({method:'GET',url:server.baseUrl+'/api/radicacion/estados/'+state+'/politica-terminacion',headers});
 result.http.push(resumenHttp('completion-policy',policy));
 exigir(policy.statusCode===200&&policy.data?.success===true,'POLITICA_NO_EXITOSA');
 const pol=policy.data.data;
 comprobar('POLICY_OFFERS_CLOSE_WITHOUT_WORKFLOW',get(pol,'Mode')==='CloseRadication'&&get(get(pol,'NextAction'),'CommandUri')==='/api/radicacion/estados/'+state+'/cierre');
 const [topology]=readBatch(conns.DA,["SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_cierre_radicacion_idempotencia','ra_cierre_radicacion_auditoria')"]);
 result.closeTopology={requiredTables:2,foundTables:topology.length,engines:topology.map(x=>x.ENGINE),schemaChangesApplied:false};
 result.phase='close-own-document';
 const closeHeaders={...headers,'Idempotency-Key':crypto.randomUUID()};
 const closeInput={PolicyVersion:get(pol,'PolicyVersion')||'1.0',Confirmed:true};
 const closeUrl=server.baseUrl+get(get(pol,'NextAction'),'CommandUri');
 const close=await client.request({method:'POST',url:closeUrl,headers:closeHeaders,data:closeInput});
 result.http.push(resumenHttp('close-own-document',close));
 own=consultarRegistros(conns,number,0);result.created[0].finalState=Number(get(own[3][0],'estado'));
 if(close.statusCode===200&&close.data?.success===true){
  comprobar('OWN_DOCUMENT_CLOSED_WITHOUT_WORKFLOW_OR_RESPONSE',Number(get(own[3][0],'estado'))===2&&Number(get(own[3][0],'id_tarea_workflow')||0)===0&&own[2].length===0&&own[4].length===0&&Number(get(own[0][0],'Flag_Flow'))===7);
  const replay=await client.request({method:'POST',url:closeUrl,headers:closeHeaders,data:closeInput});
  result.http.push(resumenHttp('replay-own-close',replay));
  comprobar('CLOSE_REPLAY_IS_IDEMPOTENT',replay.statusCode===200&&replay.data?.success===true&&get(replay.data.data,'Replayed')===true);
  result.closeStatus='passed';
 }else{
  result.closeStatus='blocked';
  result.closeBlocker={http:resumenHttp('close-own-document',close),requiredTables:2,foundTables:topology.length,scope:'Existing closure API/schema, no broad migration authorized or applied.'};
  comprobar('FAILED_CLOSE_PRESERVES_ACTIVE_AND_NO_SIDE_EFFECTS',Number(get(own[3][0],'estado'))===0&&own[2].length===0&&own[4].length===0);
 }
 comprobar('LIFECYCLE_PRESERVES_WORKFLOW_TOTALS',hashValue(countsBefore)===hashValue(workflowCounts()));
 result.phase='verify-reference-unchanged-after-preparation';result.referenceAfterSha256=hashValue(consultarRegistros(conns,result.referenceRadicado,0));comprobar('REFERENCE_UNCHANGED_AFTER_DOCUMENTED_PREPARATION',result.referenceBeforeSha256===result.referenceAfterSha256);
 result.phase='completed';result.status=result.checks.some(c=>c.status==='failed')?'failed_functional_checks':result.closeStatus==='blocked'?'passed_registration_lifecycle_close_blocked':result.differences.some(d=>d.category==='review_required')?'passed_checks_with_differences':'passed';if(result.status==='failed_functional_checks')process.exitCode=1;
}
if(require.main===module)ejecutarCasoSoporte().catch(error=>{result.status='failed_execution';result.failure=/^SCRUM485_SUPPORT_[A-Z_]+$/.test(error.message)?error.message:'SCRUM485_SUPPORT_EJECUCION_FALLIDA';result.failureType=error.name;process.exitCode=1;}).finally(async()=>{await detenerApisPropias();result.capturedAtUtc=new Date().toISOString();fs.mkdirSync(owned,{recursive:true});const report=path.join(owned,'soporte-politica-sanitizado.json');fs.writeFileSync(report,JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify({status:result.status,phase:result.phase,failure:result.failure,created:result.created,closeStatus:result.closeStatus,passed:result.checks.filter(c=>c.status==='passed').length,failed:result.checks.filter(c=>c.status==='failed'),http:result.http,report:path.relative(root,report)}));});
