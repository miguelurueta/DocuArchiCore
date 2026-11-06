'use strict';
// Prueba negativa con API completa y BD actual. Todas las entradas deben fallar antes de cualquier alta.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config'),{createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api'),hash=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex'),hashValue=v=>crypto.createHash('sha256').update(JSON.stringify(v)).digest('hex');
const result={status:'pending',environment:'Production',scope:'Real login and negative expediente validation against current test database, no valid registration request',checks:[],http:[],created:[]};
const requireState=(ok,code)=>{if(!ok)throw Error('SCRUM485_EXPEDIENTE_'+code);};
async function ejecutar(){
 requireState(process.argv.includes('--live')&&process.argv.includes('--current-test-db'),'HABILITACION_REQUERIDA');
 process.env.SCRUM307_MYSQL_DATA_DLL=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 const conns={},jwt={};for(const name of ['appsettings.json','appsettings.Development.json']){const t=fs.readFileSync(path.join(api,name),'utf8');for(const a of ['DA','WF'])conns[a]=configString(t,'MySqlConnection_'+a)||conns[a];const section=t.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const k of ['Key','Issuer','Audience'])jwt[k]=configString(section[1],k)||jwt[k];}
 const [types,next,closed]=readBatch(conns.DA,["SELECT id_Tipo_Doc_Entrante,Descripcion_Doc,obliga_exp_radicado FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante IN (295,6)","SELECT COALESCE(MAX(ID_EXPEDIENTE),0)+1 NextId FROM expediente_archivo","SELECT ID_EXPEDIENTE Id FROM expediente_archivo WHERE ESTADO_EXPEDIENTE<>1 LIMIT 1"]);
 requireState(types.some(t=>Number(t.id_Tipo_Doc_Entrante)===295&&Number(t.obliga_exp_radicado)===1)&&types.some(t=>Number(t.id_Tipo_Doc_Entrante)===6&&Number(t.obliga_exp_radicado)===0),'POLITICA_CAMBIO');
 const absent=Number(next[0].NextId);requireState(Number.isSafeInteger(absent)&&absent>0&&absent<=2147483647,'ID_AUSENTE_NO_VALIDO');
 const snapshot=()=>readBatch(conns.DA,["SELECT MAX(id_Radicado) MaxId FROM RAD_GESTION","SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado","SELECT id_estado_radicado,estado,id_tarea_workflow,id_usuario_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=287","SELECT COUNT(*) Total FROM ra_cierre_radicacion_auditoria WHERE id_estado_radicado=287"]);
 const before=snapshot();result.beforeSha256=hashValue(before);
 const prior=JSON.parse(fs.readFileSync(path.join(root,'.tmp/scrum485-1793718841301-bdb3b3/entrada-110-privada.json'),'utf8'));
 const review=JSON.parse(fs.readFileSync(path.join(root,'openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/architecture-review.json'),'utf8'));
 result.sources=review.sourceEvidence;for(const s of result.sources)requireState(hash(path.resolve(root,s.path))===s.sha256,'FUENTES_CAMBIARON');
 result.assemblies=['MiApp.Repository','MiApp.Services'].map(name=>{const sha=hash(path.join(api,'bin/Debug/net10.0',name+'.dll'));requireState(sha===hash(path.join(root,'..',name,'bin/Debug/net10.0',name+'.dll'))&&sha===hash(path.join(root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0',name+'.dll')),'BINARIOS_INCONSISTENTES');return {name,sha256:sha};});result.harnessSha256=hash(__filename);
 require('dotenv').config({path:path.join(__dirname,'.env'),quiet:true});for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA'])for(const key of ['USER','PASSWORD'])process.env[prefix+'_'+key]=process.env['E2E_'+key];
 const overrides={ConnectionStrings__MySqlConnection_DA:conns.DA,ConnectionStrings__MySqlConnection_WF:conns.WF,DbEngine:'mysql'};for(const[k,v]of Object.entries(jwt))overrides['Jwt__'+k]=v;
 fs.mkdirSync(owned,{recursive:true});result.phase='start-api';const server=await startApi('expediente-validation','Production',overrides);
 const config=configForAuthProfile(loadConfig(path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');config.baseUrl=server.baseUrl;const client=createHttpClient(config);let auth;try{auth=await login(config,client);}catch{throw Error('SCRUM485_EXPEDIENTE_LOGIN_FALLIDO');}
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));requireState(Number(claims.usuarioid)===141&&claims.defaulalias==='DA','ACTOR_INCORRECTO');
 const cases=[['required',295,0,'','REQUIRED'],['invalid-id',295,-1,'','INVALID'],['text-without-id',295,0,'EXP-SINTETICO','INVALID'],['not-found-required',295,absent,'','NOT_FOUND'],['not-found-optional',6,absent,'','NOT_FOUND']];
 if(closed.length)cases.push(['inactive-optional',6,Number(closed[0].Id),'','NOT_AVAILABLE']);else result.omissions=['No inactive expediente found in the current database; covered by local SQL and unit tests.'];
 for(const[name,type,id,label,motive]of cases){
  result.phase=name;const payload=structuredClone(prior.payload);payload.Tipo_tramite={tipo_doc_entrante:type,Descripcion:types.find(t=>Number(t.id_Tipo_Doc_Entrante)===type).Descripcion_Doc};payload.expedienteRelacionado={idExpediente:id,Expediente:label};
  const response=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',headers:{Authorization:'Bearer '+auth.token,'Content-Type':'application/json'},data:payload});
  const code=response.data?.errors?.[0]?.Code,meta=response.data?.meta;
  result.http.push({operation:name,status:response.statusCode,success:response.data?.success,errorCode:code,requestId:meta?.RequestId,stage:meta?.Metadata?.Stage,technicalCode:meta?.Metadata?.TechnicalCode});
  requireState(response.statusCode===400&&response.data?.success===false&&code==='RADICACION_EXPEDIENTE_'+motive,'RECHAZO_INCORRECTO');
  requireState(!!meta?.RequestId&&!!meta?.Metadata?.TechnicalDetail,'DIAGNOSTICO_AUSENTE');result.checks.push({code:name,status:'passed'});
 }
 const after=snapshot();result.afterSha256=hashValue(after);requireState(result.beforeSha256===result.afterSha256,'HUBO_CAMBIOS_EN_RADICACION');
 result.checks.push({code:'no-new-record-counter-or-fixture-changes',status:'passed'});result.fixture0113={stateBefore:Number(before[2][0]?.estado),stateAfter:Number(after[2][0]?.estado),closureAuditsAfter:Number(after[3][0]?.Total)};
 result.phase='completed';result.status='passed';
}
ejecutar().catch(error=>{result.status='failed';result.failure=/^SCRUM485_EXPEDIENTE_[A-Z_]+$/.test(error.message)?error.message:'SCRUM485_EXPEDIENTE_EJECUCION_FALLIDA';process.exitCode=1;}).finally(async()=>{await detenerApisPropias();fs.mkdirSync(owned,{recursive:true});result.capturedAtUtc=new Date().toISOString();const p=path.join(owned,'expediente-validacion-sanitizado.json');fs.writeFileSync(p,JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify({status:result.status,phase:result.phase,failure:result.failure,checks:result.checks,http:result.http,fixture0113:result.fixture0113,report:path.relative(root,p)}));});
