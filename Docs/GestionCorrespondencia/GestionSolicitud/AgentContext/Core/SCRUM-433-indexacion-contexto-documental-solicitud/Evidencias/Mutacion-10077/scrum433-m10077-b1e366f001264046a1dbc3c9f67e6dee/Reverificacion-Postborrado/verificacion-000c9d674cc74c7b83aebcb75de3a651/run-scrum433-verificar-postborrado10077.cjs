'use strict';
// Repite exclusivamente la comprobación de una eliminación ya aplicada; no reemplaza ni borra documentos.
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto');
const {leerSql}=require('./run-scrum495-contextos-real.cjs');
const ROOT=path.resolve(__dirname,'../..'),DOCS=path.join(ROOT,'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud');
const sha=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
const ensure=(v,c)=>{if(!v)throw Error(c)};
const json=p=>JSON.parse(fs.readFileSync(p,'utf8'));
function inside(root,target){const rel=path.relative(root,target);return rel&&!rel.startsWith('..')&&!path.isAbsolute(rel);}
function main(){
 if(!process.argv.includes('--live')){console.log(JSON.stringify({status:'dry_run_no_connections_or_writes',document:10077,cabinet:'CORRESPO',context:44,replacement:false,deletion:false,manualSqlWrites:false,realBackgroundReconciler:true}));return;}
 ensure(process.argv.includes('--authorized-existing-document'),'EXPLICIT_EXISTING_DOCUMENT_FLAG_REQUIRED');
 const current=json(path.join(ROOT,'.tmp/cierre433/mutacion10077-current.json')),evidence=path.resolve(ROOT,current.evidence);
 ensure(inside(path.join(DOCS,'Evidencias/Mutacion-10077'),evidence)&&inside(path.join(ROOT,'.tmp/m433'),current.owned),'EXECUTED_RUN_PATH_OUTSIDE_SCOPE');
 const previous=json(path.join(evidence,'resultado.json'));
 ensure(previous.documentId===10077&&previous.cabinet==='CORRESPO'&&previous.baselineContext===44&&previous.deletionApplied===true&&previous.replacementIndexInvalidationProven===true&&previous.http.some(h=>h.label==='borrado'&&h.output.status===200&&h.output.body.success===true),'APPLIED_AUTHORIZED_DELETION_REQUIRED');
 const attempt='verificacion-'+crypto.randomUUID().replaceAll('-',''),out=path.join(evidence,'Reverificacion-Postborrado',attempt);fs.mkdirSync(out,{recursive:true});
 const save=(name,value)=>fs.writeFileSync(path.join(out,name),JSON.stringify(value,null,2)+'\n');
 const configPath=path.join(current.owned,'configuration.private.json'),framePath=path.join(current.owned,'frame-after-delete.private.json'),config=json(configPath),frame=json(framePath);
 ensure(frame.Scope===previous.baselineScope&&frame.ActorId===136&&frame.DocumentId===10077&&frame.Cabinet==='CORRESPO'&&frame.VerifyRemovedDocument===true&&frame.PreparationEnabled===false,'POSTDELETE_FRAME_CHANGED');
 const queries=json(path.join(evidence,'tablas-final.json')).queries.map(q=>q.query);
 ensure(queries.every(q=>/^SELECT\s/i.test(q)),'SELECT_ONLY_REQUIRED');
 const before=leerSql(config.ConnectionStrings.MySqlConnection_DA,queries);ensure(before[0].length===0&&Number(before[2][0].id)===44,'SOURCE_DELETION_NOT_COMMITTED');
 save('tablas-antes.json',{readOnly:true,queries:queries.map((query,i)=>({query,rows:before[i]}))});
 const sources=['Tools/e2e-agent/run-scrum433-verificar-postborrado10077.cjs','tests/TramiteDiasVencimiento.Tests/SolicitudIndexacionWorkerE2ETests.cs','tests/TramiteDiasVencimiento.Tests/ComposicionIndexacionReal.cs','Tools/e2e-agent/fixtures/scrum-433-invalidacion-10077.inputs.json'].map(source=>{const file=path.basename(source)+(source.endsWith('.cs')?'.txt':'');fs.copyFileSync(path.join(ROOT,source),path.join(out,file));return {source,file,sha256:sha(path.join(ROOT,source))};});
 save('entrada-indexador.json',{scope:frame.Scope,actorId:136,documentId:10077,cabinet:'CORRESPO',contextId:44,request:frame.Request,verifyRemovedDocument:true,preparationEnabled:false,normalLoginTokenReused:true,tokenPersistedInEvidence:false});
 const args=['test',path.join(ROOT,'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'),'--no-build','--no-restore','--filter','FullyQualifiedName~SolicitudIndexacionWorkerE2ETests','--logger','trx;LogFileName=postborrado.trx','--results-directory',out];
 save('commands.json',{executable:process.execPath,arguments:process.argv.slice(1).map(a=>path.isAbsolute(a)?path.relative(ROOT,a):a),verification:{executable:'dotnet',arguments:['test','tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj',...args.slice(2)].map(a=>path.isAbsolute(a)?path.relative(ROOT,a):a)},originalRunId:current.runId,attempt,sources,compiledTestAssemblySha256:sha(path.join(ROOT,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0/TramiteDiasVencimiento.Tests.dll'))});
 fs.writeFileSync(path.join(ROOT,'.tmp/cierre433/postborrado10077-current.json'),JSON.stringify({runId:current.runId,attempt,evidence:path.relative(ROOT,out)},null,2)+'\n');
 const startedAtUtc=new Date().toISOString(),run=cp.spawnSync('dotnet',args,{cwd:ROOT,windowsHide:true,encoding:'utf8',timeout:240000,maxBuffer:4*1024*1024,env:{...process.env,SCRUM433_WORKER_E2E:'1',SCRUM433_WORKER_FRAME:framePath,SCRUM433_WORKER_CONFIG:configPath,SCRUM433_WORKER_SALIDA:out}});
 fs.writeFileSync(path.join(current.owned,attempt+'.private.log'),String(run.stdout||'')+String(run.stderr||''));
 const after=leerSql(config.ConnectionStrings.MySqlConnection_DA,queries);save('tablas-despues.json',{readOnly:true,queries:queries.map((query,i)=>({query,rows:after[i]}))});
 const result=fs.existsSync(path.join(out,'resultado.json'))?json(path.join(out,'resultado.json')):null;
 const passed=run.status===0&&result?.status==='passed'&&result.output.Id===44&&result.removedDocumentVerified===true&&result.realBackgroundReconcilerInvoked===true;
 save('resumen.json',{status:passed?'passed':'failed',originalMutationRunId:current.runId,attempt,startedAtUtc,finishedAtUtc:new Date().toISOString(),exitCode:run.status,replacementExecuted:false,deletionExecuted:false,manualSqlWrites:false,existingRealWorkerInvoked:true,initialVerificationFailurePreserved:true,productionCodeChanged:false,contextStatus:result?.output?.ContextStatus,contextVersion:result?.output?.ContextVersion,reservationsProcessed:result?.reservationsProcessed});
 save('manifest.json',{artifacts:fs.readdirSync(out).filter(n=>n!=='manifest.json'&&fs.statSync(path.join(out,n)).isFile()).map(file=>({file,sha256:sha(path.join(out,file))}))});
 console.log(JSON.stringify({status:passed?'passed':'failed',context:44,state:result?.output?.ContextStatus,revision:result?.output?.ContextVersion,sourceMutationsRepeated:false,evidence:path.relative(ROOT,out)}));if(!passed)process.exitCode=1;
}
try{main()}catch(error){console.error(JSON.stringify({code:/^[A-Z0-9_]+$/.test(error.message)?error.message:'POSTDELETE_VERIFICATION_FAILED'}));process.exitCode=1}
