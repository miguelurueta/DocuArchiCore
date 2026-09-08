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
const RUN_LIVE = process.env.RUN_TERCEROS_HOMONIMIA_EMPRESARIAL_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.TERCEROS_HOMONIMIA_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const MAX_CANDIDATES = Math.max(1, Number(process.env.TERCEROS_HOMONIMIA_MAX_CANDIDATES || 3));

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.TERCEROS_HOMONIMIA_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.TERCEROS_HOMONIMIA_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function getMetaStatus(payload) {
  return firstValue(firstValue(payload, ['meta', 'Meta']), ['status', 'Status']);
}

function getDuplicidad(payload) {
  const data = getData(payload);
  return firstValue(data, ['homonimia', 'Homonimia']) ?? firstValue(data, ['duplicidad', 'Duplicidad']) ?? null;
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

function discoverScenario() {
  const idScript = Number(process.env.TERCEROS_HOMONIMIA_ID_SCRIPT || 794);
  const scriptRows = rows(`
    SELECT rsa.Id_Script, pv.Id_Plantilla_Validacion, pv.Nombre_Plantilla
    FROM ra_script_actividades rsa
    INNER JOIN relacion_script_plantilla rsp
      ON rsp.script_actividades_id_script = rsa.Id_Script
    INNER JOIN plantilla_validacion pv
      ON pv.Id_Plantilla_Validacion = rsp.Plantilla_Validacion_Id_Plantilla_Validacion
    WHERE rsa.Id_Script = ${idScript}
      AND rsa.Estado_Script = 1
      AND pv.Estado_Plantilla = 1
    LIMIT 1
  `);
  assert.ok(scriptRows.length > 0, `debe existir script activo ${idScript}`);

  const [resolvedIdScript, idPlantillaValidacion, nombrePlantillaValidacion] = scriptRows[0];
  assert.match(nombrePlantillaValidacion, /^[A-Za-z_][A-Za-z0-9_]*$/);

  const metadataRows = rows(`
    SELECT Nombre_Campo, Tipo_Campo, Obligatorio_Campo, Campo_Primari_Key,
      Campo_Iidenti_pqr, Campo_nombre_pqr, Campo_correo_electrnico_pqr, Visible_Campo, Orden_Campos
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
    ORDER BY Orden_Campos
  `);
  assert.ok(metadataRows.length > 0, 'debe existir metadata real');

  const metadata = metadataRows.map((row) => ({
    nombre: row[0],
    tipo: row[1] || '',
    obligatorio: Number(row[2]) === 1,
    primaryKey: Number(row[3]) === 1,
    identificacion: Number(row[4]) === 1,
    nombreTercero: Number(row[5]) === 1,
    correo: Number(row[6]) === 1,
    visible: Number(row[7]) === 1,
    orden: Number(row[8])
  }));

  const primaryKey = metadata.find((campo) => campo.primaryKey)?.nombre;
  const campoIdentificacion = metadata.find((campo) => campo.identificacion)?.nombre;
  const campoNombre = metadata.find((campo) => campo.nombreTercero)?.nombre;
  assert.ok(primaryKey, 'debe existir campo primary key');
  assert.ok(campoIdentificacion, 'debe existir campo identificacion');
  assert.ok(campoNombre, 'debe existir campo nombre tercero');

  const ruleRows = rows(`
    SELECT r.codigo_regla, r.tipo_regla, r.accion, rc.codigo_normalizador, rc.codigo_comparador, cpv.Nombre_Campo
    FROM ra_tercero_regla_duplicidad r
    INNER JOIN ra_tercero_regla_duplicidad_campo rc ON rc.id_regla_duplicidad = r.id_regla_duplicidad
    INNER JOIN campos_plantilla_validacion cpv ON cpv.Id_campo_Plantilla = rc.id_campo_plantilla
    WHERE r.plantilla_validacion_id_plantilla_validacion = ${Number(idPlantillaValidacion)}
      AND r.codigo_regla = 'HOMONIMIA_NOMBRE_EMPRESARIAL'
      AND r.activo = 1
      AND rc.activo = 1
    ORDER BY rc.orden_llave
  `);
  assert.ok(ruleRows.length > 0, 'debe existir regla real HOMONIMIA_NOMBRE_EMPRESARIAL activa');

  return {
    idScript: Number(resolvedIdScript),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    primaryKey,
    campoIdentificacion,
    campoNombre,
    metadata,
    regla: {
      codigoRegla: ruleRows[0][0],
      tipoRegla: ruleRows[0][1],
      accion: ruleRows[0][2],
      normalizador: ruleRows[0][3],
      comparador: ruleRows[0][4],
      campo: ruleRows[0][5]
    }
  };
}

function normalizeEnterpriseName(value) {
  const withoutDiacritics = String(value || '')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toUpperCase()
    .replace(/[^A-Z0-9]+/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();

  const blocked = new Set(['SA', 'SAS', 'LTDA', 'LTD', 'ESP', 'INC', 'CIA', 'COMPANIA', 'EMPRESA']);
  return removeLegalSuffixTokenSequences(withoutDiacritics.split(' '))
    .filter((token) => token && !blocked.has(token))
    .join(' ')
    .replace(/\s+/g, ' ')
    .trim();
}

function removeLegalSuffixTokenSequences(tokens) {
  const result = [];
  for (let index = 0; index < tokens.length; index += 1) {
    const current = tokens[index];
    const next = tokens[index + 1];
    const third = tokens[index + 2];

    if (current === 'S' && next === 'A' && third === 'S') {
      index += 2;
      continue;
    }
    if (current === 'S' && next === 'A') {
      index += 1;
      continue;
    }
    if (current === 'E' && next === 'S' && third === 'P') {
      index += 2;
      continue;
    }

    result.push(current);
  }
  return result;
}

function hasLegalSuffix(value) {
  return /\b(S\.?\s*A\.?\s*S\.?|SAS|S\.?\s*A\.?|LTDA|LTD|E\.?\s*S\.?\s*P\.?|ESP|INC|CIA)\b/i.test(String(value || ''));
}

function buildHomonymVariant(candidate) {
  const base = candidate.baseNormalizada;
  assert.ok(base.length >= 3, `candidato ${candidate.idRegistro} debe normalizar a base empresarial`);

  if (/\bS\.?\s*A\.?\s*S\.?|\bSAS\b/i.test(candidate.nombre)) return `${base} S.A.`;
  if (/\bS\.?\s*A\.?/i.test(candidate.nombre)) return base;
  if (/\bLTDA|LTD\b/i.test(candidate.nombre)) return `${base} S.A.S.`;
  if (/\bCIA\b/i.test(candidate.nombre)) return base;
  if (/\bE\.?\s*S\.?\s*P\.?|ESP\b/i.test(candidate.nombre)) return `${base} S.A.`;
  return `${base} S.A.`;
}

function discoverRealCandidates(scenario) {
  const candidateRows = rows(`
    SELECT ${scenario.primaryKey}, ${scenario.campoNombre}, ${scenario.campoIdentificacion}
    FROM ${scenario.nombrePlantillaValidacion}
    WHERE ${scenario.campoNombre} IS NOT NULL
      AND TRIM(${scenario.campoNombre}) <> ''
      AND UPPER(${scenario.campoNombre}) REGEXP '(^|[^A-Z0-9])(S[.]?[[:space:]]*A[.]?[[:space:]]*S[.]?|SAS|S[.]?[[:space:]]*A[.]?|LTDA|LTD|E[.]?[[:space:]]*S[.]?[[:space:]]*P[.]?|ESP|CIA|INC)($|[^A-Z0-9])'
    ORDER BY ${scenario.primaryKey}
    LIMIT 300
  `);

  const candidates = candidateRows
    .map((row) => ({
      idRegistro: Number(row[0]),
      nombre: row[1],
      identificacion: row[2] || '',
      baseNormalizada: normalizeEnterpriseName(row[1])
    }))
    .filter((row) =>
      row.idRegistro > 0 &&
      row.baseNormalizada.length >= 3 &&
      row.baseNormalizada.split(' ').length <= 6 &&
      hasLegalSuffix(row.nombre))
    .sort((left, right) => {
      const preferred = ['TAX META', 'CLARO COLOMBIA', 'PROVENTO', 'ROJAS HERMANOS', 'ALMACENES DURAN DEL META', 'LOPEZ BUENO'];
      const leftIndex = preferred.indexOf(left.baseNormalizada);
      const rightIndex = preferred.indexOf(right.baseNormalizada);
      if (leftIndex !== -1 || rightIndex !== -1) {
        return (leftIndex === -1 ? 999 : leftIndex) - (rightIndex === -1 ? 999 : rightIndex);
      }
      return left.idRegistro - right.idRegistro;
    })
    .slice(0, MAX_CANDIDATES);

  assert.ok(candidates.length > 0, 'debe existir al menos un candidato real en destinatario_externo con sufijo juridico o sigla empresarial');
  return candidates;
}

function varcharLength(tipo) {
  const match = String(tipo || '').match(/^(?:N?VAR)?CHAR\((\d+)\)$/i);
  return match ? Number(match[1]) : null;
}

function fit(value, tipo) {
  const length = varcharLength(tipo);
  return length ? String(value).slice(0, length) : value;
}

function uniqueIdentification(index) {
  return `990${String(Date.now()).slice(-8)}${index}`.slice(0, 15);
}

function buildCampos(scenario, candidate, variantName, marker, index) {
  const campos = {};
  for (const campo of scenario.metadata) {
    if (campo.primaryKey) continue;
    if (!campo.obligatorio && !campo.identificacion && !campo.nombreTercero && !campo.correo) continue;
    const tipo = String(campo.tipo || '').toUpperCase();
    if (campo.identificacion) campos[campo.nombre] = fit(uniqueIdentification(index), campo.tipo);
    else if (campo.nombreTercero) campos[campo.nombre] = fit(variantName, campo.tipo);
    else if (campo.correo) campos[campo.nombre] = fit(`homonimia.${marker.toLowerCase()}.${index}@example.com`, campo.tipo);
    else if (tipo.startsWith('INT')) campos[campo.nombre] = 1;
    else if (tipo.startsWith('DECIMAL') || tipo.startsWith('NUMERIC') || tipo.startsWith('DOUBLE') || tipo.startsWith('FLOAT')) campos[campo.nombre] = 1;
    else if (tipo.startsWith('DATE')) campos[campo.nombre] = '2026-07-31';
    else if (tipo.startsWith('DATETIME')) campos[campo.nombre] = '2026-07-31T12:00:00';
    else campos[campo.nombre] = fit(`E2E HOMONIMIA ${marker}`, campo.tipo);
  }
  campos[scenario.campoNombre] = fit(variantName, scenario.metadata.find((campo) => campo.nombre === scenario.campoNombre)?.tipo);
  return campos;
}

function cleanupCreatedRecords(scenario, ids) {
  const uniqueIds = [...new Set(ids.filter((id) => Number(id) > 0).map(Number))];
  if (uniqueIds.length === 0 || process.env.TERCEROS_HOMONIMIA_KEEP_RECORDS === '1') return [];
  const deleted = [];
  for (const id of uniqueIds) {
    query(`
      DELETE FROM ${scenario.nombrePlantillaValidacion}
      WHERE ${scenario.primaryKey} = ${id}
      LIMIT 1
    `);
    deleted.push(id);
  }
  return deleted;
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'terceros-homonimia-empresarial-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

function sanitizeAttempt({ candidate, variantName, response, confirmed, createdId }) {
  const duplicidad = getDuplicidad(response.data);
  const candidatos = firstValue(duplicidad, ['candidatos', 'Candidatos']) || [];
  return {
    base: {
      idRegistro: candidate.idRegistro,
      nombre: candidate.nombre,
      baseNormalizada: candidate.baseNormalizada,
      identificacionLength: String(candidate.identificacion || '').length
    },
    varianteProbada: variantName,
    confirmado: confirmed,
    httpStatus: response.statusCode,
    success: firstValue(response.data, ['success', 'Success']),
    metaStatus: getMetaStatus(response.data),
    codigoRegla: firstValue(duplicidad, ['codigoRegla', 'CodigoRegla']),
    accion: firstValue(duplicidad, ['accion', 'Accion']),
    candidatosDetectados: Array.isArray(candidatos) ? candidatos.length : 0,
    createdId: createdId || 0
  };
}

test('E2E live valida fortaleza de homonimia empresarial con candidatos reales', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_TERCEROS_HOMONIMIA_EMPRESARIAL_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('TERCEROS_HOMONIMIA_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const candidates = discoverRealCandidates(scenario);
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const headers = {
    Authorization: `Bearer ${loginResult.token}`,
    Accept: 'application/json',
    'Content-Type': 'application/json'
  };

  const marker = `HOM_${Date.now()}`;
  const createdIds = [];
  const attempts = [];

  try {
    for (const [index, candidate] of candidates.entries()) {
      const variantName = buildHomonymVariant(candidate);
      const request = {
        IdScript: scenario.idScript,
        Campos: buildCampos(scenario, candidate, variantName, marker, index + 1)
      };
      const response = await httpClient.request({
        method: 'POST',
        url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
        headers,
        data: request
      });
      const createdId = response.statusCode === 200 ? Number(firstValue(getData(response.data), ['idRegistro', 'IdRegistro']) || 0) : 0;
      if (createdId > 0) createdIds.push(createdId);
      attempts.push(sanitizeAttempt({ candidate, variantName, response, confirmed: false, createdId }));

      assert.equal(response.statusCode, 409, JSON.stringify(response.data));
      assert.equal(getMetaStatus(response.data), 'TERCEROS_HOMONIMIA_REQUIERE_REVISION', JSON.stringify(response.data));
      assert.equal(firstValue(getDuplicidad(response.data), ['codigoRegla', 'CodigoRegla']), 'HOMONIMIA_NOMBRE_EMPRESARIAL');
    }

    const candidate = candidates[0];
    const variantName = buildHomonymVariant(candidate);
    const confirmedRequest = {
      IdScript: scenario.idScript,
      ConfirmarHomonimia: true,
      CodigoConfirmacionHomonimia: 'HOMONIMIA_NOMBRE_EMPRESARIAL',
      Homonimia: {
        Confirmada: true,
        CodigoRegla: 'HOMONIMIA_NOMBRE_EMPRESARIAL',
        CandidatosRevisados: [candidate.idRegistro]
      },
      Campos: buildCampos(scenario, candidate, variantName, marker, 99)
    };
    const confirmedResponse = await httpClient.request({
      method: 'POST',
      url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
      headers,
      data: confirmedRequest
    });
    const confirmedCreatedId = Number(firstValue(getData(confirmedResponse.data), ['idRegistro', 'IdRegistro']) || 0);
    if (confirmedCreatedId > 0) createdIds.push(confirmedCreatedId);
    attempts.push(sanitizeAttempt({ candidate, variantName, response: confirmedResponse, confirmed: true, createdId: confirmedCreatedId }));

    assert.equal(confirmedResponse.statusCode, 200, JSON.stringify(confirmedResponse.data));
    assert.equal(getMetaStatus(confirmedResponse.data), 'TERCEROS_HOMONIMIA_CONFIRMADA', JSON.stringify(confirmedResponse.data));
    assert.ok(confirmedCreatedId > 0, 'confirmacion debe crear un registro real para luego limpiarlo');
  } finally {
    const deletedIds = cleanupCreatedRecords(scenario, createdIds);
    const evidencePath = writeEvidence({
      executedAt: new Date().toISOString(),
      scenario: {
        idScript: scenario.idScript,
        idPlantillaValidacion: scenario.idPlantillaValidacion,
        tabla: scenario.nombrePlantillaValidacion,
        primaryKey: scenario.primaryKey,
        campoNombre: scenario.campoNombre,
        campoIdentificacion: scenario.campoIdentificacion,
        regla: scenario.regla
      },
      strength: {
        candidatosRealesEvaluados: candidates.length,
        intentosSinConfirmacion: attempts.filter((attempt) => !attempt.confirmado).length,
        confirmacionesValidas: attempts.filter((attempt) => attempt.confirmado && attempt.httpStatus === 200).length,
        registrosCreados: createdIds,
        registrosEliminados: deletedIds
      },
      attempts,
      cleanup: {
        keepRecords: process.env.TERCEROS_HOMONIMIA_KEEP_RECORDS === '1',
        deletedIds
      }
    });
    console.log(`\nDetalle E2E homonimia empresarial: ${evidencePath}`);
    for (const attempt of attempts) {
      console.log(`- ${attempt.confirmado ? 'CONFIRMADO' : 'REVISION'} base=${attempt.base.nombre} variante=${attempt.varianteProbada} http=${attempt.httpStatus} status=${attempt.metaStatus} candidatos=${attempt.candidatosDetectados} created=${attempt.createdId}`);
    }
  }
});
