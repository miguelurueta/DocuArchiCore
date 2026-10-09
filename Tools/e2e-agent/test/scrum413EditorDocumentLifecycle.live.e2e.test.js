const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { loadScenario } = require('../src/scenarioSchema');
const { decodeJwtPayload, runScenarioWithToken } = require('../src/scenarioRunner');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM413_LIVE_E2E === '1';

function required(name, value) {
  assert.ok(value !== undefined && value !== null && value !== '', `Precondición E2E faltante: ${name}`);
  return value;
}

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) =>
    names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function connectionString(alias) {
  const escapedAlias = String(alias).replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8')
      .match(new RegExp(`"MySqlConnection_${escapedAlias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

function queryRows(connection, sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function sqlLiteral(value) {
  return `'${String(value).replace(/'/g, "''")}'`;
}

function responseCode(payload) {
  const errors = first(payload, ['errors']);
  return Array.isArray(errors) && errors[0] ? first(errors[0], ['code']) : null;
}

function redact(value) {
  return JSON.parse(JSON.stringify(value, (key, item) =>
    /token|password|connection/i.test(key) ? '[REDACTED]' : item));
}

async function request(client, config, token, method, route, body) {
  return client.request({
    method,
    url: joinUrl(config.baseUrl, route),
    headers: {
      Accept: 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(body !== undefined ? { 'Content-Type': 'application/json' } : {})
    },
    data: body
  });
}

function persistedSnapshot(connection, entityId) {
  const rows = queryRows(connection, `
SELECT d.document_id,d.template_id,d.template_version,d.document_title,d.status_code,
       d.created_by,d.updated_by,d.document_html,c.context_definition_id,c.entity_id,c.is_active,
       (SELECT COUNT(*) FROM ra_editor_document_image_links l WHERE l.document_id=d.document_id)
  FROM ra_editor_documents d
  JOIN ra_editor_document_context c ON c.document_id=d.document_id
  JOIN ra_editor_context_definitions cd ON cd.context_definition_id=c.context_definition_id
 WHERE cd.context_code='RAD_GESTION_RESPUESTA'
   AND c.entity_id=${Number(entityId)}
   AND c.is_active=1
 ORDER BY d.document_id DESC`);
  return rows.map((row) => ({
    documentId: Number(row[0]),
    templateId: Number(row[1]),
    templateVersion: Number(row[2]),
    documentTitle: row[3],
    statusCode: row[4],
    createdBy: row[5],
    updatedBy: row[6],
    documentHtml: row[7],
    contextDefinitionId: Number(row[8]),
    entityId: Number(row[9]),
    contextActive: /^(1|true)$/i.test(String(row[10]).trim()),
    activeImageLinks: Number(row[11])
  }));
}

function cleanupFixture(connection, documentId, entityId) {
  if (!(documentId > 0)) return;
  queryRows(connection, `DELETE FROM ra_editor_document_image_links WHERE document_id=${documentId}`);
  queryRows(connection, `DELETE FROM ra_editor_document_context WHERE document_id=${documentId} AND entity_id=${Number(entityId)}`);
  queryRows(connection, `DELETE FROM ra_editor_documents WHERE document_id=${documentId} AND document_title LIKE 'SCRUM-413 E2E%'`);
}

test('SCRUM-413 E2E real valida ciclo, transacción, rollback y contrato QA', {
  skip: RUN_LIVE ? false : 'set RUN_SCRUM413_LIVE_E2E=1 y configure API/DB/credenciales reales'
}, async () => {
  const configPath = process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe.timeoutMs = Number(process.env.E2E_TIMEOUT_MS || 120000);
  config.flow.allowMutations = true;

  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeJwtPayload(required('JWT real', auth.token));
  const alias = required('claim defaulalias', first(claims, ['defaulalias']));
  const actor = String(required('claim usuarioid', first(claims, ['usuarioid']))).trim();
  const connection = connectionString(alias);
  const candidateRows = queryRows(connection, `
SELECT r.ID_TAREA_WF,r.ID_RESPUESTA_RADICADO
  FROM ra_respuesta_radicado r
 WHERE r.ID_TAREA_WF IS NOT NULL AND r.ID_TAREA_WF > 0
   AND NOT EXISTS (
       SELECT 1
         FROM ra_editor_document_context c
         JOIN ra_editor_context_definitions cd ON cd.context_definition_id=c.context_definition_id
        WHERE cd.context_code='RAD_GESTION_RESPUESTA'
          AND c.entity_id=r.ID_RESPUESTA_RADICADO
          AND c.is_active=1)
 ORDER BY r.ID_RESPUESTA_RADICADO DESC
 LIMIT 1`);
  assert.equal(candidateRows.length, 1, 'Debe existir una respuesta real libre para la fixture E2E');
  const taskId = Number(candidateRows[0][0]);
  const entityId = Number(candidateRows[0][1]);
  const updatedHtml = `<p>SCRUM-413 E2E update ${new Date().toISOString()}</p>`;
  const loaded = loadScenario('scrum-413-editor-document-lifecycle');
  config.defaults = {
    ...(config.defaults || {}),
    editorContextCode: 'RAD_GESTION_RESPUESTA',
    editorEntityId: entityId,
    editorTaskId: taskId,
    editorUpdatedHtml: updatedHtml
  };

  let documentId = 0;
  let evidence;
  const qa = [];
  let transactionResult;
  let cleanup = { status: 'not_started' };
  try {
    evidence = await runScenarioWithToken({
      scenario: loaded.scenario,
      config,
      httpClient: client,
      token: auth.token,
      loginResult: auth,
      options: { allowMutations: true, allowDestructive: false }
    });
    assert.equal(evidence.outcome, 'passed', JSON.stringify({ failures: evidence.failures, steps: evidence.steps }));
    assert.equal(evidence.steps.length, 5);
    assert.ok(evidence.steps.every((step) => step.statusCode === 200 && step.passed),
      JSON.stringify(evidence.steps));

    const initialPair = evidence.steps.find((step) => step.id === 'resolve-initial')?.responseDataSample;
    const createdPair = evidence.steps.find((step) => step.id === 'full-save-create')?.responseDataSample;
    const existingPair = evidence.steps.find((step) => step.id === 'resolve-existing-after-create')?.responseDataSample;
    assert.ok(Number(initialPair?.templateDefinitionId) > 0, 'resolve initial debe entregar templateDefinitionId positivo');
    assert.ok(Number(initialPair?.templateVersion) > 0, 'resolve initial debe entregar templateVersion positivo');
    assert.equal(Number(createdPair?.templateId), Number(initialPair.templateDefinitionId));
    assert.equal(Number(createdPair?.templateVersion), Number(initialPair.templateVersion));
    assert.equal(Number(existingPair?.templateDefinitionId), Number(initialPair.templateDefinitionId));
    assert.equal(Number(existingPair?.templateVersion), Number(initialPair.templateVersion));
    qa.push({
      case: 'template-pair-round-trip',
      httpStatus: 200,
      templateId: Number(initialPair.templateDefinitionId),
      templateVersion: Number(initialPair.templateVersion),
      passed: true
    });

    const afterScenario = persistedSnapshot(connection, entityId);
    assert.equal(afterScenario.length, 1, 'Create y contexto deben quedar confirmados en MySQL');
    const persisted = afterScenario[0];
    documentId = persisted.documentId;
    assert.ok(documentId > 0);
    assert.ok(persisted.templateId > 0);
    assert.ok(persisted.templateVersion > 0);
    assert.equal(persisted.documentTitle, 'SCRUM-413 E2E update');
    assert.equal(persisted.documentHtml, updatedHtml);
    assert.equal(persisted.createdBy, actor);
    assert.equal(persisted.updatedBy, actor);
    assert.equal(persisted.entityId, entityId);
    assert.equal(persisted.contextActive, true);

    const baseUpdate = {
      documentId,
      contextCode: 'RAD_GESTION_RESPUESTA',
      entityId,
      templateId: null,
      templateVersion: null,
      documentTitle: 'SCRUM-413 E2E QA',
      documentHtml: updatedHtml,
      statusCode: 'saved',
      imageUids: []
    };

    const partialPair = await request(client, config, auth.token, 'POST',
      '/api/gestor-documental/editor/document/full-save', { ...baseUpdate, templateId: persisted.templateId });
    assert.equal(partialPair.statusCode, 400, JSON.stringify(partialPair.data));
    assert.equal(responseCode(partialPair.data), 'GD_EDITOR_TEMPLATE_PAIR_INVALID');
    qa.push({ case: 'partial-template-pair', httpStatus: partialPair.statusCode, code: responseCode(partialPair.data), passed: true });

    const mismatch = await request(client, config, auth.token, 'POST',
      '/api/gestor-documental/editor/document/full-save', { ...baseUpdate, entityId: entityId + 1 });
    assert.equal(mismatch.statusCode, 409, JSON.stringify(mismatch.data));
    assert.equal(responseCode(mismatch.data), 'GD_EDITOR_DOCUMENT_CONTEXT_MISMATCH');
    qa.push({ case: 'document-context-mismatch', httpStatus: mismatch.statusCode, code: responseCode(mismatch.data), passed: true });

    const templateChange = await request(client, config, auth.token, 'POST',
      '/api/gestor-documental/editor/document/full-save', {
        ...baseUpdate,
        templateId: persisted.templateId,
        templateVersion: persisted.templateVersion + 1
      });
    assert.equal(templateChange.statusCode, 409, JSON.stringify(templateChange.data));
    assert.equal(responseCode(templateChange.data), 'GD_EDITOR_TEMPLATE_CHANGE_FORBIDDEN');
    qa.push({ case: 'template-change-forbidden', httpStatus: templateChange.statusCode, code: responseCode(templateChange.data), passed: true });

    const beforeRollback = persistedSnapshot(connection, entityId)[0];
    const rollback = await request(client, config, auth.token, 'POST',
      '/api/gestor-documental/editor/document/full-save', {
        ...baseUpdate,
        documentTitle: 'SCRUM-413 E2E SHOULD ROLLBACK',
        documentHtml: '<p>SHOULD ROLLBACK</p>',
        imageUids: ['00000000000000000000000000000413']
      });
    assert.equal(rollback.statusCode, 500, JSON.stringify(rollback.data));
    assert.equal(responseCode(rollback.data), 'GD_EDITOR_IMAGE_SYNC_FAILED');
    const afterRollback = persistedSnapshot(connection, entityId)[0];
    assert.deepEqual(afterRollback, beforeRollback, 'La transacción fallida debe restaurar documento y contexto');
    qa.push({ case: 'image-sync-rollback', httpStatus: rollback.statusCode, code: responseCode(rollback.data), passed: true });

    const auditBody = {
      ...baseUpdate,
      documentTitle: 'SCRUM-413 E2E QA audited',
      documentHtml: '<p>SCRUM-413 E2E QA audited</p>',
      createdBy: 'CLIENTE_NO_CONFIABLE',
      updatedBy: 'CLIENTE_NO_CONFIABLE'
    };
    const audit = await request(client, config, auth.token, 'POST',
      '/api/gestor-documental/editor/document/full-save', auditBody);
    assert.equal(audit.statusCode, 200, JSON.stringify(audit.data));
    const afterAudit = persistedSnapshot(connection, entityId)[0];
    assert.equal(afterAudit.createdBy, actor);
    assert.equal(afterAudit.updatedBy, actor);
    assert.equal(afterAudit.documentId, documentId);
    assert.equal(afterAudit.templateId, persisted.templateId);
    assert.equal(afterAudit.templateVersion, persisted.templateVersion);
    qa.push({ case: 'untrusted-audit-fields-ignored', httpStatus: audit.statusCode, code: null, passed: true });

    const finalResolve = await request(client, config, auth.token, 'GET',
      `/api/gestor-documental/editor/document/resolve?contextCode=RAD_GESTION_RESPUESTA&entityId=${entityId}&prefer=existing`);
    assert.equal(finalResolve.statusCode, 200, JSON.stringify(finalResolve.data));
    const finalData = required('resolve final data', first(finalResolve.data, ['data']));
    assert.equal(Number(first(finalData, ['documentId'])), documentId);
    assert.equal(Number(first(finalData, ['templateDefinitionId'])), persisted.templateId);
    assert.equal(Number(first(finalData, ['templateVersion'])), persisted.templateVersion);
    assert.equal(first(finalData, ['html']), afterAudit.documentHtml);
    qa.push({ case: 'final-resolve-reload', httpStatus: finalResolve.statusCode, code: null, passed: true });

    const unauthenticated = await request(client, config, null, 'GET',
      `/api/gestor-documental/editor/document/resolve?contextCode=RAD_GESTION_RESPUESTA&entityId=${entityId}&prefer=existing`);
    assert.ok([401, 403].includes(unauthenticated.statusCode));
    qa.push({ case: 'authentication-required', httpStatus: unauthenticated.statusCode, code: responseCode(unauthenticated.data), passed: true });

    transactionResult = {
      status: 'committed',
      createCommitted: true,
      updateCommitted: true,
      rollbackVerified: true,
      documentId,
      contextCode: 'RAD_GESTION_RESPUESTA',
      entityId,
      templateId: afterAudit.templateId,
      templateVersion: afterAudit.templateVersion,
      createdBy: afterAudit.createdBy,
      updatedBy: afterAudit.updatedBy,
      statusCode: afterAudit.statusCode,
      activeContextRows: 1,
      activeImageLinks: afterAudit.activeImageLinks
    };
  } finally {
    if (!documentId) {
      const discovered = persistedSnapshot(connection, entityId);
      documentId = discovered[0]?.documentId || 0;
    }
    cleanupFixture(connection, documentId, entityId);
    const remaining = persistedSnapshot(connection, entityId);
    cleanup = { status: remaining.length === 0 ? 'completed' : 'failed', remainingRows: remaining.length };
  }

  assert.equal(cleanup.status, 'completed', 'La fixture E2E debe quedar limpia');
  const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-413-editor-document-lifecycle-live');
  fs.mkdirSync(reportDir, { recursive: true });
  const report = redact({
    issueKey: 'SCRUM-413',
    status: 'passed',
    executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl,
    scenario: evidence,
    transactionResult,
    qa: { status: 'passed', total: qa.length, passed: qa.filter((item) => item.passed).length, cases: qa },
    cleanup
  });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(report, null, 2));
  fs.writeFileSync(path.join(reportDir, 'transaction-result.json'), JSON.stringify(report.transactionResult, null, 2));
  fs.writeFileSync(path.join(reportDir, 'qa-results.json'), JSON.stringify(report.qa, null, 2));
  fs.writeSync(process.stdout.fd, `SCRUM413_TRANSACTION_RESULT ${JSON.stringify(report.transactionResult)}\n`);
  fs.writeSync(process.stdout.fd, `SCRUM413_QA_RESULT ${JSON.stringify(report.qa)}\n`);
});
