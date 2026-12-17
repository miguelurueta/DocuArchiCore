'use strict';
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto');
const root=process.cwd(),{parseJsonc}=require(path.join(root,'Tools/e2e-agent/src/parseLocalJsonc.cjs'));
const cfg=parseJsonc(fs.readFileSync(path.resolve(root,'../DocuArchi.Api/appsettings.Production.json'),'utf8').replace(/^\uFEFF/,''));
const source='Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Sql/01-up-mysql51.sql';
const hash=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
if(hash(source)!=='926d7ee86a5beea75942938550be5cc8e5c036b33b1ea252eb73a0103a48348a')throw Error('ORIGINAL_DDL_CHANGED');
const table='ra_docproc_storage_admin_operation';
const statements=[
 'SELECT DATABASE() AS database_name,VERSION() AS version,@@port AS port',
 `SELECT TABLE_NAME,ENGINE,TABLE_COLLATION,TABLE_COMMENT FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('${table}','ra_docproc_storage_backfill') ORDER BY TABLE_NAME`,
 `SELECT COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,CHARACTER_SET_NAME,COLLATION_NAME,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='${table}' ORDER BY ORDINAL_POSITION`,
 `SELECT INDEX_NAME,NON_UNIQUE,SEQ_IN_INDEX,COLUMN_NAME FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='${table}' ORDER BY INDEX_NAME,SEQ_IN_INDEX`,
 `SELECT k.CONSTRAINT_NAME,k.COLUMN_NAME,k.REFERENCED_TABLE_NAME,k.REFERENCED_COLUMN_NAME,r.DELETE_RULE FROM information_schema.KEY_COLUMN_USAGE k JOIN information_schema.REFERENTIAL_CONSTRAINTS r ON r.CONSTRAINT_SCHEMA=k.CONSTRAINT_SCHEMA AND r.CONSTRAINT_NAME=k.CONSTRAINT_NAME AND r.TABLE_NAME=k.TABLE_NAME WHERE k.TABLE_SCHEMA=DATABASE() AND k.TABLE_NAME='${table}' AND k.REFERENCED_TABLE_NAME IS NOT NULL`,
 `SELECT COUNT(*) AS operation_rows FROM ${table}`,
 'SELECT id,scope_key,cabinet,document_id,status,revision FROM ra_docproc_storage_intent ORDER BY id'
];
let results;try{results=JSON.parse(cp.execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(root,'Tools/e2e-agent/src/scrum509MysqlReadOnly.ps1')],{input:JSON.stringify({statements}),encoding:'utf8',windowsHide:true,stdio:['pipe','pipe','pipe'],timeout:90000,env:{...process.env,SCRUM509_MYSQL_ADMIN_CONNECTION:cfg.ConnectionStrings.MySqlConnection_DA}}));}catch{throw Error('SCHEMA_VERIFICATION_READ_FAILED');}
const checks=[];function check(name,condition){checks.push({name,passed:!!condition});}
check('database_and_port',results[0].rows[0].database_name==='docuarchi'&&Number(results[0].rows[0].port)===3306);
const meta=results[1].rows.find(r=>r.TABLE_NAME===table);
check('engine_collation',meta?.ENGINE==='InnoDB'&&meta?.TABLE_COLLATION==='utf8_bin');
const expected=[['id','bigint(20) unsigned','NO'],['operation_id','char(32)','NO'],['operation_key','char(64)','NO'],['canonical_request','longtext','NO'],['scope_key','varchar(120)','NO'],['cabinet','varchar(80)','NO'],['kind','varchar(20)','NO'],['target_id','bigint(20) unsigned','YES'],['backfill_id','bigint(20) unsigned','YES'],['expected_revision','bigint(20) unsigned','NO'],['status','varchar(20)','NO'],['actor_id','int(11)','NO'],['request_id','varchar(120)','NO'],['created_at','datetime','NO'],['updated_at','datetime','YES']];
check('fifteen_columns_order_type_nullability',JSON.stringify(results[2].rows.map(r=>[r.COLUMN_NAME,r.COLUMN_TYPE,r.IS_NULLABLE]))===JSON.stringify(expected));
check('auto_increment',results[2].rows.find(r=>r.COLUMN_NAME==='id')?.EXTRA==='auto_increment');
const ascii=['operation_id','operation_key','kind','status'];
check('ascii_binary_identifiers',ascii.every(name=>results[2].rows.some(r=>r.COLUMN_NAME===name&&r.CHARACTER_SET_NAME==='ascii'&&r.COLLATION_NAME==='ascii_bin')));
const indexes={};for(const r of results[3].rows){const index=indexes[r.INDEX_NAME]??={nonUnique:Number(r.NON_UNIQUE),columns:[]};index.columns.push(r.COLUMN_NAME);}
check('five_exact_indexes',Object.keys(indexes).length===5&&[['PRIMARY',0,['id']],['s453_admin_operation_id',0,['operation_id']],['s453_admin_operation_key',0,['operation_key']],['s453_admin_operation_scope',1,['scope_key','cabinet','id']],['s453_admin_operation_backfill',1,['backfill_id']]].every(([name,nonUnique,columns])=>indexes[name]?.nonUnique===nonUnique&&JSON.stringify(indexes[name].columns)===JSON.stringify(columns)));
check('foreign_key_delete_restrict',results[4].rows.length===1&&results[4].rows[0].CONSTRAINT_NAME==='s453_admin_operation_backfill_fk'&&results[4].rows[0].COLUMN_NAME==='backfill_id'&&results[4].rows[0].REFERENCED_TABLE_NAME==='ra_docproc_storage_backfill'&&results[4].rows[0].REFERENCED_COLUMN_NAME==='id'&&results[4].rows[0].DELETE_RULE==='RESTRICT');
const documentaryDifferences=meta?.TABLE_COMMENT==='SCRUM-453:v1:admin_operation'?[]:[{field:'TABLE_COMMENT',expected:'SCRUM-453:v1:admin_operation',observed:meta?.TABLE_COMMENT??null,blockingForInspectedRepository:false,reason:'StorageProcessingStore and StorageProcessingAdministrativeOperationRepository read columns/records and do not inspect the table comment; no schema alteration is performed.'}];
const report={issue:'SCRUM-509',kind:'verification_of_user_reported_existing_scrum453_table',recordedAtUtc:new Date().toISOString(),status:checks.every(c=>c.passed)?'compatible_with_documentary_difference':'failed',creationReportedBy:'user',ddlExecutedByThisVerification:false,databaseWrites:false,source,sourceSha256:hash(source),checks,documentaryDifferences,results,limits:'Verifies operational schema compatibility, not exact DDL identity; does not certify who executed DDL or prove HTTP/durable processing acceptance.'};
const relative='Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/Evidencias/Preflight/Tabla453-Verificada-'+crypto.randomUUID(),out=path.join(root,relative);fs.mkdirSync(out,{recursive:true});fs.writeFileSync(path.join(out,'resultado.json'),JSON.stringify(report,null,2)+'\n');fs.copyFileSync(__filename,path.join(out,'verificador.cjs'));fs.writeFileSync(path.join(root,'.tmp/scrum509-tabla453-verificacion-actual.json'),JSON.stringify({evidence:relative,status:report.status},null,2)+'\n');console.log(JSON.stringify({status:report.status,checks:checks.length,failed:checks.filter(c=>!c.passed),documentaryDifferences:documentaryDifferences.length,operationRows:results[5].rows[0].operation_rows,existingIntents:results[6].rows.length,evidence:relative}));if(report.status==='failed')process.exitCode=1;
