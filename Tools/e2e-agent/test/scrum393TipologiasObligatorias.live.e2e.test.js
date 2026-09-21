const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;

const RUN_LIVE = process.env.RUN_SCRUM393_LIVE_E2E === '1';
const MAX_TRAMITE = Number(process.env.SCRUM393_MAX_TRAMITE || 500);
const MAX_TAREA_WF = Number(process.env.SCRUM393_MAX_TAREA_WF || 5000);
const MAX_EXPEDIENTE = Number(process.env.SCRUM393_MAX_EXPEDIENTE || 1000);
const MAX_SERIE = Number(process.env.SCRUM393_MAX_SERIE || 500);
const MAX_SUBSERIE = Number(process.env.SCRUM393_MAX_SUBSERIE || 1000);

function config() {
  const value = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  value.baseUrl = process.env.E2E_BASE_URL || value.baseUrl;
  value.probe = { ...(value.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 30000) };
  return value;
}

async function get(client, baseUrl, token, query) {
  const qs = new URLSearchParams(Object.entries(query).map(([k, v]) => [k, String(v)]));
  return client.request({ method: 'GET', url: joinUrl(baseUrl, `/api/gestor-documental/tipologias-documentales?${qs}`), headers: { Authorization: `Bearer ${token}`, Accept: 'application/json' } });
}

function assertV2(payload) {
  const data = payload?.data ?? payload?.Data;
  const tipologias = data?.tipologias ?? data?.Tipologias;
  assert.equal(payload?.success ?? payload?.Success, true);
  assert.equal(Array.isArray(data), false, 'V2 debe retornar data como objeto');
  assert.equal(typeof (data?.requiereTipologia ?? data?.RequiereTipologia), 'boolean');
  assert.equal(typeof (data?.contextoSolicitado ?? data?.ContextoSolicitado), 'string');
  assert.equal(typeof (data?.contextoResuelto ?? data?.ContextoResuelto), 'string');
  assert.equal(typeof (data?.fuenteConfiguracion ?? data?.FuenteConfiguracion), 'string');
  assert.ok(Array.isArray(tipologias));
  for (const item of tipologias) {
    assert.ok(Number(item.id ?? item.Id) > 0);
    assert.ok(String(item.descripcion ?? item.Descripcion ?? '').trim());
    assert.equal(typeof (item.obligatorio ?? item.Obligatorio), 'boolean');
    assert.equal(typeof (item.unico ?? item.Unico), 'boolean');
  }
  assert.equal(JSON.stringify(payload).includes('ID_TIPO_DOCUMENTAL_CHEQUEO'), false);
}

function v2Data(payload) {
  return payload?.data ?? payload?.Data;
}

function v2Rows(payload) {
  const data = v2Data(payload);
  return data?.tipologias ?? data?.Tipologias ?? [];
}

async function findFirstV2(client, baseUrl, token, context, parameter, max, extra = {}) {
  const attempts = [];
  for (let value = 1; value <= max; value += 1) {
    const query = { contexto: context, [parameter]: value, versionContrato: 2, ...extra };
    const response = await get(client, baseUrl, token, query);
    const rows = v2Rows(response.data);
    attempts.push({ value, statusCode: response.statusCode, rows: rows.length });
    if (response.statusCode === 200 && (response.data?.success ?? response.data?.Success) === true && rows.length > 0) {
      assertV2(response.data);
      return { context, parameter, value, query, response, data: v2Data(response.data), rows };
    }
  }
  assert.fail(`${context} debe traer datos reales buscando ${parameter}=1..${max}. Últimos intentos: ${JSON.stringify(attempts.slice(-10))}`);
}

function evidenceOf(result) {
  return {
    contexto: result.context,
    query: result.query,
    statusCode: result.response.statusCode,
    rows: result.rows.length,
    requiereTipologia: result.data.requiereTipologia ?? result.data.RequiereTipologia,
    fuenteConfiguracion: result.data.fuenteConfiguracion ?? result.data.FuenteConfiguracion,
    tipologias: result.rows
  };
}

test('SCRUM-393 E2E real conserva legado y retorna reglas V2', { skip: RUN_LIVE ? false : 'set RUN_SCRUM393_LIVE_E2E=1' }, async () => {
  const cfg = config();
  const client = createHttpClient(cfg);
  const auth = await login(cfg, client);
  assert.ok(auth.token, 'login real debe retornar token');
  let match;
  const attempts = [];
  for (let id = 1; id <= MAX_TRAMITE; id += 1) {
    const base = { contexto: 'RADICACION', idTipoTramite: id, tipoPlantillaTramite: 'RADICACION ENTRANTE' };
    const legacy = await get(client, cfg.baseUrl, auth.token, base);
    const v2 = await get(client, cfg.baseUrl, auth.token, { ...base, versionContrato: 2 });
    const legacyData = legacy.data?.data ?? legacy.data?.Data;
    const v2Data = v2.data?.data ?? v2.data?.Data;
    const v2Rows = v2Data?.tipologias ?? v2Data?.Tipologias;
    attempts.push({ idTipoTramite: id, legacyStatus: legacy.statusCode, v2Status: v2.statusCode, legacyRows: Array.isArray(legacyData) ? legacyData.length : -1, v2Rows: Array.isArray(v2Rows) ? v2Rows.length : -1 });
    if (legacy.statusCode === 200 && v2.statusCode === 200 && Array.isArray(legacyData) && legacyData.length > 0 && Array.isArray(v2Rows) && v2Rows.length > 0) {
      match = { idTipoTramite: id, legacy, v2 };
      break;
    }
  }
  assert.ok(match, `Debe existir un tramite real con tipologias. Ultimos intentos: ${JSON.stringify(attempts.slice(-10))}`);
  const legacyData = match.legacy.data.data ?? match.legacy.data.Data;
  const enrichedData = match.v2.data.data ?? match.v2.data.Data;
  const tipologias = enrichedData.tipologias ?? enrichedData.Tipologias;
  assert.ok(Array.isArray(legacyData), 'contrato sin versionContrato debe permanecer como arreglo');
  assertV2(match.v2.data);
  const workflow = await findFirstV2(client, cfg.baseUrl, auth.token, 'WORKFLOW', 'idTareaWf', MAX_TAREA_WF);
  const withoutDirection = await get(client, cfg.baseUrl, auth.token, {
    contexto: 'RADICACION', idTipoTramite: match.idTipoTramite, versionContrato: 2
  });
  assert.equal(withoutDirection.statusCode, 400, 'Radicacion V2 debe exigir direccion explicita');

  const outgoing = await get(client, cfg.baseUrl, auth.token, {
    contexto: 'RADICACION', idTipoTramite: match.idTipoTramite,
    tipoPlantillaTramite: 'RADICACION SALIENTE', versionContrato: 2
  });
  assert.equal(outgoing.statusCode, 200);
  assertV2(outgoing.data);

  const radicacionWithWorkflowIds = await get(client, cfg.baseUrl, auth.token, {
    contexto: 'RADICACION', idTipoTramite: match.idTipoTramite,
    idTareaWf: workflow.value, tipoPlantillaTramite: 'RADICACION ENTRANTE', versionContrato: 2
  });
  assert.equal(radicacionWithWorkflowIds.statusCode, 200);
  assert.equal(v2Data(radicacionWithWorkflowIds.data).contextoResuelto ?? v2Data(radicacionWithWorkflowIds.data).ContextoResuelto, 'RADICACION');

  const gestionRespuesta = await get(client, cfg.baseUrl, auth.token, {
    contexto: 'GESTION_RESPUESTA', idTareaWf: workflow.value, versionContrato: 2
  });
  assert.equal(gestionRespuesta.statusCode, 200);
  assertV2(gestionRespuesta.data);
  assert.equal(v2Data(gestionRespuesta.data).contextoResuelto ?? v2Data(gestionRespuesta.data).ContextoResuelto, 'GESTION_RESPUESTA');
  const produccion = await findFirstV2(client, cfg.baseUrl, auth.token, 'PRODUCCION', 'idExpediente', MAX_EXPEDIENTE);
  const serie = await findFirstV2(client, cfg.baseUrl, auth.token, 'TRD_SERIE', 'idSerie', MAX_SERIE);
  const subserie = await findFirstV2(client, cfg.baseUrl, auth.token, 'TRD_SUBSERIE', 'idSubSerie', MAX_SUBSERIE);
  const migracion = await findFirstV2(client, cfg.baseUrl, auth.token, 'MIGRACION', 'idSubSerie', subserie.value);
  for (const result of [produccion, serie, subserie, migracion]) {
    assert.equal(result.data.requiereTipologia ?? result.data.RequiereTipologia, false, `${result.context} no debe inventar política`);
    assert.equal(result.data.fuenteConfiguracion ?? result.data.FuenteConfiguracion, 'NO_APLICA_AL_CONTEXTO');
    for (const item of result.rows) {
      assert.equal(item.obligatorio ?? item.Obligatorio, false);
      assert.equal(item.unico ?? item.Unico, false);
    }
  }
  const evidence = {
    status: 'passed', baseUrl: cfg.baseUrl, idTipoTramite: match.idTipoTramite,
    legacy: { statusCode: match.legacy.statusCode, rows: legacyData.length },
    v2: { statusCode: match.v2.statusCode, requiereTipologia: enrichedData.requiereTipologia ?? enrichedData.RequiereTipologia, fuenteConfiguracion: enrichedData.fuenteConfiguracion ?? enrichedData.FuenteConfiguracion, rows: tipologias.length, tipologias },
    scrum408: {
      radicacionSinDireccion: { statusCode: withoutDirection.statusCode },
      radicacionSaliente: { statusCode: outgoing.statusCode, rows: v2Rows(outgoing.data).length },
      radicacionConIdsWorkflow: { statusCode: radicacionWithWorkflowIds.statusCode, contextoResuelto: 'RADICACION' },
      gestionRespuesta: { statusCode: gestionRespuesta.statusCode, rows: v2Rows(gestionRespuesta.data).length, contextoResuelto: 'GESTION_RESPUESTA' }
    },
    contextos: [evidenceOf(workflow), evidenceOf(produccion), evidenceOf(serie), evidenceOf(subserie), evidenceOf(migracion)]
  };
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-393-tipologias-obligatorias-live');
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, 'summary.json'), JSON.stringify(evidence, null, 2));
});
