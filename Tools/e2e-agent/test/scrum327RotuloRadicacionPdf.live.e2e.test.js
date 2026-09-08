const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM327_ROTULO_LIVE_E2E === '1';
const RUN_CONCURRENCY = RUN_LIVE && process.env.SCRUM327_RUN_CONCURRENCY_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const DEFAULT_RADICADO = process.env.SCRUM327_CONSECUTIVO_RADICADO || '2200466700018';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB_ENV = Boolean(process.env.SCRUM327_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(filePath)) continue;
    const parsed = JSON.parse(stripJsonComments(fs.readFileSync(filePath, 'utf8')));
    const value = parsed?.ConnectionStrings?.[`MySqlConnection_${alias}`];
    if (value) return value;
  }
  return '';
}

function stripJsonComments(text) {
  return text
    .split(/\r?\n/)
    .map((line) => line.replace(/\s+\/\/.*$/, ''))
    .join('\n');
}

function query(sql) {
  return execFileSync(
    'powershell.exe',
    [
      '-NoProfile',
      '-ExecutionPolicy',
      'Bypass',
      '-File',
      path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
    ],
    {
      input: sql,
      encoding: 'utf8',
      env: {
        ...process.env,
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM327_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM327_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function scalar(sql) {
  const output = query(sql);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function sqlString(value) {
  return String(value ?? '').replace(/'/g, "''");
}

function decodeJwtPayload(token) {
  const [, payload] = String(token || '').split('.');
  assert.ok(payload, 'JWT debe contener payload');
  const normalized = payload.replace(/-/g, '+').replace(/_/g, '/');
  const json = Buffer.from(normalized, 'base64').toString('utf8');
  return JSON.parse(json);
}

function resolveUsuarioGestionId(token) {
  const payload = decodeJwtPayload(token);
  const candidates = [
    payload.usuarioid,
    payload.UsuarioId,
    payload.nameid,
    payload.sub,
    payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']
  ];
  const value = candidates.find((candidate) => Number(candidate) > 0);
  assert.ok(Number(value) > 0, 'JWT debe incluir claim usuarioid numerico');
  return Number(value);
}

function resolveIdEstadoRadicado(token) {
  const explicitId = Number(process.env.SCRUM327_ID_ESTADO_RADICADO || 0);
  if (explicitId > 0) return explicitId;

  const explicitRadicadoId = Number(scalar(`
    SELECT id_estado_radicado
    FROM ra_rad_estados_modulo_radicacion
    WHERE consecutivo_radicado = '${sqlString(DEFAULT_RADICADO)}'
    ORDER BY id_estado_radicado DESC
    LIMIT 1
  `));
  if (explicitRadicadoId > 0) return explicitRadicadoId;

  const usuarioGestionId = resolveUsuarioGestionId(token);
  const usuarioRadicadorId = Number(scalar(`
    SELECT Relacion_Id_Usuario_Radicacion
    FROM remit_dest_interno
    WHERE id_Remit_Dest_Int = ${usuarioGestionId}
    LIMIT 1
  `));
  assert.ok(usuarioRadicadorId > 0, `usuario gestion ${usuarioGestionId} debe tener Relacion_Id_Usuario_Radicacion`);

  const id = Number(scalar(`
    SELECT er.id_estado_radicado
    FROM ra_rad_estados_modulo_radicacion er
    INNER JOIN plantilla_impresion_radicacion pir
      ON pir.System_Plantilla_Radicado_id_Plantilla = er.system_plantilla_radicado_id_Plantilla
     AND pir.Estado_Campo = 1
    INNER JOIN system_plantilla_radicado spr
      ON spr.id_Plantilla = er.system_plantilla_radicado_id_Plantilla
    WHERE er.id_usuario_radicado = ${usuarioRadicadorId}
      AND COALESCE(er.consecutivo_radicado, '') <> ''
      AND COALESCE(spr.Nombre_Plantilla_Radicado, '') <> ''
    GROUP BY er.id_estado_radicado
    ORDER BY er.id_estado_radicado DESC
    LIMIT 1
  `));
  assert.ok(id > 0, `debe existir id_estado_radicado real para usuario radicador ${usuarioRadicadorId} con plantilla de impresion`);
  return id;
}

function loadLiveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 60000)
  };
  return config;
}

function requireLiveEnvironment() {
  const missing = [];
  if (!process.env.E2E_USER) missing.push('E2E_USER');
  if (!process.env.E2E_PASSWORD) missing.push('E2E_PASSWORD');
  if (!HAS_DB_ENV) missing.push('SCRUM327_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `faltan variables/contexto E2E live: ${missing.join(', ')}`);
}

async function callRotuloPdf(config, httpClient, token, idEstadoRadicado) {
  return await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/radicacion/rotulos/${idEstadoRadicado}/pdf`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/pdf'
    },
    responseType: 'arraybuffer'
  });
}

function isPdf(data) {
  const buffer = Buffer.isBuffer(data) ? data : Buffer.from(data || []);
  return buffer.length >= 4
    && buffer[0] === 0x25
    && buffer[1] === 0x50
    && buffer[2] === 0x44
    && buffer[3] === 0x46;
}

function decodeNonPdfBody(data) {
  try {
    const text = Buffer.from(data || []).toString('utf8');
    if (!text) return null;
    return JSON.parse(text);
  } catch {
    return null;
  }
}

function percentile(values, p) {
  const sorted = values.filter((value) => Number.isFinite(value)).sort((a, b) => a - b);
  if (sorted.length === 0) return 0;

  const rank = Math.ceil((p / 100) * sorted.length) - 1;
  return sorted[Math.min(sorted.length - 1, Math.max(0, rank))];
}

function summarizePerformance(results, durationMs) {
  const durations = results.map((result) => result.durationMs).filter((value) => Number.isFinite(value));
  const httpStatus = {};
  for (const result of results) {
    const key = String(result.statusCode || 0);
    httpStatus[key] = (httpStatus[key] || 0) + 1;
  }

  const sum = durations.reduce((total, value) => total + value, 0);
  return {
    totalRequests: results.length,
    durationMs,
    throughputRequestsPerSecond: durationMs > 0 ? Number((results.length / (durationMs / 1000)).toFixed(4)) : 0,
    httpStatus,
    minMs: durations.length ? Math.min(...durations) : 0,
    avgMs: durations.length ? Number((sum / durations.length).toFixed(2)) : 0,
    p50Ms: percentile(durations, 50),
    p90Ms: percentile(durations, 90),
    p95Ms: percentile(durations, 95),
    p99Ms: percentile(durations, 99),
    maxMs: durations.length ? Math.max(...durations) : 0
  };
}

function writeEvidence(evidence, fileName = 'summary.json') {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-327-rotulo-radicacion-pdf-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, fileName);
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  fs.writeFileSync(path.join(outDir, 'summary.json'), JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-327 E2E live rotulo radicacion PDF', { skip: RUN_LIVE ? false : 'set RUN_SCRUM327_ROTULO_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  requireLiveEnvironment();
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const idEstadoRadicado = resolveIdEstadoRadicado(loginResult.token);
  const response = await callRotuloPdf(config, httpClient, loginResult.token, idEstadoRadicado);
  const contentType = String(response.headers['content-type'] || '');
  const contentDisposition = String(response.headers['content-disposition'] || '');
  const pdf = isPdf(response.data);
  const evidence = {
    issueKey: 'SCRUM-327',
    scenario: 'single-pdf',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    input: {
      idEstadoRadicado,
      consecutivoRadicadoPreferido: DEFAULT_RADICADO
    },
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    response: {
      statusCode: response.statusCode,
      durationMs: response.durationMs,
      contentType,
      contentDisposition,
      pdfHeaderValid: pdf,
      byteLength: Buffer.from(response.data || []).length,
      errorPayload: pdf ? null : decodeNonPdfBody(response.data)
    }
  };

  const evidencePath = writeEvidence(evidence, 'sequential-summary.json');
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
  assert.equal(response.statusCode, 200, `rotulo debe responder HTTP 200. Evidencia: ${JSON.stringify(evidence)}`);
  assert.match(contentType, /application\/pdf/i);
  assert.match(contentDisposition, /inline/i);
  assert.equal(pdf, true, 'respuesta debe iniciar con %PDF');
});

test('SCRUM-327 E2E live concurrencia rotulo radicacion PDF read-only', { skip: RUN_CONCURRENCY && HAS_DB_ENV ? false : 'set RUN_SCRUM327_ROTULO_LIVE_E2E=1, SCRUM327_RUN_CONCURRENCY_E2E=1 y DB real para ejecutar' }, async () => {
  requireLiveEnvironment();
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const idEstadoRadicado = resolveIdEstadoRadicado(loginResult.token);
  const concurrency = Math.max(2, Number(process.env.SCRUM327_CONCURRENCY || 20));
  const started = Date.now();
  const results = await Promise.all(
    Array.from({ length: concurrency }, async (_, index) => {
      const response = await callRotuloPdf(config, httpClient, loginResult.token, idEstadoRadicado);
      const contentType = String(response.headers['content-type'] || '');
      const contentDisposition = String(response.headers['content-disposition'] || '');
      const pdf = isPdf(response.data);
      return {
        index,
        statusCode: response.statusCode,
        durationMs: response.durationMs,
        contentType,
        contentDisposition,
        pdfHeaderValid: pdf,
        byteLength: Buffer.from(response.data || []).length,
        errorPayload: pdf ? null : decodeNonPdfBody(response.data)
      };
    })
  );
  const durationMs = Date.now() - started;
  const performance = summarizePerformance(results, durationMs);
  const evidence = {
    issueKey: 'SCRUM-327',
    scenario: 'concurrency-read-only',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    input: {
      idEstadoRadicado,
      consecutivoRadicadoPreferido: DEFAULT_RADICADO,
      concurrency
    },
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    performance,
    results
  };

  const evidencePath = writeEvidence(evidence, 'concurrency-summary.json');
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real concurrente');
  assert.equal(results.length, concurrency);
  for (const result of results) {
    assert.equal(result.statusCode, 200, `solicitud concurrente ${result.index} debe responder 200`);
    assert.match(result.contentType, /application\/pdf/i);
    assert.match(result.contentDisposition, /inline/i);
    assert.equal(result.pdfHeaderValid, true, `solicitud concurrente ${result.index} debe iniciar con %PDF`);
  }
});
