'use strict';
const fs = require('node:fs');
const path = require('node:path');
const { prepareEnvironment, assertOwned, readBatch, root } = require('./scrum496Fixtures.cjs');
const reportPath = path.join(root, 'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/fixture-preparation.json');
const report = { issueKey: 'SCRUM-496', startedAtUtc: new Date().toISOString(), state: 'preparing',
  scope: 'synthetic_data_in_owned_schemas_on_authorized_local_mysql', sourceBusinessRowsCopied: 0 };
const save = () => { fs.mkdirSync(path.dirname(reportPath), { recursive: true }); fs.writeFileSync(reportPath, JSON.stringify(report, null, 2) + '\n'); };
save();
try {
  const e = prepareEnvironment({ fromCreation: true }); assertOwned(e);
  const validationSeed = path.join(root, 'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Fixtures/02-metadata-validacion-sintetica.sql');
  if (fs.existsSync(validationSeed)) require('./workflowLiveFixtures').executeSql(e.connections.DA, fs.readFileSync(validationSeed, 'utf8'));
  report.fixtureRun = e.id; report.schemas = e.schemas;
  const [templates, count, actors] = readBatch(e.connections.DA, [
    'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla',
    'SELECT COUNT(*) AS Total FROM scrum496_tramite',
    'SELECT COUNT(*) AS Total FROM remit_dest_interno'
  ]);
  if (templates.length !== 3 || Number(templates.find(t => t.Tipo_Plantilla === 'RADICACION SALIENTE')?.id_Plantilla) !== 9999)
    throw Error('SCRUM496_TEMPLATE_FIXTURE_INVALID');
  report.templates = templates; report.documentRowsSynthetic = Number(count[0].Total); report.actorCountSynthetic = Number(actors[0].Total);
  report.state = 'prepared'; report.authStatus = 'synthetic_credentials_seeded_real_login_pending';
  report.apiStatus = 'not_started'; report.cleanupStatus = 'pending_after_e2e';
} catch (error) {
  report.state = 'failed'; report.failureCode = /^SCRUM[0-9]+_[A-Z_]+$/.test(error.message) ? error.message : 'SCRUM496_FIXTURE_PREPARATION_FAILED';
  process.exitCode = 1;
} finally { report.completedAtUtc = new Date().toISOString(); save(); console.log(JSON.stringify(report)); }
