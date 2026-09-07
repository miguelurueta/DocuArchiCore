const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM392_CONTEXT_LIVE_E2E === '1';

function stripJsonComments(text) {
  return text.split(/\r?\n/).map((line) => line.replace(/\s+\/\/.*$/, '')).join('\n');
}

function loadAppSettings() {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(filePath)) continue;
    const parsed = JSON.parse(stripJsonComments(fs.readFileSync(filePath, 'utf8')));
    if (parsed?.ConnectionStrings) return parsed.ConnectionStrings;
  }
  return {};
}

function query(connectionString, sql) {
  assert.ok(connectionString, 'appsettings debe contener la conexión requerida');
  return execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connectionString },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
}

function rows(connectionString, sql) {
  const output = query(connectionString, sql);
  if (!output) return [];
  return output.split(/\r?\n/).map((line) => line.split('\t'));
}

function sqlIdentifier(value) {
  assert.match(value, /^[A-Za-z_][A-Za-z0-9_]*$/, 'identificador dinámico no seguro');
  return value;
}

function decodeClaims(token) {
  const payload = String(token).split('.')[1];
  assert.ok(payload, 'JWT real debe contener payload');
  return JSON.parse(Buffer.from(payload.replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function claim(claims, name, fallback) {
  return claims[name] ?? claims[name.toLowerCase()] ?? claims[name.toUpperCase()] ?? fallback;
}

function findRadicacionCandidates(connectionString) {
  const result = rows(connectionString, `
    SELECT r.consecutivo_radicado,
           CASE t.tipo_tramite_entrante_saliente WHEN 1 THEN 'entrante' WHEN 2 THEN 'saliente' END,
           TRIM(t.nombre_gabinete_workflow)
    FROM ra_rad_estados_modulo_radicacion r
    INNER JOIN tipo_doc_entrante t
      ON t.id_Tipo_Doc_Entrante = r.tipo_doc_entrante_id_Tipo_Doc_Entrante
    WHERE COALESCE(TRIM(r.consecutivo_radicado), '') <> ''
      AND t.tipo_tramite_entrante_saliente IN (1, 2)
    ORDER BY r.id_estado_radicado DESC
    LIMIT 20
  `);
  assert.ok(result.length > 0, 'deben existir candidatos recientes de Radicación');
  return result.map((item) => ({ radicado: item[0], tipo: item[1], gabinete: item[2] }));
}

function findWorkflowFixture(workflowConnection, documentConnection) {
  const routes = rows(workflowConnection, `
    SELECT id_Ruta, Nombre_Ruta FROM rutas_workflow
    WHERE COALESCE(TRIM(Nombre_Ruta), '') <> '' ORDER BY id_Ruta DESC LIMIT 10
  `);
  for (const [idRuta, rawRoute] of routes) {
    const route = sqlIdentifier(rawRoute);
    let tasks;
    try {
      tasks = rows(workflowConnection, `
        SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA, RADICADO, ID_GABINETE
        FROM DAT_ADIC_TAR${route}
        WHERE COALESCE(TRIM(RADICADO), '') <> '' AND ID_GABINETE > 0
        ORDER BY INICIO_TAREAS_WORKFLOW_ID_TAREA DESC LIMIT 20
      `);
    } catch { continue; }
    for (const [idTarea, radicado, idGabinete] of tasks) {
      const cabinets = rows(workflowConnection,
        `SELECT Nombre_Gabinete FROM configuracion_gabinete WHERE id_Gabinete = ${Number(idGabinete)} LIMIT 2`);
      if (cabinets.length !== 1) continue;
      const gabinete = cabinets[0][0];
      const safeGabinete = String(gabinete).replace(/'/g, "''");
      const fields = rows(documentConnection,
        `SELECT CAMPO FROM detalle_gabienete WHERE GABINETE = '${safeGabinete}' AND CAMPO_RADICADO = 1 LIMIT 2`);
      const allowed = [...new Set(fields.map((x) => String(x[0]).trim().toUpperCase()))]
        .filter((x) => ['RADICADO', 'ENLASE', 'NUMERORADICA', 'RECIBOCAJA'].includes(x));
      if (allowed.length === 1) return { idRuta: Number(idRuta), idTarea: Number(idTarea), radicado, gabinete, campo: allowed[0] };
    }
  }
  assert.fail('debe existir una tarea Workflow real con gabinete/campo documental válidos');
}

function loadLiveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe = { ...(config.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 30000) };
  return config;
}

async function callContext(config, client, token, radicado, parameters) {
  const qs = new URLSearchParams(Object.entries(parameters).map(([key, value]) => [key, String(value)]));
  return client.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/gestor-documental/radicados/${encodeURIComponent(radicado)}/contexto-documental?${qs}`),
    headers: { Authorization: `Bearer ${token}`, Accept: 'application/json' }
  });
}

function errorCode(response) {
  const errors = response.data?.errors ?? response.data?.Errors ?? [];
  return errors[0]?.code ?? errors[0]?.Code;
}

function assertSuccess(response, fixture, expectedTipo) {
  const meta = response.data?.meta ?? response.data?.Meta;
  const data = response.data?.data ?? response.data?.Data;
  assert.equal(response.statusCode, 200);
  assert.equal(response.data?.success, true);
  assert.equal(response.data?.message, 'OK');
  assert.equal(meta?.status ?? meta?.Status, 'ok');
  assert.ok(meta?.requestId ?? meta?.RequestId);
  assert.equal(meta?.responseVersion ?? meta?.ResponseVersion, '1.0');
  assert.deepEqual(response.data?.errors, []);
  assert.equal(data?.radicado ?? data?.Radicado, fixture.radicado);
  const actualTipo = data?.tipo ?? data?.Tipo;
  if (expectedTipo === null) assert.ok(actualTipo == null);
  else assert.equal(actualTipo, expectedTipo);
  assert.equal(data?.nombreGabinete ?? data?.NombreGabinete, fixture.gabinete);
  assert.equal((data?.campoRadicado ?? data?.CampoRadicado).toUpperCase(), fixture.campo.toUpperCase());
  assert.equal(data?.sourceModule ?? data?.SourceModule, 'CONSULTA');
  assert.equal(data?.codigoImpl ?? data?.CodigoImpl, 'consulta');
  assert.equal(data?.documentRelationScope ?? data?.DocumentRelationScope, 'documentsOnly');
}

function summarize(name, response, radicado) {
  return {
    name,
    httpStatus: response.statusCode,
    success: response.data?.success,
    code: errorCode(response),
    requestIdPresent: Boolean(response.data?.meta?.requestId ?? response.data?.meta?.RequestId),
    radicadoHash: crypto.createHash('sha256').update(String(radicado)).digest('hex').slice(0, 12)
  };
}

test('SCRUM-392 E2E live contexto documental Radicación y Workflow', {
  skip: RUN_LIVE ? false : 'set RUN_SCRUM392_CONTEXT_LIVE_E2E=1 para ejecutar contra API y MySQL reales'
}, async () => {
  assert.ok(process.env.E2E_USER && process.env.E2E_PASSWORD, 'E2E_USER y E2E_PASSWORD son obligatorios');
  const config = loadLiveConfig();
  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const connections = loadAppSettings();
  const documentAlias = claim(claims, 'defaulalias', process.env.E2E_DEFAULT_ALIAS || 'DA');
  const workflowAlias = claim(claims, 'defaulaliaswf', process.env.E2E_WORKFLOW_ALIAS || 'WF');
  const documentConnection = connections[`MySqlConnection_${documentAlias}`];
  const workflowConnection = connections[`MySqlConnection_${workflowAlias}`];
  assert.ok(documentConnection, `falta MySqlConnection para alias documental ${documentAlias}`);
  assert.ok(workflowConnection, `falta MySqlConnection para alias Workflow ${workflowAlias}`);

  const candidates = findRadicacionCandidates(documentConnection);
  const checks = [];

  let radicacion;
  let radicacionOk;
  const discardedStatuses = {};
  for (const candidate of candidates) {
    const response = await callContext(config, client, auth.token, candidate.radicado,
      { sourceModule: 'CONSULTA', resolutionSource: 'RADICACION', tipo: candidate.tipo });
    if (response.statusCode === 200 && response.data?.success === true) {
      radicacionOk = response;
      radicacion = {
        ...candidate,
        gabinete: response.data.data.nombreGabinete,
        campo: response.data.data.campoRadicado
      };
      break;
    }
    const rejection = `${response.statusCode}:${errorCode(response) || 'NO_CODE'}`;
    discardedStatuses[rejection] = (discardedStatuses[rejection] || 0) + 1;
  }
  if (!(radicacion && radicacionOk)) {
    const configuredFields = rows(documentConnection,
      'SELECT CAST(CAMPO AS CHAR), COUNT(*) FROM detalle_gabienete WHERE CAMPO_RADICADO=1 GROUP BY CAST(CAMPO AS CHAR)');
    assert.fail(`al menos un candidato real debe resolver; estados descartados=${JSON.stringify(discardedStatuses)}; campos configurados=${JSON.stringify(configuredFields)}`);
  }
  assertSuccess(radicacionOk, radicacion, radicacion.tipo);
  checks.push(summarize('radicacion-real', radicacionOk, radicacion.radicado));

  const wrongType = radicacion.tipo === 'entrante' ? 'saliente' : 'entrante';
  const filtered = await callContext(config, client, auth.token, radicacion.radicado,
    { sourceModule: 'CONSULTA', resolutionSource: 'RADICACION', tipo: wrongType });
  assert.equal(filtered.statusCode, 404);
  assert.equal(errorCode(filtered), 'GD_DOCUMENT_CONTEXT_NOT_FOUND');
  checks.push(summarize('radicacion-tipo-no-coincide', filtered, radicacion.radicado));

  const workflow = findWorkflowFixture(workflowConnection, documentConnection);
  const workflowOk = await callContext(config, client, auth.token, workflow.radicado,
    { sourceModule: 'CONSULTA', resolutionSource: 'WORKFLOW', idRutaWorkflow: workflow.idRuta, idTareaWorkflow: workflow.idTarea });
  assertSuccess(workflowOk, workflow, null);
  assert.equal(workflowOk.data?.data?.idTareaWorkflow ?? workflowOk.data?.data?.IdTareaWorkflow, workflow.idTarea);
  checks.push(summarize('workflow-real', workflowOk, workflow.radicado));

  const mismatch = await callContext(config, client, auth.token, `${workflow.radicado}-MISMATCH`,
    { sourceModule: 'CONSULTA', resolutionSource: 'WORKFLOW', idRutaWorkflow: workflow.idRuta, idTareaWorkflow: workflow.idTarea });
  assert.equal(mismatch.statusCode, 409);
  assert.equal(errorCode(mismatch), 'GD_DOCUMENT_CONTEXT_WORKFLOW_MISMATCH');
  checks.push(summarize('workflow-mismatch', mismatch, workflow.radicado));

  const invalidSource = await callContext(config, client, auth.token, radicacion.radicado,
    { sourceModule: 'CONSULTA', resolutionSource: 'AUTO' });
  assert.equal(invalidSource.statusCode, 400);
  assert.equal(errorCode(invalidSource), 'GD_DOCUMENT_CONTEXT_SOURCE_INVALID');
  checks.push(summarize('fuente-invalida', invalidSource, radicacion.radicado));

  const noToken = await callContext(config, client, '', radicacion.radicado,
    { sourceModule: 'CONSULTA', resolutionSource: 'RADICACION' });
  assert.equal(noToken.statusCode, 401);
  checks.push(summarize('sin-token', noToken, radicacion.radicado));

  const evidence = {
    issueKey: 'SCRUM-392', generatedAtUtc: new Date().toISOString(), baseUrl: config.baseUrl,
    login: { statusCode: auth.statusCode, durationMs: auth.durationMs }, checks
  };
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-392-contexto-documental-live');
  fs.mkdirSync(outDir, { recursive: true });
  fs.writeFileSync(path.join(outDir, 'summary.json'), JSON.stringify(evidence, null, 2));
  assert.equal(checks.length, 6);
});
