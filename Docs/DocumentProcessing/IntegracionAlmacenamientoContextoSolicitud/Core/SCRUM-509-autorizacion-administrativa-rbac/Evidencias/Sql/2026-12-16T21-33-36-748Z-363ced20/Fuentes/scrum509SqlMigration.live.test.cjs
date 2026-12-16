'use strict';
// MySQL integration on an owned, synthetic fixture. This is not existing-data E2E.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const crypto = require('node:crypto');
const assert = require('node:assert/strict');
const root = path.resolve(__dirname, '../../..');
const docs = path.join(root, 'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac');
const sqlRoot = path.join(docs, 'Sql');
const sha = data => crypto.createHash('sha256').update(data).digest('hex');

function splitSql(source) {
  const statements = []; let current = '', quote = null, comment = null;
  for (let i = 0; i < source.length; i++) {
    const c = source[i], next = source[i + 1];
    if (comment === 'line') { if (c === '\n') { comment = null; current += '\n'; } continue; }
    if (comment === 'block') { if (c === '*' && next === '/') { comment = null; i++; current += ' '; } continue; }
    if (quote) {
      current += c;
      if (c === '\\' && quote !== '`' && next !== undefined) { current += next; i++; }
      else if (c === quote) { if (next === quote) { current += next; i++; } else quote = null; }
      continue;
    }
    if ((c === '-' && next === '-' && /\s/.test(source[i + 2] || '')) || c === '#') { comment = 'line'; continue; }
    if (c === '/' && next === '*') { comment = 'block'; i++; continue; }
    if (c === "'" || c === '"' || c === '`') { quote = c; current += c; continue; }
    if (c === ';') { if (current.trim()) statements.push(current.trim()); current = ''; } else current += c;
  }
  assert.equal(quote, null, 'SQL quote must terminate');
  assert.notEqual(comment, 'block', 'SQL comment must terminate');
  if (current.trim()) statements.push(current.trim());
  return statements;
}

function validatePackage() {
  const manifest = JSON.parse(fs.readFileSync(path.join(sqlRoot, 'manifiesto.json')));
  // Manifest entry names are checked using the actual contract, not an inferred order.
  const files = [];
  function visit(value) {
    if (!value || typeof value !== 'object') return;
    if (typeof value.archivo === 'string' && value.sha256) files.push({ path: value.archivo, sha256: value.sha256 });
    for (const item of Object.values(value)) if (typeof item === 'object') visit(item);
  }
  visit(manifest);
  assert.ok(files.length >= 5, 'four SQL and rollback must have hashes');
  for (const entry of files) assert.equal(sha(fs.readFileSync(path.join(sqlRoot, entry.path))), entry.sha256, entry.path);
  return { manifest, files };
}

function main() {
  if (!process.argv.includes('--live')) throw Error('Explicit --live required; creates and drops only scrum509_sql_<uuid>');
  const connection = process.env.SCRUM509_MYSQL_ADMIN_CONNECTION;
  if (!connection) throw Error('SCRUM509_MYSQL_ADMIN_CONNECTION required; never pass credentials in arguments');
  const database = 'scrum509_sql_' + crypto.randomUUID().replaceAll('-', '');
  const evidence = path.join(docs, 'Evidencias/Sql', new Date().toISOString().replace(/[:.]/g, '-') + '-' + database.slice(-8));
  fs.mkdirSync(evidence, { recursive: true });
  const report = { issue: 'SCRUM-509', kind: 'real_mysql_isolated_sql_integration', syntheticFixture: true, existingDataE2E: false,
    database, recordedAtUtc: new Date().toISOString(), runnerSha256: sha(fs.readFileSync(__filename)),
    helperSha256: sha(fs.readFileSync(path.join(root, 'Tools/e2e-agent/src/scrum509MysqlBatch.ps1'))), cases: [], cleanup: null };
  const packageResult = validatePackage();
  report.packageFiles = packageResult.files;
  let created = false;
  function batch(statements, mode = 'batch') {
    let output;
    try {
      output = cp.execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(root, 'Tools/e2e-agent/src/scrum509MysqlBatch.ps1')], {
        input: JSON.stringify({ database, mode, statements }), encoding: 'utf8', windowsHide: true,
        env: { ...process.env, SCRUM509_MYSQL_ADMIN_CONNECTION: connection }, stdio: ['pipe', 'pipe', 'pipe']
      });
    } catch { throw Error('SCRUM509_MYSQL_HELPER_FAILED: inspect local configuration without publishing secrets'); }
    return JSON.parse(output.trim());
  }
  const snapshotSql = [
    'SELECT id_permiso,codigo,nombre,descripcion,modulo,activo,creado_en,creado_por,actualizado_en,actualizado_por FROM adm_permiso ORDER BY id_permiso',
    'SELECT id_perfil,id_permiso,activo,asignado_en,asignado_por FROM adm_perfil_permiso ORDER BY id_perfil,id_permiso',
    'SELECT id_Remit_Dest_Int,id_perfil,activo FROM adm_usuario_perfil ORDER BY id_Remit_Dest_Int,id_perfil'
  ];
  function snapshot() { const result = batch(snapshotSql); assert.equal(result.success, true); return result.statements.map(s => s.rows); }
  const catalogSource = fs.readFileSync(path.join(sqlRoot, 'seguridad/01-registrar-permisos.sql'), 'utf8');
  const grantSource = fs.readFileSync(path.join(sqlRoot, 'perfiles/02-asignaciones-explicitas.sql'), 'utf8');
  function configured(source, settings = {}) {
    const values = { admon_base_esperada: `'${database}'`, admon_actor_id: '101', ...settings };
    for (const [name, value] of Object.entries(values)) {
      const regex = new RegExp(`SET @${name} := [^;]+;`);
      assert.ok(regex.test(source), name); source = source.replace(regex, `SET @${name} := ${value};`);
    }
    return splitSql(source);
  }
  function check(name, statements, expectedSuccess, verify) {
    const before = snapshot(), result = batch(statements), after = snapshot();
    const item = { name, input: statements, before, output: result, after, expectedSuccess, status: 'failed' };
    report.cases.push(item);
    assert.equal(result.success, expectedSuccess, name);
    if (!expectedSuccess) {
      assert.equal(result.failedIndex, statements.findIndex(sql => /^PREPARE admon_control FROM/.test(sql)), `${name}: must fail at the SQL precondition guard`);
      assert.ok([1109, 1146].includes(result.errorNumber), `${name}: expected unknown sentinel table, got ${result.errorNumber}`);
      assert.equal(result.rollbackExecuted, true); assert.deepEqual(after, before, `${name}: rejected script must preserve rows`);
    }
    verify?.({ before, result, after }); item.status = 'passed';
  }
  try {
    assert.equal(batch([], 'create').success, true); created = true;
    // Minimal structural contract from the reviewed base; no production rows are copied.
    const audit = 'creado_en DATETIME NOT NULL,creado_por INT UNSIGNED NULL,actualizado_en DATETIME NULL,actualizado_por INT UNSIGNED NULL';
    const fixture = [
      'CREATE TABLE remit_dest_interno(id_Remit_Dest_Int INT UNSIGNED NOT NULL PRIMARY KEY,Estado_Usuario INT NOT NULL) ENGINE=InnoDB DEFAULT CHARSET=latin1',
      `CREATE TABLE adm_perfil(id_perfil INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,codigo VARCHAR(80) NOT NULL UNIQUE,nombre VARCHAR(120) NOT NULL,descripcion VARCHAR(250),activo TINYINT(1) NOT NULL,${audit}) ENGINE=InnoDB DEFAULT CHARSET=latin1`,
      `CREATE TABLE adm_permiso(id_permiso INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,codigo VARCHAR(120) NOT NULL UNIQUE,nombre VARCHAR(160) NOT NULL,descripcion VARCHAR(250),modulo VARCHAR(80) NOT NULL,activo TINYINT(1) NOT NULL,${audit},FOREIGN KEY(creado_por) REFERENCES remit_dest_interno(id_Remit_Dest_Int),FOREIGN KEY(actualizado_por) REFERENCES remit_dest_interno(id_Remit_Dest_Int)) ENGINE=InnoDB DEFAULT CHARSET=latin1`,
      'CREATE TABLE adm_perfil_permiso(id_perfil INT UNSIGNED NOT NULL,id_permiso INT UNSIGNED NOT NULL,activo TINYINT(1) NOT NULL,asignado_en DATETIME NOT NULL,asignado_por INT UNSIGNED,PRIMARY KEY(id_perfil,id_permiso),FOREIGN KEY(id_perfil) REFERENCES adm_perfil(id_perfil),FOREIGN KEY(id_permiso) REFERENCES adm_permiso(id_permiso),FOREIGN KEY(asignado_por) REFERENCES remit_dest_interno(id_Remit_Dest_Int)) ENGINE=InnoDB DEFAULT CHARSET=latin1',
      'CREATE TABLE adm_usuario_perfil(id_Remit_Dest_Int INT UNSIGNED NOT NULL,id_perfil INT UNSIGNED NOT NULL,activo TINYINT(1) NOT NULL,PRIMARY KEY(id_Remit_Dest_Int,id_perfil)) ENGINE=InnoDB DEFAULT CHARSET=latin1',
      'INSERT INTO remit_dest_interno VALUES(101,1),(102,1),(103,0)',
      "INSERT INTO adm_perfil(codigo,nombre,activo,creado_en,creado_por) VALUES('SCRUM509_TEST_PROFILE','Fixture sintetico SCRUM-509',1,UTC_TIMESTAMP(),101)",
      'INSERT INTO adm_usuario_perfil VALUES(101,1,1)'
    ];
    report.fixture = { input: fixture, output: batch(fixture) }; assert.equal(report.fixture.output.success, true);
    report.server = batch(['SELECT VERSION() AS version,DATABASE() AS database_name,@@port AS port']).statements[0].rows;
    report.prevalidation = { input: splitSql(fs.readFileSync(path.join(sqlRoot, '00-prevalidacion.sql'), 'utf8')) };
    report.prevalidation.output = batch(report.prevalidation.input); assert.equal(report.prevalidation.output.success, true);
    const catalog = configured(catalogSource);
    check('catalog_defaults_rejected', splitSql(catalogSource), false);
    check('catalog_wrong_database_rejected', configured(catalogSource, { admon_base_esperada: "'another_database'" }), false);
    check('catalog_missing_actor_rejected', configured(catalogSource, { admon_actor_id: '999' }), false);
    check('catalog_inactive_actor_rejected', configured(catalogSource, { admon_actor_id: '103' }), false);
    check('catalog_rollback_copy', catalog.map(s => s === 'COMMIT' ? 'ROLLBACK' : s), true, ({ before, after, result }) => {
      assert.deepEqual(after, before); assert.equal(result.statements.find(s => s.rows.some(r => r.filas_insertadas === 1)).rows[0].filas_insertadas, 1);
    });
    check('catalog_commit_visible_second_connection', catalog, true, ({ after }) => { assert.equal(after[0].length, 3); assert.equal(after[1].length, 0); });
    check('catalog_rerun_preserves_all_metadata', catalog, true, ({ before, after, result }) => {
      assert.deepEqual(after, before); const inserted = result.statements.flatMap(s => s.rows).filter(r => 'filas_insertadas' in r); assert.equal(inserted.length, 3); assert.ok(inserted.every(r => r.filas_insertadas === 0));
    });
    for (const [name, update, restore] of [
      ['inactive_permission', 'activo=0', 'activo=1'],
      ['different_module', "modulo='OTHER'", "modulo='PROCESAMIENTO_DOCUMENTAL'"],
      ['different_case', "codigo=LOWER(codigo)", "codigo=UPPER(codigo)"],
      ['different_description', "descripcion='incompatible'", "descripcion='Consultar politica, intenciones y operaciones administrativas de procesamiento de almacenamiento.'"]
    ]) {
      // ROLLBACK consumed auto-increment ids in MySQL; select by stable code instead of assuming ids.
      const target = "codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR'";
      assert.equal(batch([`UPDATE adm_permiso SET ${update} WHERE ${target}`]).success, true);
      check('catalog_' + name + '_rejected', catalog, false);
      assert.equal(batch([`UPDATE adm_permiso SET ${restore} WHERE ${target}`]).success, true);
    }
    const grants = configured(grantSource, { admon_perfil_codigo: "'SCRUM509_TEST_PROFILE'", admon_confirmar_concesiones: '1', admon_conceder_consultar: '1', admon_conceder_operar: '1' });
    check('grants_defaults_rejected', configured(grantSource), false);
    check('grants_unconfirmed_rejected', configured(grantSource, { admon_perfil_codigo: "'SCRUM509_TEST_PROFILE'", admon_conceder_consultar: '1' }), false);
    check('grants_missing_profile_rejected', configured(grantSource, { admon_perfil_codigo: "'MISSING_PROFILE'", admon_confirmar_concesiones: '1', admon_conceder_consultar: '1' }), false);
    check('grants_rollback_copy', grants.map(s => s === 'COMMIT' ? 'ROLLBACK' : s), true, ({ before, after }) => assert.deepEqual(after, before));
    check('grants_explicit_subset_visible_second_connection', grants, true, ({ before, after }) => { assert.equal(after[1].length, 2); assert.deepEqual(after[0], before[0]); assert.deepEqual(after[2], before[2]); });
    check('grants_rerun_no_duplicates', grants, true, ({ before, after }) => assert.deepEqual(after, before));
    assert.equal(batch(['UPDATE adm_perfil_permiso SET activo=0 WHERE id_perfil=1']).success, true);
    check('grants_inactive_relation_not_reactivated', grants, false);
    assert.equal(batch(['UPDATE adm_perfil_permiso SET activo=1 WHERE id_perfil=1']).success, true);
    assert.equal(batch(['UPDATE adm_perfil SET activo=0 WHERE id_perfil=1']).success, true);
    check('grants_inactive_profile_rejected', grants, false);
    assert.equal(batch(['UPDATE adm_perfil SET activo=1 WHERE id_perfil=1']).success, true);
    const verification = splitSql(fs.readFileSync(path.join(sqlRoot, 'verificaciones/03-verificacion.sql'), 'utf8'));
    // The menu SELECT must remain valid even when that optional permission is absent.
    report.verification = { input: verification, output: batch(verification) }; assert.equal(report.verification.output.success, true);
    // Exercise the runbook's ownership/state comparison on the owned fixture only.
    // Each batch opens another real connection. This does not certify API audit/CAS.
    const deployment = snapshot();
    const permissionId = suffix => deployment[0].find(row => row.codigo === 'ADM_PROCESAMIENTO_ALMACENAMIENTO_' + suffix).id_permiso;
    const consultar = permissionId('CONSULTAR'), operar = permissionId('OPERAR'), configurar = permissionId('CONFIGURAR');
    const owned = deployment[1].find(row => row.id_permiso === consultar);
    assert.equal(owned.asignado_por, 101);
    report.rollbackForeignChange = { input: [
      `INSERT INTO adm_perfil_permiso(id_perfil,id_permiso,activo,asignado_en,asignado_por) VALUES(1,${configurar},1,UTC_TIMESTAMP(),102)`,
      `UPDATE adm_perfil_permiso SET asignado_por=102 WHERE id_perfil=1 AND id_permiso=${operar}`
    ] };
    report.rollbackForeignChange.output = batch(report.rollbackForeignChange.input);
    assert.equal(report.rollbackForeignChange.output.success, true);
    const sqlLiteral = value => "'" + String(value).replaceAll("'", "''") + "'";
    const expectedOwned = `id_perfil=1 AND id_permiso IN (${consultar},${operar}) AND activo=1 AND asignado_por=101 AND asignado_en=${sqlLiteral(owned.asignado_en)}`;
    const rollbackConflict = [
      'START TRANSACTION',
      `SET @rollback_ok := IF((SELECT COUNT(*) FROM adm_perfil_permiso WHERE ${expectedOwned})=2,1,0)`,
      "SET @admon_control_sql := IF(@rollback_ok=1,'SELECT 1 AS control_ok','SELECT * FROM information_schema.SCRUM509_ROLLBACK_CONFLICTO')",
      'PREPARE admon_control FROM @admon_control_sql', 'EXECUTE admon_control', 'DEALLOCATE PREPARE admon_control',
      `UPDATE adm_perfil_permiso SET activo=0 WHERE ${expectedOwned}`, 'COMMIT'
    ];
    check('rollback_conflict_stops_before_changes', rollbackConflict, false);
    const preserved = snapshot();
    const singleOwned = `id_perfil=1 AND id_permiso=${consultar} AND activo=1 AND asignado_por=101 AND asignado_en=${sqlLiteral(owned.asignado_en)}`;
    check('rollback_revised_subset_preserves_foreign_and_history', [
      'START TRANSACTION', `UPDATE adm_perfil_permiso SET activo=0 WHERE ${singleOwned}`,
      'SELECT ROW_COUNT() AS own_rows_revoked', 'COMMIT'
    ], true, ({ before, after, result }) => {
      assert.equal(result.statements[2].rows[0].own_rows_revoked, 1);
      assert.deepEqual(after[0], before[0]); assert.deepEqual(after[2], before[2]);
      assert.equal(after[1].length, before[1].length, 'history rows are retained');
      for (const row of before[1]) {
        const actual = after[1].find(item => item.id_perfil === row.id_perfil && item.id_permiso === row.id_permiso);
        assert.deepEqual(actual, row.id_permiso === consultar ? { ...row, activo: false } : row);
      }
      assert.deepEqual(after[1].filter(row => row.id_permiso !== consultar), preserved[1].filter(row => row.id_permiso !== consultar));
    });
    report.status = 'passed';
  } catch (error) { report.status = 'failed'; report.failure = { name: error.name, message: error.message }; process.exitCode = 1; }
  finally {
    if (created) { try { report.cleanup = batch([], 'drop'); } catch { report.cleanup = { success: false }; process.exitCode = 1; } }
    fs.writeFileSync(path.join(evidence, 'resultado.json'), JSON.stringify(report, null, 2) + '\n');
    console.log(JSON.stringify({ status: report.status, passed: report.cases.filter(c => c.status === 'passed').length, total: report.cases.length, cleanup: report.cleanup?.success, evidence: path.relative(root, evidence) }));
  }
}
module.exports = { splitSql, validatePackage };
if (require.main === module) {
  if (process.argv.includes('--live')) main();
  else require('node:test')('SCRUM-509: incremental SQL real en base propia', {
    skip: 'Requiere ejecución explícita con --live y SCRUM509_MYSQL_ADMIN_CONNECTION; no se presenta como integración aprobada.'
  }, () => {});
}
