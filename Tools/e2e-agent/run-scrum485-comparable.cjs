'use strict';
// Comprobación real de campos de la entrada comparable. Solo casos negativos;
// no elige TipoRadicado para el alta positiva ni suministra valores ficticios.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient');
const {login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api');
const informe={status:'pending',scenario:'Comparable legacy input without PLACA; negative cases for both valid modern TipoRadicado values',referenceRadicado:'2600456700100',runtimeEnvironment:'Production',authentication:'Real login and JWT, complete API and original DI',positiveE2E:false,cases:[]};
const hash=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
function exigir(valor,codigo){if(!valor)throw Error('SCRUM485_COMPARABLE_'+codigo);}
function identificador(valor){exigir(typeof valor==='string'&&/^[A-Za-z_][A-Za-z0-9_]*$/.test(valor),'IDENTIFICADOR_INVALIDO');return '`'+valor+'`';}
function consultarContadores(conexiones,tablaPlantilla,tablaRuta){
 const da=[tablaPlantilla,'ra_registro_general_radicacion','ra_rad_estados_modulo_radicacion','ra_respuesta_radicado','ra_log_respuesta_radicado'];
 const wf=['INICIO_TAREAS_WORKFLOW','ESTADOS_TAREA_WORKFLOW',tablaRuta];
 const leer=(alias,tablas)=>Object.fromEntries(readBatch(conexiones[alias],tablas.map(t=>'SELECT COUNT(*) AS Total FROM '+identificador(t))).map((rows,i)=>[alias+'/'+tablas[i],Number(rows[0].Total)]));
 return {...leer('DA',da),...leer('WF',wf)};
}
async function ejecutarCasosNegativos(){
 exigir(process.argv.includes('--live')&&process.argv.includes('--current-test-db')&&process.argv.includes('--negative-only'),'HABILITACION_EXPLICITA_REQUERIDA');
 require('dotenv').config({path:path.join(__dirname,'.env'),quiet:true});
 exigir(process.env.E2E_USER&&process.env.E2E_PASSWORD,'CREDENCIALES_REALES_REQUERIDAS');
 for(const prefijo of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){
  process.env[prefijo+'_USER']=process.env.E2E_USER;
  process.env[prefijo+'_PASSWORD']=process.env.E2E_PASSWORD;
 }
 process.env.SCRUM307_MYSQL_DATA_DLL=process.env.SCRUM307_MYSQL_DATA_DLL||path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 fs.mkdirSync(owned,{recursive:true});
 const conexiones={},jwt={};
 for(const nombre of ['appsettings.json','appsettings.Development.json']){
  const texto=fs.readFileSync(path.join(api,nombre),'utf8');
  for(const alias of ['DA','WF'])conexiones[alias]=configString(texto,'MySqlConnection_'+alias)||conexiones[alias];
  const seccion=texto.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(seccion)for(const clave of ['Key','Issuer','Audience'])jwt[clave]=configString(seccion[1],clave)||jwt[clave];
 }
 exigir(conexiones.DA&&conexiones.WF&&jwt.Key&&jwt.Issuer&&jwt.Audience,'CONFIGURACION_PRIVADA_REQUERIDA');
 const revision=JSON.parse(fs.readFileSync(path.join(root,'openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/architecture-review.json'),'utf8'));
 informe.sources=revision.sourceEvidence.map(e=>{exigir(hash(path.resolve(root,e.path))===e.sha256,'FUENTES_DISTINTAS_DE_LAS_PROBADAS');return e;});
 informe.provenance=['MiApp.Repository','MiApp.Services'].map(nombre=>{
  const repo=path.resolve(root,'..',nombre),dll=path.join(api,'bin/Debug/net10.0',nombre+'.dll');
  exigir(hash(dll)===hash(path.join(repo,'bin/Debug/net10.0',nombre+'.dll'))&&hash(dll)===hash(path.join(root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0',nombre+'.dll')),'BINARIOS_NO_COINCIDEN');
  return {repository:nombre,baseCommit:cp.execFileSync('git',['-C',repo,'rev-parse','HEAD'],{encoding:'utf8',windowsHide:true}).trim(),workingTree:'uncommitted expansion identified by source hashes',assemblySha256:hash(dll)};
 });
 informe.apiAssemblySha256=hash(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll'));
 informe.harnessSha256=hash(__filename);
 const referencia=JSON.parse(fs.readFileSync(path.join(root,'.tmp/comparacion-radicado-0100/solicitud-equivalente.json'),'utf8'));
 exigir(referencia.sourceRadicado===informe.referenceRadicado,'REFERENCIA_INVALIDA');
 exigir(!referencia.request.Campos.some(c=>c.NombreCampo.toUpperCase()==='PLACA'),'REFERENCIA_CONTIENE_PLACA');
 const [plantillas,tipos]=readBatch(conexiones.DA,[
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado FROM system_plantilla_radicado WHERE util_default_radicado=1 ORDER BY id_Plantilla DESC LIMIT 1',
  'SELECT IdTipoRadicado,TipoRadicado FROM ra_rad_tipo_radicacion WHERE IdTipoRadicado IN (1,2) ORDER BY IdTipoRadicado'
 ]);
 const [rutas]=readBatch(conexiones.WF,['SELECT id_Ruta,Nombre_Ruta FROM rutas_workflow WHERE Estado_Ruta=1 ORDER BY id_Ruta']);
 exigir(plantillas.length===1&&tipos.length===2&&rutas.length===1,'CONTEXTO_COMPARABLE_NO_UNICO');
 const plantilla=plantillas[0],ruta=rutas[0];
 const overrides={ConnectionStrings__MySqlConnection_DA:conexiones.DA,ConnectionStrings__MySqlConnection_WF:conexiones.WF,DbEngine:'mysql'};
 for(const [k,v]of Object.entries(jwt))overrides['Jwt__'+k]=v;
 informe.phase='load-auth-configuration';
 const configuracion=configForAuthProfile(loadConfig(process.env.SCRUM485_SOURCE_CONFIG||path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');
 informe.phase='start-production-api';
 const servidor=await startApi('comparable-negativos','Production',overrides);
 configuracion.baseUrl=servidor.baseUrl;configuracion.probe={...configuracion.probe,disableKeepAlive:true,timeoutMs:120000};
 informe.phase='real-login';
 let auth;try{auth=await login(configuracion,createHttpClient(configuracion));}catch{throw Error('SCRUM485_COMPARABLE_LOGIN_FALLIDO');}
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));
 exigir(Number(claims.usuarioid)===referencia.actorGestion&&claims.defaulalias==='DA'&&claims.defaulaliaswf==='WF','ACTOR_O_ALIAS_INCORRECTO');
 const cliente=createHttpClient(configuracion);
 for(const tipo of tipos){
  informe.phase='negative-case-'+Number(tipo.IdTipoRadicado);
  const payload=structuredClone(referencia.request);payload.IdPlantilla=Number(plantilla.id_Plantilla);
  payload.TipoRadicado={IdTipoRadicado:Number(tipo.IdTipoRadicado),TipoRadicacion:tipo.TipoRadicado};
  const antes=consultarContadores(conexiones,plantilla.Nombre_Plantilla_Radicado,'DAT_ADIC_TAR'+ruta.Nombre_Ruta);
  const respuesta=await cliente.request({method:'POST',url:servidor.baseUrl+'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',headers:{Authorization:'Bearer '+auth.token,'Content-Type':'application/json'},data:payload});
  const despues=consultarContadores(conexiones,plantilla.Nombre_Plantilla_Radicado,'DAT_ADIC_TAR'+ruta.Nombre_Ruta);
  const campos=(respuesta.data?.errors||[]).map(e=>e.Field).filter(v=>typeof v==='string'&&/^[A-Za-z_][A-Za-z0-9_]{0,80}$/.test(v));
  const codigos=(respuesta.data?.errors||[]).map(e=>e.Code).filter(v=>typeof v==='string'&&/^[A-Z][A-Z0-9_]{0,100}$/.test(v));
  const cambios=Object.keys(antes).filter(k=>antes[k]!==despues[k]);
  informe.cases.push({idTipoRadicado:Number(tipo.IdTipoRadicado),tipoRadicado:tipo.TipoRadicado,httpStatus:respuesta.statusCode,success:respuesta.data?.success,validationFields:campos,errorCodes:codigos,businessTableCountsBefore:antes,businessTableCountsAfter:despues,changedTables:cambios});
  exigir(respuesta.ok&&respuesta.statusCode===400&&respuesta.data?.success===false,'RECHAZO_HTTP_NO_OBSERVADO');
  exigir(campos.includes('PLACA'),'NO_SE_OBSERVO_VALIDACION_PLACA');
  exigir(cambios.length===0,'CAMBIOS_DE_TABLAS_O_ACTIVIDAD_CONCURRENTE');
 }
 informe.status='passed_negative_cases_only';
 informe.phase='completed';
 informe.conclusion='Both valid modern TipoRadicado cases reject the absent required dynamic field PLACA; this does not establish a dependency on internal/external. No row-count changes observed in the eight business tables. Positive E2E remains pending real input.';
}
if(require.main===module){
 ejecutarCasosNegativos().catch(error=>{informe.status='failed';informe.failure=/^SCRUM485_COMPARABLE_[A-Z_]+$/.test(error.message)?error.message:'SCRUM485_COMPARABLE_EJECUCION_FALLIDA';informe.failureType=/^[A-Za-z]+$/.test(error.name)?error.name:'Unknown';informe.missingEnvironmentKey=error.message.match(/Missing required environment variable: ([A-Z0-9_]+)/i)?.[1];process.exitCode=1;})
 .finally(async()=>{await detenerApisPropias();informe.capturedAtUtc=new Date().toISOString();fs.mkdirSync(owned,{recursive:true});const archivo=path.join(owned,'comparable-negativos-sanitizado.json');fs.writeFileSync(archivo,JSON.stringify(informe,null,2)+'\n');console.log(JSON.stringify({status:informe.status,failure:informe.failure,cases:informe.cases.map(c=>({idTipoRadicado:c.idTipoRadicado,httpStatus:c.httpStatus,validationFields:c.validationFields,changedTables:c.changedTables})),report:path.relative(root,archivo)}));});
}
