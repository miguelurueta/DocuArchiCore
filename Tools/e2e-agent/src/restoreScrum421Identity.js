// Recovery after an interrupted authorized identity E2E run. No credentials in backup/output.
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const {connectionString,queryRows,executeSql}=require('./workflowLiveFixtures');
const file=path.resolve(process.argv[2]||'');
const root=path.resolve(__dirname,'../../../.tmp');
assert.equal(path.dirname(file),root);assert.match(path.basename(file),/^scrum421-identity-restore-\d+\.json$/);
const record=JSON.parse(fs.readFileSync(file,'utf8'));
assert.equal(record.issueKey,'SCRUM-421');assert.equal(record.owner,137);assert.equal(record.group,44);
assert.equal(record.fingerprintAlgorithm,'SHA1');
for(const key of ['taskId','management','route'])assert.ok(Number.isSafeInteger(record[key])&&record[key]>0);
if(record.duplicateUserId)assert.ok(Number.isSafeInteger(record.duplicateUserId)&&record.duplicateUserId>0&&record.duplicateUserId!==137);
for(const key of ['temporaryGroupId','temporaryActivityId'])if(record[key])assert.ok(Number.isSafeInteger(record[key])&&record[key]>0);
assert.notEqual(record.temporaryGroupId,44);
const connection=connectionString('WF');
executeSql(connection,`START TRANSACTION;
  ${record.duplicateUserId?`UPDATE usuario_workflow SET Relacion_Gestion=0 WHERE idU_suario=${record.duplicateUserId} AND login_Usuario='SCRUM421_ID_${record.taskId}';`:''}
  UPDATE usuario_workflow SET Relacion_Gestion=${record.management},Grupos_Workflow_Id_Grupo=44,Grupos_Workflow_Rutas_Workflow_id_Ruta=${record.route} WHERE idU_suario=137; COMMIT;`);
if(record.duplicateUserId)executeSql(connection,`DELETE FROM usuario_workflow WHERE idU_suario=${record.duplicateUserId} AND login_Usuario='SCRUM421_ID_${record.taskId}'`);
if(record.temporaryGroupId)executeSql(connection,`DELETE FROM grupos_workflow WHERE Id_Grupo=${record.temporaryGroupId} AND Rutas_Workflow_id_Ruta=${record.route} AND Nombre_Grupo='SCRUM421_GROUP_${record.taskId}'`);
if(record.temporaryActivityId)executeSql(connection,`DELETE FROM listado_actividades_workflow WHERE Id_Actividad=${record.temporaryActivityId} AND Rutas_Workflow_id_Ruta=${record.route} AND Nombre_Actividad='SCRUM421_GROUP_ACT_${record.taskId}'`);
for(const [table,where,expected] of [['usuario_workflow','idU_suario=137',record.userHash],['grupos_workflow',`ID_GRUPO=44 AND Rutas_Workflow_id_Ruta=${record.route}`,record.groupHash]]) {
 const names=queryRows(connection,`SHOW COLUMNS FROM ${table}`).map(r=>r[0]);
 const rows=queryRows(connection,`SELECT SHA1(CONCAT_WS('|',${names.map(n=>`IFNULL(HEX(\`${n}\`),'NULL')`).join(',')})) FROM ${table} WHERE ${where}`);
 assert.equal(rows.length,1);assert.equal(rows[0][0],expected,'Original row fingerprint must match');
}
if(record.duplicateUserId)assert.equal(Number(queryRows(connection,`SELECT COUNT(*) FROM usuario_workflow WHERE idU_suario=${record.duplicateUserId}`)[0][0]),0);
if(record.temporaryGroupId)assert.equal(Number(queryRows(connection,`SELECT COUNT(*) FROM grupos_workflow WHERE Id_Grupo=${record.temporaryGroupId}`)[0][0]),0);
if(record.temporaryActivityId)assert.equal(Number(queryRows(connection,`SELECT COUNT(*) FROM listado_actividades_workflow WHERE Id_Actividad=${record.temporaryActivityId}`)[0][0]),0);
record.status='restored-by-recovery';fs.writeFileSync(file,JSON.stringify(record,null,2));
console.log(JSON.stringify({owner:137,group:44,status:record.status,residue:0}));
