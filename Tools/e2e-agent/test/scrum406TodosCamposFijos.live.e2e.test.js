const assert = require('node:assert/strict');
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM406_ALL_FIELDS_LIVE_E2E === '1';
const repoRoot = path.resolve(__dirname, '..', '..', '..');
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-406-todos-campos-fijos');
const fields = [
  ['radicado', 'Consecutivo_Rad'],
  ['codigoBarras', 'Consecutivo_CodBarra'],
  ['remitente', 'Remitente_Cor', 'EMS'],
  ['destinatario', 'Destinatario_Cor'],
  ['cargoDestinatario', 'CARGO_DESTINATARIO'],
  ['areaDestinatario', 'Area_remit_dest_interno'],
  ['asunto', 'Asunto'],
  ['expedienteRelacionado', 'Expediente'],
  ['descripcionTramite', 'Descripcion_Documento']
];

function firstValue(object, names) {
  if (!object || typeof object !== 'object') return undefined;
  const key = Object.keys(object).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? object[key] : undefined;
}

function appSettingsConnection() {
  for (const name of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(repoRoot, '..', 'DocuArchi.Api', name);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(/"MySqlConnection_DA"\s*:\s*"([^"]+)"/);
    if (match?.[1]) return match[1];
  }
  return '';
}

function rows(sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: appSettingsConnection() },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function scenario(column, forcedText) {
  const extra = forcedText ? `AND ${column} LIKE '%${forcedText.replaceAll("'", "''")}%'` : '';
  const candidate = rows(`
    SELECT System_Plantilla_Radicado_id_Plantilla,
           CASE WHEN Tipo_radicado_plantilla = 2 THEN 'saliente' ELSE 'entrante' END,
           ${column}
    FROM rad_gestion
    WHERE System_Plantilla_Radicado_id_Plantilla IS NOT NULL
      AND Tipo_radicado_plantilla IN (1,2)
      AND ${column} IS NOT NULL AND TRIM(CAST(${column} AS CHAR)) <> ''
      ${extra}
    ORDER BY id_Radicado DESC LIMIT 1`)[0];
  assert.ok(candidate, `sin semilla real para ${column}`);
  return { idPlantilla: Number(candidate[0]), tipo: candidate[1], value: candidate[2], texto: forcedText || candidate[2] };
}

function liveConfig() {
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  return config;
}

async function call(config, client, token, method, url, data) {
  return client.request({ method, url: joinUrl(config.baseUrl, url), headers: { Authorization: `Bearer ${token}` }, data });
}

test('SCRUM-406 E2E real cubre todos los campos fijos', { skip: RUN_LIVE ? false : 'requiere RUN_SCRUM406_ALL_FIELDS_LIVE_E2E=1' }, async () => {
  const config = liveConfig();
  const authClient = createHttpClient(config);
  const auth = await login(config, authClient);
  const client = createHttpClient({ ...config, token: auth.token });
  const evidence = [];

  for (const [canonical, column, forcedText] of fields) {
    const current = scenario(column, forcedText);
    const structure = await call(config, client, auth.token, 'GET',
      `/api/radicacion/consulta-previa/plantillas/${current.idPlantilla}/estructura?tipo=${current.tipo}`);
    assert.equal(structure.statusCode, 200, `${canonical}: estructura`);
    const field = firstValue(firstValue(structure.data, ['data']), ['campos']).find((item) =>
      String(firstValue(item, ['nombreCanonico'])).toLowerCase() === canonical.toLowerCase());
    assert.equal(String(firstValue(field, ['control'])).toLowerCase(), 'autocomplete', `${canonical}: metadata`);

    const autocomplete = await call(config, client, auth.token, 'POST',
      `/api/radicacion/consulta-previa/plantillas/${current.idPlantilla}/campos/${canonical}/autocomplete`,
      { tipo: current.tipo, texto: current.texto, limite: 20, contexto: {} });
    assert.equal(autocomplete.statusCode, 200, `${canonical}: autocomplete`);
    const items = firstValue(firstValue(autocomplete.data, ['data']), ['items']);
    assert.ok(Array.isArray(items) && items.length > 0, `${canonical}: sin sugerencias`);
    const value = firstValue(items[0], ['value']);

    const query = await call(config, client, auth.token, 'POST', '/api/radicacion/consulta-previa/query', {
      idPlantilla: current.idPlantilla,
      tipo: current.tipo,
      filtros: [{ nombreCanonico: canonical, operador: 'contains', valor: value }],
      page: 1, pageSize: 25, sortField: 'radicado', sortDir: 'desc'
    });
    assert.equal(query.statusCode, 200, `${canonical}: query`);
    assert.equal(firstValue(query.data, ['success']), true, `${canonical}: query success`);
    evidence.push({ canonical, column: `r.${column}`, idPlantilla: current.idPlantilla, tipo: current.tipo,
      seed: forcedText || '[valor real sanitizado]', structure: 200, autocomplete: 200,
      itemCount: items.length, query: 200 });
  }

  const dateScenario = scenario('Fecha_Radicado');
  const dateStructure = await call(config, client, auth.token, 'GET',
    `/api/radicacion/consulta-previa/plantillas/${dateScenario.idPlantilla}/estructura?tipo=${dateScenario.tipo}`);
  const dateField = firstValue(firstValue(dateStructure.data, ['data']), ['campos']).find((item) =>
    String(firstValue(item, ['nombreCanonico'])).toLowerCase() === 'fecharadicacion');
  assert.equal(String(firstValue(dateField, ['control'])).toLowerCase(), 'date');
  const dateAutocomplete = await call(config, client, auth.token, 'POST',
    `/api/radicacion/consulta-previa/plantillas/${dateScenario.idPlantilla}/campos/fechaRadicacion/autocomplete`,
    { tipo: dateScenario.tipo, texto: '20', limite: 20, contexto: {} });
  assert.equal(dateAutocomplete.statusCode, 400);
  evidence.push({ canonical: 'fechaRadicacion', column: 'r.Fecha_Radicado', control: 'date', autocomplete: 400,
    expectedCode: 'CONSULTA_PREVIA_AUTOCOMPLETE_NO_HABILITADO' });

  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify({ ticket: 'SCRUM-406', status: 'passed', fields: evidence }, null, 2));
});
