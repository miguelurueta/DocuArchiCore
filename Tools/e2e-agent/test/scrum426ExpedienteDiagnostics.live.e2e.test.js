const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const { createHttpClient } = require('../src/httpClient');

test('SCRUM-426 diagnóstico E2E: JWT real -> API Production completa -> MySQL -> XML -> log', {
  skip: process.env.SCRUM426_LIVE !== '1' ? 'PENDIENTE: ejecutar run-scrum426-real.cjs --live con cuenta autorizada' : false
}, async () => {
  let reportDir; const report = { issueKey: 'SCRUM-426', status: 'running', scenarios: [], transport: 'real login JWT + complete Production API + MySQL 5.7 + filesystem', doubles: [] };
  try {
    const context = JSON.parse(fs.readFileSync(process.env.SCRUM426_CONTEXT, 'utf8'));
    assert.match(context.marker, /^scrum426-\d+-[a-f0-9]+$/);
    assert.equal(context.container, context.marker); assert.equal(context.database, 'scrum426_diagnostics');
    assert.equal(context.userId, 141); assert.equal(context.alias, 'DA');
    assert.match(context.apiBaseUrl, /^http:\/\/127\.0\.0\.1:\d+$/);
    const ownedRoot = path.resolve(__dirname, '../../../.tmp', context.marker);
    assert.equal(path.dirname(path.resolve(context.xmlRoot)), ownedRoot);
    assert.equal(path.dirname(path.resolve(context.logFile)), ownedRoot);
    reportDir = path.resolve(__dirname, '../reports/scrum-426-expediente-diagnostics', context.marker);
    fs.mkdirSync(reportDir, { recursive: true });
    const save = () => fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(report, null, 2));
    report.marker = context.marker; report.account = { userId: context.userId, companyId: context.companyId };
    report.catalogTables = context.catalogTables; save();
    function query(sql) {
      assert.match(sql, /^SELECT\s/i); assert.ok(!sql.includes(';'));
      let out;
      try { out = cp.execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.resolve(__dirname, '../src/mysqlQuery.ps1'), '-OutputFormat', 'JsonHex'],
        { input: sql, encoding: 'utf8', windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'], timeout: 120000 }); }
      catch { throw new Error('SCRUM426_ISOLATED_QUERY_FAILED'); }
      return out.trim() ? out.trim().split(/\r?\n/).map(x => JSON.parse(Buffer.from(x, 'hex').toString('utf8'))) : [];
    }
    assert.equal(query('SELECT DATABASE() AS name')[0].name, context.database);
    const snapshot = () => query('SELECT (SELECT COUNT(*) FROM expediente_archivo) AS expedientes,(SELECT COUNT(*) FROM ra_log_expediente) AS audits,(SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo LIMIT 1) AS sequenceValue')[0];
    function execute(sql) {
      let label;
      try {
        label = cp.execFileSync('docker', ['inspect', '--format', '{{index .Config.Labels "scrum426.owner"}}', context.container], { encoding: 'utf8', windowsHide: true }).trim();
        assert.equal(label, context.marker);
        cp.execFileSync('docker', ['exec', '-i', '-e', 'MYSQL_PWD', context.container, 'mysql', '-uroot', context.database],
          { input: sql, encoding: 'utf8', windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'], env: { ...process.env, MYSQL_PWD: process.env.SCRUM426_CONTAINER_PASSWORD } });
      } catch (error) {
        report.infrastructureMysqlError = String(error.stderr || '').match(/ERROR (\d+)/)?.[1];
        throw new Error('SCRUM426_ISOLATED_MUTATION_FAILED');
      }
    }
    function xmlSnapshot() {
      const out = {};
      function walk(dir) { for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
        const p = path.join(dir, entry.name);
        if (entry.isDirectory()) walk(p);
        else out[path.relative(context.xmlRoot, p)] = crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
      } }
      walk(context.xmlRoot); return out;
    }
    const client = createHttpClient({ probe: { timeoutMs: 15000, disableKeepAlive: true } });
    const body = { ...context.fixture, nombreExpediente: context.marker, aliasExpediente: context.marker,
      fechaExtremaInicial: new Date().toISOString().slice(0, 10), numeroFolios: 0 };
    const request = token => client.request({ method: 'POST', url: context.apiBaseUrl + '/api/gestion-expedientes',
      headers: { Accept: 'application/json', 'Content-Type': 'application/json', ...(token ? { Authorization: 'Bearer ' + token } : {}) }, data: body });
    const token = process.env.E2E_BEARER_TOKEN;
    assert.ok(token); assert.equal((await request()).statusCode, 401);
    assert.equal((await request(token + 'invalid')).statusCode, 401); // Actual JWT signature middleware, no test handler.
    report.authentication = { issuedByRealLogin: true, missingToken: 401, invalidSignature: 401 };
    async function success(name) {
      const before = snapshot(); const response = await request(token);
      report.controlAttempts ??= [];
      report.controlAttempts.push({ name, http: response.statusCode,
        requestId: response.data?.meta?.RequestId,
        stage: response.data?.meta?.Metadata?.Stage,
        operation: response.data?.meta?.Metadata?.Operation,
        technicalCode: response.data?.meta?.Metadata?.TechnicalCode }); save();
      assert.equal(response.statusCode, 201, 'valid request must persist through real services before claiming fault coverage');
      assert.equal(response.data.success, true); assert.equal(response.data.message, 'EXPEDIENTE_CREATED');
      const data = response.data.data; const id = data.idExpediente;
      assert.ok(Number.isSafeInteger(id) && id > 0);
      const row = query(`SELECT ID_EXPEDIENTE,CODIGO_UNICO,ID_USUARIO_GESTION,ID_EMPRESA_EXPEDIENTE,fecha_ret_gestion,fecha_ret_central FROM expediente_archivo WHERE ID_EXPEDIENTE=${id}`)[0];
      assert.equal(row.CODIGO_UNICO, body.nombreExpediente); assert.equal(row.ID_USUARIO_GESTION, context.userId);
      assert.equal(row.ID_EMPRESA_EXPEDIENTE, context.companyId);
      assert.ok(row.fecha_ret_gestion && row.fecha_ret_central, 'real retention repository/calculation must run');
      assert.deepEqual(snapshot(), { expedientes: before.expedientes + 1, audits: before.audits + 1, sequenceValue: before.sequenceValue + 1 });
      const xmlFile = path.join(context.xmlRoot, String(context.disk).padStart(9, '0'), String(id).padStart(9, '0') + '.xml');
      assert.match(fs.readFileSync(xmlFile, 'utf8'), /tipoIndiceContenido/);
      const scenario = { name, status: 'passed', http: 201, id, database: context.database,
        requestId: response.data.meta.RequestId, persisted: { userId: row.ID_USUARIO_GESTION, companyId: row.ID_EMPRESA_EXPEDIENTE, retention: true, audit: true },
        before, after: snapshot(), xml: xmlSnapshot() };
      report.scenarios.push(scenario); save();
    }
    await success('control-before-failures');
    const sensitive = 'SCRUM426_PRIVATE_PASSWORD_SQL_DOCUMENT_SENTINEL';
    async function failure(name, operation, code, change, restore, requiredDetail) {
      const before = snapshot(); const xmlBefore = xmlSnapshot();
      let response;
      try { execute(change); response = await request(token); } finally { execute(restore); }
      assert.equal(response.statusCode, 500); const r = response.data;
      assert.equal(r.success, false); assert.equal(r.message, 'EXPEDIENTE_CREATE_FAILED');
      assert.equal(r.data, null); assert.equal(r.errors[0].Code, 'EXPEDIENTE_CREATE_FAILED');
      assert.equal(r.errors[0].UserMessage, 'No fue posible crear el expediente.');
      const m = r.meta.Metadata;
      assert.equal(m.Stage, operation === 'resolve-lookup' ? 'lookup' : 'transaction');
      assert.equal(m.Operation, operation); assert.equal(m.TechnicalCode, code);
      assert.ok(m.TechnicalDetail.length > 0 && m.TechnicalDetail.length <= 300);
      if (requiredDetail) assert.ok(m.TechnicalDetail.includes(requiredDetail));
      assert.equal(typeof r.meta.RequestId, 'string'); assert.ok(r.meta.RequestId.length > 0);
      const logs = fs.readFileSync(context.logFile, 'utf8').split(/\r?\n/).flatMap(line => { try { return [JSON.parse(line)]; } catch { return []; } });
      const matches = logs.filter(x => x.Category?.endsWith('.CrearExpedienteUseCase') && x.State?.RequestId === r.meta.RequestId);
      assert.equal(matches.length, 1, 'one actual process ILogger event must correlate with response');
      const log = matches[0];
      assert.equal(log.State.UsuarioId, context.userId); assert.equal(log.State.Stage, m.Stage);
      assert.equal(log.State.Operation, m.Operation); assert.equal(log.State.TechnicalCode, m.TechnicalCode);
      assert.equal(log.State.TechnicalDetail, m.TechnicalDetail); assert.equal(log.State.ErrorCode, 'EXPEDIENTE_CREATE_FAILED');
      assert.equal(log.State.MetaStatus, 'error'); assert.ok(Number(log.State.DurationMs) >= 0);
      assert.ok(!log.Exception, 'raw exception chain must never be sent to logger');
      const publicEvidence = JSON.stringify({ response: r, log });
      for (const forbidden of [sensitive, token, process.env.SCRUM426_CONTAINER_PASSWORD, context.xmlRoot, 'SELECT * FROM private_documents', 'C:\\private-documents'])
        assert.ok(!publicEvidence.includes(forbidden), 'sensitive input absent in response and actual log');
      const after = snapshot(); assert.deepEqual(after, before); assert.deepEqual(xmlSnapshot(), xmlBefore);
      report.scenarios.push({ name, status: 'passed', http: response.statusCode, response: r,
        log: { category: log.Category, message: log.Message, fields: log.State, exceptionPresent: !!log.Exception },
        before, after, xmlUnchanged: true }); save();
    }
    await failure('lookup-real-mysql-1054', 'resolve-lookup', 'EXPEDIENTE_LOOKUP_FAILED',
      'ALTER TABLE ra_tipo_expediente CHANGE REQUIERE_UNIDAD_CONSERVACION QA_UNAVAILABLE_REQUIRES INT;',
      'ALTER TABLE ra_tipo_expediente CHANGE QA_UNAVAILABLE_REQUIRES REQUIERE_UNIDAD_CONSERVACION INT;', 'Una columna requerida');
    await failure('sequence-real-mysql-1054', 'read-sequence', 'EXPEDIENTE_SEQUENCE_UNAVAILABLE',
      'ALTER TABLE ra_consecutivo_expediente_archivo CHANGE CONSECUTIVO_EXPEDIENTE QA_UNAVAILABLE_SEQUENCE INT;',
      'ALTER TABLE ra_consecutivo_expediente_archivo CHANGE QA_UNAVAILABLE_SEQUENCE CONSECUTIVO_EXPEDIENTE INT;', 'Una columna requerida');
    const trigger = (table, name) => `CREATE TRIGGER ${name} BEFORE INSERT ON ${table} FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='${sensitive} SELECT * FROM private_documents C:\\\\private-documents';`;
    await failure('insert-rejected-by-real-provider', 'insert-expediente', 'EXPEDIENTE_INSERT_FAILED',
      trigger('expediente_archivo', 'qa_scrum426_insert'), 'DROP TRIGGER IF EXISTS qa_scrum426_insert;');
    await failure('audit-rejected-after-insert', 'insert-audit', 'EXPEDIENTE_LOG_FAILED',
      trigger('ra_log_expediente', 'qa_scrum426_audit'), 'DROP TRIGGER IF EXISTS qa_scrum426_audit;');
    const routeHex = value => 'CONVERT(0x' + Buffer.from(value, 'utf8').toString('hex') + ' USING utf8mb4)';
    await failure('xml-unavailable-after-sql-writes', 'initialize-xml', 'EXPEDIENTE_XML_BASE_PATH_NOT_FOUND',
      `UPDATE ra_ruta_expediente SET RUTA=${routeHex(path.join(ownedRoot, 'abs'))};`,
      `UPDATE ra_ruta_expediente SET RUTA=${routeHex(context.xmlRoot)};`);
    await success('control-after-failures');
    report.status = 'passed'; report.completedAtUtc = new Date().toISOString(); save();
  } catch (error) {
    report.status = 'failed'; report.failure = 'SCRUM426_LIVE_ASSERTION_OR_TRANSPORT_FAILED';
    const location = String(error.stack || '').match(/scrum426ExpedienteDiagnostics\.live\.e2e\.test\.js:(\d+)/);
    report.failureAtTestLine = location ? Number(location[1]) : null;
    if (reportDir) fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(report, null, 2));
    // Do not let node:test stringify SQL, credentials, account payloads or provider exceptions.
    throw new Error('SCRUM426_LIVE_ASSERTION_OR_TRANSPORT_FAILED');
  }
});
