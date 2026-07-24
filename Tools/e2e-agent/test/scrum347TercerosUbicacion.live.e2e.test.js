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
const RUN_LIVE = process.env.RUN_SCRUM347_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM347_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM347_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM347_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function getData(payload) {
  return firstValue(payload, ['data', 'Data']) ?? null;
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

function discoverEnabledScenario() {
  const idScriptOverride = Number(process.env.SCRUM347_ID_SCRIPT || 0);
  const scriptFilter = idScriptOverride > 0
    ? `AND rsp.script_actividades_id_script = ${idScriptOverride}`
    : '';

  const candidates = rows(`
    SELECT
      rsp.script_actividades_id_script,
      pv.Nombre_Plantilla
    FROM relacion_script_plantilla rsp
    INNER JOIN plantilla_validacion pv
      ON pv.Id_Plantilla_Validacion = rsp.plantilla_validacion_id_Plantilla_Validacion
    WHERE COALESCE(pv.Habilita_Ubicacion, 0) = 1
      ${scriptFilter}
    ORDER BY rsp.script_actividades_id_script DESC
    LIMIT 1
  `);

  assert.ok(candidates.length > 0, 'debe existir plantilla con Habilita_Ubicacion = 1 para SCRUM-347');

  const [idScript, plantillaValidacion] = candidates[0];
  assert.ok(Number(idScript) > 0, 'idScript descubierto debe ser mayor que cero');

  return {
    idScript: Number(idScript),
    plantillaValidacion
  };
}

function sanitizeOptions(options) {
  if (!Array.isArray(options)) return [];
  return options.slice(0, 3).map((option) => ({
    id: firstValue(option, ['id', 'Id']),
    valorLength: String(firstValue(option, ['valor', 'Valor']) ?? '').length,
    seleccionado: firstValue(option, ['seleccionado', 'Seleccionado'])
  }));
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-347-terceros-ubicacion-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

async function getJson(httpClient, config, headers, url) {
  const response = await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, url),
    headers
  });

  assert.equal(response.statusCode, 200, JSON.stringify(response.data));
  assert.equal(firstValue(response.data, ['success', 'Success']), true, JSON.stringify(response.data));
  return response;
}

test('SCRUM-347 E2E live valida ubicacion condicional de terceros con API, JWT y DB reales', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM347_LIVE_E2E=1 y DB real para ejecutar' }, async (t) => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM347_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const headers = {
    Authorization: `Bearer ${loginResult.token}`,
    Accept: 'application/json',
    'Content-Type': 'application/json'
  };

  const scenario = discoverEnabledScenario();

  const formularioResponse = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros/formulario'),
    headers,
    data: {
      IdScript: scenario.idScript,
      Modo: 'crear',
      IdRegistro: null
    }
  });

  assert.equal(formularioResponse.statusCode, 200, JSON.stringify(formularioResponse.data));
  assert.equal(firstValue(formularioResponse.data, ['success', 'Success']), true, JSON.stringify(formularioResponse.data));

  const formulario = getData(formularioResponse.data);
  const ubicacion = firstValue(formulario, ['ubicacion', 'Ubicacion']);
  assert.ok(ubicacion, 'formulario debe retornar ubicacion cuando Habilita_Ubicacion = 1');
  assert.equal(firstValue(ubicacion, ['habilitada', 'Habilitada']), true, 'ubicacion.habilitada debe ser true');

  const campos = firstValue(ubicacion, ['campos', 'Campos']);
  assert.ok(Array.isArray(campos), 'ubicacion.campos debe ser arreglo');
  for (const canonico of ['pais', 'departamento', 'municipio']) {
    assert.ok(
      campos.some((campo) => String(firstValue(campo, ['nombreCanonico', 'NombreCanonico'])).toLowerCase() === canonico),
      `ubicacion.campos debe incluir ${canonico}`
    );
  }

  const paisesResponse = await getJson(httpClient, config, headers, `/api/PlantillaRadicado/terceros/ubicacion/paises?idScript=${scenario.idScript}`);
  const paises = getData(paisesResponse.data);
  assert.ok(Array.isArray(paises), 'paises debe ser arreglo');
  assert.ok(paises.length > 0, 'paises debe retornar al menos una opcion real');

  const pais = paises.find((option) => Number(firstValue(option, ['id', 'Id'])) > 0);
  assert.ok(pais, 'debe existir pais con id > 0');
  const idPais = Number(firstValue(pais, ['id', 'Id']));

  const departamentosResponse = await getJson(
    httpClient,
    config,
    headers,
    `/api/PlantillaRadicado/terceros/ubicacion/departamentos?idScript=${scenario.idScript}&idPais=${idPais}`
  );
  const departamentos = getData(departamentosResponse.data);
  assert.ok(Array.isArray(departamentos), 'departamentos debe ser arreglo');
  assert.ok(departamentos.length > 0, 'departamentos debe retornar opciones reales para el pais');

  const departamento = departamentos.find((option) => Number(firstValue(option, ['id', 'Id'])) > 0);
  assert.ok(departamento, 'debe existir departamento con id > 0');
  const idDepartamento = Number(firstValue(departamento, ['id', 'Id']));

  const municipiosResponse = await getJson(
    httpClient,
    config,
    headers,
    `/api/PlantillaRadicado/terceros/ubicacion/municipios?idScript=${scenario.idScript}&idDepartamento=${idDepartamento}`
  );
  const municipios = getData(municipiosResponse.data);
  assert.ok(Array.isArray(municipios), 'municipios debe ser arreglo');
  assert.ok(municipios.length > 0, 'municipios debe retornar opciones reales para el departamento');

  const evidencePath = writeEvidence({
    issueKey: 'SCRUM-347',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    discovery: {
      idScript: scenario.idScript,
      plantillaValidacion: scenario.plantillaValidacion
    },
    formulario: {
      httpStatus: formularioResponse.statusCode,
      success: firstValue(formularioResponse.data, ['success', 'Success']),
      ubicacionHabilitada: firstValue(ubicacion, ['habilitada', 'Habilitada']),
      camposCanonicos: campos.map((campo) => firstValue(campo, ['nombreCanonico', 'NombreCanonico'])),
      requestId: firstValue(firstValue(formularioResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId'])
    },
    cascadas: {
      paises: {
        httpStatus: paisesResponse.statusCode,
        count: paises.length,
        selectedId: idPais,
        sample: sanitizeOptions(paises)
      },
      departamentos: {
        httpStatus: departamentosResponse.statusCode,
        count: departamentos.length,
        parentId: idPais,
        selectedId: idDepartamento,
        sample: sanitizeOptions(departamentos)
      },
      municipios: {
        httpStatus: municipiosResponse.statusCode,
        count: municipios.length,
        parentId: idDepartamento,
        sample: sanitizeOptions(municipios)
      }
    }
  });

  t.diagnostic(`SCRUM-347 evidence: ${evidencePath}`);
  t.diagnostic(`SCRUM-347 idScript=${scenario.idScript}, pais=${idPais}, departamento=${idDepartamento}`);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
});
