const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { discoverConsultaPreviaScenario, identifier, literal } = require('../src/consultaPreviaDocumentalScenario.cjs');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_CONSULTA_PREVIA_QUERY_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.CONSULTA_PREVIA_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const reportDir = path.resolve(__dirname, '..', 'reports', 'consulta-previa-radicado-query');

const REQUIRED_MENU_ACTIONS = [
  'detalle_radicado',
  'copiar_datos_radicado',
  'anexar_expediente',
  'relacionar_radicado'
];

function readAppSettings(fileName) {
  const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
  if (!fs.existsSync(filePath)) return null;
  return fs.readFileSync(filePath, 'utf8');
}

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const text = readAppSettings(fileName);
    const match = text?.match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.CONSULTA_PREVIA_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.CONSULTA_PREVIA_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function rows(sql) {
  const output = query(sql);
  if (!output) return [];
  return output.split(/\r?\n/).map((line) => line.split('\t'));
}

function firstValue(object, names) {
  if (!object || typeof object !== 'object') return undefined;
  const key = Object.keys(object).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? object[key] : undefined;
}

function valueByKey(object, key) {
  return firstValue(object, [key, key.charAt(0).toUpperCase() + key.slice(1)]);
}

function getData(payload) {
  return firstValue(payload, ['data', 'Data']) ?? null;
}

function getSuccess(payload) {
  return firstValue(payload, ['success', 'Success']);
}

function getArray(object, names) {
  const value = firstValue(object, names);
  return Array.isArray(value) ? value : [];
}

function loadLiveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.CONSULTA_PREVIA_BASE_URL || process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 60000)
  };
  return config;
}

function discoverScenario() {
  return discoverConsultaPreviaScenario(rows, {
    idPlantilla: process.env.CONSULTA_PREVIA_ID_PLANTILLA,
    tipo: process.env.CONSULTA_PREVIA_TIPO
  });
}

function writeEvidence(evidence) {
  fs.mkdirSync(reportDir, { recursive: true });
  const filePath = path.join(reportDir, `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`);
  fs.writeFileSync(filePath, JSON.stringify(evidence, null, 2));
  return filePath;
}

function assertNoLegacyArtifacts(payload) {
  const text = JSON.stringify(payload);
  for (const forbidden of ['GridView', 'UpdatePanel', 'Hidden', 'Button_', 'REE_', 'FindControl', '__doPostBack']) {
    assert.equal(text.includes(forbidden), false, `payload no debe contener ${forbidden}`);
  }
  assert.equal(/<\s*(table|div|input|select|span)\b/i.test(text), false, 'payload no debe contener HTML WebForms');
  assert.equal(/\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE)\b/i.test(text), false, 'payload no debe exponer SQL');
  assert.equal(/[A-Za-z]:\\/.test(text), false, 'payload no debe exponer rutas fisicas Windows');
  assert.equal(/connection\s*string|password|bearer\s+[A-Za-z0-9._-]+/i.test(text), false, 'payload no debe exponer secretos');
}

async function postQuery(config, client, token, body, extraHeaders = {}) {
  return client.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/radicacion/consulta-previa/query'),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json',
      ...extraHeaders
    },
    data: body
  });
}

async function getStructure(config, client, token, scenario) {
  return client.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/radicacion/consulta-previa/plantillas/${scenario.idPlantilla}/estructura?tipo=${encodeURIComponent(scenario.tipo)}`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
}

function tableParts(payload) {
  const table = getData(payload);
  return {
    table,
    columns: getArray(table, ['columns', 'Columns']),
    rows: getArray(table, ['rows', 'Rows']),
    cellActions: getArray(table, ['cellActions', 'CellActions']),
    menuActions: getArray(table, ['menuActions', 'MenuActions']),
    pagination: firstValue(table, ['pagination', 'Pagination']) ?? {},
    sorting: firstValue(table, ['sorting', 'Sorting']) ?? {}
  };
}

function columnKey(column) {
  return firstValue(column, ['key', 'Key']) ?? firstValue(column, ['field', 'Field']);
}

function rowValues(row) {
  return firstValue(row, ['values', 'Values']) ?? {};
}

function assertSqlScope(parts, scenario, predicate = '1 = 1', direction = 'DESC', limit = 5, offset = 0) {
  const table = identifier(scenario.table);
  const where = 'System_Plantilla_Radicado_id_Plantilla = ' + scenario.idPlantilla + ' AND (' + predicate + ')';
  const count = Number(rows('SELECT COUNT(*) FROM ' + table + ' WHERE ' + where)[0]?.[0] ?? 0);
  const expected = rows('SELECT Consecutivo_Rad FROM ' + table + ' WHERE ' + where
    + ' ORDER BY Consecutivo_Rad ' + direction + ' LIMIT ' + limit + ' OFFSET ' + offset).map(r => String(r[0]));
  assert.equal(Number(firstValue(parts.pagination, ['Total'])), count, 'total HTTP debe coincidir con SQL independiente');
  assert.deepEqual(parts.rows.map(row => String(valueByKey(rowValues(row), 'radicado'))), expected,
    'filas, orden y página deben coincidir con SQL independiente');
}

function normalizeDateForRequest(value) {
  if (value instanceof Date) return value.toISOString().slice(0, 10);
  const text = String(value ?? '').trim();
  const match = text.match(/\d{4}-\d{2}-\d{2}/);
  return match ? match[0] : text.slice(0, 10);
}

function textFragment(value) {
  const text = String(value ?? '').trim();
  if (text.length <= 3) return text;
  return text.slice(0, Math.min(6, text.length));
}

function pickTextField(columns, values) {
  const candidates = columns
    .filter((column) => columnKey(column) !== 'acciones')
    .filter((column) => String(firstValue(column, ['dataType', 'DataType']) ?? '').toLowerCase() !== 'date');

  return candidates.find(column => columnKey(column) === 'radicado') ?? candidates.find((column) => {
    const value = valueByKey(values, columnKey(column));
    return value != null && String(value).trim() !== '';
  }) ?? candidates[0];
}

function pickDateField(columns, values) {
  return columns.find((column) => {
    const key = columnKey(column);
    const dataType = String(firstValue(column, ['dataType', 'DataType']) ?? '').toLowerCase();
    return key !== 'acciones' && (key === 'fechaRadicacion' || dataType === 'date') && valueByKey(values, key);
  });
}

function pickDynamicField(columns, values, metadata) {
  const fixed = new Set(['radicado', 'codigoBarras', 'fechaRadicacion', 'remitente', 'destinatario', 'cargoDestinatario', 'areaDestinatario', 'asunto', 'expedienteRelacionado', 'descripcionTramite', 'acciones']);
  return columns.find((column) => {
    const key = columnKey(column);
    const value = valueByKey(values, key);
    const configured = metadata.find(field => firstValue(field, ['NombreCanonico']) === key);
    const control = String(firstValue(configured, ['Control']) ?? '').toLowerCase();
    return key && !fixed.has(key) && firstValue(column, ['Filterable']) === true
      && !['select', 'date'].includes(control) && value != null && String(value).trim() !== '';
  });
}

function assertSuccessTable(response, scenarioName) {
  assert.equal(response.statusCode, 200, `${scenarioName} debe retornar 200`);
  assert.equal(getSuccess(response.data), true, `${scenarioName} debe retornar success=true`);
  const parts = tableParts(response.data);
  assert.equal(firstValue(parts.table, ['tableId', 'TableId']), 'consultaPreviaRadicados');
  assert.ok(parts.columns.length > 0, `${scenarioName} debe retornar columns`);
  assert.notEqual(parts.pagination, null, `${scenarioName} debe retornar pagination`);
  assert.notEqual(parts.sorting, null, `${scenarioName} debe retornar sorting`);
  assertNoLegacyArtifacts(response.data);
  return parts;
}

test('SCRUM-351 E2E live consulta radicados AppTable con matriz real de filtros', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_CONSULTA_PREVIA_QUERY_LIVE_E2E=1 y DB real para ejecutar' }, async (t) => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('CONSULTA_PREVIA_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const config = loadLiveConfig();
  const scenario = discoverScenario();
  const httpClient = createHttpClient(config);
  const auth = await login(config, httpClient);
  const client = createHttpClient({ ...config, token: auth.token });
  const pageSize = Number(process.env.CONSULTA_PREVIA_PAGE_SIZE || 5);
  const consultasProbadas = [];
  const validacionesNegativas = [];

  const structureResponse = await getStructure(config, client, auth.token, scenario);
  assert.equal(structureResponse.statusCode, 200);
  assert.equal(getSuccess(structureResponse.data), true);
  const estructura = getData(structureResponse.data);
  const camposEstructura = getArray(estructura, ['campos', 'Campos']);

  const baseBody = {
    idPlantilla: scenario.idPlantilla,
    tipo: scenario.tipo,
    filtros: [],
    page: 1,
    pageSize,
    sortField: 'radicado',
    sortDir: 'desc',
    includeConfig: true
  };

  const baseResponse = await postQuery(config, client, auth.token, baseBody);
  const baseParts = assertSuccessTable(baseResponse, 'consulta base');
  assert.ok(baseParts.rows.length > 0, 'la prueba live debe arrojar rows reales');
  assert.ok(Number(firstValue(baseParts.pagination, ['total', 'Total'])) >= baseParts.rows.length, 'pagination.total debe cubrir rows');
  assert.equal(Number(firstValue(baseParts.pagination, ['total', 'Total'])), scenario.totalRadicados, 'COUNT debe coincidir con SQL independiente de tabla/plantilla acreditadas');
  assertSqlScope(baseParts, scenario, '1 = 1', 'DESC', pageSize);

  const firstRowValues = rowValues(baseParts.rows[0]);
  assert.ok(valueByKey(firstRowValues, 'idRadicado'), 'row.values debe incluir idRadicado');
  assert.ok(valueByKey(firstRowValues, 'radicado'), 'row.values debe incluir radicado');
  assert.equal(Number(valueByKey(firstRowValues, 'idPlantilla')), scenario.idPlantilla);
  assert.equal(String(valueByKey(firstRowValues, 'tipo')).toLowerCase(), scenario.tipo.toLowerCase());
  assert.ok(valueByKey(firstRowValues, 'codigoBarras'), 'row.values debe incluir codigoBarras');

  const actionColumn = baseParts.columns.find((column) => columnKey(column) === 'acciones');
  assert.ok(actionColumn, 'debe retornar columna acciones');
  assert.equal(firstValue(actionColumn, ['isActionColumn', 'IsActionColumn']), true);
  assert.equal(firstValue(actionColumn, ['sortable', 'Sortable']), false);
  assert.equal(firstValue(actionColumn, ['filterable', 'Filterable']), false);
  assert.equal(firstValue(actionColumn, ['pinned', 'Pinned']), 'right');

  const cellAction = baseParts.cellActions.find((item) => firstValue(item, ['columnKey', 'ColumnKey']) === 'acciones');
  assert.ok(cellAction, 'debe retornar cellAction sobre acciones');
  assert.equal(firstValue(firstValue(cellAction, ['action', 'Action']), ['actionId', 'ActionId']), 'acciones_consulta_previa');
  const menuActionIds = baseParts.menuActions.map((action) => firstValue(action, ['actionId', 'ActionId']));
  assert.deepEqual(menuActionIds, REQUIRED_MENU_ACTIONS);

  consultasProbadas.push({
    escenario: 'base sin filtros',
    filtros: [],
    sort: 'radicado desc',
    statusCode: baseResponse.statusCode,
    rows: baseParts.rows.length,
    total: firstValue(baseParts.pagination, ['total', 'Total'])
  });

  const textColumn = pickTextField(baseParts.columns, firstRowValues);
  assert.ok(textColumn, 'debe existir al menos un campo texto con dato real para filtrar');
  const textKey = columnKey(textColumn);
  assert.equal(textKey, 'radicado', 'el oráculo textual de este runner usa el consecutivo acreditado');
  const textValue = String(valueByKey(firstRowValues, textKey));
  const containsResponse = await postQuery(config, client, auth.token, {
    ...baseBody,
    filtros: [{ nombreCanonico: textKey, operador: 'contains', valor: textFragment(textValue) }]
  });
  const containsParts = assertSuccessTable(containsResponse, 'filtro texto contains');
  assertSqlScope(containsParts, scenario, 'Consecutivo_Rad LIKE ' + literal('%' + textFragment(textValue) + '%'), 'DESC', pageSize);
  assert.ok(containsParts.rows.length > 0, 'contains debe devolver datos reales');
  consultasProbadas.push({ escenario: 'texto contains', campo: textKey, valor: textFragment(textValue), statusCode: containsResponse.statusCode, rows: containsParts.rows.length });

  const equalsResponse = await postQuery(config, client, auth.token, {
    ...baseBody,
    filtros: [{ nombreCanonico: textKey, operador: 'equals', valor: textValue }]
  });
  const equalsParts = assertSuccessTable(equalsResponse, 'filtro texto equals');
  assertSqlScope(equalsParts, scenario, 'Consecutivo_Rad = ' + literal(textValue), 'DESC', pageSize);
  assert.ok(equalsParts.rows.length > 0, 'equals debe devolver datos reales');
  consultasProbadas.push({ escenario: 'texto equals', campo: textKey, valor: textValue, statusCode: equalsResponse.statusCode, rows: equalsParts.rows.length });

  const generalSearchResponse = await postQuery(config, client, auth.token, {
    ...baseBody,
    search: textFragment(textValue),
    filtros: []
  });
  const generalSearchParts = assertSuccessTable(generalSearchResponse, 'busqueda general texto libre');
  assert.ok(generalSearchParts.rows.length > 0, 'search general debe devolver datos reales sin nombreCanonico');
  consultasProbadas.push({
    escenario: 'busqueda general texto libre',
    search: textFragment(textValue),
    camposFrontend: [],
    statusCode: generalSearchResponse.statusCode,
    rows: generalSearchParts.rows.length
  });

  const dateColumn = pickDateField(baseParts.columns, firstRowValues);
  assert.ok(dateColumn, 'debe existir campo fecha real para rango');
  const dateKey = columnKey(dateColumn);
  const dateValue = normalizeDateForRequest(valueByKey(firstRowValues, dateKey));
  const dateRangeResponse = await postQuery(config, client, auth.token, {
    ...baseBody,
    filtros: [{ nombreCanonico: dateKey, operador: 'range', valorDesde: dateValue, valorHasta: dateValue }],
    sortField: dateKey,
    sortDir: 'asc'
  });
  const dateRangeParts = assertSuccessTable(dateRangeResponse, 'filtro fecha range');
  assert.ok(dateRangeParts.rows.length > 0, 'range de fecha debe devolver datos reales');
  consultasProbadas.push({ escenario: 'fecha range', campo: dateKey, desde: dateValue, hasta: dateValue, statusCode: dateRangeResponse.statusCode, rows: dateRangeParts.rows.length });

  const combinedResponse = await postQuery(config, client, auth.token, {
    ...baseBody,
    filtros: [
      { nombreCanonico: textKey, operador: 'contains', valor: textFragment(textValue) },
      { nombreCanonico: dateKey, operador: 'range', valorDesde: dateValue, valorHasta: dateValue }
    ]
  });
  const combinedParts = assertSuccessTable(combinedResponse, 'filtro combinado texto + fecha');
  assert.ok(combinedParts.rows.length > 0, 'filtro combinado debe devolver datos reales');
  consultasProbadas.push({ escenario: 'combinado texto + fecha', campos: [textKey, dateKey], statusCode: combinedResponse.statusCode, rows: combinedParts.rows.length });

  const sortAsc = await postQuery(config, client, auth.token, { ...baseBody, sortField: textKey, sortDir: 'asc' });
  const sortAscParts = assertSuccessTable(sortAsc, 'sort asc');
  assertSqlScope(sortAscParts, scenario, '1 = 1', 'ASC', pageSize);
  assert.equal(String(firstValue(sortAscParts.sorting, ['sortDir', 'SortDir'])).toUpperCase(), 'ASC');
  const sortDesc = await postQuery(config, client, auth.token, { ...baseBody, sortField: textKey, sortDir: 'desc' });
  const sortDescParts = assertSuccessTable(sortDesc, 'sort desc');
  assertSqlScope(sortDescParts, scenario, '1 = 1', 'DESC', pageSize);
  assert.equal(String(firstValue(sortDescParts.sorting, ['sortDir', 'SortDir'])).toUpperCase(), 'DESC');
  consultasProbadas.push({ escenario: 'sort asc/desc', campo: textKey, ascRows: sortAscParts.rows.length, descRows: sortDescParts.rows.length });

  const pageTwo = await postQuery(config, client, auth.token, { ...baseBody, page: 2, pageSize: 1 });
  const pageTwoParts = assertSuccessTable(pageTwo, 'paginacion page 2');
  assertSqlScope(pageTwoParts, scenario, '1 = 1', 'DESC', 1, 1);
  assert.equal(Number(firstValue(pageTwoParts.pagination, ['page', 'Page'])), 2);
  assert.equal(Number(firstValue(pageTwoParts.pagination, ['pageSize', 'PageSize'])), 1);
  consultasProbadas.push({ escenario: 'paginacion', page: 2, pageSize: 1, rows: pageTwoParts.rows.length });

  const dynamicColumn = pickDynamicField(baseParts.columns, firstRowValues, camposEstructura);
  if (dynamicColumn) {
    const dynamicKey = columnKey(dynamicColumn);
    const dynamicValue = String(valueByKey(firstRowValues, dynamicKey));
    const dynamicResponse = await postQuery(config, client, auth.token, {
      ...baseBody,
      filtros: [{ nombreCanonico: dynamicKey, operador: 'contains', valor: textFragment(dynamicValue) }]
    });
    const dynamicParts = assertSuccessTable(dynamicResponse, 'campo dinamico real');
    assert.ok(dynamicParts.rows.length > 0, 'campo dinamico debe devolver datos reales cuando existe valor');
    consultasProbadas.push({ escenario: 'campo dinamico real', campo: dynamicKey, valor: textFragment(dynamicValue), rows: dynamicParts.rows.length });

    const dynamicGeneralSearch = await postQuery(config, client, auth.token, {
      ...baseBody,
      search: textFragment(dynamicValue),
      filtros: []
    });
    const dynamicGeneralParts = assertSuccessTable(dynamicGeneralSearch, 'busqueda general campo dinamico');
    assert.ok(dynamicGeneralParts.rows.length > 0, 'search general debe encontrar valor de campo dinamico sin nombreCanonico');
    consultasProbadas.push({
      escenario: 'busqueda general campo dinamico',
      search: textFragment(dynamicValue),
      campoOrigenValidadoEnEvidencia: dynamicKey,
      camposFrontend: [],
      rows: dynamicGeneralParts.rows.length
    });
  } else {
    consultasProbadas.push({ escenario: 'campo dinamico real', resultado: 'no_aplica_sin_valor_en_fila_base' });
  }

  const noResultResponse = await postQuery(config, client, auth.token, {
    ...baseBody,
    filtros: [{ nombreCanonico: textKey, operador: 'equals', valor: `__SCRUM351_NO_MATCH_${Date.now()}__` }]
  });
  const noResultParts = assertSuccessTable(noResultResponse, 'sin resultados');
  assert.equal(noResultParts.rows.length, 0);
  assert.equal(Number(firstValue(noResultParts.pagination, ['total', 'Total'])), 0);
  consultasProbadas.push({ escenario: 'sin resultados controlado', campo: textKey, rows: noResultParts.rows.length, total: firstValue(noResultParts.pagination, ['total', 'Total']) });

  const campoNoPermitido = await postQuery(config, client, auth.token, {
    ...baseBody,
    filtros: [{ nombreCanonico: 'campoInexistente', operador: 'contains', valor: 'x' }]
  });
  const operadorInvalido = await postQuery(config, client, auth.token, {
    ...baseBody,
    filtros: [{ nombreCanonico: textKey, operador: 'startsWithSql', valor: 'x' }]
  });
  const fechaInvalida = await postQuery(config, client, auth.token, {
    ...baseBody,
    filtros: [{ nombreCanonico: dateKey, operador: 'range', valorDesde: '2099-12-31', valorHasta: '2000-01-01' }]
  });
  const pageSizeInvalido = await postQuery(config, client, auth.token, { ...baseBody, pageSize: 99999 });
  const sortInvalido = await postQuery(config, client, auth.token, { ...baseBody, sortField: 'campoInexistente' });
  const noTokenClient = createHttpClient(config);
  const sinToken = await noTokenClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/radicacion/consulta-previa/query'),
    headers: {
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: baseBody
  });

  assert.equal(campoNoPermitido.statusCode, 400);
  assert.equal(operadorInvalido.statusCode, 400);
  assert.equal(fechaInvalida.statusCode, 400);
  assert.equal(pageSizeInvalido.statusCode, 400);
  assert.equal(sortInvalido.statusCode, 400);
  assert.equal(sinToken.statusCode, 401);
  validacionesNegativas.push(
    { escenario: 'campo no permitido', statusCode: campoNoPermitido.statusCode },
    { escenario: 'operador invalido', statusCode: operadorInvalido.statusCode },
    { escenario: 'fecha rango invertido', statusCode: fechaInvalida.statusCode },
    { escenario: 'pageSize invalido', statusCode: pageSizeInvalido.statusCode },
    { escenario: 'sort no permitido', statusCode: sortInvalido.statusCode },
    { escenario: 'sin token', statusCode: sinToken.statusCode }
  );

  if (process.env.CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS) {
    const sinDefaultAlias = await postQuery(config, client, process.env.CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS, baseBody);
    assert.equal(sinDefaultAlias.statusCode, 400);
    validacionesNegativas.push({ escenario: 'sin defaulalias', statusCode: sinDefaultAlias.statusCode });
  } else {
    validacionesNegativas.push({ escenario: 'sin defaulalias', statusCode: 'bloqueado_sin_jwt_fixture' });
  }

  const evidencePath = writeEvidence({
    issueKey: 'SCRUM-351',
    endpoint: '/api/radicacion/consulta-previa/query',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: auth.statusCode,
      durationMs: auth.durationMs
    },
    discovery: scenario,
    estructura: {
      statusCode: structureResponse.statusCode,
      campos: camposEstructura.length,
      camposCanonicos: camposEstructura.map((campo) => firstValue(campo, ['nombreCanonico', 'NombreCanonico']))
    },
    idPlantilla: scenario.idPlantilla,
    tipo: scenario.tipo,
    statusCode: baseResponse.statusCode,
    success: true,
    page: firstValue(baseParts.pagination, ['page', 'Page']),
    pageSize: firstValue(baseParts.pagination, ['pageSize', 'PageSize']),
    total: firstValue(baseParts.pagination, ['total', 'Total']),
    rowsCount: baseParts.rows.length,
    columnsCount: baseParts.columns.length,
    columns: baseParts.columns.map((column) => ({
      key: columnKey(column),
      dataType: firstValue(column, ['dataType', 'DataType']),
      sortable: firstValue(column, ['sortable', 'Sortable']),
      filterable: firstValue(column, ['filterable', 'Filterable'])
    })),
    cellActionsCount: baseParts.cellActions.length,
    menuActions: menuActionIds,
    rowSampleKeys: Object.keys(firstRowValues),
    consultasProbadas,
    resultadoValidacionesNegativas: validacionesNegativas,
    requestId: firstValue(firstValue(baseResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId'])
  });

  t.diagnostic(`SCRUM-351 evidence: ${evidencePath}`);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
});
