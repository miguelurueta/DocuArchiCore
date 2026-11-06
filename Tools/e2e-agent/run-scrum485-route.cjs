'use strict';
// E2E de alta por ruta sin flujo, comparada con la referencia legacy 2600466700108 confirmada por el usuario.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api');
const result={status:'pending',scenario:'Initial route registration without workflow definition, confirmed legacy reference 2600466700108',referenceRadicado:'2600466700108',environment:'Production',checks:[],http:[],created:[],inputDifferences:[],differences:[]};
const get=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())],norm=v=>v==null?v:String(v).trim().toUpperCase();
const hash=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex'),hashValue=v=>crypto.createHash('sha256').update(JSON.stringify(v)).digest('hex');
const literal=v=>'CONVERT(0x'+Buffer.from(String(v),'utf8').toString('hex')+' USING utf8)';
function exigir(ok,code){if(!ok)throw Error('SCRUM485_ROUTE_'+code);}
function entero(v){const n=Number(v);exigir(Number.isSafeInteger(n)&&n>0,'IDENTIFICADOR_INVALIDO');return n;}
function comprobar(code,ok,detail){result.checks.push({code,status:ok?'passed':'failed',...(detail?{detail}: {})});}
function resumenHttp(operation,response){const metadata=response.data?.meta?.Metadata||{};const diagnostic=Object.fromEntries(['Stage','Operation','TechnicalCode'].filter(k=>typeof metadata[k]==='string'&&/^[A-Za-z0-9_-]{1,100}$/.test(metadata[k])).map(k=>[k,metadata[k]]));return {operation,status:response.statusCode,success:response.data?.success,codes:(response.data?.errors||[]).map(e=>e.Code||e.code).filter(c=>typeof c==='string'&&/^[A-Z][A-Z0-9_]{0,100}$/.test(c)),diagnostic,requestId:response.data?.meta?.RequestId};}
function consultarRegistros(conns,number,task){return [
 ...readBatch(conns.DA,[`SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad=${literal(number)}`,`SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad=${literal(number)}`,`SELECT * FROM ra_respuesta_radicado WHERE RADICADO=${literal(number)}`,`SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado=${literal(number)}`,`SELECT l.* FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO=${literal(number)} ORDER BY l.id_tran`]),
 ...readBatch(conns.WF,[`SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=${entero(task)}`,`SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=${entero(task)} ORDER BY id_Estado`,`SELECT * FROM DAT_ADIC_TARCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${entero(task)}`])
];}
function compararReferencias(reference,current){
 const names=['RAD_GESTION','ra_registro_general_radicacion','ra_respuesta_radicado','ra_rad_estados_modulo_radicacion','ra_log_respuesta_radicado','INICIO_TAREAS_WORKFLOW','ESTADOS_TAREA_WORKFLOW','DAT_ADIC_TARCONTABILIDADCCV'];
 const generated=new Set(['ID_RADICADO','ID_RADICADO_PLANTILLA','ID_REGISTRO_GENERAL_RADICADO','CONSECUTIVO_RAD','CONSECUTIVO_CODBARRA','RADICADO','CONSECUTIVO_RADICADO','ID_ESTADO_RADICADO','ID_TAREA_WORKFLOW','ID_TAREA','ID_ESTADO','ID_DAT','INICIO_TAREAS_WORKFLOW_ID_TAREA']);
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
   else if(/FECHA|DURACION_INICIO_SELECCION/.test(k))category='new_event_or_preserved_modern_selection';
   else if(k==='LOG_ERROR_WF_ASING'&&a==null&&b==='')category='null_vs_empty_no_error';
   const safe=v=>v==null?v:typeof v==='number'?{valueOmitted:true}:typeof v==='string'?{valueOmitted:true,length:v.length}:undefined;
   result.differences.push({table:names[i],field:key,category,reference:safe(a),modern:safe(b)});
  }
 }
}
async function ejecutarCasoRuta(){
 exigir(process.argv.includes('--live')&&process.argv.includes('--current-test-db'),'HABILITACION_EXPLICITA_REQUERIDA');
 require('dotenv').config({path:path.join(__dirname,'.env'),quiet:true});
 process.env.SCRUM307_MYSQL_DATA_DLL=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA'])for(const key of ['USER','PASSWORD'])process.env[prefix+'_'+key]=process.env['E2E_'+key];
 const conns={},jwt={};for(const name of ['appsettings.json','appsettings.Development.json']){const txt=fs.readFileSync(path.join(api,name),'utf8');for(const a of ['DA','WF'])conns[a]=configString(txt,'MySqlConnection_'+a)||conns[a];const section=txt.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const k of ['Key','Issuer','Audience'])jwt[k]=configString(section[1],k)||jwt[k];}
 const anterior=JSON.parse(fs.readFileSync(path.join(root,'.tmp/scrum485-flujo/entrada-privada.json'),'utf8'));
 const snapshot=JSON.parse(fs.readFileSync(path.join(root,'.tmp/scrum485-ruta/referencia-108-privada.json'),'utf8'));
 exigir(snapshot.referenceRadicado===result.referenceRadicado,'REFERENCIA_CONFIRMADA_NO_UNICA');
 const referenceTask=entero(snapshot.taskId),reference=consultarRegistros(conns,result.referenceRadicado,referenceTask);
 exigir(reference[0].length===1&&reference[6].length===1,'REFERENCIA_DOCUMENTO_ESTADO_NO_UNICOS');
 const docRef=reference[0][0],getRef=k=>get(docRef,k),p=structuredClone(anterior.payload);
 p.IdPlantilla=entero(getRef('System_Plantilla_Radicado_id_Plantilla'));
 p.ASUNTO=String(getRef('Asunto')??'');p.ANEXOS_COR=String(getRef('Anexos_Cor')??'');p.numeroFolios=Number(getRef('Numero_Folios'));
 p.FECHALIMITERESPUESTA=String(getRef('FECHALIMITERESPUESTA')).slice(0,10);
 p.Remitente={Nombre:String(getRef('Remitente_Cor')),id_Dest_Ext:entero(getRef('Remit_Dest_Interno_id_Remit_Dest_Int'))};
 p.Destinatario={Destinatario:String(getRef('Destinatario_Cor')),id_Remit_Dest_Int:entero(getRef('Destinatario_Externo_id_Dest_Ext'))};
 p.TipoPlantillaRadicado.IdTipoPlantillaRdicado=Number(getRef('Tipo_radicado_plantilla'))||1;
 p.expedienteRelacionado={Expediente:String(getRef('Expediente')??''),idExpediente:Number(getRef('id_Expediente'))||0};p.radicadoRelacionados=[];
 p.Campos=p.Campos.map(c=>{let v=getRef(c.NombreCampo);if(c.NombreCampo==='Fecha_Documento')v=String(v).slice(0,10);if(c.NombreCampo==='PLACA'&&(v==null||!String(v).trim()))v=c.Valor;return {...c,Valor:v==null?'':String(v)};});
 p.Tipo_tramite={Descripcion:snapshot.types[0].Descripcion_Doc,tipo_doc_entrante:entero(snapshot.typeId)};
 p.RE_flujo_trabajo={NombreFlujo:'',id_tipo_flujo_workflow:0};
 const [tipos]=readBatch(conns.DA,['SELECT id_Tipo_Doc_Entrante,requiere_respuesta,activo_modulo_respuesta,util_tipo_modulo_envio,id_ruta,ID_WF_FLUJOS_TRABAJO FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante='+entero(p.Tipo_tramite.tipo_doc_entrante)]);
 exigir(tipos.length===1&&Number(tipos[0].util_tipo_modulo_envio)===2&&Number(tipos[0].requiere_respuesta)===0&&Number(tipos[0].ID_WF_FLUJOS_TRABAJO||0)===0&&Number(tipos[0].id_ruta)===9,'CONFIGURACION_CAMBIO');
 const input={actorGestion:anterior.actorGestion,payload:p,inputDifferences:anterior.inputDifferences};
 const captured={taskId:referenceTask,groups:reference};
 const expected={...anterior.expected,typeId:snapshot.typeId,flowId:0,flowOwner:0,initialMarker:1,flowActivityId:0,activityId:Number(get(reference[6][0],'Id_Actividad')),workflowOwner:Number(get(reference[6][0],'Id_Usuario'))};
 exigir(Number(get(docRef,'id_tipo_flujo_workflow')||0)===0&&Number(get(reference[6][0],'ID_FLUJO_TRABAJO')||0)===0&&Number(get(reference[6][0],'ID_ACTIVIDAD_FLUJO_TRABAJO')||0)===0,'REFERENCIA_NO_ES_RUTA');
 result.screenshotAgreement={status:'matched',fields:['Descripcion_Documento','Fecha_Documento','FECHALIMITERESPUESTA','Numero_Folios','Anexos_Cor','Asunto','GRUPOSOCIAL','MEDIORECEPCION']};
 const screenshot=[['Descripcion_Documento','FACTURA SERVICIOS PUBLICOS'],['Fecha_Documento','2023-04-25'],['FECHALIMITERESPUESTA','2026-11-06'],['Numero_Folios','2'],['Anexos_Cor','NA'],['Asunto','prueba ruta'],['GRUPOSOCIAL','DESPLAZADO'],['MEDIORECEPCION','CORREO ELECTRONICO']];
 exigir(screenshot.every(([field,value])=>norm(String(getRef(field)).slice(0,field==='Fecha_Documento'||field==='FECHALIMITERESPUESTA'?10:undefined))===norm(value)),'REFERENCIA_DIFIERE_IMAGEN');
 fs.mkdirSync(owned,{recursive:true});
 const inputPath=path.join(owned,'entrada-108-privada.json'),referencePath=path.join(owned,'referencia-108-privada.json');
 fs.writeFileSync(inputPath,JSON.stringify(input,null,2)+'\n',{mode:0o600});fs.writeFileSync(referencePath,JSON.stringify(captured,null,2)+'\n',{mode:0o600});
 result.inputDifferences=input.inputDifferences;result.inputSha256=hash(inputPath);result.referenceSnapshotSha256=hash(referencePath);
 result.dependencies=[{ticket:'SCRUM-487',scope:'Terminacion inicial autorizada con marcador 1; esta prueba valida el alta y no ejecuta el POST de terminacion.'}];
 const review=JSON.parse(fs.readFileSync(path.join(root,'openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/architecture-review.json'),'utf8'));
 result.sources=review.sourceEvidence.map(s=>{exigir(hash(path.resolve(root,s.path))===s.sha256,'FUENTES_CAMBIARON');return s;});
 result.harnessSha256=hash(__filename);result.assemblies=['MiApp.Repository','MiApp.Services'].map(name=>{const dll=path.join(api,'bin/Debug/net10.0',name+'.dll'),sha=hash(dll);exigir(sha===hash(path.join(root,'..',name,'bin/Debug/net10.0',name+'.dll'))&&sha===hash(path.join(root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0',name+'.dll')),'BINARIOS_NO_COINCIDEN');return {repository:name,sha256:sha,baseCommit:cp.execFileSync('git',['-C',path.join(root,'..',name),'rev-parse','HEAD'],{encoding:'utf8',windowsHide:true}).trim(),sourceState:'Working tree corrections; not represented as new commit'};});
 result.phase='read-reference-and-active';const before=consultarRegistros(conns,result.referenceRadicado,captured.taskId);result.referenceBeforeSha256=hashValue(before);
 exigir(hashValue(before)===hashValue(captured.groups),'REFERENCIA_CAMBIO');
 const [active,max]=readBatch(conns.DA,['SELECT COUNT(*) AS Total FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado='+entero(expected.radicador)+' AND system_plantilla_radicado_id_Plantilla='+entero(p.IdPlantilla),'SELECT MAX(id_Radicado) AS MaxId FROM RAD_GESTION']);
 const inspectionOnly=process.argv.includes('--inspect-only');exigir(inspectionOnly||Number(active[0].Total)===0,'OTRO_ACTIVO_NO_SE_MODIFICA');const beforeMax=Number(max[0].MaxId);result.readOnlyInspection=inspectionOnly;
 const overrides={ConnectionStrings__MySqlConnection_DA:conns.DA,ConnectionStrings__MySqlConnection_WF:conns.WF,DbEngine:'mysql'};for(const [k,v]of Object.entries(jwt))overrides['Jwt__'+k]=v;
 fs.mkdirSync(owned,{recursive:true});result.phase='start-production-api';const server=await startApi('route-comparison','Production',overrides);
 const cfg=configForAuthProfile(loadConfig(path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');cfg.baseUrl=server.baseUrl;const client=createHttpClient(cfg);result.phase='real-login';let auth;try{auth=await login(cfg,client);}catch{throw Error('SCRUM485_ROUTE_LOGIN_FALLIDO');}
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));exigir(Number(claims.usuarioid)===input.actorGestion&&claims.defaulalias==='DA'&&claims.defaulaliaswf==='WF','ACTOR_INCORRECTO');
 const headers={Authorization:'Bearer '+auth.token,'Content-Type':'application/json'};result.phase='create-route-registration';
 let id,state,number,task;
 if(inspectionOnly){
  const inspectPath=process.env.SCRUM485_INSPECT_PRIVATE;exigir(inspectPath,'INSPECCION_REQUIERE_ARTEFACTO_PROPIO');
  const partial=JSON.parse(fs.readFileSync(inspectPath,'utf8'));
  id=entero(get(partial.groups[0][0],'id_Radicado'));state=entero(get(partial.groups[3][0],'id_estado_radicado'));number=partial.radicado;task=entero(partial.taskId);
  result.inspected={radicado:number,radicadoId:id,stateId:state,taskId:task,createdBy:'Prior failed HTTP attempt; this run only reads and previews'};
 }else{
  const response=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',headers,data:p});result.http.push(resumenHttp('register',response));
  exigir(response.statusCode===200&&response.data?.success===true,'ALTA_NO_EXITOSA');const registered=response.data.data.ReturnRegistraRadicacion;id=entero(registered.IdRadicado);state=entero(registered.IdEstadoRadicado);number=String(registered.ConsecutivoRadicado);exigir(id>beforeMax,'NO_ES_REGISTRO_NUEVO');
  const [rowsState]=readBatch(conns.DA,['SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado='+state]);exigir(rowsState.length===1,'ESTADO_NO_UNICO');task=entero(rowsState[0].id_tarea_workflow);result.created.push({radicado:number,radicadoId:id,stateId:state,taskId:task,retained:true,finalState:0});
 }
 result.phase='compare-records';const current=consultarRegistros(conns,number,task);compararReferencias(before,current);fs.writeFileSync(path.join(owned,'route-comparison-private.json'),JSON.stringify({reference:before,modern:current},null,2)+'\n',{mode:0o600});
 comprobar('TABLE_CARDINALITIES_MATCH_REFERENCE',current.every((g,i)=>g.length===before[i].length));
 comprobar('NO_RESPONSE_OR_AUDIT_WHEN_NOT_REQUIRED',expected.requiresResponse===0&&current[2].length===0&&current[4].length===0);
 exigir([0,1,3,5,6,7].every(i=>current[i].length===1),'REGISTROS_PRINCIPALES_NO_UNICOS');const [doc,general,,da,,header,stateWF,dynamic]=current.map(g=>g[0]);
 comprobar('CONSECUTIVE_LINKS',[[doc,'Consecutivo_Rad'],[general,'Consecutivo_Rad'],[da,'consecutivo_radicado'],[dynamic,'RADICADO']].every(([o,k])=>String(get(o,k))===number));
 comprobar('DOCUMENT_LINKS',Number(get(general,'id_Radicado_plantilla'))===id&&Number(get(da,'id_radicado'))===id);
 comprobar('WORKFLOW_LINKS',[[header,'id_Tarea'],[stateWF,'Inicio_Tareas_Workflow_id_Tarea'],[dynamic,'INICIO_TAREAS_WORKFLOW_ID_TAREA']].every(([o,k])=>Number(get(o,k))===task));
 comprobar('RADICATION_STATE_LINKS_COMMITTED_WORKFLOW',Number(get(da,'id_tarea_workflow'))===task,{expected:task,actual:Number(get(da,'id_tarea_workflow'))});
 comprobar('ROUTE_WITHOUT_FLOW_ID_PRESERVED',Number(get(doc,'id_tipo_flujo_workflow'))===expected.flowId&&Number(get(stateWF,'ID_FLUJO_TRABAJO'))===expected.flowId&&Number(get(dynamic,'FLUJO_TRABAJO_WF'))===expected.flowId);
 comprobar('ROUTE_WITHOUT_FLOW_NODE_PRESERVED',Number(get(stateWF,'ID_ACTIVIDAD_FLUJO_TRABAJO'))===expected.flowActivityId,{expected:expected.flowActivityId,actual:Number(get(stateWF,'ID_ACTIVIDAD_FLUJO_TRABAJO'))});
 comprobar('ACTOR_ACTIVITY_AND_OWNER',Number(get(stateWF,'Id_Usuario'))===expected.workflowOwner&&Number(get(stateWF,'Id_Actividad'))===expected.activityId);
 comprobar('FLOW_OWNER_PRESERVED',Number(get(stateWF,'ID_USUARIO_WORKFLOW_FLUJO_TRABAJO'))===expected.flowOwner);
 comprobar('RECOVERY_STATE_PRESERVED',Number(get(stateWF,'ESTADO_RECUPERACION_FLUJO_TRABAJO'))===0);
 comprobar('ROUTE_ID_PRESERVED',Number(get(header,'Rutas_Workflow_Id_Ruta'))===expected.routeId&&Number(get(stateWF,'Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta'))===expected.routeId);
 comprobar('RADICADOR_PRESERVED',Number(get(da,'id_usuario_radicado'))===expected.radicador);
 comprobar('DOCUMENTARY_DATE_PRESERVED',String(get(doc,'Fecha_Documento')).slice(0,10)===p.Campos.find(c=>c.NombreCampo==='Fecha_Documento').Valor);
 comprobar('DUE_DATE_PRESERVED',String(get(doc,'FECHALIMITERESPUESTA')).slice(0,10)===p.FECHALIMITERESPUESTA);
 comprobar('DOCUMENTARY_FIELDS_MATCH_REFERENCE',['Descripcion_Documento','Numero_Folios','Anexos_Cor','Asunto','IDENTIFICACION_REMITENTE','GRUPOSOCIAL','MEDIORECEPCION','CODIGOCLIENTE','Destinatario_Cor','Remitente_Cor','Id_area_remit_dest_interno','Codigo_Sede'].every(k=>norm(get(doc,k))===norm(get(before[0][0],k))));
 comprobar('CONSECUTIVE_CONTEXT_PREFIX',number.slice(0,-4)===result.referenceRadicado.slice(0,-4));
 comprobar('INITIAL_RADICATION_MARKER_EXCLUDES_WORKFLOW_INBOX',Number(get(stateWF,'ESTADO_ACTIVIDA_MODULO_RAD'))===expected.initialMarker,{expected:expected.initialMarker,actual:Number(get(stateWF,'ESTADO_ACTIVIDA_MODULO_RAD'))});
 comprobar('MODERN_SELECTION_PRESERVED',get(stateWF,'Fecha_Seleccion')!=null);
 comprobar('TEMPLATE_AND_GENERAL_FLAGS',Number(get(doc,'Flag_Flow'))===7&&Number(get(general,'Flag_Flow'))===0);
 comprobar('MODERN_RADICATION_TYPE_PERSISTED',Number(get(doc,'IdTipoRadicado'))===p.TipoRadicado.IdTipoRadicado);
 result.routeEvidence={routeId:expected.routeId,flowId:0,nodeId:0,activityId:Number(get(stateWF,'Id_Actividad')),ownerId:Number(get(stateWF,'Id_Usuario'))};
 result.phase='preview-route-connectors';const preview=await client.request({method:'GET',url:server.baseUrl+'/api/workflow/tareas/'+task+'/transiciones',headers});result.http.push(resumenHttp('preview-route-connectors',preview));comprobar('ROUTE_CONNECTOR_PREVIEW_AVAILABLE',preview.statusCode===200&&preview.data?.success===true);
 result.phase='verify-reference-unchanged';result.referenceAfterSha256=hashValue(consultarRegistros(conns,result.referenceRadicado,captured.taskId));comprobar('LEGACY_REFERENCE_UNCHANGED',result.referenceBeforeSha256===result.referenceAfterSha256);
 result.phase='completed';result.status=result.checks.some(c=>c.status==='failed')?'failed_functional_checks':result.differences.some(d=>d.category==='review_required')?'passed_checks_with_differences':'passed';if(result.status==='failed_functional_checks')process.exitCode=1;
}
if(require.main===module)ejecutarCasoRuta().catch(error=>{result.status='failed_execution';result.failure=/^SCRUM485_ROUTE_[A-Z_]+$/.test(error.message)?error.message:'SCRUM485_ROUTE_EJECUCION_FALLIDA';result.failureType=error.name;process.exitCode=1;}).finally(async()=>{await detenerApisPropias();result.capturedAtUtc=new Date().toISOString();fs.mkdirSync(owned,{recursive:true});const report=path.join(owned,'ruta-comparacion-sanitizado.json');fs.writeFileSync(report,JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify({status:result.status,phase:result.phase,failure:result.failure,created:result.created,inspected:result.inspected,passed:result.checks.filter(c=>c.status==='passed').length,failed:result.checks.filter(c=>c.status==='failed'),http:result.http,report:path.relative(root,report)}));});
