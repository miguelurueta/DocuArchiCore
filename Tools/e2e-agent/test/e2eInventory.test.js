const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const test = require('node:test');
const { buildE2eInventory } = require('../src/e2eInventory');

test('inventory discovers an existing live runner without a manual ticket catalog', () => {
  const agentRoot = path.resolve(__dirname, '..');
  const workspaceRoot = path.resolve(agentRoot, '..', '..');
  const inventory = buildE2eInventory({ scope: 'scrum-364', agentRoot, workspaceRoot });
  const live = inventory.findings.find((item) => item.type === 'live_e2e' && item.source.endsWith('scrum364RbacContextHistory.live.e2e.test.js'));
  assert.ok(live);
  assert.equal(live.command, 'node --test Tools/e2e-agent/test/scrum364RbacContextHistory.live.e2e.test.js');
  assert.ok(inventory.findings.some((item) => item.type === 'declared_scenario' && item.source.endsWith('scrum-364-context-read-only.scenario.json')));
});

test('inventory reports empty specific coverage without reading local configuration', () => {
  const tempRoot = fs.mkdtempSync(path.join(os.tmpdir(), 'e2e-inventory-'));
  try {
    const agentRoot = path.join(tempRoot, 'Tools', 'e2e-agent');
    fs.mkdirSync(path.join(agentRoot, 'test'), { recursive: true });
    fs.writeFileSync(path.join(agentRoot, 'config.local.example.json'), JSON.stringify({ flows: {} }), 'utf8');
    fs.writeFileSync(path.join(agentRoot, 'config.local.json'), JSON.stringify({ password: 'must-not-be-read' }), 'utf8');
    const inventory = buildE2eInventory({ scope: 'inexistente', agentRoot, workspaceRoot: tempRoot });
    assert.equal(inventory.summary.specificCoverageFound, false);
    assert.equal(JSON.stringify(inventory).includes('must-not-be-read'), false);
    assert.match(inventory.recommendations[0], /No hay cobertura específica/);
  } finally {
    fs.rmSync(tempRoot, { recursive: true, force: true });
  }
});

test('inventory output ordering is deterministic', () => {
  const agentRoot = path.resolve(__dirname, '..');
  const workspaceRoot = path.resolve(agentRoot, '..', '..');
  const first = buildE2eInventory({ scope: 'carga', agentRoot, workspaceRoot });
  const second = buildE2eInventory({ scope: 'carga', agentRoot, workspaceRoot });
  assert.deepEqual(first, second);
});

test('inventory detects a newly added compatible live runner without changing a catalog', () => {
  const tempRoot = fs.mkdtempSync(path.join(os.tmpdir(), 'e2e-inventory-discovery-'));
  try {
    const agentRoot = path.join(tempRoot, 'Tools', 'e2e-agent');
    const testRoot = path.join(agentRoot, 'test');
    fs.mkdirSync(testRoot, { recursive: true });
    fs.writeFileSync(path.join(agentRoot, 'config.local.example.json'), JSON.stringify({ flows: {} }), 'utf8');
    fs.writeFileSync(path.join(testRoot, 'scrum999NuevoModulo.live.e2e.test.js'), '// modulo-nuevo', 'utf8');
    const inventory = buildE2eInventory({ scope: 'modulo-nuevo', agentRoot, workspaceRoot: tempRoot });
    assert.equal(inventory.findings.filter((item) => item.type === 'live_e2e').length, 1);
    assert.match(inventory.findings[0].source, /scrum999NuevoModulo\.live\.e2e\.test\.js$/);
  } finally {
    fs.rmSync(tempRoot, { recursive: true, force: true });
  }
});
