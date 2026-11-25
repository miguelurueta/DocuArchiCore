'use strict';
const fs=require('node:fs');
const path=require('node:path');
const crypto=require('node:crypto');
const {spawnSync}=require('node:child_process');
const {resolveEnvPlaceholders,validateConfig}=require('./config');
const root=path.resolve(__dirname,'../../..');
const doc=path.join(root,'Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion');
const evidence=path.join(doc,'Evidencias');
const scratch=path.join(root,'.tmp/scrum500-real-ra-16281');
function ensure(condition,code){if(!condition)throw Object.assign(new Error(code),{safeCode:code});}
function jsonc(file){
 const input=fs.readFileSync(file,'utf8').replace(/^\uFEFF/,'');let output='',quoted=false,escaped=false,line=false,block=false;
 for(let i=0;i<input.length;i++){
  const c=input[i],n=input[i+1];
  if(line){if(c==='\n'){line=false;output+='\n';}continue;}
  if(block){if(c==='*'&&n==='/'){block=false;i++;}else if(c==='\n')output+='\n';continue;}
  if(quoted){output+=c;if(escaped)escaped=false;else if(c==='\\')escaped=true;else if(c==='"')quoted=false;continue;}
  if(c==='"'){quoted=true;output+=c;continue;}
  if(c==='/'&&n==='/'){line=true;i++;continue;}
  if(c==='/'&&n==='*'){block=true;i++;continue;}
  if(c===','){let j=i+1;while(/\s/.test(input[j]||'')&&j<input.length)j++;if(input[j]==='}'||input[j]===']')continue;}
  output+=c;
 }
 return JSON.parse(output);
}
function hash(file){return crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');}
function checkout(){return jsonc(path.join(root,'.tmp/scrum500-api-checkout.json'));}
function privateSettings(){
 const base=jsonc(path.join(root,'appsettings.json'));
 const local=jsonc(path.join(root,'appsettings.Development.json'));
 return {connections:{...base.ConnectionStrings,...local.ConnectionStrings},jwt:{...base.Jwt,...local.Jwt}};
}
function authConfig(){
 const config=jsonc(path.join(root,'Tools/e2e-agent/config.local.json'));
 config.auth=resolveEnvPlaceholders(config.auth);config.authProfiles={};
 config.baseUrl='http://localhost:5001';config.probe={...config.probe,timeoutMs:45000,disableKeepAlive:true};
 validateConfig(config);return config;
}
function authWorkflow63Config(){
 const config=authConfig();
 const password=process.env.E2E_SCRUM500_WF63_PASSWORD;
 ensure(typeof password==='string'&&password.length>0,'WORKFLOW_63_LOCAL_CREDENTIAL_REQUIRED');
 config.auth.body={...config.auth.body,User:'melbaa',Password:password};
 return config;
}
function dbDestination(connection){
 const values=Object.fromEntries(connection.split(';').map(s=>{const i=s.indexOf('=');return [s.slice(0,i).trim().toLowerCase(),s.slice(i+1).trim().toLowerCase()];}));
 return JSON.stringify([values.server||values.host||values['data source'],values.database||values['initial catalog'],values.port||'3306']);
}
function readSql(queries,alias='DA'){
 ensure(['DA','WF','WFR'].includes(alias.toUpperCase()),'SQL_ALIAS_OUT_OF_SCOPE');
 ensure(queries.every(q=>/^SELECT\s/i.test(q)&&!q.includes(';')&&!/\b(INSERT|UPDATE|DELETE|ALTER|DROP|TRUNCATE|CALL|OUTFILE|DUMPFILE)\b/i.test(q)),'READ_ONLY_SQL_REQUIRED');
 const settings=privateSettings();
 const key=Object.keys(settings.connections).find(k=>k.toUpperCase()==='MYSQLCONNECTION_'+alias.toUpperCase());
 ensure(key&&settings.connections[key],'SQL_CONNECTION_MISSING');
 const child=spawnSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(root,'Tools/e2e-agent/src/scrum426ReadCatalog.ps1')],{
  input:JSON.stringify(queries),encoding:'utf8',windowsHide:true,timeout:120000,maxBuffer:8*1024*1024,
  env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:settings.connections[key],SCRUM307_MYSQL_DATA_DLL:path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll')}
 });
 if(child.status!==0){
  const match=String(child.stderr||'').match(/SCRUM426_READ_ONLY_BATCH_FAILED query=(\d+) type=([A-Za-z0-9]+) phase=(guard|capture|query|hex|json) inner=([A-Za-z0-9]+)/);
  const error=Object.assign(new Error('REAL_SQL_READ_FAILED'),{safeCode:'REAL_SQL_READ_FAILED'});
  error.readDiagnostics={exitCode:child.status,timedOut:child.error?.code==='ETIMEDOUT',...(match?{queryIndex:Number(match[1]),exceptionType:match[2],phase:match[3],innerExceptionType:match[4]}:{})};
  throw error;
 }
 return JSON.parse(child.stdout.replace(/^\uFEFF/,''));
}
const caseQueries=[
 "SELECT ID,ENLASE,ID_INVENTARIO_DOCUMENTAL,ID_AREA,ID_SERIE,ID_SUB_SERIE,ID_TIPODOCUMENTO,TIPODOCUMENTO,ID_EXPEDIENTE,ESTADO_FIRMA_DIGITAL FROM Contabil WHERE ID=16281",
 "SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL,ID_DOCUMENTO_DOCUARCHI_ALMACEN,NOMBRE_GABINETE,ID_AREA_DEPARTAMENTO,NOMBRE_AREA_DEPARTAMENTO,ID_SERIE_DOCUMENTO,ID_SUBSERIE_DOCUMENTO,ID_TIPO_DOCUMENTO,DESCRIPCION_TIPO_DOCUMENTO,EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE,ESTADO_FIRMA_DIGITAL,ESTADO_ELIMINA_PRODUCION_DOCUMENTAL,ESTADO_ELIMINA_ERROR_ALMACENAMIENTO FROM registro_producion_documental WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=16281 AND LOWER(NOMBRE_GABINETE)='contabil'",
 "SELECT COUNT(*) AS total FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=23411",
 "SELECT COUNT(*) AS total FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=23411",
 "SELECT COUNT(*) AS total FROM logdocuarchi WHERE id_tran=16281 AND LOWER(GABINETE)='contabil'"
];
function snapshot(){const r=readSql(caseQueries);ensure(r[0].rows.length===1&&r[1].rows.length===1,'CASE_IDENTITY_NOT_UNIQUE');return {document:r[0].rows[0],inventory:r[1].rows[0],indices:Number(r[2].rows[0].total),inventoryAudits:Number(r[3].rows[0].total),documentAudits:Number(r[4].rows[0].total)};}
function validateBefore(s){
 ensure(s.document.ID===16281&&s.document.ENLASE==='2600496700166'&&s.document.ID_INVENTARIO_DOCUMENTAL===23411,'DOCUMENT_IDENTITY_CHANGED');
 ensure(s.inventory.ID_REGISTRO_PRODUCION_DOCUMENTAL===23411&&s.inventory.ID_DOCUMENTO_DOCUARCHI_ALMACEN===16281&&s.inventory.NOMBRE_GABINETE.toUpperCase()==='CONTABIL','INVENTORY_IDENTITY_CHANGED');
 ensure(s.document.ID_TIPODOCUMENTO===46&&s.inventory.ID_TIPO_DOCUMENTO===46,'CASE_PREVIOUS_TYPOLOGY_CHANGED');
 ensure(s.document.ID_AREA===49&&s.document.ID_SERIE===5&&s.document.ID_SUB_SERIE===9&&s.inventory.ID_AREA_DEPARTAMENTO===49&&s.inventory.ID_SERIE_DOCUMENTO===5&&s.inventory.ID_SUBSERIE_DOCUMENTO===9,'CASE_CLASSIFICATION_CHANGED');
 ensure(s.document.ID_EXPEDIENTE===null&&s.inventory.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE===null&&s.indices===0,'CASE_EXPEDIENTES_CHANGED');
 ensure(s.document.ESTADO_FIRMA_DIGITAL===0&&s.inventory.ESTADO_FIRMA_DIGITAL===0&&s.inventory.ESTADO_ELIMINA_PRODUCION_DOCUMENTAL===0&&s.inventory.ESTADO_ELIMINA_ERROR_ALMACENAMIENTO===0,'CASE_RESTRICTION_CHANGED');
}
function writeEvidence(name,data){ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(name),'EVIDENCE_NAME_INVALID');const file=path.join(evidence,name);fs.writeFileSync(file,JSON.stringify({issue:'SCRUM-500',recordedAtUtc:new Date().toISOString(),...data},null,2)+'\n',{flag:'wx'});return path.relative(root,file);}
function assertProductSources(){
 const checkpoint=jsonc(path.join(evidence,'278-checkpoint-fuentes-tras-causa-binding.json'));
 for(const source of checkpoint.sources){const base=source.checkoutRoot||path.join(root,'..',source.repo);ensure(hash(path.join(base,source.path))===source.sha256,'PRODUCT_SOURCE_CHANGED_AFTER_VALIDATION');}
 const c=checkout();for(const item of c.primaryLocalFiles)ensure(hash(path.join(c.primaryRoot,item.path))===item.sha256,'PRIMARY_LOCAL_CONFIGURATION_CHANGED');
 return hash(path.join(evidence,'278-checkpoint-fuentes-tras-causa-binding.json'));
}
module.exports={fs,path,root,doc,evidence,scratch,ensure,jsonc,hash,checkout,privateSettings,authConfig,authWorkflow63Config,dbDestination,readSql,snapshot,validateBefore,writeEvidence,assertProductSources};
