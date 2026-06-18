const assert = require('node:assert/strict');
const test = require('node:test');
const http = require('node:http');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { runFlow } = require('../src/flowRunner');
const { createHttpClient } = require('../src/httpClient');

const pngBytes = Buffer.from([
  0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a,
  0x00, 0x00, 0x00, 0x0d, 0x49, 0x48, 0x44, 0x52
]);

function e2eConfig(baseUrl) {
  return {
    baseUrl,
    environment: 'local',
    defaults: {},
    probe: { timeoutMs: 5000 },
    flow: {
      allowMutations: false,
      allowDestructiveMethods: false,
      stopOnFailure: true,
      requestDelayMs: 0
    },
    fixtures: { files: {} }
  };
}

function safeDeleteSignature(filePath, tempRoot) {
  const root = path.resolve(tempRoot);
  const signaturesRoot = path.resolve(root, 'signatures');
  const candidate = path.resolve(filePath);
  const normalizedSignaturesRoot = `${signaturesRoot}${path.sep}`;

  if (!candidate.startsWith(normalizedSignaturesRoot)) return false;
  if (!path.basename(candidate).startsWith('firma_workflow_')) return false;
  if (path.extname(candidate).toLowerCase() !== '.png') return false;
  if (!fs.existsSync(candidate)) return false;

  fs.unlinkSync(candidate);
  return true;
}

function cleanupExpiredSignatures(tempRoot, ttlMs, now) {
  const signaturesRoot = path.join(tempRoot, 'signatures');
  if (!fs.existsSync(signaturesRoot)) return 0;

  let removed = 0;
  for (const fileName of fs.readdirSync(signaturesRoot)) {
    const filePath = path.join(signaturesRoot, fileName);
    const stat = fs.statSync(filePath);
    if (!stat.isFile()) continue;
    if (!fileName.startsWith('firma_workflow_') || path.extname(fileName).toLowerCase() !== '.png') continue;
    if (now - stat.mtimeMs <= ttlMs) continue;
    fs.unlinkSync(filePath);
    removed += 1;
  }

  return removed;
}

function createFirmaTemporalServer(tempRoot) {
  const state = {
    token: null,
    filePath: null,
    downloadCount: 0
  };

  const server = http.createServer((req, res) => {
    if (req.method === 'GET' && req.url === '/api/workflow/usuarios/firma-temporal') {
      const signaturesRoot = path.join(tempRoot, 'signatures');
      fs.mkdirSync(signaturesRoot, { recursive: true });
      state.token = 'scrum286token';
      state.filePath = path.join(signaturesRoot, 'firma_workflow_77_20260618120000_scrum286.png');
      fs.writeFileSync(state.filePath, pngBytes);

      res.writeHead(200, { 'Content-Type': 'application/json' });
      res.end(JSON.stringify({
        success: true,
        message: 'YES',
        data: {
          idUsuarioWorkflow: 77,
          fileName: path.basename(state.filePath),
          contentType: 'image/png',
          relativePath: `signatures/${path.basename(state.filePath)}`,
          urlTemporal: `/api/workflow/usuarios/firma-temporal/download/${state.token}`,
          expiresAt: '2026-06-18T12:15:00Z'
        },
        errors: []
      }));
      return;
    }

    if (req.method === 'GET' && req.url === `/api/workflow/usuarios/firma-temporal/download/${state.token}`) {
      if (!state.filePath || !fs.existsSync(state.filePath)) {
        res.writeHead(404);
        res.end();
        return;
      }

      state.downloadCount += 1;
      res.writeHead(200, {
        'Content-Type': 'image/png',
        'Content-Disposition': `attachment; filename="${path.basename(state.filePath)}"`
      });
      res.end(fs.readFileSync(state.filePath));
      return;
    }

    res.writeHead(404);
    res.end();
  });

  return { server, state };
}

function listen(server) {
  return new Promise((resolve) => {
    server.listen(0, '127.0.0.1', () => {
      const address = server.address();
      resolve(`http://127.0.0.1:${address.port}`);
    });
  });
}

function close(server) {
  return new Promise((resolve, reject) => {
    server.close((error) => (error ? reject(error) : resolve()));
  });
}

test('SCRUM-286 firma temporal workflow stays reusable until eviction and cleanup removes expired files', async () => {
  const tempRoot = fs.mkdtempSync(path.join(os.tmpdir(), 'scrum-286-firma-temporal-'));
  const { server, state } = createFirmaTemporalServer(tempRoot);
  const baseUrl = await listen(server);

  try {
    const result = await runFlow({
      plan: {
        flow: 'scrum-286-firma-temporal-workflow',
        steps: [
          {
            name: 'metadata',
            method: 'GET',
            path: '/api/workflow/usuarios/firma-temporal',
            requiresAuth: true,
            save: {
              urlTemporal: 'data.urlTemporal',
              relativePath: 'data.relativePath'
            }
          },
          {
            name: 'download-first',
            method: 'GET',
            path: '{{urlTemporal}}',
            requiresAuth: true
          },
          {
            name: 'download-second',
            method: 'GET',
            path: '{{urlTemporal}}',
            requiresAuth: true
          }
        ],
        missingInputs: []
      },
      openApi: {},
      config: e2eConfig(baseUrl),
      token: 'jwt-with-defaulaliaswf-and-idusuarioworkflow',
      options: {},
      httpClient: createHttpClient(e2eConfig(baseUrl))
    });

    assert.equal(result.status, 'passed');
    assert.equal(result.executedSteps.length, 3);
    assert.equal(result.executedSteps[0].saved.urlTemporal, '/api/workflow/usuarios/firma-temporal/download/scrum286token');
    assert.equal(result.executedSteps[1].statusCode, 200);
    assert.equal(result.executedSteps[2].statusCode, 200);
    assert.equal(state.downloadCount, 2);
    assert.ok(fs.existsSync(state.filePath), 'download must not delete the temporal signature file');

    assert.equal(safeDeleteSignature(state.filePath, tempRoot), true);
    assert.equal(fs.existsSync(state.filePath), false, 'cache eviction must remove the physical signature file');

    const signaturesRoot = path.join(tempRoot, 'signatures');
    const oldSignature = path.join(signaturesRoot, 'firma_workflow_77_old.png');
    const freshSignature = path.join(signaturesRoot, 'firma_workflow_77_fresh.png');
    const unrelated = path.join(signaturesRoot, 'no_es_firma.png');
    fs.writeFileSync(oldSignature, pngBytes);
    fs.writeFileSync(freshSignature, pngBytes);
    fs.writeFileSync(unrelated, pngBytes);
    const twoHoursAgo = Date.now() - (2 * 60 * 60 * 1000);
    fs.utimesSync(oldSignature, twoHoursAgo / 1000, twoHoursAgo / 1000);
    fs.utimesSync(unrelated, twoHoursAgo / 1000, twoHoursAgo / 1000);

    const removed = cleanupExpiredSignatures(tempRoot, 60 * 60 * 1000, Date.now());

    assert.equal(removed, 1);
    assert.equal(fs.existsSync(oldSignature), false);
    assert.equal(fs.existsSync(freshSignature), true);
    assert.equal(fs.existsSync(unrelated), true);
  } finally {
    await close(server);
    fs.rmSync(tempRoot, { recursive: true, force: true });
  }
});
