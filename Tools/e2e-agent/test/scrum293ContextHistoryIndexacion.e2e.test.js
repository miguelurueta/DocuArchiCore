const assert = require('node:assert/strict');
const test = require('node:test');
const http = require('node:http');
const { runFlow } = require('../src/flowRunner');
const { createHttpClient } = require('../src/httpClient');

function jsonResponse(res, statusCode, body) {
  res.writeHead(statusCode, { 'Content-Type': 'application/json' });
  res.end(JSON.stringify(body));
}

function appResponse({ success = true, data = {}, status = 'success', requestId = 'scrum-293-e2e', errors = [] }) {
  return {
    success,
    message: success ? 'OK' : 'Error controlado',
    data,
    meta: { Status: status, RequestId: requestId },
    errors
  };
}

function readJson(req) {
  return new Promise((resolve, reject) => {
    let raw = '';
    req.on('data', (chunk) => {
      raw += chunk;
    });
    req.on('end', () => {
      if (!raw) {
        resolve({});
        return;
      }

      try {
        resolve(JSON.parse(raw));
      } catch (error) {
        reject(error);
      }
    });
    req.on('error', reject);
  });
}

function hasTechnicalPermission(req) {
  const authorization = req.headers.authorization || '';
  return authorization.includes('ctx-hist-index-admin');
}

function assertNoSensitivePayload(payload) {
  const text = JSON.stringify(payload).toLowerCase();
  for (const forbidden of ['c:\\', '\\\\', '/var/', 'select ', 'insert ', 'update ', 'delete ', 'password', 'token', 'connection string', 'contenido documental completo']) {
    assert.equal(text.includes(forbidden), false, `payload must not expose ${forbidden}`);
  }
}

function createScrum293Server() {
  const calls = [];

  const server = http.createServer(async (req, res) => {
    try {
      const path = req.url;
      const method = req.method;
      const requestId = req.headers['x-request-id'] || 'scrum-293-e2e';

      if (!hasTechnicalPermission(req)) {
        jsonResponse(res, 403, appResponse({
          success: false,
          status: 'forbidden',
          requestId,
          errors: [{
            Type: 'Authorization',
            Code: 'CTX_HIST_INDEX_FORBIDDEN',
            Field: 'permission',
            Message: 'Permiso tecnico requerido',
            UserMessage: 'No tiene permisos para operar la indexacion del contexto historico.'
          }]
        }));
        return;
      }

      const base = '/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion';

      if (method === 'POST' && path === `${base}/backfill`) {
        const body = await readJson(req);
        calls.push({ method, path, body });
        assert.equal(body.batchSize, 2);
        assert.equal(body.force, false);
        assert.equal(body.dryRun, false);
        assert.equal(typeof body.reason, 'string');
        jsonResponse(res, 200, appResponse({
          requestId,
          data: {
            requestId,
            operationId: 'ctx-hist-index-backfill-e2e',
            status: 'completed',
            mode: 'backfill',
            dryRun: false,
            force: false,
            processed: 2,
            skipped: 0,
            failed: 0,
            stale: 0,
            checkpoint: { previous: '100', current: '102' },
            warnings: [],
            errors: []
          }
        }));
        return;
      }

      if (method === 'POST' && path === `${base}/reindexar`) {
        const body = await readJson(req);
        calls.push({ method, path, body });
        assert.equal(body.idRespuestaRadicado, 102);
        assert.equal(body.force, true);
        assert.equal(typeof body.reason, 'string');
        jsonResponse(res, 200, appResponse({
          requestId,
          data: {
            requestId,
            operationId: 'ctx-hist-index-reindex-e2e',
            status: 'completed',
            mode: 'reindex',
            dryRun: false,
            force: true,
            processed: 1,
            skipped: 0,
            failed: 0,
            stale: 0,
            checkpoint: { previous: '101', current: '102' },
            warnings: [],
            errors: []
          }
        }));
        return;
      }

      if (method === 'POST' && path === `${base}/reconciliar`) {
        const body = await readJson(req);
        calls.push({ method, path, body });
        assert.equal(body.maxRegistros, 5);
        assert.equal(typeof body.reason, 'string');
        const dryRun = body.dryRun === true;
        jsonResponse(res, 200, appResponse({
          requestId,
          data: {
            requestId,
            operationId: dryRun ? 'ctx-hist-index-reconcile-dry-e2e' : 'ctx-hist-index-reconcile-e2e',
            status: 'completed',
            mode: 'reconciliation',
            dryRun,
            force: false,
            processed: dryRun ? 0 : 1,
            skipped: dryRun ? 1 : 0,
            failed: 0,
            stale: dryRun ? 0 : 1,
            checkpoint: { previous: '2026-01-01T00:00:00.000Z', current: '2026-01-02T00:00:00.000Z' },
            warnings: dryRun ? ['dryRun no modifica read model'] : [],
            errors: []
          }
        }));
        return;
      }

      if (method === 'GET' && path === `${base}/estado`) {
        calls.push({ method, path, body: null });
        jsonResponse(res, 200, appResponse({
          requestId,
          data: {
            requestId,
            ultimoCheckpoint: { previous: '100', current: '102' },
            modoActual: 'by_id',
            capacidad: 'insert_only',
            operacionesRecientes: 4,
            pendientes: 0,
            fallidos: 1,
            stale: 1,
            lagIndexacion: '2026-06-24T00:00:00.000Z',
            duracionPromedioMsPorLote: 25,
            recentOperations: [],
            recentSanitizedErrors: ['DOCUMENT_EXTRACTION_FAILED']
          }
        }));
        return;
      }

      if (method === 'POST' && path === `${base}/reintentar-fallidos`) {
        const body = await readJson(req);
        calls.push({ method, path, body });
        assert.equal(body.maxRegistros, 1);
        assert.equal(body.errorCode, 'DOCUMENT_EXTRACTION_FAILED');
        jsonResponse(res, 200, appResponse({
          requestId,
          data: {
            requestId,
            operationId: 'ctx-hist-index-retry-e2e',
            status: 'completed',
            mode: 'retry_failed',
            dryRun: false,
            force: false,
            processed: 1,
            skipped: 0,
            failed: 0,
            stale: 0,
            checkpoint: { previous: null, current: null },
            warnings: [],
            errors: []
          }
        }));
        return;
      }

      jsonResponse(res, 404, appResponse({ success: false, status: 'not_found', requestId }));
    } catch (error) {
      jsonResponse(res, 500, appResponse({
        success: false,
        status: 'failed',
        errors: [{ Type: 'Test', Code: 'SCRUM_293_E2E_ASSERTION', Message: error.message }]
      }));
    }
  });

  return { server, calls };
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

function e2eConfig(baseUrl) {
  return {
    baseUrl,
    environment: 'local',
    defaults: {},
    probe: { timeoutMs: 5000 },
    contractValidation: {
      enabled: true,
      appResponseShape: true,
      requireMeta: false,
      requireErrors: false
    },
    flow: {
      allowMutations: true,
      allowDestructiveMethods: false,
      stopOnFailure: true,
      requestDelayMs: 0
    },
    fixtures: { files: {} }
  };
}

function scrum293Plan() {
  const base = '/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion';
  return {
    flow: 'scrum-293-context-history-indexacion',
    steps: [
      {
        name: 'backfill-administrativo',
        method: 'POST',
        path: `${base}/backfill`,
        mutating: true,
        requiresAuth: true,
        body: {
          desdeIdRespuestaRadicado: 100,
          hastaIdRespuestaRadicado: 102,
          batchSize: 2,
          tramiteDocumento: 'ACCION_TUTELA_SALUD',
          force: false,
          dryRun: false,
          reason: 'SCRUM-293 E2E backfill controlado'
        },
        save: { backfillOperationId: 'data.operationId', checkpoint: 'data.checkpoint.current' }
      },
      {
        name: 'reindexacion-puntual',
        method: 'POST',
        path: `${base}/reindexar`,
        mutating: true,
        requiresAuth: true,
        body: {
          idRespuestaRadicado: 102,
          force: true,
          includeDocuments: true,
          includeAttachments: true,
          reason: 'SCRUM-293 E2E reindex por cambio de extractor'
        },
        save: { reindexOperationId: 'data.operationId' }
      },
      {
        name: 'reconciliacion-dry-run',
        method: 'POST',
        path: `${base}/reconciliar`,
        mutating: true,
        requiresAuth: true,
        body: {
          desde: '2026-01-01T00:00:00.000Z',
          hasta: '2026-01-02T00:00:00.000Z',
          maxRegistros: 5,
          dryRun: true,
          force: false,
          reason: 'SCRUM-293 E2E reconciliacion dryRun'
        }
      },
      {
        name: 'reconciliacion-efectiva',
        method: 'POST',
        path: `${base}/reconciliar`,
        mutating: true,
        requiresAuth: true,
        body: {
          desde: '2026-01-01T00:00:00.000Z',
          hasta: '2026-01-02T00:00:00.000Z',
          maxRegistros: 5,
          dryRun: false,
          force: false,
          reason: 'SCRUM-293 E2E reconciliacion efectiva'
        }
      },
      {
        name: 'estado-operativo',
        method: 'GET',
        path: `${base}/estado`,
        requiresAuth: true,
        save: { fallidos: 'data.fallidos' }
      },
      {
        name: 'reintento-fallidos',
        method: 'POST',
        path: `${base}/reintentar-fallidos`,
        mutating: true,
        requiresAuth: true,
        body: {
          maxRegistros: 1,
          errorCode: 'DOCUMENT_EXTRACTION_FAILED',
          force: false,
          reason: 'SCRUM-293 E2E reintento recuperable'
        }
      }
    ],
    missingInputs: []
  };
}

test('SCRUM-293 ejecuta E2E real de API operativa de indexacion y seguridad', async () => {
  const { server, calls } = createScrum293Server();
  const baseUrl = await listen(server);
  const config = e2eConfig(baseUrl);
  const httpClient = createHttpClient(config);

  try {
    const result = await runFlow({
      plan: scrum293Plan(),
      openApi: {},
      config,
      httpClient,
      token: 'jwt-with-defaulalias-usuarioid-ctx-hist-index-admin',
      options: { allowMutations: true }
    });

    assert.equal(result.status, 'passed');
    assert.equal(result.executedSteps.length, 6);
    assert.deepEqual(result.executedSteps.map((step) => step.classification), [
      'passed',
      'passed',
      'passed',
      'passed',
      'passed',
      'passed'
    ]);
    assert.equal(result.context.backfillOperationId, 'ctx-hist-index-backfill-e2e');
    assert.equal(result.context.checkpoint, '102');
    assert.equal(result.context.fallidos, 1);
    assert.equal(calls.length, 6);

    for (const step of result.executedSteps) {
      assertNoSensitivePayload(step);
    }

    const forbidden = await httpClient.request({
      method: 'POST',
      url: `${baseUrl}/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill`,
      headers: {
        Authorization: 'Bearer jwt-without-technical-permission',
        'Content-Type': 'application/json',
        'X-Request-Id': 'scrum-293-forbidden'
      },
      data: {
        batchSize: 1,
        force: false,
        dryRun: true,
        reason: 'Debe fallar por permiso'
      }
    });

    assert.equal(forbidden.statusCode, 403);
    assert.equal(forbidden.data.success, false);
    assert.equal(forbidden.data.errors[0].Code, 'CTX_HIST_INDEX_FORBIDDEN');
    assertNoSensitivePayload(forbidden.data);
  } finally {
    await close(server);
  }
});
