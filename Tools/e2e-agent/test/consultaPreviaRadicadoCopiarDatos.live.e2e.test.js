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
const RUN_LIVE = process.env.RUN_CONSULTA_PREVIA_COPIAR_DATOS_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.CONSULTA_PREVIA_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const reportDir = path.resolve(__dirname, '..', 'reports', 'consulta-previa-radicado-copiar-datos');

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
  const configuredRadicado = process.env.CONSULTA_PREVIA_COPIAR_RADICADO || process.env.CONSULTA_PREVIA_DETALLE_RADICADO;
  const configuredId = Number(process.env.CONSULTA_PREVIA_COPIAR_ID_PLANTILLA || process.env.CONSULTA_PREVIA_ID_PLANTILLA || 0);
  if (configuredRadicado && configuredId > 0) {
    return withReferenciasEspeciales({
      radicado: configuredRadicado,
      idPlantillaOrigen: configuredId,
      idPlantillaDestino: Number(process.env.CONSULTA_PREVIA_COPIAR_ID_PLANTILLA_DESTINO || configuredId),
      tipo: process.env.CONSULTA_PREVIA_COPIAR_TIPO || process.env.CONSULTA_PREVIA_TIPO || 'entrante',
      source: 'env'
    });
  }

  const candidates = rows(`
    SELECT
      r.Consecutivo_Rad,
      r.System_Plantilla_Radicado_id_Plantilla,
      'entrante' AS tipo,
      r.id_Radicado,
      COUNT(d.id_detalle_plantilla_radicado) AS camposVisibles
    FROM rad_gestion r
    INNER JOIN detalle_plantilla_radicado d
      ON d.System_Plantilla_Radicado_id_Plantilla = r.System_Plantilla_Radicado_id_Plantilla
    INNER JOIN destinatario_externo de
      ON de.id_Dest_Ext = r.Remit_Dest_Interno_id_Remit_Dest_Int
    INNER JOIN remit_dest_interno rdi
      ON rdi.id_Remit_Dest_Int = r.Destinatario_Externo_id_Dest_Ext
    WHERE r.System_Plantilla_Radicado_id_Plantilla IS NOT NULL
      AND r.Consecutivo_Rad IS NOT NULL
      AND r.Consecutivo_Rad <> ''
      AND COALESCE(d.Estado_Campo, 0) = 1
      AND d.Campo_Plantilla IS NOT NULL
      AND d.Campo_Plantilla <> ''
      AND COALESCE(r.Destinatario_Externo_id_Dest_Ext, 0) > 0
      AND COALESCE(r.Remit_Dest_Interno_id_Remit_Dest_Int, 0) > 0
      AND rdi.Estado_Usuario = 1
      AND TRIM(de.Nombre_Remitente) = TRIM(r.Remitente_Cor)
      AND TRIM(rdi.Nombre_Remitente) = TRIM(r.Destinatario_Cor)
      AND EXISTS (SELECT 1 FROM system_plantilla_radicado p WHERE p.id_Plantilla = r.System_Plantilla_Radicado_id_Plantilla AND UPPER(TRIM(p.Tipo_Plantilla)) = 'RADICACION ENTRANTE' AND p.Estado_Plantilla = 1 AND UPPER(p.Nombre_Plantilla_Radicado) = 'RAD_GESTION')
    GROUP BY r.Consecutivo_Rad, r.System_Plantilla_Radicado_id_Plantilla, 'entrante', r.id_Radicado
    HAVING camposVisibles > 0
    ORDER BY r.id_Radicado DESC
    LIMIT 1
  `);

  assert.ok(candidates.length > 0, 'debe existir un radicado real con plantilla y campos visibles');
  const [radicado, idPlantilla, tipo, idRadicado, camposVisibles] = candidates[0];
  return withReferenciasEspeciales({
    radicado,
    idPlantillaOrigen: Number(idPlantilla),
    idPlantillaDestino: Number(idPlantilla),
    tipo: tipo || 'entrante',
    idRadicado: Number(idRadicado),
    camposVisibles: Number(camposVisibles),
    source: 'rad_gestion + detalle_plantilla_radicado'
  });
}

function withReferenciasEspeciales(scenario) {
  assert.equal(String(scenario.tipo).toLowerCase(), 'entrante', 'el mapeo real de este runner sólo está acreditado para entrante');
  const referencias = rows(`
    SELECT
      r.Remit_Dest_Interno_id_Remit_Dest_Int,
      r.Destinatario_Externo_id_Dest_Ext
    FROM rad_gestion r
    INNER JOIN destinatario_externo de
      ON de.id_Dest_Ext = r.Remit_Dest_Interno_id_Remit_Dest_Int
    INNER JOIN remit_dest_interno rdi
      ON rdi.id_Remit_Dest_Int = r.Destinatario_Externo_id_Dest_Ext
    WHERE r.System_Plantilla_Radicado_id_Plantilla = ${Number(scenario.idPlantillaOrigen)}
      AND r.Consecutivo_Rad = '${String(scenario.radicado).replace(/'/g, "''")}'
      AND COALESCE(r.Destinatario_Externo_id_Dest_Ext, 0) > 0
      AND COALESCE(r.Remit_Dest_Interno_id_Remit_Dest_Int, 0) > 0
      AND rdi.Estado_Usuario = 1
      AND TRIM(de.Nombre_Remitente) = TRIM(r.Remitente_Cor)
      AND TRIM(rdi.Nombre_Remitente) = TRIM(r.Destinatario_Cor)
      AND EXISTS (SELECT 1 FROM system_plantilla_radicado p WHERE p.id_Plantilla = r.System_Plantilla_Radicado_id_Plantilla AND UPPER(TRIM(p.Tipo_Plantilla)) = 'RADICACION ENTRANTE' AND p.Estado_Plantilla = 1 AND UPPER(p.Nombre_Plantilla_Radicado) = 'RAD_GESTION')
    LIMIT 1
  `);

  assert.equal(referencias.length, 1, 'el escenario debe tener tercero externo existente y destinatario interno activo');
  const [idTerceroExterno, idRemitenteInterno] = referencias[0];
  return {
    ...scenario,
    referenciasEspeciales: {
      idTerceroExterno: Number(idTerceroExterno),
      idRemitenteInterno: Number(idRemitenteInterno)
    }
  };
}

async function postCopiarDatos(config, client, token, body, extraHeaders = {}) {
  return client.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/radicacion/consulta-previa/copiar-datos'),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json',
      ...extraHeaders
    },
    data: body
  });
}

async function getDetalle(config, client, token, scenario) {
  const qs = new URLSearchParams({
    idPlantilla: String(scenario.idPlantillaOrigen),
    tipo: scenario.tipo
  });
  return client.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/radicacion/consulta-previa/${encodeURIComponent(scenario.radicado)}/detalle?${qs}`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
}

function assertNoLegacyArtifacts(payload) {
  const text = JSON.stringify(payload);
  for (const forbidden of ['GridView', 'UpdatePanel', 'Button_', 'Hidden_', 'FindControl', '__doPostBack', 'GridviewScrollItem_line_cort_tr_flex']) {
    assert.equal(text.includes(forbidden), false, `payload no debe contener ${forbidden}`);
  }
  assert.equal(/<\s*(table|div|input|select|span|script)\b/i.test(text), false, 'payload no debe contener HTML WebForms');
  assert.equal(/\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE)\b/i.test(text), false, 'payload no debe exponer SQL');
  assert.equal(/[A-Za-z]:\\/.test(text), false, 'payload no debe exponer rutas fisicas Windows');
  assert.equal(/connection\s*string|password|bearer\s+[A-Za-z0-9._-]+/i.test(text), false, 'payload no debe exponer secretos');
}

function canonicalField(field) {
  return String(firstValue(field, ['nombreCanonico', 'NombreCanonico']) ?? '');
}

function fieldValue(field) {
  return firstValue(field, ['valor', 'Valor']);
}

function fieldReference(field) {
  return firstValue(field, ['referencia', 'Referencia']) ?? null;
}

function assertReferenciaEspecial(field, expected) {
  const referencia = fieldReference(field);
  assert.ok(referencia, `${expected.rol} debe incluir referencia`);
  assert.equal(String(firstValue(referencia, ['rol', 'Rol'])), expected.rol);
  assert.equal(String(firstValue(referencia, ['tipo', 'Tipo'])), expected.tipo);
  assert.equal(Number(firstValue(referencia, ['id', 'Id'])), expected.id);
  assert.equal(String(firstValue(referencia, ['nombreCampoIdDestino', 'NombreCampoIdDestino'])), expected.nombreCampoIdDestino);
}

function removeRequestIds(value) {
  if (Array.isArray(value)) {
    return value.map(removeRequestIds);
  }

  if (value && typeof value === 'object') {
    return Object.fromEntries(
      Object.entries(value)
        .filter(([key]) => key.toLowerCase() !== 'requestid')
        .map(([key, child]) => [key, removeRequestIds(child)])
    );
  }

  return value;
}

function bodyForScenario(scenario, overrides = {}) {
  return {
    radicadoOrigen: scenario.radicado,
    idPlantillaOrigen: scenario.idPlantillaOrigen,
    idPlantillaDestino: scenario.idPlantillaDestino,
    tipoDestino: scenario.tipo,
    modo: 'remplaza',
    ...overrides
  };
}

function writeEvidence(evidence) {
  fs.mkdirSync(reportDir, { recursive: true });
  const filePath = path.join(reportDir, `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`);
  fs.writeFileSync(filePath, JSON.stringify(evidence, null, 2));
  return filePath;
}

test('SCRUM-391 E2E live referencias especiales de copiar datos consulta previa', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_CONSULTA_PREVIA_COPIAR_DATOS_LIVE_E2E=1 y DB real para ejecutar' }, async (t) => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('CONSULTA_PREVIA_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const config = loadLiveConfig();
  const scenario = discoverScenario();
  const httpClient = createHttpClient(config);
  const auth = await login(config, httpClient);
  const client = createHttpClient({ ...config, token: auth.token });
  const validacionesNegativas = [];

  const detalleAntes = await getDetalle(config, client, auth.token, scenario);
  assert.equal(detalleAntes.statusCode, 200);
  const detalleAntesTexto = JSON.stringify(removeRequestIds(getData(detalleAntes.data)));

  const response = await postCopiarDatos(config, client, auth.token, bodyForScenario(scenario));
  assert.equal(response.statusCode, 200);
  assert.equal(getSuccess(response.data), true);
  assertNoLegacyArtifacts(response.data);

  const data = getData(response.data);
  const campos = getArray(data, ['campos', 'Campos']);
  const camposNoMapeados = getArray(data, ['camposNoMapeados', 'CamposNoMapeados']);
  const meta = firstValue(response.data, ['meta', 'Meta']) ?? {};
  assert.equal(String(firstValue(data, ['radicadoOrigen', 'RadicadoOrigen'])), scenario.radicado);
  assert.equal(Number(firstValue(data, ['idPlantillaOrigen', 'IdPlantillaOrigen'])), scenario.idPlantillaOrigen);
  assert.equal(Number(firstValue(data, ['idPlantillaDestino', 'IdPlantillaDestino'])), scenario.idPlantillaDestino);
  assert.equal(String(firstValue(data, ['tipoDestino', 'TipoDestino'])).toLowerCase(), scenario.tipo.toLowerCase());
  assert.equal(String(firstValue(data, ['modo', 'Modo'])).toLowerCase(), 'remplaza');
  assert.ok(campos.length > 0, 'copiar datos debe devolver campos reales mapeados');
  assert.ok(Array.isArray(camposNoMapeados), 'camposNoMapeados debe ser array');
  assert.ok(firstValue(data, ['requestId', 'RequestId']), 'data debe incluir requestId');
  assert.ok(firstValue(meta, ['requestId', 'RequestId']), 'meta debe incluir requestId');

  const forbiddenCanonicos = new Set(['radicado', 'codigoBarras', 'fechaRadicacion', 'idRadicado', 'idPlantilla', 'tipo', 'idExpedienteActual', 'idEstadoRadicado', 'idTarea', 'acciones']);
  assert.equal(campos.some((campo) => forbiddenCanonicos.has(canonicalField(campo))), false, 'no debe copiar campos operativos como nuevo radicado');

  const referenciasEsperadas = [
    {
      nombreCanonico: 'remitente',
      rol: 'remitente',
      tipo: 'tercero_externo',
      id: scenario.referenciasEspeciales.idTerceroExterno,
      nombreCampoIdDestino: 'Destinatario_Externo_id_Dest_Ext'
    },
    {
      nombreCanonico: 'destinatario',
      rol: 'destinatario',
      tipo: 'remitente_interno',
      id: scenario.referenciasEspeciales.idRemitenteInterno,
      nombreCampoIdDestino: 'Remit_Dest_Interno_id_Remit_Dest_Int'
    }
  ];
  for (const expected of referenciasEsperadas) {
    const campo = campos.find((candidate) => canonicalField(candidate).toLowerCase() === expected.nombreCanonico);
    assert.ok(campo, `${expected.nombreCanonico} debe estar mapeado en el escenario E2E`);
    assertReferenciaEspecial(campo, expected);
  }
  for (const campo of campos.filter((candidate) => !referenciasEsperadas.some((expected) => expected.nombreCanonico === canonicalField(candidate).toLowerCase()))) {
    assert.equal(fieldReference(campo), null, `el campo no especial ${canonicalField(campo)} no debe incluir referencia`);
  }

  const overwriteTarget = campos.find((campo) => {
    const value = fieldValue(campo);
    return value != null && String(value).trim() !== '';
  }) ?? campos[0];
  const overwriteKey = canonicalField(overwriteTarget);
  const overwriteResponse = await postCopiarDatos(
    config,
    client,
    auth.token,
    bodyForScenario(scenario, { camposDestinoActuales: { [overwriteKey]: `__SCRUM353_VALOR_PREVIO_${Date.now()}__` } })
  );
  assert.equal(overwriteResponse.statusCode, 200);
  const overwriteData = getData(overwriteResponse.data);
  assert.equal(firstValue(overwriteData, ['requiereConfirmacionSobrescritura', 'RequiereConfirmacionSobrescritura']), true);
  assert.ok(
    getArray(overwriteData, ['campos', 'Campos']).some((campo) => canonicalField(campo) === overwriteKey && firstValue(campo, ['sobrescribeValorExistente', 'SobrescribeValorExistente']) === true),
    'debe marcar el campo con riesgo de sobrescritura'
  );

  const detalleDespues = await getDetalle(config, client, auth.token, scenario);
  assert.equal(detalleDespues.statusCode, 200);
  assert.equal(JSON.stringify(removeRequestIds(getData(detalleDespues.data))), detalleAntesTexto, 'copiar datos no debe mutar el detalle del radicado origen');

  const modoInvalido = await postCopiarDatos(config, client, auth.token, bodyForScenario(scenario, { modo: 'mergeLegacy' }));
  const noExiste = await postCopiarDatos(config, client, auth.token, bodyForScenario(scenario, { radicadoOrigen: `SCRUM353-NO-EXISTE-${Date.now()}` }));
  const plantillaDestinoInvalida = await postCopiarDatos(config, client, auth.token, bodyForScenario(scenario, { idPlantillaDestino: 0 }));
  const noTokenClient = createHttpClient(config);
  const sinToken = await noTokenClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/radicacion/consulta-previa/copiar-datos'),
    headers: {
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: bodyForScenario(scenario)
  });

  assert.equal(modoInvalido.statusCode, 400);
  assert.equal(noExiste.statusCode, 404);
  assert.equal(plantillaDestinoInvalida.statusCode, 400);
  assert.equal(sinToken.statusCode, 401);
  assertNoLegacyArtifacts(modoInvalido.data);
  assertNoLegacyArtifacts(noExiste.data);
  assertNoLegacyArtifacts(plantillaDestinoInvalida.data);

  validacionesNegativas.push(
    { escenario: 'modo invalido', statusCode: modoInvalido.statusCode },
    { escenario: 'radicado inexistente', statusCode: noExiste.statusCode },
    { escenario: 'plantilla destino invalida', statusCode: plantillaDestinoInvalida.statusCode },
    { escenario: 'sin token', statusCode: sinToken.statusCode }
  );

  if (process.env.CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS) {
    const sinDefaultAlias = await postCopiarDatos(config, client, process.env.CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS, bodyForScenario(scenario));
    assert.equal(sinDefaultAlias.statusCode, 400);
    validacionesNegativas.push({ escenario: 'sin defaulalias', statusCode: sinDefaultAlias.statusCode });
  } else {
    validacionesNegativas.push({ escenario: 'sin defaulalias', statusCode: 'bloqueado_sin_jwt_fixture' });
  }

  const evidencePath = writeEvidence({
    issueKey: 'SCRUM-391',
    endpoint: '/api/radicacion/consulta-previa/copiar-datos',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    discovery: scenario,
    login: {
      statusCode: auth.statusCode,
      durationMs: auth.durationMs
    },
    radicadoOrigen: scenario.radicado,
    idPlantillaOrigen: scenario.idPlantillaOrigen,
    idPlantillaDestino: scenario.idPlantillaDestino,
    tipoDestino: scenario.tipo,
    modo: 'remplaza',
    statusCode: response.statusCode,
    success: true,
    camposMapeadosCount: campos.length,
    camposNoMapeadosCount: camposNoMapeados.length,
    campoSobrescrituraProbado: overwriteKey,
    requiereConfirmacionSobrescritura: firstValue(overwriteData, ['requiereConfirmacionSobrescritura', 'RequiereConfirmacionSobrescritura']),
    referenciasEspeciales: referenciasEsperadas.map(({ nombreCanonico, rol, tipo, nombreCampoIdDestino }) => ({ nombreCanonico, rol, tipo, nombreCampoIdDestino, validada: true })),
    noPersisteMutacionOrigen: true,
    requestId: firstValue(data, ['requestId', 'RequestId']) || firstValue(meta, ['requestId', 'RequestId']),
    resultadoValidacionesNegativas: validacionesNegativas
  });

  t.diagnostic(`SCRUM-391 evidence: ${evidencePath}`);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
});
