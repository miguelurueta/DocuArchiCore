// SCRUM-488: decisión del usuario, datos existentes y SQL de lectura; sin Docker ni fixtures/clones.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const test = require('node:test');
const core = path.resolve(__dirname, '../../..');

test('SCRUM-488 live: API Production Kestrel con JWT y datos existentes reales', {
  skip: process.env.RUN_SCRUM488_LIVE_E2E !== '1' && 'Opt-in requerido para datos reales; skip no acredita E2E',
  timeout: 300000
}, () => {
  const output = cp.spawnSync('dotnet', [
    'test', 'Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj',
    '--artifacts-path', '.tmp/scrum488-live-artifacts',
    '--verbosity', 'quiet', '-p:WarningLevel=0', '-p:NuGetAudit=false',
    '--filter', 'FullyQualifiedName~RadicationCompletionPolicyRealDataTests',
    '--logger', 'trx;LogFileName=real-data.trx',
    '--results-directory', 'Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/evidencias/real-data'
  ], { cwd: core, env: { ...process.env, RUN_SCRUM488_REAL_DATA: '1' }, windowsHide: true,
    encoding: 'utf8', timeout: 240000, maxBuffer: 8 * 1024 * 1024 });
  fs.mkdirSync(path.join(core,'.tmp'),{ recursive:true });
  fs.writeFileSync(path.join(core,'.tmp/scrum488-real-data-node-private.txt'),
    (output.stdout || '') + (output.stderr || ''));
  assert.equal(output.status, 0, 'Falló la corrida real; consultar reporte sanitizado SCRUM-488.');
  const report = JSON.parse(fs.readFileSync(path.join(core,
    'Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/evidencias/live-real-data.json'),'utf8'));
  assert.equal(report.ExecutionStatus,'passed');
  assert(report.Scenarios.length > 0, 'Se requieren registros existentes observados.');
  // AcceptanceStatus y Pending conservan los escenarios no observados; no afirmar siete grupos aprobados.
});
