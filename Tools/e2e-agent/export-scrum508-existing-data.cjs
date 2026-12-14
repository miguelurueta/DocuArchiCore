// Exporta la evidencia ya capturada; no ejecuta HTTP ni SQL y no modifica datos de negocio.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const root = path.resolve(__dirname, '../..');
const allowed = path.join(root, 'Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/Evidencias/E2E-Datos-Existentes/Ejecuciones') + path.sep;
const directory = path.resolve(root, process.argv[2] || '');
if (!directory.startsWith(allowed)) throw Error('EXISTING_DATA_REPORT_PATH_REQUIRED');
const file = path.join(directory, 'resultado.json');
const report = JSON.parse(fs.readFileSync(file));
for (const exchange of report.httpExchanges) {
  const user = exchange.response?.body?.data?.usuario;
  if (user) for (const field of ['email', 'nombre']) if (user[field]) user[field] = '[DATO PERSONAL OCULTO]';
}
report.publicationSanitization = {
  description: 'Credenciales y JWT ocultos al capturar; correo y nombre completo del login ocultos al exportar. IDs, login, HTTP y filas de preferencias conservan los valores observados.',
  exporterSha256: crypto.createHash('sha256').update(fs.readFileSync(__filename)).digest('hex')
};
fs.writeFileSync(file, JSON.stringify(report, null, 2) + '\n');
const lines = ['# SCRUM-508 — Entradas, salidas y tablas existentes', '',
  `Resultado: **${report.status}**. Pasos aprobados: ${report.steps.filter(step => step.status === 'passed').length}/${report.steps.length}. Intercambios HTTP: ${report.httpExchanges.length}.`, '',
  `Inicio UTC: ${report.startedAtUtc}. Fin UTC: ${report.completedAtUtc}.`, '',
  `Tabla modificada: **${report.tableModified}**. Cuentas existentes: ${report.users.map(user => `${user.user} (${user.id})`).join(', ')}.`, '',
  report.publicationSanitization.description, '', '## Filas observadas por fase', '',
  '| Fase | usuario_gestion_id | sidebar_color | sidebar_pattern | revision | updated_at (UTC) |',
  '|---|---:|---|---|---:|---|'];
for (const [label, source] of Object.entries(report.artifacts)) {
  const sql = JSON.parse(fs.readFileSync(path.join(directory, source)));
  if (sql.rows.length === 0) lines.push(`| ${label} | — | Sin filas | — | — | — |`);
  for (const row of sql.rows) lines.push(`| ${label} | ${row.usuario_gestion_id} | ${row.sidebar_color} | ${row.sidebar_pattern} | ${row.revision} | ${row.updated_at} |`);
}
for (const entry of report.httpExchanges) lines.push('', `## HTTP ${entry.id}: ${entry.request.method} ${entry.request.path}`, '',
  '### Entrada', '', '```json', JSON.stringify({ userId: entry.userId, ...entry.request }, null, 2), '```', '',
  '### Salida observada', '', '```json', JSON.stringify(entry.response || { failure: entry.failure }, null, 2), '```');
for (const [label, source] of Object.entries(report.artifacts)) lines.push('', `## SQL: ${label}`, '', '```json', fs.readFileSync(path.join(directory, source), 'utf8'), '```');
lines.push('', '## Restablecimiento y cierre', '', '```json', JSON.stringify({ restoration: report.restoration, ownedProcessStopped: report.ownedProcessStopped }, null, 2), '```', '');
fs.writeFileSync(path.join(directory, 'entradas-salidas-y-tablas.md'), lines.join('\n'));
console.log(JSON.stringify({ status: report.status, httpExchanges: report.httpExchanges.length, exported: path.relative(root, directory) }));
