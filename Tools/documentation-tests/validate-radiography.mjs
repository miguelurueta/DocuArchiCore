import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';

export const radiographyPolicy = 'radiografia-v1';
const fail = (condition, code, detail) => { if (!condition) throw Error(`${code}: ${detail}`); };
const nonempty = value => typeof value === 'string' && value.trim().length > 0;
const digest = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');

/** Comprueba los requisitos documentales adicionales, sin certificar ejecución ni completitud de llamadas. */
export function validarRadiografia({ config, docs, contract, symbols, resolve }) {
  if (config.qualityPolicy === undefined) return;
  fail(config.qualityPolicy === radiographyPolicy, 'DOC_QUALITY_POLICY', 'qualityPolicy desconocida');
  const read = relative => fs.readFileSync(resolve(docs, relative), 'utf8');
  const summary = read('04-Funciones-Resumen.md');
  for (const title of ['Repo', 'Ruta', 'Funci', 'Responsabilidad'])
    fail(summary.includes(title), 'DOC_QUALITY_SUMMARY', `resumen sin columna ${title}`);
  const viewer = read('Diagramas/Visor.html');
  fail(/<html\b/i.test(viewer) && /zoom/i.test(viewer), 'DOC_QUALITY_VIEWER', 'visor HTML con zoom requerido');
  const quality = contract.qualityReview;
  fail(quality && nonempty(quality.explanation), 'DOC_QUALITY_REVIEW', 'revisión de orden, causas, retornos, callbacks y legibilidad requerida');
  const ids = new Map(symbols.map(s => [s.id, s]));
  const sequences = contract.diagrams.filter(d => d.kind === 'sequence');
  const reviewText = read('Evidencias/Revision-Calidad-Documental.md');
  fail(reviewText.includes(quality.explanation), 'DOC_QUALITY_REVIEW', 'explicación ausente en evidencia legible');
  const endpoints = symbols.filter(s => /^(GET|POST|PUT|PATCH|DELETE|HEAD|OPTIONS)\s+\//.test(s.endpoint));
  for (const endpoint of endpoints) {
    const route = endpoint.endpoint.split(' | ')[0];
    const mains = sequences.filter(d => d.endpoint === route && d.viewRole === 'endpoint');
    fail(mains.length === 1, 'DOC_QUALITY_ENDPOINT', `${route}: se requiere una secuencia principal propia`);
    const views = sequences.filter(d => d.endpoint === route);
    for (const view of views)
      fail(config.requiredDiagrams?.includes(view.file), 'DOC_QUALITY_REQUIRED', `${view.file}: registrar independientemente en requiredDiagrams`);
    const calls = views.flatMap(d => d.calls ?? []);
    fail(mains[0].calls?.some(c => c.symbol === endpoint.id), 'DOC_QUALITY_ACTION', `${route}: acción real ausente`);
    const reviewed = quality.endpoints?.find(e => e.symbol === endpoint.id);
    fail(nonempty(reviewed?.explanation) && reviewText.includes(reviewed.explanation), 'DOC_QUALITY_FLOW', `${route}: falta revisión del recorrido y caminos alternativos`);
    fail(Array.isArray(reviewed.collaborators), 'DOC_QUALITY_FLOW', `${route}: declarar colaboradores y helpers revisados`);
    const controller = symbols.find(s => s.kind === 'type' && s.type === endpoint.type && s.repo === endpoint.repo);
    const attributes = (controller?.attributes ?? '') + '; ' + endpoint.attributes;
    const filters = [...attributes.matchAll(/(?:ServiceFilter|TypeFilter)Attribute\(typeof\(([^)]+)\)/g)].map(m => m[1]);
    for (const type of filters) {
      const filter = symbols.find(s => s.kind === 'type' && s.type === type);
      fail(filter, 'DOC_QUALITY_FILTER', `${route}: filtro ${type} fuera del alcance documentado`);
      const entry = reviewed.collaborators.find(c => c.symbol === filter.id);
      fail(entry, 'DOC_QUALITY_FILTER', `${route}: filtro ${type} omitido de la revisión`);
      for (const method of symbols.filter(s => s.repo === filter.repo && s.type === type && s.kind === 'method')) {
        const exclusion = entry.notApplicableMethods?.find(m => m.symbol === method.id);
        fail(exclusion ? nonempty(exclusion.reason) && reviewText.includes(exclusion.reason) && !entry.methods?.includes(method.id)
          : entry.methods?.includes(method.id) && calls.some(c => c.symbol === method.id), 'DOC_QUALITY_FILTER', `${route}: callback/helper ${method.name} omitido sin revisión de aplicabilidad`);
      }
    }
    for (const collaborator of reviewed.collaborators) {
      const type = ids.get(collaborator.symbol);
      fail(type?.kind === 'type' && nonempty(collaborator.explanation) && reviewText.includes(collaborator.explanation), 'DOC_QUALITY_COLLABORATOR', `${route}: colaborador sin tipo o revisión`);
      fail(views.some(d => d.nodes.some(n => n.category === 'code' && n.symbol === type.id)), 'DOC_QUALITY_COLLABORATOR', `${route}: ${type.type} oculto como concepto`);
      fail(Array.isArray(collaborator.methods) && collaborator.methods.length > 0, 'DOC_QUALITY_COLLABORATOR', `${route}: declarar métodos revisados de ${type.type}`);
      for (const id of collaborator.methods) {
        const method = ids.get(id);
        fail(method?.repo === type.repo && method.type === type.type && ['method', 'constructor', 'function'].includes(method.kind) && calls.some(c => c.symbol === id),
          'DOC_QUALITY_COLLABORATOR', `${route}: método sin llamada real o propietario incorrecto: ${id}`);
      }
    }
  }
  for (const diagram of contract.diagrams.filter(d => d.kind === 'class')) {
    for (const node of diagram.nodes.filter(n => n.category === 'code')) {
      const type = ids.get(node.symbol);
      const members = symbols.filter(s => s.repo === type.repo && s.type === type.type && ['field', 'property', 'constructor', 'method'].includes(s.kind));
      for (const member of members) {
        const candidates = contract.diagrams.filter(d => d.kind === 'class').flatMap(d => (d.members ?? []).filter(m => m.symbol === member.id && d.nodes.some(n => n.id === m.owner && n.symbol === type.id)).map(m => ({ ...m, file: d.file })));
        const name = member.kind === 'constructor' ? type.name : member.name;
        fail(candidates.some(entry => entry.line.startsWith(entry.owner + ' : ') && [...read(entry.file).matchAll(/```mermaid\r?\n([\s\S]*?)```/g)].some(block => block[1].split(/\r?\n/).some(line => line.trim() === entry.line)) && entry.line.includes(name)),
          'DOC_QUALITY_MEMBER', `${diagram.file}: falta atributo/operación ${type.type}.${name}`);
      }
      for (const entry of (diagram.members ?? []).filter(m => m.owner === node.id))
        fail(members.some(m => m.id === entry.symbol), 'DOC_QUALITY_MEMBER', `${diagram.file}: miembro inexistente o de otro propietario`);
    }
  }
  // Archivos y hashes mantienen vigente la revisión visual, no prueban por sí solos legibilidad.
  const artifacts = quality.visualReview;
  fail(Array.isArray(artifacts), 'DOC_QUALITY_VISUAL', 'faltan artefactos revisados');
  const expected = ['Diagramas/Visor.html', ...contract.diagrams.filter(d => d.kind !== 'text').flatMap(d => {
    const name = path.basename(d.file, '.md');
    return [`Diagramas/Exportados/${name}.svg`, `Diagramas/Exportados/${name}.png`];
  })];
  const verifyArtifact = entry => {
    const file = resolve(docs, entry?.file);
    fail(fs.statSync(file).isFile() && fs.statSync(file).size > 0 && entry.sha256 === digest(file), 'DOC_QUALITY_HASH', `${entry.file}: evidencia ausente, vacía o modificada`);
    return file;
  };
  for (const file of expected) {
    const entry = artifacts.find(a => a.file === file);
    fail(entry, 'DOC_QUALITY_VISUAL', `${file}: falta revisión visual vigente`);
    const absolute = verifyArtifact(entry), bytes = fs.readFileSync(absolute);
    if (file.endsWith('.svg')) fail(/<svg\b/.test(bytes.toString()), 'DOC_QUALITY_VISUAL', `${file}: SVG inválido`);
    if (file.endsWith('.png')) fail(bytes.subarray(0, 8).equals(Buffer.from('89504e470d0a1a0a', 'hex')), 'DOC_QUALITY_VISUAL', `${file}: PNG inválido`);
    fail(viewer.includes(path.basename(file, path.extname(file))) || file.endsWith('Visor.html'), 'DOC_QUALITY_VIEWER', `${file}: diagrama ausente del visor`);
  }
  const e2e = quality.e2e;
  fail(['executed', 'not-run', 'not-applicable'].includes(e2e?.status) && nonempty(e2e.reason), 'DOC_QUALITY_E2E', 'declarar ejecución real, no ejecutada o no aplicabilidad y motivo');
  if (e2e.status === 'executed') {
    fail(e2e.executionKind === 'live', 'DOC_QUALITY_E2E', 'un ejemplo, mock o supuesto no acredita E2E real');
    const roles = ['commands', 'inputs', 'outputs'];
    fail(typeof e2e.database?.applies === 'boolean' && nonempty(e2e.database.reason), 'DOC_QUALITY_E2E', 'declarar tablas/datos reales afectados o no aplicabilidad');
    if (e2e.database.applies) roles.push('database-before', 'database-after');
    for (const role of roles) {
      const entry = e2e.artifacts?.find(a => a.role === role);
      fail(entry, 'DOC_QUALITY_E2E', `falta evidencia real ${role}`);
      verifyArtifact(entry);
    }
  }
  const sql = quality.sql;
  fail(['required', 'not-applicable'].includes(sql?.status) && nonempty(sql.reason), 'DOC_QUALITY_SQL', 'declarar migración SQL o no aplicabilidad justificada');
  if (sql.status === 'required') {
    fail(Array.isArray(sql.files) && sql.files.length > 0, 'DOC_QUALITY_SQL', 'falta script SQL para crear/modificar las tablas');
    for (const file of sql.files) fail(file.endsWith('.sql') && read(file).trim(), 'DOC_QUALITY_SQL', `${file}: SQL ausente o vacío`);
  }
}
