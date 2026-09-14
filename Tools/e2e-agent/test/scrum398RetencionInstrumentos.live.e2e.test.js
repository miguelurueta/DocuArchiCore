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
const fechaBase = process.env.SCRUM398_FECHA_BASE || '2024-02-29';
const defaultAlias = process.env.E2E_DEFAULT_ALIAS || 'DA';

function required(name, value) {
  assert.ok(value, `Precondición E2E faltante: ${name}`);
  return value;
}

function readConnectionString() {
  if (process.env.SCRUM398_MYSQL_CONNECTION_STRING) return process.env.SCRUM398_MYSQL_CONNECTION_STRING;
  const apiRoot = process.env.SCRUM398_API_ROOT || path.join(repoRoot, '..', 'DocuArchi.Api');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
    if (!fs.existsSync(file)) continue;
    const pattern = new RegExp(`"MySqlConnection_${defaultAlias}"\\s*:\\s*"([^"]+)"`);
    const match = fs.readFileSync(file, 'utf8').match(pattern);
    if (match?.[1]) return match[1];
  }
  return '';
}

function queryRows(sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', readConnectionString()) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function appResponse(response) {
  assert.notEqual(response.statusCode, 0, response.error || 'La API no respondió');
  assert.notEqual(response.statusCode, 500, `unexpected_500: ${JSON.stringify(response.data)}`);
  assert.equal(typeof first(response.data, ['success']), 'boolean', 'falta success en AppResponses');
  assert.ok(first(response.data, ['meta']), 'falta meta en AppResponses');
  return response.data;
}

function errorContract(response, status, code) {
  assert.equal(response.statusCode, status, JSON.stringify(response.data));
  const payload = appResponse(response);
  const meta = first(payload, ['meta']);
  const error = required(`errors[0] para ${code}`, first(payload, ['errors'])?.[0]);
  assert.equal(first(error, ['code']), code);
  assert.ok(first(error, ['userMessage']), 'falta UserMessage');
  assert.ok(first(meta, ['status']), 'falta metaStatus');
  assert.ok(first(meta, ['requestId']), 'falta requestId');
  return { statusCode: status, code, metaStatus: first(meta, ['status']), requestId: first(meta, ['requestId']), durationMs: response.durationMs };
}

function addYears(dateText, years) {
  const [year, month, day] = dateText.split('-').map(Number);
  const lastDay = new Date(Date.UTC(year + years, month, 0)).getUTCDate();
  return `${year + years}-${String(month).padStart(2, '0')}-${String(Math.min(day, lastDay)).padStart(2, '0')}`;
}

function dateOnly(value) { return String(value).slice(0, 10); }

function loadLiveConfig() {
  required('E2E_USER', process.env.E2E_USER);
  required('E2E_PASSWORD', process.env.E2E_PASSWORD);
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const configPath = process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json');
  const loaded = loadConfig(configPath);
  loaded.baseUrl = process.env.E2E_BASE_URL || loaded.baseUrl;
  loaded.probe.timeoutMs = Number(process.env.E2E_TIMEOUT_MS || 60000);
  return loaded.authProfiles?.instrumentosManager ? configForAuthProfile(loaded, 'instrumentosManager') : loaded;
}

async function get(client, config, token, route, correlationId) {
  const headers = { Accept: 'application/json', 'X-Correlation-ID': correlationId };
  if (token) headers.Authorization = `Bearer ${token}`;
  return client.request({ method: 'GET', url: joinUrl(config.baseUrl, route), headers });
}

function discoverFixtures() {
  const trd = queryRows(`SELECT i.id_instrumento, s.Id_Series, s.Tiempo_Ret_Arch_Gestion, s.Tiempo_Ret_Arch_Central FROM ra_registro_instrumento_archivistico i INNER JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento WHERE i.Estado_instrumento=1 AND i.id_tipo_instrumento=1 AND s.Estado_Serie=1 AND COALESCE(s.Tiempo_Ret_Arch_Gestion,0)>0 ORDER BY i.id_instrumento,s.Id_Series LIMIT 1`)[0];
  const tvd = queryRows(`SELECT i.id_instrumento, s.Id_Series, ss.Id_SubSeries, ss.TIEMPO_RET_ARCH_GESTION, ss.TIEMPO_RET_ARCH_CENTRAL FROM ra_registro_instrumento_archivistico i INNER JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento INNER JOIN subseries_documentales ss ON ss.Series_Documentales_Id_Series=s.Id_Series AND ss.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento WHERE i.Estado_instrumento=1 AND i.id_tipo_instrumento=2 AND s.Estado_Serie=1 AND ss.Estado_SubSerie=1 AND COALESCE(ss.TIEMPO_RET_ARCH_CENTRAL,0)>0 ORDER BY i.id_instrumento,s.Id_Series,ss.Id_SubSeries LIMIT 1`)[0];
  const missing = queryRows(`SELECT i.id_instrumento, i.id_tipo_instrumento, s.Id_Series FROM ra_registro_instrumento_archivistico i INNER JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento WHERE i.Estado_instrumento=1 AND ((i.id_tipo_instrumento=1 AND COALESCE(s.Tiempo_Ret_Arch_Gestion,0)<=0) OR (i.id_tipo_instrumento=2 AND COALESCE(s.Tiempo_Ret_Arch_Central,0)<=0)) ORDER BY i.id_instrumento,s.Id_Series LIMIT 1`)[0];
  required('caso TRD configurado', trd);
  required('caso TVD configurado', tvd);
  required('caso real sin tiempo obligatorio configurado', missing);
  const missingSeries = Number(queryRows('SELECT COALESCE(MAX(Id_Series),0)+1000 FROM series_documentales')[0][0]);
  return {
    trd: { instrument: Number(trd[0]), series: Number(trd[1]), management: Number(trd[2]), central: Number(trd[3]) },
    tvd: { instrument: Number(tvd[0]), series: Number(tvd[1]), subseries: Number(tvd[2]), management: Number(tvd[3]), central: Number(tvd[4]) },
    missing: { instrument: Number(missing[0]), type: Number(missing[1]), series: Number(missing[2]) },
    missingSeries
  };
}

function writeEvidence(evidence) {
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-398-retencion-live');
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, 'summary.json'), JSON.stringify(evidence, null, 2));
  const escapeHtml = (value) => String(value ?? '').replace(/[&<>"']/g, (character) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[character]);
  const rows = evidence.scenarios.map((x) => `<tr><td>${escapeHtml(x.name)}</td><td>${escapeHtml(x.statusCode)}</td><td>${escapeHtml(x.requestId)}</td><td>${escapeHtml(x.durationMs)}</td></tr>`).join('');
  fs.writeFileSync(path.join(dir, 'report.html'), `<!doctype html><html><head><meta charset="utf-8"><title>SCRUM-398 E2E</title></head><body><h1>SCRUM-398 E2E: ${evidence.status}</h1><table><tr><th>Escenario</th><th>HTTP</th><th>RequestId</th><th>ms</th></tr>${rows}</table></body></html>`);
}

test('SCRUM-398 E2E vivo valida retención TRD/TVD y errores funcionales', async () => {
  const config = loadLiveConfig();
  const client = createHttpClient(config);
  const fixtures = discoverFixtures();
  const evidence = { schemaVersion: 1, executedAtUtc: new Date().toISOString(), status: 'failed', baseUrl: config.baseUrl, fechaBase, scenarios: [] };
  try {
    const auth = await login(config, client);
    const cases = [['TRD', fixtures.trd], ['TVD', fixtures.tvd]];
    for (const [type, fixture] of cases) {
      const correlation = `scrum398-${type.toLowerCase()}-${Date.now()}`;
      const subseriesQuery = fixture.subseries ? `&idSubSerie=${fixture.subseries}` : '';
      const response = await get(client, config, auth.token, `/api/instrumentos-archivisticos/${fixture.instrument}/retencion?idSerie=${fixture.series}${subseriesQuery}&fechaBase=${fechaBase}`, correlation);
      assert.equal(response.statusCode, 200, JSON.stringify(response.data));
      const payload = appResponse(response);
      const data = first(payload, ['data']);
      assert.equal(first(data, ['tipoInstrumento']), type);
      if (type === 'TRD') {
        const expectedManagement = addYears(fechaBase, fixture.management);
        assert.equal(dateOnly(first(data, ['fechaRetencionGestion'])), expectedManagement);
        assert.equal(dateOnly(first(data, ['fechaRetencionCentral'])), fixture.central > 0 ? addYears(expectedManagement, fixture.central) : 'null');
      } else {
        assert.equal(first(data, ['fechaRetencionGestion']), null);
        assert.equal(dateOnly(first(data, ['fechaRetencionCentral'])), addYears(fechaBase, fixture.central));
      }
      const requestId = first(first(payload, ['meta']), ['requestId']);
      assert.equal(requestId, correlation);
      assert.equal(response.headers['x-correlation-id'], correlation);
      evidence.scenarios.push({
        name: type,
        statusCode: 200,
        requestId,
        durationMs: response.durationMs,
        input: { idInstrumento: fixture.instrument, idSerie: fixture.series, idSubSerie: fixture.subseries || null, fechaBase },
        configuration: { yearsManagement: fixture.management, yearsCentral: fixture.central },
        output: {
          tipoInstrumento: first(data, ['tipoInstrumento']),
          fechaBase: dateOnly(first(data, ['fechaBase'])),
          fechaRetencionGestion: first(data, ['fechaRetencionGestion']) ? dateOnly(first(data, ['fechaRetencionGestion'])) : null,
          fechaRetencionCentral: first(data, ['fechaRetencionCentral']) ? dateOnly(first(data, ['fechaRetencionCentral'])) : null,
          warnings: first(data, ['warnings'])
        }
      });
    }

    const missingResponse = await get(client, config, auth.token, `/api/instrumentos-archivisticos/${fixtures.missing.instrument}/retencion?idSerie=${fixtures.missing.series}&fechaBase=${fechaBase}`, `scrum398-missing-${Date.now()}`);
    assert.equal(missingResponse.statusCode, 200, JSON.stringify(missingResponse.data));
    const missingPayload = appResponse(missingResponse);
    const missingData = first(missingPayload, ['data']);
    assert.equal(first(missingData, ['fechaRetencionGestion']), null);
    assert.equal(first(missingData, ['fechaRetencionCentral']), null);
    assert.ok(first(missingData, ['warnings']).includes('INSTRUMENTO_RETENCION_NOT_CONFIGURED'));
    evidence.scenarios.push({
      name: 'missing-configuration', statusCode: 200,
      requestId: first(first(missingPayload, ['meta']), ['requestId']), durationMs: missingResponse.durationMs,
      input: { idInstrumento: fixtures.missing.instrument, idSerie: fixtures.missing.series, idSubSerie: null, fechaBase },
      output: {
        tipoInstrumento: first(missingData, ['tipoInstrumento']),
        fechaRetencionGestion: first(missingData, ['fechaRetencionGestion']),
        fechaRetencionCentral: first(missingData, ['fechaRetencionCentral']),
        warnings: first(missingData, ['warnings'])
      }
    });

    const invalid = await get(client, config, auth.token, `/api/instrumentos-archivisticos/${fixtures.trd.instrument}/retencion?idSerie=${fixtures.trd.series}&fechaBase=15/01/2024`, `scrum398-invalid-${Date.now()}`);
    evidence.scenarios.push({ name: 'invalid-date', ...errorContract(invalid, 400, 'INSTRUMENTO_FECHA_BASE_INVALID') });
    const absent = await get(client, config, auth.token, `/api/instrumentos-archivisticos/${fixtures.trd.instrument}/retencion?idSerie=${fixtures.missingSeries}&fechaBase=${fechaBase}`, `scrum398-absent-${Date.now()}`);
    evidence.scenarios.push({ name: 'missing-series', ...errorContract(absent, 404, 'INSTRUMENTO_SERIE_NOT_FOUND') });
    const anonymous = await get(client, config, null, `/api/instrumentos-archivisticos/${fixtures.trd.instrument}/retencion?idSerie=${fixtures.trd.series}&fechaBase=${fechaBase}`, `scrum398-anon-${Date.now()}`);
    assert.equal(anonymous.statusCode, 401);
    evidence.scenarios.push({ name: 'anonymous', statusCode: 401, requestId: null, durationMs: anonymous.durationMs });
    evidence.status = 'passed';
  } finally {
    writeEvidence(evidence);
  }
});
