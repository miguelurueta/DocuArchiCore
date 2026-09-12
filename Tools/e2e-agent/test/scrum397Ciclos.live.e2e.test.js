const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM397_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';

function readConnectionString() {
  if (process.env.SCRUM397_MYSQL_CONNECTION_STRING) return process.env.SCRUM397_MYSQL_CONNECTION_STRING;
  const apiRoot = process.env.SCRUM397_API_ROOT || path.join(repoRoot, '..', 'DocuArchi.Api');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${DEFAULT_ALIAS}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

const CONNECTION_STRING = readConnectionString();

function queryRows(sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: CONNECTION_STRING },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function normalize(payload) {
  const rows = first(payload, ['data']);
  assert.ok(Array.isArray(rows), 'data debe ser una colección');
  return rows.map((row) => ({
    idCiclo: Number(first(row, ['idCiclo'])),
    nombreCiclo: String(first(row, ['nombreCiclo'])),
    idInstrumento: Number(first(row, ['idInstrumento'])),
    idTipoInstrumento: Number(first(row, ['idTipoInstrumento'])),
    tipoInstrumento: String(first(row, ['tipoInstrumento']))
  })).sort((a, b) => a.idCiclo - b.idCiclo);
}

function expected(idInstrumento, idTipoInstrumento, tipoInstrumento) {
  return queryRows(`SELECT Id_tipos_ciclo_archivo, COALESCE(Nombre_Tipo_ciclo_archivo, '') FROM ra_de_tipos_ciclos_archivo WHERE estado_ciclo_archivo = ${idTipoInstrumento} ORDER BY Id_tipos_ciclo_archivo`)
    .map((row) => ({
      idCiclo: Number(row[0]), nombreCiclo: String(row[1]), idInstrumento,
      idTipoInstrumento, tipoInstrumento
    }));
}

function config() {
  const loaded = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  loaded.baseUrl = process.env.E2E_BASE_URL || loaded.baseUrl;
  loaded.probe.timeoutMs = Number(process.env.E2E_TIMEOUT_MS || 60000);
  return configForAuthProfile(loaded, 'instrumentosManager');
}

async function request(client, cfg, token, route) {
  return client.request({
    method: 'GET', url: joinUrl(cfg.baseUrl, route),
    headers: token ? { Accept: 'application/json', Authorization: `Bearer ${token}` } : { Accept: 'application/json' }
  });
}

function writeEvidence(evidence) {
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-397-ciclos-live');
  fs.mkdirSync(dir, { recursive: true });
  const file = path.join(dir, 'summary.json');
  fs.writeFileSync(file, JSON.stringify({ executedAtUtc: new Date().toISOString(), ...evidence }, null, 2));
  return file;
}

test('SCRUM-397 E2E real compara ciclos TRD/TVD con MySQL y valida errores', {
  skip: RUN_LIVE && CONNECTION_STRING ? false : 'set RUN_SCRUM397_LIVE_E2E=1 y configure credenciales/DB reales'
}, async () => {
  const cfg = config();
  const client = createHttpClient(cfg);
  const evidence = { status: 'failed', baseUrl: cfg.baseUrl };
  let temporaryInstrument;
  try {
    const auth = await login(cfg, client);
    const instruments = queryRows('SELECT id_instrumento, id_tipo_instrumento, COALESCE(nombre_instrumento, \'\') FROM ra_registro_instrumento_archivistico WHERE Estado_instrumento = 1 AND id_tipo_instrumento IN (1,2) ORDER BY id_instrumento');
    const checks = [];
    for (const [idTipo, tipo] of [[1, 'TRD'], [2, 'TVD']]) {
      const candidate = instruments.find((row) => Number(row[1]) === idTipo);
      assert.ok(candidate, `falta instrumento real ${tipo}`);
      const idInstrumento = Number(candidate[0]);
      const response = await request(client, cfg, auth.token, `/api/instrumentos-archivisticos/${idInstrumento}/ciclos`);
      assert.equal(response.statusCode, 200, JSON.stringify(response.data));
      const actual = normalize(response.data);
      const expectedRows = expected(idInstrumento, idTipo, tipo);
      assert.deepEqual(actual, expectedRows, `${tipo}: la API debe coincidir exactamente con MySQL`);
      checks.push({ tipoInstrumento: tipo, idInstrumento, idTipoInstrumento: idTipo, rowCount: actual.length, rows: actual });
    }

    const fixture = instruments.at(-1);
    assert.ok(fixture, 'se requiere instrumento reversible para validar colección vacía');
    temporaryInstrument = { idInstrumento: Number(fixture[0]), originalType: Number(fixture[1]), temporaryType: 999999 };
    queryRows(`UPDATE ra_registro_instrumento_archivistico SET id_tipo_instrumento = ${temporaryInstrument.temporaryType} WHERE id_instrumento = ${temporaryInstrument.idInstrumento} AND id_tipo_instrumento = ${temporaryInstrument.originalType}`);
    const changed = queryRows(`SELECT id_tipo_instrumento FROM ra_registro_instrumento_archivistico WHERE id_instrumento = ${temporaryInstrument.idInstrumento}`);
    assert.equal(Number(changed[0][0]), temporaryInstrument.temporaryType, 'no se confirmó el fixture temporal');
    const empty = await request(client, cfg, auth.token, `/api/instrumentos-archivisticos/${temporaryInstrument.idInstrumento}/ciclos`);
    assert.equal(empty.statusCode, 200);
    assert.deepEqual(normalize(empty.data), []);

    const invalid = await request(client, cfg, auth.token, '/api/instrumentos-archivisticos/0/ciclos');
    assert.equal(invalid.statusCode, 400);
    const missingId = Number(queryRows('SELECT COALESCE(MAX(id_instrumento), 0) + 1000 FROM ra_registro_instrumento_archivistico')[0][0]);
    const missing = await request(client, cfg, auth.token, `/api/instrumentos-archivisticos/${missingId}/ciclos`);
    assert.equal(missing.statusCode, 404);
    const unauthenticated = await request(client, cfg, null, `/api/instrumentos-archivisticos/${checks[0].idInstrumento}/ciclos`);
    assert.equal(unauthenticated.statusCode, 401);

    evidence.status = 'passed';
    evidence.fixture = { emptyInstrumentId: temporaryInstrument.idInstrumento, temporaryType: temporaryInstrument.temporaryType, restored: false };
    evidence.checks = { instruments: checks, empty: { statusCode: 200, rows: [] }, invalid: 400, missing: 404, unauthenticated: 401 };
  } catch (error) {
    evidence.error = { name: error?.name, message: error?.message };
    throw error;
  } finally {
    if (temporaryInstrument) {
      queryRows(`UPDATE ra_registro_instrumento_archivistico SET id_tipo_instrumento = ${temporaryInstrument.originalType} WHERE id_instrumento = ${temporaryInstrument.idInstrumento} AND id_tipo_instrumento = ${temporaryInstrument.temporaryType}`);
      const restored = queryRows(`SELECT id_tipo_instrumento FROM ra_registro_instrumento_archivistico WHERE id_instrumento = ${temporaryInstrument.idInstrumento}`);
      assert.equal(Number(restored[0][0]), temporaryInstrument.originalType, 'no se restauró el instrumento temporal');
      if (evidence.fixture) evidence.fixture.restored = true;
    }
    writeEvidence(evidence);
  }
});
