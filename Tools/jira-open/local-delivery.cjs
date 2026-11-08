'use strict';

// Local delivery is independent of CI reconstruction. All recovery data stays in
// git-common-dir; stdout only contains the public, sanitized result.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const crypto = require('node:crypto');
const canonical = value => fs.realpathSync.native(value);
const equalPath = (left, right) => process.platform === 'win32' ? left.toLowerCase() === right.toLowerCase() : left === right;
const hash = value => crypto.createHash('sha256').update(value).digest('hex');
const text = value => value == null ? null : value.toString('utf8').replace(/^\uFEFF/, '').replace(/\r\n/g, '\n');
const same = (a, b) => (a == null || b == null) ? a === b : (a.includes(0) || b.includes(0) ? a.equals(b) : text(a) === text(b));
const metadata = file => /^(Docs\/|openspec\/(changes|specs)\/)/i.test(file);
const fail = code => { throw new Error('OPSXJ_LOCAL_DELIVERY_' + code); };
function git(repo, args, allow = [0], input) {
  const result = cp.spawnSync('git', ['-c', 'safe.directory=' + repo, '-C', repo, ...args], {
    input, windowsHide: true, maxBuffer: 64 * 1024 * 1024,
    env: { ...process.env, GIT_TERMINAL_PROMPT: '0', GCM_INTERACTIVE: 'never' }
  });
  if (!allow.includes(result.status)) fail('GIT_' + String(args[0]).replace(/-/g, '_').toUpperCase());
  return { code: result.status, data: result.stdout || Buffer.alloc(0), value: (result.stdout || '').toString('utf8').trim() };
}
const list = buffer => buffer.toString('utf8').split('\0').filter(Boolean);
function json(file) { try { return JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, '')); } catch { fail('JSON_INVALID'); } }
function atomic(file, data) {
  fs.mkdirSync(path.dirname(file), { recursive: true });
  const temporary = file + '.' + crypto.randomUUID() + '.tmp';
  fs.writeFileSync(temporary, JSON.stringify(data, null, 2) + '\n', { mode: 0o600 });
  fs.renameSync(temporary, file);
}
function inside(root, candidate) {
  const relative = path.relative(root, candidate);
  return relative === '' || (!relative.startsWith('..' + path.sep) && relative !== '..' && !path.isAbsolute(relative));
}
function safeFile(root, relative) {
  const resolved = path.resolve(root, relative);
  if (!inside(root, resolved) || resolved === root || relative.split(/[\\/]/).some(p => p === '.git')) fail('PATH_UNSAFE');
  let ancestor = resolved;
  while (!fs.existsSync(ancestor)) ancestor = path.dirname(ancestor);
  if (!inside(root, canonical(ancestor))) fail('PATH_UNSAFE');
  return resolved;
}
const normalizeRemote = remote => remote.replace(/\\/g, '/').replace(/\/?\.git\/?$/, '').replace(/\/$/, '').toLowerCase();
function primary(repo) {
  return canonical(git(repo, ['worktree', 'list', '--porcelain']).value.split(/\r?\n/)[0].replace(/^worktree /, ''));
}
function common(repo) { return canonical(path.resolve(repo, git(repo, ['rev-parse', '--git-common-dir']).value)); }
function blob(repo, revision, file) {
  const result = git(repo, ['show', revision + ':' + file], [0, 128]);
  return result.code === 0 ? result.data : null;
}
function fileBytes(repo, file) {
  const resolved = safeFile(repo, file);
  let stat;
  try { stat = fs.lstatSync(resolved); } catch (error) { if (error.code === 'ENOENT') return null; throw error; }
  if (stat.isSymbolicLink() || !stat.isFile()) fail('SYMLINK_OR_SUBMODULE_UNSUPPORTED');
  return fs.readFileSync(resolved);
}
function inventory(repo, excluded = []) {
  const gitlinks = new Set(list(git(repo, ['ls-files', '--stage', '-z']).data).filter(line => line.startsWith('160000 ')).map(line => line.slice(line.indexOf('\t') + 1)));
  const files = [...new Set([...list(git(repo, ['ls-files', '-z']).data), ...list(git(repo, ['ls-files', '--others', '--exclude-standard', '-z']).data)])].sort();
  const result = [];
  for (const file of files) {
    if (metadata(file) || excluded.includes(file)) continue;
    if (gitlinks.has(file)) {
      result.push([file, 'gitlink', git(repo, ['status', '--porcelain=v1', '--untracked-files=all', '--ignore-submodules=none', '--', file]).value]);
      continue;
    }
    const bytes = fileBytes(repo, file);
    result.push([file, bytes == null ? null : hash(bytes.includes(0) ? bytes : Buffer.from(text(bytes)))]);
  }
  const index = git(repo, ['ls-files', '--stage', '-z']).data.toString().split('\0').filter(Boolean).filter(line => !excluded.includes(line.split('\t').slice(1).join('\t')));
  return hash(JSON.stringify({ files: result, index }));
}
function fingerprint(repo) {
  const dirty = list(git(repo, ['status', '--porcelain=v1', '-z', '--untracked-files=all']).data);
  const files = [...new Set([...list(git(repo, ['diff', '--no-renames', '--name-only', '-z', 'HEAD']).data), ...list(git(repo, ['ls-files', '--others', '--exclude-standard', '-z']).data)])].sort();
  return hash(JSON.stringify({ head: git(repo, ['rev-parse', 'HEAD']).value, branch: git(repo, ['branch', '--show-current']).value,
    index: git(repo, ['ls-files', '--stage', '-z']).value, dirty, files: files.map(f => [f, fileBytes(repo, f)?.toString('base64') ?? null]) }));
}
function toolDigest(root) {
  return hash(['local-delivery.cjs', 'opsxj.ps1', 'api-run.ps1'].map(name => {
    const file = path.join(root, 'Tools/jira-open', name);
    return [name, fs.existsSync(file) ? hash(text(fs.readFileSync(file))) : null];
  }).map(JSON.stringify).join('\n'));
}
function locateChange(root, issue, activeOnly = false) {
  const base = path.join(root, 'openspec/changes'), found = [];
  for (const parent of [base, ...(activeOnly ? [] : [path.join(base, 'archive'), path.join(root, 'openspec/archive')])]) {
    if (!fs.existsSync(parent)) continue;
    for (const directory of fs.readdirSync(parent, { withFileTypes: true }).filter(e => e.isDirectory() && e.name !== 'archive')) {
      const changeRoot = path.join(parent, directory.name), statePath = path.join(changeRoot, 'orchestration-state.json');
      if (!fs.existsSync(statePath)) continue;
      const state = json(statePath);
      if (state.localDelivery && state.localDelivery.policy !== 'required') fail('POLICY_INVALID');
      if ((!issue && state.localDelivery?.policy === 'required') || (issue && state.issueKey?.toUpperCase() === issue.toUpperCase())) found.push({ root: changeRoot, state });
    }
  }
  if (found.length > 1) fail('CHANGE_AMBIGUOUS');
  return found[0];
}
function context(repoRoot, issue, changeRoot) {
  if (!/^[A-Z][A-Z0-9]*-\d+$/i.test(issue)) fail('ISSUE_INVALID');
  const sourceRoot = canonical(repoRoot), root = primary(sourceRoot), workspace = path.dirname(root);
  if (root.split(path.sep).some(segment => ['.tmp', '.opsxj'].includes(segment.toLowerCase()))) fail('DESTINATION_NOT_PRIMARY');
  const change = changeRoot ? { root: canonical(changeRoot), state: json(path.join(changeRoot, 'orchestration-state.json')) } : locateChange(sourceRoot, issue);
  if (!change || change.state.issueKey?.toUpperCase() !== issue.toUpperCase()) fail('STATE_NOT_FOUND');
  const bindingPath = path.join(common(root), 'opsxj/local-delivery/workspace.json');
  if (fs.existsSync(bindingPath)) {
    const binding = json(bindingPath);
    if (!binding.root || !fs.existsSync(binding.root) || !equalPath(canonical(binding.root), root)) fail('WORKSPACE_BINDING_MISMATCH');
  } else if (change.state.localDelivery) fail('WORKSPACE_BINDING_REQUIRED');
  if (!inside(sourceRoot, change.root)) {
    // Archive preparation may live in a registered worktree of this same
    // coordinator. An unrelated checkout is never a trusted change source.
    const owner = git(change.root, ['rev-parse', '--show-toplevel']).value;
    const ownerRoot = canonical(owner);
    if (!equalPath(common(ownerRoot), common(sourceRoot)) || (!inside(path.join(ownerRoot, 'openspec/changes'), change.root) && !inside(path.join(ownerRoot, 'openspec/archive'), change.root))) fail('CHANGE_PATH_UNSAFE');
  }
  const catalog = json(path.join(sourceRoot, 'openspec/context/repo-catalog.json'));
  const repositories = catalog.repos.filter(r => r.requiredForBackendBuild);
  if (!repositories.length || new Set(repositories.map(r => r.name)).size !== repositories.length) fail('CATALOG_INVALID');
  const entries = repositories.map(repo => {
    const destination = path.resolve(root, repo.relativePath);
    if (!inside(workspace, destination) || !fs.existsSync(destination) || !equalPath(canonical(destination), destination)) fail('DESTINATION_UNSAFE');
    if (!equalPath(canonical(git(destination, ['rev-parse', '--show-toplevel']).value), destination) || !equalPath(primary(destination), destination)) fail('DESTINATION_NOT_PRIMARY');
    if (normalizeRemote(git(destination, ['remote', 'get-url', 'origin']).value) !== normalizeRemote(repo.remoteUrl)) fail('REMOTE_MISMATCH');
    return { ...repo, destination, baseBranch: repo.allowedBaseBranches?.[0] || catalog.workspace.defaultBaseBranch || 'main' };
  });
  for (const a of entries) for (const b of entries) if (a !== b && inside(a.destination, b.destination)) fail('DESTINATIONS_OVERLAP');
  const store = path.join(common(root), 'opsxj/local-delivery', issue.toUpperCase());
  return { root, sourceRoot, workspace, change, catalog, entries, issue: issue.toUpperCase(), store, tools: toolDigest(sourceRoot) };
}
function request(ctx, stage, fetch) {
  const manifestPath = path.join(ctx.change.root, 'build-manifest.json');
  const manifest = stage === 'final' ? (fs.existsSync(manifestPath) ? json(manifestPath) : fail('MANIFEST_REQUIRED')) : null;
  const pinned = manifest ? [manifest.coordinator, ...manifest.repositories] : [];
  if (manifest && (pinned.length !== ctx.entries.length || new Set(pinned.map(r => r.repo)).size !== pinned.length)) fail('MANIFEST_INCOMPLETE');
  return ctx.entries.map(repo => {
    if (fetch && stage === 'final') git(repo.destination, ['fetch', '--no-tags', 'origin', repo.baseBranch]);
    let target, branch;
    if (stage === 'final') {
      const pin = pinned.find(p => p.repo === repo.name);
      if (!pin || !/^[0-9a-f]{40}$/i.test(pin.sha) || normalizeRemote(pin.remote) !== normalizeRemote(repo.remoteUrl)) fail('MANIFEST_INVALID');
      target = pin.sha.toLowerCase(); branch = repo.baseBranch;
      if (git(repo.destination, ['cat-file', '-e', target + '^{commit}'], [0, 1, 128]).code !== 0) {
        if (!fetch) fail('COMMIT_UNAVAILABLE');
        git(repo.destination, ['fetch', '--no-tags', 'origin', target]);
      }
      const remote = git(repo.destination, ['rev-parse', '--verify', 'refs/remotes/origin/' + branch]).value;
      git(repo.destination, ['merge-base', '--is-ancestor', target, remote]);
      if (repo.name === ctx.catalog.workspace.coordinatorRepo) {
        const functionalChanges = list(git(repo.destination, ['diff', '--name-only', '-z', target, remote]).data).filter(f => !metadata(f));
        if (functionalChanges.length) fail('COORDINATOR_FUNCTIONAL_DRIFT');
        target = remote;
      }
    } else {
      const state = ctx.change.state.repos.find(r => r.name === repo.name);
      const dependency = ctx.change.state.dependencyResolution?.entries.find(r => r.repo === repo.name);
      branch = state && state.impactType === 'implementation_required' ? 'local-delivery/' + ctx.issue.toLowerCase() : repo.baseBranch;
      if (branch.startsWith('local-delivery/')) {
        const sourceRef = state.branch;
        if (!sourceRef || git(repo.destination, ['check-ref-format', '--branch', sourceRef], [0, 128]).code !== 0) fail('SOURCE_BRANCH_INVALID');
        target = git(repo.destination, ['rev-parse', '--verify', 'refs/heads/' + sourceRef + '^{commit}'], [0, 128]).value;
        if (!/^[0-9a-f]{40}$/i.test(target)) fail('DEVELOPMENT_SNAPSHOT_REQUIRED');
      } else target = dependency?.sha || git(repo.destination, ['rev-parse', '--verify', 'refs/heads/' + repo.baseBranch]).value;
    }
    git(repo.destination, ['check-ref-format', '--branch', branch]);
    git(repo.destination, ['cat-file', '-e', target + '^{commit}']);
    const worktrees = git(repo.destination, ['worktree', 'list', '--porcelain']).value.split(/\r?\n\r?\n/);
    if (worktrees.some(w => w.includes('branch refs/heads/' + branch + '\n') || w.endsWith('branch refs/heads/' + branch))) {
      for (const worktree of worktrees) {
        if (worktree.split(/\r?\n/).includes('branch refs/heads/' + branch) && !equalPath(canonical(worktree.split(/\r?\n/)[0].slice(9)), repo.destination)) fail('BRANCH_IN_OTHER_WORKTREE');
      }
    }
    return { name: repo.name, destination: repo.destination, projectFile: repo.projectFile, target, branch };
  });
}
function encode(value) { return value == null ? null : value.toString('base64'); }
function decode(value) { return value == null ? null : Buffer.from(value, 'base64'); }
function merge(ctx, repo, file, local, base, incoming) {
  if (same(local, incoming) || same(local, base)) return incoming;
  if (same(base, incoming)) return local;
  if (local && incoming && file.endsWith('.cs')) {
    const ancestors = git(repo, ['log', '-30', '--format=%H', ctx.target, '--', file]).value.split(/\s+/).filter(Boolean);
    if (ancestors.some(sha => same(blob(repo, sha, file), local))) return incoming;
  }
  if (!local || !base || !incoming || local.includes(0) || base.includes(0) || incoming.includes(0)) fail('CONTENT_CONFLICT');
  const prefix = path.join(ctx.temp, crypto.randomUUID());
  for (const [suffix, bytes] of [['local', local], ['base', base], ['incoming', incoming]]) fs.writeFileSync(prefix + '.' + suffix, text(bytes), { mode: 0o600 });
  const merged = cp.spawnSync('git', ['merge-file', '-p', prefix + '.local', prefix + '.base', prefix + '.incoming'], { windowsHide: true, maxBuffer: 16 * 1024 * 1024 });
  for (const suffix of ['local', 'base', 'incoming']) fs.unlinkSync(prefix + '.' + suffix);
  if (merged.status !== 0) fail('CONTENT_CONFLICT');
  return merged.stdout;
}
function assertUnchangedGitlinks(repo, target) {
  const tree = revision => new Map(list(git(repo, ['ls-tree', '-r', '-z', revision]).data).map(line => [line.slice(line.indexOf('\t') + 1), line.slice(0, line.indexOf('\t'))]));
  const head = tree('HEAD'), incoming = tree(target);
  const index = new Map(list(git(repo, ['ls-files', '--stage', '-z']).data).map(line => [line.slice(line.indexOf('\t') + 1), line.slice(0, line.indexOf('\t'))]));
  const special = new Set([...head, ...incoming, ...index].filter(([, value]) => /^(120000|160000) /.test(value)).map(([file]) => file));
  for (const file of special) {
    const current = head.get(file), next = incoming.get(file), staged = index.get(file);
    if (!current?.startsWith('160000 commit ') || current !== next || staged !== '160000 ' + current.slice(14) + ' 0') fail('SYMLINK_OR_SUBMODULE_UNSUPPORTED');
    safeFile(repo, file);
    if (git(repo, ['status', '--porcelain=v1', '--untracked-files=all', '--ignore-submodules=none', '--', file]).value) fail('GITLINK_DIRTY');
  }
}
function prepare(ctx, targets) {
  const temp = path.join(ctx.store, 'merge-private'); fs.mkdirSync(temp, { recursive: true });
  return targets.map(target => {
    const repo = target.destination, head = git(repo, ['rev-parse', 'HEAD']).value;
    assertUnchangedGitlinks(repo, target.target);
    const branchBefore = git(repo, ['branch', '--show-current']).value;
    const branchTip = git(repo, ['rev-parse', '--verify', 'refs/heads/' + target.branch], [0, 128]).value;
    if (/^[0-9a-f]{40}$/i.test(branchTip)) git(repo, ['merge-base', '--is-ancestor', branchTip, target.target]);
    if (list(git(repo, ['ls-files', '--unmerged', '-z']).data).length) fail('INDEX_UNMERGED');
    const files = [...new Set([...list(git(repo, ['diff', '--no-renames', '--name-only', '-z', 'HEAD']).data), ...list(git(repo, ['ls-files', '--others', '--exclude-standard', '-z']).data)])];
    const incomingChanges = list(git(repo, ['diff', '--name-only', '-z', head, target.target]).data);
    for (const file of incomingChanges) {
      if (fileBytes(repo, file) && !blob(repo, 'HEAD', file) && !files.includes(file)) fail('IGNORED_FILE_COLLISION');
    }
    const changes = files.map(file => {
      const before = blob(repo, 'HEAD', file), index = blob(repo, '', file), work = fileBytes(repo, file), incoming = blob(repo, target.target, file);
      const mergedIndex = merge({ target: target.target, temp }, repo, file, index, before, incoming);
      const mergedWork = merge({ target: target.target, temp }, repo, file, work, index, mergedIndex);
      const modeLine = git(repo, ['ls-files', '--stage', '--', file]).value;
      const mode = modeLine.match(/^([0-9]+) /)?.[1] || '100644';
      return { file, beforeIndex: encode(index), beforeWork: encode(work), workMode: work ? fs.statSync(safeFile(repo, file)).mode & 0o777 : null, index: encode(mergedIndex), work: encode(mergedWork), incoming: encode(incoming), mode,
        residual: !same(mergedIndex, incoming) || !same(mergedWork, incoming), disposition: same(mergedWork, incoming) && same(mergedIndex, incoming) ? 'integrated' : 'preserved' };
    });
    return { ...target, head, branchBefore, branchTip: /^[0-9a-f]{40}$/i.test(branchTip) ? branchTip : null, beforeFingerprint: fingerprint(repo), changes, phase: 'planned', restoredFiles: [] };
  });
}
function restoreFile(entry, change) {
  const repo = entry.destination, expectedIndex = decode(change.index), expectedWork = decode(change.work), incoming = decode(change.incoming);
  const actualIndex = blob(repo, '', change.file), actualWork = fileBytes(repo, change.file);
  if ((!same(actualIndex, incoming) && !same(actualIndex, expectedIndex)) || (!same(actualWork, incoming) && !same(actualWork, expectedWork))) fail('CONCURRENT_EDIT');
  if (!same(expectedIndex, incoming)) {
    if (expectedIndex == null) git(repo, ['update-index', '--force-remove', '--', change.file]);
    else {
      const object = git(repo, ['hash-object', '-w', '--stdin'], [0], expectedIndex).value;
      git(repo, ['update-index', '--add', '--cacheinfo', change.mode + ',' + object + ',' + change.file]);
    }
  }
  const destination = safeFile(repo, change.file);
  if (expectedWork == null) { if (fs.existsSync(destination)) fs.unlinkSync(destination); }
  else {
    fs.mkdirSync(path.dirname(destination), { recursive: true }); fs.writeFileSync(destination, expectedWork, { mode: 0o600 });
    if (change.workMode != null) fs.chmodSync(destination, change.workMode);
  }
}
function applyEntry(entry, journal, save) {
  const repo = entry.destination;
  if (entry.phase === 'restored') {
    if (fingerprint(repo) !== entry.afterFingerprint) fail('CONCURRENT_EDIT');
    return;
  }
  if (entry.phase === 'planned') {
    if (fingerprint(repo) !== entry.beforeFingerprint) fail('CONCURRENT_EDIT');
    const currentBranchTip = git(repo, ['rev-parse', '--verify', 'refs/heads/' + entry.branch], [0, 128]).value;
    if ((/^[0-9a-f]{40}$/i.test(currentBranchTip) ? currentBranchTip : null) !== entry.branchTip) fail('CONCURRENT_EDIT');
    entry.phase = 'backup_pending'; save();
  }
  if (entry.phase === 'backup_pending') {
    const backup = 'opsxj-backup/' + journal.issue.toLowerCase() + '/' + journal.id;
    const existing = git(repo, ['rev-parse', '--verify', 'refs/heads/' + backup], [0, 128]).value;
    if (/^[0-9a-f]{40}$/i.test(existing) && existing !== entry.head) fail('BACKUP_REF_CHANGED');
    if (existing !== entry.head) git(repo, ['branch', backup, entry.head]);
    entry.backupBranch = backup;
    const marker = 'opsxj-local-delivery:' + journal.id;
    const previous = git(repo, ['stash', 'list', '--format=%H%x09%s']).value.split(/\r?\n/).find(line => line.includes(marker));
    if (previous) entry.backupStash = previous.split('\t')[0];
    else if (entry.changes.length) {
      if (fingerprint(repo) !== entry.beforeFingerprint) fail('CONCURRENT_EDIT');
      git(repo, ['stash', 'push', '--include-untracked', '--message', marker]);
      entry.backupStash = git(repo, ['rev-parse', 'refs/stash']).value;
    }
    if (git(repo, ['status', '--porcelain=v1', '--untracked-files=all']).value) fail('CONCURRENT_EDIT');
    entry.phase = 'updating'; save();
  }
  if (entry.phase === 'updating') {
    const actual = git(repo, ['rev-parse', 'HEAD']).value;
    if (![entry.head, entry.branchTip, entry.target].includes(actual) || git(repo, ['status', '--porcelain=v1', '--untracked-files=all']).value) fail('CONCURRENT_EDIT');
    const branch = git(repo, ['branch', '--show-current']).value;
    if (branch !== entry.branch) {
      if (entry.branchTip) git(repo, ['switch', entry.branch]);
      else git(repo, ['switch', '-c', entry.branch, entry.target]);
    }
    git(repo, ['merge', '--ff-only', entry.target]);
    entry.guardDigest = inventory(repo, entry.changes.filter(c => c.residual).map(c => c.file));
    entry.phase = 'restoring'; save();
  }
  if (entry.phase === 'restoring') {
    if (git(repo, ['rev-parse', 'HEAD']).value !== entry.target || git(repo, ['branch', '--show-current']).value !== entry.branch
      || inventory(repo, entry.changes.filter(c => c.residual).map(c => c.file)) !== entry.guardDigest) fail('CONCURRENT_EDIT');
    for (const change of entry.changes.filter(c => c.residual)) {
      restoreFile(entry, change);
      if (!entry.restoredFiles.includes(change.file)) entry.restoredFiles.push(change.file);
      save();
    }
    entry.afterFingerprint = fingerprint(repo); entry.phase = 'restored'; save();
  }
}
function checkReferences(ctx, evaluate = false) {
  const projects = new Set(ctx.entries.map(r => path.resolve(r.destination, r.projectFile)));
  for (const repo of ctx.entries) {
    const file = path.join(repo.destination, repo.projectFile);
    if (!fs.existsSync(file)) fail('PROJECT_MISSING');
    const source = fs.readFileSync(file, 'utf8');
    for (const match of source.matchAll(/<ProjectReference\b[^>]*\bInclude="([^"]+)"/g)) {
      const include = match[1].replace(/\$\(SatelliteRoot\)/g, '..').replace(/\\/g, path.sep);
      if (include.includes('$(') || !projects.has(path.resolve(repo.destination, include))) fail('PROJECT_REFERENCE_OUTSIDE_DESTINATIONS');
    }
    if (evaluate) {
      const evaluated = cp.spawnSync('dotnet', ['msbuild', file, '-nologo', '-getItem:ProjectReference', '-property:SatelliteRoot=..'], { cwd: ctx.root, windowsHide: true, maxBuffer: 16 * 1024 * 1024 });
      if (evaluated.status !== 0) fail('PROJECT_REFERENCE_EVALUATION_FAILED');
      let items;
      try { items = JSON.parse(evaluated.stdout.toString('utf8')).Items.ProjectReference; } catch { fail('PROJECT_REFERENCE_EVALUATION_FAILED'); }
      if (items.some(item => !projects.has(path.resolve(item.FullPath)))) fail('PROJECT_REFERENCE_OUTSIDE_DESTINATIONS');
    }
  }
}
function verify(ctx, stage) {
  const file = path.join(ctx.store, stage + '.receipt.json');
  if (!fs.existsSync(file)) fail('PENDING');
  const receipt = json(file), targets = request(ctx, stage, false);
  if (receipt.result !== 'PASS' || receipt.tools !== ctx.tools || receipt.catalog !== hash(JSON.stringify(ctx.catalog)) || receipt.issue !== ctx.issue) fail('STALE');
  for (const target of targets) {
    const previous = receipt.repos.find(r => r.name === target.name);
    if (!previous || previous.target !== target.target || previous.destination !== target.destination || previous.branch !== target.branch
      || git(target.destination, ['rev-parse', 'HEAD']).value !== target.target || git(target.destination, ['branch', '--show-current']).value !== target.branch
      || inventory(target.destination) !== previous.digest) fail('STALE');
  }
  checkReferences(ctx);
  return { state: 'verified', stage, issueKey: ctx.issue, repos: receipt.repos.map(r => ({ name: r.name, sha: r.target, digest: r.digest })), build: receipt.build };
}
async function deliver(ctx, stage, options = {}) {
  fs.mkdirSync(ctx.store, { recursive: true });
  const lockFile = path.join(common(ctx.root), 'opsxj/local-delivery/workspace.lock');
  let lock;
  const recoveryFile = lockFile + '.recovery';
  if (fs.existsSync(recoveryFile)) fail('LOCKED');
  try { lock = fs.openSync(lockFile, 'wx', 0o600); }
  catch {
    let recovery;
    try {
      recovery = fs.openSync(recoveryFile, 'wx', 0o600);
      const previous = fs.readFileSync(lockFile, 'utf8'), owner = JSON.parse(previous);
      let dead = false;
      try { process.kill(owner.pid, 0); } catch (error) { dead = error.code === 'ESRCH'; }
      if (!dead || fs.readFileSync(lockFile, 'utf8') !== previous) fail('LOCKED');
      fs.unlinkSync(lockFile);
      lock = fs.openSync(lockFile, 'wx', 0o600);
    } catch { fail('LOCKED'); }
    finally { if (recovery != null) { fs.closeSync(recovery); fs.unlinkSync(recoveryFile); } }
  }
  fs.writeFileSync(lock, JSON.stringify({ pid: process.pid, id: crypto.randomUUID() }));
  try {
    try { return verify(ctx, stage); } catch { /* Reconcile or rebuild a stale/missing receipt. */ }
    const targets = request(ctx, stage, true);
    const contract = hash(JSON.stringify({ stage, targets, catalog: ctx.catalog, tools: ctx.tools }));
    const journalPath = path.join(ctx.store, stage + '.journal.json');
    let journal = fs.existsSync(journalPath) ? json(journalPath) : null;
    const canReplan = journal && ['verified', 'restored', 'build_failed'].includes(journal.state);
    if (journal && journal.contract !== contract && !canReplan) fail('PLAN_CHANGED');
    if (!journal || journal.contract !== contract || (canReplan && journal.entries.some(e => fingerprint(e.destination) !== e.afterFingerprint))) {
      if (journal) atomic(path.join(ctx.store, 'history', journal.id + '.json'), journal);
      journal = { schemaVersion: '1.0', id: crypto.randomUUID(), issue: ctx.issue, stage, contract, state: 'applying', entries: prepare(ctx, targets) };
      atomic(journalPath, journal);
    }
    const save = () => atomic(journalPath, journal);
    for (const entry of journal.entries) {
      applyEntry(entry, journal, save);
      if (options.afterRepo) await options.afterRepo(entry);
    }
    journal.state = 'restored'; save();
    checkReferences(ctx, !options.buildRunner);
    const beforeBuild = targets.map(r => inventory(r.destination));
    const solution = path.resolve(ctx.root, ctx.catalog.workspace.solutionRelativePath || ctx.catalog.workspace.solution);
    if (!inside(ctx.root, solution) || !fs.existsSync(solution)) fail('SOLUTION_MISSING');
    journal.state = 'building'; save();
    const build = options.buildRunner ? await options.buildRunner({ cwd: ctx.root, solution }) : cp.spawnSync('dotnet', ['build', solution, '--configuration', 'Debug', '-property:SatelliteRoot=..'], { cwd: ctx.root, windowsHide: true, maxBuffer: 64 * 1024 * 1024 });
    fs.writeFileSync(path.join(ctx.store, stage + '.build-private.log'), Buffer.concat([Buffer.from(build.stdout || ''), Buffer.from(build.stderr || '')]), { mode: 0o600 });
    if (build.status !== 0) { journal.state = 'build_failed'; save(); fail('BUILD_FAILED'); }
    if (targets.some((r, i) => inventory(r.destination) !== beforeBuild[i])) fail('CHANGED_DURING_BUILD');
    const receipt = { issue: ctx.issue, stage, result: 'PASS', tools: ctx.tools, catalog: hash(JSON.stringify(ctx.catalog)), verifiedAtUtc: new Date().toISOString(),
      build: { command: 'dotnet build ' + path.relative(ctx.root, solution).replace(/\\/g, '/') + ' --configuration Debug -property:SatelliteRoot=..', exitCode: build.status },
      repos: targets.map((r, index) => ({ ...r, digest: beforeBuild[index] })) };
    atomic(path.join(ctx.store, stage + '.receipt.json'), receipt);
    journal.state = 'verified'; save();
    const currentChange = fs.existsSync(path.join(ctx.change.root, 'orchestration-state.json')) ? ctx.change.root : undefined;
    return verify(context(ctx.sourceRoot, ctx.issue, currentChange), stage);
  } finally { if (lock != null) { fs.closeSync(lock); fs.unlinkSync(lockFile); } }
}
function apiCheck(root, issue, actualProject) {
  const change = locateChange(root, issue, true);
  if (!change) return issue ? fail('STATE_NOT_FOUND') : { state: 'not_required' };
  const ctx = context(root, change.state.issueKey, change.root);
  if (actualProject) {
    const api = ctx.entries.find(repo => repo.name === 'DocuArchi.Api' || repo.canonicalName === 'DocuArchi.Api' || repo.role === 'api-boundary');
    const expected = api && path.join(api.destination, api.projectFile);
    if (!expected || !fs.existsSync(actualProject) || !fs.existsSync(expected) || !equalPath(canonical(actualProject), canonical(expected))) fail('API_PROJECT_NOT_DELIVERED');
  }
  try { return verify(ctx, 'development'); } catch { return verify(ctx, 'final'); }
}
async function main(argv) {
  const [mode, root, issue, stage = 'development', changeRoot] = argv;
  if (mode === 'canonical-path') return { path: canonical(root) };
  if (mode === 'api-check') return apiCheck(root, issue);
  if (mode === 'api-check-project') return apiCheck(root, argv[3], argv[2]);
  if (mode === 'close-check') {
    const change = locateChange(root, issue);
    if (!change) return { state: 'not_required' };
    return verify(context(root, issue, change.root), 'final');
  }
  if (!['deliver', 'verify'].includes(mode) || !['development', 'final'].includes(stage)) fail('ARGUMENTS_INVALID');
  const ctx = context(root, issue, changeRoot);
  return mode === 'deliver' ? deliver(ctx, stage) : verify(ctx, stage);
}
if (require.main === module) main(process.argv.slice(2)).then(result => console.log(JSON.stringify(result))).catch(error => {
  const code = /^OPSXJ_LOCAL_DELIVERY_[A-Z_]+$/.test(error.message) ? error.message : 'OPSXJ_LOCAL_DELIVERY_OPERATION_FAILED';
  console.log(JSON.stringify({ state: 'local_delivery_pending', errorCode: code, nextAction: 'Run opsxj:orchestrate:local-delivery for this issue; preserve backups and resolve any reported conflict before retrying.' }));
  process.exitCode = 1;
});
module.exports = { context, request, prepare, deliver, verify, apiCheck, locateChange, inventory, fingerprint, main };
