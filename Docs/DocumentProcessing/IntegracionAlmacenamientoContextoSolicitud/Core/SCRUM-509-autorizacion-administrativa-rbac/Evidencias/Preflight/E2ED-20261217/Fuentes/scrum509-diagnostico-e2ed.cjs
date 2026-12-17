'use strict';
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto');
const root=path.resolve(__dirname,'..'),docs=path.join(root,'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac');
const {parseJsonc}=require(path.join(root,'Tools/e2e-agent/src/parseLocalJsonc.cjs'));
const cfg=parseJsonc(fs.readFileSync(path.resolve(root,'../DocuArchi.Api/appsettings.Production.json'),'utf8').replace(/^\uFEFF/,''));
const statements=[
 'SELECT COUNT(*) AS documentos,MIN(ID) AS primer_id,MAX(ID) AS ultimo_id FROM CORRESPO',
 "SELECT COUNT(*) AS tabla_operaciones_presente FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_docproc_storage_admin_operation'",
 "SELECT id,scope_key,cabinet,document_id,status,revision FROM ra_docproc_storage_intent ORDER BY id",
 "SELECT COUNT(*) AS intenciones_candidatos FROM ra_docproc_storage_intent WHERE cabinet='CORRESPO' AND document_id IN (10075,10076,10077,10078,10079)",
 'SELECT status,COUNT(*) AS jobs FROM ra_ocr_job GROUP BY status ORDER BY status'
];
let queries;try{queries=JSON.parse(cp.execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(root,'Tools/e2e-agent/src/scrum509MysqlReadOnly.ps1')],{input:JSON.stringify({statements}),encoding:'utf8',windowsHide:true,stdio:['pipe','pipe','pipe'],timeout:90000,env:{...process.env,SCRUM509_MYSQL_ADMIN_CONNECTION:cfg.ConnectionStrings.MySqlConnection_DA}}));}catch{throw Error('E2ED_DIAGNOSIS_READ_FAILED');}
const out=path.join(docs,'Evidencias/Preflight/E2ED-20261217');fs.mkdirSync(path.join(out,'Fuentes'),{recursive:true});
for(const [original,target]of [['scrum509-candidatos-resultado.json','candidatos.json'],['scrum509-inspeccion-fisica.json','archivos-originales.json'],['scrum509-document-marker-check.json','marcadores-y-esquema.json'],['scrum509-ocr-readiness.json','motores-perfiles-y-jobs.json']])fs.copyFileSync(path.join(__dirname,original),path.join(out,target));
const sources=[];for(const file of [
 '../MiApp.DTOs/DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs',
 '../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs',
 '../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingStore.cs'
]){const bytes=fs.readFileSync(path.resolve(root,file)),target='Fuentes/'+path.basename(file)+'.txt';fs.writeFileSync(path.join(out,target),bytes);sources.push({source:file,artifact:target,sha256:crypto.createHash('sha256').update(bytes).digest('hex')});}
fs.copyFileSync(__filename,path.join(out,'Fuentes/scrum509-diagnostico-e2ed.cjs'));
const report={issue:'SCRUM-509',kind:'e2ed_real_data_readiness_not_acceptance',recordedAtUtc:new Date().toISOString(),writes:false,queries,sources,status:'blocked_for_bounded_durable_E2ED',findings:[
 {id:'DDL-453',observed:queries[1].rows[0].tabla_operaciones_presente,required:'Canonical SCRUM-453 admin_operation table; separate explicit installation scope'},
 {id:'BOUNDED-BACKFILL',observed:'Start DTO exposes gabinete/idempotencyKey/batchSize only; registration uses maximum cabinet ID and pages from its own checkpoint',required:'Do not equate page size with a total document limit. The authorized three-document subset cannot be selected by the current API.'},
 {id:'NO-EXISTING-INTENT',observed:queries[3].rows[0].intenciones_candidatos,required:'An existing valid intent/operation on approved business documents is required for retry/resume; the five stored intents are historical scrum451-e2e fixtures.'},
 {id:'LARGE-DOCUMENTS',observed:'10075 and 10076 each have 861 pages and a 869209903-byte original PDF',required:'Exclude both from the small test; never initiate an unbounded cabinet run under this limited authorization.'},
 {id:'SMALL-CANDIDATES',observed:'10077/10078/10079 each have one page; originals and XML exist and have SHA256 snapshots',required:'Existence and lack of a plain-text test marker do not by themselves establish business provenance; 10077 was used as WF-01 in a prior read-only scenario.'}
],acceptanceClaimed:false};
fs.writeFileSync(path.join(out,'diagnostico.json'),JSON.stringify(report,null,2)+'\n');
console.log(JSON.stringify({status:report.status,inventory:queries[0].rows[0],adminTablePresent:queries[1].rows[0].tabla_operaciones_presente,candidateIntents:queries[3].rows[0].intenciones_candidatos,evidence:path.relative(root,out)}));
