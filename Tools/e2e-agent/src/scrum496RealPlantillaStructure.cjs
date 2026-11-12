'use strict';
// Segunda prueba supervisada con configuración y filas existentes. Solo login y GET de negocio.
if(process.env.RUN_SCRUM496_REAL_STRUCTURE!=='1')throw Error('SCRUM496_REAL_STRUCTURE_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'02-listaPlantilla-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-02',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'GET',route:'/api/PlantillaRadicado/listaPlantilla'},checks:[],databaseWritesByHarness:0,seededRows:0};
const hash=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
evidence.harness={path:path.relative(root,__filename),sha256:hash(fs.readFileSync(__filename)),compatibilityNote:'TipoRadicado.ComportamientoCampo=null existe en baseline anterior/actual; CampoPlantillaDTO React declara string | null. Solo se admite esa excepción observada.'};
const save=()=>fs.writeFileSync(output,JSON.stringify(evidence,null,2)+'\n');
const check=(name,passed)=>{evidence.checks.push({name,passed:!!passed});save();if(!passed)throw Error(name);};
function git(repo,...args){return cp.execFileSync('git',['-c','safe.directory='+repo,'-C',repo,...args],{encoding:'utf8',windowsHide:true,stdio:['ignore','pipe','pipe']}).trim();}
function assertLocal(connection){check('LOCAL_DATABASE_REQUIRED',/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connection));}
function safeBody(value){
 if(Array.isArray(value))return value.map(safeBody);
 if(value&&typeof value==='object')return Object.fromEntries(Object.entries(value).map(([k,v])=>[k,/^(token|password|connectionstring|authorization|stacktrace)$/i.test(k)?'[omitido]':safeBody(v)]));
 if(typeof value==='string'&&(/\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE)\s+/i.test(value)||/[A-Za-z]:\\|password\s*=|pwd\s*=/i.test(value)))return '[detalle sensible omitido]';
 return value;
}
(async()=>{try{
 evidence.phase='configuration';save();
 const config=JSON.parse(fs.readFileSync(path.join(agent,'config.local.json'),'utf8'));
 const authBody=Object.fromEntries(Object.entries(config.auth?.body||{}).map(([key,value])=>[key,typeof value==='string'?value.replace(/\$\{([A-Z0-9_]+)\}/gi,(_,name)=>process.env[name]||''):value]));
 check('REAL_CREDENTIALS_CONFIGURED',!!authBody.User&&!!authBody.Password);
 check('EXPECTED_AUTH_COMPANY_AND_MODULE',Number(authBody.IdEmpresa)===2&&Number(authBody.IdModulo)===12);
 evidence.auth={companyId:Number(authBody.IdEmpresa),moduleId:Number(authBody.IdModulo),kind:'real_login_with_existing_local_credentials'};
 const connections={},jwt={};
 for(const file of ['appsettings.json','appsettings.Development.json']){
  const source=fs.readFileSync(path.join(api,file),'utf8');
  for(const m of source.matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))connections[m[1]]=configString(source,m[1])||connections[m[1]];
  const section=source.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const key of ['Key','Issuer','Audience'])jwt[key]=configString(section[1],key)||jwt[key];
 }
 check('EXISTING_DA_CONNECTION_CONFIGURED',!!connections.MySqlConnection_DA);assertLocal(connections.MySqlConnection_DA);
 check('REAL_JWT_CONFIGURATION_AVAILABLE',!!jwt.Key&&!!jwt.Issuer&&!!jwt.Audience);
 const snapshots=JSON.parse(fs.readFileSync(path.join(root,'openspec/changes/scrum-496-prompt-be-06-correcci-n-de-plantilla-pre/implementation-snapshots.json'),'utf8'));
 evidence.runtime={environment:'Production',host:'owned_local_process_not_IIS',repositories:[],binaryHashes:{}};
 for(const name of ['DocuArchi.Api','MiApp.Models','MiApp.Repository','MiApp.Services']){
  const repo=path.resolve(root,'..',name),expected=snapshots.repositories.find(x=>x.repo===name).sha,actual=git(repo,'rev-parse','HEAD');
  check('TESTED_IMPLEMENTATION_'+name,actual===expected);evidence.runtime.repositories.push({name,commit:actual});
  const assembly=path.join(api,'bin/Debug/net10.0',name+'.dll'),built=path.join(repo,'bin/Debug/net10.0',name+'.dll');
  check('RUNTIME_ASSEMBLY_MATCH_'+name,hash(fs.readFileSync(assembly))===hash(fs.readFileSync(built)));evidence.runtime.binaryHashes[name]=hash(fs.readFileSync(assembly));
 }
 const overrides={DbEngine:'mysql',Logging__EventLog__LogLevel__Default:'None',EmailDispatch__EnableDispatchService:'false',EmailDispatch__Broker__UseAzureServiceBus:'false',
  DocumentProcessing__StorageIntegration__Enabled:'false',DataProtection__KeysPath:path.join(owned,'keys'),StoragePaths__Temp:path.join(owned,'temp'),
  'Logging__LogLevel__DocuArchi.Api.Infrastructure.Filters.FiltroDiagnosticoSeleccionPlantilla':'Information'};
 for(const [key,value] of Object.entries(connections))overrides['ConnectionStrings__'+key]=value;
 for(const [key,value] of Object.entries(jwt))overrides['Jwt__'+key]=value;
 fs.mkdirSync(owned,{recursive:true});evidence.phase='start_current_implementation';save();
 const server=await startApi('scrum496-real-02','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
 const client=createHttpClient({probe:{timeoutMs:30000,disableKeepAlive:true}});
 evidence.phase='real_login';save();
 const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:config.auth.loginUrl,method:config.auth.method,tokenPath:config.auth.tokenPath,transportRetryAttempts:1,body:authBody}},client);
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));
 check('LOGIN_RESOLVED_REAL_ALIAS',typeof claims.defaulalias==='string'&&!!connections['MySqlConnection_'+claims.defaulalias]);
 evidence.auth.loginHttpStatus=auth.statusCode;evidence.auth.databaseAlias=claims.defaulalias;
 const connection=connections['MySqlConnection_'+claims.defaulalias];assertLocal(connection);
 const norm=x=>String(x??'').trim().toUpperCase();
 const sqlTemplates='SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla';
 const sqlFields='SELECT id_detalle_plantilla_radicado,Campo_Plantilla,Tipo_Campo,Comportamiento_Campo,Alias_Campo,Estado_Campo,Campo_Obligatorio,Orden_Campo,TagSesion FROM detalle_plantilla_radicado WHERE System_Plantilla_Radicado_id_Plantilla=67 ORDER BY Orden_Campo,id_detalle_plantilla_radicado';
 const sqlScripts='SELECT Id_Script,NOMBRE_CAMPO,TIPO_SCRIPT FROM ra_script_actividades WHERE system_plantilla_radicado_id_Plantilla=67 AND Estado_Script=1 ORDER BY Id_Script';
 const sqlRelations='SELECT r.Script_actividades_Id_Script,r.Campo_Fuente_Plan_Valid,r.Campo_Destino_Plan_Radic FROM rel_campos_val_radic r INNER JOIN ra_script_actividades s ON s.Id_Script=r.Script_actividades_Id_Script WHERE s.system_plantilla_radicado_id_Plantilla=67 AND s.Estado_Script=1 ORDER BY r.Script_actividades_Id_Script,r.Campo_Destino_Plan_Radic';
 const read=()=>readBatch(connection,['SELECT DATABASE() AS BaseDeDatos,VERSION() AS VersionMotor',sqlTemplates,sqlFields,sqlScripts,'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado','SELECT COUNT(*) AS Documentos FROM RAD_GESTION','SELECT COUNT(*) AS Estados FROM ra_rad_estados_modulo_radicacion',sqlRelations]);
 evidence.phase='read_real_configuration';save();const before=read();
 evidence.database={environment:before[0][0],queries:[sqlTemplates,sqlFields,sqlScripts],templates:before[1],fields:before[2],scripts:before[3],before:{sequence:before[4],documents:Number(before[5][0].Documentos),states:Number(before[6][0].Estados)}};
 const active=before[1].filter(t=>Number(t.Estado_Plantilla)===1&&norm(t.Tipo_Plantilla)==='RADICACION ENTRANTE');
 check('REAL_DEFAULT_STILL_UNIQUE_67',active.length===1&&Number(active[0].id_Plantilla)===67&&Number(active[0].util_default_radicado)===1&&norm(active[0].Nombre_Plantilla_Radicado)==='RAD_GESTION');
 check('EXISTING_DATABASE_NOT_SYNTHETIC',!/^scrum496_/i.test(before[0][0].BaseDeDatos));
 const requestId='scrum496-real-02-'+crypto.randomBytes(8).toString('hex');evidence.phase='request_listaPlantilla';save();
 const response=await client.request({method:'GET',url:server.baseUrl+evidence.request.route,headers:{Authorization:'Bearer '+auth.token,Accept:'application/json','X-Correlation-ID':requestId}});
 const controls=response.data?.data;
 const keys=['name_campo','aleas_campo','tipo_campo','ComportamientoCampo','campo_tip','tbl_control','dbms_control','TagSesion','obligatorio_campo','disable_campo','max_leng_campo','apiMethod','serviceName','validacionDinamicaDestino','validacionDinamicaOrigen','idScriptOrigen','id_escript','name_plantilla_validacion'];
 const projection=Array.isArray(controls)?controls.map(c=>Object.fromEntries(keys.filter(k=>k in c).map(k=>[k,c[k]]))):null;
 evidence.http={status:response.statusCode,durationMs:response.durationMs,requestId:response.data?.meta?.RequestId||response.headers['x-correlation-id'],responseSha256:hash(JSON.stringify(response.data)),bodyProjection:response.data?{success:response.data.success,message:safeBody(response.data.message),data:projection,meta:safeBody(response.data.meta),errors:safeBody(response.data.errors)}:null,projectionNote:'Solo metadata de controles: se omiten valores documentales, código de scripts y textos de opciones de catálogos.'};save();
 const after=read();evidence.database.after={sequence:after[4],documents:Number(after[5][0].Documentos),states:Number(after[6][0].Estados)};
 check('CONFIGURATION_UNCHANGED',hash(JSON.stringify(before.slice(1,4)))===hash(JSON.stringify(after.slice(1,4))));
 check('VALIDATION_RELATIONS_UNCHANGED',hash(JSON.stringify(before[7]))===hash(JSON.stringify(after[7])));
 check('SEQUENCE_UNCHANGED',hash(JSON.stringify(before[4]))===hash(JSON.stringify(after[4])));
 check('DOCUMENT_AND_STATE_COUNTS_UNCHANGED',evidence.database.before.documents===evidence.database.after.documents&&evidence.database.before.states===evidence.database.after.states);
 check('LISTA_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true);
 check('CONTROLS_NOT_EMPTY',Array.isArray(controls)&&controls.length>0);
 check('EXISTING_CONTROL_CONTRACT',controls.every(c=>typeof c.name_campo==='string'&&c.name_campo.length>0&&typeof c.tipo_campo==='string'&&(typeof c.ComportamientoCampo==='string'||norm(c.name_campo)==='TIPORADICADO'&&c.ComportamientoCampo===null)&&typeof c.disable_campo==='number'&&typeof c.obligatorio_campo==='number'));
 const byName=name=>controls.filter(c=>norm(c.name_campo)===norm(name));
 check('FIXED_CONTROLS_PRESENT',['Descripcion_Documento','TipoRadicado','RE_flujo_trabajo','ASUNTO','REMITENTE_COR','Destinatario_Cor','FECHALIMITERESPUESTA','ANEXOS_COR'].every(n=>byName(n).length>0));
 check('DOCUMENT_CONTROLS_FROM_RAD_GESTION',['ASUNTO','REMITENTE_COR','Destinatario_Cor','FECHALIMITERESPUESTA','ANEXOS_COR'].every(n=>byName(n).every(c=>norm(c.tbl_control)==='RAD_GESTION')));
 const foreign=new Set(before[1].filter(t=>Number(t.id_Plantilla)!==67).map(t=>norm(t.Nombre_Plantilla_Radicado)));
 check('NO_OTHER_TEMPLATE_CONTROLS',controls.every(c=>!foreign.has(norm(c.tbl_control))));
 check('JWT_ALIAS_IN_CONTROLS',controls.every(c=>norm(c.dbms_control)===norm(claims.defaulalias)));
 const expected=before[2].filter(c=>Number(c.Estado_Campo)===1&&!['CITARADICADO','FECHALIMITERESPUESTA'].includes(norm(c.Campo_Plantilla)));
 evidence.fields={returnedCount:controls.length,configuredCount:before[2].length,activeConfiguredCount:before[2].filter(c=>Number(c.Estado_Campo)===1).length,controls:projection};
 evidence.fields.comparisons=expected.map(c=>({field:c.Campo_Plantilla,dbType:c.Tipo_Campo,dbAlias:c.Alias_Campo,dbSection:c.TagSesion,returned:byName(c.Campo_Plantilla).map(x=>({field:x.name_campo,type:x.tipo_campo,alias:x.aleas_campo,section:x.TagSesion,table:x.tbl_control})),passed:byName(c.Campo_Plantilla).some(x=>norm(x.tbl_control)==='RAD_GESTION'&&norm(x.tipo_campo)===norm(c.Tipo_Campo)&&String(x.aleas_campo??'')===String(c.Alias_Campo??'')&&String(x.TagSesion??'')===String(c.TagSesion??''))}));
 check('ACTIVE_DB_FIELDS_MATCH_NAME_TYPE_ALIAS_SECTION',evidence.fields.comparisons.every(c=>c.passed));
 const scriptIds=new Set(before[3].map(s=>Number(s.Id_Script)));
 check('SCRIPT_IDS_BELONG_TO_TEMPLATE_67',controls.filter(c=>Number(c.id_escript)>0).every(c=>scriptIds.has(Number(c.id_escript))));
 evidence.fields.validationDestinations=projection.filter(c=>c.validacionDinamicaDestino===true);
 if(evidence.fields.validationDestinations.length>0)check('DESTINATION_METADATA_REFERS_TO_REAL_SCRIPT',evidence.fields.validationDestinations.every(c=>scriptIds.has(Number(c.idScriptOrigen))&&Number(c.disable_campo)===1));
 else evidence.fields.destinationMetadataCheck={status:'not_exercised',reason:'La respuesta no contiene destinos marcados; no se presenta una aserción vacía como validación de asignar-campos.'};
 evidence.database.relations=before[7];evidence.database.queries.push(sqlRelations);
 evidence.fields.relationComparisons=before[7].filter(r=>byName(r.Campo_Destino_Plan_Radic).length>0).map(r=>{
  const script=before[3].find(s=>Number(s.Id_Script)===Number(r.Script_actividades_Id_Script));
  return {scriptId:Number(r.Script_actividades_Id_Script),sourceControl:script?.NOMBRE_CAMPO,validationSource:r.Campo_Fuente_Plan_Valid,destination:r.Campo_Destino_Plan_Radic,
   passed:!!script&&byName(r.Campo_Destino_Plan_Radic).every(c=>c.validacionDinamicaDestino===true&&norm(c.validacionDinamicaOrigen)===norm(script.NOMBRE_CAMPO)&&Number(c.idScriptOrigen)===Number(script.Id_Script)&&Number(c.disable_campo)===1)};
 });
 check('REAL_DESTINATION_RELATIONS_EXERCISED',evidence.fields.relationComparisons.length>0);
 check('REAL_DESTINATIONS_MATCH_SOURCE_SCRIPT_AND_METADATA',evidence.fields.relationComparisons.every(r=>r.passed));
 check('DISTINCT_SOURCE_AND_DESTINATION_REGRESSION',evidence.fields.relationComparisons.some(r=>norm(r.sourceControl)!==norm(r.destination)&&r.passed));
 evidence.observations=['El servicio agrega controles fijos; no debe igualarse el total de controles al número de filas de detalle.','Este caso verifica pertenencia y contrato de metadata; no ejecuta asignar-campos ni interacción React.'];
 evidence.status='passed';evidence.phase='complete';
 }catch(error){evidence.status='execution_failed';evidence.failureCode=/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_STRUCTURE_EXECUTION_FAILED';evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const md=['# REAL-02 — Estructura con datos existentes','','Resultado: **'+evidence.status+'**','','Empresa '+evidence.auth?.companyId+', módulo '+evidence.auth?.moduleId+', alias '+evidence.auth?.databaseAlias+'. Base '+evidence.database?.environment?.BaseDeDatos+'.','','GET '+evidence.request.route+' → HTTP **'+(evidence.http?.status??'no ejecutado')+'**.','','Controles devueltos: **'+(evidence.fields?.returnedCount??'no evaluado')+'**; campos configurados: '+(evidence.fields?.configuredCount??'no evaluado')+'.','','| Campo | Etiqueta | Tipo | Comportamiento | Tabla | Sección | Bloqueado |','|---|---|---|---|---|---|---|',...(evidence.http?.bodyProjection?.data||[]).map(c=>'| '+[c.name_campo,c.aleas_campo,c.tipo_campo,c.ComportamientoCampo,c.tbl_control,c.TagSesion,c.disable_campo].join(' | ')+' |'),'','## Comparación con campos activos de la base','','| Campo BD | Tipo | Nombre/tipo/etiqueta/sección coinciden |','|---|---|---|',...(evidence.fields?.comparisons||[]).map(c=>'| '+[c.field,c.dbType,c.passed?'Sí':'No'].join(' | ')+' |'),'','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo de ejecución: '+(evidence.failureCode||'No')+'.','','El JSON conserva una proyección de metadata y el hash de la respuesta completa, sin valores documentales ni textos de opciones de catálogos.','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),httpStatus:evidence.http?.status,returnedControls:evidence.fields?.returnedCount,checks:evidence.checks.length,failureCode:evidence.failureCode}));
 }
})();

