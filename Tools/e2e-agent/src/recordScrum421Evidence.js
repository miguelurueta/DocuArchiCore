// Archives observed live results and updates the coverage index. Does not execute tests.
const fs=require('node:fs');
const path=require('node:path');
const assert=require('node:assert/strict');
const {evaluateCoverage}=require('./scrum421Coverage');
const root=path.resolve(__dirname,'../../..');
const destination=path.join(root,'Docs/Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/evidencias');
const input=process.argv[2];
const name=process.argv[3];
assert.ok(input && /^[a-z0-9-]+\.json$/.test(name || ''),'Provide actual report path and archive filename');
const live=JSON.parse(fs.readFileSync(path.resolve(input),'utf8'));
assert.equal(live.issueKey,'SCRUM-421');
assert.ok(['passed','failed'].includes(live.status),'Do not archive a running report');
assert.ok(live.cleanup && ['passed','failed'].includes(live.cleanup.status),
  'Wait for the cleanup hook to finish before archiving a report');
const archive=path.join(destination,name);
fs.mkdirSync(destination,{recursive:true});
assert.equal(fs.existsSync(archive),false,'Never overwrite a preserved attempt');
fs.writeFileSync(archive,JSON.stringify(live,null,2)+'\n');
const previousPath=path.join(destination,'coverage-evidence.json');
const report=JSON.parse(fs.readFileSync(previousPath,'utf8'));
const evidencePath=path.relative(root,archive).replaceAll('\\','/');
const groups=new Map();
for(const row of live.scenarios || []) {
  if(!row.id || row.executionKind!=='real-e2e') continue;
  if(!groups.has(row.id)) groups.set(row.id,[]);
  groups.get(row.id).push({...row,evidencePath});
}
const clean=live.cleanup?.status==='passed' && live.cleanup.checks.every(row=>Number(row.at(-1))===0)
  && (!live.identityFixture || (live.identityFixture.status==='restored' && live.identityFixture.residues===0))
  && (!live.groupChangeFixture || (live.groupChangeFixture.status==='restored' && live.groupChangeFixture.residues===0))
  && (!live.isolatedFlowFixture || (live.isolatedFlowFixture.status==='cleaned' && live.isolatedFlowFixture.residues.every(row=>Number(row.at(-1))===0)))
  && (!live.routeFixture || live.routeFixture.status==='cleaned')
  && (!live.routeFilterFixture || (live.routeFilterFixture.status==='cleaned' && live.routeFilterFixture.residues.every(row=>Number(row.at(-1))===0)))
  && (!live.routeEdgeFixture || (live.routeEdgeFixture.status==='cleaned' && live.routeEdgeFixture.residues.every(row=>Number(row.at(-1))===0)))
  && (!live.routeEdgeTask || (live.routeEdgeTask.status==='cleaned' && live.routeEdgeTask.checks.every(row=>Number(row.at(-1))===0)))
  && (!live.routeEdgeRestoration || (live.routeEdgeRestoration.status==='passed' && live.routeEdgeRestoration.before===live.routeEdgeRestoration.after))
  && (!live.managedFixture || (live.managedFixture.status==='cleaned' && live.managedFixture.checks.every(row=>Number(row.at(-1))===0)))
  && (!live.technicalFailureFixture || live.technicalFailureFixture.status==='cleaned')
  && (!live.finalFixture || live.finalFixture.status==='cleaned')
  && (!live.finalConfigurationFixture || live.finalConfigurationFixture.status==='cleaned')
  && (live.scenarios || []).every(row=>!row.cleanup || row.cleanup.every(check=>Number(check.at(-1))===0));
for(const [id,rows] of groups) {
  let row;
  if(rows.length===1 && !rows[0].variant) row=rows[0];
  else {
    assert.ok(rows.every(item=>item.variant),'Repeated case must explicitly identify each variant');
    row={id,status:rows.every(item=>item.status==='passed')?'passed':'failed',executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
      executedAtUtc:rows[0].executedAtUtc,evidencePath,variants:rows,
      expected:rows.map(item=>({variant:item.variant,...item.expected})),observed:rows.map(item=>({variant:item.variant,...item.observed})),
      persistenceBefore:rows.map(item=>item.persistenceBefore),persistenceAfter:rows.map(item=>item.persistenceAfter),
      assertions:rows.flatMap(item=>(item.assertions || []).map(assertion=>({...assertion,name:`${item.variant}: ${assertion.name}`})))};
  }
  if(!clean) row={...row,status:'cleanup-unverified'};
  report.cases=report.cases.filter(item=>item.id!==id);
  report.cases.push(row);
}
report.cleanup={status:clean?'passed':'failed',residueCount:clean?0:null,evidencePath};
report.lastAttempt={status:live.status,evidencePath,executedAtUtc:live.executedAtUtc};
fs.writeFileSync(previousPath,JSON.stringify(report,null,2)+'\n');
const coverage=evaluateCoverage(report);
fs.writeFileSync(path.join(destination,'coverage-status.json'),JSON.stringify(coverage,null,2)+'\n');
console.log(JSON.stringify({archive:evidencePath,status:coverage.status,passed:coverage.passed,pending:coverage.pending,cleanupPassed:coverage.cleanupPassed}));
