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
const endpointRoot = '/api/gestor-documental/editor/images';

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

function decodeClaims(token) {
  const payload = required('payload JWT real', String(token).split('.')[1]);
  return JSON.parse(Buffer.from(payload.replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function connectionString(alias) {
  const apiRoot = path.join(repoRoot, '..', 'DocuArchi.Api');
  const escapedAlias = String(alias).replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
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

function databaseText(value) {
  const text = String(value).trim();
  return /^(?:\d+\s+)*\d+$/.test(text)
    ? text.split(/\s+/).map((item) => String.fromCharCode(Number(item))).join('')
    : text;
}

function resolveSchema(connection) {
  const columns = queryRows(connection, 'SHOW COLUMNS FROM ra_editor_document_images')
    .map((row) => row[0]);
  const normalized = new Set(columns.map((column) => String(column).toLowerCase()));
  const pascal = ['imageid', 'imageuid', 'contenttype', 'filesize', 'storagetypecode', 'imagebytes', 'createdat', 'deletedat'];
  const snake = ['image_id', 'image_uid', 'content_type', 'file_size', 'storage_type_code', 'image_bytes', 'created_at', 'deleted_at'];
  if (pascal.every((column) => normalized.has(column))) {
    return { id: 'ImageId', uid: 'ImageUid', fileName: 'FileName', type: 'ContentType', size: 'FileSize', storage: 'StorageTypeCode', bytes: 'ImageBytes', storagePath: 'StoragePath', publicUrl: 'PublicUrl', createdBy: 'CreatedBy', created: 'CreatedAt', deleted: 'DeletedAt', convention: 'PascalCase' };
  }
  if (snake.every((column) => normalized.has(column))) {
    return { id: 'image_id', uid: 'image_uid', fileName: 'file_name', type: 'content_type', size: 'file_size', storage: 'storage_type_code', bytes: 'image_bytes', storagePath: 'storage_path', publicUrl: 'public_url', createdBy: 'created_by', created: 'created_at', deleted: 'deleted_at', convention: 'snake_case' };
  }
  throw new Error(`Esquema real no reconocido; disponibles=${columns.join(',')}`);
}

function discoverFixture(connection, schema) {
  const rows = queryRows(connection, `
    SELECT i.${schema.id},
           i.${schema.uid},
           i.${schema.type},
           OCTET_LENGTH(i.${schema.bytes}),
           LOWER(MD5(i.${schema.bytes}))
      FROM ra_editor_document_images i
      INNER JOIN (
        SELECT ${schema.uid}
          FROM ra_editor_document_images
         WHERE ${schema.deleted} IS NULL
         GROUP BY ${schema.uid}
        HAVING COUNT(*) = 1
      ) unique_image ON unique_image.${schema.uid} = i.${schema.uid}
     WHERE i.${schema.deleted} IS NULL
       AND LOWER(TRIM(i.${schema.storage})) = 'db'
       AND i.${schema.bytes} IS NOT NULL
       AND OCTET_LENGTH(i.${schema.bytes}) > 0
       AND LOWER(TRIM(i.${schema.type})) IN ('image/png', 'image/jpeg', 'image/jpg', 'image/webp')
     ORDER BY COALESCE(i.${schema.created}, '1970-01-01') DESC, i.${schema.id} DESC
     LIMIT 1`);
  if (!rows[0]) return null;
  return {
    imageId: Number(rows[0][0]),
    imageUid: rows[0][1],
    contentType: String(rows[0][2]).trim().toLowerCase() === 'image/jpg'
      ? 'image/jpeg'
      : String(rows[0][2]).trim().toLowerCase(),
    contentLength: Number(rows[0][3]),
    contentMd5: databaseText(rows[0][4]).toLowerCase()
  };
}

function createReversibleFixture(connection, schema) {
  const imageUid = crypto.randomUUID().replaceAll('-', '');
  const bytes = Buffer.from('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=', 'base64');
  try {
    queryRows(connection, `
      INSERT INTO ra_editor_document_images
        (${schema.uid}, ${schema.fileName}, ${schema.type}, ${schema.size}, ${schema.storage},
         ${schema.bytes}, ${schema.storagePath}, ${schema.publicUrl}, ${schema.createdBy}, ${schema.created}, ${schema.deleted})
      VALUES
        ('${imageUid}', 'scrum411-e2e.png', 'image/png', ${bytes.length}, 'db',
         UNHEX('${bytes.toString('hex')}'), NULL, NULL, 'SCRUM411_E2E', UTC_TIMESTAMP(), NULL)`);
    const fixture = discoverFixture(connection, schema);
    required('fixture reversible recién insertada', fixture);
    assert.equal(fixture.imageUid, imageUid, 'La consulta no recuperó la fixture E2E recién insertada');
    return fixture;
  } catch (error) {
    queryRows(connection, `
      DELETE FROM ra_editor_document_images
       WHERE ${schema.uid} = '${imageUid}'
         AND ${schema.createdBy} = 'SCRUM411_E2E'`);
    throw error;
  }
}

function deleteReversibleFixture(connection, schema, fixture) {
  queryRows(connection, `
    DELETE FROM ra_editor_document_images
     WHERE ${schema.id} = ${Number(fixture.imageId)}
       AND ${schema.uid} = '${fixture.imageUid}'
       AND ${schema.createdBy} = 'SCRUM411_E2E'`);
  const rows = queryRows(connection, `
    SELECT COUNT(*) FROM ra_editor_document_images
     WHERE ${schema.id} = ${Number(fixture.imageId)}
       AND ${schema.uid} = '${fixture.imageUid}'`);
  assert.equal(Number(rows[0]?.[0] ?? -1), 0, 'La fixture reversible no fue eliminada');
}

function snapshot(connection, schema, imageId) {
  return queryRows(connection, `
    SELECT ${schema.id}, ${schema.uid}, ${schema.type}, ${schema.size}, ${schema.storage},
           OCTET_LENGTH(${schema.bytes}), LOWER(MD5(${schema.bytes})), COALESCE(${schema.deleted}, '')
      FROM ra_editor_document_images
     WHERE ${schema.id} = ${Number(imageId)}
     LIMIT 2`);
}

function digest(bytes, algorithm = 'sha256') {
  return crypto.createHash(algorithm).update(bytes).digest('hex');
}

function normalizedUid(value) {
  return String(value).replaceAll('-', '').toLowerCase();
}

async function getImage(client, config, token, imageUid, headers = {}) {
  const requestHeaders = { Accept: 'image/png,image/jpeg,image/webp', ...headers };
  if (token) requestHeaders.Authorization = `Bearer ${token}`;
  return client.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `${endpointRoot}/${encodeURIComponent(imageUid)}/content`),
    headers: requestHeaders,
    responseType: 'arraybuffer'
  });
}

function assertBinaryResponse(response, fixture) {
  assert.equal(response.statusCode, 200, `HTTP inesperado: ${response.statusCode}`);
  const bytes = Buffer.from(response.data);
  assert.equal(bytes.length, fixture.contentLength, 'Content-Length real no coincide con la base');
  assert.equal(Number(response.headers['content-length']), fixture.contentLength);
  assert.equal(String(response.headers['content-type']).split(';')[0], fixture.contentType);
  assert.equal(response.headers.etag, `"${normalizedUid(fixture.imageUid)}"`);
  assert.equal(response.headers['content-disposition'], 'inline');
  assert.equal(response.headers['x-content-type-options'], 'nosniff');
  assert.equal(response.headers['cache-control'], 'private, no-cache');
  assert.equal(response.headers['content-security-policy'], "default-src 'none'; sandbox");
  assert.equal(digest(bytes, 'md5'), fixture.contentMd5, 'Los bytes HTTP difieren de los persistidos');
}

function writeEvidence(evidence) {
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-411-editor-image-content-live');
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, 'summary.json'), JSON.stringify(evidence, null, 2));
  const rows = evidence.scenarios.map((scenario) =>
    `<tr><td>${scenario.name}</td><td>${scenario.status}</td><td>${scenario.httpStatus ?? ''}</td><td>${scenario.requests ?? 1}</td><td>${scenario.durationMs ?? ''}</td></tr>`).join('');
  fs.writeFileSync(path.join(dir, 'report.html'),
    `<!doctype html><html><head><meta charset="utf-8"><title>SCRUM-411 E2E</title></head><body><h1>SCRUM-411: ${evidence.status}</h1><table><tr><th>Escenario</th><th>Estado</th><th>HTTP</th><th>Solicitudes</th><th>ms</th></tr>${rows}</table></body></html>`);
}

test('SCRUM-411 E2E live valida lectura binaria real y concurrencia', async () => {
  required('E2E_USER', process.env.E2E_USER);
  required('E2E_PASSWORD', process.env.E2E_PASSWORD);
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe.timeoutMs = Number(process.env.E2E_TIMEOUT_MS || 60000);
  const concurrency = Number(process.env.E2E_CONCURRENCY || 20);
  assert.ok(Number.isInteger(concurrency) && concurrency >= 2 && concurrency <= 50,
    'E2E_CONCURRENCY debe estar entre 2 y 50');

  const client = createHttpClient(config);
  const evidence = {
    schemaVersion: 1,
    issueKey: 'SCRUM-411',
    executedAtUtc: new Date().toISOString(),
    status: 'failed',
    preflight: { api: config.baseUrl, authenticated: false, fixtureSource: 'real-company-database', concurrency },
    scenarios: []
  };
  let cleanup;

  try {
    const auth = await login(config, client);
    evidence.preflight.authenticated = true;
    evidence.preflight.loginDurationMs = auth.durationMs;
    const claims = decodeClaims(auth.token);
    const alias = required('claim defaulalias', first(claims, ['defaulalias']));
    const connection = connectionString(alias);
    const schema = resolveSchema(connection);
    evidence.preflight.schemaConvention = schema.convention;

    const probeUid = crypto.randomUUID().replaceAll('-', '');
    const anonymous = await getImage(client, config, '', probeUid);
    assert.equal(anonymous.statusCode, 401);
    evidence.scenarios.push({ name: 'sin-jwt', status: 'passed', httpStatus: 401, durationMs: anonymous.durationMs });

    const invalid = await getImage(client, config, auth.token, 'uid-invalido');
    assert.equal(invalid.statusCode, 400);
    evidence.scenarios.push({ name: 'uid-invalido', status: 'passed', httpStatus: 400, durationMs: invalid.durationMs });

    const absent = await getImage(client, config, auth.token, probeUid);
    evidence.scenarios.push({
      name: 'uid-ausente', status: absent.statusCode === 404 ? 'passed' : 'failed',
      expectedHttp: 404, httpStatus: absent.statusCode, durationMs: absent.durationMs
    });

    const missingConcurrentStarted = Date.now();
    const missingResponses = await Promise.all(Array.from({ length: concurrency }, () =>
      getImage(client, config, auth.token, probeUid)));
    const missingStatuses = [...new Set(missingResponses.map((response) => response.statusCode))].sort();
    evidence.scenarios.push({
      name: 'uid-ausente-concurrente',
      status: missingResponses.every((response) => response.statusCode === 404) ? 'passed' : 'failed',
      expectedHttp: 404, observedHttp: missingStatuses, requests: concurrency,
      durationMs: Date.now() - missingConcurrentStarted
    });

    let fixture = discoverFixture(connection, schema);
    if (!fixture) {
      fixture = createReversibleFixture(connection, schema);
      cleanup = () => deleteReversibleFixture(connection, schema, fixture);
      evidence.preflight.fixtureSource = 'reversible-database-row';
    }
    evidence.preflight.fixture = {
      uidHash: digest(Buffer.from(fixture.imageUid)).slice(0, 12),
      contentType: fixture.contentType,
      contentLength: fixture.contentLength,
      contentHashPrefix: fixture.contentMd5.slice(0, 12)
    };
    const before = snapshot(connection, schema, fixture.imageId);
    assert.equal(before.length, 1, 'La fixture dejó de ser única antes de la prueba');

    const positive = await getImage(client, config, auth.token, fixture.imageUid);
    assertBinaryResponse(positive, fixture);
    evidence.scenarios.push({ name: 'lectura-binaria-real', status: 'passed', httpStatus: 200, durationMs: positive.durationMs });

    const conditional = await getImage(client, config, auth.token, fixture.imageUid,
      { 'If-None-Match': positive.headers.etag });
    assert.equal(conditional.statusCode, 304);
    assert.equal(Buffer.from(conditional.data || []).length, 0, '304 no debe retornar cuerpo');
    evidence.scenarios.push({ name: 'etag-real', status: 'passed', httpStatus: 304, durationMs: conditional.durationMs });

    const concurrentStarted = Date.now();
    const responses = await Promise.all(Array.from({ length: concurrency }, (_, index) =>
      index % 2 === 0
        ? getImage(client, config, auth.token, fixture.imageUid)
        : getImage(client, config, auth.token, fixture.imageUid, { 'If-None-Match': positive.headers.etag })));
    responses.forEach((response, index) => {
      if (index % 2 === 0) assertBinaryResponse(response, fixture);
      else {
        assert.equal(response.statusCode, 304, `Solicitud concurrente ${index} no retornó 304`);
        assert.equal(Buffer.from(response.data || []).length, 0);
      }
    });
    const durations = responses.map((response) => response.durationMs).sort((a, b) => a - b);
    evidence.scenarios.push({
      name: 'lecturas-concurrentes-200-304', status: 'passed', requests: concurrency,
      httpStatus: '200/304', durationMs: Date.now() - concurrentStarted,
      minRequestMs: durations[0], maxRequestMs: durations.at(-1),
      p95RequestMs: durations[Math.ceil(durations.length * 0.95) - 1], failures: 0
    });

    const after = snapshot(connection, schema, fixture.imageId);
    assert.deepEqual(after, before, 'La lectura E2E modificó la fila persistida');
    assert.equal(absent.statusCode, 404, 'Un UID válido ausente debe responder 404');
    assert.ok(missingResponses.every((response) => response.statusCode === 404),
      `Lecturas concurrentes ausentes esperaban 404; observados=${missingStatuses.join(',')}`);
    evidence.zeroBusinessWrites = { verified: true };
    evidence.status = 'passed';
  } finally {
    try {
      if (cleanup) {
        cleanup();
        evidence.reversibleFixtureRemoved = true;
      }
    } catch (error) {
      evidence.status = 'failed';
      evidence.cleanupError = error.message;
      writeEvidence(evidence);
      throw error;
    }
    writeEvidence(evidence);
  }

  console.log('SCRUM-411 E2E REAL\n' + JSON.stringify(evidence, null, 2));
  assert.equal(evidence.status, 'passed');
});
