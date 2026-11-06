'use strict';
// Toma únicamente el fixture propio ya creado. No registra ni termina radicados.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config'),{createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api'),hash=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
const result={status:'pending',operation:'take-owned-support',environment:'Production',http:[],created:[],closureExecuted:false};
const requireState=(ok,code)=>{if(!ok)throw Error('SCRUM485_ACTIVATE_'+code);};
async function ejecutar(){
 requireState(process.argv.includes('--live')&&process.argv.includes('--current-test-db'),'HABILITACION_REQUERIDA');
 const proofPath=path.join(root,'Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias/nuevo-soporte-pendiente-revision-2026-11-03.json');
 const proof=JSON.parse(fs.readFileSync(proofPath,'utf8')),own=proof.retainedOwnRecord;
 requireState(proof.status==='passed'&&own.radicado==='2600456700113'&&own.stateId===287&&own.radicadoId===1006,'FIXTURE_PROPIO_NO_CONFIRMADO');
 result.fixtureEvidence={path:path.relative(root,proofPath),sha256:hash(proofPath)};result.radicado=own.radicado;result.stateId=own.stateId;result.harnessSha256=hash(__filename);
 process.env.SCRUM307_MYSQL_DATA_DLL=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 const conns={},jwt={};for(const name of ['appsettings.json','appsettings.Development.json']){const t=fs.readFileSync(path.join(api,name),'utf8');for(const a of ['DA','WF'])conns[a]=configString(t,'MySqlConnection_'+a)||conns[a];const section=t.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const k of ['Key','Issuer','Audience'])jwt[k]=configString(section[1],k)||jwt[k];}
 const readState=()=>readBatch(conns.DA,["SELECT id_estado_radicado,consecutivo_radicado,estado,id_tarea_workflow,id_usuario_radicado,system_plantilla_radicado_id_Plantilla FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=287 AND consecutivo_radicado='2600456700113'","SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67","SELECT COUNT(*) Total FROM ra_cierre_radicacion_auditoria WHERE id_estado_radicado=287","SELECT COUNT(*) Total FROM ra_respuesta_radicado WHERE RADICADO='2600456700113'","SELECT Flag_Flow FROM RAD_GESTION WHERE id_Radicado=1006 AND Consecutivo_Rad='2600456700113'"]);
 const before=readState();requireState(before[0].length===1&&Number(before[0][0].id_usuario_radicado)===27&&Number(before[0][0].system_plantilla_radicado_id_Plantilla)===67&&[0,1].includes(Number(before[0][0].estado)),'ESTADO_INCOMPATIBLE');result.previousState=Number(before[0][0].estado);
 if(result.previousState===1){
  requireState(before[1].length===0,'OTRO_ACTIVO_NO_SE_MODIFICA');
  require('dotenv').config({path:path.join(__dirname,'.env'),quiet:true});
  for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA'])for(const key of ['USER','PASSWORD'])process.env[prefix+'_'+key]=process.env['E2E_'+key];
  const overrides={ConnectionStrings__MySqlConnection_DA:conns.DA,ConnectionStrings__MySqlConnection_WF:conns.WF,DbEngine:'mysql'};for(const[k,v]of Object.entries(jwt))overrides['Jwt__'+k]=v;
  fs.mkdirSync(owned,{recursive:true});const server=await startApi('activate-owned-support','Production',overrides);
  const config=configForAuthProfile(loadConfig(path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');config.baseUrl=server.baseUrl;const client=createHttpClient(config);let auth;try{auth=await login(config,client);}catch{throw Error('SCRUM485_ACTIVATE_LOGIN_FALLIDO');}
  const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));requireState(Number(claims.usuarioid)===141&&claims.defaulalias==='DA','ACTOR_INCORRECTO');
  const response=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/pendientes/287/tomar',headers:{Authorization:'Bearer '+auth.token,'Content-Type':'application/json'},data:{}});
  result.http.push({operation:'take-owned-support',status:response.statusCode,success:response.data?.success,codes:(response.data?.errors||[]).map(e=>e.Code||e.code),requestId:response.data?.meta?.RequestId});
  requireState(response.statusCode===200&&response.data?.success===true,'TOMA_NO_EXITOSA');
 }
 const after=readState();requireState(after[0].length===1&&Number(after[0][0].estado)===0&&after[1].length===1&&Number(after[1][0].id_estado_radicado)===287&&Number(after[0][0].id_tarea_workflow||0)===0&&Number(after[2][0].Total)===0&&Number(after[3][0].Total)===0&&Number(after[4][0].Flag_Flow)===7,'VERIFICACION_FINAL_FALLIDA');
 result.currentState=0;result.legacyAssignedQueryMatch=true;result.legacySource='D:/imagenesda/GestorDocumental/radicador/Class_ra_rad_estados_modulo_radicacion.vb:1906';result.row=after[0][0];result.closureAudits=0;result.responseRequests=0;result.status='passed';
}
ejecutar().catch(error=>{result.status='failed';result.failure=/^SCRUM485_ACTIVATE_[A-Z_]+$/.test(error.message)?error.message:'SCRUM485_ACTIVATE_EJECUCION_FALLIDA';process.exitCode=1;}).finally(async()=>{await detenerApisPropias();fs.mkdirSync(owned,{recursive:true});result.capturedAtUtc=new Date().toISOString();const p=path.join(owned,'soporte-asignado-sanitizado.json');fs.writeFileSync(p,JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify({...result,report:path.relative(root,p)}));});
