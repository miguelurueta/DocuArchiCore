'use strict';
if(process.env.RUN_SCRUM496_LIVE_E2E!=='1')throw Error('SCRUM496_TRANSVERSAL_FIXTURE_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path');
const fx=require('./scrum496Fixtures.cjs');
const e=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));fx.assertOwned(e);
const [columns]=fx.readBatch(e.connections.DA,["SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('scrum496_tramite','scrum496_saliente','scrum496_historica','ra_rad_estados_modulo_radicacion') ORDER BY TABLE_NAME,ORDINAL_POSITION"]);
const sql=[];
for(const row of [
 {id:40001,template:8999,table:'scrum496_historica',owner:e.actors.A.id,state:1,consecutive:'SCRUM496-HISTORICO-INACTIVO'},
 {id:40002,template:9999,table:'scrum496_saliente',owner:e.actors.A.id,state:1,consecutive:'SCRUM496-SALIENTE-PENDIENTE'},
 {id:40003,template:9001,table:'scrum496_tramite',owner:e.actors.A.id,state:2,consecutive:'SCRUM496-ESTADO-INCOMPATIBLE'},
 {id:40004,template:9001,table:'scrum496_tramite',owner:e.actors.A.id,state:1,consecutive:'SCRUM496-PENDIENTE-1'},
 {id:40005,template:9001,table:'scrum496_tramite',owner:e.actors.A.id,state:1,consecutive:'SCRUM496-PENDIENTE-2'},
 {id:40006,template:9001,table:'scrum496_tramite',owner:e.actors.B.id,state:1,consecutive:'SCRUM496-PENDIENTE-AJENO'}
]){
 sql.push(fx.insertSql(columns,row.table,{id_Radicado:row.id,Consecutivo_Rad:row.consecutive,ASUNTO:'Fixture transversal SCRUM496',Usuario_Radicador_id_usuario:row.owner,tipo_doc_entrante_id_tipo_doc_entrante:9001}));
 sql.push(fx.insertSql(columns,'ra_rad_estados_modulo_radicacion',{id_estado_radicado:row.id,system_plantilla_radicado_id_Plantilla:row.template,id_radicado:row.id,
  consecutivo_radicado:row.consecutive,estado:row.state,id_usuario_radicado:row.owner,id_tarea_workflow:0,
  tipo_doc_entrante_id_Tipo_Doc_Entrante:9001,remitente:'Sintetico SCRUM496',fecha_registro:'2026-11-11 00:00:00'}));
}
fx.executeSql(e.connections.DA,'START TRANSACTION;'+sql.join(';')+';COMMIT');
const report={issueKey:'SCRUM-496',executedAtUtc:new Date().toISOString(),fixtureRun:e.id,state:'prepared',
 documentAndStateIds:[40001,40002,40003,40004,40005,40006],globalSequenceModified:false,sourceBusinessRowsCopied:0,
 cases:['historico_inactivo','saliente','estado_incompatible','dos_pendientes_propios','pendiente_ajeno']};
fs.writeFileSync(path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/fixture-transversales.json'),JSON.stringify(report,null,2)+'\n');
console.log(JSON.stringify(report));
