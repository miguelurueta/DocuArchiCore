const test = require('node:test');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const { execFileSync } = require('node:child_process');
const { check, equal, validateFixtures, runLifecycle, mappings } = require('../src/scrum427ExpedienteLifecycle');

// Opt-in must be present in the invoking environment; merely loading .env must not enable writes.
test('SCRUM-427 registro -> consulta -> edicion -> consulta, API y SQL reales', {
  skip: process.env.SCRUM427_LIVE !== '1' ? 'PENDIENTE: requiere ambiente/cuenta autorizados y SCRUM427_LIVE=1' : false
}, async () => {
  const { login } = require('../src/auth');
  const { loadConfig, configForAuthProfile } = require('../src/config');
  const { createHttpClient } = require('../src/httpClient');
  const { joinUrl } = require('../src/utils');
  const { mask } = require('../src/masking');
  const marker = `SCRUM427-${Date.now()}-${crypto.randomBytes(3).toString('hex')}`;
  const reportDir = path.resolve(__dirname, '../reports/scrum-427-expediente-lifecycle', marker);
  const evidence = { issueKey: 'SCRUM-427', marker, status: 'preflight', transport: 'real-http-and-mysql',
    startedAtUtc: new Date().toISOString(), requests: [], createdIds: [], scenarios: [] };
  const save = async () => {
    fs.mkdirSync(reportDir, { recursive: true });
    fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(mask(evidence), null, 2));
  };
  const envRequired = name => { check(Boolean(process.env[name]), `variable ${name}`); return process.env[name]; };
  try {
    const cfg = configForAuthProfile(loadConfig(envRequired('E2E_CONFIG')),
      process.env.E2E_AUTH_PROFILE || 'instrumentosManager');
    cfg.baseUrl = process.env.E2E_BASE_URL || cfg.baseUrl;
    const normalizeUrl = value => new URL(value).href.replace(/\/$/, '');
    equal(normalizeUrl(cfg.baseUrl), normalizeUrl(envRequired('SCRUM427_AUTHORIZED_BASE_URL')), 'ambiente autorizado');
    check(new URL(cfg.baseUrl).username === '' && new URL(cfg.baseUrl).password === '', 'URL sin credenciales');
    cfg.probe = { ...cfg.probe, disableKeepAlive: true, timeoutMs: 120000 };
    const client = createHttpClient(cfg);
    const fixtures = JSON.parse(fs.readFileSync(envRequired('SCRUM427_FIXTURE_FILE'), 'utf8'));
    validateFixtures(fixtures);
    const db = envRequired('SCRUM307_MYSQL_CONNECTION_STRING');
    // Reuse existing query script; this wrapper never allows SQL writes or multiple statements.
    function query(sql, jsonHex = false) {
      check(/^SELECT\s/i.test(sql.trim()) && !sql.includes(';'), 'SQL de comprobacion solo SELECT');
      try {
        const script = path.resolve(__dirname, '../src/mysqlQuery.ps1').replace(/'/g, "''");
        const raw = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass',
          '-Command', `[Console]::InputEncoding = [System.Text.UTF8Encoding]::new($false); & '${script}' -OutputFormat ${jsonHex ? 'JsonHex' : 'Tsv'}`], {
          input: sql, encoding: 'utf8', timeout: 150000,
          env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: db },
          stdio: ['pipe', 'pipe', 'pipe'], windowsHide: true
        }).trim();
        return raw ? raw.split(/\r?\n/).map(line => line.split('\t')) : [];
      } catch { throw new Error('SCRUM427_MYSQL_QUERY_FAILED'); }
    }
    // HEX transport preserves null, empty string, tabs, newlines and latin1 text
    // without depending on PowerShell's console encoding.
    const literal = value => `CONVERT(0x${Buffer.from(String(value), 'utf8').toString('hex')} USING utf8)`;
    const identifier = name => '`' + String(name).replace(/`/g, '``') + '`';
    const decode = value => Buffer.from(value, 'hex').toString('utf8');
    const jsonQuery = sql => query(sql, true).map(row => JSON.parse(decode(row[0])));
    const metadata = jsonQuery(`SELECT COLUMN_NAME AS name,COLUMN_DEFAULT AS \`default\`,DATA_TYPE AS type,EXTRA AS extra
FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='expediente_archivo' ORDER BY ORDINAL_POSITION`);
    check(metadata.length > 0, 'tabla expediente_archivo disponible');
    const columnNames = metadata.map(x => x.name);
    for (const column of ['ID_EXPEDIENTE', 'CODIGO_UNICO', 'fecha_registro', ...Object.values(mappings)])
      check(columnNames.includes(column), `esquema ${column}`);
    const auth = process.env.E2E_BEARER_TOKEN ? { token: process.env.E2E_BEARER_TOKEN } : await login(cfg, client);
    const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
    const userId = Number(claims.uid || claims.usuarioid);
    const companyId = Number(claims.emp || claims.empresaid || claims.empresaId);
    check(Number.isSafeInteger(userId) && userId > 0 && Number.isSafeInteger(companyId) && companyId > 0, 'contexto usuario/empresa JWT');
    equal(userId, Number(envRequired('SCRUM427_AUTHORIZED_USER_ID')), 'cuenta autorizada');
    equal(claims.db || claims.defaulalias, envRequired('SCRUM427_AUTHORIZED_ALIAS'), 'alias autorizado');
    const database = decode(query('SELECT HEX(DATABASE())')[0][0]);
    equal(database, envRequired('SCRUM427_AUTHORIZED_DATABASE'), 'base de comprobacion autorizada');
    // Bind verification DB to API writes through author, company and unique run marker.
    // Wrong DB must fail, never silently fall back to another database.
    evidence.account = { userId, companyId };
    evidence.commit = execFileSync('git', ['rev-parse', 'HEAD'], { encoding: 'utf8', windowsHide: true }).trim();
    evidence.workingTree = 'local; el commit no acredita despliegue de la API';
    await save();
    async function api(method, route, body, expectedStatus, expectedCode) {
      const response = await client.request({
        method, url: joinUrl(cfg.baseUrl, route),
        headers: { Accept: 'application/json', Authorization: `Bearer ${auth.token}`,
          ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
        ...(body === undefined ? {} : { data: body })
      });
      const requestId = response.data?.meta?.requestId || response.data?.meta?.RequestId;
      evidence.requests.push({ method, route, expectedStatus, actualStatus: response.statusCode,
        requestId: typeof requestId === 'string' && /^[\w:.-]{1,150}$/.test(requestId) ? requestId : null,
        requestFields: body ? Object.keys(body) : [], durationMs: response.durationMs });
      await save();
      equal(response.statusCode, expectedStatus, `${method} HTTP ${expectedStatus}`);
      if (expectedStatus < 300) {
        equal(response.data?.success, true, `${method} success`);
        check(response.data?.data && typeof response.data.data === 'object', `${method} data`);
      }
      if (expectedCode) {
        equal(response.data?.success, false, 'rechazo success=false');
        equal(response.data?.message, expectedCode, 'codigo de rechazo');
      }
      return response.data?.data;
    }
    const auditSnapshots = new Map();
    function snapshot(id) {
      check(Number.isSafeInteger(id) && id > 0, 'snapshot ID');
      const rows = jsonQuery(`SELECT e.*,
(SELECT COUNT(*) FROM ra_log_expediente l WHERE l.ID_UNIDAD=e.ID_EXPEDIENTE AND l.desc_op='CREA EXPEDIENTE') AS qa_create_count,
(SELECT COUNT(*) FROM ra_log_expediente l WHERE l.ID_UNIDAD=e.ID_EXPEDIENTE AND l.desc_op='EDITA UNIDAD') AS qa_edit_count
FROM expediente_archivo e WHERE e.ID_EXPEDIENTE=${id}`);
      equal(rows.length, 1, 'una fila por ID creado');
      auditSnapshots.set(id, { create: rows[0].qa_create_count, edit: rows[0].qa_edit_count });
      delete rows[0].qa_create_count;
      delete rows[0].qa_edit_count;
      check(evidence.createdIds.includes(id) && rows[0].ID_USUARIO_GESTION === userId
        && rows[0].ID_EMPRESA_EXPEDIENTE === companyId, 'snapshot de registro QA propio');
      fs.appendFileSync(path.join(reportDir, 'snapshots.jsonl'),
        JSON.stringify({ id, capturedAtUtc: new Date().toISOString(), audit: auditSnapshots.get(id), row: rows[0] }) + '\n');
      return rows[0];
    }
    async function catalog(f) {
      const columns = [
        ['NOMBRE_AREA_TRD', 'areas_depart_radicacion', 'Codigo_Area', f.idArea, 'Nombre_Area'],
        ['NOMBRE_SERIE_TRD', 'series_documentales', 'Id_Series', f.idSerie, 'NOMBRE_SERIE'],
        ['NOMBRE_SUBSERIE_TRD', 'subseries_documentales', 'Id_SubSeries', f.idSubSerie, 'Nombre_Subserie'],
        ['NOMBRE_TIPO_UNIDAD_DOCUMENTAL', 'tipos_unidad_documental', 'ID_TIPO_UNIDAD_DOCUMENTAL', f.idTipoUnidadDocumental, 'NOMBRE_TIPO_UNIDAD_DOCUMENTAL'],
        ['TIPO_UNIDAD_CONSERVACION', 'tipo_unidad_conservacion', 'ID_TIPO_UNIDAD', f.idUnidadConservacion, 'NOMBRE_TIPO_UNIDAD'],
        ['NOMBRE_FONDO', 'ra_de_fondo_documental', 'Id_fondo_documental', f.idFondo, 'Nombre_fondo_documental'],
        ['NOMBRE_CICLO_ARCHIVO', 'ra_de_tipos_ciclos_archivo', 'Id_tipos_ciclo_archivo', f.idCiclo, 'Nombre_Tipo_ciclo_archivo'],
        ['qa_organigrama', 'areas_depart_radicacion', 'Codigo_Area', f.idArea, 'Registro_Organigrama_Id_Organigrama']
      ];
      const projection = columns.map(([alias, table, key, id, name]) =>
        `${id === null ? 'NULL' : `(SELECT ${identifier(name)} FROM ${identifier(table)} WHERE ${identifier(key)}=${id})`} AS ${identifier(alias)}`).join(',');
      const [row] = jsonQuery(`SELECT ${projection}`);
      for (const [alias, , , id] of columns) if (id !== null) check(row[alias] != null, `catalogo ${alias} existe`);
      equal(row.qa_organigrama, f.idOrganigrama, 'area pertenece al organigrama fixture');
      delete row.qa_organigrama;
      return row;
    }
    function verifyCreationDefaults(row, catalogColumns) {
      const constants = { CONSECUTIVO_EXPEDIENTE: 0, ESTADO_ARCHIVO_EXPEDIENTE: 0,
        expediente_relacion_producion: 0, GABINETE_PRODUCION: 'PRODUCIONDOC', estado_expediente_electronico: 2 };
      for (const [key, expected] of Object.entries(constants)) equal(row[key], expected, `inicial ${key}`);
      const checked = new Set([...Object.values(mappings), ...catalogColumns, ...Object.keys(constants),
        'ID_EXPEDIENTE', 'CODIGO_UNICO', 'CODIGO_LARGO', 'ID_USUARIO_GESTION', 'ID_EMPRESA_EXPEDIENTE',
        'MODULO_PRODUCTOR', 'TIPO_EXPEDIENTE', 'ESTADO_EXPEDIENTE', 'Estado_Publico_Sub_Expediente',
        'NUMERO_DIGITALIZADO_CONTENIDO', 'NUMERO_ELECTRONICO_CONTENIDO',
        'fecha_ret_gestion', 'fecha_ret_central', 'FECHA_CREACION', 'fecha_registro', 'ID_DISCO']);
      check(Number(row.ID_DISCO) > 0, 'disco asignado');
      check(/^\d{4}-\d{2}-\d{2}$/.test(row.FECHA_CREACION), 'fecha creacion civil');
      check(typeof row.fecha_registro === 'string' && row.fecha_registro.startsWith(row.FECHA_CREACION), 'fecha registro inicial');
      for (const column of metadata.filter(x => !checked.has(x.name))) {
        check(!/generated/i.test(column.extra), `columna generada requiere oraculo ${column.name}`);
        const expected = column.default === null ? null :
          /^(tinyint|smallint|mediumint|int|bigint|decimal|float|double)$/.test(column.type) ? Number(column.default) : column.default;
        equal(row[column.name], expected, `default SQL ${column.name}`);
      }
    }
    const audit = id => {
      check(auditSnapshots.has(id), 'auditoria leida junto con snapshot SQL vigente');
      return auditSnapshots.get(id);
    };
    const xmlRoutes = new Map();
    const xmlDigest = (id, disk) => {
      if (!xmlRoutes.has(disk)) {
        const routes = query(`SELECT HEX(RUTA) FROM ra_ruta_expediente WHERE DISCO=${Number(disk)}`);
        equal(routes.length, 1, 'ruta XML unica');
        xmlRoutes.set(disk, decode(routes[0][0]));
      }
      const file = path.join(xmlRoutes.get(disk), String(disk).padStart(9, '0'), `${String(id).padStart(9, '0')}.xml`);
      try {
        const buffer = fs.readFileSync(file);
        check(buffer.length > 0, 'XML no vacio');
        return crypto.createHash('sha256').update(buffer).digest('hex');
      } catch { throw new Error('SCRUM427_XML_READ_FAILED'); }
    };
    await runLifecycle({ api, snapshot, catalog, audit, xmlDigest, save, userId, companyId, verifyCreationDefaults,
      countAlias: alias => Number(query(`SELECT COUNT(*) FROM expediente_archivo WHERE ALEAS_EXPEDIENTE=${literal(alias)}`)[0][0])
    }, fixtures, marker, evidence);
  } catch (error) {
    evidence.status = 'failed';
    evidence.failure = String(error.message).startsWith('SCRUM427_') ? error.message : 'SCRUM427_PREFLIGHT_OR_TRANSPORT_FAILED';
    await save();
    // Never expose raw auth/SQL/HTTP exceptions through node:test.
    throw new Error(evidence.failure);
  }
});
