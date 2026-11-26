'use strict';

// Prepared live runner. --plan performs no login, HTTP, SQL or application startup.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const { execFileSync } = require('node:child_process');
const core = path.resolve(__dirname, '../..');
const docs = path.join(core, 'Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones');
const args = process.argv.slice(2);
const argument = (name, fallback) => args.includes(name) ? args[args.indexOf(name) + 1] : fallback;
const manifestPath = path.resolve(argument('--manifest', path.join(docs, 'E2E/manifest-listado-solo-lectura.json')));
const readJson = file => JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, ''));
const check = (condition, code) => { if (!condition) throw new Error(code); };
const hash = value => crypto.createHash('sha256').update(value).digest('hex');
const menuIds = ['eliminar_item', 'cambiar_tipologia', 'firmar_documento', 'ver_versiones', 'reemplazar_documento'];
const menuLabels = ['Eliminar documento', 'Cambiar tipología', 'Firma digital', 'Versiones del documento', 'Reemplazar documento'];
const routes = ['/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query', '/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query'];
const newSources = new Set(['PRODUCCION', 'DOCUARCHI', 'MIGRACION']);
let httpAttempted = false;
let sqlAttempted = false;
const quoted = value => "'" + String(value).replaceAll("'", "''") + "'";
function identifier(value) { check(/^[A-Za-z0-9_]+$/.test(value || ''), 'E2E_SQL_IDENTIFIER_INVALID'); return value; }
function positiveId(value) { check(Number.isSafeInteger(value) && value > 0, 'E2E_DOCUMENT_ID_INVALID'); return value; }
function unsigned(value) { check(typeof value === 'string' && /^[0-9]+$/.test(value) && BigInt(value) > 0n && BigInt(value) <= 18446744073709551615n, 'E2E_ORIGIN_ID_INVALID'); return value; }
function connectionString(alias) {
  identifier(alias);
  for (const file of ['appsettings.Development.json', 'appsettings.json', '../DocuArchi.Api/appsettings.Development.json', '../DocuArchi.Api/appsettings.json']) {
    const absolute = path.resolve(core, file);
    if (!fs.existsSync(absolute)) continue;
    const pattern = new RegExp('"MySqlConnection_' + alias + '"\\s*:\\s*("(?:\\\\.|[^"\\\\])*")', 'i');
    const found = fs.readFileSync(absolute, 'utf8').match(pattern);
    if (found && JSON.parse(found[1]).trim()) return JSON.parse(found[1]);
  }
  throw new Error('E2E_CONNECTION_ALIAS_NOT_CONFIGURED');
}
function selectRows(connection, sql) {
  check(/^\s*SELECT\b/i.test(sql) && !/;|\b(?:INSERT|UPDATE|DELETE|REPLACE|ALTER|CREATE|DROP|TRUNCATE|CALL|INTO|OUTFILE)\b/i.test(sql), 'E2E_ONLY_SELECT_ALLOWED');
  try {
    sqlAttempted = true;
    const output = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(__dirname, 'src/mysqlQuery.ps1')], {
      input: sql, encoding: 'utf8', windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'],
      env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connection }
    }).trim();
    return output ? output.split(/\r?\n/).map(line => line.split('\t')) : [];
  } catch { throw new Error('E2E_SQL_READ_FAILED'); }
}
function validateFixture(fixture) {
  check(/^[A-Z0-9_-]+$/.test(fixture.id || '') && fixture.approved === true, 'E2E_FIXTURE_APPROVAL_REQUIRED');
  check(['RADICACION', 'WORKFLOW', ...newSources].includes(fixture.request?.ResolutionSource), 'E2E_FIXTURE_SOURCE_INVALID');
  check(fixture.authProfile === undefined || /^[A-Za-z0-9_-]+$/.test(fixture.authProfile), 'E2E_FIXTURE_AUTH_PROFILE_INVALID');
  identifier(fixture.expected?.NombreGabinete);
  check(Array.isArray(fixture.expected?.Ids) && fixture.expected.Ids.length > 0, 'E2E_NONEMPTY_EXPECTED_IDS_REQUIRED');
  fixture.expected.Ids.forEach(positiveId);
  check(fixture.request.Page === undefined && fixture.request.PageSize === undefined && fixture.request.StructuredFilters === undefined, 'E2E_FIXTURE_SCOPE_NOT_CANONICAL');
  const allowed = new Set(['ResolutionSource', 'SourceModule', 'Radicado', 'Tipo', 'IdRutaWorkflow', 'IdTareaWorkflow', 'WorkflowAccessMode', 'NombreGabinete', 'IdDocumento', 'IdRegistroProduccionDocumental', 'IdRegistroMigracion', 'IdExpediente']);
  check(Object.keys(fixture.request).every(key => allowed.has(key)), 'E2E_FIXTURE_UNKNOWN_FIELD');
  if (fixture.request.ResolutionSource === 'PRODUCCION') {
    unsigned(fixture.request.IdRegistroProduccionDocumental);
    positiveId(fixture.expected.IdExpediente);
  }
  if (fixture.request.ResolutionSource === 'MIGRACION') unsigned(fixture.request.IdRegistroMigracion);
}
function independentIds(connection, fixture) {
  const cabinet = identifier(fixture.expected.NombreGabinete);
  if (newSources.has(fixture.request.ResolutionSource)) {
    check(fixture.expected.Ids.length === 1, 'E2E_SINGLE_DOCUMENT_SCOPE_REQUIRED');
    const id = positiveId(fixture.expected.Ids[0]);
    if (fixture.request.ResolutionSource === 'PRODUCCION') {
      const matches = selectRows(connection, `SELECT ID_DOCUMENTO_DOCUARCHI_ALMACEN, EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=${unsigned(fixture.request.IdRegistroProduccionDocumental)} AND NOMBRE_GABINETE=${quoted(cabinet)} AND ID_DOCUMENTO_DOCUARCHI_ALMACEN=${id}`);
      check(matches.length === 1 && Number(matches[0][1]) === fixture.expected.IdExpediente, 'E2E_PRODUCTION_BINDING_MISMATCH');
    }
    if (fixture.request.ResolutionSource === 'MIGRACION') {
      const matches = selectRows(connection, `SELECT m.id_imagen FROM ra_mig_registro_migracion m INNER JOIN system1 s ON s.id_gabinete=m.system1_id_gabinete WHERE m.id_registro_migracion=${unsigned(fixture.request.IdRegistroMigracion)} AND m.nombre_gabinete=${quoted(cabinet)} AND s.NOMBRE=${quoted(cabinet)} AND m.id_imagen=${id}`);
      check(matches.length === 1, 'E2E_MIGRATION_BINDING_MISMATCH');
    }
    return selectRows(connection, `SELECT ID FROM ${cabinet} WHERE ID=${id} ORDER BY ID`).map(row => Number(row[0]));
  }
  check(typeof fixture.request.Radicado === 'string' && /^[0-9A-Za-z_-]+$/.test(fixture.request.Radicado), 'E2E_RADICADO_INVALID');
  return selectRows(connection, `SELECT c.ID FROM ${cabinet} c WHERE c.ENLASE=${quoted(fixture.request.Radicado)} AND NOT EXISTS (SELECT 1 FROM ra_anexos_respuesta ar WHERE ar.nombre_gabinete=${quoted(cabinet)} AND ar.id_imagen_gabinete=c.ID) ORDER BY c.ID`).map(row => Number(row[0]));
}
async function main() {
  const manifest = readJson(manifestPath);
  check(manifest.issue === 'SCRUM-503' && manifest.mode === 'listado_sin_mutaciones_documentales', 'E2E_MANIFEST_INVALID');
  if (!args.includes('--run')) {
    console.log(JSON.stringify({ issue: manifest.issue, mode: 'plan', fixtures: manifest.fixtures.length, pending: manifest.pending,
      httpExecuted: false, loginExecuted: false, sqlExecuted: false, documentMutations: false, requiresUserSupervision: true }));
    return;
  }
  check(args.includes('--supervised') && manifest.supervision?.confirmed === true, 'E2E_USER_SUPERVISION_REQUIRED');
  check(manifest.fixtures.length > 0, 'E2E_APPROVED_FIXTURES_REQUIRED');
  manifest.fixtures.forEach(validateFixture);
  require('../jira-open/local-delivery.cjs').apiCheck(core, 'SCRUM-503');
  const { resolveEnvPlaceholders, configForAuthProfile } = require('./src/config');
  const { login } = require('./src/auth');
  const { createHttpClient } = require('./src/httpClient');
  const { joinUrl } = require('./src/utils');
  const raw = readJson(path.resolve(core, manifest.configPath));
  const selected = configForAuthProfile(raw, manifest.authProfile);
  const config = { baseUrl: raw.baseUrl, openApiUrl: raw.openApiUrl, environment: raw.environment,
    auth: resolveEnvPlaceholders(selected.auth), probe: { timeoutMs: 60000, disableKeepAlive: true } };
  const client = createHttpClient(config);
  const report = { issue: 'SCRUM-503', startedAtUtc: new Date().toISOString(), supervision: manifest.supervision,
    manifestSha256: hash(fs.readFileSync(manifestPath)), documentMutations: false, frontendExecuted: false, steps: [] };
  const reportFile = path.join(core, '.tmp/scrum503-real', 'listado-' + Date.now() + '.json');
  fs.mkdirSync(path.dirname(reportFile), { recursive: true });
  try {
    httpAttempted = true;
    let auth = await login(config, client);
    const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
    let connection = connectionString(claims.defaulalias);
    let activeProfile = manifest.authProfile;
    const post = (route, data, authenticated = true) => client.request({ method: 'POST', url: joinUrl(config.baseUrl, route),
      headers: { Accept: 'application/json', 'Content-Type': 'application/json', ...(authenticated ? { Authorization: 'Bearer ' + auth.token } : {}) }, data });
    const schemaUrl = new URL(config.openApiUrl, config.baseUrl);
    check(schemaUrl.origin === new URL(config.baseUrl).origin, 'E2E_OPENAPI_ORIGIN_MISMATCH');
    const schema = await client.request({ method: 'GET', url: schemaUrl.href });
    check(schema.ok && schema.statusCode === 200, 'E2E_OPENAPI_UNAVAILABLE');
    const requestSchema = Object.values(schema.data.components?.schemas || {}).find(value => value.properties?.IdRegistroProduccionDocumental && value.properties?.DocumentActionsVersion);
    check(requestSchema && !requestSchema.properties.IdDocumentoResuelto && !requestSchema.properties.CamposGabineteResueltos, 'E2E_OPENAPI_REQUEST_MISMATCH');
    report.steps.push({ case: 'OPENAPI', status: 'PASS', httpStatus: schema.statusCode, sha256: hash(JSON.stringify(schema.data)) });
    for (const fixture of manifest.fixtures) {
      const profile = fixture.authProfile ?? manifest.authProfile;
      if (profile !== activeProfile) {
        const fixtureConfig = configForAuthProfile(raw, profile === 'default' ? undefined : profile);
        auth = await login({ ...config, auth: resolveEnvPlaceholders(fixtureConfig.auth) }, client);
        const fixtureClaims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
        connection = connectionString(fixtureClaims.defaulalias);
        activeProfile = profile;
      }
      const expected = independentIds(connection, fixture).sort((a,b) => a-b);
      check(JSON.stringify(expected) === JSON.stringify([...fixture.expected.Ids].sort((a,b) => a-b)), 'E2E_INDEPENDENT_SQL_IDS_MISMATCH');
      for (const route of routes) for (const includeConfig of [true, false]) for (const tampered of [false, true]) {
        const body = { ...fixture.request, DocumentActionsVersion: 2, IncludeConfig: includeConfig, Page: 1, PageSize: 5000,
          ViewMode: 'flatDocuments', SortField: 'ID', SortDir: 'ASC', StructuredFilters: tampered
            ? [{ Field: newSources.has(fixture.request.ResolutionSource) ? 'id' : 'EnLaSe', Operator: 'eq', Value: newSources.has(fixture.request.ResolutionSource) ? 2147483647 : 'SCRUM503_OTRO' }] : [] };
        const response = await post(route, body);
        const publicCode = response.data?.errors?.[0]?.Code;
        const technicalCode = response.data?.meta?.Metadata?.TechnicalCode;
        const step = { fixture: fixture.id, route, includeConfig, tampered, httpStatus: response.statusCode, status: 'OBSERVED', expectedIds: expected,
          code: typeof publicCode === 'string' && /^[A-Z0-9_]+$/.test(publicCode) ? publicCode : null,
          technicalCode: typeof technicalCode === 'string' && /^(?:(?:MYSQL|RESULTADO|DB)_-?[0-9]+|TIMEOUT)$/.test(technicalCode) ? technicalCode : null,
          responseSha256: hash(JSON.stringify(response.data ?? null)) };
        report.steps.push(step);
        check(response.ok && response.statusCode === 200 && response.data?.success === true, 'E2E_LIST_HTTP_FAILED');
        const data = response.data.data || {};
        const actual = (data.Rows || []).map(row => Number(row.Values.ID)).sort((a,b) => a-b);
        Object.assign(step, { actualIds: actual, expectedTotal: expected.length, actualTotal: data.Pagination?.Total ?? null,
          menu: includeConfig ? (data.MenuActions || []).map(action => ({ id: action.ActionId, label: action.Label })) : null,
          requestId: response.data.meta?.RequestId });
        check(JSON.stringify(actual) === JSON.stringify(expected), 'E2E_LIST_IDS_MISMATCH');
        check(Number(data.Pagination?.Total) === expected.length, 'E2E_LIST_TOTAL_MISMATCH');
        const expectedSource = route === routes[1] ? 'CONSULTA' : fixture.request.ResolutionSource === 'RADICACION' ? 'RADICACION' : fixture.request.ResolutionSource;
        check(data.Rows.every(row => row.Meta?.SourceModule === expectedSource && row.Id === row.RowId && JSON.stringify(row.Values) === JSON.stringify(row.Cells) && !row.Meta.DocumentActions), 'E2E_LIST_ALIASES_OR_CONTEXT_MISMATCH');
        const expectedMenu = route === routes[1] ? ['ver_versiones'] : menuIds;
        if (includeConfig) {
          check(JSON.stringify(data.MenuActions?.map(action => action.ActionId)) === JSON.stringify(expectedMenu), 'E2E_MENU_MISMATCH');
          check(JSON.stringify(data.MenuActions.map(action => action.Label)) === JSON.stringify(route === routes[1] ? [menuLabels[3]] : menuLabels), 'E2E_MENU_LABELS_MISMATCH');
          const menu = data.CellActions?.find(cell => cell.Action?.ActionId === 'documento_menu');
          check(JSON.stringify(menu?.Action.BehaviorConfig?.menuItems) === JSON.stringify(expectedMenu), 'E2E_MENU_ITEMS_MISMATCH');
        }
        else check(!data.MenuActions && !data.Columns, 'E2E_ROWS_ONLY_SHAPE_MISMATCH');
        check(response.data.meta?.ResponseVersion === '2.0' && response.data.meta?.Metadata?.DocumentActionsVersion === 2, 'E2E_RESPONSE_VERSION_MISMATCH');
        step.status = 'PASS';
      }
    }
    const invalid = await post(routes[0], { ...manifest.fixtures[0].request, DocumentActionsVersion: 3 });
    check(invalid.statusCode === 400 && invalid.data?.errors?.[0]?.Code === 'GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST' && invalid.data.meta?.RequestId, 'E2E_INVALID_VERSION_CONTRACT_MISMATCH');
    report.steps.push({ case: 'INVALID_VERSION', status: 'PASS', httpStatus: invalid.statusCode, code: invalid.data.errors[0].Code, requestId: invalid.data.meta.RequestId });
    const unauthenticated = await post(routes[0], { ...manifest.fixtures[0].request, DocumentActionsVersion: 2 }, false);
    check(unauthenticated.statusCode === 401, 'E2E_AUTH_CHALLENGE_MISMATCH');
    report.steps.push({ case: 'WITHOUT_JWT', status: 'PASS', httpStatus: unauthenticated.statusCode });
    const sources = new Set(manifest.fixtures.map(fixture => fixture.request.ResolutionSource));
    report.missingSources = ['RADICACION', 'WORKFLOW', ...newSources].filter(source => !sources.has(source));
    report.status = report.missingSources.length ? 'PARTIAL' : 'PASS';
  } catch (error) {
    report.status = 'FAIL'; report.errorCode = /^E2E_[A-Z0-9_]+$/.test(error.message) ? error.message : 'E2E_OPERATION_FAILED';
    if (report.steps.at(-1)?.status === 'OBSERVED') report.steps.at(-1).status = 'FAIL';
  } finally {
    report.completedAtUtc = new Date().toISOString(); fs.writeFileSync(reportFile, JSON.stringify(report, null, 2) + '\n');
    console.log(JSON.stringify({ status: report.status, cases: report.steps.length, report: reportFile, errorCode: report.errorCode, missingSources: report.missingSources }));
  }
  if (report.status !== 'PASS') process.exitCode = 1;
}
main().catch(error => { console.log(JSON.stringify({ status: 'BLOCKED', errorCode: /^(?:E2E_|OPSXJ_LOCAL_DELIVERY_)[A-Z0-9_]+$/.test(error.message) ? error.message : 'E2E_PREFLIGHT_FAILED', httpAttempted, sqlAttempted, documentMutations: false })); process.exitCode = 1; });
