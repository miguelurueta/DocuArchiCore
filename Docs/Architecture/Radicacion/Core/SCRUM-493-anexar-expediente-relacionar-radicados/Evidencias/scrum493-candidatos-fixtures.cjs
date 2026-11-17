'use strict';
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const root=path.resolve(__dirname,'..'),api=path.resolve(root,'../DocuArchi.Api');
const shared=require(path.join(root,'Tools/e2e-agent/run-scrum485-real.cjs'));
const ev=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-493-anexar-expediente-relacionar-radicados/Evidencias');
const ci=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())];
const ident=v=>{if(!/^[A-Za-z_][A-Za-z0-9_]{0,99}$/.test(v))throw Error('IDENTIFICADOR_NO_PERMITIDO');return '`'+v+'`';};
function main(){
 let conn;for(const name of ['appsettings.json','appsettings.Development.json'])conn=shared.configString(fs.readFileSync(path.join(api,name),'utf8'),'MySqlConnection_DA')||conn;
 if(!conn||!/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(conn))throw Error('BASE_LOCAL_REQUERIDA');
 const dll=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');if(fs.existsSync(dll))process.env.SCRUM307_MYSQL_DATA_DLL=dll;
 const names=[['rad_gestion','id_Radicado',3],['rad_gestionsaliente','id_Radicado',3],['ra_registro_general_radicacion','id_registro_general_radicado',6],['expediente_archivo','ID_EXPEDIENTE',2]];
 const queries=names.map(([table,key,needed])=>'SELECT n.id FROM ('+Array.from({length:300},(_,i)=>'SELECT '+(i+1)+' AS id').join(' UNION ALL ')+') n LEFT JOIN '+ident(table)+' t ON t.'+ident(key)+'=n.id WHERE t.'+ident(key)+' IS NULL AND n.id < (SELECT MAX('+ident(key)+') FROM '+ident(table)+') ORDER BY n.id LIMIT '+needed);
 queries.push("SELECT TABLE_NAME,AUTO_INCREMENT FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('rad_gestion','rad_gestionsaliente','ra_registro_general_radicacion','expediente_archivo') ORDER BY TABLE_NAME");
 const results=shared.readBatch(conn,queries);
 const candidates=names.map(([table,key,needed],i)=>({table,key,needed,candidateIds:results[i].map(r=>Number(ci(r,'id'))),reservation:false}));
 const report={issueKey:'SCRUM-493',observedAtUtc:new Date().toISOString(),purpose:'Reviewable bounded fixture proposal; read only',candidateIds:candidates,autoIncrement:results[4],ownedDocumentsProposed:6,ownedIndexRowsProposed:6,ownedFilesProposed:2,documentWritesExecuted:0,authorization:'pending_explicit_bounded_write_approval',maxLinkRowsPlanned:12,markerPrefix:'SCRUM493-E2E-',candidateIdsAreNotReserved:true,executionGuard:'Recheck unused IDs and marker absence immediately inside transaction; abort on collision; no update to an existing ID',cleanup:'Only IDs actually inserted by this run and matching complete ownership manifest; links first, index/documents, then files; abort if an external reference exists',constraints:['No historical document, link, template, permission or system consecutive change','No ALTER TABLE, disabling FKs, DDL triggers, counter reset or ownership permission added to product','Selected interior gaps are below current maximum; do not advance document/index/file AUTO_INCREMENT','Link auto-increment may leave normal unused numbers after cleanup; do not reset it','Actual E2E requires real login/full Production API/existing local DA; controlled fault/concurrency cases remain labeled separately'],queriesSha256:crypto.createHash('sha256').update(JSON.stringify(queries)).digest('hex')};
 fs.writeFileSync(path.join(ev,'candidatos-fixtures-solo-lectura.json'),JSON.stringify(report,null,2));
 console.log(JSON.stringify({status:'fixture_candidates_read',candidates,allCandidatesAvailable:candidates.every(c=>c.candidateIds.length===c.needed),writesExecuted:0}));
}
try{main();}catch(error){console.error(JSON.stringify({status:'failed',reason:/^[A-Z_]+$/.test(error.message)?error.message:'FIXTURE_READ_FAILED'}));process.exitCode=1;}
