'use strict';
// Cuarta prueba supervisada: fecha límite con trámite y calendario existentes. Solo login y GET de consulta.
if(process.env.RUN_SCRUM496_REAL_DUE_DATE!=='1')throw Error('SCRUM496_REAL_DUE_DATE_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'04-fecha-limite-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-04',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'GET',route:'/api/tramite/tramites/solicitaFechaLimiteRespuesta'},checks:[],databaseWritesByHarness:0,seededRows:0};
const hash=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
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
 const server=await startApi('scrum496-real-04','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
 const client=createHttpClient({probe:{timeoutMs:30000,disableKeepAlive:true}});
 evidence.phase='real_login';save();
 const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:config.auth.loginUrl,method:config.auth.method,tokenPath:config.auth.tokenPath,transportRetryAttempts:1,body:authBody}},client);
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));
 check('LOGIN_RESOLVED_REAL_ALIAS',typeof claims.defaulalias==='string'&&!!connections['MySqlConnection_'+claims.defaulalias]);
 evidence.auth.loginHttpStatus=auth.statusCode;evidence.auth.databaseAlias=claims.defaulalias;
 const connection=connections['MySqlConnection_'+claims.defaulalias];assertLocal(connection);

 const reference='2600466700157';
 const queries=['SELECT DATABASE() AS BaseDeDatos,VERSION() AS VersionMotor',
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla',
  "SELECT r.id_Radicado,r.Consecutivo_Rad,DATE(r.Fecha_Radicado) AS FechaBase,r.FECHALIMITERESPUESTA AS FechaPersistida,r.tipo_doc_entrante_id_tipo_doc_entrante AS TramiteId,r.System_Plantilla_Radicado_id_Plantilla AS PlantillaId FROM RAD_GESTION r WHERE r.Consecutivo_Rad='2600466700157'",
  'SELECT id_Tipo_Doc_Entrante AS TramiteId,numero_dias_vence AS DiasVencimiento,system_plantilla_radicado_id_plantilla AS PlantillaId FROM tipo_doc_entrante ORDER BY id_Tipo_Doc_Entrante',
  'SELECT FECHA_FERIADO,ESTADO_DIA FROM rea_001_feriados ORDER BY FECHA_FERIADO,ESTADO_DIA',
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
  'SELECT COUNT(*) AS Documentos FROM RAD_GESTION','SELECT COUNT(*) AS Estados FROM ra_rad_estados_modulo_radicacion'];
 const dateOnly=value=>String(value??'').slice(0,10);
 const utc=s=>new Date(s+'T00:00:00.000Z');
 const localToday=()=>{const d=new Date();return [d.getFullYear(),String(d.getMonth()+1).padStart(2,'0'),String(d.getDate()).padStart(2,'0')].join('-');};
 const nextDate=(date,days)=>new Date(utc(date).getTime()+days*86400000).toISOString().slice(0,10);
 evidence.phase='read_real_calendar_and_document';save();
 const before=readBatch(connection,queries);
 const active=before[1].filter(t=>Number(t.Estado_Plantilla)===1&&String(t.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE');
 check('REAL_DEFAULT_STILL_UNIQUE_67',active.length===1&&Number(active[0].id_Plantilla)===67&&Number(active[0].util_default_radicado)===1&&String(active[0].Nombre_Plantilla_Radicado).toUpperCase()==='RAD_GESTION');
 check('EXISTING_DATABASE_NOT_SYNTHETIC',!/^scrum496_/i.test(before[0][0].BaseDeDatos));
 check('REFERENCE_DOCUMENT_EXISTS_ONCE',before[2].length===1&&before[2][0].Consecutivo_Rad===reference&&Number(before[2][0].PlantillaId)===67);
 const document=before[2][0],procedure=before[3].find(p=>Number(p.TramiteId)===Number(document.TramiteId));
 check('REAL_DOCUMENT_PROCEDURE_BELONGS_TO_67',!!procedure&&Number(procedure.PlantillaId)===67);
 const days=Number(procedure.DiasVencimiento);
 check('REAL_DOCUMENT_HAS_POSITIVE_CONFIGURED_DAYS',Number.isSafeInteger(days)&&days>0&&days<=366);
 const holidays=new Set(before[4].filter(h=>Number(h.ESTADO_DIA)===1&&/^\d{4}-\d{2}-\d{2}/.test(String(h.FECHA_FERIADO))).map(h=>dateOnly(h.FECHA_FERIADO)));
 const activeByYear={};for(const day of holidays){const year=day.slice(0,4);activeByYear[year]=(activeByYear[year]||0)+1;}
 const latestYear=Object.keys(activeByYear).sort().at(-1);
 const historicalHoliday=[...holidays].find(day=>day.startsWith(latestYear)&&Number(day.slice(5,7))<=10&&![0,6].includes(utc(day).getUTCDay()));
 const noDays=before[3].find(p=>Number(p.PlantillaId)===67&&(p.DiasVencimiento===null||Number(p.DiasVencimiento)<=0));
 const foreign=before[3].find(p=>Number(p.PlantillaId)>0&&Number(p.PlantillaId)!==67);
 check('REAL_WEEKDAY_HOLIDAY_AVAILABLE',!!historicalHoliday);
 check('REAL_NO_DAYS_PROCEDURE_AVAILABLE',!!noDays);
 check('REAL_FOREIGN_PROCEDURE_AVAILABLE',!!foreign);
 const sourceDate=dateOnly(document.FechaBase),today=localToday();
 let weekend=sourceDate;while(![0,6].includes(utc(weekend).getUTCDay()))weekend=nextDate(weekend,1);
 // Oráculo independiente: enumera fechas, filtra días hábiles y selecciona por posición;
 // la regla existente excluye la primera base hábil (normalizada si era no laboral).
 function calendarOracle(base){
  const grid=Array.from({length:Math.max(366,days*5+64)},(_,i)=>nextDate(base,i));
  const working=grid.filter(day=>![0,6].includes(utc(day).getUTCDay())&&!holidays.has(day));
  check('ORACLE_CALENDAR_RANGE_SUFFICIENT_'+base,working.length>days);
  const normalized=working[0],due=working[days];
  return {baseDate:base,normalizedBase:normalized,businessDays:days,dueDate:due,calendar:grid.filter(day=>day<=due).map(day=>({date:day,weekend:[0,6].includes(utc(day).getUTCDay()),configuredHoliday:holidays.has(day),counted:working.slice(1,days+1).includes(day)}))};
 }
 const cases=[{name:'document_base',id:Number(procedure.TramiteId),base:sourceDate,kind:'date'},
  {name:'omitted_base_today',id:Number(procedure.TramiteId),base:null,oracleBase:today,kind:'date'},
  {name:'weekend_base',id:Number(procedure.TramiteId),base:weekend,kind:'date'},
  {name:'existing_historical_holiday',id:Number(procedure.TramiteId),base:historicalHoliday,kind:'date'},
  {name:'no_configured_days',id:Number(noDays.TramiteId),base:sourceDate,kind:'empty',configuredDays:noDays.DiasVencimiento},
  {name:'procedure_other_template',id:Number(foreign.TramiteId),base:sourceDate,kind:'rejected',otherTemplateId:Number(foreign.PlantillaId)}];
 for(const c of cases)if(c.kind==='date')c.expected=calendarOracle(c.base||c.oracleBase);
 evidence.database={environment:before[0][0],queries,document,procedure,holidays:before[4],before:{sequence:before[5],documents:Number(before[6][0].Documentos),states:Number(before[7][0].Estados)}};
 evidence.calendar={activeHolidaysByYear:activeByYear,activeHolidaysForDocumentYear:activeByYear[sourceDate.slice(0,4)]||0,historicalHolidayTestDate:historicalHoliday,timezone:Intl.DateTimeFormat().resolvedOptions().timeZone,systemLocalDate:today,rule:'Excluye sábados, domingos y festivos activos persistidos. Normaliza la base al primer día hábil y cuenta los días posteriores.'};
 evidence.sourceHashes={};
 for(const [name,file] of [['DocuArchi.Api','Controllers/Radicacion/Tramite/TramiteController.cs'],['MiApp.Services','Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs'],['MiApp.Repository','Repositorio/Radicador/Tramite/TotalDiasVencimientoTramiteRepository.cs'],['MiApp.Repository','Repositorio/Radicador/Tramite/ListaDiasFeriadosTramiteRepository.cs'],['MiApp.DTOs','DTOs/Radicacion/Tramite/FechaLimiteRespuestaDto.cs']])evidence.sourceHashes[name+'/'+file]=hash(fs.readFileSync(path.resolve(root,'..',name,file)));
 evidence.cases=[];
 for(const c of cases){
  const requestId='scrum496-real-04-'+c.name+'-'+crypto.randomBytes(6).toString('hex');
  const route=evidence.request.route+'?idTipoTramite='+c.id+(c.base?'&fechaBase='+c.base:'');
  evidence.phase='request_'+c.name;save();
  const response=await client.request({method:'GET',url:server.baseUrl+route,headers:{Authorization:'Bearer '+auth.token,Accept:'application/json','X-Correlation-ID':requestId}});
  const receivedRequestId=response.data?.meta?.RequestId||response.headers['x-correlation-id'];
  const entry={name:c.name,kind:c.kind,request:{method:'GET',route},expected:c.expected??{configuredDays:c.configuredDays,otherTemplateId:c.otherTemplateId},http:{status:response.statusCode,durationMs:response.durationMs,requestId:receivedRequestId,responseSha256:hash(JSON.stringify(response.data)),body:safeBody(response.data)}};
  evidence.cases.push(entry);save();
  check(c.name+'_REQUEST_CORRELATED',receivedRequestId===requestId);
  if(c.kind==='date'){
   const data=response.data?.data;
   check(c.name+'_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true&&response.data.message==='OK');
   check(c.name+'_EXISTING_DTO_CONTRACT',data&&typeof data.IdTipoTramite==='number'&&typeof data.IdPlantilla==='number'&&typeof data.DiasVencimiento==='number'&&typeof data.FechaLimiteRespuesta==='string'&&/^\d{4}-\d{2}-\d{2}$/.test(data.FechaLimiteRespuesta));
   check(c.name+'_PROCEDURE_TEMPLATE_DAYS_FROM_DATABASE',data.IdTipoTramite===Number(procedure.TramiteId)&&data.IdPlantilla===67&&data.DiasVencimiento===days);
   check(c.name+'_DATE_MATCHES_INDEPENDENT_ORACLE',data.FechaLimiteRespuesta===c.expected.dueDate);
   check(c.name+'_EXACT_NUMBER_OF_BUSINESS_DAYS',c.expected.calendar.filter(day=>day.counted).length===days&&c.expected.calendar.filter(day=>day.counted).every(day=>!day.weekend&&!day.configuredHoliday));
   if(c.name==='document_base')entry.persistedDateComparison={persisted:dateOnly(document.FechaPersistida),calculated:data.FechaLimiteRespuesta,coincides:dateOnly(document.FechaPersistida)===data.FechaLimiteRespuesta};
   if(c.name==='weekend_base')check('WEEKEND_BASE_NORMALIZED_BEFORE_COUNTING',c.expected.normalizedBase>c.base&&c.expected.calendar.some(day=>day.weekend));
   if(c.name==='existing_historical_holiday')check('REAL_CONFIGURED_HOLIDAY_EXCLUDED_AND_BASE_NORMALIZED',holidays.has(c.base)&&c.expected.normalizedBase>c.base&&!c.expected.calendar.find(day=>day.date===c.base).counted);
  }else if(c.kind==='empty'){
   check(c.name+'_HTTP200_EMPTY_EXISTING_SEMANTICS',response.statusCode===200&&response.data?.success===true&&response.data.data===null&&response.data.message==='Sin resultados');
  }else{
   check(c.name+'_HTTP400_REJECTED',response.statusCode===400&&response.data?.success===false&&response.data.data===null);
   check(c.name+'_EXPLICIT_COMPATIBILITY_ERROR',response.data.errors?.some(e=>e.Code==='PLANTILLA_RADICACION_TRAMITE_INCOMPATIBLE'));
  }
 }
 evidence.phase='verify_persistence_after_requests';save();
 const after=readBatch(connection,queries);
 evidence.database.after={sequence:after[5],documents:Number(after[6][0].Documentos),states:Number(after[7][0].Estados)};
 check('LOCAL_DATE_DID_NOT_CHANGE_DURING_DEFAULT_BASE_CASE',localToday()===today);
 check('TEMPLATE_CONFIGURATION_UNCHANGED',JSON.stringify(before[1])===JSON.stringify(after[1]));
 check('REFERENCE_DOCUMENT_AND_PERSISTED_DATE_UNCHANGED',JSON.stringify(before[2])===JSON.stringify(after[2]));
 check('PROCEDURES_AND_HOLIDAY_CONFIGURATION_UNCHANGED',JSON.stringify(before.slice(3,5))===JSON.stringify(after.slice(3,5)));
 check('SEQUENCES_UNCHANGED',JSON.stringify(before[5])===JSON.stringify(after[5]));
 check('DOCUMENT_AND_STATE_COUNTS_UNCHANGED',JSON.stringify(before.slice(6))===JSON.stringify(after.slice(6)));
 const positive=cases.filter(c=>c.kind==='date');
 const yearsUsed=[...new Set(positive.flatMap(c=>c.expected.calendar.map(day=>day.date.slice(0,4))))];
 const yearsWithoutHolidays=yearsUsed.filter(year=>!activeByYear[year]);
 evidence.calendar.yearsWithoutConfiguredHolidays=yearsWithoutHolidays;
 evidence.checksStatus='passed';
 if(yearsWithoutHolidays.length){
  evidence.status='partial_calendar_configuration';evidence.calendarFinding={id:'REAL-04-CALENDARIO-SIN-FESTIVOS-VIGENTES',status:'open',years:yearsWithoutHolidays,description:'La API coincide con el calendario persistido, pero no hay festivos activos configurados para años del cálculo actual. No se certifica el calendario vigente ni se cargan fechas automáticamente.'};
 }else evidence.status='passed';
 evidence.observations=['Datos existentes, login real y API completa Production. Oráculo independiente por enumeración de fechas y reglas documentadas; no usa la fecha devuelta como expectativa.','La prueba histórica acredita exclusión de un festivo persistido; no demuestra cobertura de festivos del año actual.','Sin escritura SQL ni fixtures del arnés; el login conserva sus efectos ordinarios. No certifica despliegue IIS, interfaz React ni corrección normativa del calendario.'];
 evidence.phase='complete';
 }catch(error){evidence.status='execution_failed';evidence.failureCode=/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_DUE_DATE_EXECUTION_FAILED';evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const md=['# REAL-04 — Fecha límite con datos existentes','','Resultado: **'+evidence.status+'**; comprobaciones técnicas: '+(evidence.checksStatus||'incompletas')+'.','','GET '+evidence.request.route+'. Login real, empresa2/módulo12/aliasDA; API completa Production en proceso propio.','','Radicado **2600466700157**, trámite **'+(evidence.database?.procedure?.TramiteId??'no leído')+'**, plantilla67; días configurados: **'+(evidence.database?.procedure?.DiasVencimiento??'no leído')+'**.','','| Caso | Fecha base | Esperada | Devuelta | HTTP |','|---|---|---|---|---|',...(evidence.cases||[]).map(c=>'| '+[c.name,c.expected?.baseDate||'No aplica',c.expected?.dueDate||'Sin fecha',c.http.body?.data?.FechaLimiteRespuesta||'Sin fecha',c.http.status].join(' | ')+' |'),'','## Calendario observado','',JSON.stringify(evidence.calendar?.activeHolidaysByYear||{}),'',evidence.calendarFinding?.description||'No se detectaron años de cálculo sin festivos configurados.','','## Conteo del caso del radicado','','| Fecha | Fin de semana | Festivo configurado | Cuenta |','|---|---|---|---|',...(evidence.cases?.find(c=>c.name==='document_base')?.expected?.calendar||[]).map(day=>'| '+[day.date,day.weekend?'Sí':'No',day.configuredHoliday?'Sí':'No',day.counted?'Sí':'No'].join(' | ')+' |'),'','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo de ejecución: '+(evidence.failureCode||'No')+'.','','Sin escrituras SQL ni datos sembrados por el arnés. Documento, configuración, festivos, consecutivos y conteos contrastados antes/después. No acredita calendario normativo ni interacción en navegador.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,checksStatus:evidence.checksStatus,report:path.relative(root,output),checks:evidence.checks.length,cases:evidence.cases?.map(c=>({name:c.name,status:c.http.status,dueDate:c.http.body?.data?.FechaLimiteRespuesta})),calendarFinding:evidence.calendarFinding?.years,failureCode:evidence.failureCode}));
 }
})();
