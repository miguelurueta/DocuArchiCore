const assert = require('node:assert/strict');
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { discoverConsultaPreviaScenario, identifier, literal } = require('../src/consultaPreviaDocumentalScenario.cjs');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM406_LIVE_E2E === '1';
const ID_PLANTILLA = Number(process.env.SCRUM406_ID_PLANTILLA || 0);
const NOMBRE_CANONICO = process.env.SCRUM406_NOMBRE_CANONICO || 'radicado';
const TEXTO = process.env.SCRUM406_TEXTO || '';
const TIPO = process.env.SCRUM406_TIPO || '';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM406_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const READY = RUN_LIVE && Boolean(process.env.E2E_USER) && Boolean(process.env.E2E_PASSWORD) && HAS_DB;
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-406-autocomplete-consulta-previa');

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(filePath)) continue;
    const text = fs.readFileSync(filePath, 'utf8');
    const match = text.match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

function rows(sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: {
      ...process.env,
      SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM406_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM406_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
    },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function discoverScenario() {
  const scenario = discoverConsultaPreviaScenario(rows, {
    idPlantilla: ID_PLANTILLA || undefined,
    tipo: TIPO || undefined
  });
  return { ...scenario, nombreCanonico: NOMBRE_CANONICO,
    texto: TEXTO || scenario.radicado,
    expectedValue: !TEXTO && NOMBRE_CANONICO === 'radicado' ? scenario.radicado : undefined };
}

function firstValue(object, names) {
  if (!object || typeof object !== 'object') return undefined;
  const key = Object.keys(object).find((candidate) =>
    names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? object[key] : undefined;
}

function loadLiveConfig() {
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe = { ...(config.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000) };
  return config;
}

async function request(config, client, token, method, url, data) {
  return client.request({
    method,
    url: joinUrl(config.baseUrl, url),
    headers: { Authorization: `Bearer ${token}`, Accept: 'application/json' },
    data
  });
}

function safeEvidence(response) {
  const errors = firstValue(response.data, ['errors', 'Errors']);
  return {
    statusCode: response.statusCode,
    success: firstValue(response.data, ['success', 'Success']),
    metaStatus: firstValue(firstValue(response.data, ['meta', 'Meta']), ['status', 'Status']),
    errorCodes: Array.isArray(errors)
      ? errors.map((error) => firstValue(error, ['code', 'Code'])).filter(Boolean)
      : []
  };
}

test('SCRUM-406 E2E live estructura -> autocomplete -> query', {
  skip: READY ? false : 'requiere RUN_SCRUM406_LIVE_E2E=1, credenciales y base real'
}, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD']
    .filter((name) => !process.env[name]);
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const config = loadLiveConfig();
  const authClient = createHttpClient(config);
  const auth = await login(config, authClient);
  const client = createHttpClient({ ...config, token: auth.token });

  const estructuraUrl = `/api/radicacion/consulta-previa/plantillas/${scenario.idPlantilla}/estructura?tipo=${encodeURIComponent(scenario.tipo)}`;
  const estructura = await request(config, client, auth.token, 'GET', estructuraUrl);
  assert.equal(estructura.statusCode, 200, JSON.stringify(safeEvidence(estructura)));
  assert.equal(firstValue(estructura.data, ['success', 'Success']), true);
  const estructuraData = firstValue(estructura.data, ['data', 'Data']);
  const campos = firstValue(estructuraData, ['campos', 'Campos']);
  const campo = campos.find((item) =>
    String(firstValue(item, ['nombreCanonico', 'NombreCanonico'])).toLowerCase() === scenario.nombreCanonico.toLowerCase());
  assert.ok(campo, 'estructura debe publicar el campo solicitado');
  assert.equal(String(firstValue(campo, ['control', 'Control'])).toLowerCase(), 'autocomplete');
  assert.equal(firstValue(firstValue(campo, ['autocomplete', 'Autocomplete']), ['enabled', 'Enabled']), true);

  const autocompleteUrl = `/api/radicacion/consulta-previa/plantillas/${scenario.idPlantilla}/campos/${encodeURIComponent(scenario.nombreCanonico)}/autocomplete`;
  const autocomplete = await request(config, client, auth.token, 'POST', autocompleteUrl, {
    tipo: scenario.tipo,
    texto: scenario.texto,
    limite: 20,
    contexto: {}
  });
  assert.equal(autocomplete.statusCode, 200, JSON.stringify(safeEvidence(autocomplete)));
  assert.equal(firstValue(autocomplete.data, ['success', 'Success']), true);
  const autocompleteData = firstValue(autocomplete.data, ['data', 'Data']);
  const items = firstValue(autocompleteData, ['items', 'Items']);
  assert.ok(Array.isArray(items) && items.length > 0, 'se requiere al menos una sugerencia real controlada');
  const physicalColumn = scenario.nombreCanonico === 'radicado' ? 'Consecutivo_Rad' : firstValue(campo, ['NombreCampo']);
  const expression = 'CAST(' + identifier(physicalColumn) + ' AS CHAR)';
  const expected = rows('SELECT DISTINCT ' + expression + ' FROM ' + identifier(scenario.table)
    + ' WHERE System_Plantilla_Radicado_id_Plantilla = ' + scenario.idPlantilla
    + ' AND ' + expression + ' LIKE ' + literal('%' + scenario.texto.trim() + '%')
    + " AND LTRIM(RTRIM(" + expression + ")) <> '' ORDER BY 1 ASC LIMIT 21").map(r => String(r[0]).trim());
  assert.deepEqual(items.map(i => String(firstValue(i, ['Value']))), expected.slice(0, 20), 'sugerencias distintas y orden deben coincidir con SQL');
  assert.equal(firstValue(autocompleteData, ['HasMore']), expected.length > 20, 'HasMore debe coincidir con límite+1 SQL');
  const value = firstValue(items[0], ['value', 'Value']);
  const label = firstValue(items[0], ['label', 'Label']);
  assert.ok(value && label, 'cada sugerencia debe contener value y label');
  if (scenario.expectedValue) {
    assert.ok(items.some((item) => firstValue(item, ['value', 'Value']) === scenario.expectedValue),
      'autocomplete debe incluir el radicado usado para descubrir el escenario');
  }

  const query = await request(config, client, auth.token, 'POST', '/api/radicacion/consulta-previa/query', {
    idPlantilla: scenario.idPlantilla,
    tipo: scenario.tipo,
    filtros: [{ nombreCanonico: scenario.nombreCanonico, operador: 'contains', valor: value }],
    page: 1,
    pageSize: 25,
    sortField: 'radicado',
    sortDir: 'desc'
  });
  assert.equal(query.statusCode, 200, JSON.stringify(safeEvidence(query)));
  assert.equal(firstValue(query.data, ['success', 'Success']), true);
  const sqlTotal = Number(rows('SELECT COUNT(*) FROM ' + identifier(scenario.table)
    + ' WHERE System_Plantilla_Radicado_id_Plantilla = ' + scenario.idPlantilla
    + ' AND ' + expression + ' LIKE ' + literal('%' + value + '%'))[0]?.[0]);
  assert.equal(Number(firstValue(firstValue(firstValue(query.data, ['data']), ['Pagination']), ['Total'])), sqlTotal,
    'aplicar la sugerencia conserva el alcance SQL de la plantilla');

  fs.mkdirSync(reportDir, { recursive: true });
  const evidencePath = path.join(reportDir, `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`);
  fs.writeFileSync(evidencePath, JSON.stringify({
    ticket: 'SCRUM-406',
    idPlantilla: scenario.idPlantilla,
    nombreCanonico: scenario.nombreCanonico,
    tipo: scenario.tipo,
    scenarioSource: scenario.source,
    estructura: safeEvidence(estructura),
    autocomplete: { ...safeEvidence(autocomplete), itemCount: items.length },
    query: safeEvidence(query)
  }, null, 2));
  assert.ok(fs.existsSync(evidencePath));
});
