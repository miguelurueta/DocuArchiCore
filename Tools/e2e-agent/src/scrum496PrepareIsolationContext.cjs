'use strict';
if(process.env.RUN_SCRUM496_LIVE_E2E!=='1')throw Error('SCRUM496_ISOLATION_FIXTURE_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path');
const fx=require('./scrum496Fixtures.cjs');
const e=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));fx.assertOwned(e);
if(e.isolation?.state==='prepared')throw Error('SCRUM496_ISOLATION_ALREADY_PREPARED');
const schema='scrum496_ctx_'+e.id;
const connection=e.connections.DA.replace(/((?:^|;)\s*(?:database|initial catalog)\s*=)[^;]*/i,(_,prefix)=>prefix+schema);
e.isolation={state:'creating',schema,connection,created:false,actor:'OTRA_EMPRESA'};
const save=()=>fs.writeFileSync(fx.manifestPath,JSON.stringify(e,null,2),{mode:0o600});save();
const [tables]=fx.readBatch(e.connections.DA,["SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE'"]);
fx.executeSql(e.connections.DA,'CREATE DATABASE '+fx.identifier(schema)+' CHARACTER SET utf8 COLLATE utf8_bin');e.isolation.created=true;save();
const authTables=new Set(['gestor_modulos','empresa_gestion_documental','remit_dest_interno','remit_dest_interno_perfil_produccion','usuario_radicador','perfilar_usuario_radicador','usuarios_da',
 'areas_dep_radicacion','areas_depart_radicacion','sedes_empresa','adm_usuario_perfil','adm_perfil','adm_perfil_permiso','adm_permiso']);
const ddl=tables.flatMap(t=>['CREATE TABLE '+fx.identifier(schema)+'.'+fx.identifier(t.TABLE_NAME)+' LIKE '+fx.identifier(e.schemas.DA)+'.'+fx.identifier(t.TABLE_NAME),
 ...(authTables.has(t.TABLE_NAME.toLowerCase())?['INSERT INTO '+fx.identifier(schema)+'.'+fx.identifier(t.TABLE_NAME)+' SELECT * FROM '+fx.identifier(e.schemas.DA)+'.'+fx.identifier(t.TABLE_NAME)]:[])]);
fx.executeSql(e.connections.DA,ddl.join(';'));
const [columns]=fx.readBatch(connection,["SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='system_plantilla_radicado' ORDER BY ORDINAL_POSITION"]);
fx.executeSql(connection,'CREATE TABLE scrum496_ctx_entrante LIKE scrum496_tramite;CREATE TABLE scrum496_ctx_saliente LIKE scrum496_saliente;'+
 fx.insertSql(columns,'system_plantilla_radicado',{id_Plantilla:19001,Nombre_Plantilla_Radicado:'scrum496_ctx_entrante',Tipo_Plantilla:'RADICACION ENTRANTE',Estado_Plantilla:1,util_default_radicado:1,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9002})+';'+
 fx.insertSql(columns,'system_plantilla_radicado',{id_Plantilla:19999,Nombre_Plantilla_Radicado:'scrum496_ctx_saliente',Tipo_Plantilla:'RADICACION SALIENTE',Estado_Plantilla:1,util_default_radicado:1,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9002})+';'+
 "UPDATE gestor_modulos SET defaultDbAlias='CTX' WHERE ID_MODULO=9003");
fx.executeSql(e.connections.DA,"UPDATE gestor_modulos SET defaultDbAlias='CTX' WHERE ID_MODULO=9003");
// Suplementos de catálogo y sede revisados en el fixture CTX propio.
for(const file of ['03-catalogo-contexto-sintetico.sql','04-sede-contexto-sintetico.sql']){
 const sqlPath=path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Fixtures',file);
 if(!fs.existsSync(sqlPath))throw Error('SCRUM496_CONTEXT_SUPPLEMENT_REQUIRED');
 fx.executeSql(connection,fs.readFileSync(sqlPath,'utf8').replaceAll('{{ESQUEMA_DA_PROPIO}}',fx.identifier(e.schemas.DA)));
}
e.isolation.state='prepared';e.isolation.preparedAtUtc=new Date().toISOString();save();
const report={issueKey:'SCRUM-496',fixtureRun:e.id,state:'prepared',schema,alias:'CTX',actorId:e.actors.OTRA_EMPRESA.id,
 sourceBusinessRowsCopied:0,syntheticAuthRowsCopied:true,documentRowsCopied:0,expectedTemplateId:19001};
fs.writeFileSync(path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/fixture-isolation.json'),JSON.stringify(report,null,2)+'\n');
console.log(JSON.stringify(report));
