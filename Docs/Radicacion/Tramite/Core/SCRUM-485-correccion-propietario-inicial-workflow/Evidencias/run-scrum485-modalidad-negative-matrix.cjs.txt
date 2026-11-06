'use strict';
// Ejecuta secuencialmente rechazos independientes; nunca reintenta una solicitud ni altera una guarda.
const fs = require('node:fs'), path = require('node:path'), cp = require('node:child_process');
const cases = ['expediente-identidad-invalida', 'expediente-sin-identidad', 'expediente-inexistente',
  'expediente-no-disponible', 'relacionado-inexistente', 'relacionado-identidad-cruzada',
  'relacionado-identidad-invalida', 'relacionado-sin-referencias'];
const root = path.resolve(__dirname, '../..');
const live = process.argv.includes('--live');
const reportPath = path.join(root, '.tmp/scrum485-rq28-negatives', 'matriz-' + (live ? 'live-' : 'preflight-') + Date.now() + '.json');
const report = {issueKey: 'SCRUM-485', requirement: 'RQ-28', status: 'running', live, startedAtUtc: new Date().toISOString(), cases: []};
function save() { fs.mkdirSync(path.dirname(reportPath), {recursive: true}); fs.writeFileSync(reportPath, JSON.stringify(report, null, 2) + '\n'); }
async function runCase(caso) {
  const args = [path.join(__dirname, 'run-scrum485-modalidad-negatives.cjs'), '--case', caso, '--current-test-db'];
  if (live) args.push('--live', '--authorize-one-rejection');
  const child = cp.spawn(process.execPath, args, {cwd: root, windowsHide: true, stdio: ['ignore', 'pipe', 'pipe']});
  let output = '';
  child.stdout.on('data', chunk => { output += chunk; });
  child.stderr.on('data', () => {}); // No publicar errores crudos ni argumentos de procesos.
  return new Promise((resolve, reject) => {
    child.on('error', () => reject(Error('NEGATIVE_MATRIX_CHILD_START_FAILED')));
    child.on('close', code => {
      let summary;
      for (const line of output.split(/\r?\n/)) { try { const parsed = JSON.parse(line); if (parsed.case === caso && parsed.report) summary = parsed; } catch {} }
      if (!summary) return reject(Error('NEGATIVE_MATRIX_RESULT_MISSING'));
      resolve({...summary, exitCode: code});
    });
  });
}
async function main() {
  if (!process.argv.includes('--current-test-db') || (live && !process.argv.includes('--authorize-negative-matrix'))) throw Error('NEGATIVE_MATRIX_EXPLICIT_SCOPE_REQUIRED');
  for (const caso of cases) {
    const guardPath = path.join(root, '.tmp/scrum485-rq28-negatives', caso, 'intencion.json');
    if (fs.existsSync(guardPath)) throw Error('NEGATIVE_MATRIX_EXISTING_GUARD_NO_REPLAY');
    const result = await runCase(caso);
    report.cases.push(result); save();
    console.log(JSON.stringify(result));
    if (result.status === 'precondition_unavailable_no_post') continue;
    if (result.exitCode !== 0 || result.status !== (live ? 'passed' : 'preflight_passed_no_post')) throw Error('NEGATIVE_MATRIX_STOPPED_AFTER_FAILURE');
  }
  report.status = report.cases.every(c => c.status === (live ? 'passed' : 'preflight_passed_no_post')) ? 'passed' : 'incomplete_preconditions';
  if (report.status !== 'passed') process.exitCode = 1;
}
main().catch(error => { report.status = 'failed'; report.failure = /^NEGATIVE_MATRIX_[A-Z_]+$/.test(error.message) ? error.message : 'NEGATIVE_MATRIX_EXECUTION_FAILED'; process.exitCode = 1; })
  .finally(() => { report.finishedAtUtc = new Date().toISOString(); save(); console.log(JSON.stringify({matrixStatus: report.status, cases: report.cases.length, report: path.relative(root, reportPath)})); });
