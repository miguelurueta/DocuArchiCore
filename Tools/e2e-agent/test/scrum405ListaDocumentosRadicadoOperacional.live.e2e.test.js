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

function required(name, value) {
  assert.ok(value, `Precondición E2E faltante: ${name}`);
  return value;
}

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function decodeClaims(token) {
  const payload = String(token).split('.')[1];
  required('payload JWT real', payload);
  return JSON.parse(Buffer.from(payload.replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function claim(claims, name) {
  return first(claims, [name]);
}

function connectionString(alias) {
  const apiRoot = path.join(repoRoot, '..', 'DocuArchi.Api');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

function queryRows(connection, sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function discoverOwnedFixture(connection, usuarioId) {
  const rows = queryRows(connection, `
    SELECT r.consecutivo_radicado,
           CASE t.tipo_tramite_entrante_saliente WHEN 1 THEN 'entrante' WHEN 2 THEN 'saliente' END,
           TRIM(t.nombre_gabinete_workflow)
      FROM ra_rad_estados_modulo_radicacion r
      INNER JOIN tipo_doc_entrante t
        ON t.id_Tipo_Doc_Entrante = r.tipo_doc_entrante_id_Tipo_Doc_Entrante
      INNER JOIN detalle_gabienete d
        ON d.GABINETE = t.nombre_gabinete_workflow AND UPPER(TRIM(d.CAMPO)) = 'ENLASE'
     WHERE r.id_usuario_radicado = ${Number(usuarioId)}
       AND COALESCE(TRIM(r.consecutivo_radicado), '') <> ''
       AND t.tipo_tramite_entrante_saliente IN (1, 2)
     GROUP BY r.consecutivo_radicado, t.tipo_tramite_entrante_saliente, t.nombre_gabinete_workflow
     ORDER BY MAX(r.id_estado_radicado) DESC
     LIMIT 40`);
  required('radicados reales propiedad del usuario autenticado', rows[0]);
  return rows.map(([radicado, tipo, gabinete]) => ({ radicado, tipo, gabinete }));
}

function sqlIdentifier(value) {
  assert.match(String(value), /^[A-Za-z_][A-Za-z0-9_]*$/, 'identificador Workflow no seguro');
  return String(value);
}

function discoverWorkflowFixtures(workflowConnection, documentConnection, usuarioLogin) {
  const safeLogin = String(usuarioLogin).replace(/'/g, "''");
  const assigned = queryRows(workflowConnection, `
    SELECT DISTINCT g.inicio_tareas_workflow_id_Tarea
      FROM wf_gestion_tarea_usuario g
      INNER JOIN usuario_workflow u ON u.idU_suario = g.usuario_workflow_idU_suario
     WHERE u.login_Usuario = '${safeLogin}'
     ORDER BY g.inicio_tareas_workflow_id_Tarea DESC
     LIMIT 100`).map((row) => Number(row[0])).filter(Number.isInteger);
  required('tareas Workflow asignadas al login autenticado', assigned[0]);
  const taskList = assigned.join(',');
  const routes = queryRows(workflowConnection,
    `SELECT id_Ruta, Nombre_Ruta FROM rutas_workflow WHERE COALESCE(TRIM(Nombre_Ruta),'') <> '' ORDER BY id_Ruta DESC`);
  const fixtures = [];
  for (const [idRuta, routeName] of routes) {
    const route = sqlIdentifier(routeName);
    let tasks;
    try {
      tasks = queryRows(workflowConnection, `
        SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA, RADICADO, ID_GABINETE
          FROM DAT_ADIC_TAR${route}
         WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA IN (${taskList})
           AND COALESCE(TRIM(RADICADO),'') <> '' AND ID_GABINETE > 0
         ORDER BY INICIO_TAREAS_WORKFLOW_ID_TAREA DESC LIMIT 20`);
    } catch { continue; }
    for (const [idTarea, radicado, idGabinete] of tasks) {
      const cabinets = queryRows(workflowConnection,
        `SELECT Nombre_Gabinete FROM configuracion_gabinete WHERE id_Gabinete=${Number(idGabinete)} LIMIT 2`);
      if (cabinets.length !== 1) continue;
      const gabinete = cabinets[0][0];
      const safeCabinet = String(gabinete).replace(/'/g, "''");
      const field = queryRows(documentConnection,
        `SELECT CAMPO FROM detalle_gabienete WHERE GABINETE='${safeCabinet}' AND UPPER(TRIM(CAMPO))='ENLASE' LIMIT 2`);
      if (field.length === 1) fixtures.push({
        radicado, gabinete, idRutaWorkflow: Number(idRuta), idTareaWorkflow: Number(idTarea)
      });
    }
  }
  required('contexto Workflow real asignado y con ENLASE', fixtures[0]);
  return fixtures;
}

function request(fixture, overrides = {}) {
  return {
    ViewMode: 'flatDocuments', Page: 1, PageSize: 25, SortDir: 'ASC', ColumnMode: 2,
    SearchType: 1, Search: '', SortField: 'ID', StructuredFilters: [], IncludeConfig: true,
    EnablePagination: false, EnableColumnFilters: false, DocumentRelationScope: 'documentsOnly',
    NombreGabinete: fixture.gabinete, SourceModule: 'PRODUCCION', Radicado: fixture.radicado,
    CampoRadicado: 'ENLASE', TableId: 'InboxListaDocumentosRadicado', AplicaTrd: 0,
    ResolutionSource: 'RADICACION', Tipo: fixture.tipo, IdRutaWorkflow: null, IdTareaWorkflow: null,
    ...overrides
  };
}

async function post(client, config, token, route, data) {
  return client.request({
    method: 'POST', url: joinUrl(config.baseUrl, route),
    headers: { Authorization: `Bearer ${token}`, Accept: 'application/json', 'Content-Type': 'application/json' }, data
  });
}

function errorCode(response) {
  return first(first(response.data, ['errors'])?.[0], ['code']);
}

function rowsFrom(response) {
  return first(first(response.data, ['data']), ['rows']) || [];
}

function writeEvidence(evidence) {
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-405-lista-documentos-radicado-operacional-live');
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, 'summary.json'), JSON.stringify(evidence, null, 2));
  const rows = evidence.scenarios.map((item) =>
    `<tr><td>${item.name}</td><td>${item.httpStatus}</td><td>${item.rowCount ?? ''}</td><td>${item.code ?? ''}</td><td>${item.durationMs}</td></tr>`).join('');
  fs.writeFileSync(path.join(dir, 'report.html'),
    `<!doctype html><html><head><meta charset="utf-8"><title>SCRUM-405 E2E</title></head><body><h1>SCRUM-405 E2E: ${evidence.status}</h1><table><tr><th>Escenario</th><th>HTTP</th><th>Filas</th><th>Código</th><th>ms</th></tr>${rows}</table></body></html>`);
}

test('SCRUM-405 E2E live lista operacional con contexto y MySQL reales', async () => {
  required('E2E_USER', process.env.E2E_USER);
  required('E2E_PASSWORD', process.env.E2E_PASSWORD);
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe.timeoutMs = Number(process.env.E2E_TIMEOUT_MS || 60000);
  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const alias = required('claim defaulalias', claim(claims, 'defaulalias'));
  const workflowAlias = required('claim defaulaliaswf', claim(claims, 'defaulaliaswf'));
  const usuarioLogin = required('claim login', claim(claims, 'login'));
  required('claim usuarioid', claim(claims, 'usuarioid'));
  const usuarioRadicadorId = Number(required('claim IdUsuarioRadicador', claim(claims, 'IdUsuarioRadicador')));
  const documentConnection = connectionString(alias);
  const fixtures = discoverOwnedFixture(documentConnection, usuarioRadicadorId);
  const workflowFixtures = discoverWorkflowFixtures(connectionString(workflowAlias), documentConnection, usuarioLogin);
  const evidence = { schemaVersion: 1, issueKey: 'SCRUM-405', executedAtUtc: new Date().toISOString(), status: 'failed', scenarios: [] };

  try {
    let positive;
    for (const fixture of fixtures) {
      const response = await post(client, config, auth.token,
        '/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query', request(fixture));
      if (response.statusCode === 200 && first(response.data, ['success']) === true) {
        positive = { fixture, response };
        break;
      }
    }
    required('caso positivo operacional real', positive);
    const operationalRows = rowsFrom(positive.response);
    assert.notEqual(positive.response.statusCode, 500);
    assert.ok(first(first(positive.response.data, ['meta']), ['requestId']), 'respuesta operacional sin requestId');
    for (const row of operationalRows) {
      const meta = first(row, ['meta']);
      assert.equal(typeof first(meta, ['canDelete']), 'boolean', 'cada fila debe declarar CanDelete');
    }
    evidence.scenarios.push({ name: 'radicacion-operacional-positivo', context: positive.fixture,
      httpStatus: 200, rowCount: operationalRows.length,
      requestId: first(first(positive.response.data, ['meta']), ['requestId']), durationMs: positive.response.durationMs,
      responseContract: positive.response.data });

    let workflowPositive;
    for (const fixture of workflowFixtures) {
      const response = await post(client, config, auth.token,
        '/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query', request(fixture, {
          ResolutionSource: 'WORKFLOW', SourceModule: 'WORKFLOW', Tipo: null,
          IdRutaWorkflow: fixture.idRutaWorkflow, IdTareaWorkflow: fixture.idTareaWorkflow
        }));
      if (response.statusCode === 200 && first(response.data, ['success']) === true) {
        workflowPositive = { fixture, response };
        break;
      }
    }
    required('caso positivo Workflow operacional real', workflowPositive);
    evidence.scenarios.push({ name: 'workflow-operacional-positivo', context: workflowPositive.fixture,
      httpStatus: 200, rowCount: rowsFrom(workflowPositive.response).length,
      requestId: first(first(workflowPositive.response.data, ['meta']), ['requestId']),
      durationMs: workflowPositive.response.durationMs, responseContract: workflowPositive.response.data });

    const consulta = await post(client, config, auth.token,
      '/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query', request(positive.fixture, { SourceModule: 'WORKFLOW' }));
    assert.equal(consulta.statusCode, 200, JSON.stringify(consulta.data));
    for (const row of rowsFrom(consulta)) assert.equal(first(first(row, ['meta']), ['canDelete']), false);
    evidence.scenarios.push({ name: 'consulta-fail-closed', httpStatus: 200,
      rowCount: rowsFrom(consulta).length, durationMs: consulta.durationMs, responseContract: consulta.data });

    const tampered = await post(client, config, auth.token,
      '/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query', request(positive.fixture, { NombreGabinete: `${positive.fixture.gabinete}_ALTERADO` }));
    assert.equal(tampered.statusCode, 409, JSON.stringify(tampered.data));
    assert.equal(errorCode(tampered), 'GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT');
    evidence.scenarios.push({ name: 'gabinete-manipulado', httpStatus: 409, code: errorCode(tampered),
      durationMs: tampered.durationMs, responseContract: tampered.data });

    const workflowMismatch = await post(client, config, auth.token,
      '/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query', request(workflowPositive.fixture, {
        ResolutionSource: 'WORKFLOW', SourceModule: 'WORKFLOW', Tipo: null,
        Radicado: `${workflowPositive.fixture.radicado}-ALTERADO`,
        IdRutaWorkflow: workflowPositive.fixture.idRutaWorkflow,
        IdTareaWorkflow: workflowPositive.fixture.idTareaWorkflow
      }));
    assert.equal(workflowMismatch.statusCode, 409, JSON.stringify(workflowMismatch.data));
    assert.equal(errorCode(workflowMismatch), 'GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT');
    evidence.scenarios.push({ name: 'workflow-radicado-mismatch', httpStatus: 409,
      code: errorCode(workflowMismatch), durationMs: workflowMismatch.durationMs,
      responseContract: workflowMismatch.data });

    const unsupportedScope = await post(client, config, auth.token,
      '/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query',
      request(positive.fixture, { DocumentRelationScope: 'includeResponseAttachments' }));
    assert.equal(unsupportedScope.statusCode, 422, JSON.stringify(unsupportedScope.data));
    assert.equal(errorCode(unsupportedScope), 'GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED');
    evidence.scenarios.push({ name: 'scope-no-soportado', httpStatus: 422,
      code: errorCode(unsupportedScope), durationMs: unsupportedScope.durationMs,
      responseContract: unsupportedScope.data });

    const anonymous = await post(client, config, '',
      '/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query', request(positive.fixture));
    assert.equal(anonymous.statusCode, 401);
    evidence.scenarios.push({ name: 'sin-jwt', httpStatus: 401, durationMs: anonymous.durationMs });
    evidence.status = 'passed';
  } finally {
    writeEvidence(evidence);
  }
});
