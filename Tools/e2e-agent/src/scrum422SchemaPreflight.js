// Read-only schema evidence for SCRUM-422. Does not authenticate or close records.
const fs = require('node:fs');
const path = require('node:path');
const { connectionString, queryRows } = require('./workflowLiveFixtures');

function inspectSchema(alias) {
  if (!/^[A-Za-z0-9_]+$/.test(alias || '')) throw new Error('SCRUM422_ALIAS_REQUIRED');
  const connection = connectionString(alias, 'radicacion');
  if (!connection) throw new Error('SCRUM422_CONNECTION_NOT_CONFIGURED');
  const tables = "('ra_rad_estados_modulo_radicacion','tipo_doc_entrante','remit_dest_interno','ra_cierre_radicacion_idempotencia','ra_cierre_radicacion_auditoria')";
  const read = sql => {
    if (!/^SELECT\s/i.test(sql) || sql.includes(';')) throw new Error('SCRUM422_READ_ONLY_REQUIRED');
    try { return queryRows(connection, sql); }
    catch { throw new Error('SCRUM422_SCHEMA_QUERY_FAILED'); }
  };
  const engines = read(`SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES
    WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ${tables} ORDER BY TABLE_NAME`);
  const columns = read(`SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,
    CASE WHEN COLUMN_DEFAULT IS NULL THEN '<NULL>' ELSE COLUMN_DEFAULT END,EXTRA
    FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE()
    AND TABLE_NAME IN ('ra_cierre_radicacion_idempotencia','ra_cierre_radicacion_auditoria')
    ORDER BY TABLE_NAME,ORDINAL_POSITION`);
  const indexes = read(`SELECT TABLE_NAME,INDEX_NAME,NON_UNIQUE,SEQ_IN_INDEX,COLUMN_NAME,
    COALESCE(CAST(SUB_PART AS CHAR),'FULL') FROM information_schema.STATISTICS
    WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ${tables}
    ORDER BY TABLE_NAME,INDEX_NAME,SEQ_IN_INDEX`);
  const foreignKeys = read(`SELECT TABLE_NAME,CONSTRAINT_NAME,COLUMN_NAME,
    REFERENCED_TABLE_NAME,REFERENCED_COLUMN_NAME FROM information_schema.KEY_COLUMN_USAGE
    WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN
    ('ra_cierre_radicacion_idempotencia','ra_cierre_radicacion_auditoria')
    AND REFERENCED_TABLE_NAME IS NOT NULL ORDER BY TABLE_NAME,CONSTRAINT_NAME,ORDINAL_POSITION`);
  const relevantColumns = read(`SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE
    FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ${tables}
    AND COLUMN_NAME IN ('id_estado_radicado','id_usuario_radicado','estado',
    'system_plantilla_radicado_id_Plantilla','tipo_doc_entrante_id_Tipo_Doc_Entrante',
    'id_Tipo_Doc_Entrante','util_tipo_modulo_envio','requiere_respuesta',
    'id_Remit_Dest_Int','Relacion_Id_Usuario_Radicacion') ORDER BY TABLE_NAME,ORDINAL_POSITION`);
  const findings = [];
  if (engines.length !== 5 || engines.some(row => row[1] !== 'InnoDB'))
    findings.push({ code: 'TRANSACTIONAL_TABLES_UNAVAILABLE', blocking: true });
  const expiry = columns.find(row => row[0] === 'ra_cierre_radicacion_idempotencia' && row[1] === 'fecha_expiracion');
  if (expiry) findings.push({ code: 'UNAPPROVED_EXPIRATION_COLUMN', blocking: true,
    requiredWithoutDefault: expiry[3] === 'NO' && expiry[4] === '<NULL>',
    detail: 'Approved permanent idempotency has no expiration column or expiration policy.' });
  if (columns.some(row => row[0] === 'ra_cierre_radicacion_auditoria' && row[1] === 'detalle'))
    findings.push({ code: 'UNAPPROVED_FREE_TEXT_AUDIT_COLUMN', blocking: true });
  if (indexes.some(row => row[0] === 'ra_cierre_radicacion_idempotencia' && row[4] === 'fecha_expiracion'))
    findings.push({ code: 'UNAPPROVED_EXPIRATION_INDEX', blocking: true });
  if (!foreignKeys.some(row => row[0] === 'ra_cierre_radicacion_auditoria'
    && row[2] === 'id_cierre_idempotencia' && row[3] === 'ra_cierre_radicacion_idempotencia'
    && row[4] === 'id_cierre_idempotencia'))
    findings.push({ code: 'AUDIT_FOREIGN_KEY_MISSING', blocking: true });
  return { issueKey: 'SCRUM-422', observedAtUtc: new Date().toISOString(),
    scope: 'Read-only metadata on configured Radicacion database; not an E2E result',
    status: findings.some(f => f.blocking) ? 'blocked' : 'requires-full-topology-review',
    engines, columns, relevantColumns, indexes, foreignKeys, findings,
    pending: ['Full column and index comparison', 'Effective privileges and transactional locking',
      'Authorized module-3 record', 'Implemented close endpoint and real HTTP E2E'] };
}

if (require.main === module) {
  try {
    const report = inspectSchema(process.env.SCRUM422_RADICACION_ALIAS);
    const destination = path.resolve(__dirname, '../../../Docs/Radicacion/Terminar/Core/SCRUM-422-close-radication/evidencias/schema-observed.json');
    fs.mkdirSync(path.dirname(destination), { recursive: true });
    fs.writeFileSync(destination, JSON.stringify(report, null, 2) + '\n');
    console.log(JSON.stringify({ status: report.status, findings: report.findings }));
    if (report.status === 'blocked') process.exitCode = 1;
  } catch { console.error('SCRUM422_SCHEMA_PREFLIGHT_FAILED'); process.exitCode = 2; }
}

module.exports = { inspectSchema };
