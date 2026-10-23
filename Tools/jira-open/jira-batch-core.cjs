'use strict';
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
function canonical(value) {
  if (Array.isArray(value)) return value.map(canonical);
  if (value && typeof value === 'object') return Object.fromEntries(Object.keys(value).sort().map(k => [k, canonical(value[k])]));
  return value;
}
const hash = value => crypto.createHash('sha256').update(typeof value === 'string' || Buffer.isBuffer(value) ? value : JSON.stringify(canonical(value))).digest('hex');
function check(ok, message) { if (!ok) throw new Error(message); }
const read = file => JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, ''));
function atomic(file, value) {
  fs.mkdirSync(path.dirname(file), { recursive: true });
  const tmp = `${file}.${crypto.randomUUID()}.tmp`;
  fs.writeFileSync(tmp, JSON.stringify(value, null, 2), { flag: 'wx', mode: 0o600 });
  try { fs.renameSync(tmp, file); } finally { if (fs.existsSync(tmp)) fs.unlinkSync(tmp); }
}
function inside(root, file) {
  const real = fs.realpathSync(file), rel = path.relative(fs.realpathSync(root), real);
  check(!rel.startsWith('..') && !path.isAbsolute(rel), `Archivo fuera del workspace: ${file}`);
  return real;
}
function snapshot(root, file) {
  const real = inside(root, file);
  check(fs.statSync(real).size <= 200000, `Archivo demasiado grande: ${file}`);
  const bytes = fs.readFileSync(real);
  return { path: path.relative(root, real).replaceAll('\\', '/'), hash: hash(bytes), text: bytes.toString('utf8').replace(/^\uFEFF/, '') };
}
function discover(root, input, options = {}) {
  root = fs.realpathSync(root);
  const target = inside(root, path.resolve(input)), directory = fs.statSync(target).isDirectory();
  const base = directory ? target : path.dirname(target);
  const configPath = path.join(base, '.opsxj-batch.json');
  const config = fs.existsSync(configPath) ? read(inside(root, configPath)) : {};
  const files = [], excluded = [];
  function visit(folder) {
    for (const entry of fs.readdirSync(folder, { withFileTypes: true }).sort((a, b) => a.name.localeCompare(b.name))) {
      const file = path.join(folder, entry.name);
      if (entry.name.startsWith('.') || entry.isSymbolicLink()) { excluded.push(file); continue; }
      if (entry.isDirectory()) { if (options.recursive) visit(file); else excluded.push(file); continue; }
      if (!/\.md$/i.test(entry.name) || /^(readme|00[-_. ])/i.test(entry.name)) excluded.push(file);
      else files.push(file);
      check(files.length <= 100, 'Máximo 100 prompts por plan.');
    }
  }
  if (directory) visit(target); else { check(/\.md$/i.test(target), 'Se requiere un archivo Markdown.'); files.push(target); }
  const items = files.map(file => {
    const source = snapshot(root, file), matches = [...source.text.matchAll(/<!--\s*opsxj:\s*([\s\S]*?)-->/g)];
    check(matches.length <= 1, `Metadata duplicada: ${source.path}`);
    const meta = matches.length ? JSON.parse(matches[0][1]) : {};
    check(meta && typeof meta === 'object' && !Array.isArray(meta), 'Metadata opsxj debe ser un objeto.');
    check(Object.keys(meta).every(k => ['id', 'group', 'summary', 'annexes', 'dependsOn'].includes(k)), `Propiedad metadata desconocida: ${source.path}`);
    check(Array.isArray(meta.annexes || []) && (meta.annexes || []).every(a => typeof a === 'string'), 'annexes debe ser una lista de rutas.');
    check(!meta.group || config.groups?.[meta.group], `Grupo desconocido: ${meta.group}`);
    const settings = { project: options.defaultProject, ...config.defaults, ...config.groups?.[meta.group], ...options };
    const id = meta.id || source.path;
    check(typeof id === 'string' && id.length <= 240 && !/[\r\n<>]/.test(id), 'Identidad inválida.');
    const annexes = (meta.annexes || []).map(a => snapshot(root, path.resolve(path.dirname(file), a)));
    check(Array.isArray(meta.dependsOn || []), 'dependsOn debe ser una lista.');
    const summary = meta.summary || source.text.match(/^#\s+(.+)$/m)?.[1] || path.basename(file, '.md');
    check(typeof summary === 'string' && summary.length <= 255, `Resumen supera 255 caracteres: ${id}`);
    return { id, source, annexes, dependsOn: meta.dependsOn || [], summary, settings };
  });
  check(items.length > 0, 'No se encontraron prompts.');
  check(new Set(items.map(i => i.id)).size === items.length, 'Identidades duplicadas.');
  return { items, excluded, configSource: fs.existsSync(configPath) ? snapshot(root, configPath) : null };
}
const paragraph = text => ({ type: 'paragraph', content: [{ type: 'text', text }] });
function managed(item, identity) {
  const content = [paragraph(`OPSXJ-MANAGED-BEGIN:${identity}`)];
  for (const s of [item.source, ...item.annexes]) {
    content.push(paragraph(`Fuente: ${s.path}`));
    content.push({ type: 'codeBlock', attrs: { language: 'markdown' }, content: [{ type: 'text', text: s.text }] });
  }
  content.push(paragraph(`OPSXJ-MANAGED-END:${identity}`));
  return content;
}
function block(description, identity) {
  const nodes = description?.content || [];
  const marker = n => n.type === 'paragraph' ? (n.content || []).map(x => x.text || '').join('') : '';
  const starts = nodes.map((n, i) => marker(n) === `OPSXJ-MANAGED-BEGIN:${identity}` ? i : -1).filter(i => i >= 0);
  const ends = nodes.map((n, i) => marker(n) === `OPSXJ-MANAGED-END:${identity}` ? i : -1).filter(i => i >= 0);
  check(starts.length === ends.length && starts.length <= 1 && (!starts.length || starts[0] < ends[0]), 'Marcadores administrados inválidos.');
  return starts.length ? { start: starts[0], end: ends[0], nodes: nodes.slice(starts[0], ends[0] + 1) } : null;
}
function publishedRange(item, previous) {
  check(item.annexes.length === 0, 'Adopción: no agregar annexes; los anexos publicados se conservan fuera del bloque.');
  const nodes = previous?.content || [];
  const plain = n => (n.content || []).every(c => c.type === 'text' && typeof c.text === 'string' && !c.marks?.length);
  const text = n => (n.content || []).map(c => c.text || '').join('');
  check(!nodes.some(n => n.type === 'paragraph' && /OPSXJ-MANAGED-(BEGIN|END):/.test(text(n))), 'Adopción: ya existen marcadores administrados; recupere el mapping/journal.');
  const prefix = `Fuente: ${item.source.path} SHA256: `;
  const candidates = nodes.map((n, index) => n.type === 'paragraph' && text(n).startsWith(prefix) ? index : -1).filter(index => index >= 0);
  check(candidates.length === 1, 'Adopción: se requiere una única referencia exacta de ruta y SHA256 publicado.');
  const start = candidates[0], publishedHash = text(nodes[start]).slice(prefix.length);
  check(plain(nodes[start]) && /^[a-f0-9]{64}$/i.test(publishedHash) && publishedHash.toLowerCase() === item.source.hash, 'Adopción: el hash publicado no coincide con el archivo o la referencia contiene formato no soportado.');
  let end = start, content = '';
  while (nodes[end + 1]?.type === 'codeBlock') {
    const node = nodes[++end];
    check(plain(node) && (!node.attrs?.language || node.attrs.language === 'markdown'), 'Adopción: bloque con contenido o formato no soportado.');
    content += text(node);
  }
  const normalized = value => value.replace(/^\uFEFF/, '').replace(/\r\n/g, '\n');
  check(end > start && normalized(content) === normalized(item.source.text), 'Adopción: el contenido publicado difiere del prompt; no se reemplaza.');
  return { start, end, publishedHash: publishedHash.toLowerCase(), rangeHash: hash(nodes.slice(start, end + 1)), preservedBeforeHash: hash(nodes.slice(0, start)), preservedAfterHash: hash(nodes.slice(end + 1)) };
}
function descriptionFor(item, identity, previous, baseline, adoption) {
  const old = block(previous, identity), replacement = managed(item, identity);
  if (baseline) check(old && hash(old.nodes) === baseline, `Conflicto: edición manual del bloque ${item.id}`);
  else check(!old, 'El bloque ya existe sin vínculo local; recupere el journal original.');
  const nodes = previous?.content || [];
  const range = old || adoption;
  const doc = { type: 'doc', version: 1, content: range ? [...nodes.slice(0, range.start), ...replacement, ...nodes.slice(range.end + 1)] : [...nodes, ...replacement] };
  check(JSON.stringify(doc).length <= 32767, `Descripción supera el límite conservador de 32767 caracteres: ${item.id}; reduzca anexos.`);
  return doc;
}
function acyclic(edges) {
  const graph = new Map(), active = new Set(), done = new Set();
  for (const [a, b] of edges) { if (!graph.has(a)) graph.set(a, []); graph.get(a).push(b); }
  function visit(n) { check(!active.has(n), `Ciclo de dependencias en ${n}`); if (done.has(n)) return; active.add(n); for (const next of graph.get(n) || []) visit(next); active.delete(n); done.add(n); }
  for (const n of graph.keys()) visit(n);
}
class Store {
  constructor(root) { this.dir = path.join(root, '.opsxj', 'jira-batch'); fs.mkdirSync(this.dir, { recursive: true }); }
  file(id, suffix) { check(/^[a-f0-9-]{36}$/.test(id), 'Plan ID inválido.'); return path.join(this.dir, `${id}.${suffix}.json`); }
  mappings() { const p = path.join(this.dir, 'mappings.json'); return fs.existsSync(p) ? read(p) : {}; }
  map(identity, value) { const all = this.mappings(); all[identity] = value; atomic(path.join(this.dir, 'mappings.json'), all); }
  savePlan(plan) { check(!fs.existsSync(this.file(plan.id, 'plan')), 'Plan ya existe.'); atomic(this.file(plan.id, 'plan'), { ...plan, digest: hash(plan) }); }
  plan(id) { const { digest, ...plan } = read(this.file(id, 'plan')); check(digest === hash(plan), 'Integridad del plan inválida.'); return plan; }
  journal(id) { const p = this.file(id, 'journal'); return fs.existsSync(p) ? read(p) : { operations: {} }; }
  saveJournal(id, journal) { atomic(this.file(id, 'journal'), journal); }
  assertAvailable(operation, currentPlan) {
    for (const file of fs.readdirSync(this.dir).filter(f => f.endsWith('.journal.json'))) {
      const otherId = file.slice(0, -'.journal.json'.length); if (otherId === currentPlan) continue;
      const op = read(path.join(this.dir, file)).operations[operation];
      if (!op) continue;
      const missingMap = operation.startsWith('issue:') && !this.mappings()[operation.slice(6)];
      check(op.status === 'confirmed' && !missingMap, `Existe una operación pendiente/incierta en el plan ${otherId}; ejecute resume antes de otro plan.`);
    }
  }
  async lock(fn) {
    const p = path.join(this.dir, 'publisher.lock');
    let fd; try { fd = fs.openSync(p, 'wx'); } catch { throw new Error(`Publicación bloqueada: ${p}. Compruebe el proceso propietario antes de retirar un lock obsoleto.`); }
    try { fs.writeFileSync(fd, JSON.stringify({ pid: process.pid, host: require('node:os').hostname(), at: new Date().toISOString() })); return await fn(); }
    finally { fs.closeSync(fd); fs.unlinkSync(p); }
  }
}
class BatchService {
  constructor({ root, repo, review }) { this.root = fs.realpathSync(root); this.repo = repo; this.review = review; this.store = new Store(this.root); }
  async plan(input, options = {}, explicitKey) {
    const discovered = discover(this.root, input, options), mappings = this.store.mappings(), items = [], sprintTargets = new Map();
    check(!explicitKey || discovered.items.length === 1, 'El vínculo explícito requiere un único prompt.');
    check(!options.adoptExisting || (options.update && explicitKey), '--adopt-existing requiere update KEY archivo explícito.');
    for (const item of discovered.items) {
      const project = item.settings.project;
      check(/^[A-Z][A-Z0-9_]*$/.test(project || ''), 'Falta --project KEY válido.');
      const identity = 'opsxj-prompt-' + hash(`${this.repo.baseUrl}|${project}|${item.id}`).slice(0, 32);
      this.store.assertAvailable(`issue:${identity}`);
      const mapping = mappings[identity], key = explicitKey || mapping?.key;
      check(!options.adoptExisting || !mapping, 'El prompt ya tiene mapping; utilice update sin --adopt-existing.');
      check(!explicitKey || !mapping || mapping.key === explicitKey, 'La identidad ya está vinculada a otro ticket.');
      check(!options.update || key, `No hay vínculo previo para ${item.id}; use update KEY archivo.`);
      const review = await this.review(item);
      check(review && review.passed === true, `Revisión bloqueada: ${item.id}`);
      const target = await this.repo.preflight(item.settings, Boolean(key));
      if (target.newSprint) {
        const s = target.newSprint, sprintKey = `${s.boardId}:${s.name}`;
        this.store.assertAvailable(`sprint:${sprintKey}`);
        if (sprintTargets.has(sprintKey)) target.newSprint = sprintTargets.get(sprintKey);
        else sprintTargets.set(sprintKey, s);
      }
      const matches = await this.repo.find(identity, project);
      check(matches.length === 0 || (matches.length === 1 && matches[0].key === key), `Identidad remota sin vínculo o duplicada: ${item.id}; recuperar journal.`);
      let before = null;
      if (key) {
        check(new RegExp(`^${project}-[0-9]+$`).test(key), 'Ticket fuera del proyecto seleccionado.');
        check(!Object.entries(mappings).some(([id, m]) => id !== identity && m.key === key), 'Ticket vinculado a otro prompt.');
        before = await this.repo.issue(key);
        await this.repo.validateUpdate(key);
      }
      const adoption = options.adoptExisting ? publishedRange(item, before?.fields.description) : null;
      const description = descriptionFor(item, identity, before?.fields.description, mapping?.blockHash, adoption);
      const sources = [item.source, ...item.annexes].map(({ path, hash }) => ({ path, hash }));
      items.push({ id: item.id, identity, key: key || null, summary: item.summary, target, description, sources, review, adoption, dependsOn: item.dependsOn, before: before ? { updated: before.fields.updated, description: before.fields.description } : null });
    }
    check(new Set(items.filter(i => i.key).map(i => i.key)).size === items.filter(i => i.key).length, 'Dos prompts no pueden administrar el mismo ticket.');
    const ids = new Map(items.map(i => [i.id, i]));
    const edges = [];
    for (const i of items) for (const dep of i.dependsOn) {
      check(typeof dep === 'string' && (ids.has(dep) || /^[A-Z][A-Z0-9_]*-\d+$/.test(dep)), `Dependencia desconocida: ${dep}`);
      const previous = ids.get(dep);
      check(!previous || previous.target.project === i.target.project, 'Dependencias entre proyectos no admitidas.');
      check(previous || dep.startsWith(`${i.target.project}-`), 'Dependencia externa fuera del proyecto.');
      edges.push([previous ? previous.key || previous.identity : dep, i.key || i.identity]);
    }
    acyclic([...edges, ...await this.repo.graph(edges)]);
    const plan = { version: 1, id: crypto.randomUUID(), createdAt: new Date().toISOString(), host: this.repo.baseUrl, items, edges, excluded: discovered.excluded, configSource: discovered.configSource ? { path: discovered.configSource.path, hash: discovered.configSource.hash } : null };
    this.store.savePlan(plan);
    return plan;
  }
  validateSources(plan) {
    check(plan.host === this.repo.baseUrl, 'El host Jira cambió respecto al plan.');
    for (const source of [...plan.items.flatMap(i => i.sources), ...(plan.configSource ? [plan.configSource] : [])])
      check(snapshot(this.root, path.join(this.root, source.path)).hash === source.hash, `Fuente cambió: ${source.path}; genere otro plan.`);
  }
  async apply(id) {
    return this.store.lock(async () => {
      const plan = this.store.plan(id); this.validateSources(plan);
      const journal = this.store.journal(id), keys = new Map();
      const step = async (name, reconcile, mutate) => {
        let op = journal.operations[name];
        if (op) {
          const found = await reconcile(op);
          check(found, `Operación ${name} pendiente/incierta; no se reintenta automáticamente. Verifique Jira y el journal.`);
          op.status = 'confirmed'; op.result = found; this.store.saveJournal(id, journal); return found;
        }
        const found = await reconcile(null);
        if (found) { journal.operations[name] = { status: 'confirmed', result: found }; this.store.saveJournal(id, journal); return found; }
        op = journal.operations[name] = { status: 'intent', at: new Date().toISOString() }; this.store.saveJournal(id, journal);
        try { op.result = await mutate(); this.store.saveJournal(id, journal); }
        catch (e) { op.status = 'uncertain'; op.error = 'MUTATION_NOT_CONFIRMED'; this.store.saveJournal(id, journal); throw new Error(`Operación ${name} no confirmada; utilice resume/verify. ${e.code || 'JIRA_WRITE_FAILED'}`); }
        const result = await reconcile(op);
        check(result, `Lectura posterior no confirmó ${name}; utilice resume.`);
        op.status = 'confirmed'; op.result = result; this.store.saveJournal(id, journal); return result;
      };
      // Recheck the entire reachable graph before the first mutation.
      acyclic([...plan.edges, ...await this.repo.graph(plan.edges)]);
      for (const i of plan.items) {
        this.store.assertAvailable(`issue:${i.identity}`, id);
        if (i.target.newSprint) this.store.assertAvailable(`sprint:${i.target.newSprint.boardId}:${i.target.newSprint.name}`, id);
        await this.repo.preflight(i.target, Boolean(i.key));
        if (i.key) {
          await this.repo.validateUpdate(i.key);
          const current = await this.repo.issue(i.key);
          check(hash(current.fields.description) === hash(i.description) || (hash(current.fields.description) === hash(i.before.description) && current.fields.updated === i.before.updated), `Conflicto concurrente: ${i.key}`);
        }
        const mapping = this.store.mappings()[i.identity];
        check(!mapping || mapping.key === (i.key || journal.operations[`issue:${i.identity}`]?.result?.key), 'Mapeo cambió desde la planificación; genere un nuevo plan.');
      }
      for (const i of plan.items) {
        let sprintId = i.target.sprintId;
        if (!i.key && i.target.newSprint) {
          const s = i.target.newSprint;
          const result = await step(`sprint:${s.boardId}:${s.name}`, async op => {
            const matches = await this.repo.sprints(s.boardId, s.name);
            check(matches.length <= 1, 'Sprint ambiguo.');
            if (!op) { check(!matches.length, 'El sprint apareció después del plan; vuelva a planificar.'); return null; }
            const found = matches[0];
            check(!found || (found.state === 'future' && found.goal === s.goal), 'El sprint no coincide con la intención.');
            return found || null;
          }, () => this.repo.createSprint(s));
          sprintId = result.id;
        }
        const result = await step(`issue:${i.identity}`, async op => {
          if (i.key) {
            const current = await this.repo.issue(i.key);
            if (hash(current.fields.description) === hash(i.description)) return { key: i.key };
            if (op) return null;
            check(hash(current.fields.description) === hash(i.before.description) && current.fields.updated === i.before.updated, `Conflicto concurrente: ${i.key}`);
            return null;
          }
          const matches = op?.result?.key ? [await this.repo.issue(op.result.key)] : await this.repo.find(i.identity, i.target.project);
          check(matches.length <= 1, 'Identidad Jira duplicada.');
          if (!op) { check(!matches.length, 'Identidad apareció después de planificar.'); return null; }
          if (!matches.length) return null;
          const found = await this.repo.issue(matches[0].key);
          check(this.matchesCreated(i, found, sprintId), `Contenido remoto no coincide: ${found.key}`);
          return { key: found.key };
        }, async () => i.key ? (await this.repo.update(i.key, i.description), { key: i.key }) : this.repo.create(i, sprintId));
        keys.set(i.key || i.identity, result.key);
        this.store.map(i.identity, { key: result.key, blockHash: hash(block(i.description, i.identity).nodes), planId: id });
      }
      const edges = plan.edges.map(([a, b]) => [keys.get(a) || a, keys.get(b) || b]);
      acyclic([...edges, ...await this.repo.graph(edges)]);
      for (const [a, b] of edges) await step(`link:${a}:${b}`, () => this.repo.hasLink(a, b), () => this.repo.link(a, b));
      const result = await this.verify(id);
      check(result.ok, `Verificación final detectó diferencias: ${result.differences.join(', ')}`);
      return { planId: id, tickets: [...keys.values()], verified: true };
    });
  }
  matchesCreated(item, remote, sprintId) {
    const f = remote.fields;
    return hash(f.description) === hash(item.description) && f.summary === item.summary && f.project?.key === item.target.project && String(f.issuetype?.id) === String(item.target.issueType) && f.assignee?.accountId === item.target.assigneeId && [item.identity, ...item.target.labels].every(x => f.labels?.includes(x)) && (!sprintId || (Array.isArray(f[item.target.sprintField]) && f[item.target.sprintField].some(s => Number(s.id) === Number(sprintId))));
  }
  async verify(id) {
    const plan = this.store.plan(id); check(plan.host === this.repo.baseUrl, 'Host Jira distinto.');
    const journal = this.store.journal(id), keys = new Map(), differences = [];
    for (const i of plan.items) {
      const key = journal.operations[`issue:${i.identity}`]?.result?.key || i.key;
      if (!key) { differences.push(`${i.id}: pendiente/incierto`); continue; }
      keys.set(i.key || i.identity, key);
      const remote = await this.repo.issue(key);
      let sprintId = i.target.sprintId;
      if (i.target.newSprint) { const s = i.target.newSprint; sprintId = journal.operations[`sprint:${s.boardId}:${s.name}`]?.result?.id; }
      if (i.key ? hash(remote.fields.description) !== hash(i.description) : !this.matchesCreated(i, remote, sprintId)) differences.push(`${key}: contenido/destino`);
    }
    for (const [a, b] of plan.edges) { const from = keys.get(a) || a, to = keys.get(b) || b; if (from.startsWith('opsxj-') || to.startsWith('opsxj-') || !await this.repo.hasLink(from, to)) differences.push(`${from} -> ${to}: vínculo`); }
    return { planId: id, ok: differences.length === 0, differences };
  }
}
module.exports = { BatchService, Store, discover, snapshot, hash, read, check, block, acyclic, descriptionFor, atomic };
