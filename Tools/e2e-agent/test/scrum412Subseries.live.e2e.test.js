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
  const expected = sql(`SELECT Id_SubSeries,
      CASE WHEN TRIM(COALESCE(Codigo_Arbitrario, '')) = '' THEN CAST(Consecutivo_Subserie AS CHAR) ELSE TRIM(Codigo_Arbitrario) END,
      COALESCE(Nombre_Subserie, ''), Series_Documentales_Id_Series,
      Ra_registro_instrumento_archivistico_id_instrumento,
      CASE WHEN Estado_SubSerie = 1 AND Estado_Publico_Sub_Serie = 1 THEN 1 ELSE 0 END
    FROM subseries_documentales
    WHERE Ra_registro_instrumento_archivistico_id_instrumento = ${idInstrumento}
      AND Series_Documentales_Id_Series = ${idSerie}
    ORDER BY Consecutivo_Subserie, Id_SubSeries`).map((row) => ({
      idSubSerie: Number(row[0]), codigoSubSerie: String(row[1]), nombreSubSerie: String(row[2]),
      idSerie: Number(row[3]), idInstrumento: Number(row[4]), seleccionable: Number(row[5]) === 1
    }));
  assert.deepEqual(actual, expected);

  assert.equal((await get(client, cfg, auth.token,
    `/api/instrumentos-archivisticos/0/series/${idSerie}/subseries`)).statusCode, 400);
  const unrelated = sql(`SELECT Id_Series FROM series_documentales
    WHERE Ra_registro_instrumento_archivistico_id_instrumento <> ${idInstrumento} LIMIT 1`);
  assert.equal(unrelated.length, 1);
  assert.equal((await get(client, cfg, auth.token,
    `/api/instrumentos-archivisticos/${idInstrumento}/series/${Number(unrelated[0][0])}/subseries`)).statusCode, 404);
  assert.ok([401, 403].includes((await get(client, cfg, null, route)).statusCode));

  const report = path.resolve(__dirname, '..', 'reports', 'scrum-412-subseries-live');
  fs.mkdirSync(report, { recursive: true });
  fs.writeFileSync(path.join(report, 'summary.json'), JSON.stringify({
    status: 'passed', executedAtUtc: new Date().toISOString(), idInstrumento, idSerie,
    rowCount: actual.length, invalidStatus: 400, unrelatedStatus: 404
  }, null, 2));
});
