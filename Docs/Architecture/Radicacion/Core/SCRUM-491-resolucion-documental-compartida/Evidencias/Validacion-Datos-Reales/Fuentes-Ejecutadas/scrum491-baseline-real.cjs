'use strict';
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const root=path.resolve(__dirname,'..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
const shared=require(path.join(agent,'run-scrum485-real.cjs'));
const {loadConfig}=require(path.join(agent,'src/config'));
const {createHttpClient}=require(path.join(agent,'src/httpClient'));
const {login}=require(path.join(agent,'src/auth'));
const delivery=require(path.join(root,'Tools/jira-open/local-delivery.cjs'));
const reportDir=path.join(root,'.tmp/scrum491-e2e-real-baseline');fs.mkdirSync(reportDir,{recursive:true});
const evidence={issueKey:'SCRUM-491',purpose:'baseline_api_existente_antes_de_adopcion',e2eAcceptanceOfNewResolver:false,startedAtUtc:new Date().toISOString(),phase:'preflight',checks:[],http:[],documentWritesExecuted:0};
const save=()=>fs.writeFileSync(path.join(reportDir,'resultado.json'),JSON.stringify(evidence,null,2));
const hash=x=>crypto.createHash('sha256').update(Buffer.isBuffer(x)?x:typeof x==='string'?x:JSON.stringify(x)).digest('hex');
const check=(name,condition)=>{evidence.checks.push({name,passed:Boolean(condition)});if(!condition)throw Error('SCRUM491_BASELINE_CHECK_FAILED_'+name);};
const ci=(o,name)=>{const key=Object.keys(o||{}).find(k=>k.toLowerCase()===name.toLowerCase());return key===undefined?undefined:o[key];};
async function main(){
 require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){
  process.env[prefix+'_USER']??=process.env.E2E_USER;process.env[prefix+'_PASSWORD']??=process.env.E2E_PASSWORD;
 }
 check('real_login_configured',Boolean(process.env.E2E_USER&&process.env.E2E_PASSWORD));
 const compatible=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 if(!process.env.SCRUM307_MYSQL_DATA_DLL&&fs.existsSync(compatible))process.env.SCRUM307_MYSQL_DATA_DLL=compatible;
 const connections={},jwt={};
 for(const name of ['appsettings.json','appsettings.Development.json']){
  const text=fs.readFileSync(path.join(api,name),'utf8');
  for(const alias of ['DA','WF'])connections[alias]=shared.configString(text,'MySqlConnection_'+alias)||connections[alias];
  const section=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
  if(section)for(const key of ['Key','Issuer','Audience'])jwt[key]=shared.configString(section[1],key)||jwt[key];
 }
 check('existing_local_database',Boolean(connections.DA&&/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connections.DA)));
 const [environment,templates]=shared.readBatch(connections.DA,[
  'SELECT DATABASE() AS BaseDeDatos,VERSION() AS VersionMotor',
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla FROM system_plantilla_radicado WHERE id_Plantilla=67'
 ]);
 check('not_a_generated_fixture_database',!/^scrum[0-9_]/i.test(String(environment[0].BaseDeDatos)));
 check('persisted_template_exists',templates.length===1);
 const table=templates[0].Nombre_Plantilla_Radicado;
 check('backend_table_identifier_valid',/^[A-Za-z_][A-Za-z0-9_]{0,99}$/.test(table));
 const statements=[
  'SELECT * FROM `'+table+'` WHERE id_Radicado=1050 AND System_Plantilla_Radicado_id_Plantilla=67',
  'SELECT * FROM ra_registro_general_radicacion WHERE id_Radicado_plantilla=1050 AND System_Plantilla_Radicado_id_Plantilla=67',
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado'
 ];
 const before=shared.readBatch(connections.DA,statements);
 check('existing_document_1050_and_reference',before[0].length===1&&before[1].length===1);
 const document=before[0][0],consecutivo=String(ci(document,'Consecutivo_Rad'));
 evidence.database={engine:environment[0].VersionMotor,existingData:true,idPlantilla:67,idDocumento:1050,consecutivo,table,direction:templates[0].Tipo_Plantilla,modality:Number(ci(document,'Tipo_radicado_plantilla')),beforeHash:hash(before)};
 const receipt=delivery.apiCheck(root,'SCRUM-491',path.join(api,'DocuArchi.Api.csproj'));
 check('official_local_delivery_verified',receipt.state==='verified');
 const extra={DbEngine:'mysql',ConnectionStrings__MySqlConnection_DA:connections.DA,ConnectionStrings__MySqlConnection_WF:connections.WF,
  'Logging__LogLevel__MiApp.Services.Service.Radicacion.ResolucionDocumental.ResolucionDocumentoRadicacionService':'Information'};
 for(const [key,value]of Object.entries(jwt))extra['Jwt__'+key]=value;
 fs.mkdirSync(shared.owned,{recursive:true});
 evidence.phase='starting_real_production_api';save();
 const server=await shared.startApi('scrum491-baseline','Production',extra);
 const cfg=loadConfig(path.join(agent,'config.local.json'));cfg.baseUrl=server.baseUrl;cfg.probe={...cfg.probe,timeoutMs:60000,disableKeepAlive:true};
 evidence.host={completeApi:true,environment:'Production',baseUrl:server.baseUrl,logPath:path.relative(root,server.log).replaceAll('\\','/'),apiAssemblySha256:hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll')))};
 evidence.phase='real_login';save();
 const auth=await login(cfg,createHttpClient(cfg));
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));
 check('real_jwt_alias_and_actor',claims.defaulalias==='DA'&&Number(claims.usuarioid)>0);
 evidence.auth={realLogin:true,status:auth.statusCode,authenticatedActor:true,aliasMatchesDatabase:true};
 const client=createHttpClient(cfg);
 async function request(name,radicado,idPlantilla,tipo,withToken=true){
  const route='/api/radicacion/consulta-previa/'+encodeURIComponent(radicado)+'/detalle?'+new URLSearchParams({idPlantilla:String(idPlantilla),tipo});
  const response=await client.request({method:'GET',url:server.baseUrl+route,headers:{Accept:'application/json',...(withToken?{Authorization:'Bearer '+auth.token}:{})}});
  const body=response.data,data=ci(body,'data'),meta=ci(body,'meta'),fields=ci(data,'campos');
  const summary={case:name,method:'GET',route,status:response.statusCode,success:ci(body,'success'),requestId:ci(meta,'RequestId')??null,envelopeKeys:body&&typeof body==='object'?Object.keys(body):[],dataKeys:data&&typeof data==='object'?Object.keys(data):[],idDocumento:ci(data,'IdRadicado')??null,idPlantilla:ci(data,'IdPlantilla')??null,camposCount:Array.isArray(fields)?fields.length:0,errorCodes:(ci(body,'errors')||[]).map(e=>ci(e,'Code')),responseHash:hash(body)};
  evidence.http.push(summary);save();return response;
 }
 evidence.phase='real_http_readonly_requests';save();
 const positive=await request('documento_existente',consecutivo,67,'entrante');
 const invalidId=await request('id_plantilla_invalido',consecutivo,0,'entrante');
 const invalidType=await request('tipo_invalido',consecutivo,67,'interno');
 const unauthenticated=await request('sin_token',consecutivo,67,'entrante',false);
 const missing=await request('consecutivo_inexistente','SCRUM491-NO-EXISTE-'+crypto.randomBytes(8).toString('hex'),67,'entrante');
 const realData=ci(positive.data,'data'),realFields=ci(realData,'Campos'),realMeta=ci(positive.data,'meta');
 check('existing_document_http_200',positive.statusCode===200&&ci(positive.data,'success')===true);
 check('http_document_id_matches_sql',Number(ci(realData,'IdRadicado'))===1050);
 check('http_template_id_matches_sql',Number(ci(realData,'IdPlantilla'))===67);
 check('http_consecutivo_matches_sql',String(ci(realData,'Radicado'))===consecutivo);
 check('visible_fields_from_real_api',Array.isArray(realFields)&&realFields.length>0&&realFields.every(f=>ci(f,'Visible')===true));
 check('pascal_case_field_contract',realFields.every(f=>['NombreCampo','NombreCanonico','Etiqueta','Valor','TipoDato','Orden','Destacado','Visible'].every(k=>Object.hasOwn(f,k))));
 check('response_correlation_present',Boolean(ci(realMeta,'RequestId'))&&ci(realMeta,'RequestId')===ci(realData,'RequestId'));
 const after=shared.readBatch(connections.DA,statements);
 evidence.database.afterHash=hash(after);check('document_reference_and_sequence_unchanged',hash(before)===hash(after));
 check('id_invalid_http_400',invalidId.statusCode===400);check('type_invalid_http_400',invalidType.statusCode===400);check('no_token_http_401',unauthenticated.statusCode===401);check('missing_document_http_404',missing.statusCode===404);
 evidence.positiveDocumentObserved={http:positive.statusCode,success:ci(positive.data,'success')===true,matchesSqlIdentity:Number(ci(ci(positive.data,'data'),'IdRadicado'))===1050};
 evidence.status='baseline_passed';evidence.realApiE2EExecuted=true;evidence.newResolverInvoked=false;evidence.launcherSha256=hash(fs.readFileSync(__filename));evidence.phase='complete';evidence.finishedAtUtc=new Date().toISOString();save();
 console.log(JSON.stringify({status:evidence.status,e2eAcceptanceOfNewResolver:false,realLogin:true,idPlantilla:67,idDocumento:1050,httpCases:evidence.http.map(x=>({case:x.case,status:x.status})),modality:evidence.database.modality,documentUnchanged:true,evidence:'.tmp/scrum491-e2e-real-baseline/resultado.json'}));
}
main().catch(error=>{evidence.status='failed';evidence.error=/^SCRUM491_[A-Z_a-z0-9]+$/.test(error.message)?error.message:'SCRUM491_BASELINE_RUNTIME_FAILED';save();console.error(JSON.stringify({status:'failed',phase:evidence.phase,error:evidence.error,evidence:'.tmp/scrum491-e2e-real-baseline/resultado.json'}));process.exitCode=1;}).finally(shared.detenerApisPropias);
