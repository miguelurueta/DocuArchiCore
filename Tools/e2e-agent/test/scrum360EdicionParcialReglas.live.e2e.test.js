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
const RUN_LIVE = process.env.RUN_SCRUM360_EDICION_PARCIAL_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const ID_SCRIPT = Number(process.env.SCRUM360_E2E_ID_SCRIPT || 794);
const ID_REGISTRO = Number(process.env.SCRUM360_E2E_ID_REGISTRO || 7);
const NOMBRE_VARIANTE_DIAGNOSTICO = process.env.SCRUM360_E2E_NOMBRE_VARIANTE || '';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM360_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
    ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')],
    {
      input: sql,
      encoding: 'utf8',
      env: {
        ...process.env,
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM360_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM360_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function sqlString(value) {
  return String(value ?? '').replace(/'/g, "''");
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

function readRecord(idRegistro = ID_REGISTRO) {
  const result = rows(`
    SELECT id_dest_ext, Nombre_Remitente, IDENTIFICACION, Direccion_Dest, CORREO_ELECTRONICO, Telefono, Pais, Departemento, Municipio
    FROM destinatario_externo
    WHERE id_dest_ext = ${Number(idRegistro)}
    LIMIT 1
  `);
  assert.equal(result.length, 1, `debe existir destinatario_externo ${idRegistro}`);
  const row = result[0];
  return {
    id_dest_ext: Number(row[0]),
    Nombre_Remitente: row[1],
    IDENTIFICACION: row[2],
    Direccion_Dest: row[3],
    CORREO_ELECTRONICO: row[4],
    Telefono: row[5],
    Pais: row[6],
    Departemento: row[7],
    Municipio: row[8]
  };
}

function restoreRecord(snapshot) {
  query(`
    UPDATE destinatario_externo
    SET Nombre_Remitente = '${sqlString(snapshot.Nombre_Remitente)}',
        IDENTIFICACION = '${sqlString(snapshot.IDENTIFICACION)}',
        Direccion_Dest = '${sqlString(snapshot.Direccion_Dest)}',
        CORREO_ELECTRONICO = '${sqlString(snapshot.CORREO_ELECTRONICO)}',
        Telefono = '${sqlString(snapshot.Telefono)}',
        Pais = '${sqlString(snapshot.Pais)}',
        Departemento = '${sqlString(snapshot.Departemento)}',
        Municipio = '${sqlString(snapshot.Municipio)}'
    WHERE id_dest_ext = ${Number(snapshot.id_dest_ext)}
    LIMIT 1
  `);
}

async function putTercero(httpClient, config, headers, campos, extras = {}) {
  return httpClient.request({
    method: 'PUT',
    url: joinUrl(config.baseUrl, `/api/PlantillaRadicado/terceros/${ID_REGISTRO}`),
    headers,
    data: {
      IdScript: ID_SCRIPT,
      ...extras,
      Campos: campos
    },
    validateStatus: () => true
  });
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

function discoverHomonymCandidate(original) {
  const candidateRows = rows(`
    SELECT id_dest_ext, Nombre_Remitente
    FROM destinatario_externo
    WHERE id_dest_ext <> ${ID_REGISTRO}
      AND Nombre_Remitente IS NOT NULL
      AND TRIM(Nombre_Remitente) <> ''
      AND UPPER(Nombre_Remitente) REGEXP '(^|[^A-Z0-9])(S[.]?[[:space:]]*A[.]?[[:space:]]*S[.]?|SAS|S[.]?[[:space:]]*A[.]?|LTDA|LTD|E[.]?[[:space:]]*S[.]?[[:space:]]*P[.]?|ESP|CIA|INC)($|[^A-Z0-9])'
    ORDER BY id_dest_ext
    LIMIT 300
  `);

  const candidates = candidateRows
    .map((row) => ({
      idRegistro: Number(row[0]),
      nombre: row[1],
      baseNormalizada: normalizeEnterpriseName(row[1])
    }))
    .filter((row) =>
      row.idRegistro > 0 &&
      row.baseNormalizada.length >= 3 &&
      row.baseNormalizada !== normalizeEnterpriseName(original.Nombre_Remitente) &&
      hasLegalSuffix(row.nombre));

  assert.ok(candidates.length > 0, 'debe existir candidato real para homonimia empresarial en edicion');
  return candidates[0];
}

function sanitize(response) {
  const duplicidad = firstValue(getData(response.data), ['duplicidad', 'Duplicidad']);
  const homonimia = firstValue(getData(response.data), ['homonimia', 'Homonimia']);
  return {
    statusCode: response.statusCode,
    success: firstValue(response.data, ['success', 'Success']),
    metaStatus: getMetaStatus(response.data),
    message: firstValue(response.data, ['message', 'Message']),
    duplicidadCodigoRegla: firstValue(duplicidad, ['codigoRegla', 'CodigoRegla']),
    homonimiaCodigoRegla: firstValue(homonimia, ['codigoRegla', 'CodigoRegla'])
  };
}

function getHomonimiaCandidateIds(response) {
  const homonimia = firstValue(getData(response.data), ['homonimia', 'Homonimia']) ??
    firstValue(getData(response.data), ['duplicidad', 'Duplicidad']);
  const candidatos = firstValue(homonimia, ['candidatos', 'Candidatos']) || [];
  return Array.isArray(candidatos)
    ? candidatos
        .map((candidate) => Number(firstValue(candidate, ['idRegistro', 'IdRegistro', 'id', 'Id'])))
        .filter((id) => Number.isFinite(id) && id > 0)
    : [];
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-360-edicion-parcial-reglas-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`);
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-360 E2E live matriz de edicion parcial filtra reglas por campos modificados', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM360_EDICION_PARCIAL_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM360_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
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

  const original = readRecord();
  const evidence = {
    executedAt: new Date().toISOString(),
    endpoint: `/api/PlantillaRadicado/terceros/${ID_REGISTRO}`,
    idScript: ID_SCRIPT,
    idRegistro: ID_REGISTRO,
    original: {
      ...original,
      CORREO_ELECTRONICO: '***redacted***'
    },
    cases: []
  };
  const failures = [];

  try {
    const cases = [
      {
        name: 'municipio_only',
        campos: { Municipio: original.Municipio === 'ACACIAS' ? 'VILLAVICENCIO' : 'ACACIAS' },
        expectStatus: 200,
        mustNotBe: ['TERCEROS_DUPLICIDAD_DETECTADA', 'TERCEROS_HOMONIMIA_REQUIERE_REVISION']
      },
      {
        name: 'correo_only',
        campos: { CORREO_ELECTRONICO: `scrum360.${Date.now()}@example.com` },
        expectStatus: 200,
        mustNotBe: ['TERCEROS_DUPLICIDAD_DETECTADA', 'TERCEROS_HOMONIMIA_REQUIERE_REVISION']
      },
      {
        name: 'full_payload_location_changed_rule_fields_unchanged',
        campos: {
          Nombre_Remitente: original.Nombre_Remitente,
          IDENTIFICACION: original.IDENTIFICACION,
          Direccion_Dest: original.Direccion_Dest,
          CORREO_ELECTRONICO: original.CORREO_ELECTRONICO,
          Telefono: original.Telefono,
          Pais: 'COLOMBIA',
          Departemento: 'META',
          Municipio: 'VILLAVICENCIO'
        },
        expectStatus: 200,
        mustNotBe: ['TERCEROS_DUPLICIDAD_DETECTADA', 'TERCEROS_HOMONIMIA_REQUIERE_REVISION']
      },
      {
        name: 'full_payload_without_real_changes',
        campos: {
          Nombre_Remitente: original.Nombre_Remitente,
          IDENTIFICACION: original.IDENTIFICACION,
          Direccion_Dest: original.Direccion_Dest,
          CORREO_ELECTRONICO: original.CORREO_ELECTRONICO,
          Telefono: original.Telefono,
          Pais: original.Pais,
          Departemento: original.Departemento,
          Municipio: original.Municipio
        },
        expectStatus: 200,
        mustNotBe: ['TERCEROS_DUPLICIDAD_DETECTADA', 'TERCEROS_HOMONIMIA_REQUIERE_REVISION']
      }
    ];

    for (const testCase of cases) {
      const response = await putTercero(httpClient, config, headers, testCase.campos);
      const result = sanitize(response);
      evidence.cases.push({
        name: testCase.name,
        expectedHttpStatus: testCase.expectStatus,
        response: result,
        changedFieldsSent: Object.keys(testCase.campos)
      });

      if (response.statusCode !== testCase.expectStatus) {
        failures.push(`${testCase.name}: expected HTTP ${testCase.expectStatus}, actual ${response.statusCode}, status=${result.metaStatus}`);
      }
      for (const blockedStatus of testCase.mustNotBe) {
        if (result.metaStatus === blockedStatus) {
          failures.push(`${testCase.name}: no debe disparar ${blockedStatus}`);
        }
      }

      restoreRecord(original);
    }

    if (NOMBRE_VARIANTE_DIAGNOSTICO) {
      const response = await putTercero(httpClient, config, headers, { Nombre_Remitente: NOMBRE_VARIANTE_DIAGNOSTICO });
      const result = sanitize(response);
      evidence.cases.push({
        name: 'nombre_variante_diagnostico',
        expectedHttpStatus: 'diagnostic',
        response: result,
        changedFieldsSent: ['Nombre_Remitente'],
        variant: NOMBRE_VARIANTE_DIAGNOSTICO,
        originalNormalized: normalizeEnterpriseName(original.Nombre_Remitente),
        variantNormalized: normalizeEnterpriseName(NOMBRE_VARIANTE_DIAGNOSTICO),
        candidatesReturned: getHomonimiaCandidateIds(response).length
      });

      restoreRecord(original);
    }

    const duplicateCandidate = rows(`
      SELECT IDENTIFICACION
      FROM destinatario_externo
      WHERE id_dest_ext <> ${ID_REGISTRO}
        AND IDENTIFICACION IS NOT NULL
        AND TRIM(IDENTIFICACION) <> ''
        AND IDENTIFICACION <> '${sqlString(original.IDENTIFICACION)}'
      ORDER BY id_dest_ext
      LIMIT 1
    `)[0]?.[0];
    assert.ok(duplicateCandidate, 'debe existir candidato real con identificacion para prueba negativa');

    const duplicateResponse = await putTercero(httpClient, config, headers, { IDENTIFICACION: duplicateCandidate });
    evidence.cases.push({
      name: 'identificacion_changed_to_existing_blocks',
      expectedHttpStatus: 409,
      response: sanitize(duplicateResponse),
      changedFieldsSent: ['IDENTIFICACION']
    });
    if (duplicateResponse.statusCode !== 409 || getMetaStatus(duplicateResponse.data) !== 'TERCEROS_DUPLICIDAD_DETECTADA') {
      failures.push(`identificacion_changed_to_existing_blocks: expected 409 TERCEROS_DUPLICIDAD_DETECTADA, actual ${duplicateResponse.statusCode} ${getMetaStatus(duplicateResponse.data)}`);
    }

    const homonymCandidate = discoverHomonymCandidate(original);
    const homonymName = buildHomonymVariant(homonymCandidate);
    const homonymResponse = await putTercero(httpClient, config, headers, { Nombre_Remitente: homonymName });
    const homonymCandidateIds = getHomonimiaCandidateIds(homonymResponse);
    evidence.cases.push({
      name: 'nombre_changed_to_homonym_requires_review',
      expectedHttpStatus: 409,
      response: sanitize(homonymResponse),
      changedFieldsSent: ['Nombre_Remitente'],
      candidateId: homonymCandidate.idRegistro,
      candidatesReturned: homonymCandidateIds.length
    });
    if (homonymResponse.statusCode !== 409 || getMetaStatus(homonymResponse.data) !== 'TERCEROS_HOMONIMIA_REQUIERE_REVISION') {
      failures.push(`nombre_changed_to_homonym_requires_review: expected 409 TERCEROS_HOMONIMIA_REQUIERE_REVISION, actual ${homonymResponse.statusCode} ${getMetaStatus(homonymResponse.data)}`);
    }
    if (!homonymCandidateIds.includes(homonymCandidate.idRegistro)) {
      failures.push('nombre_changed_to_homonym_requires_review: no retorno el candidato homonimo real esperado');
    }

    const confirmedResponse = await putTercero(
      httpClient,
      config,
      headers,
      { Nombre_Remitente: homonymName },
      {
        ConfirmarHomonimia: true,
        CodigoConfirmacionHomonimia: 'HOMONIMIA_NOMBRE_EMPRESARIAL',
        Homonimia: {
          Confirmada: true,
          CodigoRegla: 'HOMONIMIA_NOMBRE_EMPRESARIAL',
          CandidatosRevisados: [homonymCandidate.idRegistro]
        }
      }
    );
    evidence.cases.push({
      name: 'nombre_changed_to_homonym_with_valid_confirmation_persists',
      expectedHttpStatus: 200,
      response: sanitize(confirmedResponse),
      changedFieldsSent: ['Nombre_Remitente'],
      candidateId: homonymCandidate.idRegistro
    });
    if (confirmedResponse.statusCode !== 200 || getMetaStatus(confirmedResponse.data) !== 'TERCEROS_HOMONIMIA_CONFIRMADA') {
      failures.push(`nombre_changed_to_homonym_with_valid_confirmation_persists: expected 200 TERCEROS_HOMONIMIA_CONFIRMADA, actual ${confirmedResponse.statusCode} ${getMetaStatus(confirmedResponse.data)}`);
    }
    if (failures.length > 0) {
      assert.fail(`SCRUM-360 E2E regressions:\n${failures.join('\n')}`);
    }
  } finally {
    restoreRecord(original);
    const evidencePath = writeEvidence(evidence);
    console.log(`\nDetalle E2E SCRUM-360 edicion parcial: ${evidencePath}`);
    for (const item of evidence.cases) {
      console.log(`- ${item.name} expected=${item.expectedHttpStatus} actual=${item.response.statusCode} status=${item.response.metaStatus}`);
    }
  }
});
