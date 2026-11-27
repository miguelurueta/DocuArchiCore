const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const run = JSON.parse(fs.readFileSync(process.argv[2], 'utf8').replace(/^\uFEFF/, ''));
const reportRoot = path.join(run.results, 'docker');
const source = path.join(run.sources, 'DocuArchiCore/tests/TramiteDiasVencimiento.Tests/Radicacion/Terminar/RadicationCompletionPolicyDockerTests.cs');
const expected = [...fs.readFileSync(source, 'utf8').matchAll(/\[InlineData\("([^"]+)"/g)].map(x => x[1]);
const hash = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
const cases = expected.map(name => {
  const file = path.join(reportRoot, 'cases', name + '.json');
  if (!fs.existsSync(file)) return { Case: name, Status: 'no_result', Failure: 'No individual report; inspect the TRX/build log. This is not a PASS.' };
  const result = JSON.parse(fs.readFileSync(file, 'utf8'));
  if (result.Case !== name) throw new Error('CASE_REPORT_MISMATCH');
  return result;
});
const passed = cases.filter(x => x.Status === 'passed' && x.ActualHttp === x.ExpectedHttp && x.DatabaseUnchanged && x.SchemaRemoved && x.HostDisposed && x.RuntimeRemoved).length;
const trx = path.join(reportRoot, 'scrum488-docker.trx');
const complete = expected.length === 24 && passed === expected.length && fs.existsSync(trx) && run.testExit === 0
  && run.cleanup?.exitCode === 0 && run.cleanup?.remainingContainers === 0;
const binaries = ['DocuArchi.Api','DocuArchiCore','DocuArchiCore.Abstractions','MiApp.DTOs','MiApp.Models','MiApp.Repository','MiApp.Services'].map(name => {
  const file = path.join(run.artifacts, 'build/bin', name, 'release', name + '.dll');
  return fs.existsSync(file) ? { repo: name, sha256: hash(file) } : { repo: name, missing: true };
});
const report = {
  issueKey: 'SCRUM-488', status: complete ? 'passed' : 'incomplete_or_failed',
  scope: 'Synthetic integration inside Linux Docker: real Program/Kestrel Production, JwtBearer, services, repositories and MySQL; no business data copied',
  authentication: 'Synthetic signed JWT validated by the real middleware; this does not certify the login flow',
  dockerProject: run.project, images: run.images, sourceCommits: run.commits,
  testSource: { path: 'tests/TramiteDiasVencimiento.Tests/Radicacion/Terminar/RadicationCompletionPolicyDockerTests.cs', sha256: hash(source) },
  binaries, expected: expected.length, passed, remaining: expected.length - passed,
  trx: fs.existsSync(trx) ? { file: 'scrum488-docker.trx', sha256: hash(trx) } : { missing: true },
  cleanup: run.cleanup, cases, checkedAtUtc: new Date().toISOString(),
  limits: ['Synthetic schema and data; not a certification of production data, login or browser UI.', 'MySQL 8.0.36 in Docker; compatibility with the legacy MySQL server version is outside this run.']
};
fs.mkdirSync(reportRoot, { recursive: true });
fs.writeFileSync(path.join(reportRoot, 'resultados.json'), JSON.stringify(report, null, 2) + '\n');
const rows = cases.map(x => `| ${x.Case} | ${x.ExpectedHttp ?? '-'} | ${x.ActualHttp ?? '-'} | ${x.Status === 'passed' ? 'PASS' : x.Status} | ${x.TechnicalCode ?? x.Mode ?? '-'} | ${(x.UserMessage ?? (x.ActualHttp === 401 ? 'Sin cuerpo de mensaje; autenticación rechazada antes del controlador.' : 'Éxito.')).replace(/\|/g, '\\|')} |`);
fs.writeFileSync(path.join(reportRoot, 'resultados.md'), `# SCRUM-488 — Matriz Docker sintética\n\n${passed}/${expected.length} casos aprobados. Ver resultados.json y TRX para alcance y límites.\n\n| Caso | HTTP esperado | HTTP observado | Resultado | Diagnóstico o modo | Mensaje para el usuario |\n|---|---:|---:|---|---|---|\n${rows.join('\n')}\n`);
console.log(JSON.stringify({ status: report.status, expected: expected.length, passed, remaining: report.remaining, report: path.join(reportRoot, 'resultados.json') }));
if (!complete) process.exitCode = 1;
