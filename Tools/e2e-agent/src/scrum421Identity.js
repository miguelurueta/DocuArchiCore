const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const crypto=require('node:crypto');
const {queryRows,executeSql,cloneColumns,snapshot,first,request,decodeClaims}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

// User explicitly authorized temporary changes to Workflow user 137/group 44,
// followed by restoration. No operational task or connector is changed here.
async function runIdentityCases({connection,fixture,client,config,token,evidence,save}) {
  assert.equal(fixture.technicalClone,true);
  const owner=Number(queryRows(connection,`SELECT Id_Usuario FROM estados_tarea_workflow WHERE id_Estado=${fixture.stateId}`)[0][0]);
  assert.equal(owner,137,'Authorization is scoped to Workflow user 137');
  const readOriginal=()=>queryRows(connection,`SELECT Relacion_Gestion,Grupos_Workflow_Id_Grupo,Grupos_Workflow_Rutas_Workflow_id_Ruta FROM usuario_workflow WHERE idU_suario=${owner}`);
  const original=readOriginal();assert.equal(original.length,1);
  const [management,group,route]=original[0].map(Number);
  assert.ok(management>0);assert.equal(group,44);assert.equal(route,fixture.routeId);
  const claimOwner=Number(first(decodeClaims(token),['IdUsuarioWorkflow']));assert.equal(claimOwner,owner);
  const userColumns=queryRows(connection,'SHOW COLUMNS FROM usuario_workflow').map(r=>r[0]);
  const groupColumns=queryRows(connection,'SHOW COLUMNS FROM grupos_workflow').map(r=>r[0]);
  const fingerprint=(table,names,where)=>{
    const rows=queryRows(connection,`SELECT SHA1(CONCAT_WS('|',${names.map(n=>`IFNULL(HEX(\`${n}\`),'NULL')`).join(',')})) FROM ${table} WHERE ${where}`);
    assert.equal(rows.length,1);return rows[0][0];
  };
  const userHash=()=>fingerprint('usuario_workflow',userColumns,`idU_suario=${owner}`);
  const groupHash=()=>fingerprint('grupos_workflow',groupColumns,`ID_GRUPO=${group} AND Rutas_Workflow_id_Ruta=${route}`);
  const backup={issueKey:'SCRUM-421',fingerprintAlgorithm:'SHA1',taskId:fixture.taskId,owner,management,group,route,
    userHash:userHash(),groupHash:groupHash(),duplicateUserId:null,status:'saved'};
  const backupPath=path.resolve(__dirname,'../../../.tmp',`scrum421-identity-restore-${fixture.taskId}.json`);
  const persistBackup=()=>fs.writeFileSync(backupPath,JSON.stringify(backup,null,2));
  persistBackup();
  evidence.identityFixture={...backup,backupPath:path.relative(path.resolve(__dirname,'../../..'),backupPath)};save(evidence);
  const baseline=()=>({states:snapshot(connection,fixture.taskId),counts:queryRows(connection,
    `SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}
     UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}
     UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`)});
  const restore=()=>executeSql(connection,`START TRANSACTION;
    ${backup.duplicateUserId?`UPDATE usuario_workflow SET Relacion_Gestion=0 WHERE idU_suario=${backup.duplicateUserId};`:''}
    UPDATE usuario_workflow SET Relacion_Gestion=${management},Grupos_Workflow_Id_Grupo=${group},Grupos_Workflow_Rutas_Workflow_id_Ruta=${route} WHERE idU_suario=${owner}; COMMIT;`);
  const headers={Authorization:`Bearer ${token}`,Accept:'application/json','Content-Type':'application/json'};
  const get=()=>request(client,{method:'GET',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${fixture.taskId}/transiciones`),headers});
  try {
    const names=cloneColumns(connection,'usuario_workflow');
    const disabledPassword=crypto.randomBytes(20).toString('hex');
    const overrides={login_usuario:`'SCRUM421_ID_${fixture.taskId}'`,pasword_usuario:`'${disabledPassword}'`,pasw_encript:`'${disabledPassword}'`,
      nombre_usuario:"'SCRUM421 disposable identity'",relacion_gestion:'0',relacion_gestion_login:"''",estado_usuario:'0',firma_usuario:'NULL',correo_usuario:'NULL',telefono_usuario:'NULL'};
    const inserted=executeSql(connection,`INSERT INTO usuario_workflow (${names.map(n=>`\`${n}\``).join(',')})
      SELECT ${names.map(n=>overrides[n.toLowerCase()]??`src.\`${n}\``).join(',')} FROM usuario_workflow src WHERE idU_suario=${owner}`);
    assert.equal(inserted.affected,1);assert.ok(inserted.lastInsertId>0 && inserted.lastInsertId!==owner);
    backup.duplicateUserId=inserted.lastInsertId;persistBackup();
    evidence.identityFixture={...evidence.identityFixture,duplicateUserId:backup.duplicateUserId,status:'running'};save(evidence);
    const denied='WORKFLOW_TASK_ACCESS_DENIED', incomplete='WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE';
    const cases=[
      {id:'identity/missing-identity',sql:`UPDATE usuario_workflow SET Relacion_Gestion=0 WHERE idU_suario=${owner}`,http:403,code:denied,ids:[]},
      {id:'identity/ambiguous-identity',sql:`UPDATE usuario_workflow SET Relacion_Gestion=${management} WHERE idU_suario=${backup.duplicateUserId}`,http:409,code:incomplete,ids:[owner,backup.duplicateUserId]},
      {id:'identity/invalid-group',sql:`UPDATE usuario_workflow SET Grupos_Workflow_Id_Grupo=NULL WHERE idU_suario=${owner}`,http:409,code:incomplete,ids:[owner],nullGroup:true},
      {id:'identity/stale-user-claim',sql:`START TRANSACTION; UPDATE usuario_workflow SET Relacion_Gestion=0 WHERE idU_suario=${owner}; UPDATE usuario_workflow SET Relacion_Gestion=${management} WHERE idU_suario=${backup.duplicateUserId}; COMMIT;`,http:403,code:denied,ids:[backup.duplicateUserId]},
      {id:'configuration-change/lost-authorization',sql:`UPDATE usuario_workflow SET Relacion_Gestion=0 WHERE idU_suario=${owner}`,http:403,code:denied,ids:[],previewBefore:true}
    ];
    for(const item of cases) {
      const row={id:item.id,name:item.id,status:'running',executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',executedAtUtc:new Date().toISOString(),
        fixture:{taskId:fixture.taskId,owner,management,group,claimWorkflowUserId:claimOwner,duplicateUserId:backup.duplicateUserId},
        expected:{getHttp:item.http,postHttp:item.http,code:item.code,currentIdentityIds:item.ids,noTaskWrites:true,restored:true}};
      evidence.scenarios.push(row);
      try {
        row.persistenceBefore=baseline();
        if(item.previewBefore){const response=await get();assert.equal(response.statusCode,200);row.previewBeforeChange=response.data;}
        try {
          backup.status='mutation-in-progress';backup.currentCase=item.id;persistBackup();
          executeSql(connection,item.sql);
          const identities=queryRows(connection,`SELECT idU_suario,Grupos_Workflow_Id_Grupo IS NULL FROM usuario_workflow WHERE Relacion_Gestion=${management} ORDER BY idU_suario`);
          row.observed={identityIds:identities.map(r=>Number(r[0]))};
          assert.deepEqual(row.observed.identityIds,item.ids);
          if(item.nullGroup)assert.equal(Number(identities[0][1]),1);
          const preview=await get();
          const completion=await request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${fixture.taskId}/terminaciones`),
            headers:{...headers,'Idempotency-Key':`scrum421-identity-${fixture.taskId}-${item.id.replaceAll('/','-')}`},
            data:{tokenVersion:fixture.stateId,idConector:evidence.target.connectorId}});
          const codes=response=>(first(response.data,['errors'])||[]).map(e=>first(e,['code']));
          Object.assign(row.observed,{getHttp:preview.statusCode,postHttp:completion.statusCode,getCodes:codes(preview),postCodes:codes(completion)});
          row.httpEvidence={get:preview.data,post:completion.data};
          assert.equal(preview.statusCode,item.http);assert.equal(completion.statusCode,item.http);
          assert.ok(codes(preview).includes(item.code));assert.ok(codes(completion).includes(item.code));
        } finally {
          restore();
          const restoredHash=userHash();assert.equal(restoredHash,backup.userHash);
          row.restoration={status:'passed',userHashBefore:backup.userHash,userHashAfter:restoredHash};
          backup.status='restored-between-cases';persistBackup();
        }
        row.persistenceAfter=baseline();assert.deepEqual(row.persistenceAfter,row.persistenceBefore);
        row.assertions=[{name:'Real current database identities match the scenario',passed:true},{name:'GET and POST return expected HTTP and functional codes',passed:true},
          {name:'Full task states and audit idempotency outbox counts unchanged',passed:true},{name:'Original user row fingerprint restored',passed:true}];
        row.status='passed';
      } catch(error){row.status='failed';row.error=error.message;throw error;}
      finally{save(evidence);console.log(JSON.stringify({case:item.id,status:row.status,observed:row.observed,restoration:row.restoration?.status}));}
    }
  } finally {
    restore();
    if(backup.duplicateUserId)executeSql(connection,`DELETE FROM usuario_workflow WHERE idU_suario=${backup.duplicateUserId} AND login_Usuario='SCRUM421_ID_${fixture.taskId}'`);
    const restoredUserHash=userHash(),restoredGroupHash=groupHash();
    const residues=backup.duplicateUserId?Number(queryRows(connection,`SELECT COUNT(*) FROM usuario_workflow WHERE idU_suario=${backup.duplicateUserId}`)[0][0]):0;
    const restored=restoredUserHash===backup.userHash && restoredGroupHash===backup.groupHash && residues===0;
    backup.status=restored?'restored':'restoration-failed';persistBackup();
    evidence.identityFixture={...evidence.identityFixture,status:backup.status,restoredUserHash,restoredGroupHash,residues};save(evidence);
    assert.equal(restored,true,'Identity/group restoration and disposable-user cleanup must be verified');
  }
}
module.exports={runIdentityCases};
