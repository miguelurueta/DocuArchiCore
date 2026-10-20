const fs = require('node:fs');
const path = require('node:path');
const catalog = require('../scenarios/scrum-421-coverage.json');

// This checks completeness of evidence, not the behavior of the application.
// Live assertions must produce the observations; this tool cannot invent them.
function evaluateCoverage(report = {}) {
  const rows = Array.isArray(report.cases) ? report.cases : [];
  const findings = [];
  const known = new Set(catalog.cases.map(item => item.id));
  for (const row of rows) {
    if (!known.has(row.id)) findings.push({ id: row.id, reason: 'unknown-case' });
  }
  const results = catalog.cases.map(expected => {
    const matches = rows.filter(row => row.id === expected.id);
    let reason;
    if (!matches.length) reason = 'not-executed';
    else if (matches.length !== 1) reason = 'duplicate-result';
    else {
      const row = matches[0];
      if (row.status !== 'passed') reason = row.status || 'missing-status';
      else if (row.executionKind !== 'real-e2e') reason = 'not-real-e2e';
      else if (row.transport !== 'http-kestrel' || row.database !== 'mysql-real') reason = 'missing-real-infrastructure';
      else if (!row.expected || !row.observed || !row.persistenceBefore || !row.persistenceAfter)
        reason = 'missing-observations';
      else if (!Array.isArray(row.assertions) || !row.assertions.length
        || row.assertions.some(assertion => assertion.passed !== true || !assertion.name)) reason = 'assertions-not-passed';
      else if (!row.evidencePath || !row.executedAtUtc || !Number.isFinite(Date.parse(row.executedAtUtc)))
        reason = 'missing-evidence-reference';
      else if (expected.id === 'contract/cancellation' &&
        (row.observed.observerConnectionExcluded !== true || !(row.observed.serverLockWaitCount > 0)))
        reason = 'lock-observation-includes-observer';
      else if (['normalization/nonbinary-flags','regression/document-requirements'].includes(expected.id)) {
        const flags = expected.id === 'normalization/nonbinary-flags' ? ['Estado_evia_correo', 'Estado_soicita_autorizacion',
          'Estado_soicita_autorizacion_firma_digital', 'Estado_copia_estructura',
          'Estado_asigna_expediente', 'estado_firma_digital', 'estado_valida_balanceo', 'Estado_copia_estructura_total'] :
          ['Estado_soicita_autorizacion','Estado_soicita_autorizacion_firma_digital','Estado_copia_estructura',
            'Estado_asigna_expediente','estado_firma_digital','Estado_copia_estructura_total'];
        if (!Array.isArray(row.variants) || flags.some(flag =>
          row.variants.filter(variant => variant.variant === flag && variant.status === 'passed').length !== 1))
          reason = 'missing-flag-variants';
      }
    }
    return { id: expected.id, requirement: expected.requirement, status: reason ? 'pending' : 'passed', reason: reason || null };
  });
  const passed = results.filter(row => row.status === 'passed').length;
  const cleanupPassed = report.cleanup?.status === 'passed' && report.cleanup?.residueCount === 0;
  const commitsRecorded = ['DocuArchiCore', 'MiApp.Models', 'MiApp.Repository', 'MiApp.Services']
    .every(repo => /^[a-f0-9]{40}$/i.test(report.commits?.[repo] || ''));
  return {
    issueKey: catalog.issueKey,
    status: passed === results.length && !findings.length && cleanupPassed && commitsRecorded ? 'passed' : 'incomplete',
    total: results.length, passed, pending: results.length - passed,
    cleanupPassed, commitsRecorded, findings, cases: results
  };
}

if (require.main === module) {
  const input = process.argv[2];
  const report = input ? JSON.parse(fs.readFileSync(path.resolve(input), 'utf8')) : {};
  const result = evaluateCoverage(report);
  process.stdout.write(`${JSON.stringify(result, null, 2)}\n`);
  process.exitCode = result.status === 'passed' ? 0 : 1;
}

module.exports = { evaluateCoverage };
