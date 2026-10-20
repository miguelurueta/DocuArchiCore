// Read-only evidence. This does not execute or credit HTTP scenarios.
const fs=require('node:fs');const path=require('node:path');const crypto=require('node:crypto');
const {connectionString,queryRows}=require('./workflowLiveFixtures');
const root=path.resolve(__dirname,'../../..');const connection=connectionString('WF');
const columns=queryRows(connection,`SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE()
 AND ((TABLE_NAME='estados_tarea_workflow' AND COLUMN_NAME='ID_FLUJO_TRABAJO') OR (TABLE_NAME='dat_adic_tarcontabilidadccv' AND COLUMN_NAME='FLUJO_TRABAJO_WF')) ORDER BY TABLE_NAME`);
const key=queryRows(connection,"SELECT COLUMN_NAME,SEQ_IN_INDEX,NON_UNIQUE FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='wf_registro_conectores_actividades_envio_flujo_trabajo' AND INDEX_NAME='PRIMARY' ORDER BY SEQ_IN_INDEX");
const source=relative=>{const full=path.resolve(root,relative);const text=fs.readFileSync(full,'utf8');return {path:relative,sha256:crypto.createHash('sha256').update(text).digest('hex'),text};};
const di=source('../DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs');
const repository=source('../MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs');
const report={issueKey:'SCRUM-421',executedAtUtc:new Date().toISOString(),executionKind:'read-only-database-and-code-inspection',status:'not-e2e',
  observed:{columns,flowConnectorPrimaryKey:key,disabledCatalog:di.text.includes('AddScoped<IWorkflowEventCatalogRepository, DisabledWorkflowEventCatalogRepository>'),
    disabledOutbox:di.text.includes('AddScoped<IWorkflowOutboxRepository, DisabledWorkflowOutboxRepository>')},
  sourceReferences:[{path:di.path,sha256:di.sha256},{path:repository.path,sha256:repository.sha256}],
  cases:[
    {id:'source/null-state-flow',reason:'State flow column NOT NULL cannot persist the requested NULL without schema changes.'},
    {id:'source/null-dynamic-flow',reason:'Dynamic flow column NOT NULL cannot persist the requested NULL without schema changes.'},
    {id:'source/negative-state-flow',reason:'Unsigned state flow column cannot persist a negative value.'},
    {id:'normalization/global-versus-specific-duplicate',reason:'One connector PK row has one source-user value; the actual JOIN projects source user from that row. Conflicting global and specific values for the same connector identity cannot be stored as two rows under the current PK.'},
    {id:'regression/outbox-once',reason:'Production DI registers disabled event catalog and disabled outbox; a successful transition with zero events cannot demonstrate exactly-once creation of an event.'}
  ]};
const destination=path.join(root,'Docs/Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/evidencias/boundaries-observed-20261019.json');
fs.writeFileSync(destination,JSON.stringify(report,null,2)+'\n',{flag:'wx'});
console.log(JSON.stringify({file:path.relative(root,destination),status:report.status,columns,flowConnectorPrimaryKey:key,disabledCatalog:report.observed.disabledCatalog,disabledOutbox:report.observed.disabledOutbox}));
