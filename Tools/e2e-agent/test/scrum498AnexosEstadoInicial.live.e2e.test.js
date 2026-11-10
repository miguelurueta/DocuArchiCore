'use strict';
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process'),test=require('node:test');
const {root,directory,prepareEnvironment,cleanupEnvironment,assertOwned,readBatch}=require('../src/scrum498AnexosFixtures.cjs');
const {startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('../src/config');
const {login}=require('../src/auth');
const {createHttpClient}=require('../src/httpClient');
const {decodeClaims,first}=require('../src/workflowLiveFixtures');
const {runFlow}=require('../src/flowRunner');
const {resolveFixture}=require('../src/fixtureManager');
const hash=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
const docs=path.join(root,'Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/Evidencias');
const reportPath=path.join(docs,'13-E2E-Reales-Revision-ERR.json');
const route='/api/gestor-documental/almacenamiento';

test('SCRUM-498: cinco recorridos Production con login, upload, MySQL y disco propios',{
  skip:process.env.RUN_SCRUM498_LIVE_E2E==='1'?false:'Requiere RUN_SCRUM498_LIVE_E2E=1 y recursos propios',timeout:600000
},async()=>{
  const evidence={issueKey:'SCRUM-498',phase:7,status:'running',startedAtUtc:new Date().toISOString(),environment:'Production',transport:'http-kestrel',persistence:'mysql-real-isolated',scenarios:[],http:[]};
  const save=()=>{fs.mkdirSync(docs,{recursive:true});fs.writeFileSync(reportPath,JSON.stringify(evidence,null,2)+'\n');};
  if(fs.existsSync(reportPath)){fs.mkdirSync(path.join(docs,'Historial'),{recursive:true});fs.renameSync(reportPath,path.join(docs,'Historial','fase6-e2e-'+Date.now()+'.json'));}
  let e;save();
  try{
    evidence.step='prepare';save();e=prepareEnvironment();assertOwned(e);
    evidence.fixture={run:e.id,schemas:e.schemas,cabinet:e.cabinet,sourceRowsCopied:0,schemaDifferences:e.schemaDifferences,
      equivalent:'Gabinete sintético clonado de CORRESPO, con inventario y tipo Fallo sintético; permite comprobar la elegibilidad del padre sin usar catálogos ni expedientes TUTELAS del incidente.'};
    const [existing]=readBatch(e.connections.DA,['SELECT COUNT(*) AS Total FROM ra_anexos_respuesta']);
    assert.equal(Number(existing[0].Total),0,'Reconciliar los anexos de un intento anterior antes de repetir cualquier POST');
    const delivery=cp.spawnSync(process.execPath,[path.join(root,'Tools/jira-open/local-delivery.cjs'),'verify',root,'SCRUM-498','development'],{encoding:'utf8',windowsHide:true});
    const receipt=JSON.parse(delivery.stdout);assert.equal(receipt.state,'verified','Checkpoint development requerido antes de arrancar API');
    evidence.localDelivery=receipt;
    const overrides={DbEngine:'mysql',Jwt__Key:e.jwtKey,Jwt__Issuer:'scrum498-isolated',Jwt__Audience:'scrum498-isolated',
      DataProtection__KeysPath:path.join(directory,'keys'),RuntimePaths__Root:directory,RuntimePaths__Logs:path.join(directory,'logs'),StoragePaths__Logs:path.join(directory,'logs'),
      StoragePaths__Temp:path.join(directory,'uploads-'+e.id),FeatureFlags__StorageEngineV2:'true',DocumentProcessing__StorageIntegration__Enabled:'false',
      'Logging__LogLevel__MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental':'Information',
      'Logging__LogLevel__MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental':'Information'};
    for(const name of ['appsettings.json','appsettings.Development.json'])for(const match of fs.readFileSync(path.resolve(root,'../DocuArchi.Api',name),'utf8').matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))overrides['ConnectionStrings__'+match[1]]=/_WF/i.test(match[1])?e.connections.WF:e.connections.DA;
    overrides.ConnectionStrings__MySqlConnection_DA=e.connections.DA;overrides.ConnectionStrings__MySqlConnection_WF=e.connections.WF;
    evidence.step='api_start';save();fs.mkdirSync(owned,{recursive:true});const server=await startApi('scrum498','Production',overrides);
    for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){process.env[prefix+'_USER']=e.actor.login;process.env[prefix+'_PASSWORD']=e.actor.password;}
    const config=configForAuthProfile(loadConfig(path.join(__dirname,'../config.scrum402.local.json')),'instrumentosManager');
    config.baseUrl=server.baseUrl;config.probe={...config.probe,timeoutMs:30000,disableKeepAlive:true};
    config.auth.body={...config.auth.body,IdEmpresa:9001,IdModulo:9001,User:e.actor.login,Password:e.actor.password};config.auth.transportRetryAttempts=1;
    const httpClient=createHttpClient(config);const auth=await login(config,httpClient);assert.equal(Number(first(decodeClaims(auth.token),['usuarioid'])),e.actor.id);
    evidence.http.push({operation:'real_login',httpStatus:auth.statusCode,actorId:e.actor.id});
    const fixture=resolveFixture(config,'smallPdf');assert.equal(fixture.ok,true);
    evidence.syntheticPdf={size:fixture.sizeBytes,sha256:fixture.sha256};
    const snapshot=()=>{const result=readBatch(e.connections.DA,[
      'SELECT ID_RESPUESTA_RADICADO,ESTADO_RESPUESTA,ESTADO_APROBACION FROM ra_respuesta_radicado ORDER BY ID_RESPUESTA_RADICADO',
      'SELECT * FROM ra_anexos_respuesta ORDER BY id_anexo_respuesta',
      'SELECT ID,DISC,PAG,DBT,IDEX FROM `'+e.cabinet+'` ORDER BY ID',
      'SELECT * FROM registro_producion_documental',
      'SELECT DISCO,NUMERO_IMAGENES,ULTICARP FROM disco_detalle']);return {parents:result[0],relations:result[1],cabinet:result[2],inventory:result[3],disk:result[4]};};
    function files(folder){if(!fs.existsSync(folder))return [];return fs.readdirSync(folder,{withFileTypes:true}).flatMap(item=>item.isDirectory()?files(path.join(folder,item.name)):[{relative:path.relative(e.files,path.join(folder,item.name)).replaceAll('\\','/'),sha256:hash(fs.readFileSync(path.join(folder,item.name)))}]);}
    for(const [index,state,approval,expectedCode] of [[1,0,null,null],[2,0,0,null],[3,1,1,null],[4,0,-1,'STORAGE_ANEXO_RESPUESTA_INACTIVE'],[5,null,null,'STORAGE_ANEXO_RESPUESTA_NOT_FOUND']]){
      const id='E2E-0'+index; evidence.step=id;save();const before=snapshot(),physicalBefore=files(e.files);
      const uploadConfig={...config,environment:'isolated-synthetic-mysql',flow:{...config.flow,allowMutations:true,allowDestructiveMethods:true,stopOnFailure:true,requestDelayMs:0},contractValidation:{enabled:true,requireErrors:true,requireMeta:false}};
      const upload=await runFlow({config:uploadConfig,httpClient,token:auth.token,openApi:{},options:{allowMutations:true,allowDestructive:true},plan:{steps:[
        {name:'init',method:'POST',path:route+'/upload-temporal/init',mutating:true,body:{NombreOriginal:'scrum498-'+index+'.pdf',TamanoBytes:fixture.sizeBytes,Extension:'.pdf',HashSha256Esperado:fixture.sha256,NumeroChunks:1},save:{rutaTemporalId:['data.RutaTemporalId','data.rutaTemporalId'],archivoTemporalId:['data.ArchivoTemporalId','data.archivoTemporalId']}},
        {name:'chunk',method:'PUT',path:route+'/upload-temporal/{{rutaTemporalId}}/{{archivoTemporalId}}/chunk/0',mutating:true,destructive:true,fixture:'smallPdf',contentType:'application/octet-stream'},
        {name:'status',method:'GET',path:route+'/upload-temporal/{{rutaTemporalId}}/{{archivoTemporalId}}/status'},
        {name:'complete',method:'POST',path:route+'/upload-temporal/{{rutaTemporalId}}/{{archivoTemporalId}}/complete',mutating:true}
      ]}});
      evidence.http.push(...upload.executedSteps.map(s=>({scenario:id,operation:s.name,httpStatus:s.statusCode,classification:s.classification})));
      assert.equal(upload.status,'passed');assert.equal(upload.executedSteps.length,4);assert.ok(upload.executedSteps.every(s=>s.statusCode===200));
      const requestId='scrum498-'+e.id+'-'+index;
      const payload={NombreGabinete:e.cabinet,RutaTemporalId:upload.context.rutaTemporalId,NombreDocumento:'Fallo sintetico SCRUM498 '+index,RequestId:requestId,
        Documentos:[{IdDocumento:'scrum498-'+index,ArchivoTemporalId:upload.context.archivoTemporalId,NombreOriginal:'scrum498-'+index+'.pdf',Extension:'.pdf',NumeroPaginas:1}],
        Inventario:{IdUsuarioGestion:e.actor.id,IdEmpresa:9001,Radicado:'999498000000'+index,FechaElaboracion:'2026-11-10'},Trd:{IdTipoDocumento:9001,NombreTipoDocumento:'Fallo sintetico SCRUM498'},
        AnexoRespuesta:{IdRespuestaRadicado:20000+index,NombreArchivo:'scrum498-'+index+'.pdf',TipoAdjunto:'respuesta',Observacion:'Fixture aislado SCRUM498'}};
      const response=await httpClient.request({method:'POST',url:server.baseUrl+route,headers:{Authorization:'Bearer '+auth.token,'Content-Type':'application/json'},data:payload});
      const after=snapshot(),physicalAfter=files(e.files);const record={id,state,approval,status:'checking',httpStatus:response.statusCode,body:response.data,before,after,physicalBefore,physicalAfter};
      evidence.scenarios.push(record);save();
      assert.equal(response.data?.meta?.RequestId,requestId);assert.deepEqual(after.parents,before.parents);
      if(expectedCode){assert.equal(response.statusCode,500,'H-01: status observado del controlador existente');assert.equal(response.data.success,false);assert.equal(response.data.errors[0].Code,expectedCode);
        const metadata = response.data.meta.Metadata;
        assert.equal(metadata.Stage, 'parent_validation');
        assert.equal(metadata.Operation, 'StoreDocument');
        assert.equal(metadata.TechnicalCode, null);
        assert.ok(metadata.TechnicalDetail);
        assert.equal(metadata.RollbackFailed, false);
        assert.equal(metadata.CompensationFailed, false);
        assert.deepEqual(after.relations,before.relations);assert.deepEqual(after.cabinet,before.cabinet);assert.deepEqual(after.inventory,before.inventory);assert.deepEqual(after.disk,before.disk);assert.deepEqual(physicalAfter,physicalBefore);
      }else{assert.equal(response.statusCode,200);assert.equal(response.data.success,true);assert.equal(response.data.data.AnexoRespuesta.Created,true);
        assert.equal(after.relations.length,before.relations.length+1);assert.equal(after.cabinet.length,before.cabinet.length+1);assert.equal(after.inventory.length,before.inventory.length+1);
        const relation=after.relations.filter(r=>Number(r.ra_respuesta_radicado_ID_RESPUESTA_RADICADO)===20000+index);assert.equal(relation.length,1);
        const newFiles=physicalAfter.filter(f=>!physicalBefore.some(p=>p.relative===f.relative));assert.ok(newFiles.some(f=>f.sha256===fixture.sha256),'Archivo físico debe conservar exactamente el PDF sintético');
        record.persisted={responseId:20000+index,idAlmacen:Number(relation[0].id_imagen_gabinete),uniqueRelation:true,pdfHashVerified:true};
      }
      assert.ok(fs.readFileSync(server.log,'utf8').includes(requestId),'Log correlacionado requerido');record.status='passed';save();
    }
    evidence.sources=['../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Validation/StorageAnexoRespuestaValidator.cs','Tools/e2e-agent/src/scrum498AnexosFixtures.cjs','Tools/e2e-agent/test/scrum498AnexosEstadoInicial.live.e2e.test.js'].map(file=>({file,sha256:hash(fs.readFileSync(path.resolve(root,file)))}));
    evidence.binaries=['DocuArchi.Api','MiApp.Services','MiApp.Repository'].map(name=>({name,sha256:hash(fs.readFileSync(path.resolve(root,'../DocuArchi.Api/bin/Debug/net10.0',name+'.dll')))}));
    evidence.status='passed';evidence.step='complete';
  }catch(error){evidence.status='failed';evidence.failure={type:error.name,code:/^SCRUM\d+_[A-Z_]+$/.test(error.message)?error.message:'SCRUM498_PRECONDITION_OR_ASSERTION_FAILED',line:error.stack?.split('\n').find(s=>s.includes('scrum498AnexosEstadoInicial.live.e2e.test.js'))?.match(/test\.js:\d+:\d+/)?.[0],actual:typeof error.actual==='number'||typeof error.actual==='boolean'?error.actual:undefined,expected:typeof error.expected==='number'||typeof error.expected==='boolean'?error.expected:undefined};save();assert.fail('SCRUM498_E2E_FAILED: revisar evidencia sanitizada; reconciliar antes de repetir POST');}
  finally{await detenerApisPropias();evidence.apiStopped=true;if(evidence.status==='passed')evidence.databaseCleanup=cleanupEnvironment(e);evidence.diskCleanup='pending_explicit_owned_path_check';evidence.completedAtUtc=new Date().toISOString();save();}
});
