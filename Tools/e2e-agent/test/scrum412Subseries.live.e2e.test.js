const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM412_LIVE_E2E === '1';
const alias = process.env.E2E_DEFAULT_ALIAS || 'DA';

function connectionString() {
  if (process.env.SCRUM412_MYSQL_CONNECTION_STRING) return process.env.SCRUM412_MYSQL_CONNECTION_STRING;
  for (const name of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(repoRoot, '..', 'DocuArchi.Api', name);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

const db = connectionString();
function sql(statement) {
  const output = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')], {
    input: statement, encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: db },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function first(object, name) {
  const key = Object.keys(object || {}).find((candidate) => candidate.toLowerCase() === name.toLowerCase());
  return key ? object[key] : undefined;
}

function config(profile) {
  const loaded = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  loaded.baseUrl = process.env.E2E_BASE_URL || loaded.baseUrl;
  return configForAuthProfile(loaded, profile);
}

async function get(client, cfg, token, route) {
  return client.request({ method: 'GET', url: joinUrl(cfg.baseUrl, route),
    headers: token ? { Accept: 'application/json', Authorization: `Bearer ${token}` } : { Accept: 'application/json' } });
}

function normalize(payload) {
  const data = first(payload, 'data');
  assert.ok(Array.isArray(data));
  return data.map((row) => ({
    idSubSerie: Number(first(row, 'idSubSerie')),
    codigoSubSerie: String(first(row, 'codigoSubSerie')),
    nombreSubSerie: String(first(row, 'nombreSubSerie')),
    idSerie: Number(first(row, 'idSerie')),
    idInstrumento: Number(first(row, 'idInstrumento')),
    seleccionable: first(row, 'seleccionable')
  }));
}

function validateSuccessContract(payload, expectedTotal) {
  assert.equal(first(payload, 'success'), true, 'success debe ser true');
  assert.equal(first(payload, 'message'), 'OK', 'message debe ser OK');
  assert.ok(Array.isArray(first(payload, 'data')), 'data debe ser una lista');
  assert.deepEqual(first(payload, 'errors'), [], 'errors debe ser una lista vacía');

  const meta = first(payload, 'meta');
  assert.ok(meta && typeof meta === 'object', 'meta debe existir');
  assert.equal(first(meta, 'status'), 'success', 'meta.status debe ser success');
  assert.equal(Number(first(meta, 'total')), expectedTotal, 'meta.total debe coincidir con data');
  assert.ok(String(first(meta, 'requestId') || '').trim(), 'meta.requestId debe existir');

  const expectedKeys = ['codigoSubSerie', 'idInstrumento', 'idSerie', 'idSubSerie', 'nombreSubSerie', 'seleccionable'];
  for (const row of first(payload, 'data')) {
    assert.deepEqual(Object.keys(row).sort(), expectedKeys, 'cada elemento debe tener exactamente los seis campos públicos');
    assert.equal(typeof first(row, 'idSubSerie'), 'number');
    assert.equal(typeof first(row, 'codigoSubSerie'), 'string');
    assert.equal(typeof first(row, 'nombreSubSerie'), 'string');
    assert.equal(typeof first(row, 'idSerie'), 'number');
    assert.equal(typeof first(row, 'idInstrumento'), 'number');
    assert.equal(typeof first(row, 'seleccionable'), 'boolean');
  }
}

function validateErrorContract(payload, expectedCode) {
  assert.equal(first(payload, 'success'), false, 'success debe ser false');
  const errors = first(payload, 'errors');
  assert.ok(Array.isArray(errors) && errors.length > 0, 'errors debe contener el error funcional');
  assert.equal(first(errors[0], 'code'), expectedCode);
  const meta = first(payload, 'meta');
  assert.ok(meta && typeof meta === 'object', 'meta debe existir en errores funcionales');
  assert.ok(String(first(meta, 'requestId') || '').trim(), 'meta.requestId debe existir');
}

test('SCRUM-412 E2E real valida subseries y relaciones', {
  skip: RUN_LIVE && db ? false : 'set RUN_SCRUM412_LIVE_E2E=1 y configure credenciales/DB reales'
}, async () => {
  const cfg = config('instrumentosManager');
  const client = createHttpClient(cfg);
  const auth = await login(cfg, client);
  const candidate = sql(`SELECT s.Ra_registro_instrumento_archivistico_id_instrumento, s.Series_Documentales_Id_Series
    FROM subseries_documentales s ORDER BY s.Id_SubSeries LIMIT 1`);
  assert.equal(candidate.length, 1, 'debe existir una subserie real');
  const [idInstrumento, idSerie] = candidate[0].map(Number);
  const route = `/api/instrumentos-archivisticos/${idInstrumento}/series/${idSerie}/subseries`;
  const response = await get(client, cfg, auth.token, route);
  assert.equal(response.statusCode, 200, JSON.stringify(response.data));

  const actual = normalize(response.data);
  validateSuccessContract(response.data, actual.length);
  const expected = sql(`SELECT Id_SubSeries,
      CASE WHEN TRIM(COALESCE(Codigo_Arbitrario, '')) = '' THEN CAST(Consecutivo_Subserie AS CHAR) ELSE TRIM(Codigo_Arbitrario) END,
      COALESCE(Nombre_Subserie, ''), Series_Documentales_Id_Series,
      Ra_registro_instrumento_archivistico_id_instrumento,
      CASE WHEN Estado_SubSerie = 1 AND Estado_Publico_Sub_Serie = 1 THEN 1 ELSE 0 END
    FROM subseries_documentales
    WHERE Ra_registro_instrumento_archivistico_id_instrumento = ${idInstrumento}
      AND Series_Documentales_Id_Series = ${idSerie}
    ORDER BY Nombre_Subserie, Id_SubSeries`).map((row) => ({
      idSubSerie: Number(row[0]), codigoSubSerie: String(row[1]), nombreSubSerie: String(row[2]),
      idSerie: Number(row[3]), idInstrumento: Number(row[4]), seleccionable: Number(row[5]) === 1
    }));
  assert.deepEqual(actual, expected);

  const invalidResponse = await get(client, cfg, auth.token,
    `/api/instrumentos-archivisticos/0/series/${idSerie}/subseries`);
  assert.equal(invalidResponse.statusCode, 400);
  validateErrorContract(invalidResponse.data, 'INSTRUMENTO_ID_INVALID');
  const unrelated = sql(`SELECT Id_Series FROM series_documentales
    WHERE Ra_registro_instrumento_archivistico_id_instrumento <> ${idInstrumento} LIMIT 1`);
  assert.equal(unrelated.length, 1);
  const unrelatedResponse = await get(client, cfg, auth.token,
    `/api/instrumentos-archivisticos/${idInstrumento}/series/${Number(unrelated[0][0])}/subseries`);
  assert.equal(unrelatedResponse.statusCode, 404);
  validateErrorContract(unrelatedResponse.data, 'INSTRUMENTO_SERIE_NOT_FOUND');
  const unauthenticatedResponse = await get(client, cfg, null, route);
  assert.ok([401, 403].includes(unauthenticatedResponse.statusCode));

  const report = path.resolve(__dirname, '..', 'reports', 'scrum-412-subseries-live');
  fs.mkdirSync(report, { recursive: true });
  fs.writeFileSync(path.join(report, 'response.contract.json'), JSON.stringify(response.data, null, 2));
  fs.writeFileSync(path.join(report, 'http-exchange.json'), JSON.stringify({
    request: { method: 'GET', route },
    response: { statusCode: response.statusCode, durationMs: response.durationMs, body: response.data }
  }, null, 2));
  fs.writeFileSync(path.join(report, 'responses.contract.json'), JSON.stringify({
    success: { statusCode: response.statusCode, body: response.data },
    invalidInstrument: { statusCode: invalidResponse.statusCode, body: invalidResponse.data },
    unrelatedSeries: { statusCode: unrelatedResponse.statusCode, body: unrelatedResponse.data },
    unauthenticated: { statusCode: unauthenticatedResponse.statusCode, body: unauthenticatedResponse.data }
  }, null, 2));
  fs.writeFileSync(path.join(report, 'summary.json'), JSON.stringify({
    status: 'passed', executedAtUtc: new Date().toISOString(), idInstrumento, idSerie,
    route, httpStatus: response.statusCode, rowCount: actual.length,
    invalidStatus: 400, unrelatedStatus: 404,
    responseArtifact: 'response.contract.json', responsesArtifact: 'responses.contract.json',
    exchangeArtifact: 'http-exchange.json'
  }, null, 2));
  fs.writeSync(process.stdout.fd,
    `SCRUM412_E2E_PASS status=200 rows=${actual.length} invalid=400 unrelated=404 unauthenticated=${unauthenticatedResponse.statusCode}\n`);

  // Node 24 conserva un recurso HTTP abierto en este probe live. El cierre se
  // programa solo después de completar todas las aserciones y persistir evidencia.
  setTimeout(() => process.exit(0), 250);
});
