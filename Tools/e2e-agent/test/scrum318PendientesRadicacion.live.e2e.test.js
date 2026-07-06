const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM318_PENDIENTES_LIVE_E2E === '1';

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 30000)
  };
  return config;
}

async function callPendientes(config, httpClient, token, method, body) {
  const response = await httpClient.request({
    method,
    url: joinUrl(config.baseUrl, '/api/tramite/tramites/apListaRadicadosPendientes'),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json',
      ...(method === 'POST' ? { 'Content-Type': 'application/json' } : {})
    },
    data: body
  });

  return response;
}

function getTable(payload) {
  return payload?.data ?? payload?.Data ?? null;
}

function getField(row, field) {
  return row?.values?.[field] ?? row?.Values?.[field] ?? row?.cells?.[field] ?? row?.Cells?.[field];
}

function findAction(table) {
  const actions = table?.cellActions ?? table?.CellActions ?? [];
  return actions
    .map((item) => item.action ?? item.Action)
    .find((action) => (action?.actionId ?? action?.ActionId) === 'asignacion-tarea');
}

function summarizeResponse(name, response) {
  const payload = response.data;
  const table = getTable(payload);
  const rows = table?.rows ?? table?.Rows ?? [];
  const columns = table?.columns ?? table?.Columns ?? [];
  const pagination = table?.pagination ?? table?.Pagination ?? {};
  const firstRow = rows[0];
  const action = findAction(table);
  const actionRequest = action?.request ?? action?.Request ?? {};
  return {
    name,
    status: response.statusCode >= 200 && response.statusCode < 300 && payload?.success === true ? 'passed' : 'failed',
    httpStatus: response.statusCode,
    success: payload?.success,
    rowCount: Array.isArray(rows) ? rows.length : 0,
    total: pagination.total ?? pagination.Total,
    page: pagination.page ?? pagination.Page,
    pageSize: pagination.pageSize ?? pagination.PageSize,
    sortField: table?.sorting?.sortField ?? table?.Sorting?.SortField,
    sortDir: table?.sorting?.sortDir ?? table?.Sorting?.SortDir,
    columns: Array.isArray(columns)
      ? columns.map((column) => column.key ?? column.Key ?? column.field ?? column.Field)
      : [],
    firstRow: firstRow
      ? {
          id_estado_radicado: getField(firstRow, 'id_estado_radicado'),
          id_tarea_workflow: getField(firstRow, 'id_tarea_workflow'),
          consecutivo_radicado: getField(firstRow, 'consecutivo_radicado'),
          tramite: getField(firstRow, 'tramite')
        }
      : null,
    actionPayloadFields: actionRequest.payloadFields ?? actionRequest.PayloadFields ?? null
    ,
    errorCode: payload?.errors?.[0]?.code ?? payload?.Errors?.[0]?.Code ?? null,
    errorMessage: payload?.errors?.[0]?.message ?? payload?.Errors?.[0]?.Message ?? null,
    rawPayload: JSON.stringify(payload).slice(0, 1200)
  };
}

function assertPendientesContract(check) {
  assert.equal(check.status, 'passed', `${check.name} debe retornar AppResponses success. Evidencia: ${JSON.stringify(check)}`);
  assert.ok(check.total >= check.rowCount, `${check.name} debe incluir Pagination.Total >= filas retornadas`);
  assert.ok(check.columns.includes('id_estado_radicado'), `${check.name} debe incluir columna id_estado_radicado`);
  assert.ok(check.columns.includes('id_tarea_workflow'), `${check.name} debe incluir columna id_tarea_workflow`);
  assert.ok(check.columns.includes('consecutivo_radicado'), `${check.name} debe incluir columna consecutivo_radicado`);
  assert.ok(check.columns.includes('remitente'), `${check.name} debe incluir columna remitente`);
  assert.ok(check.columns.includes('tramite'), `${check.name} debe incluir columna tramite`);
  assert.ok(check.columns.includes('fecha_registro'), `${check.name} debe incluir columna fecha_registro`);
  assert.ok(check.actionPayloadFields?.id_estado_radicado, `${check.name} debe enviar id_estado_radicado en accion`);
  assert.ok(check.actionPayloadFields?.id_tarea_workflow, `${check.name} debe enviar id_tarea_workflow en accion`);
  assert.ok(check.actionPayloadFields?.consecutivo_radicado, `${check.name} debe enviar consecutivo_radicado en accion`);
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-318-pendientes-radicacion-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-318 E2E live pendientes radicacion GET y POST AppTable', { skip: RUN_LIVE ? false : 'set RUN_SCRUM318_PENDIENTES_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const token = loginResult.token;
  const getResponse = await callPendientes(config, httpClient, token, 'GET');
  const pageSize = Number(process.env.SCRUM318_E2E_PAGE_SIZE || 5);
  const radicadoSearch = process.env.SCRUM318_E2E_SEARCH || '2200466700018';
  const postResponse = await callPendientes(config, httpClient, token, 'POST', {
    tableId: 'lista-radicados-pendientes',
    page: 1,
    pageSize,
    search: '',
    sortField: 'id_estado_radicado',
    sortDir: 'desc',
    includeConfig: true,
    useColumnConfigFromDb: false
  });
  const postSearchResponse = await callPendientes(config, httpClient, token, 'POST', {
    tableId: 'lista-radicados-pendientes',
    page: 1,
    pageSize,
    search: radicadoSearch,
    sortField: 'id_estado_radicado',
    sortDir: 'desc',
    includeConfig: true,
    useColumnConfigFromDb: false
  });

  const evidence = {
    issueKey: 'SCRUM-318',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    searchContext: {
      radicado: radicadoSearch
    },
    checks: [
      summarizeResponse('GET-compatible-listado-pendientes', getResponse),
      summarizeResponse('POST-apptable-server-side', postResponse),
      summarizeResponse('POST-apptable-search-radicado-contexto', postSearchResponse)
    ]
  };

  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');

  for (const check of evidence.checks) {
    assertPendientesContract(check);
  }
});
