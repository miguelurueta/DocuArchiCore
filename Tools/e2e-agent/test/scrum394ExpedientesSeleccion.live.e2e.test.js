const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');
const { assertDetailAgainstSql } = require('../src/scrum429ExpedienteDetail');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM394_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';

function readConnectionString(alias) {
  if (process.env.SCRUM394_MYSQL_CONNECTION_STRING) return process.env.SCRUM394_MYSQL_CONNECTION_STRING;
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

const CONNECTION_STRING = readConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(CONNECTION_STRING);

function queryRows(sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: {
      ...process.env,
      SCRUM307_MYSQL_CONNECTION_STRING: CONNECTION_STRING,
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM394_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
    },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

// Typed HEX transport reused from the lifecycle runner: preserves null, date and text.
function queryDetailRows(sql) {
  assert.ok(/^SELECT\s/i.test(sql) && !sql.includes(';'), 'comprobación de detalle solo SELECT');
  const output = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1'), '-OutputFormat', 'JsonHex'], {
    input: sql, encoding: 'utf8', windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'],
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: CONNECTION_STRING,
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM394_MYSQL_COMMAND_TIMEOUT_SECONDS || '60' }
  }).trim();
  return output ? output.split(/\r?\n/).map(line => JSON.parse(Buffer.from(line, 'hex').toString('utf8'))) : [];
}

function sqlString(value) {
  return String(value ?? '').replace(/'/g, "''");
}

function discoverExpediente(searchText) {
  const normalized = String(searchText ?? '').trim();
  const filter = normalized
    ? `AND (CODIGO_UNICO LIKE '%${sqlString(normalized)}%'
         OR ALEAS_EXPEDIENTE LIKE '%${sqlString(normalized)}%'
         OR NOMBRE_PERSONA_EXPEDIENTE LIKE '%${sqlString(normalized)}%'
         OR IDENTIFICACION_PERSONA_EXPEDIENTE LIKE '%${sqlString(normalized)}%'
         OR NOMBRE_RESPONSABLE_EXPEDIENTE LIKE '%${sqlString(normalized)}%'
         OR IDENFICACION_RESPONSABLE_EXPEDIENTE LIKE '%${sqlString(normalized)}%')`
    : '';
  const rows = queryRows(`
    SELECT ID_EXPEDIENTE, CODIGO_UNICO, COALESCE(ALEAS_EXPEDIENTE, ''),
           COALESCE(NOMBRE_RESPONSABLE_EXPEDIENTE, '')
    FROM expediente_archivo
    WHERE ID_EXPEDIENTE > 0
      AND CODIGO_UNICO IS NOT NULL
      AND TRIM(CODIGO_UNICO) <> ''
      ${filter}
    ORDER BY ID_EXPEDIENTE DESC
    LIMIT 1
  `);
  assert.ok(rows.length > 0, `debe existir un expediente real consultable para '${normalized || 'cualquier valor'}'`);
  return {
    idExpediente: Number(rows[0][0]),
    codigoUnico: rows[0][1],
    aliasExpediente: rows[0][2],
    nombreResponsable: rows[0][3],
    searchText: normalized || rows[0][1]
  };
}

function config() {
  const cfg = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  cfg.baseUrl = process.env.E2E_BASE_URL || cfg.baseUrl;
  cfg.auth = { ...(cfg.auth || {}), body: { ...(cfg.auth?.body || {}) } };
  if (process.env.E2E_USER) cfg.auth.body.User = process.env.E2E_USER;
  if (process.env.E2E_PASSWORD) cfg.auth.body.Password = process.env.E2E_PASSWORD;
  cfg.probe = { ...(cfg.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000) };
  return cfg;
}

function first(object, names) {
  if (!object || typeof object !== 'object') return undefined;
  const key = Object.keys(object).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? object[key] : undefined;
}

function dataOf(payload) { return first(payload, ['data']) ?? null; }
function successOf(payload) { return first(payload, ['success']); }

async function request(client, cfg, token, method, route, data) {
  const headers = { Accept: 'application/json' };
  if (token) headers.Authorization = `Bearer ${token}`;
  if (data !== undefined) headers['Content-Type'] = 'application/json';
  return client.request({ method, url: joinUrl(cfg.baseUrl, route), headers, data });
}

function summary(response) {
  return {
    statusCode: response.statusCode,
    success: successOf(response.data),
    requestId: first(first(response.data, ['meta']), ['requestId']),
    message: first(response.data, ['message'])
  };
}

function writeEvidence(evidence) {
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-394-expedientes-seleccion-live');
  fs.mkdirSync(dir, { recursive: true });
  const file = path.join(dir, 'summary.json');
  fs.writeFileSync(file, JSON.stringify({ executedAtUtc: new Date().toISOString(), ...evidence }, null, 2));
  return file;
}

test('SCRUM-394 E2E real consulta y valida seleccion de expediente', {
  skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM394_LIVE_E2E=1 y configure credenciales/DB reales'
}, async () => {
  const cfg = config();
  const authBody = cfg.auth?.body || {};
  const configuredUser = authBody.User ?? authBody.user ?? authBody.Usuario ?? authBody.usuario;
  const configuredPassword = authBody.Password ?? authBody.password ?? authBody.Clave ?? authBody.clave;
  const missing = [];
  if (!configuredUser) missing.push('auth.body.User in config.local.json or E2E_USER');
  if (!configuredPassword) missing.push('auth.body.Password in config.local.json or E2E_PASSWORD');
  if (!HAS_DB) missing.push('SCRUM394_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E requirements: ${missing.join(', ')}`);

  const client = createHttpClient(cfg);
  const expediente = discoverExpediente(process.env.SCRUM394_SEARCH_TEXT);
  const evidence = { status: 'failed', baseUrl: cfg.baseUrl, fixture: { idExpediente: expediente.idExpediente }, assertions: {} };

  try {
    const auth = process.env.E2E_BEARER_TOKEN ? { token: process.env.E2E_BEARER_TOKEN } : await login(cfg, client);
    assert.ok(auth.token, 'login real debe retornar JWT');

    const search = await request(client, cfg, auth.token, 'POST', '/api/gestion-expedientes/search', {
      texto: expediente.searchText, limit: 20, offset: 0, soloActivos: true, incluirCerrados: false
    });
    assert.equal(search.statusCode, 200, JSON.stringify(search.data));
    assert.equal(successOf(search.data), true);
    const searchData = dataOf(search.data);
    const items = first(searchData, ['items']);
    assert.ok(Array.isArray(items) && items.length > 0, 'busqueda por codigo real retorna resultados');
    assert.ok(items.some((item) => Number(first(item, ['idExpediente'])) === expediente.idExpediente));
    for (const item of items) {
      const idExpediente = Number(first(item, ['idExpediente']));
      assert.equal(Number(first(item, ['id'])), idExpediente, 'id UI conserva idExpediente');
      assert.equal(first(item, ['value']), String(idExpediente), 'value UI es el id unico serializado');
      assert.equal(typeof first(item, ['label']), 'string', 'label UI es texto');
      assert.ok(first(item, ['label']).trim().length > 0, 'label UI no es vacio');
      assert.equal(first(item, ['disabled']), !Boolean(first(item, ['seleccionable'])), 'disabled refleja seleccionable');
    }

    const textCandidate = expediente.aliasExpediente || expediente.nombreResponsable;
    let textSearch = null;
    if (textCandidate.trim()) {
      textSearch = await request(client, cfg, auth.token, 'POST', '/api/gestion-expedientes/search', {
        texto: textCandidate.slice(0, 8), limit: 20, offset: 0, soloActivos: false, incluirCerrados: true
      });
      assert.equal(textSearch.statusCode, 200, JSON.stringify(textSearch.data));
      assert.ok((first(dataOf(textSearch.data), ['items']) || []).length > 0);
    }

    const detail = await request(client, cfg, auth.token, 'GET', `/api/gestion-expedientes/${expediente.idExpediente}`);
    assert.equal(detail.statusCode, 200, JSON.stringify(detail.data));
    assert.equal(Number(first(dataOf(detail.data), ['idExpediente'])), expediente.idExpediente);
    assert.equal(first(dataOf(detail.data), ['codigoUnico']), expediente.codigoUnico);
    evidence.assertions.detailFields = assertDetailAgainstSql(dataOf(detail.data), queryDetailRows, expediente.idExpediente);
    assert.equal(JSON.stringify(detail.data).toLowerCase().includes('xml'), false, 'detalle no expone XML de indice');

    const selection = await request(client, cfg, auth.token, 'POST', `/api/gestion-expedientes/${expediente.idExpediente}/validar-seleccion`, {
      moduloOrigen: 'RADICACION', operacion: 'RELACIONAR_EXPEDIENTE'
    });
    assert.equal(selection.statusCode, 200, JSON.stringify(selection.data));
    assert.equal(typeof first(dataOf(selection.data), ['seleccionable']), 'boolean');

    const invalidModule = await request(client, cfg, auth.token, 'POST', `/api/gestion-expedientes/${expediente.idExpediente}/validar-seleccion`, {
      moduloOrigen: 'NO_PERMITIDO', operacion: 'RELACIONAR_EXPEDIENTE'
    });
    assert.equal(invalidModule.statusCode, 400, JSON.stringify(invalidModule.data));
    assert.equal(successOf(invalidModule.data), false);

    const capabilities = await request(client, cfg, auth.token, 'GET', '/api/gestion-expedientes/capabilities');
    assert.equal(capabilities.statusCode, 200, JSON.stringify(capabilities.data));
    assert.equal(typeof first(dataOf(capabilities.data), ['puedeConsultar']), 'boolean');

    const unauthenticated = await request(client, cfg, null, 'GET', `/api/gestion-expedientes/${expediente.idExpediente}`);
    assert.ok([401, 403].includes(unauthenticated.statusCode), `sin token debe retornar 401/403, obtuvo ${unauthenticated.statusCode}`);

    const legacy = await request(client, cfg, auth.token, 'POST', '/api/PlantillaRadicado/solicitaAutoCompleteTokenExpedienteRadicado', {
      TextoBuscado: expediente.codigoUnico
    });
    assert.notEqual(legacy.statusCode, 500, JSON.stringify(legacy.data));

    evidence.status = 'passed';
    evidence.requests = {
      searchByCode: summary(search), searchByText: textSearch ? summary(textSearch) : { skipped: 'fixture without alias/responsable' },
      detail: summary(detail), selection: summary(selection), invalidModule: summary(invalidModule),
      capabilities: summary(capabilities), unauthenticated: summary(unauthenticated), legacy: summary(legacy)
    };
    evidence.assertions = {
      realDatabaseFixture: true, normalizedContract: true, uiControlContract: true, noIndexXml: true,
      selectionRadicacion: true, invalidModuleRejected: true, unauthenticatedRejected: true,
      legacyEndpointNotBroken: true
    };
    assert.ok(fs.existsSync(writeEvidence(evidence)));
  } catch (error) {
    evidence.error = { name: error?.name, message: error?.message };
    writeEvidence(evidence);
    throw error;
  }
});
