// Explicit recovery for a timed-out run, using only its recorded disposable IDs.
const fs=require('node:fs');
const assert=require('node:assert/strict');
const {connectionString,queryRows,safeIdentifier}=require('./workflowLiveFixtures');
const {cleanupFixture}=require('./scrum421ManagedFixtures');
const file=process.argv[2];const report=JSON.parse(fs.readFileSync(file,'utf8'));
assert.equal(report.issueKey,'SCRUM-421');
const fixture=report.managedFixture;assert.ok(fixture);
for(const key of ['taskId','workflowStateId','radicationStateId','responseId'])assert.ok(Number.isSafeInteger(fixture[key])&&fixture[key]>0);
assert.notEqual(fixture.taskId,fixture.workflowTaskSeedId);
assert.notEqual(fixture.technicalRadicado,fixture.radicado);
assert.match(fixture.technicalRadicado,/^\d+$/);
const wf=connectionString('WF');const da=connectionString('DA','radicacion');
const table=safeIdentifier(fixture.operationalTable),template=safeIdentifier(fixture.templateName);
const wfSql=`SELECT 'task',COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea=${fixture.taskId}
 UNION ALL SELECT 'state',COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}
 UNION ALL SELECT 'dynamic',COUNT(*) FROM ${table} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.taskId}
 UNION ALL SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}
 UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}
 UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`;
const daSql=`SELECT 'radication',COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.radicationStateId}
 UNION ALL SELECT 'response',COUNT(*) FROM ra_respuesta_radicado WHERE ID_RESPUESTA_RADICADO=${fixture.responseId}
 UNION ALL SELECT 'template',COUNT(*) FROM ${template} WHERE Consecutivo_Rad='${fixture.technicalRadicado}'`;
const original=file+'.interrupted.json';assert.equal(fs.existsSync(original),false);
fs.copyFileSync(file,original);
const rows=queryRows(wf,`SELECT RADICADO FROM ${table} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.taskId}`);
assert.ok(rows.length<=1);if(rows.length)assert.equal(rows[0][0],fixture.technicalRadicado);
const rad=queryRows(da,`SELECT id_tarea_workflow,consecutivo_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.radicationStateId}`);
assert.ok(rad.length<=1);if(rad.length){assert.equal(Number(rad[0][0]),fixture.taskId);assert.equal(rad[0][1],fixture.technicalRadicado);}
report.recovery={reason:'Node test timed out after 3600000ms; incomplete assertions are not credited',startedAtUtc:new Date().toISOString(),before:[...queryRows(wf,wfSql),...queryRows(da,daSql)]};
cleanupFixture(da,wf,fixture,'');
const checks=[...queryRows(wf,wfSql),...queryRows(da,daSql)];
assert.ok(checks.every(r=>Number(r.at(-1))===0));
report.managedFixture={...fixture,status:'cleaned',checks};
for(const row of report.scenarios){if(row.status==='running'){row.status='failed';row.error=report.recovery.reason;row.cleanup=checks;}}
report.status='failed';report.error=report.recovery.reason;report.recovery.completedAtUtc=new Date().toISOString();
fs.writeFileSync(file,JSON.stringify(report,null,2)+'\n');
console.log(JSON.stringify({status:'recovered',checks}));
