const fs = require('node:fs');
const path = require('node:path');

const INVENTORY_SCHEMA_VERSION = 1;
const LIVE_TEST_PATTERN = /\.live\.e2e\.test\.js$/i;
const CONTRACT_TEST_PATTERN = /(contract|schema|openapi)/i;
const CONCURRENCY_TEST_PATTERN = /concurren/i;
const LOAD_PATTERN = /(load|performance|carga)/i;
const SKIPPED_DIRECTORIES = new Set(['node_modules', 'reports', '.tmp', '.git']);

function listFiles(rootPath) {
  if (!fs.existsSync(rootPath)) return [];
  const files = [];
  const pending = [rootPath];
  while (pending.length) {
    const current = pending.pop();
    for (const entry of fs.readdirSync(current, { withFileTypes: true })) {
      if (SKIPPED_DIRECTORIES.has(entry.name)) continue;
      const absolutePath = path.join(current, entry.name);
      if (entry.isDirectory()) pending.push(absolutePath);
      else if (entry.isFile()) files.push(absolutePath);
    }
  }
  return files.sort((left, right) => left.localeCompare(right));
}

function toPortablePath(rootPath, absolutePath) {
  return path.relative(rootPath, absolutePath).split(path.sep).join('/');
}

function normalizeScope(value) {
  return String(value || '').trim().toLocaleLowerCase('es-CO');
}

function matchesScope(scope, ...values) {
  if (!scope) return true;
  return values.some((value) => String(value || '').toLocaleLowerCase('es-CO').includes(scope));
}

function readVersionedText(absolutePath) {
  try {
    return fs.readFileSync(absolutePath, 'utf8');
  } catch {
    return '';
  }
}

function finding({ type, source, title, command, detail }) {
  return { type, source, title, command, detail };
}

function scanTests({ rootPath, scope }) {
  const testRoot = path.join(rootPath, 'test');
  return listFiles(testRoot)
    .filter((absolutePath) => absolutePath.endsWith('.js'))
    .flatMap((absolutePath) => {
      const source = `Tools/e2e-agent/${toPortablePath(rootPath, absolutePath)}`;
      const text = readVersionedText(absolutePath);
      if (!matchesScope(scope, source, text)) return [];
      const fileName = path.basename(absolutePath);
      if (LIVE_TEST_PATTERN.test(fileName)) {
        return [finding({
          type: 'live_e2e',
          source,
          title: `Runner E2E vivo: ${fileName}`,
          command: `node --test ${source}`,
          detail: 'Runner específico versionado; su ejecución requiere el ambiente que el propio archivo declare.'
        })];
      }
      if (CONTRACT_TEST_PATTERN.test(fileName)) {
        return [finding({
          type: 'contract',
          source,
          title: `Prueba de contrato o esquema: ${fileName}`,
          command: `node --test ${source}`,
          detail: 'Validación local de contrato, esquema u OpenAPI.'
        })];
      }
      if (CONCURRENCY_TEST_PATTERN.test(fileName)) {
        return [finding({
          type: 'unit_concurrency',
          source,
          title: `Prueba de concurrencia: ${fileName}`,
          command: `node --test ${source}`,
          detail: 'Prueba de infraestructura de concurrencia; no equivale por sí sola a E2E HTTP multiidentidad.'
        })];
      }
      if (LOAD_PATTERN.test(fileName)) {
        return [finding({
          type: 'load',
          source,
          title: `Prueba de carga: ${fileName}`,
          command: `node --test ${source}`,
          detail: 'Prueba local de programación, guardas o métricas de carga.'
        })];
      }
      return [];
    });
}

function scanFlows({ rootPath, scope }) {
  const examplePath = path.join(rootPath, 'config.local.example.json');
  if (!fs.existsSync(examplePath)) return [];
  const source = 'Tools/e2e-agent/config.local.example.json';
  const text = readVersionedText(examplePath);
  let parsed;
  try {
    parsed = JSON.parse(text);
  } catch {
    return [];
  }

  const findings = [];
  for (const [name, definition] of Object.entries(parsed.flows || {})) {
    if (!matchesScope(scope, name, JSON.stringify(definition))) continue;
    findings.push(finding({
      type: 'declared_flow',
      source,
      title: `Flujo declarado: ${name}`,
      command: `npm.cmd --prefix Tools/e2e-agent run flow:dry -- --flow ${name} --config config.local.json`,
      detail: definition.mode === 'inferred'
        ? 'Flujo declarado que usa descubrimiento inferido desde OpenAPI.'
        : 'Flujo declarativo configurado localmente.'
    }));
  }

  if (matchesScope(scope, 'generic auto swagger openapi flow e2e agent')) {
    findings.push(finding({
      type: 'generic_flow',
      source: 'Tools/e2e-agent/src/flowPlanner.js',
      title: 'Flow genérico inferido desde OpenAPI',
      command: `npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target "${scope || '<ambito>'}" --config config.local.json`,
      detail: 'Requiere configuración local y consulta OpenAPI; el inventario no lo ejecuta.'
    }));
  }
  return findings;
}

function scanScenarios({ rootPath, scope }) {
  const scenariosRoot = path.join(rootPath, 'scenarios');
  return listFiles(scenariosRoot)
    .filter((absolutePath) => absolutePath.endsWith('.scenario.json'))
    .flatMap((absolutePath) => {
      const source = `Tools/e2e-agent/${toPortablePath(rootPath, absolutePath)}`;
      const text = readVersionedText(absolutePath);
      if (!matchesScope(scope, source, text)) return [];
      let parsed;
      try {
        parsed = JSON.parse(text);
      } catch {
        return [];
      }
      const id = parsed.id || path.basename(absolutePath, '.scenario.json');
      return [finding({
        type: 'declared_scenario',
        source,
        title: `Escenario declarado: ${id}`,
        command: `npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario ${id}`,
        detail: 'Escenario versionado sin secretos; validar localmente antes de una ejecución autorizada.'
      })];
    });
}

function scanCapabilities(scope) {
  const normalized = normalizeScope(scope);
  const findings = [];
  if (matchesScope(normalized, 'load carga concurrencia performance')) {
    findings.push(finding({
      type: 'load',
      source: 'Tools/e2e-agent/src/loadRunner.js',
      title: 'Carga de flows y probes',
      command: 'npm.cmd --prefix Tools/e2e-agent run flow:load -- --config config.local.json --flow auto --users 2 --iterations 5',
      detail: 'Usar --auth-per-user solo con perfiles locales suficientes y explícitos.'
    }));
  }
  if (matchesScope(normalized, 'concurrencia concurrency')) {
    findings.push(finding({
      type: 'unit_concurrency',
      source: 'Tools/e2e-agent/src/concurrencyRunner.js',
      title: 'Runner de concurrencia de flows',
      command: 'node --test Tools/e2e-agent/test/concurrencyRunner.test.js',
      detail: 'Mide concurrencia del flow; revisar identidad y datos antes de llamarlo E2E multiusuario.'
    }));
  }
  return findings;
}

function scanDocumentation({ workspaceRoot, scope }) {
  const docsRoot = path.join(workspaceRoot, 'Docs');
  return listFiles(docsRoot)
    .filter((absolutePath) => absolutePath.toLowerCase().endsWith('.md'))
    .flatMap((absolutePath) => {
      const source = `Docs/${toPortablePath(docsRoot, absolutePath)}`;
      const text = readVersionedText(absolutePath);
      if (!matchesScope(scope, source, text)) return [];
      return [finding({
        type: 'documentation',
        source,
        title: `Documentación relacionada: ${path.basename(absolutePath)}`,
        command: null,
        detail: 'Referencia técnica versionada; revisar antes de crear una prueba nueva.'
      })];
    });
}

function buildRecommendations(findings, scope) {
  const types = new Set(findings.map((item) => item.type));
  const recommendations = [];
  if (types.has('live_e2e')) {
    recommendations.push('Reutilizar o extender el runner E2E vivo encontrado antes de crear otro.');
  } else if (types.has('declared_scenario')) {
    recommendations.push('Validar primero el escenario declarado con scenario:dry y ejecutar solo con configuración local autorizada.');
  } else if (types.has('declared_flow') || types.has('generic_flow')) {
    recommendations.push('Planificar primero con flow:dry y usar un flujo declarado o genérico si cubre el objetivo.');
  } else {
    recommendations.push(`No hay cobertura específica para '${scope || 'todo el agente'}'; documentar el vacío y declarar un escenario seguro si el flujo genérico no expresa la semántica requerida.`);
  }
  if (types.has('load') || types.has('unit_concurrency')) {
    recommendations.push('No presentar carga o concurrencia como RBAC multiidentidad sin perfiles locales aislados por usuario virtual.');
  }
  return recommendations;
}

function sortFindings(findings) {
  return findings.sort((left, right) =>
    left.source.localeCompare(right.source) ||
    left.type.localeCompare(right.type) ||
    left.title.localeCompare(right.title)
  );
}

function buildE2eInventory({ scope = '', agentRoot = path.resolve(__dirname, '..'), workspaceRoot = path.resolve(__dirname, '..', '..', '..') } = {}) {
  const normalizedScope = normalizeScope(scope);
  const findings = sortFindings([
    ...scanTests({ rootPath: agentRoot, scope: normalizedScope }),
    ...scanFlows({ rootPath: agentRoot, scope: normalizedScope }),
    ...scanScenarios({ rootPath: agentRoot, scope: normalizedScope }),
    ...scanCapabilities(normalizedScope),
    ...scanDocumentation({ workspaceRoot, scope: normalizedScope })
  ]);
  const byType = Object.fromEntries([...new Set(findings.map((item) => item.type))]
    .sort()
    .map((type) => [type, findings.filter((item) => item.type === type).length]));

  return {
    schemaVersion: INVENTORY_SCHEMA_VERSION,
    scope: String(scope || ''),
    mode: 'local_read_only',
    summary: {
      findings: findings.length,
      byType,
      specificCoverageFound: findings.some((item) => ['live_e2e', 'declared_flow', 'declared_scenario'].includes(item.type))
    },
    findings,
    recommendations: buildRecommendations(findings, String(scope || ''))
  };
}

function renderE2eInventory(inventory) {
  const lines = [
    `E2E inventory (local_read_only): ${inventory.scope || 'all'}`,
    `Findings: ${inventory.summary.findings}`
  ];
  for (const item of inventory.findings) {
    lines.push(`- [${item.type}] ${item.source} :: ${item.title}`);
    if (item.command) lines.push(`  Command: ${item.command}`);
  }
  lines.push('Recommendations:');
  for (const item of inventory.recommendations) lines.push(`- ${item}`);
  return lines.join('\n');
}

module.exports = {
  INVENTORY_SCHEMA_VERSION,
  buildE2eInventory,
  renderE2eInventory,
  normalizeScope
};
