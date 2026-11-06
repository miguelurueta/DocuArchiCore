'use strict';
// E2E de soporte documental modalidad 3 y respuesta obligatoria, comparada con legacy 2600456700110.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api');
const result={status:'pending',scenario:'Documentary support registration without Workflow task, response required, confirmed legacy reference 2600456700110',referenceRadicado:'2600456700110',environment:'Production',checks:[],http:[],created:[],inputDifferences:[],differences:[]};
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
 const referenceState=entero(get(initial[3][0],'id_estado_radicado'));const mustRelease=active.length===1&&Number(active[0].id_estado_radicado)===referenceState&&active[0].consecutivo_radicado===result.referenceRadicado;
 exigir(active.length===0||mustRelease,'OTRO_ACTIVO_NO_SE_MODIFICA');if(mustRelease)exigir(process.argv.includes('--release-reference-to-pending'),'REFERENCIA_ACTIVA_REQUIERE_LIBERACION_EXPLICITA');
 result.initialReferenceSha256=hashValue(initial);fs.writeFileSync(path.join(owned,'referencia-original-110-privada.json'),JSON.stringify(initial,null,2)+'\n',{mode:0o600});
 const overrides={ConnectionStrings__MySqlConnection_DA:conns.DA,ConnectionStrings__MySqlConnection_WF:conns.WF,DbEngine:'mysql'};for(const [k,v]of Object.entries(jwt))overrides['Jwt__'+k]=v;
 result.phase='start-production-api';const server=await startApi('support-comparison','Production',overrides);
 const cfg=configForAuthProfile(loadConfig(path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');cfg.baseUrl=server.baseUrl;const client=createHttpClient(cfg);result.phase='real-login';let auth;try{auth=await login(cfg,client);}catch{throw Error('SCRUM485_SUPPORT_LOGIN_FALLIDO');}
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));exigir(Number(claims.usuarioid)===anterior.actorGestion&&claims.defaulalias==='DA'&&claims.defaulaliaswf==='WF','ACTOR_INCORRECTO');const headers={Authorization:'Bearer '+auth.token,'Content-Type':'application/json'};
 if(mustRelease){
  result.phase='verify-active-exclusion';const negative=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',headers,data:p});result.http.push(resumenHttp('reject-existing-active',negative));
  exigir(negative.statusCode===400&&negative.data?.success===false&&(negative.data.errors||[]).some(e=>(e.Code||e.code)==='RADICACION_REGISTRO_ACTIVE_EXISTS'),'RECHAZO_ACTIVO_NO_CONFIRMADO');
  const unchanged=consultarRegistros(conns,result.referenceRadicado,0);comprobar('ACTIVE_REJECTION_PRESERVES_REFERENCE',hashValue(initial)===hashValue(unchanged));
  const [maxAfterReject]=readBatch(conns.DA,['SELECT MAX(id_Radicado) AS MaxId FROM RAD_GESTION']);comprobar('ACTIVE_REJECTION_DOES_NOT_REGISTER',Number(maxAfterReject[0].MaxId)===Number(max[0].MaxId));
  result.phase='release-explicit-reference';const pending=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/pendientes/'+referenceState+'/enviar-pendiente',headers,data:{}});result.http.push(resumenHttp('reference-to-pending',pending));exigir(pending.statusCode===200&&pending.data?.success===true,'REFERENCIA_NO_LIBERADA');
  result.referencePreparation={radicado:result.referenceRadicado,stateId:referenceState,oldState:0,newState:1,throughExistingApi:true,reason:'Explicit test setup: active uniqueness blocks equivalent registration for same actor/template.'};
 }
 const before=consultarRegistros(conns,result.referenceRadicado,0);result.referenceBeforeSha256=hashValue(before);
 const originalWithoutState=structuredClone(initial),preparedWithoutState=structuredClone(before);for(const groups of [originalWithoutState,preparedWithoutState]){const state=groups[3][0];state[Object.keys(state).find(k=>k.toLowerCase()==='estado')]=0;}
 comprobar('REFERENCE_PREPARATION_ONLY_CHANGES_DOCUMENTED_STATE',hashValue(originalWithoutState)===hashValue(preparedWithoutState));
 const workflowCounts=()=>readBatch(conns.WF,['SELECT COUNT(*) AS Total FROM INICIO_TAREAS_WORKFLOW','SELECT COUNT(*) AS Total FROM ESTADOS_TAREA_WORKFLOW','SELECT COUNT(*) AS Total FROM DAT_ADIC_TARCONTABILIDADCCV']).map(g=>Number(g[0].Total));const countsBefore=workflowCounts();
 result.phase='register-support-document';const response=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',headers,data:p});result.http.push(resumenHttp('register',response));exigir(response.statusCode===200&&response.data?.success===true,'ALTA_NO_EXITOSA');
 const r=response.data.data.ReturnRegistraRadicacion,number=String(r.ConsecutivoRadicado),id=entero(r.IdRadicado),state=entero(r.IdEstadoRadicado);exigir(id>Number(max[0].MaxId),'NO_ES_REGISTRO_NUEVO');result.created.push({radicado:number,radicadoId:id,stateId:state,taskId:0,retained:true,finalState:0});
 const current=consultarRegistros(conns,number,0);fs.writeFileSync(path.join(owned,'support-comparison-private.json'),JSON.stringify({reference:before,modern:current},null,2)+'\n',{mode:0o600});compararReferencias(before,current);
 comprobar('TABLE_CARDINALITIES_MATCH_REFERENCE',current.every((g,i)=>g.length===before[i].length));exigir([0,1,2,3,4].every(i=>current[i].length===1),'REGISTROS_DA_NO_UNICOS');const [doc,general,reply,da,audit]=current.map(g=>g[0]);
 comprobar('NO_WORKFLOW_ROWS_FOR_DOCUMENT',[5,6,7].every(i=>current[i].length===0));const countsAfter=workflowCounts();result.workflowGlobalCounts={before:countsBefore,after:countsAfter};comprobar('NO_WORKFLOW_INSERTS_DURING_SUPPORT_REGISTRATION',hashValue(countsBefore)===hashValue(countsAfter));
 comprobar('DA_WITHOUT_WORKFLOW_LINK',Number(get(da,'id_tarea_workflow')||0)===0);comprobar('RESPONSE_WITHOUT_WORKFLOW_LINK',Number(get(reply,'ID_TAREA_WF')||0)===0&&Number(get(reply,'ID_RUTA_WF')||0)===0);
 comprobar('CONSECUTIVE_LINKS',[[doc,'Consecutivo_Rad'],[general,'Consecutivo_Rad'],[reply,'RADICADO'],[da,'consecutivo_radicado']].every(([o,k])=>String(get(o,k))===number));
 comprobar('DOCUMENT_LINKS',Number(get(general,'id_Radicado_plantilla'))===id&&Number(get(da,'id_radicado'))===id);
 comprobar('RESPONSE_OWNER_IS_DESTINATION',Number(get(reply,'ID_REMIT_DEST_INT'))===p.Destinatario.id_Remit_Dest_Int);
 comprobar('RESPONSE_MANAGEMENT_OWNER_IS_ACTOR',Number(get(reply,'id_usuario_gestion_propietario'))===anterior.actorGestion);
 comprobar('RESPONSE_RADICADOR_MATCHES_REFERENCE',Number(get(reply,'ID_USUARIO_RADICADO')||0)===Number(get(before[2][0],'ID_USUARIO_RADICADO')||0),{legacy:Number(get(before[2][0],'ID_USUARIO_RADICADO')||0),modern:Number(get(reply,'ID_USUARIO_RADICADO')||0)});
 comprobar('EXTERNAL_SENDER_PRESERVED',Number(get(reply,'codigo_dest_externo'))===p.Remitente.id_Dest_Ext&&norm(get(reply,'DESTINATARIO'))===norm(p.Remitente.Nombre));
 comprobar('RESPONSE_REQUIRED_INDICATOR',Number(get(reply,'TIPO_RESPUESTA_ELAB_USUARIO'))===1);
 comprobar('AUDIT_LINKS_RESPONSE',Number(get(audit,'ID_RESPUESTA_RADICADO'))===Number(get(reply,'ID_RESPUESTA_RADICADO')));
 comprobar('AUDIT_ACTOR',Number(get(audit,'ID_USER'))===anterior.actorGestion);
 comprobar('AUDIT_DESCRIPTION',norm(get(audit,'desc_op'))==='RADICA SOLICITUD DE RESPUESTA'&&String(get(audit,'CAMPOS')).includes(number));
 comprobar('AUDIT_FULL_DATE',/^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$/.test(String(get(audit,'HORA_REGISTRO'))));
 comprobar('AUDIT_DATE_COHERENT',String(get(audit,'HORA_REGISTRO')).slice(0,10)===String(get(audit,'DATE_TRANS')).slice(0,10));
 comprobar('RADICADOR_PRESERVED',Number(get(da,'id_usuario_radicado'))===27);
 comprobar('DOCUMENTARY_DATE_PRESERVED',String(get(doc,'Fecha_Documento')).slice(0,10)===p.Campos.find(c=>c.NombreCampo==='Fecha_Documento').Valor);
 comprobar('DUE_DATE_PRESERVED',String(get(doc,'FECHALIMITERESPUESTA')).slice(0,10)===p.FECHALIMITERESPUESTA&&String(get(reply,'FECHA_VENCE')).slice(0,10)===p.FECHALIMITERESPUESTA);
 comprobar('DOCUMENTARY_FIELDS_MATCH_REFERENCE',['Descripcion_Documento','Numero_Folios','Anexos_Cor','Asunto','IDENTIFICACION_REMITENTE','GRUPOSOCIAL','MEDIORECEPCION','CODIGOCLIENTE','Destinatario_Cor','Remitente_Cor','Id_area_remit_dest_interno','Codigo_Sede'].every(k=>norm(get(doc,k))===norm(get(before[0][0],k))));
 comprobar('CONSECUTIVE_CONTEXT_PREFIX',number.slice(0,-4)===result.referenceRadicado.slice(0,-4));
 comprobar('TEMPLATE_FLAG_MATCHES_LEGACY',Number(get(doc,'Flag_Flow'))===Number(get(before[0][0],'Flag_Flow')),{legacy:Number(get(before[0][0],'Flag_Flow')),modern:Number(get(doc,'Flag_Flow'))});
 comprobar('GENERAL_FLAG_PRESERVED',Number(get(general,'Flag_Flow'))===0);comprobar('MODERN_RADICATION_TYPE_PERSISTED',Number(get(doc,'IdTipoRadicado'))===p.TipoRadicado.IdTipoRadicado);
 result.phase='verify-reference-unchanged-after-preparation';result.referenceAfterSha256=hashValue(consultarRegistros(conns,result.referenceRadicado,0));comprobar('REFERENCE_UNCHANGED_AFTER_DOCUMENTED_PREPARATION',result.referenceBeforeSha256===result.referenceAfterSha256);
 result.phase='completed';result.status=result.checks.some(c=>c.status==='failed')?'failed_functional_checks':result.differences.some(d=>d.category==='review_required')?'passed_checks_with_differences':'passed';if(result.status==='failed_functional_checks')process.exitCode=1;
}
if(require.main===module)ejecutarCasoSoporte().catch(error=>{result.status='failed_execution';result.failure=/^SCRUM485_SUPPORT_[A-Z_]+$/.test(error.message)?error.message:'SCRUM485_SUPPORT_EJECUCION_FALLIDA';result.failureType=error.name;process.exitCode=1;}).finally(async()=>{await detenerApisPropias();result.capturedAtUtc=new Date().toISOString();fs.mkdirSync(owned,{recursive:true});const report=path.join(owned,'soporte-comparacion-sanitizado.json');fs.writeFileSync(report,JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify({status:result.status,phase:result.phase,failure:result.failure,created:result.created,referencePreparation:result.referencePreparation,passed:result.checks.filter(c=>c.status==='passed').length,failed:result.checks.filter(c=>c.status==='failed'),http:result.http,report:path.relative(root,report)}));});
