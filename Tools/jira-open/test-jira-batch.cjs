'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs'), path = require('node:path'), os = require('node:os');
const { BatchService, Store, discover, read, atomic, hash, acyclic } = require('./jira-batch-core.cjs');
const { JiraRepository } = require('./jira-batch-repository.cjs');
const { parse, reviewer } = require('./jira-batch-cli.cjs');
const clone = x => structuredClone(x);
function legacyFixture(t) {
  const f = setup(t), content = '# Prompt\n' + 'contenido\n'.repeat(1500), file = f.write('prompt.md', content);
  const p = text => ({ type: 'paragraph', content: [{ type: 'text', text }] });
  const c = text => ({ type: 'codeBlock', attrs: { language: 'markdown' }, content: [{ type: 'text', text }] });
  const nodes = [p('Introducción manual'), p(`Fuente: prompt.md SHA256: ${hash(fs.readFileSync(file))}`), c(content.slice(0, 11000)), c(content.slice(11000)), p('Fuente: contrato.md SHA256: ' + 'a'.repeat(64)), c('Contrato común\n' + 'x'.repeat(10000))];
  f.repo.issues['SCRUM-9'] = { key: 'SCRUM-9', fields: { description: { type: 'doc', version: 1, content: nodes }, updated: 'v1', summary: 'Conservar título', labels: ['BACKEND'], status: { name: 'Por hacer' } } };
  return { ...f, file, nodes, adopt: () => f.service.plan(file, { project: 'SCRUM', update: true, adoptExisting: true }, 'SCRUM-9') };
}
const target = { project: 'SCRUM', issueType: '10003', assigneeId: 'user1', sprintId: 12, sprintField: 'customfield_10020', labels: ['backend'] };
class Fake {
  constructor() { this.baseUrl = 'https://test.atlassian.net'; this.issues = {}; this.writes = []; this.links = []; this.remoteSprints = []; }
  async preflight(settings, updating) { return updating ? { project: settings.project } : { ...target, ...settings }; }
  async find(id) { return Object.values(this.issues).filter(i => i.fields.labels?.includes(id)).map(i => ({ key: i.key })); }
  async issue(key) { assert.ok(this.issues[key], `Missing ${key}`); return clone(this.issues[key]); }
  async validateUpdate() {}
  async graph() { return clone(this.links); }
  async sprints(board, name) { return this.remoteSprints.filter(s => s.name === name); }
  async createSprint(s) { this.writes.push('sprint'); const result = { ...s, id: 99, state: 'future' }; this.remoteSprints.push(result); return result; }
  async create(i, sprintId) {
    this.writes.push('create'); const key = `SCRUM-${Object.keys(this.issues).length + 1}`;
    this.issues[key] = { key, fields: { updated: 'v1', project: { key: i.target.project }, issuetype: { id: i.target.issueType }, assignee: { accountId: i.target.assigneeId }, labels: [i.identity, ...i.target.labels], summary: i.summary, description: clone(i.description), [i.target.sprintField]: [{ id: sprintId }], status: { name: 'Por hacer' }, comments: ['manual'] } };
    if (this.loseCreate) { this.loseCreate = false; throw new Error('lost'); }
    return { key };
  }
  async update(key, description) { this.writes.push('update'); this.issues[key].fields.description = clone(description); this.issues[key].fields.updated = 'v2'; if (this.loseUpdate) { this.loseUpdate = false; throw new Error('lost'); } }
  async hasLink(a, b) { return this.links.some(([x, y]) => x === a && y === b) ? { from: a, to: b } : null; }
  async link(a, b) { this.writes.push('link'); this.links.push([a, b]); if (this.loseLink) { this.loseLink = false; throw new Error('lost'); } return { from: a, to: b }; }
}
function setup(t) {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'opsxj-batch-test-'));
  t.after(() => fs.rmSync(root, { recursive: true, force: true }));
  const repo = new Fake(), service = new BatchService({ root, repo, review: async () => ({ passed: true, mode: 'fixture' }) });
  const write = (name, text = '# Prompt\nImplementación de prueba') => { const p = path.join(root, name); fs.mkdirSync(path.dirname(p), { recursive: true }); fs.writeFileSync(p, text); return p; };
  return { root, repo, service, write, options: target };
}
test('file/folder discovery excludes support, recursion opt in and stable metadata', t => {
  const f = setup(t); f.write('README.md'); f.write('00-contract.md'); f.write('01.md', '# Uno\n<!-- opsxj: {"id":"one","annexes":["00-contract.md"]} -->'); f.write('sub/02.md');
  const d = discover(f.root, f.root); assert.equal(d.items.length, 1); assert.equal(d.items[0].id, 'one'); assert.equal(d.items[0].annexes.length, 1); assert.ok(d.excluded.some(p => p.endsWith('README.md'))); assert.ok(d.excluded.some(p => p.endsWith('00-contract.md')));
  assert.equal(discover(f.root, f.root, { recursive: true }).items.length, 2);
  assert.equal(discover(f.root, path.join(f.root, '00-contract.md')).items.length, 1);
});
test('rejects traversal, duplicates, bad metadata, oversized file', t => {
  const f = setup(t); f.write('01.md', '# Uno\n<!-- opsxj: {"id":"one"} -->'); f.write('02.md', '# Dos\n<!-- opsxj: {"id":"one"} -->');
  assert.throws(() => discover(f.root, f.root), /duplicadas/);
  assert.throws(() => discover(f.root, path.dirname(f.root)), /fuera/);
  assert.throws(() => discover(f.root, f.write('big.md', 'x'.repeat(200001))), /grande/);
});
test('group destinations and explicit dependencies; no numeric inference', async t => {
  const f = setup(t); f.write('.opsxj-batch.json', JSON.stringify({ defaults: target, groups: { two: { sprintId: 22 } } })); f.write('01.md', '# Uno\n<!-- opsxj: {"id":"one"} -->'); f.write('02.md', '# Dos\n<!-- opsxj: {"id":"two","group":"two","dependsOn":["one"]} -->');
  const p = await f.service.plan(f.root); assert.equal(p.items[1].target.sprintId, 22); assert.equal(p.edges.length, 1); assert.equal(f.repo.writes.length, 0);
});
test('cycles and unresolved dependencies block without writes', async t => {
  const f = setup(t); f.write('01.md', '# Uno\n<!-- opsxj: {"id":"one","dependsOn":["two"]} -->'); f.write('02.md', '# Dos\n<!-- opsxj: {"id":"two","dependsOn":["one"]} -->');
  await assert.rejects(f.service.plan(f.root, target), /Ciclo/); assert.equal(f.repo.writes.length, 0);
  assert.throws(() => acyclic([['A', 'B'], ['B', 'C'], ['C', 'A']]), /Ciclo/);
});
test('plan/apply/resume/verify happy path is idempotent with links', async t => {
  const f = setup(t); f.write('01.md', '# Uno\n<!-- opsxj: {"id":"one"} -->'); f.write('02.md', '# Dos\n<!-- opsxj: {"id":"two","dependsOn":["one"]} -->');
  const p = await f.service.plan(f.root, target); await f.service.apply(p.id); const count = f.repo.writes.length;
  await f.service.apply(p.id); assert.equal(f.repo.writes.length, count); assert.equal((await f.service.verify(p.id)).ok, true); assert.equal(f.repo.links.length, 1);
});
test('lost create response is reconciled, never duplicated', async t => {
  const f = setup(t), p = await f.service.plan(f.write('a.md'), target); f.repo.loseCreate = true;
  await assert.rejects(f.service.apply(p.id), /no confirmada/); await f.service.apply(p.id);
  assert.deepEqual(f.repo.writes, ['create']); assert.equal((await f.service.verify(p.id)).ok, true);
});
test('uncertain create absent from search does not retry', async t => {
  const f = setup(t), p = await f.service.plan(f.write('a.md'), target); f.repo.create = async () => { f.repo.writes.push('create'); throw new Error('lost'); };
  await assert.rejects(f.service.apply(p.id)); await assert.rejects(f.service.apply(p.id), /incierta/); assert.equal(f.repo.writes.length, 1);
});
test('another plan cannot bypass an uncertain issue creation', async t => {
  const f = setup(t), file = f.write('a.md'), p = await f.service.plan(file, target), second = await f.service.plan(file, target);
  f.repo.create = async () => { f.repo.writes.push('create'); throw new Error('lost'); };
  await assert.rejects(f.service.apply(p.id)); await assert.rejects(f.service.apply(second.id), /plan .*resume/);
  await assert.rejects(f.service.plan(file, target), /plan .*resume/); assert.equal(f.repo.writes.length, 1);
});
test('source and plan tampering prevent mutations', async t => {
  const f = setup(t), file = f.write('a.md'), p = await f.service.plan(file, target); f.write('a.md', '# Edited');
  await assert.rejects(f.service.apply(p.id), /Fuente cambió/); assert.equal(f.repo.writes.length, 0);
  const raw = read(f.service.store.file(p.id, 'plan')); raw.items[0].summary = 'tampered'; atomic(f.service.store.file(p.id, 'plan'), raw);
  await assert.rejects(f.service.apply(p.id), /Integridad/);
});
test('managed update preserves outside content, status, assignee, sprint and comments', async t => {
  const f = setup(t), file = f.write('a.md'), p = await f.service.plan(file, target); await f.service.apply(p.id);
  const manual = { type: 'paragraph', content: [{ type: 'text', text: 'Comentario manual' }] };
  f.repo.issues['SCRUM-1'].fields.description.content.push(manual); const fields = clone(f.repo.issues['SCRUM-1'].fields); f.write('a.md', '# Nueva versión');
  const update = await f.service.plan(file, { project: 'SCRUM', update: true }); await f.service.apply(update.id);
  const after = f.repo.issues['SCRUM-1'].fields; assert.deepEqual(after.description.content.at(-1), manual);
  for (const k of ['status', 'assignee', 'customfield_10020', 'comments', 'summary']) assert.deepEqual(after[k], fields[k]);
});
test('adoption appends managed block to unmanaged existing ticket', async t => {
  const f = setup(t), file = f.write('a.md'); const original = { type: 'doc', version: 1, content: [{ type: 'paragraph', content: [{ type: 'text', text: 'Original' }] }] };
  f.repo.issues['SCRUM-9'] = { key: 'SCRUM-9', fields: { description: original, updated: 'v1' } };
  const p = await f.service.plan(file, { project: 'SCRUM', update: true }, 'SCRUM-9'); await f.service.apply(p.id);
  assert.deepEqual(f.repo.issues['SCRUM-9'].fields.description.content[0], original.content[0]);
});
test('explicit adoption replaces split published prompt without duplication and preserves exterior', async t => {
  const f = legacyFixture(t);
  await assert.rejects(f.service.plan(f.file, { project: 'SCRUM', update: true }, 'SCRUM-9'), /32767/);
  const p = await f.adopt(), item = p.items[0];
  assert.deepEqual([item.adoption.start, item.adoption.end], [1, 3]);
  assert.deepEqual(item.description.content[0], f.nodes[0]); assert.deepEqual(item.description.content.slice(-2), f.nodes.slice(-2));
  assert.ok(JSON.stringify(item.description).length < 32767); assert.deepEqual(f.service.store.mappings(), {}); assert.equal(f.repo.writes.length, 0);
  await f.service.apply(p.id); assert.equal(f.service.store.mappings()[item.identity].key, 'SCRUM-9');
  f.write('prompt.md', '# Cambiado posteriormente');
  const update = await f.service.plan(f.file, { project: 'SCRUM', update: true }); await f.service.apply(update.id);
  const current = f.repo.issues['SCRUM-9'].fields;
  assert.deepEqual(current.description.content.slice(-2), f.nodes.slice(-2)); assert.equal(current.summary, 'Conservar título'); assert.deepEqual(current.labels, ['BACKEND']);
});
test('explicit adoption refuses duplicate source references', async t => {
  const f = legacyFixture(t); f.nodes.push(clone(f.nodes[1])); await assert.rejects(f.adopt(), /única referencia/); assert.equal(f.repo.writes.length, 0);
});
test('explicit adoption refuses changed hash, text and embedded rich content', async t => {
  const f = legacyFixture(t), original = clone(f.nodes);
  f.nodes[1].content[0].text = 'Fuente: prompt.md SHA256: ' + '0'.repeat(64); await assert.rejects(f.adopt(), /hash publicado/);
  f.nodes.splice(0, f.nodes.length, ...clone(original)); f.nodes[2].content[0].text += 'edición manual'; await assert.rejects(f.adopt(), /contenido publicado/);
  f.nodes.splice(0, f.nodes.length, ...clone(original)); f.nodes[2].content.push({ type: 'mention', attrs: { id: 'person' } }); await assert.rejects(f.adopt(), /no soportado/);
});
test('explicit adoption refuses missing source, wrong scope, annexes and existing markers', async t => {
  const f = legacyFixture(t);
  await assert.rejects(f.service.plan(f.file, { project: 'SCRUM', adoptExisting: true }), /update KEY/);
  f.nodes[1].content[0].text = 'Fuente: otro.md SHA256: ' + 'a'.repeat(64); await assert.rejects(f.adopt(), /referencia/);
  f.nodes[0].content[0].text = 'OPSXJ-MANAGED-BEGIN:existing'; await assert.rejects(f.adopt(), /marcadores/);
  f.nodes[0].content[0].text = 'Introducción'; f.write('prompt.md', '# A\n<!-- opsxj: {"annexes":["contrato.md"]} -->'); f.write('contrato.md', '# Contrato');
  await assert.rejects(f.adopt(), /annexes/);
});
test('explicit adoption detects concurrent modification before PUT', async t => {
  const f = legacyFixture(t), p = await f.adopt(); f.repo.issues['SCRUM-9'].fields.updated = 'v2';
  await assert.rejects(f.service.apply(p.id), /Conflicto concurrente/); assert.equal(f.repo.writes.length, 0);
});
test('explicit adoption recovers lost PUT, is idempotent and refuses repeated adoption', async t => {
  const f = legacyFixture(t), p = await f.adopt(); f.repo.loseUpdate = true;
  await assert.rejects(f.service.apply(p.id), /no confirmada/); await f.service.apply(p.id); await f.service.apply(p.id);
  assert.deepEqual(f.repo.writes, ['update']); assert.equal((await f.service.verify(p.id)).ok, true); await assert.rejects(f.adopt(), /ya tiene mapping/);
});
test('CLI recognizes explicit adoption flag', () => {
  assert.deepEqual(parse(['update', 'SCRUM-9', 'prompt.md', '--adopt-existing']).options, { adoptExisting: true });
});
test('manual managed edit and concurrent outside edit conflict', async t => {
  const f = setup(t), file = f.write('a.md'), p = await f.service.plan(file, target); await f.service.apply(p.id);
  f.repo.issues['SCRUM-1'].fields.description.content[2].content[0].text = 'manual';
  await assert.rejects(f.service.plan(file, { ...target, update: true }), /edición manual/);
  f.repo.issues['SCRUM-1'].fields.description = clone(p.items[0].description); f.write('a.md', '# Changed');
  const update = await f.service.plan(file, { ...target, update: true }); f.repo.issues['SCRUM-1'].fields.updated = 'concurrent';
  await assert.rejects(f.service.apply(update.id), /Conflicto concurrente/);
});
test('lost update/link response recovers by reads', async t => {
  const f = setup(t), file = f.write('a.md'), p = await f.service.plan(file, target); await f.service.apply(p.id); f.write('a.md', '# Changed');
  const update = await f.service.plan(file, { ...target, update: true }); f.repo.loseUpdate = true;
  await assert.rejects(f.service.apply(update.id)); await f.service.apply(update.id); assert.equal(f.repo.writes.filter(x => x === 'update').length, 1);
  f.write('b.md', '# B\n<!-- opsxj: {"dependsOn":["SCRUM-1"]} -->'); const second = await f.service.plan(path.join(f.root, 'b.md'), target); f.repo.loseLink = true;
  await assert.rejects(f.service.apply(second.id)); await f.service.apply(second.id); assert.equal(f.repo.writes.filter(x => x === 'link').length, 1);
});
test('verify reports drift and missing links without writes', async t => {
  const f = setup(t), p = await f.service.plan(f.write('a.md'), target); await f.service.apply(p.id); const count = f.repo.writes.length; f.repo.issues['SCRUM-1'].fields.summary = 'drift';
  assert.equal((await f.service.verify(p.id)).ok, false); assert.equal(f.repo.writes.length, count);
});
test('exclusive publisher lock and cleanup', async t => {
  const f = setup(t); await f.service.store.lock(async () => { await assert.rejects(new Store(f.root).lock(async () => {}), /bloqueada/); });
  await f.service.store.lock(async () => {});
});
test('oversized description and failed review block planning', async t => {
  const f = setup(t); await assert.rejects(f.service.plan(f.write('a.md', '# A\n' + 'x'.repeat(33000)), target), /32767/);
  f.service.review = async () => ({ passed: false }); await assert.rejects(f.service.plan(f.write('b.md'), target), /Revisión/);
});
test('new sprint shared by group created once and stays future', async t => {
  const f = setup(t); f.write('a.md'); f.write('b.md'); const p = await f.service.plan(f.root, { ...target, sprintId: null, newSprint: { boardId: 1, name: 'AGENTE', goal: 'unique' } });
  await f.service.apply(p.id); assert.equal(f.repo.writes.filter(x => x === 'sprint').length, 1); assert.equal(f.repo.remoteSprints[0].state, 'future');
});
test('remote identity race rejects creation without overwriting', async t => {
  const f = setup(t), p = await f.service.plan(f.write('a.md'), target); await f.repo.create(p.items[0], 12);
  await assert.rejects(f.service.apply(p.id), /apareció/); assert.equal(f.repo.writes.length, 1);
});
test('manual review requires evidence and CLI rejects unknown options', async () => {
  await assert.rejects(reviewer('.')({ settings: { review: 'manual' } }), /evidencia/);
  assert.equal((await reviewer('.')({ settings: { review: 'manual', reviewNote: 'Revisado contra contrato público' } })).passed, true);
  assert.throws(() => parse(['plan', '.', '--force']), /desconocida/);
  assert.deepEqual(parse(['plan', '.', '--labels', 'a,b', '--recursive']).options, { labels: ['a', 'b'], recursive: true });
});
test('transport never retries mutation, sanitizes errors and rejects redirects', async () => {
  let count = 0; const repo = new JiraRepository({ baseUrl: 'https://test.atlassian.net', headers: { Authorization: 'secret' } }, async (url, opts) => { count++; assert.equal(opts.redirect, 'error'); return { ok: false, status: 503, text: async () => 'sensitive' }; });
  await assert.rejects(repo.request('POST', '/test', {}), e => !e.message.includes('secret') && !e.message.includes('sensitive')); assert.equal(count, 1);
});
test('GET retries network failure and pagination follows all pages', async () => {
  let count = 0; const repo = new JiraRepository({ baseUrl: 'https://test.atlassian.net', headers: {} }, async () => { count++; if (count === 1) throw new Error('secret'); return { ok: true, status: 200, json: async () => ({ ok: true }) }; });
  assert.equal((await repo.request('GET', '/test')).ok, true); assert.equal(count, 2);
  repo.request = async (_method, route) => route.includes('startAt=0') ? { values: [1], total: 2 } : { values: [2], total: 2 };
  assert.deepEqual(await repo.pages('/test'), [1, 2]);
});
test('production repository link direction and description-only PUT', async () => {
  const calls = [], repo = new JiraRepository({ baseUrl: 'https://test.atlassian.net', headers: {} }); repo.blocks = { id: '1' };
  repo.request = async (method, route, body) => { calls.push({ method, route, body }); return null; };
  await repo.link('SCRUM-1', 'SCRUM-2'); assert.deepEqual(calls[0].body, { type: { id: '1' }, inwardIssue: { key: 'SCRUM-1' }, outwardIssue: { key: 'SCRUM-2' } });
  await repo.update('SCRUM-1', { type: 'doc' }); assert.deepEqual(Object.keys(calls[1].body.fields), ['description']);
});
test('backend review rejects MAJOR even when existing report says pass', async t => {
  const f = setup(t), file = f.write('prompt.md'), source = discover(f.root, file).items[0].source;
  const run = () => { atomic(path.join(f.root, 'Tools/jira-open/.opsxj/reports/prompt-review-report.json'), { status: 'pass', promptPath: file, summary: { blockers: 0, major: 1 } }); return { status: 0 }; };
  await assert.rejects(reviewer(f.root, run)({ source, settings: {} }), /blockers\/major/);
});
test('new sprint lost response reconciles without second POST', async t => {
  const f = setup(t), file = f.write('a.md'); const create = f.repo.createSprint.bind(f.repo);
  f.repo.createSprint = async s => { await create(s); throw new Error('lost'); };
  const p = await f.service.plan(file, { ...target, sprintId: null, newSprint: { boardId: 1, name: 'NUEVO', goal: 'unique' } });
  await assert.rejects(f.service.apply(p.id)); await f.service.apply(p.id); assert.equal(f.repo.writes.filter(w => w === 'sprint').length, 1);
});
test('reachable existing cycles and config changes block writes', async t => {
  const f = setup(t); f.write('a.md', '# A\n<!-- opsxj: {"dependsOn":["SCRUM-9"]} -->'); f.repo.links = [['SCRUM-9', 'SCRUM-8'], ['SCRUM-8', 'SCRUM-9']];
  await assert.rejects(f.service.plan(path.join(f.root, 'a.md'), target), /Ciclo/);
  f.repo.links = []; f.write('.opsxj-batch.json', JSON.stringify({ defaults: target })); const p = await f.service.plan(f.root); f.write('.opsxj-batch.json', '{}');
  await assert.rejects(f.service.apply(p.id), /Fuente cambió/); assert.equal(f.repo.writes.length, 0);
});
function productionFixture() {
  const repo = new JiraRepository({ baseUrl: 'https://test.atlassian.net', headers: {} });
  const state = { required: null, sprintState: 'future', allow: true, project: 'SCRUM', calls: [] };
  repo.request = async (method, route) => {
    state.calls.push({ method, route }); assert.equal(method, 'GET');
    if (route.includes('/mypermissions')) return { permissions: Object.fromEntries(['BROWSE_PROJECTS', 'CREATE_ISSUES', 'EDIT_ISSUES', 'ASSIGN_ISSUES', 'LINK_ISSUES'].map(p => [p, { havePermission: state.allow }])) };
    if (route.includes('/user/assignable')) return [{ accountId: 'user1', active: true }];
    if (route.includes('/createmeta/')) return { isLast: true, fields: [...['summary', 'description', 'assignee', 'labels'].map(fieldId => ({ fieldId })), { fieldId: 'customfield_10020', schema: { custom: 'com.pyxis.greenhopper.jira:gh-sprint' } }, ...(state.required ? [{ fieldId: state.required, required: true }] : [])] };
    if (route.includes('/sprint/12')) return { id: 12, state: state.sprintState, originBoardId: 1 };
    if (route.includes('/board/1/project')) return { isLast: true, values: [{ key: state.project }] };
    if (route.includes('/board/1')) return { type: 'scrum' };
    if (route.includes('/issueLinkType')) return { issueLinkTypes: [{ id: '1', name: 'Blocks' }] };
    if (route.includes('/project/SCRUM')) return { key: 'SCRUM' };
    throw new Error(`Unmocked ${route}`);
  };
  return { repo, state };
}
test('remote preflight resolves actual sprint field and fails closed for required fields/permissions', async () => {
  const { repo, state } = productionFixture(); const result = await repo.preflight(target, false); assert.equal(result.sprintField, 'customfield_10020');
  state.required = 'customfield_123'; await assert.rejects(repo.preflight(target, false), /obligatorio/);
  state.required = null; state.allow = false; await assert.rejects(repo.preflight(target, false), /Permisos/);
  assert.ok(state.calls.every(c => c.method === 'GET'));
});
test('preflight rejects closed sprint and board belonging to another project', async () => {
  const { repo, state } = productionFixture(); state.sprintState = 'closed'; await assert.rejects(repo.preflight(target, false), /cerrado/);
  state.sprintState = 'future'; state.project = 'OTHER'; await assert.rejects(repo.preflight(target, false), /no pertenece/);
});
test('sprint creation requires explicit permission before publication', async () => {
  const { repo } = productionFixture(); repo.sprints = async () => [];
  await assert.rejects(repo.preflight({ ...target, sprintId: null, boardId: 1, sprintName: 'NUEVO', createSprint: true }, false), /MANAGE_SPRINTS/);
});

test('sprint creation queries the Jira Cloud permission key and remains read-only', async () => {
  const { repo, state } = productionFixture();
  const original = repo.request.bind(repo);
  let allowed = true;
  repo.request = async (method, route) => {
    if (route.includes('permissions=MANAGE_SPRINTS')) {
      assert.equal(method, 'GET');
      assert.equal(new URL(route, repo.baseUrl).searchParams.get('permissions'), 'MANAGE_SPRINTS_PERMISSION');
      return { permissions: { MANAGE_SPRINTS_PERMISSION: { havePermission: allowed } } };
    }
    return original(method, route);
  };
  repo.sprints = async () => [];
  const settings = { ...target, sprintId: null, boardId: 1, sprintName: 'NUEVO', createSprint: true };
  assert.equal((await repo.preflight(settings, false)).newSprint.name, 'NUEVO');
  allowed = false;
  await assert.rejects(repo.preflight(settings, false), /MANAGE_SPRINTS_PERMISSION/);
  assert.ok(state.calls.every(call => call.method === 'GET'));
});
test('link verification checks both directions', async () => {
  const repo = new JiraRepository({ baseUrl: 'https://test.atlassian.net', headers: {} }); repo.blocks = { id: '1' };
  repo.issue = async key => ({ fields: { issuelinks: key === 'SCRUM-1' ? [{ type: { id: '1' }, outwardIssue: { key: 'SCRUM-2' } }] : [] } });
  await assert.rejects(repo.hasLink('SCRUM-1', 'SCRUM-2'), /inconsistentes/);
});
test('PowerShell wrapper forwards flags and reuses credentials without Git preflight', { skip: process.platform !== 'win32' }, t => {
  const f = setup(t), dir = path.join(f.root, 'Tools', 'jira-open'); fs.mkdirSync(dir, { recursive: true });
  for (const name of ['opsxj.ps1', 'jira-batch.ps1']) fs.copyFileSync(path.join(__dirname, name), path.join(dir, name));
  fs.writeFileSync(path.join(dir, '.jira-open.env'), 'JIRA_BASE_URL=https://test.atlassian.net\nJIRA_EMAIL=fixture@example.invalid\nJIRA_API_TOKEN=fixture-secret\nJIRA_PROJECT_KEY=SCRUM\n');
  fs.writeFileSync(path.join(dir, 'jira-batch-cli.cjs'), `const c=JSON.parse(process.env.OPSXJ_BATCH_AUTH_CONTEXT); console.log(JSON.stringify({args:process.argv.slice(2),project:c.project,root:c.root,hasAuth:!!c.headers.Authorization}));`);
  const result = require('node:child_process').spawnSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(dir, 'jira-batch.ps1'), 'plan', 'a folder', '--project', 'SCRUM', '--recursive'], { encoding: 'utf8', windowsHide: true });
  assert.equal(result.status, 0, result.stderr); const output = JSON.parse(result.stdout.trim());
  assert.deepEqual(output.args, ['plan', 'a folder', '--project', 'SCRUM', '--recursive']); assert.equal(output.project, 'SCRUM');
  // PowerShell expands Windows 8.3 aliases (RUNNER~1) in GitHub's TEMP path.
  assert.equal(fs.realpathSync.native(output.root), fs.realpathSync.native(f.root));
  assert.equal(output.hasAuth, true); assert.ok(!result.stdout.includes('fixture-secret'));
});
