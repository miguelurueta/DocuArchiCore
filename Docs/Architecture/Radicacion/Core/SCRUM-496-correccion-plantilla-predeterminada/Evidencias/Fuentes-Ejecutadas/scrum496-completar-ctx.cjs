'use strict';
const fs=require('node:fs'),path=require('node:path'),fx=require('../Tools/e2e-agent/src/scrum496Fixtures.cjs');
const e=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));fx.assertOwned(e);
if(e.isolation?.schema!=='scrum496_ctx_'+e.id||e.isolation.state!=='prepared')throw Error('SCRUM496_CONTEXT_OWNERSHIP_REQUIRED');
const configured=e.isolation.connection.match(/(?:^|;)\s*(?:database|initial catalog)\s*=([^;]+)/i)?.[1];
if(configured!==e.isolation.schema)throw Error('SCRUM496_CONTEXT_CONNECTION_INVALID');
const folder=path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada');
const sql=fs.readFileSync(path.join(folder,'Fixtures/03-catalogo-contexto-sintetico.sql'),'utf8').replaceAll('{{ESQUEMA_DA_PROPIO}}',fx.identifier(e.schemas.DA));
fx.executeSql(e.isolation.connection,sql);
const [columns]=fx.readBatch(e.isolation.connection,["SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='sedes_empresa' ORDER BY ORDINAL_POSITION"]);
const sede=fx.insertSql(columns,'sedes_empresa',{ID_SEDES_EMPRESA:9002,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9002,NOMBRE_SEDE:'SCRUM496 sede contexto',ESTADO_SEDE:1})+";UPDATE usuario_radicador SET SEDES_EMPRESA_ID_SEDES_EMPRESA=9002 WHERE id_usuario=10005";
fs.writeFileSync(path.join(folder,'Fixtures/04-sede-contexto-sintetico.sql'),'-- Solo en CTX sintético propio de SCRUM-496.\n'+sede+';\n');
fx.executeSql(e.isolation.connection,sede);
const [rows]=fx.readBatch(e.isolation.connection,['SELECT id_Tipo_Doc_Entrante,system_plantilla_radicado_id_plantilla FROM tipo_doc_entrante ORDER BY id_Tipo_Doc_Entrante']);
if(rows.length!==2||Number(rows[0].system_plantilla_radicado_id_plantilla)!==19001)throw Error('SCRUM496_CONTEXT_CATALOG_INVALID');
fs.writeFileSync(path.join(folder,'Evidencias/fixture-isolation-catalogo.json'),JSON.stringify({issueKey:'SCRUM-496',executedAtUtc:new Date().toISOString(),status:'prepared',fixtureRun:e.id,
 context:e.isolation.schema,rows,sourceBusinessRowsCopied:0,ownSyntheticCatalogRowsCopied:true,documentRowsCopied:0,siteId:9002,companyId:9002,actorId:10005,sources:['Fixtures/03-catalogo-contexto-sintetico.sql','Fixtures/04-sede-contexto-sintetico.sql']},null,2)+'\n');
console.log('SCRUM496_CONTEXT_CATALOG_PREPARED');
