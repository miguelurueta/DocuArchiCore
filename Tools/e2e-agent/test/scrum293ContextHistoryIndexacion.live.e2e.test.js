const assert = require('node:assert/strict');
const test = require('node:test');
const path = require('node:path');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { runFlow } = require('../src/flowRunner');

const RUN_LIVE = process.env.RUN_SCRUM293_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const FROM_ID = Number(process.env.SCRUM293_FROM_ID || 1);
const TO_ID = Number(process.env.SCRUM293_TO_ID || 14);
const REINDEX_ID = Number(process.env.SCRUM293_REINDEX_ID || TO_ID);
const DOC_EXTRACTION_ID = Number(process.env.SCRUM293_DOC_EXTRACTION_ID || REINDEX_ID);
const RETRY_ERROR_CODE = process.env.SCRUM293_RETRY_ERROR_CODE || 'DOCUMENT_EXTRACTION_FAILED';
const REQUIRED_PERMISSION = process.env.SCRUM293_REQUIRED_PERMISSION || 'gcor.ctxhist.index.operar';
const EXPECT_PENDING_OCR = process.env.SCRUM293_EXPECT_PENDING_OCR !== '0';
const INCLUDE_OCR = process.env.SCRUM293_INCLUDE_OCR === '1';
const OCR_PROVIDER = process.env.SCRUM293_OCR_PROVIDER || 'TesseractLocal';

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG
    || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 30000)
  };
  config.contractValidation = {
    ...(config.contractValidation || {}),
    enabled: true,
    appResponseShape: true,
    requireMeta: false,
    requireErrors: false
  };
  config.flow = {
    ...(config.flow || {}),
    allowMutations: true,
    allowDestructiveMethods: false,
    stopOnFailure: true,
    requestDelayMs: Number(process.env.E2E_REQUEST_DELAY_MS || config.flow?.requestDelayMs || 0)
  };
  config.defaults = {
    ...(config.defaults || {}),
    defaultAlias: DEFAULT_ALIAS
  };
  return config;
}

function assertNoSensitivePayload(payload) {
  const text = JSON.stringify(payload).toLowerCase();
  for (const forbidden of [
    'c:\\',
    '\\\\',
    '/var/',
    'select ',
    'insert ',
    'update ',
    'delete ',
    'password',
    'connection string',
    'contenido documental completo',
    'bearer '
  ]) {
    assert.equal(text.includes(forbidden), false, `payload must not expose ${forbidden}`);
  }
}

function assertAppResponseStep(step) {
  assert.equal(step.classification, 'passed', `${step.name} debe pasar`);
  assert.ok(step.statusCode >= 200 && step.statusCode < 300, `${step.name} debe retornar 2xx`);
}

function decodeJwtPayload(token) {
  const parts = String(token || '').split('.');
  if (parts.length < 2) {
    return {};
  }

  const payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
  return JSON.parse(Buffer.from(payload, 'base64').toString('utf8'));
}

function extractPermissions(token) {
  const payload = decodeJwtPayload(token);
  const permissions = [];
  for (const [key, value] of Object.entries(payload)) {
    if (String(key).toLowerCase() !== 'perm') {
      continue;
    }

    if (Array.isArray(value)) {
      permissions.push(...value.map(String));
    } else if (value != null) {
      permissions.push(String(value));
    }
  }

  return permissions;
}

function livePlan() {
  const base = '/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion';
  const reasonPrefix = `SCRUM-293 live E2E alias=${DEFAULT_ALIAS} rango=${FROM_ID}-${TO_ID} doc=${DOC_EXTRACTION_ID}`;

  return {
    flow: 'scrum-293-context-history-indexacion-live',
    steps: [
      {
        name: 'estado-inicial',
        method: 'GET',
        path: `${base}/estado`,
        requiresAuth: true,
        save: {
          fallidosIniciales: ['data.fallidos', 'data.Fallidos'],
          checkpointInicial: ['data.ultimoCheckpoint.current', 'data.UltimoCheckpoint.Current']
        }
      },
      {
        name: 'backfill-rango-real-dry-run',
        method: 'POST',
        path: `${base}/backfill`,
        mutating: true,
        requiresAuth: true,
        body: {
          desdeIdRespuestaRadicado: FROM_ID - 1,
          hastaIdRespuestaRadicado: TO_ID,
          batchSize: Math.max(1, TO_ID - FROM_ID + 1),
          tramiteDocumento: null,
          force: false,
          dryRun: true,
          reason: `${reasonPrefix} backfill dryRun`
        },
        save: {
          backfillOperationId: ['data.operationId', 'data.OperationId'],
          backfillCheckpoint: ['data.checkpoint.current', 'data.Checkpoint.Current']
        }
      },
      {
        name: 'reindexacion-puntual-real',
        method: 'POST',
        path: `${base}/reindexar`,
        mutating: true,
        requiresAuth: true,
        body: {
          idRespuestaRadicado: REINDEX_ID,
          force: false,
          includeDocuments: true,
          includeAttachments: true,
          reason: `${reasonPrefix} reindex id=${REINDEX_ID}`
        },
        save: {
          reindexOperationId: ['data.operationId', 'data.OperationId']
        }
      },
      {
        name: 'reconciliacion-rango-real-dry-run',
        method: 'POST',
        path: `${base}/reconciliar`,
        mutating: true,
        requiresAuth: true,
        body: {
          desdeIdRespuestaRadicado: FROM_ID,
          hastaIdRespuestaRadicado: TO_ID,
          maxRegistros: Math.max(1, TO_ID - FROM_ID + 1),
          dryRun: true,
          force: false,
          reason: `${reasonPrefix} reconciliacion dryRun`
        },
        save: {
          reconcileDryRunOperationId: ['data.operationId', 'data.OperationId']
        }
      },
      {
        name: 'reconciliacion-rango-real-efectiva',
        method: 'POST',
        path: `${base}/reconciliar`,
        mutating: true,
        requiresAuth: true,
        body: {
          desdeIdRespuestaRadicado: FROM_ID,
          hastaIdRespuestaRadicado: TO_ID,
          maxRegistros: Math.max(1, TO_ID - FROM_ID + 1),
          dryRun: false,
          force: false,
          reason: `${reasonPrefix} reconciliacion efectiva`
        },
        save: {
          reconcileOperationId: ['data.operationId', 'data.OperationId']
        }
      },
      {
        name: 'estado-despues-operaciones',
        method: 'GET',
        path: `${base}/estado?desdeIdRespuestaRadicado=${FROM_ID}&hastaIdRespuestaRadicado=${TO_ID}&maxDocumentos=20`,
        requiresAuth: true,
        save: {
          fallidosFinales: ['data.fallidos', 'data.Fallidos'],
          checkpointFinal: ['data.ultimoCheckpoint.current', 'data.UltimoCheckpoint.Current'],
          documentosPendientesAntesExtraccion: ['data.documentosPendientes', 'data.DocumentosPendientes'],
          documentosFallidosAntesExtraccion: ['data.documentosFallidos', 'data.DocumentosFallidos']
        }
      },
      {
        name: 'extraccion-documental-respuesta-real',
        method: 'POST',
        path: `${base}/extraer-documentos`,
        mutating: true,
        requiresAuth: true,
        body: {
          idRespuestaRadicado: DOC_EXTRACTION_ID,
          estados: ['pending', 'failed', 'ready', 'unsupported', 'pending_ocr', 'skipped_duplicate'],
          maxDocumentos: 20,
          batchSize: 20,
          maxFileBytes: 10485760,
          maxExtractedChars: 120000,
          fragmentMaxChars: 2000,
          maxFragments: 80,
          includeOcr: INCLUDE_OCR,
          ocrProvider: INCLUDE_OCR ? OCR_PROVIDER : null,
          dryRun: false,
          force: true,
          reason: `${reasonPrefix} extraccion documental id=${DOC_EXTRACTION_ID} includeOcr=${INCLUDE_OCR}`
        },
        save: {
          documentExtractionOperationId: ['data.operationId', 'data.OperationId'],
          documentExtractionProcessed: ['data.processed', 'data.Processed'],
          documentExtractionReady: ['data.ready', 'data.Ready'],
          documentExtractionPendingOcr: ['data.pendingOcr', 'data.PendingOcr'],
          documentExtractionUnsupported: ['data.unsupported', 'data.Unsupported'],
          documentExtractionFailed: ['data.failed', 'data.Failed'],
          documentExtractionSkipped: ['data.skipped', 'data.Skipped'],
          documentExtractionFragments: ['data.fragmentCount', 'data.FragmentCount'],
          documentExtractionOcrProcessed: ['data.ocrProcessed', 'data.OcrProcessed'],
          documentExtractionOcrReady: ['data.ocrReady', 'data.OcrReady'],
          documentExtractionOcrPending: ['data.ocrPending', 'data.OcrPending'],
          documentExtractionOcrFailed: ['data.ocrFailed', 'data.OcrFailed']
        }
      },
      {
        name: 'estado-documental-despues-extraccion',
        method: 'GET',
        path: `${base}/estado?idRespuestaRadicado=${DOC_EXTRACTION_ID}&maxDocumentos=20`,
        requiresAuth: true,
        save: {
          documentosPendientesDespuesExtraccion: ['data.documentosPendientes', 'data.DocumentosPendientes'],
          documentosListosDespuesExtraccion: ['data.documentosListos', 'data.DocumentosListos'],
          documentosPendientesOcrDespuesExtraccion: ['data.documentosPendientesOcr', 'data.DocumentosPendientesOcr'],
          fragmentosDespuesExtraccion: ['data.fragmentos', 'data.Fragmentos'],
          fragmentosPersistidosDespuesExtraccion: ['data.fragmentosPersistidos', 'data.FragmentosPersistidos']
        }
      },
      {
        name: 'reintento-fallidos-indexacion-real-limitado',
        method: 'POST',
        path: `${base}/reintentar-fallidos`,
        mutating: true,
        requiresAuth: true,
        body: {
          maxRegistros: 1,
          errorCode: RETRY_ERROR_CODE,
          force: false,
          reason: `${reasonPrefix} reintento fallido recuperable`
        },
        save: {
          retryOperationId: ['data.operationId', 'data.OperationId']
        }
      },
      {
        name: 'reintento-fallidos-extraccion-documental-real-limitado',
        method: 'POST',
        path: `${base}/reintentar-fallidos`,
        mutating: true,
        requiresAuth: true,
        body: {
          scope: 'document_extraction',
          desdeIdRespuestaRadicado: DOC_EXTRACTION_ID,
          hastaIdRespuestaRadicado: DOC_EXTRACTION_ID,
          maxRegistros: 1,
          force: false,
          reason: `${reasonPrefix} reintento extraccion documental`
        },
        save: {
          retryDocumentExtractionOperationId: ['data.operationId', 'data.OperationId']
        }
      }
    ],
    missingInputs: []
  };
}

test('SCRUM-293 E2E live contra DocuArchi.Api y alias DA', { skip: RUN_LIVE ? false : 'set RUN_SCRUM293_LIVE_E2E=1 para ejecutar mutaciones reales' }, async () => {
  assert.ok(DEFAULT_ALIAS, 'E2E_DEFAULT_ALIAS requerido');
  assert.ok(FROM_ID > 0, 'SCRUM293_FROM_ID debe ser mayor que cero');
  assert.ok(TO_ID >= FROM_ID, 'SCRUM293_TO_ID debe ser mayor o igual a SCRUM293_FROM_ID');
  assert.ok(REINDEX_ID >= FROM_ID && REINDEX_ID <= TO_ID, 'SCRUM293_REINDEX_ID debe estar dentro del rango');
  assert.ok(DOC_EXTRACTION_ID > 0, 'SCRUM293_DOC_EXTRACTION_ID debe ser mayor que cero');

  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login debe retornar token');
  const token = loginResult.token;
  const permissions = extractPermissions(token);
  assert.ok(
    permissions.includes(REQUIRED_PERMISSION),
    `JWT real emitido por login debe contener perm=${REQUIRED_PERMISSION}. Permisos actuales: ${permissions.length}. ` +
      'No use emulacion: active el permiso en base de datos y haga login nuevo.'
  );

  const result = await runFlow({
    plan: livePlan(),
    openApi: {},
    config,
    httpClient,
    token,
    options: {
      allowMutations: true,
      env: config.environment
    }
  });

  assert.equal(
    result.status,
    'passed',
    JSON.stringify({
      status: result.status,
      failures: result.failures,
      warnings: result.warnings,
      executedSteps: result.executedSteps
    }, null, 2)
  );
  assert.equal(result.executedSteps.length, 10);
  for (const step of result.executedSteps) {
    assertAppResponseStep(step);
    assertNoSensitivePayload(step);
  }

  assert.ok(result.context.backfillOperationId, 'backfill debe retornar operationId');
  assert.ok(result.context.reindexOperationId, 'reindexacion debe retornar operationId');
  assert.ok(result.context.reconcileDryRunOperationId, 'reconciliacion dryRun debe retornar operationId');
  assert.ok(result.context.reconcileOperationId, 'reconciliacion efectiva debe retornar operationId');
  assert.ok(result.context.retryOperationId, 'reintento debe retornar operationId');
  assert.ok(result.context.documentExtractionOperationId, 'extraccion documental debe retornar operationId');
  assert.ok(result.context.retryDocumentExtractionOperationId, 'reintento documental debe retornar operationId');
  assert.ok(
    Number(result.context.documentExtractionProcessed || 0) > 0,
    'extraer-documentos debe procesar documentos reales en la corrida live'
  );
  assert.ok(
    Number(result.context.documentExtractionReady || 0) > 0,
    'la corrida live debe dejar al menos un documento real en ready'
  );
  if (EXPECT_PENDING_OCR) {
    assert.ok(
      Number(result.context.documentExtractionPendingOcr || 0) > 0,
      'la corrida live debe marcar texto ilegible o digitalizado como pending_ocr'
    );
  }
  if (INCLUDE_OCR) {
    assert.ok(
      Number(result.context.documentExtractionOcrProcessed || 0) > 0,
      'la corrida live con SCRUM293_INCLUDE_OCR=1 debe intentar OCR real sobre documentos elegibles'
    );
    if (!EXPECT_PENDING_OCR) {
      assert.ok(
        Number(result.context.documentExtractionOcrReady || 0) > 0,
        'la corrida live con OCR real debe dejar al menos un documento OCR en ready'
      );
    }
  }
  assert.equal(
    Number(result.context.documentExtractionFailed || 0),
    0,
    'la corrida live no debe dejar documentos reales en failed'
  );
  assert.ok(
    Number(result.context.documentExtractionFragments || 0) > 0,
    'documentos ready deben generar fragmentos reales'
  );
  assert.ok(
    Number(result.context.documentosListosDespuesExtraccion || 0) > 0,
    'estado posterior debe reportar documentos ready'
  );
  if (EXPECT_PENDING_OCR) {
    assert.ok(
      Number(result.context.documentosPendientesOcrDespuesExtraccion || 0) > 0,
      'estado posterior debe reportar documentos pendientes de OCR'
    );
  }
  assert.ok(
    Number(result.context.fragmentosDespuesExtraccion || 0) > 0,
    'estado posterior debe reportar fragmentos persistidos'
  );
  assert.ok(
    Number(result.context.fragmentosPersistidosDespuesExtraccion || 0) > 0,
    'estado posterior debe confirmar filas reales en ra_context_history_document_fragment'
  );
  assert.equal(
    Number(result.context.documentosPendientesDespuesExtraccion || 0),
    0,
    'extraer-documentos no debe dejar documentos seleccionados en pending'
  );
});
