'use strict';
// Continúa exclusivamente la alta propia registrada por el arnés de política, sin repetir el POST de alta.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api');
const hash=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
const hashValue=v=>crypto.createHash('sha256').update(JSON.stringify(v)).digest('hex');
const get=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())];
const result={status:'pending',environment:'Production',scope:'Continue only the owned support record from the prior real registration E2E',checks:[],http:[],created:[],configurationOverride:{FeatureFlags__RADICACION_TERMINATION_POLICY:'true',scope:'Only this ephemeral API process, no persisted configuration or business-type changes.'}};
const exigir=(ok,code)=>{if(!ok)throw Error('SCRUM485_LIFECYCLE_'+code);};
const check=(code,ok)=>result.checks.push({code,status:ok?'passed':'failed'});
const summary=(operation,r)=>({operation,status:r.statusCode,success:r.data?.success,codes:(r.data?.errors||[]).map(e=>e.Code||e.code),requestId:r.data?.meta?.RequestId,diagnostic:Object.fromEntries(Object.entries(r.data?.meta?.Metadata||{}).filter(([k,v])=>['Stage','Operation','TechnicalCode'].includes(k)&&typeof v==='string'&&/^[A-Za-z0-9_-]{1,100}$/.test(v)))});

async function ejecutar(){
 exigir(process.argv.includes('--live')&&process.argv.includes('--current-test-db'),'HABILITACION_EXPLICITA_REQUERIDA');
 exigir(process.argv.includes('--exercise-closure')&&process.argv.includes('--confirm-close-owned-fixture'),'CIERRE_REQUIERE_CONFIRMACION_EXPLICITA');
 const reportArg=process.argv.indexOf('--registration-report');exigir(reportArg>=0&&process.argv[reportArg+1],'REFERENCIA_EJECUCION_REQUERIDA');
 const reportPath=path.resolve(root,process.argv[reportArg+1]);
 exigir(reportPath.startsWith(path.join(root,'.tmp')+path.sep),'RUTA_PRIVADA_INVALIDA');
 const previous=JSON.parse(fs.readFileSync(reportPath,'utf8'));
 exigir(previous.harnessSha256===hash(path.join(__dirname,'run-scrum485-support-policy.cjs'))&&previous.created.length===1&&previous.checks.every(c=>c.status==='passed'),'ALTA_PREVIA_NO_VERIFICADA');
 const own=previous.created[0],state=Number(own.stateId),number=String(own.radicado);
 exigir(Number.isSafeInteger(state)&&state>0&&/^\d{13}$/.test(number)&&own.retained===true,'ALTA_PROPIA_INVALIDA');
 result.registrationReport={path:path.relative(root,reportPath),sha256:hash(reportPath),radicado:number,stateId:state,checksPassed:previous.checks.length};
 result.created=[{...own,createdInThisRun:false}];result.harnessSha256=hash(__filename);
 require('dotenv').config({path:path.join(__dirname,'.env'),quiet:true});
 process.env.SCRUM307_MYSQL_DATA_DLL=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA'])for(const key of ['USER','PASSWORD'])process.env[prefix+'_'+key]=process.env['E2E_'+key];
 const conns={},jwt={};for(const name of ['appsettings.json','appsettings.Development.json']){const t=fs.readFileSync(path.join(api,name),'utf8');for(const a of ['DA','WF'])conns[a]=configString(t,'MySqlConnection_'+a)||conns[a];const section=t.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const k of ['Key','Issuer','Audience'])jwt[k]=configString(section[1],k)||jwt[k];}
 const queryOwn=()=>readBatch(conns.DA,[`SELECT estado,id_tarea_workflow,id_usuario_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${state}`,`SELECT Flag_Flow FROM RAD_GESTION WHERE Consecutivo_Rad='${number}'`,`SELECT COUNT(*) Total FROM ra_respuesta_radicado WHERE RADICADO='${number}'`,`SELECT COUNT(*) Total FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO='${number}'`]);
 const reference=()=>readBatch(conns.DA,["SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='2600456700110'","SELECT * FROM ra_respuesta_radicado WHERE RADICADO='2600456700110'","SELECT * FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO='2600456700110'","SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='2600456700110'"]);
 const initial=queryOwn();exigir(initial[0].length===1&&Number(initial[0][0].estado)===0&&Number(initial[0][0].id_tarea_workflow||0)===0&&Number(initial[0][0].id_usuario_radicado)===27,'ESTADO_PROPIO_CAMBIO');
 const referenceBefore=hashValue(reference());
 result.sources=previous.sources;for(const s of result.sources)exigir(hash(path.resolve(root,s.path))===s.sha256,'FUENTES_CAMBIARON');
 result.assemblies=previous.assemblies;for(const a of result.assemblies)exigir(hash(path.join(api,'bin/Debug/net10.0',a.repository+'.dll'))===a.sha256,'BINARIOS_CAMBIARON');
 const overrides={...result.configurationOverride,ConnectionStrings__MySqlConnection_DA:conns.DA,ConnectionStrings__MySqlConnection_WF:conns.WF,DbEngine:'mysql'};delete overrides.scope;for(const[k,v]of Object.entries(jwt))overrides['Jwt__'+k]=v;
 result.phase='start-api-with-local-feature';fs.mkdirSync(owned,{recursive:true});const server=await startApi('support-lifecycle','Production',overrides);
 const cfg=configForAuthProfile(loadConfig(path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');cfg.baseUrl=server.baseUrl;
 const client=createHttpClient(cfg);let auth;try{auth=await login(cfg,client);}catch{throw Error('SCRUM485_LIFECYCLE_LOGIN_FALLIDO');}
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));exigir(Number(claims.usuarioid)===141&&claims.defaulalias==='DA','ACTOR_INCORRECTO');
 const headers={Authorization:'Bearer '+auth.token,'Content-Type':'application/json'};
 result.phase='completion-policy';const policy=await client.request({method:'GET',url:server.baseUrl+'/api/radicacion/estados/'+state+'/politica-terminacion',headers});result.http.push(summary('policy-with-local-feature',policy));
 exigir(policy.statusCode===200&&policy.data?.success===true,'POLITICA_NO_EXITOSA');
 const p=policy.data.data,next=get(p,'NextAction');check('POLICY_CLOSE_WITHOUT_WORKFLOW',get(p,'Mode')==='CloseRadication'&&get(next,'CommandUri')==='/api/radicacion/estados/'+state+'/cierre');
 const [topology]=readBatch(conns.DA,["SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_cierre_radicacion_idempotencia','ra_cierre_radicacion_auditoria')"]);
 result.closeTopology={requiredTables:2,foundTables:topology.length,tables:topology,schemaChangesApplied:false};
 result.phase='close-owned-document';const closeHeaders={...headers,'Idempotency-Key':crypto.randomUUID()},body={PolicyVersion:get(p,'PolicyVersion')||'1.0',Confirmed:true};
 const url=server.baseUrl+get(next,'CommandUri');const close=await client.request({method:'POST',url,headers:closeHeaders,data:body});result.http.push(summary('close-own-document',close));
 const final=queryOwn();result.created[0].finalState=Number(final[0][0].estado);
 if(close.statusCode===200&&close.data?.success===true){
  check('CLOSE_TRANSITIONS_0_TO_2',Number(final[0][0].estado)===2);
  const replay=await client.request({method:'POST',url,headers:closeHeaders,data:body});result.http.push(summary('replay-close',replay));
  check('CLOSE_IDEMPOTENT_REPLAY',replay.statusCode===200&&replay.data?.success===true&&get(replay.data.data,'Replayed')===true);result.closeStatus='passed';
 }else{result.closeStatus='blocked';result.closeBlocker={http:summary('close',close),schemaChanged:false};check('FAILED_CLOSE_PRESERVES_STATE',Number(final[0][0].estado)===0);}
 check('NO_TASK_OR_RESPONSE_AFTER_CLOSE_ATTEMPT',Number(final[0][0].id_tarea_workflow||0)===0&&Number(final[2][0].Total)===0&&Number(final[3][0].Total)===0);
 check('TEMPLATE_REMAINS_PREPARED',Number(final[1][0].Flag_Flow)===7);
 result.referenceBeforeSha256=referenceBefore;result.referenceAfterSha256=hashValue(reference());check('LEGACY_REFERENCE_UNCHANGED',result.referenceBeforeSha256===result.referenceAfterSha256);
 result.phase='completed';result.status=result.checks.some(c=>c.status==='failed')?'failed_checks':result.closeStatus==='blocked'?'passed_policy_close_blocked':'passed';if(result.status==='failed_checks')process.exitCode=1;
}
ejecutar().catch(error=>{result.status='failed_execution';result.failure=/^SCRUM485_[A-Z_]+$/.test(error.message)?error.message:'SCRUM485_LIFECYCLE_EJECUCION_FALLIDA';result.failureType=error.name;fs.mkdirSync(owned,{recursive:true});fs.writeFileSync(path.join(owned,'failure-private.json'),JSON.stringify({message:error.message,stack:error.stack}),{mode:0o600});process.exitCode=1;}).finally(async()=>{await detenerApisPropias();fs.mkdirSync(owned,{recursive:true});result.capturedAtUtc=new Date().toISOString();const p=path.join(owned,'soporte-ciclo-sanitizado.json');fs.writeFileSync(p,JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify({status:result.status,phase:result.phase,failure:result.failure,failureType:result.failureType,created:result.created,closeStatus:result.closeStatus,checks:result.checks,http:result.http,report:path.relative(root,p)}));});
