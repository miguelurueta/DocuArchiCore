'use strict';
const test = require('node:test'), assert = require('node:assert/strict');
const fs = require('node:fs'), path = require('node:path'), os = require('node:os'), cp = require('node:child_process');
const engine = require('./local-delivery.cjs');
function git(repo, ...args) {
  return cp.execFileSync('git', ['-c', 'safe.directory=' + repo, '-C', repo, ...args], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();
}
function write(file, data) { fs.mkdirSync(path.dirname(file), { recursive: true }); fs.writeFileSync(file, typeof data === 'object' ? JSON.stringify(data, null, 2) : data); }
function fixture(t, options = {}) {
  const tempRoot = fs.realpathSync.native(os.tmpdir());
  const directory = fs.mkdtempSync(path.join(tempRoot, 'opsxj-delivery-')), workspace = path.join(directory, 'workspace');
  const root = path.join(workspace, 'Core'), api = path.join(workspace, 'Api'), change = path.join(root, 'openspec/changes/scrum-999-local-delivery');
  const issue = 'SCRUM-999';
  // Cleanup is bounded to the absolute directory returned by mkdtemp.
  t.after(() => { if (directory.startsWith(path.join(tempRoot, 'opsxj-delivery-'))) fs.rmSync(directory, { recursive: true, force: true }); });
  const entries = [['Core', root], ['Api', api]].map(([name, repo]) => {
    fs.mkdirSync(repo, { recursive: true }); git(repo, 'init', '-b', 'main'); git(repo, 'config', 'user.email', 'fixture@example.invalid'); git(repo, 'config', 'user.name', 'fixture'); git(repo, 'config', 'core.autocrlf', 'false');
    const remote = path.join(directory, name + '.git'); fs.mkdirSync(remote); git(remote, 'init', '--bare'); git(repo, 'remote', 'add', 'origin', remote);
    write(path.join(repo, '.gitignore'), 'bin/\nobj/\n');
    write(path.join(repo, name + '.csproj'), '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup>' + (name === 'Core' ? '<ItemGroup><ProjectReference Include="../Api/Api.csproj" /></ItemGroup>' : '') + '</Project>');
    write(path.join(repo, 'source.cs'), 'namespace ' + name + '; public class Example { public const int Value = 1; }\n');
    write(path.join(repo, 'notes.txt'), 'one\ntwo\nthree\nfour\nfive\nsix\nseven\n');
    return { name, canonicalName: name, role: name === 'Api' ? 'api-boundary' : 'coordinator', relativePath: name === 'Core' ? '.' : '../Api', remoteUrl: remote, projectFile: name + '.csproj', requiredForBackendBuild: true, allowedBaseBranches: ['main'], destination: repo };
  });
  write(path.join(root, 'openspec/context/repo-catalog.json'), { workspace: { coordinatorRepo: 'Core', defaultBaseBranch: 'main', solution: 'Core.csproj' }, repos: entries });
  write(path.join(change, 'orchestration-state.json'), { issueKey: issue, changeName: 'scrum-999-local-delivery', repos: entries.map(r => ({ name: r.name, branch: 'scrum-999-change', impactType: 'implementation_required' })), dependencyResolution: { entries: [] }, localDelivery: { policy: 'required' } });
  if (options.gitlink) {
    const nested = path.join(root, '.tmp/Front'); fs.mkdirSync(nested, { recursive: true });
    git(nested, 'init', '-b', 'main'); git(nested, 'config', 'user.email', 'fixture@example.invalid'); git(nested, 'config', 'user.name', 'fixture');
    write(path.join(nested, 'front.txt'), 'existing frontend\n'); git(nested, 'add', '.'); git(nested, 'commit', '-m', 'frontend');
  }
  for (const entry of entries) { git(entry.destination, 'add', '.'); git(entry.destination, 'commit', '-m', 'base'); git(entry.destination, 'push', '-u', 'origin', 'main'); }
  const old = entries.map(r => git(r.destination, 'rev-parse', 'HEAD'));
  write(path.join(root, '.git/opsxj/local-delivery/workspace.json'), { schemaVersion: '1.0', root });
  for (const entry of entries) {
    if (entry.name === 'Api') {
      write(path.join(entry.destination, 'source.cs'), 'namespace Api; public class Example { public const int Value = 2; }\n');
      git(entry.destination, 'add', '.'); git(entry.destination, 'commit', '-m', 'previously integrated work');
    }
    write(path.join(entry.destination, 'source.cs'), 'namespace ' + entry.name + '; public class Example { public const int Value = 298; }\n');
    write(path.join(entry.destination, 'contract.txt'), 'corrected contract\n');
    git(entry.destination, 'add', '.'); git(entry.destination, 'commit', '-m', 'corrected implementation'); git(entry.destination, 'branch', 'scrum-999-change'); git(entry.destination, 'push', 'origin', 'main');
  }
  const pins = entries.map(r => ({ repo: r.name, remote: r.remoteUrl, sha: git(r.destination, 'rev-parse', 'HEAD') }));
  write(path.join(change, 'build-manifest.json'), { coordinator: pins[0], repositories: pins.slice(1) });
  // Preserve the locally-created manifest as an ordinary untracked file. It
  // must survive both checkpoints even though it is excluded from build digests.
  for (let i = 0; i < entries.length; i++) git(entries[i].destination, 'switch', '-c', 'old-checkout', old[i]);
  return { directory, root, api, change, issue, entries, pins, context: () => engine.context(root, issue, change), buildRunner: async ({ cwd, solution }) => { assert.equal(cwd, root); assert.equal(solution, path.join(root, 'Core.csproj')); return { status: 0, stdout: 'fixture build' }; } };
}
test('final delivery updates habitual destinations and validates the effective receipt', async t => {
  const f = fixture(t); const result = await engine.deliver(f.context(), 'final', f);
  assert.equal(result.state, 'verified'); assert.equal(result.repos.length, 2);
  for (const entry of f.entries) { assert.equal(git(entry.destination, 'branch', '--show-current'), 'main'); assert.match(fs.readFileSync(path.join(entry.destination, 'source.cs'), 'utf8'), /298/); }
  assert.equal(engine.verify(f.context(), 'final').state, 'verified');
  assert.equal((await engine.deliver(f.context(), 'final', f)).state, 'verified');
});
test('preserves partially staged changes, untracked files and local configuration', async t => {
  const f = fixture(t);
  write(path.join(f.api, 'settings.json'), '{"local":true}');
  write(path.join(f.api, 'extra.txt'), 'base\nsecond\nthird\n'); git(f.api, 'add', 'extra.txt');
  write(path.join(f.api, 'extra.txt'), 'staged\nsecond\nthird\n'); git(f.api, 'add', 'extra.txt');
  write(path.join(f.api, 'extra.txt'), 'staged\nsecond\nworking\n');
  await engine.deliver(f.context(), 'final', f);
  assert.equal(git(f.api, 'show', ':extra.txt'), 'staged\nsecond\nthird');
  assert.equal(fs.readFileSync(path.join(f.api, 'extra.txt'), 'utf8'), 'staged\nsecond\nworking\n');
  assert.equal(fs.readFileSync(path.join(f.api, 'settings.json'), 'utf8'), '{"local":true}');
  assert.match(git(f.api, 'stash', 'list'), /opsxj-local-delivery/);
});
test('content conflict is detected across all repos before checkout mutation', async t => {
  const f = fixture(t), before = f.entries.map(r => engine.fingerprint(r.destination));
  write(path.join(f.api, 'source.cs'), 'conflicting local implementation\n');
  const apiBefore = engine.fingerprint(f.api);
  await assert.rejects(engine.deliver(f.context(), 'final', f), /CONTENT_CONFLICT/);
  assert.equal(engine.fingerprint(f.root), before[0]); assert.equal(engine.fingerprint(f.api), apiBefore);
  assert.equal(git(f.root, 'stash', 'list'), '');
});
test('resumes an interruption between repos without duplicating backups', async t => {
  const f = fixture(t); let calls = 0;
  await assert.rejects(engine.deliver(f.context(), 'final', { ...f, afterRepo: () => { if (++calls === 1) throw new Error('interruption'); } }), /interruption/);
  const backups = git(f.root, 'branch', '--list', 'opsxj-backup/*');
  await engine.deliver(f.context(), 'final', f);
  assert.equal(git(f.root, 'branch', '--list', 'opsxj-backup/*'), backups);
  assert.equal(engine.verify(f.context(), 'final').state, 'verified');
});
test('concurrent edit after an interrupted repo is preserved and blocks resume', async t => {
  const f = fixture(t);
  await assert.rejects(engine.deliver(f.context(), 'final', { ...f, afterRepo: () => { throw new Error('interruption'); } }));
  write(path.join(f.root, 'source.cs'), 'new concurrent work\n');
  await assert.rejects(engine.deliver(f.context(), 'final', f), /CONCURRENT_EDIT/);
  assert.equal(fs.readFileSync(path.join(f.root, 'source.cs'), 'utf8'), 'new concurrent work\n');
});
test('a concurrent update of an inactive destination branch blocks before backup', async t => {
  const f = fixture(t);
  await assert.rejects(engine.deliver(f.context(), 'final', { ...f, afterRepo: () => { throw new Error('interruption'); } }));
  const oldHead = git(f.api, 'rev-parse', 'HEAD');
  git(f.api, 'update-ref', 'refs/heads/main', oldHead, f.pins[1].sha);
  await assert.rejects(engine.deliver(f.context(), 'final', f), /CONCURRENT_EDIT/);
  assert.equal(git(f.api, 'rev-parse', 'main'), oldHead);
  assert.equal(git(f.api, 'stash', 'list'), '');
});
test('failed build cannot issue a receipt and can be retried', async t => {
  const f = fixture(t);
  await assert.rejects(engine.deliver(f.context(), 'final', { ...f, buildRunner: () => ({ status: 1, stderr: 'private failure' }) }), /BUILD_FAILED/);
  assert.throws(() => engine.verify(f.context(), 'final'), /PENDING/);
  assert.equal((await engine.deliver(f.context(), 'final', f)).state, 'verified');
});
test('a failed build permits correcting local code and rebuilding with a new backup', async t => {
  const f = fixture(t);
  await assert.rejects(engine.deliver(f.context(), 'final', { ...f, buildRunner: () => ({ status: 1 }) }), /BUILD_FAILED/);
  const journalPath = path.join(f.context().store, 'final.journal.json'), before = JSON.parse(fs.readFileSync(journalPath)).id;
  write(path.join(f.api, 'corrected.cs'), 'public class Corrected {}\n');
  await engine.deliver(f.context(), 'final', f);
  assert.notEqual(JSON.parse(fs.readFileSync(journalPath)).id, before);
  assert.equal(fs.readFileSync(path.join(f.api, 'corrected.cs'), 'utf8'), 'public class Corrected {}\n');
});
test('changed source and project references invalidate the receipt', async t => {
  const f = fixture(t); await engine.deliver(f.context(), 'final', f);
  write(path.join(f.api, 'new-source.cs'), 'public class Additional {}');
  assert.throws(() => engine.verify(f.context(), 'final'), /STALE/);
});
test('wrong remote fails before any backup', t => {
  const f = fixture(t); git(f.api, 'remote', 'set-url', 'origin', path.join(f.directory, 'wrong.git'));
  assert.throws(() => f.context(), /REMOTE_MISMATCH/);
  assert.equal(git(f.root, 'stash', 'list'), '');
});
test('Git operations remain noninteractive even when credentials are unavailable', t => {
  const f = fixture(t), original = cp.spawnSync; let observed = 0;
  cp.spawnSync = (command, args, options) => {
    if (command === 'git') {
      assert.equal(options.env.GIT_TERMINAL_PROMPT, '0'); assert.equal(options.env.GCM_INTERACTIVE, 'never'); observed++;
    }
    return original(command, args, options);
  };
  try { f.context(); assert.ok(observed > 0); } finally { cp.spawnSync = original; }
});
test('development checkpoint exposes committed change snapshots and protects API startup', async t => {
  const f = fixture(t); assert.throws(() => engine.apiCheck(f.root, f.issue), /PENDING|MANIFEST|COMMIT|STALE/);
  const result = await engine.deliver(f.context(), 'development', f);
  assert.equal(result.stage, 'development'); assert.equal(git(f.api, 'branch', '--show-current'), 'local-delivery/scrum-999');
  assert.equal(engine.apiCheck(f.root, f.issue).state, 'verified');
});
test('effective build invokes dotnet against the habitual project', { timeout: 120000 }, async t => {
  const f = fixture(t); const result = await engine.deliver(f.context(), 'final');
  assert.equal(result.build.exitCode, 0); assert.match(result.build.command, /^dotnet build Core.csproj/);
});
test('partially staged tracked work survives updating another file', async t => {
  const f = fixture(t);
  write(path.join(f.api, 'notes.txt'), 'staged\ntwo\nthree\nfour\nfive\nsix\nseven\n'); git(f.api, 'add', 'notes.txt');
  write(path.join(f.api, 'notes.txt'), 'staged\ntwo\nworking\nfour\nfive\nsix\nseven\n');
  await engine.deliver(f.context(), 'final', f);
  assert.match(git(f.api, 'show', ':notes.txt'), /^staged\ntwo\nthree/);
  assert.match(fs.readFileSync(path.join(f.api, 'notes.txt'), 'utf8'), /^staged\ntwo\nworking/);
});
test('new file collision fails before changing the first repository', async t => {
  const f = fixture(t); const before = engine.fingerprint(f.root);
  write(path.join(f.api, 'contract.txt'), 'untracked independent work\n');
  await assert.rejects(engine.deliver(f.context(), 'final', f), /CONTENT_CONFLICT/);
  assert.equal(engine.fingerprint(f.root), before);
  assert.equal(fs.readFileSync(path.join(f.api, 'contract.txt'), 'utf8'), 'untracked independent work\n');
});
test('already integrated historical work retains subsequent corrections', async t => {
  const f = fixture(t);
  write(path.join(f.api, 'source.cs'), 'namespace Api; public class Example { public const int Value = 2; }\n');
  await engine.deliver(f.context(), 'final', f);
  assert.match(fs.readFileSync(path.join(f.api, 'source.cs'), 'utf8'), /298/);
  const journal = JSON.parse(fs.readFileSync(path.join(f.context().store, 'final.journal.json')));
  assert.equal(journal.entries.find(e => e.name === 'Api').changes.find(c => c.file === 'source.cs').disposition, 'integrated');
});
test('live workspace lock is preserved and a dead-owner lock is recoverable', async t => {
  const f = fixture(t), lock = path.join(f.root, '.git/opsxj/local-delivery/workspace.lock');
  write(lock, { pid: process.pid });
  await assert.rejects(engine.deliver(f.context(), 'final', f), /LOCKED/);
  assert.equal(JSON.parse(fs.readFileSync(lock)).pid, process.pid);
  write(lock, { pid: 2147483647 });
  assert.equal((await engine.deliver(f.context(), 'final', f)).state, 'verified');
  assert.equal(fs.existsSync(lock), false);
});
test('interrupted stash creation is recognized rather than repeated', async t => {
  const f = fixture(t); write(path.join(f.api, 'notes.txt'), 'recover this work\n');
  await assert.rejects(engine.deliver(f.context(), 'final', { ...f, afterRepo: () => { throw new Error('interruption'); } }));
  const file = path.join(f.context().store, 'final.journal.json'), journal = JSON.parse(fs.readFileSync(file));
  const entry = journal.entries.find(e => e.name === 'Api'); entry.phase = 'backup_pending';
  write(file, journal);
  git(f.api, 'stash', 'push', '--include-untracked', '--message', 'opsxj-local-delivery:' + journal.id);
  await engine.deliver(f.context(), 'final', f);
  assert.equal(git(f.api, 'stash', 'list', '--format=%H').split('\n').length, 1);
  assert.equal(fs.readFileSync(path.join(f.api, 'notes.txt'), 'utf8'), 'recover this work\n');
});
test('divergent destination branch is not reset or overwritten', async t => {
  const f = fixture(t); git(f.api, 'switch', 'main');
  write(path.join(f.api, 'independent.txt'), 'independent committed work\n'); git(f.api, 'add', '.'); git(f.api, 'commit', '-m', 'independent work');
  const before = engine.fingerprint(f.api);
  await assert.rejects(engine.deliver(f.context(), 'final', f), /GIT_MERGE_BASE/);
  assert.equal(engine.fingerprint(f.api), before);
});
test('overlapping catalog destinations are rejected', t => {
  const f = fixture(t), file = path.join(f.root, 'openspec/context/repo-catalog.json'), catalog = JSON.parse(fs.readFileSync(file));
  catalog.repos[1] = { ...catalog.repos[0], name: 'Api' }; write(file, catalog);
  assert.throws(() => f.context(), /DESTINATIONS_OVERLAP/);
});
test('workspace binding and tool changes prevent isolated or stale delivery claims', async t => {
  const f = fixture(t), binding = path.join(f.root, '.git/opsxj/local-delivery/workspace.json');
  fs.unlinkSync(binding); assert.throws(() => f.context(), /WORKSPACE_BINDING_REQUIRED/);
  write(binding, { root: f.api }); assert.throws(() => f.context(), /WORKSPACE_BINDING_MISMATCH/);
  write(binding, { root: f.root });
  await engine.deliver(f.context(), 'final', f);
  write(path.join(f.root, 'Tools/jira-open/local-delivery.cjs'), '// changed delivery tool\n');
  assert.throws(() => engine.verify(f.context(), 'final'), /STALE/);
});
test('Windows short-path aliases resolve to the same habitual checkout', { skip: process.platform !== 'win32' }, t => {
  const f = fixture(t), script = path.join(f.directory, 'short-path.ps1');
  write(script, 'param([string]$Target)\n(New-Object -ComObject Scripting.FileSystemObject).GetFolder($Target).ShortPath\n');
  const alias = cp.execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', script, '-Target', f.root], { encoding: 'utf8' }).trim();
  assert.equal(engine.context(alias, f.issue, f.change).root, fs.realpathSync.native(f.root));
});
test('fresh verification accepts equivalent CRLF tool checkout and rejects actual edits', async t => {
  const f = fixture(t), tool = path.join(f.root, 'Tools/jira-open/local-delivery.cjs');
  write(tool, '// delivery helper\n// same source\n');
  assert.equal((await engine.deliver(f.context(), 'final', f)).state, 'verified');
  write(tool, '// delivery helper\r\n// same source\r\n');
  assert.equal(engine.verify(f.context(), 'final').state, 'verified');
  write(tool, '// delivery helper\r\n// changed source\r\n');
  assert.throws(() => engine.verify(f.context(), 'final'), /STALE/);
});
test('delivery that upgrades its own tools requires a fresh context before claiming verification', async t => {
  const f = fixture(t); git(f.root, 'switch', 'main');
  write(path.join(f.root, 'Tools/jira-open/local-delivery.cjs'), '// upgraded delivery helper\n');
  git(f.root, 'add', 'Tools/jira-open/local-delivery.cjs'); git(f.root, 'commit', '-m', 'delivery tool upgrade'); git(f.root, 'push', 'origin', 'main');
  f.pins[0].sha = git(f.root, 'rev-parse', 'HEAD');
  write(path.join(f.change, 'build-manifest.json'), { coordinator: f.pins[0], repositories: f.pins.slice(1) });
  git(f.root, 'switch', 'old-checkout');
  await assert.rejects(engine.deliver(f.context(), 'final', f), /STALE/);
  assert.throws(() => engine.verify(f.context(), 'final'), /STALE/);
  assert.equal((await engine.deliver(f.context(), 'final', f)).state, 'verified');
});
test('unchanged historical gitlink is preserved and included in the receipt identity', async t => {
  const f = fixture(t, { gitlink: true }), nested = path.join(f.root, '.tmp/Front');
  const original = git(nested, 'rev-parse', 'HEAD'), bytes = fs.readFileSync(path.join(nested, 'front.txt'));
  assert.equal((await engine.deliver(f.context(), 'final', f)).state, 'verified');
  assert.equal(git(nested, 'rev-parse', 'HEAD'), original); assert.deepEqual(fs.readFileSync(path.join(nested, 'front.txt')), bytes);
  git(f.root, 'config', 'diff.ignoreSubmodules', 'all');
  write(path.join(nested, 'front.txt'), 'concurrent frontend edit\n');
  assert.throws(() => engine.verify(f.context(), 'final'), /STALE/);
});
test('changed gitlink index blocks before any checkout mutation', async t => {
  const f = fixture(t, { gitlink: true }); git(f.root, 'update-index', '--cacheinfo', '160000,' + 'a'.repeat(40) + ',.tmp/Front');
  const before = engine.fingerprint(f.api);
  await assert.rejects(engine.deliver(f.context(), 'final', f), /SYMLINK_OR_SUBMODULE_UNSUPPORTED/);
  assert.equal(engine.fingerprint(f.api), before); assert.equal(git(f.root, 'branch', '--show-current'), 'old-checkout');
});
test('dirty historical gitlink blocks and preserves nested work', async t => {
  const f = fixture(t, { gitlink: true }), file = path.join(f.root, '.tmp/Front/front.txt');
  git(f.root, 'config', 'diff.ignoreSubmodules', 'all'); write(file, 'local frontend edit\n');
  const before = engine.fingerprint(f.api);
  await assert.rejects(engine.deliver(f.context(), 'final', f), /GITLINK_DIRTY/);
  assert.equal(fs.readFileSync(file, 'utf8'), 'local frontend edit\n'); assert.equal(engine.fingerprint(f.api), before);
});
test('managed archive worktree is accepted only for the same coordinator', async t => {
  const f = fixture(t), worktree = path.join(f.directory, 'archive-worktree');
  git(f.root, 'worktree', 'add', '--detach', worktree, f.pins[0].sha);
  const archive = path.join(worktree, 'openspec/changes/scrum-999-local-delivery');
  write(path.join(archive, 'build-manifest.json'), JSON.parse(fs.readFileSync(path.join(f.change, 'build-manifest.json'))));
  const result = await engine.deliver(engine.context(f.root, f.issue, archive), 'final', f);
  assert.equal(result.state, 'verified');
});
test('API selection is explicit when multiple active changes require delivery', t => {
  const f = fixture(t);
  write(path.join(f.root, 'openspec/changes/scrum-998-other/orchestration-state.json'), { issueKey: 'SCRUM-998', localDelivery: { policy: 'required' } });
  assert.throws(() => engine.apiCheck(f.root), /CHANGE_AMBIGUOUS/);
  assert.throws(() => engine.apiCheck(f.root, 'SCRUM-777'), /STATE_NOT_FOUND/);
});
test('managed API startup must use the actual project from the verified habitual destination', async t => {
  const f = fixture(t); await engine.deliver(f.context(), 'development', f);
  const actual = path.join(f.api, 'Api.csproj'), isolated = path.join(f.directory, 'isolated/Api.csproj');
  write(isolated, fs.readFileSync(actual));
  assert.equal(engine.apiCheck(f.root, f.issue, actual).state, 'verified');
  assert.throws(() => engine.apiCheck(f.root, f.issue, isolated), /API_PROJECT_NOT_DELIVERED/);
  const helper = path.join(__dirname, 'local-delivery.cjs');
  const good = cp.spawnSync(process.execPath, [helper, 'api-check-project', f.root, actual], {encoding:'utf8'});
  assert.equal(good.status, 0, good.stdout); assert.equal(JSON.parse(good.stdout).state, 'verified');
  const bad = cp.spawnSync(process.execPath, [helper, 'api-check-project', f.root, isolated, f.issue], {encoding:'utf8'});
  assert.equal(bad.status, 1); assert.equal(bad.stdout.includes(f.directory), false);
});
test('legacy state is read without rewriting or granting delivery', t => {
  const f = fixture(t), file = path.join(f.change, 'orchestration-state.json'), state = JSON.parse(fs.readFileSync(file));
  delete state.localDelivery; write(file, state); const before = fs.readFileSync(file);
  assert.throws(() => engine.verify(f.context(), 'final'), /PENDING/);
  assert.deepEqual(fs.readFileSync(file), before);
});
test('legacy archive directory cannot bypass the direct closure guard', async t => {
  const f = fixture(t), archived = path.join(f.root, 'openspec/archive/2026-11-08-scrum-999-local-delivery');
  fs.mkdirSync(path.dirname(archived), { recursive: true }); fs.renameSync(f.change, archived);
  await assert.rejects(engine.main(['close-check', f.root, f.issue]), /PENDING/);
});
test('CLI reports pending as JSON without private paths or recovery payloads', t => {
  const f = fixture(t);
  const result = cp.spawnSync(process.execPath, [path.join(__dirname, 'local-delivery.cjs'), 'verify', f.root, f.issue, 'final', f.change], { encoding: 'utf8' });
  assert.equal(result.status, 1); const output = JSON.parse(result.stdout);
  assert.equal(output.state, 'local_delivery_pending'); assert.equal(output.errorCode, 'OPSXJ_LOCAL_DELIVERY_PENDING');
  assert.equal(result.stdout.includes(f.directory), false); assert.equal(result.stdout.includes('beforeWork'), false);
});
test('coordinator archive metadata is compatible with its frozen functional pin', async t => {
  const f = fixture(t); git(f.root, 'switch', 'main');
  write(path.join(f.root, 'Docs/fixture.md'), 'archive documentation\n'); git(f.root, 'add', 'Docs/fixture.md'); git(f.root, 'commit', '-m', 'archive metadata'); git(f.root, 'push', 'origin', 'main');
  const archivedHead = git(f.root, 'rev-parse', 'HEAD'); git(f.root, 'switch', 'old-checkout');
  const result = await engine.deliver(f.context(), 'final', f);
  assert.equal(result.repos.find(r => r.name === 'Core').sha, archivedHead);
});
test('functional coordinator drift after the pin blocks before checkout mutation', async t => {
  const f = fixture(t); git(f.root, 'switch', 'main');
  write(path.join(f.root, 'unreviewed.cs'), 'public class Unreviewed {}'); git(f.root, 'add', 'unreviewed.cs'); git(f.root, 'commit', '-m', 'different functional unit'); git(f.root, 'push', 'origin', 'main');
  git(f.root, 'switch', 'old-checkout'); const before = engine.fingerprint(f.root);
  await assert.rejects(engine.deliver(f.context(), 'final', f), /COORDINATOR_FUNCTIONAL_DRIFT/);
  assert.equal(engine.fingerprint(f.root), before);
});
test('a reference to an isolated project cannot receive a successful build receipt', async t => {
  const f = fixture(t);
  write(path.join(f.root, 'Core.csproj'), '<Project Sdk="Microsoft.NET.Sdk"><ItemGroup><ProjectReference Include="../isolated/Api.csproj" /></ItemGroup></Project>');
  await assert.rejects(engine.deliver(f.context(), 'final', f), /PROJECT_REFERENCE_OUTSIDE_DESTINATIONS/);
  assert.throws(() => engine.verify(f.context(), 'final'), /PENDING/);
});
test('public PowerShell CLI delivers and emits JSON without Jira configuration', { timeout: 120000 }, t => {
  const f = fixture(t), tools = path.join(f.root, 'Tools/jira-open'); fs.mkdirSync(tools, { recursive: true });
  for (const name of ['opsxj.ps1', 'local-delivery.cjs', 'api-run.ps1']) fs.copyFileSync(path.join(__dirname, name), path.join(tools, name));
  const env = { ...process.env };
  for (const key of ['JIRA_BASE_URL', 'JIRA_EMAIL', 'JIRA_API_TOKEN', 'GITHUB_TOKEN']) delete env[key];
  const result = cp.spawnSync(process.platform === 'win32' ? 'powershell.exe' : 'pwsh', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(tools, 'opsxj.ps1'), 'orchestrate:local-delivery', f.issue, '-Stage', 'final', '-NonInteractive', '-Output', 'json'], { cwd: f.root, env, encoding: 'utf8', windowsHide: true, timeout: 110000 });
  assert.equal(result.status, 0, 'CLI failed: ' + (result.stderr || result.stdout));
  assert.equal(JSON.parse(result.stdout).state, 'verified');
  assert.equal(fs.existsSync(path.join(f.root, 'openspec/logs/SCRUM-999.lock')), false);
});
