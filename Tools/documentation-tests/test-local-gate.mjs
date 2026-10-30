import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const coordinator = path.resolve(here, '../..');
test('gate real exige politica y no permite omitir codigo productivo', { timeout: 60000 }, () => {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'opsxj-doc-gate-'));
  try {
    for (const dir of ['Tools/jira-open', 'Tools/documentation-tests', 'openspec/changes/change-local', 'Module', 'Docs/Architecture/Core/Fixture'])
      fs.mkdirSync(path.join(root, dir), { recursive: true });
    fs.copyFileSync(path.join(coordinator, 'Tools/jira-open/documentation-local.ps1'), path.join(root, 'Tools/jira-open/documentation-local.ps1'));
    fs.copyFileSync(path.join(here, 'test-local-gate.ps1'), path.join(root, 'Tools/jira-open/test.ps1'));
    fs.writeFileSync(path.join(root, 'Tools/documentation-tests/validate-local.mjs'), '// Node simulado en prueba de gate.');
    for (const args of [['init', '-q'], ['config', 'user.name', 'doc-test'], ['config', 'user.email', 'doc-test@example.com'], ['config', 'core.autocrlf', 'false']]) {
      const result = spawnSync('git', ['-C', root, ...args], { encoding: 'utf8' });
      assert.equal(result.status, 0, result.stderr);
    }
    fs.writeFileSync(path.join(root, 'README.md'), 'fixture');
    for (const args of [['add', 'README.md'], ['commit', '-qm', 'base'], ['branch', '-M', 'main'], ['checkout', '-qb', 'change-local']]) {
      const result = spawnSync('git', ['-C', root, ...args], { encoding: 'utf8' });
      assert.equal(result.status, 0, result.stderr);
    }
    const result = spawnSync('powershell', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(root, 'Tools/jira-open/test.ps1')],
      { encoding: 'utf8', timeout: 55000, env: { ...process.env, DOC_FIXTURE_ROOT: root, DOC_SOURCE_ROOT: coordinator } });
    assert.equal(result.status, 0, result.stdout + '\n' + result.stderr);
    assert.match(result.stdout, /PASS: 10 escenarios/);
    // El comando docs-review debe delegar al runner local y publicar su hallazgo en el reporte existente.
    fs.copyFileSync(path.join(coordinator, 'Tools/jira-open/opsxj.ps1'), path.join(root, 'Tools/jira-open/opsxj.ps1'));
    fs.mkdirSync(path.join(root, 'Docs/Architecture/Core/Skills'), { recursive: true });
    fs.writeFileSync(path.join(root, 'Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md'), 'fixture');
    fs.writeFileSync(path.join(root, 'Tools/documentation-tests/validate-local.mjs'), 'console.log(JSON.stringify({status:"failed",findings:["DOC_SIGNATURE: Metodo falso"]})); process.exitCode=1;');
    const review = spawnSync('powershell', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(root, 'Tools/jira-open/opsxj.ps1'),
      'docs-review', path.join(root, 'Docs/Architecture/Core/Fixture')], { encoding: 'utf8', timeout: 30000 });
    assert.equal(review.status, 1, review.stdout + review.stderr);
    assert.match(review.stdout, /DOC_LOCAL_FAILED/); assert.match(review.stdout, /DOC_SIGNATURE/);
  } finally { fs.rmSync(root, { recursive: true, force: true }); }
});
