const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');
const repoRoot = path.resolve(__dirname, '..', '..', '..');

const required = (name, value) => { assert.ok(value, `Precondición E2E faltante: ${name}`); return value; };
const first = (value, names) => {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
};
function decodeClaims(token) { return JSON.parse(Buffer.from(String(token).split('.')[1].replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8')); }
function connectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}
function queryRows(connection, sql) {
  const output = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')], {
    input: sql, encoding: 'utf8', env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) }, stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}
function config() {
  const cfg = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  cfg.baseUrl = process.env.E2E_BASE_URL || cfg.baseUrl;
  cfg.probe = { ...(cfg.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 120000) };
  return configForAuthProfile(cfg, 'instrumentosManager');
}
function redact(value) { return JSON.parse(JSON.stringify(value, (key, item) => /token|password|connection/i.test(key) ? '[REDACTED]' : item)); }
function sqlLiteral(value) { return `'${String(value).replace(/'/g, "''")}'`; }
function clone(value) { return JSON.parse(JSON.stringify(value)); }

test('SCRUM-401 E2E real crea expediente y muestra contrato persistido', async () => {
  required('E2E_INSTRUMENTOS_MANAGER_USER', process.env.E2E_INSTRUMENTOS_MANAGER_USER);
  required('E2E_INSTRUMENTOS_MANAGER_PASSWORD', process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD);
  const cfg = config(); const client = createHttpClient(cfg); const auth = await login(cfg, client);
  const claims = decodeClaims(required('JWT real', auth.token));
  const alias = required('claim defaulalias', first(claims, ['defaulalias']));
  const userId = Number(required('claim uid/usuarioid', first(claims, ['uid', 'usuarioid'])));
  const db = connectionString(alias);
  const seedRows = queryRows(db, `
SELECT te.ID_TIPO_EXPEDIENTE,te.REQUIERE_UNIDAD_CONSERVACION,
       tud.ID_TIPO_UNIDAD_DOCUMENTAL,i.id_instrumento,i.registro_organigrama_ID_ORGANIGRAMA,
       s.Areas_Depart_Radicacion_Codigo_Area,s.Id_Series,c.Id_tipos_ciclo_archivo,
       COALESCE(uc.ID_TIPO_UNIDAD,0)
FROM ra_tipo_expediente te
CROSS JOIN tipos_unidad_documental tud
JOIN ra_registro_instrumento_archivistico i ON i.Estado_instrumento=1 AND i.id_tipo_instrumento IN (1,2)
JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento
 AND ((i.id_tipo_instrumento=1 AND s.Tiempo_Ret_Arch_Gestion>0) OR (i.id_tipo_instrumento=2 AND s.Tiempo_Ret_Arch_Central>0))
JOIN ra_de_tipos_ciclos_archivo c ON c.estado_ciclo_archivo=i.id_tipo_instrumento
LEFT JOIN tipo_unidad_conservacion uc ON uc.ACTIVO_PARA_EXPEDIENTE=1
WHERE te.ESTADO_TIPO=1
  AND (te.REQUIERE_UNIDAD_CONSERVACION=0 OR uc.ID_TIPO_UNIDAD IS NOT NULL)
LIMIT 1`);
  const seed = required('combinación archivística real compatible', seedRows[0]);
  const marker = `SCRUM-401 E2E ${new Date().toISOString()}`;
  const request = {
    nombreExpediente: marker, aliasExpediente: marker,
    idTipoExpediente: Number(seed[0]), idTipoUnidadDocumental: Number(seed[2]),
    idInstrumento: Number(seed[3]), idCiclo: Number(seed[7]), idFondo: null,
    idOrganigrama: Number(seed[4]), idArea: Number(seed[5]), idSerie: Number(seed[6]),
    idSubSerie: null, fechaExtremaInicial: new Date().toISOString().slice(0, 10),
    fechaExtremaFinal: null, numeroFolios: 1, idResponsable: userId,
    idUnidadConservacion: Number(seed[1]) === 1 ? Number(seed[8]) : null
  };
  const response = await client.request({ method: 'POST', url: joinUrl(cfg.baseUrl, '/api/gestion-expedientes'),
    headers: { Accept: 'application/json', 'Content-Type': 'application/json', Authorization: `Bearer ${auth.token}` }, data: request });
  console.log('SCRUM-401 REQUEST REAL\n' + JSON.stringify(redact(request), null, 2));
  console.log('SCRUM-401 RESPONSE REAL\n' + JSON.stringify(redact({ httpStatus: response.statusCode, body: response.data }), null, 2));
  assert.equal(response.statusCode, 201, JSON.stringify(response.data));
  assert.equal(first(response.data, ['success']), true);
  const data = required('response.data', first(response.data, ['data']));
  const id = Number(required('data.idExpediente', first(data, ['idExpediente'])));
  const code = String(required('data.codigoUnico', first(data, ['codigoUnico'])));
  assert.match(code, /^\d{10,}$/);
  const persisted = queryRows(db, `SELECT e.ID_EXPEDIENTE,e.CODIGO_UNICO,e.CODIGO_LARGO,l.desc_op,e.ID_DISCO,r.RUTA FROM expediente_archivo e JOIN ra_log_expediente l ON l.ID_UNIDAD=e.ID_EXPEDIENTE JOIN ra_ruta_expediente r ON r.DISCO=e.ID_DISCO WHERE e.ID_EXPEDIENTE=${id} AND l.desc_op='CREA EXPEDIENTE' LIMIT 1`);
  assert.equal(persisted.length, 1, 'expediente y log deben quedar persistidos');
  assert.equal(persisted[0][1], code);
  const xmlPath = path.join(persisted[0][5].replace(/[\\/]+/g, path.sep), String(persisted[0][4]).padStart(9, '0'), String(id).padStart(9, '0') + '.xml');
  assert.ok(fs.existsSync(xmlPath), `XML real ausente: ${xmlPath}`);

  const cases = [];
  const add = (name, mutate, status = 400, code = null, layer = 'aspnet-model-binding') =>
    cases.push({ name, mutate, status, code, layer });
  const omit = (field) => (body) => { delete body[field]; };
  const set = (field, value) => (body) => { body[field] = value; };

  add('nombre obligatorio omitido', omit('nombreExpediente'));
  add('nombre whitespace', set('nombreExpediente', '   '));
  add('nombre longitud 121', set('nombreExpediente', 'N'.repeat(121)));
  add('alias longitud 121', set('aliasExpediente', 'A'.repeat(121)));
  for (const field of ['idTipoExpediente', 'idTipoUnidadDocumental', 'idInstrumento', 'idCiclo', 'idOrganigrama', 'idArea', 'idSerie']) {
    add(`${field} obligatorio omitido`, omit(field));
    add(`${field} cero`, set(field, 0));
    add(`${field} tipo string`, set(field, 'NO-ES-ENTERO'));
  }
  for (const field of ['idFondo', 'idSubSerie', 'idResponsable', 'idUnidadConservacion']) {
    add(`${field} cero`, set(field, 0), 400, 'EXPEDIENTE_REQUEST_INVALID', 'domain');
    add(`${field} negativo`, set(field, -1), 400, 'EXPEDIENTE_REQUEST_INVALID', 'domain');
    add(`${field} tipo string`, set(field, 'NO-ES-ENTERO'));
  }
  add('fecha inicial obligatoria omitida', omit('fechaExtremaInicial'), 400, 'EXPEDIENTE_DATES_INVALID', 'domain');
  add('fecha inicial formato inválido', set('fechaExtremaInicial', 'NO-ES-FECHA'));
  add('fecha final formato inválido', set('fechaExtremaFinal', 'NO-ES-FECHA'));
  add('fechas invertidas', (body) => { body.fechaExtremaInicial = '2026-09-18'; body.fechaExtremaFinal = '2026-09-17'; }, 400, 'EXPEDIENTE_DATES_INVALID', 'domain');
  add('folios negativos', set('numeroFolios', -1));
  add('folios tipo string', set('numeroFolios', 'NO-ES-ENTERO'));
  add('nombre tipo numérico', set('nombreExpediente', 123));
  add('alias tipo numérico', set('aliasExpediente', 123));
  add('tipo expediente inexistente', set('idTipoExpediente', 2147483647), 422, 'EXPEDIENTE_REFERENCE_INVALID', 'domain');
  add('tipo unidad documental inexistente', set('idTipoUnidadDocumental', 2147483647), 422, 'EXPEDIENTE_REFERENCE_INVALID', 'domain');
  add('instrumento inexistente', set('idInstrumento', 2147483647), 404, 'EXPEDIENTE_INSTRUMENT_NOT_FOUND', 'domain');
  add('ciclo incompatible', set('idCiclo', 2147483647), 422, 'EXPEDIENTE_REFERENCE_INVALID', 'domain');
  add('organigrama incompatible', set('idOrganigrama', 2147483647), 422, 'EXPEDIENTE_REFERENCE_INVALID', 'domain');
  add('área incompatible', set('idArea', 2147483647), 422, 'EXPEDIENTE_REFERENCE_INVALID', 'domain');
  add('serie incompatible', set('idSerie', 2147483647), 422, 'EXPEDIENTE_CLASSIFICATION_INVALID', 'domain');
  add('subserie incompatible', set('idSubSerie', 2147483647), 422, 'EXPEDIENTE_CLASSIFICATION_INVALID', 'domain');
  add('fondo inexistente', set('idFondo', 2147483647), 422, 'EXPEDIENTE_REFERENCE_INVALID', 'domain');
  add('responsable inexistente', set('idResponsable', 2147483647), 422, 'EXPEDIENTE_REFERENCE_INVALID', 'domain');
  add('unidad conservación inexistente', set('idUnidadConservacion', 2147483647), 422, 'EXPEDIENTE_REFERENCE_INVALID', 'domain');

  const validationContracts = [];
  for (let index = 0; index < cases.length; index += 1) {
    const current = cases[index];
    const body = clone(request);
    body.nombreExpediente = `${marker} MATRIX ${String(index + 1).padStart(2, '0')}`;
    body.aliasExpediente = null;
    current.mutate(body);
    const actual = await client.request({ method: 'POST', url: joinUrl(cfg.baseUrl, '/api/gestion-expedientes'),
      headers: { Accept: 'application/json', 'Content-Type': 'application/json', Authorization: `Bearer ${auth.token}` }, data: body });
    assert.equal(actual.statusCode, current.status, `${current.name}: ${JSON.stringify(actual.data)}`);
    const actualCode = first(actual.data, ['message']);
    if (current.code) {
      assert.equal(first(actual.data, ['success']), false, current.name);
      assert.equal(actualCode, current.code, current.name);
    }
    validationContracts.push({ case: current.name, layer: current.layer, request: redact(body),
      response: redact({ httpStatus: actual.statusCode, code: actualCode ?? null, body: actual.data }) });
  }
  console.log('SCRUM-401 MATRIZ REAL DE VALIDACIONES\n' + JSON.stringify(validationContracts.map(x => ({
    case: x.case, layer: x.layer, httpStatus: x.response.httpStatus, code: x.response.code
  })), null, 2));
  const rejectedRows = queryRows(db, `SELECT COUNT(*) FROM expediente_archivo WHERE TEMA_EXPEDIENTE LIKE ${sqlLiteral(marker + ' MATRIX %')}`);
  assert.equal(Number(rejectedRows[0]?.[0]), 0, 'ningún request de la matriz debe crear expedientes');

  const evidence = { issueKey: 'SCRUM-401', executedAtUtc: new Date().toISOString(), request: redact(request),
    response: redact({ httpStatus: response.statusCode, body: response.data }),
    validationContracts,
    verification: { idExpediente: id, codigoUnico: code, log: persisted[0][3], xmlExists: true,
      rejectedRows: 0, validationCases: validationContracts.length } };
  const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-401-crear-expediente-live');
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(evidence, null, 2));
});
