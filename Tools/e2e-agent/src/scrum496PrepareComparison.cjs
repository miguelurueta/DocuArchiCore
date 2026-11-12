'use strict';
if(process.env.RUN_SCRUM496_CONTRACT_COMPARISON!=='1') throw Error('SCRUM496_CONTRACT_COMPARISON_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const fx=require('./scrum496Fixtures.cjs');
const e=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));fx.assertOwned(e);
if(e.comparison?.state==='prepared')throw Error('SCRUM496_COMPARE_RECONCILE_BEFORE_REPREPARING');
const id=crypto.randomBytes(6).toString('hex');
const profile={id,state:'creating',sourceFixtureRun:e.id,contexts:{},createdSchemas:[]};
const save=()=>{e.comparison=profile;fs.writeFileSync(fx.manifestPath,JSON.stringify(e,null,2),{mode:0o600});};
const replace=(connection,database)=>connection.replace(/((?:^|;)\s*(?:database|initial catalog)\s*=)[^;]*/i,(_,prefix)=>prefix+database);
save();
for(const version of ['before','after']){
 profile.contexts[version]={schemas:{},connections:{}};save();
 for(const role of ['DA','WF']){
  const schema='scrum496_'+version+'_'+role.toLowerCase()+'_'+id;
  profile.contexts[version].schemas[role]=schema;profile.contexts[version].connections[role]=replace(e.connections[role],schema);save();
  const [tables]=fx.readBatch(e.connections[role],["SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE'"]);
  fx.executeSql(e.connections[role],'CREATE DATABASE '+fx.identifier(schema)+' CHARACTER SET utf8 COLLATE utf8_bin');
  profile.createdSchemas.push(schema);save();
  const sql=tables.flatMap(t=>['CREATE TABLE '+fx.identifier(schema)+'.'+fx.identifier(t.TABLE_NAME)+' LIKE '+fx.identifier(e.schemas[role])+'.'+fx.identifier(t.TABLE_NAME),
   'INSERT INTO '+fx.identifier(schema)+'.'+fx.identifier(t.TABLE_NAME)+' SELECT * FROM '+fx.identifier(e.schemas[role])+'.'+fx.identifier(t.TABLE_NAME)]);
  // Se copian solo filas sintéticas del fixture propio, nunca tablas de negocio del usuario.
  fx.executeSql(e.connections[role],sql.join(';'));
 }
 // Configuración entrante válida para comparar contratos: el selector anterior solo conoce una marca global.
 fx.executeSql(profile.contexts[version].connections.DA,'UPDATE system_plantilla_radicado SET util_default_radicado=0 WHERE id_Plantilla=9999');
 fx.executeSql(profile.contexts[version].connections.WF,'UPDATE usuario_workflow SET Grupos_Workflow_Id_Grupo=9001,Grupos_Workflow_Rutas_Workflow_id_Ruta=9001 WHERE idU_suario=11003');
 fx.executeSql(profile.contexts[version].connections.DA,'UPDATE remit_dest_interno SET Areas_Dep_Radicacion_id_Areas_Dep=9001 WHERE id_Remit_Dest_Int=10003');
}
profile.state='prepared';profile.preparedAtUtc=new Date().toISOString();save();
const report={issueKey:'SCRUM-496',comparisonRun:id,state:profile.state,sourceFixtureRun:e.id,
 schemas:Object.fromEntries(Object.entries(profile.contexts).map(([k,v])=>[k,v.schemas])),
 sourceBusinessRowsCopied:0,ownSyntheticRowsCopied:true,actor:'C',configuration:'Una marca global entrante y saliente sin marca para baseline compatible con selector anterior.'};
fs.writeFileSync(path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/baseline-comparison-preparation.json'),JSON.stringify(report,null,2)+'\n');
console.log(JSON.stringify(report));
