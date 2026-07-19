const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { spawnSync } = require('node:child_process');
const test = require('node:test');

const RUN_LIVE = process.env.RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E === '1';
const e2eRoot = path.resolve(__dirname, '..');
const fixturePath = path.join(e2eRoot, 'fixtures', 'gestion-respuesta-anexo-correspo-2600466700021.inputs.json');

test('Gestion Respuesta E2E live adjunta anexo CORRESPO sin Expediente en payload front', {
  skip: RUN_LIVE ? false : 'set RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E=1 para ejecutar contra API real'
}, () => {
  assert.ok(fs.existsSync(fixturePath), 'debe existir fixture de regresion gestion respuesta anexo');

  const result = spawnSync(
    process.execPath,
    [
      path.join(e2eRoot, 'src', 'cli.js'),
      'e2e-agent',
      '--config',
      path.join(e2eRoot, 'config.local.json'),
      '--flow',
      'auto',
      '--no-interactive',
      '--target',
      'almacenamiento',
      '--input-file',
      fixturePath,
      '--fixture',
      'smallPdf',
      '--allow-mutations',
      '--allow-destructive'
    ],
    {
      cwd: e2eRoot,
      encoding: 'utf8',
      env: process.env,
      timeout: Number(process.env.GESTION_RESPUESTA_ANEXO_E2E_TIMEOUT_MS || 180000)
    }
  );

  const output = `${result.stdout || ''}\n${result.stderr || ''}`;
  assert.ifError(result.error);

  const reportPath = readReportPath(output);
  if (!reportPath) {
    assert.equal(result.status, 0, output);
    assert.fail(`No se encontro Report JSON en la salida E2E:\n${output}`);
  }
  assert.ok(fs.existsSync(reportPath), `no existe reporte E2E: ${reportPath}`);

  const report = JSON.parse(fs.readFileSync(reportPath, 'utf8'));
  const storageStep = findStoragePostStep(report);
  const failureDetail = buildFailureDetail({
    exitStatus: result.status,
    report,
    reportPath,
    storageStep,
    output
  });

  assert.ok(storageStep, failureDetail);
  assert.equal(storageStep.statusCode, 200, failureDetail);
  assert.equal(storageStep.classification, 'passed', failureDetail);
  assert.equal(report.status, 'passed', failureDetail);
  assert.doesNotMatch(JSON.stringify(report), /STO-VAL-DOCUMENTOS-REQUIRED|EXP_CLASE_REQUIRED|IdClaseDocumento requerido/i);
});

function readReportPath(output) {
  const match = output.match(/Report JSON:\s*(.+\.summary\.json)/i);
  return match ? match[1].trim() : null;
}

function findStoragePostStep(report) {
  return (report.executedSteps || []).find((step) =>
    String(step.method).toUpperCase() === 'POST'
    && normalizePath(step.path || step.resolvedPath) === '/api/gestor-documental/almacenamiento'
  );
}

function normalizePath(value) {
  return String(value || '').trim().toLowerCase().replace(/\/+$/, '');
}

function buildFailureDetail({ exitStatus, report, reportPath, storageStep, output }) {
  return JSON.stringify(
    {
      exitStatus,
      reportPath,
      reportStatus: report.status,
      summary: report.summary,
      storageStep: storageStep || null,
      failures: report.failures || [],
      warnings: report.warnings || [],
      outputTail: output.split(/\r?\n/).slice(-40).join('\n')
    },
    null,
    2
  );
}
