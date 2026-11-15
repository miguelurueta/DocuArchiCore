'use strict';
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),net=require('node:net');
const root=path.resolve(__dirname,'../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
const shared=require(path.join(agent,'run-scrum485-real.cjs'));
const {loadConfig}=require(path.join(agent,'src/config')),{createHttpClient}=require(path.join(agent,'src/httpClient')),{login}=require(path.join(agent,'src/auth'));
const delivery=require(path.join(root,'Tools/jira-open/local-delivery.cjs'));
const ev=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-492-consultas-consulta-previa/Evidencias');
const privateDir=path.join(root,'.tmp/scrum492-aceptacion-selects');fs.mkdirSync(privateDir,{recursive:true});
const report={issueKey:'SCRUM-492',purpose:'accept_corrected_selection_fields_against_existing_catalog_and_documents',startedAtUtc:new Date().toISOString(),phase:'preflight',environment:'Production',realApi:true,realDatabase:true,browserE2E:false,documentWritesExecuted:0,cases:[],http:[],fields:[]};
const ci=(o,key)=>o?.[Object.keys(o||{}).find(k=>k.toLowerCase()===key.toLowerCase())];
const hash=x=>crypto.createHash('sha256').update(typeof x==='string'||Buffer.isBuffer(x)?x:JSON.stringify(x)).digest('hex');
const save=()=>fs.writeFileSync(path.join(privateDir,'resultado.json'),JSON.stringify(report,null,2));
const ensure=(ok,reason)=>{if(!ok)throw Error(reason)};
const record=(name,passed,observed)=>report.cases.push({name,passed:Boolean(passed),observed});
const literal=value=>'CONVERT(0x'+Buffer.from(String(value),'utf8').toString('hex')+' USING utf8)';
let server;
async function main(){
 ensure(process.argv.includes('--live')&&process.argv.includes('--current-test-db'),'EXPLICIT_REAL_LOCAL_DB_OPT_IN_REQUIRED');
 let index=Number(process.env.GIT_CONFIG_COUNT||0);
 for(const dir of [root,...['DocuArchi.Api','DocuArchiCore.Abstractions','MiApp.DTOs','MiApp.Models','MiApp.Repository','MiApp.Services'].map(n=>path.resolve(root,'..',n))]){
  process.env['GIT_CONFIG_KEY_'+index]='safe.directory';process.env['GIT_CONFIG_VALUE_'+index]=dir.replaceAll('\\','/');index++;
 }process.env.GIT_CONFIG_COUNT=String(index);
 require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
 ensure(process.env.E2E_USER&&process.env.E2E_PASSWORD,'REAL_LOGIN_CONFIGURATION_REQUIRED');
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){process.env[prefix+'_USER']??=process.env.E2E_USER;process.env[prefix+'_PASSWORD']??=process.env.E2E_PASSWORD;}
 const dll=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');if(fs.existsSync(dll))process.env.SCRUM307_MYSQL_DATA_DLL=dll;
 const connections={},jwt={};for(const name of ['appsettings.json','appsettings.Development.json']){
  const text=fs.readFileSync(path.join(api,name),'utf8');for(const alias of ['DA','WF'])connections[alias]=shared.configString(text,'MySqlConnection_'+alias)||connections[alias];
  const section=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const key of ['Key','Issuer','Audience'])jwt[key]=shared.configString(section[1],key)||jwt[key];
 }
 ensure(connections.DA&&/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connections.DA),'LOCAL_DATABASE_REQUIRED');
 const statements=[
  'SELECT VERSION() AS Motor',
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla FROM system_plantilla_radicado WHERE id_Plantilla=67',
  "SELECT Campo_Plantilla,Alias_Campo,Comportamiento_Campo,Estado_Campo FROM detalle_plantilla_radicado WHERE System_Plantilla_Radicado_id_Plantilla=67 AND Campo_Plantilla IN ('GRUPOSOCIAL','MEDIORECEPCION') ORDER BY Campo_Plantilla",
  "SELECT Campo_Plantilla,id_valor_campo,Valor_Campo_Plantilla FROM ra_valores_campos_seleccion_plantilla_radicado WHERE System_Plantilla_Radicado_id_Plantilla=67 AND Campo_Plantilla IN ('GRUPOSOCIAL','MEDIORECEPCION') ORDER BY Campo_Plantilla,id_valor_campo",
  'SELECT id_Radicado,GRUPOSOCIAL,MEDIORECEPCION FROM RAD_GESTION WHERE System_Plantilla_Radicado_id_Plantilla=67 ORDER BY id_Radicado',
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado'
 ];
 report.phase='read_real_catalog_and_values';save();
 const before=shared.readBatch(connections.DA,statements);
 ensure(before[1].length===1&&ci(before[1][0],'Nombre_Plantilla_Radicado').toUpperCase()==='RAD_GESTION','EXPECTED_REAL_TEMPLATE_REQUIRED');
 report.database={engine:ci(before[0][0],'Motor'),idPlantilla:67,table:'RAD_GESTION',total:before[4].length,beforeHash:hash(before)};
 const definitions=[{physical:'GRUPOSOCIAL',canonical:'tipoPoblacion',label:'Tipo de Población'},{physical:'MEDIORECEPCION',canonical:'tipoRecepcion',label:'Tipo de Recepción'}];
 const selections=[];
 const oracleWhere=(field,id)=>{
  ensure(['GRUPOSOCIAL','MEDIORECEPCION'].includes(field.physical)&&Number.isSafeInteger(Number(id))&&Number(id)>0,'ORACLE_SCOPE_REQUIRED');
  const own="System_Plantilla_Radicado_id_Plantilla=67 AND Campo_Plantilla='"+field.physical+"'";
  const chosen="SELECT LTRIM(RTRIM(Valor_Campo_Plantilla)) FROM ra_valores_campos_seleccion_plantilla_radicado WHERE "+own+' AND id_valor_campo='+Number(id);
  const group=own+' AND LTRIM(RTRIM(Valor_Campo_Plantilla))=('+chosen+')';
  const value='LTRIM(RTRIM(CAST('+field.physical+' AS CHAR)))';
  return 'System_Plantilla_Radicado_id_Plantilla=67 AND ('+value+' IN (SELECT CAST(id_valor_campo AS CHAR) FROM ra_valores_campos_seleccion_plantilla_radicado WHERE '+group+') OR '+value+' IN (SELECT LTRIM(RTRIM(Valor_Campo_Plantilla)) FROM ra_valores_campos_seleccion_plantilla_radicado WHERE '+group+'))';
 };

 for(const field of definitions){
  const metadata=before[2].find(row=>ci(row,'Campo_Plantilla')===field.physical);
  const options=before[3].filter(row=>ci(row,'Campo_Plantilla')===field.physical);
  const existing=before[4].map(row=>ci(row,field.physical)).filter(value=>value!=null&&String(value).trim()!=='');
  const counts=new Map();for(const value of existing)counts.set(String(value),(counts.get(String(value))||0)+1);
  const texts=new Set(options.map(row=>String(ci(row,'Valor_Campo_Plantilla')))),ids=new Set(options.map(row=>String(ci(row,'id_valor_campo'))));
  const option=options.find(row=>counts.has(String(ci(row,'Valor_Campo_Plantilla')))||counts.has(String(ci(row,'id_valor_campo'))))??options[0];
  const selected=String(ci(option,'id_valor_campo'));
  ensure(selected!==undefined,'EXISTING_VALUE_REQUIRED_'+field.physical);
  const [oracle]=shared.readBatch(connections.DA,['SELECT COUNT(*) AS Total FROM RAD_GESTION WHERE '+oracleWhere(field,selected)]);
  const summary={...field,configuredVisible:Number(ci(metadata,'Estado_Campo'))===1,behavior:ci(metadata,'Comportamiento_Campo')??null,catalogOptions:options.length,documentsWithValue:existing.length,distinctStoredValues:counts.size,selectedValueHash:hash(selected),expectedFilteredTotal:Number(ci(oracle[0],'Total')),storedValuesMatchingCatalogText:[...counts.keys()].filter(v=>texts.has(v)).length,storedValuesMatchingCatalogId:[...counts.keys()].filter(v=>ids.has(v)).length};
  report.fields.push(summary);selections.push({field,selected,summary});
  record(field.canonical+'.configured_as_selection',summary.configuredVisible&&summary.behavior==='SELECCION',summary.behavior);
  record(field.canonical+'.real_catalog_available',options.length>0,{options:options.length});
 }
 const receipt=delivery.apiCheck(root,'SCRUM-492',path.join(api,'DocuArchi.Api.csproj'));ensure(receipt.state==='verified','LOCAL_DELIVERY_REQUIRED');
 report.repositories=receipt.repos?.map(r=>({repo:r.name,sha:r.sha}))??[];
 const extra={DbEngine:'mysql',ConnectionStrings__MySqlConnection_DA:connections.DA,ConnectionStrings__MySqlConnection_WF:connections.WF};for(const [key,value]of Object.entries(jwt))extra['Jwt__'+key]=value;
 fs.mkdirSync(shared.owned,{recursive:true});report.phase='start_complete_api';save();
 server=await shared.startApi('scrum492-aceptar-selects','Production',extra);
 report.host={baseUrl:server.baseUrl,apiAssemblySha256:hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll')))};
 const cfg=loadConfig(path.join(agent,'config.local.json'));cfg.baseUrl=server.baseUrl;cfg.probe={...cfg.probe,timeoutMs:60000,disableKeepAlive:true};
 report.phase='real_login';save();const auth=await login(cfg,createHttpClient(cfg));
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));ensure(claims.defaulalias==='DA'&&Number(claims.usuarioid)>0,'REAL_AUTH_CONTEXT_REQUIRED');
 report.auth={realLogin:true,status:auth.statusCode,aliasMatchesDatabase:true,authenticatedActor:true};const client=createHttpClient(cfg);
 async function request(name,method,route,data,token=true){
  const response=await client.request({method,url:server.baseUrl+route,data,headers:{Accept:'application/json',...(token?{Authorization:'Bearer '+auth.token}:{})}});
  const payload=response.data,meta=ci(payload,'meta'),content=ci(payload,'data');
  const errorCodes=(ci(payload,'errors')||[]).map(e=>ci(e,'Code')).filter(c=>/^[A-Z0-9_]+$/.test(c));
  const summary={case:name,method,route,status:response.statusCode,success:ci(payload,'success')??null,errorCodes,requestId:ci(meta,'RequestId')??null,total:ci(ci(content,'Pagination'),'Total')??null,responseSha256:hash(payload??null)};
  report.http.push(summary);save();return {response,summary,content};
 }
 const body=filters=>({idPlantilla:67,tipo:'entrante',filtros:filters,page:1,pageSize:5,sortField:'radicado',sortDir:'desc'});
 report.phase='exercise_real_selection_cases';save();
 const structure=await request('estructura','GET','/api/radicacion/consulta-previa/plantillas/67/estructura?tipo=entrante');
 ensure(structure.summary.status===200&&structure.summary.success===true,'REAL_STRUCTURE_REQUIRED');
 const fields=ci(structure.content,'Campos')||[];
 const baseline=await request('query_sin_filtros','POST','/api/radicacion/consulta-previa/query',body([]));
 record('query.sin_filtros_coincide_sql',baseline.summary.status===200&&baseline.summary.total===before[4].length,{http:baseline.summary.status,total:baseline.summary.total,sqlTotal:before[4].length});
 for(const {field,selected,summary}of selections){
  const published=fields.find(f=>ci(f,'NombreCampo')===field.physical);
  summary.published={present:Boolean(published),canonical:ci(published,'NombreCanonico')??null,control:ci(published,'Control')??null,options:(ci(published,'Opciones')||[]).length};
  record(field.canonical+'.canonical_mapping',summary.published.canonical===field.canonical,summary.published.canonical);
  record(field.canonical+'.select_with_options',summary.published.control==='select'&&summary.published.options>0,summary.published);
  const options=ci(published,'Opciones')||[];
  const catalog=before[3].filter(r=>ci(r,'Campo_Plantilla')===field.physical);
  record(field.canonical+'.options_match_own_catalog',options.length===new Set(catalog.map(r=>String(ci(r,'Valor_Campo_Plantilla')).trim().toUpperCase())).size
   &&options.every(o=>catalog.some(r=>String(ci(r,'id_valor_campo'))===ci(o,'Value')&&String(ci(r,'Valor_Campo_Plantilla')).trim()===ci(o,'Label'))),{published:options.length,catalog:catalog.length});
  summary.optionCases=[];
  for(const option of options){
   const id=ci(option,'Value'),label=ci(option,'Label'),where=oracleWhere(field,id);
   const [sqlCount,sqlRows]=shared.readBatch(connections.DA,[
    'SELECT COUNT(*) AS Total FROM RAD_GESTION WHERE '+where,
    'SELECT id_Radicado AS Id,Consecutivo_Rad AS Radicado FROM RAD_GESTION WHERE '+where+' ORDER BY Consecutivo_Rad DESC'
   ]);
   const expected=Number(ci(sqlCount[0],'Total'));
   const result=await request(field.canonical+'_opcion_'+id,'POST','/api/radicacion/consulta-previa/query',body([{nombreCanonico:field.canonical,operador:'equals',valor:id}]));
   const apiRows=ci(result.content,'Rows')||[];
   const identitySet=new Set(sqlRows.map(r=>String(ci(r,'Id'))));
   const rowIdsMatch=apiRows.every(r=>identitySet.has(String(ci(ci(r,'Values'),'idRadicado'))));
   const orderMatches=hash(apiRows.map(r=>String(ci(ci(r,'Values'),'radicado'))))===hash(sqlRows.slice(0,5).map(r=>String(ci(r,'Radicado'))));
   const passed=result.summary.status===200&&result.summary.success===true&&result.summary.total===expected&&apiRows.length===Math.min(5,expected)&&rowIdsMatch&&orderMatches;
   record(field.canonical+'.filter_option_'+id,passed,{http:result.summary.status,apiTotal:result.summary.total,sqlTotal:expected,rowIdsMatch,orderMatches});
   summary.optionCases.push({value:id,http:result.summary.status,total:result.summary.total,sqlTotal:expected,rowIdsMatch,orderMatches});
  }
  const chosen=catalog.find(r=>String(ci(r,'id_valor_campo'))===selected);
  const textResult=await request(field.canonical+'_texto_historico','POST','/api/radicacion/consulta-previa/query',body([{nombreCanonico:field.canonical,operador:'equals',valor:String(ci(chosen,'Valor_Campo_Plantilla'))}]));
  record(field.canonical+'.historic_text_matches_id_group',textResult.summary.status===200&&textResult.summary.total===summary.expectedFilteredTotal,{http:textResult.summary.status,total:textResult.summary.total,sqlTotal:summary.expectedFilteredTotal});
  const empty=await request(field.canonical+'_vacio','POST','/api/radicacion/consulta-previa/query',body([{nombreCanonico:field.canonical,operador:'equals',valor:''}]));
  record(field.canonical+'.empty_selection_restores_total',empty.summary.status===200&&empty.summary.total===before[4].length,{http:empty.summary.status,total:empty.summary.total});
 }
 const combined=await request('filtros_combinados','POST','/api/radicacion/consulta-previa/query',body(selections.map(s=>({nombreCanonico:s.field.canonical,operador:'equals',valor:s.selected}))));
 const [combinedSql]=shared.readBatch(connections.DA,['SELECT COUNT(*) AS Total FROM RAD_GESTION WHERE '+selections.map(s=>'('+oracleWhere(s.field,s.selected)+')').join(' AND ')]);
 record('selecciones.filtros_combinados',combined.summary.status===200&&combined.summary.total===Number(ci(combinedSql[0],'Total')),{http:combined.summary.status,codes:combined.summary.errorCodes,apiTotal:combined.summary.total,sqlTotal:Number(ci(combinedSql[0],'Total'))});
 const invalid=await request('opcion_no_acreditada','POST','/api/radicacion/consulta-previa/query',body([{nombreCanonico:'tipoPoblacion',operador:'equals',valor:'SCRUM492_OPCION_AJENA'}]));
 record('selecciones.opcion_no_acreditada_400',invalid.summary.status===400&&invalid.summary.errorCodes.includes('CONSULTA_PREVIA_QUERY_REQUEST_INVALIDO'),{http:invalid.summary.status,codes:invalid.summary.errorCodes});
 const operator=await request('operador_no_admitido','POST','/api/radicacion/consulta-previa/query',body([{nombreCanonico:'tipoPoblacion',operador:'contains',valor:selections[0].selected}]));
 record('selecciones.operador_no_admitido_400',operator.summary.status===400&&operator.summary.errorCodes.includes('CONSULTA_PREVIA_QUERY_OPERADOR_INVALIDO'),{http:operator.summary.status,codes:operator.summary.errorCodes});
 const unknown=await request('campo_no_permitido','POST','/api/radicacion/consulta-previa/query',body([{nombreCanonico:'campoNoAutorizado492',operador:'equals',valor:'x'}]));
 record('seguridad.campo_desconocido_rechazado',unknown.summary.status===400&&unknown.summary.errorCodes.includes('CONSULTA_PREVIA_QUERY_CAMPO_NO_PERMITIDO'),unknown.summary);
 const noToken=await request('sin_jwt','POST','/api/radicacion/consulta-previa/query',body([]),false);record('seguridad.sin_jwt_401',noToken.summary.status===401,{http:noToken.summary.status});
 const after=shared.readBatch(connections.DA,statements);report.database.afterHash=hash(after);
 record('datos.sin_cambios_en_alcance_comprobado',hash(before)===hash(after),{scope:'Metadata/catálogos, IDs y valores de ambos campos en las 944 filas, conteo y secuencias consultadas; no acredita toda la base ni concurrencia externa.'});
 report.acceptancePassed=report.cases.every(c=>c.passed);report.status=report.acceptancePassed?'passed_real_selection_api_scenarios':'failed_real_selection_api_scenarios';report.browserAcceptancePending=true;if(!report.acceptancePassed)process.exitCode=1;report.phase='complete';report.finishedAtUtc=new Date().toISOString();save();
}
main().catch(error=>{report.status='verification_failed';report.error=/^[A-Z0-9_]+$/.test(error.message)?error.message:'VERIFICATION_RUNTIME_FAILED';save();process.exitCode=1;}).finally(async()=>{
 await shared.detenerApisPropias();
 if(server){report.host.stoppedVerified=await new Promise(resolve=>{const url=new URL(server.baseUrl),s=net.createConnection({host:url.hostname,port:Number(url.port)});s.once('connect',()=>{s.destroy();resolve(false)});s.once('error',()=>resolve(true));s.setTimeout(1500,()=>{s.destroy();resolve(false)})});}
 if(server&&!report.host.stoppedVerified){report.status='failed_host_cleanup';report.acceptancePassed=false;process.exitCode=1;}
 save();const safe=JSON.parse(JSON.stringify(report));if(safe.host)delete safe.host.baseUrl;
 safe.executionCommand='node Tools/e2e-agent/run-scrum492-selects-real.cjs --live --current-test-db';safe.launcherSha256=hash(fs.readFileSync(__filename));
 fs.mkdirSync(ev,{recursive:true});fs.writeFileSync(path.join(ev,'aceptacion-selects-reales.json'),JSON.stringify(safe,null,2));
 console.log(JSON.stringify({status:report.status,acceptancePassed:report.acceptancePassed,requests:report.http.length,checks:report.cases.length,passed:report.cases.filter(c=>c.passed).length,failed:report.cases.filter(c=>!c.passed).length,fields:report.fields,ownHostStopped:report.host?.stoppedVerified,evidence:'Docs/Architecture/Radicacion/Core/SCRUM-492-consultas-consulta-previa/Evidencias/aceptacion-selects-reales.json'}));
});
