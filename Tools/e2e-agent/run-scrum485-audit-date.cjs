'use strict';
// Alta real y contraste con la captura del radicado legacy al momento de creación.
// Conserva las altas nuevas; nunca modifica ni elimina los registros históricos.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient');const {login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api');
const result={status:'pending',scenario:'Real registration with full audit date projected by legacy consumer; initial-marker dependency remains open',referenceRadicado:'2600456700100',positiveE2E:true,runtimeEnvironment:'Production',authentication:'Real login and JWT; complete API/original DI',knownOpenFindings:['RADICATION_INITIAL_MARKER_ALLOWS_ENLACE_INBOX'],checks:[],created:[],unexpectedDifferences:[],expectedDifferences:[]};
const field=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())];
const hash=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
const hashValue=v=>crypto.createHash('sha256').update(JSON.stringify(v)).digest('hex');
function exigir(v,code){if(!v)throw Error('SCRUM485_POSITIVE_'+code);}
function id(v){const n=Number(v);exigir(Number.isSafeInteger(n)&&n>0,'ID_INVALIDO');return n;}
function ident(v){exigir(typeof v==='string'&&/^[A-Za-z_][A-Za-z0-9_]*$/.test(v),'TABLA_INVALIDA');return '`'+v+'`';}
const literal=v=>'CONVERT(0x'+Buffer.from(String(v),'utf8').toString('hex')+' USING utf8)';
const valor=v=>v==null?'':String(v).trim();
const fecha=v=>valor(v).replace('T',' ').slice(0,19);
function comprobar(code,ok){result.checks.push({code,status:ok?'passed':'failed'});}
function filasSnapshot(file){const s=JSON.parse(fs.readFileSync(file,'utf8'));return {capturedAtUtc:s.capturedAtUtc,rows:s.results.map(r=>{exigir(r.rows.length===1,'SNAPSHOT_NO_UNICO');return r.rows[0];})};}
function leerFilas(conns,tab,consecutive,task){
 const da=readBatch(conns.DA,[
  'SELECT * FROM '+ident(tab)+' WHERE Consecutivo_Rad='+literal(consecutive),
  'SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='+literal(consecutive),
  'SELECT * FROM ra_respuesta_radicado WHERE RADICADO='+literal(consecutive),
  'SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='+literal(consecutive),
  'SELECT l.* FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO='+literal(consecutive)+' ORDER BY l.id_tran'
 ]);
 const wf=readBatch(conns.WF,[
  'SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea='+id(task),
  'SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea='+id(task)+' ORDER BY id_Estado',
  'SELECT * FROM '+ident('DAT_ADIC_TAR'+result.routeName)+' WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA='+id(task)
 ]);return [...da,...wf];
}
function comparar(legacy,modern){
 const tables=['plantilla','registro_general','respuesta','estado_DA','auditoria','inicio_workflow','estado_workflow','datos_dinamicos_workflow'];
 const generated=new Set(['ID_RADICADO','ID_RADICADO_PLANTILLA','ID_REGISTRO_GENERAL_RADICADO','CONSECUTIVO_RAD','CONSECUTIVO_CODBARRA','RADICADO','CONSECUTIVO_RADICADO','CONSECUTIVO','ID_RESPUESTA_RADICADO','ID_ESTADO_RADICADO','ID_TAREA_WORKFLOW','ID_TAREA_WF','ID_TRAN','ID_TAREA','ID_ESTADO','ID_DAT','INICIO_TAREAS_WORKFLOW_ID_TAREA']);
 const operational=new Set(['FECHA_RADICADO','FECHA_REGISTRO','FECHA_INI_WORKFLOW','FECHA_INICIO','FECHA_SELECCION','DATE_TRANS','HORA_REGISTRO','FECHARADICADO','UPDATED_AT']);
 for(let i=0;i<tables.length;i++){
  for(const name of Object.keys(legacy[i])){
   const a=field(legacy[i],name),b=field(modern[i],name);if((a==null&&b==null)||(a!=null&&b!=null&&valor(a)===valor(b)))continue;
   const upper=name.toUpperCase();let reason;
   if(generated.has(upper))reason='Identificador/consecutivo nuevo; integridad cruzada comprobada por separado.';
   else if(operational.has(upper))reason='Otro evento de alta; coherencia del instante moderno comprobada por separado.';
   else if(['TIPORADICADO','IDTIPORADICADO','PLACA'].includes(upper))reason='Diferencia declarada de entrada moderna; dato reutilizado de la prueba 0098.';
   else if(upper==='CAMPOS')reason='Texto de auditoría del nuevo evento; estructura y referencia comprobadas por separado.';
   else if(upper==='IP_TRANS')reason='Origen técnico HTTP local del nuevo evento.';
   else if(['USER_OPER','USUARIO_RESPONSABLE','DESTINATARIO','ASUNTO','MODULO_REGISTRO'].includes(upper)&&valor(a).toUpperCase()===valor(b).toUpperCase())reason='Solo diferencia de mayúsculas/minúsculas.';
   const diff={table:tables[i],field:name};
   if(reason)result.expectedDifferences.push({...diff,reason});else result.unexpectedDifferences.push({...diff,legacyNull:a==null,modernNull:b==null,legacyType:typeof a,modernType:typeof b});
  }
 }
 result.comparedTables=tables.map((table,i)=>({table,legacyColumns:Object.keys(legacy[i]).length,modernColumns:Object.keys(modern[i]).length}));
}
function verificarRegistro(rows,payload,ctx){
 exigir(rows.every(r=>r.length===1),'FILAS_NUEVAS_NO_UNICAS');const [p,g,a,s,l,w,e,d]=rows.map(r=>r[0]);
 const n=(o,k)=>Number(field(o,k));const eq=(o,k,v)=>valor(field(o,k))===valor(v);
 comprobar('DAT_RADICADO_EQUALS_GENERATED',eq(d,'RADICADO',field(p,'Consecutivo_Rad')));
 comprobar('WORKFLOW_LOOKUP_BY_RADICADO',n(d,'INICIO_TAREAS_WORKFLOW_ID_TAREA')===n(w,'id_Tarea'));
 comprobar('GENERAL_LINK',n(g,'id_Radicado_plantilla')===n(p,'id_Radicado')&&eq(g,'Consecutivo_Rad',field(p,'Consecutivo_Rad')));
 comprobar('DA_LINK',n(s,'id_radicado')===n(p,'id_Radicado')&&n(s,'id_tarea_workflow')===n(w,'id_Tarea'));
 comprobar('ANSWER_LINK',n(a,'ID_TAREA_WF')===n(w,'id_Tarea')&&n(a,'ID_RUTA_WF')===ctx.routeId&&n(a,'ID_REMIT_DEST_INT')===payload.Destinatario.id_Remit_Dest_Int);
 comprobar('ANSWER_SENDER_AND_RESPONSE_FLAG',eq(a,'DESTINATARIO',payload.Remitente.Nombre)&&n(a,'TIPO_RESPUESTA_ELAB_USUARIO')===1);
 comprobar('ANSWER_RESPONSIBLE_PRESERVED',n(a,'ID_REMIT_DEST_INT')===payload.Destinatario.id_Remit_Dest_Int);
 comprobar('ACTOR_WORKFLOW_OWNER',n(e,'Id_Usuario')===ctx.workflowUser&&n(e,'Id_Actividad')===ctx.activity&&n(s,'id_usuario_radicado')===ctx.radicador);
 comprobar('ROUTE_PRESERVED',n(w,'Rutas_Workflow_id_Ruta')===ctx.routeId&&n(e,'Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta')===ctx.routeId);
 comprobar('MARKERS_INITIAL_COMPLETE',n(p,'Flag_Flow')===7&&n(g,'Flag_Flow')===0&&n(s,'estado')===0&&n(e,'ESTADO_TAREA')===0&&n(e,'ESTADO_ACTIVIDA_MODULO_RAD')===0);
 comprobar('MODERN_TIPO_RADICADO_PERSISTED',n(p,'IdTipoRadicado')===payload.TipoRadicado.IdTipoRadicado&&n(a,'IdTipoRadicado')===payload.TipoRadicado.IdTipoRadicado);
 comprobar('DOCUMENT_AND_DUE_DATES',fecha(field(p,'Fecha_Documento')).slice(0,10)===payload.Campos.find(c=>c.NombreCampo==='Fecha_Documento').Valor&&fecha(field(p,'FECHALIMITERESPUESTA')).slice(0,10)===payload.FECHALIMITERESPUESTA&&fecha(field(a,'FECHA_VENCE')).slice(0,10)===payload.FECHALIMITERESPUESTA);
 const instant=fecha(field(p,'Fecha_Radicado'));
 comprobar('OPERATIONAL_INSTANT_SHARED',[field(s,'fecha_registro'),field(a,'FECHA_REGISTRO'),field(w,'Fecha_Ini_Workflow'),field(e,'FECHA_INICIO'),field(e,'FECHA_SELECCION'),field(d,'FECHARADICADO')].every(v=>fecha(v)===instant));
 comprobar('AUDIT_INSTANT_SHARED',fecha(field(l,'DATE_TRANS')).slice(0,10)===instant.slice(0,10)&&fecha(field(l,'HORA_REGISTRO'))===instant);
 comprobar('AUDIT_OPERATION_AND_CONTENT',eq(l,'desc_op','RADICA SOLICITUD DE RESPUESTA')&&valor(field(l,'CAMPOS')).includes(valor(field(p,'Consecutivo_Rad')))&&valor(field(l,'CAMPOS')).includes(ctx.table)&&n(l,'ID_USER')===ctx.actor&&n(l,'ID_RESPUESTA_RADICADO')===n(a,'ID_RESPUESTA_RADICADO'));
 comprobar('AUDIT_MODULE',eq(l,'MODULO_REGISTRO','RADICACION'));
}
async function ejecutarAltaComparable(){
 exigir(process.argv.includes('--live')&&process.argv.includes('--current-test-db')&&process.argv.includes('--positive'),'HABILITACION_EXPLICITA_REQUERIDA');
 require('dotenv').config({path:path.join(__dirname,'.env'),quiet:true});
 exigir(process.env.E2E_USER&&process.env.E2E_PASSWORD,'CREDENCIALES_REALES_REQUERIDAS');
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){process.env[prefix+'_USER']=process.env.E2E_USER;process.env[prefix+'_PASSWORD']=process.env.E2E_PASSWORD;}
 process.env.SCRUM307_MYSQL_DATA_DLL=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 fs.mkdirSync(owned,{recursive:true});const conns={},jwt={};
 for(const name of ['appsettings.json','appsettings.Development.json']){const text=fs.readFileSync(path.join(api,name),'utf8');for(const alias of ['DA','WF'])conns[alias]=configString(text,'MySqlConnection_'+alias)||conns[alias];const section=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const k of ['Key','Issuer','Audience'])jwt[k]=configString(section[1],k)||jwt[k];}
 const inputPath=path.join(root,'.tmp/scrum485-implementation/entrada-positiva-privada.json'),input=JSON.parse(fs.readFileSync(inputPath,'utf8')),payload=input.payload;
 result.inputDifferences=input.inputDifferences;result.inputProvenance={referenceRadicado:input.referenceRadicado,reusedModernFixture:input.reusedModernFixture,payloadSha256:hashValue(payload),inputFileSha256:hash(inputPath),selection:'Reuses TipoRadicado and existing PLACA from the earlier successful modern E2E under the request for a real positive comparison; not a claim of user-selected values.'};
 const review=JSON.parse(fs.readFileSync(path.join(root,'openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/architecture-review.json'),'utf8'));
 result.sources=review.sourceEvidence.map(x=>{exigir(hash(path.resolve(root,x.path))===x.sha256,'FUENTES_CAMBIARON');return x;});
 result.provenance=['MiApp.Repository','MiApp.Services'].map(repo=>{const dir=path.resolve(root,'..',repo),dll=path.join(api,'bin/Debug/net10.0',repo+'.dll');exigir(hash(dll)===hash(path.join(dir,'bin/Debug/net10.0',repo+'.dll'))&&hash(dll)===hash(path.join(root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0',repo+'.dll')),'BINARIOS_DISTINTOS');return {repository:repo,baseCommit:cp.execFileSync('git',['-C',dir,'rev-parse','HEAD'],{encoding:'utf8',windowsHide:true}).trim(),workingTree:'uncommitted expansion checked by source hashes',assemblySha256:hash(dll)};});
 result.harnessSha256=hash(__filename);result.apiAssemblySha256=hash(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll'));
 const [templates,actors]=readBatch(conns.DA,[
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado FROM system_plantilla_radicado WHERE id_Plantilla='+id(payload.IdPlantilla),
  'SELECT Relacion_Id_Usuario_Radicacion,Relacion_Workflow FROM remit_dest_interno WHERE id_Remit_Dest_Int='+id(input.actorGestion)
 ]);exigir(templates.length===1&&actors.length===1,'CONFIGURACION_DA_INVALIDA');
 const [contexts]=readBatch(conns.WF,['SELECT u.idU_suario,u.Grupos_Workflow_Rutas_Workflow_id_Ruta,g.id_Actividad,r.Nombre_Ruta FROM usuario_workflow u JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo JOIN rutas_workflow r ON r.id_Ruta=u.Grupos_Workflow_Rutas_Workflow_id_Ruta WHERE u.Relacion_Gestion='+id(input.actorGestion)]);exigir(contexts.length===1,'CONTEXTO_WF_NO_UNICO');
 const ctx={actor:input.actorGestion,radicador:id(actors[0].Relacion_Id_Usuario_Radicacion),workflowUser:id(contexts[0].idU_suario),activity:id(contexts[0].id_Actividad),routeId:id(contexts[0].Grupos_Workflow_Rutas_Workflow_id_Ruta),table:templates[0].Nombre_Plantilla_Radicado};result.routeName=contexts[0].Nombre_Ruta;
 const legacyDa=filasSnapshot(path.join(root,'.tmp/comparacion-radicado-0100/DA-legacy.json')),legacyWf=filasSnapshot(path.join(root,'.tmp/comparacion-radicado-0100/WF-legacy.json')),legacy=[...legacyDa.rows,...legacyWf.rows];
 result.legacySnapshot={daCapturedAtUtc:legacyDa.capturedAtUtc,wfCapturedAtUtc:legacyWf.capturedAtUtc,daSha256:hash(path.join(root,'.tmp/comparacion-radicado-0100/DA-legacy.json')),wfSha256:hash(path.join(root,'.tmp/comparacion-radicado-0100/WF-legacy.json'))};
 const liveLegacyBefore=leerFilas(conns,ctx.table,result.referenceRadicado,1091);result.legacyLiveBeforeSha256=hashValue(liveLegacyBefore);
 const [active,maxima]=readBatch(conns.DA,[
  'SELECT COUNT(*) AS Total FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado='+ctx.radicador+' AND system_plantilla_radicado_id_Plantilla='+payload.IdPlantilla,
  'SELECT MAX(id_Radicado) AS MaxId FROM '+ident(ctx.table)
 ]);exigir(Number(active[0].Total)===0 || (Number(active[0].Total)===1 && process.argv.includes('--release-previous-owned-fixture')),'ACTIVO_PREEXISTENTE_NO_SE_MODIFICA');const beforeMax=Number(maxima[0].MaxId);
 const overrides={ConnectionStrings__MySqlConnection_DA:conns.DA,ConnectionStrings__MySqlConnection_WF:conns.WF,DbEngine:'mysql'};for(const [k,v]of Object.entries(jwt))overrides['Jwt__'+k]=v;
 const cfg=configForAuthProfile(loadConfig(process.env.SCRUM485_SOURCE_CONFIG||path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');
 result.phase='start-production-api';const server=await startApi('comparable-positivo','Production',overrides);cfg.baseUrl=server.baseUrl;cfg.probe={...cfg.probe,disableKeepAlive:true,timeoutMs:120000};
 result.phase='real-login';let auth;try{auth=await login(cfg,createHttpClient(cfg));}catch{throw Error('SCRUM485_POSITIVE_LOGIN_FALLIDO');}
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));exigir(Number(claims.usuarioid)===ctx.actor&&claims.defaulalias==='DA'&&claims.defaulaliaswf==='WF','ACTOR_INCORRECTO');
 const client=createHttpClient(cfg),headers={Authorization:'Bearer '+auth.token,'Content-Type':'application/json'};
 if(Number(active[0].Total)===1){
  const previous=JSON.parse(fs.readFileSync(path.join(root,'.tmp/scrum485-auditoria-comparativa/snapshot-privado.json'),'utf8')).records.find(r=>r.number==='2600456700102');
  exigir(previous?.task===1093,'FIXTURE_ANTERIOR_NO_ACREDITADO');
  const current=leerFilas(conns,ctx.table,'2600456700102',1093);
  exigir(hashValue(current)===hashValue(previous.groups),'FIXTURE_ANTERIOR_CAMBIO_NO_SE_MODIFICA');
  const [ownActive]=readBatch(conns.DA,['SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado='+ctx.radicador+' AND system_plantilla_radicado_id_Plantilla='+payload.IdPlantilla]);
  exigir(ownActive.length===1&&Number(ownActive[0].id_estado_radicado)===276,'ACTIVO_NO_ES_FIXTURE_PROPIO');
  const released=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/pendientes/276/enviar-pendiente',headers,data:{}});
  exigir(released.statusCode===200&&released.data?.success===true,'LIBERACION_FIXTURE_NO_CONFIRMADA');
  result.previousOwnedFixture={radicado:'2600456700102',stateId:276,taskId:1093,changedThroughApiOnly:true,previousState:0,targetState:1,httpStatus:released.statusCode};
 }
 const registrar=async label=>{
  result.phase=label;const response=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',headers,data:payload});
  const codes=(response.data?.errors||[]).map(e=>e.Code).filter(v=>typeof v==='string'&&/^[A-Z][A-Z0-9_]{0,100}$/.test(v));
  const fields=(response.data?.errors||[]).map(e=>e.Field).filter(v=>typeof v==='string'&&/^[A-Za-z_][A-Za-z0-9_]{0,80}$/.test(v));
  result.httpCalls=result.httpCalls||[];result.httpCalls.push({operation:label,httpStatus:response.statusCode,success:response.data?.success,errorCodes:codes,validationFields:fields});return response;
 };
 const first=await registrar('create-first');exigir(first.ok&&first.statusCode===200&&first.data?.success===true,'ALTA_PRIMERA_NO_EXITOSA');
 const record=first.data.data.ReturnRegistraRadicacion,recordId=id(record.IdRadicado),stateId=id(record.IdEstadoRadicado),consecutive=String(record.ConsecutivoRadicado);exigir(recordId>beforeMax,'REGISTRO_NO_ES_NUEVO');
 const [stateRows]=readBatch(conns.DA,['SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado='+stateId]);exigir(stateRows.length===1,'ESTADO_NO_UNICO');const taskId=id(stateRows[0].id_tarea_workflow);
 result.created.push({radicado:consecutive,radicadoId:recordId,stateId,taskId,finalState:0,retained:true});
 result.phase='verify-first-tables';const firstRows=leerFilas(conns,ctx.table,consecutive,taskId);verificarRegistro(firstRows,payload,ctx);comparar(legacy,firstRows.map(r=>r[0]));
 const [projection]=readBatch(conns.DA,['SELECT HORA_REGISTRO AS FECHA_REGISTRO FROM ra_log_respuesta_radicado WHERE ID_RESPUESTA_RADICADO='+id(field(firstRows[2][0],'ID_RESPUESTA_RADICADO'))]);
 comprobar('LEGACY_AUDIT_PROJECTION_PRESERVES_FULL_DATE',projection.length===1&&fecha(projection[0].FECHA_REGISTRO)===fecha(field(firstRows[0][0],'Fecha_Radicado')));
 result.auditProjection={column:'HORA_REGISTRO AS FECHA_REGISTRO',value:projection[0]?.FECHA_REGISTRO,expected:fecha(field(firstRows[0][0],'Fecha_Radicado'))};
 fs.writeFileSync(path.join(owned,'comparacion-tablas-privada.json'),JSON.stringify({legacy,modern:firstRows.map(r=>r[0])},null,2)+'\n',{mode:0o600});
 const duplicate=await registrar('reject-second-while-active');comprobar('DUPLICATE_ACTIVE_REJECTED',duplicate.statusCode===400&&duplicate.data?.errors?.some(e=>e.Code==='RADICACION_REGISTRO_ACTIVE_EXISTS'));
 const [numberAfterDuplicate]=readBatch(conns.DA,['SELECT COUNT(*) AS Total FROM '+ident(ctx.table)+' WHERE id_Radicado>'+beforeMax]);comprobar('DUPLICATE_DID_NOT_CREATE_RECORD',Number(numberAfterDuplicate[0].Total)===1);
 if(process.argv.includes('--verify-active-release')){
  exigir(result.checks.every(c=>c.status==='passed'),'VERIFICACION_INICIAL_FALLIDA_NO_SE_CAMBIA_ESTADO');
  result.phase='send-own-record-to-pending';const pending=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/pendientes/'+stateId+'/enviar-pendiente',headers,data:{}});
  result.httpCalls.push({operation:result.phase,httpStatus:pending.statusCode,success:pending.data?.success});exigir(pending.statusCode===200&&pending.data?.success===true,'PENDIENTE_NO_CONFIRMADO');
  const [pendingState]=readBatch(conns.DA,['SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado='+stateId]);comprobar('OWN_STATE_MOVED_TO_PENDING',Number(pendingState[0].estado)===1);result.created[0].finalState=1;
  const second=await registrar('create-after-pending');exigir(second.statusCode===200&&second.data?.success===true,'ALTA_TRAS_PENDIENTE_NO_EXITOSA');
  const r=second.data.data.ReturnRegistraRadicacion;const [s]=readBatch(conns.DA,['SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado='+id(r.IdEstadoRadicado)]);
  result.created.push({radicado:String(r.ConsecutivoRadicado),radicadoId:id(r.IdRadicado),stateId:id(r.IdEstadoRadicado),taskId:id(s[0].id_tarea_workflow),finalState:0,retained:true});
  comprobar('NEW_RECORD_ALLOWED_AFTER_PENDING',id(r.IdRadicado)>recordId&&String(r.ConsecutivoRadicado)!==consecutive);
  verificarRegistro(leerFilas(conns,ctx.table,String(r.ConsecutivoRadicado),id(s[0].id_tarea_workflow)),payload,ctx);
 }
 const liveLegacyAfter=leerFilas(conns,ctx.table,result.referenceRadicado,1091);result.legacyLiveAfterSha256=hashValue(liveLegacyAfter);comprobar('LEGACY_ROWS_UNCHANGED',result.legacyLiveBeforeSha256===result.legacyLiveAfterSha256);
 result.phase='completed';result.status=result.checks.some(c=>c.status==='failed')?'failed_assertions':result.unexpectedDifferences.length?'passed_core_checks_with_comparison_differences':'passed_positive_and_comparison';
 if(result.status==='failed_assertions')process.exitCode=1;
}
if(require.main===module)ejecutarAltaComparable().catch(error=>{result.status='failed';result.failure=/^SCRUM485_POSITIVE_[A-Z_]+$/.test(error.message)?error.message:'SCRUM485_POSITIVE_EJECUCION_FALLIDA';result.failureType=/^[A-Za-z]+$/.test(error.name)?error.name:'Unknown';process.exitCode=1;})
 .finally(async()=>{await detenerApisPropias();result.capturedAtUtc=new Date().toISOString();fs.mkdirSync(owned,{recursive:true});const report=path.join(owned,'auditoria-fecha-completa-sanitizado.json');fs.writeFileSync(report,JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify({status:result.status,failure:result.failure,phase:result.phase,created:result.created,failedChecks:result.checks.filter(c=>c.status==='failed'),unexpectedDifferences:result.unexpectedDifferences,report:path.relative(root,report)}));});
