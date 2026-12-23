'use strict';

// Extensión del runner434: observa el endpoint público con el mismo login, resultados y oráculo reales.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const ensure = (ok, code) => { if (!ok) throw Error(code); };
const counters = ['Ready', 'Pending', 'Processing', 'Paused', 'Excluded', 'Partial', 'Failed', 'Unsupported', 'Stale'].map(s => 'documents' + s);
const hash = value => crypto.createHash('sha256').update(value).digest('hex');

async function verificarHttpPreparado({ client, origin, token, request, additional, emptyRequest, directory, save, report, caseName, snapshot }) {
  const endpoint = '/api/GestionCorrespondencia/solicitudes/contexto-documental';
  const before = snapshot(); save(caseName + '/http-tablas-antes.json', before);
  let sequence = 0;
  async function call(label, body, status = 200, authenticated = true) {
    const r = await client.request({ method: 'POST', url: origin + endpoint,
      headers: authenticated ? { Authorization: 'Bearer ' + token } : {}, data: body });
    const exchange = { case: caseName, label, input: { method: 'POST', path: endpoint, body, authenticated },
      output: { status: r.statusCode, durationMs: r.durationMs, requestId: r.headers?.['x-request-id'], body: r.data } };
    report.http.push(exchange);
    fs.writeFileSync(path.join(directory, 'http-' + (++sequence) + '-' + label + '.json'), JSON.stringify(exchange, null, 2));
    save(caseName + '/http-' + label + '.json', exchange);
    ensure(r.statusCode === status && r.data && typeof r.data.success === 'boolean', 'SCRUM435_HTTP_STATUS_OR_ENVELOPE');
    ensure(r.headers?.['cache-control'] === 'no-store' && r.data.meta?.RequestId === r.headers?.['x-request-id'], 'SCRUM435_HTTP_CORRELATION_OR_CACHE');
    ensure(Array.isArray(r.data.errors), 'SCRUM435_HTTP_ERRORS_ARRAY');
    if (status !== 200) {
      ensure(!r.data.success && r.data.errors[0]?.Code && r.data.errors[0]?.UserMessage, 'SCRUM435_HTTP_ERROR_CONTRACT');
      return r.data;
    }
    const d = r.data.data;
    ensure(r.data.success && d?.schemaVersion === 'solicitud-document-context-v2' && d.agentContext?.schemaVersion === 'agent-context-v1', 'SCRUM435_REAL_SCHEMA_VERSION');
    ensure(d.agentContext.requestId === r.data.meta.RequestId && Array.isArray(d.documents) && Array.isArray(d.agentContext.sources), 'SCRUM435_REAL_ARRAYS_AND_IDS');
    ensure(counters.reduce((n, key) => n + d.sourceCoverage[key], 0) === d.sourceCoverage.documentsFound
      && d.sourceCoverage.documentsFound === d.sourceCoverage.authorizedDocumentsEvaluated, 'SCRUM435_REAL_EXCLUSIVE_COVERAGE');
    ensure(d.documents.length === d.sourceCoverage.documentsReturned
      && d.documents.filter(x => x.fragments.length).length === d.sourceCoverage.documentsWithFragments, 'SCRUM435_REAL_OUTPUT_COVERAGE');
    const visit = value => {
      if (!value || typeof value !== 'object') return;
      for (const [key, v] of Object.entries(value)) {
        ensure(!/^(?:bytes|physicalPath|absolutePath|defaultDbAlias|scopeKey|temporaryUrl|url|path)$/i.test(key), 'SCRUM435_REAL_FORBIDDEN_FIELD');
        if (v && typeof v === 'object') visit(v);
      }
    };
    visit(d);
    for (const doc of d.documents) {
      ensure(doc.summary === null && Array.isArray(doc.fragments), 'SCRUM435_REAL_SUMMARY_OR_FRAGMENTS');
      for (const f of doc.fragments) {
        ensure(typeof f.fragmentId === 'string' && typeof f.sourceFileRef === 'string' && (f.page === null || f.page > 0), 'SCRUM435_REAL_FRAGMENT_ORIGIN');
        ensure(d.agentContext.sources.some(s => s.stableSourceId === doc.stableSourceId && s.fragmentId === f.fragmentId
          && s.contextRequestId === d.agentContext.contextRequestId), 'SCRUM435_REAL_FRAGMENT_SOURCE_REFERENCE');
      }
    }
    return d;
  }
  const expected = JSON.parse(fs.readFileSync(path.join(directory, 'driver/salida-adaptador.json'), 'utf8'));
  const actual = await call('prepared-default', request);
  const stable = d => ({ documents: d.documents, sourceCoverage: d.sourceCoverage, requestedLimits: d.requestedLimits,
    state: d.agentContext.contextStatus, truncated: d.agentContext.limits.truncated });
  ensure(JSON.stringify(stable(actual)) === JSON.stringify(stable(expected)), 'SCRUM435_HTTP_DIFFERS_FROM_REAL_SQL_ORACLE_FRAME');
  const comparison = { status: 'passed', publicHttp: true, sqlOracleFromExistingFrame: true,
    fragments: actual.documents.flatMap(d => d.fragments).map(f => ({ fragmentId: f.fragmentId, page: f.page, sourceFileRef: f.sourceFileRef,
      characters: f.text.length, textSha256: hash(f.text) })), state: actual.agentContext.contextStatus };
  save(caseName + '/http-oraculo-comparacion.json', comparison);
  if (additional) {
    const shared = await call('prepared-shared-context', additional);
    ensure(JSON.stringify(actual.documents) === JSON.stringify(shared.documents), 'SCRUM435_HTTP_SHARED_EXTRACTION_DIFFERENT');
    ensure(actual.agentContext.contextRequestId !== shared.agentContext.contextRequestId, 'SCRUM435_HTTP_CONTEXT_REQUEST_ID_REUSED');
  }
  const noFragments = await call('metadata-only', { ...request, incluirFragmentos: false, incluirResumen: false, incluirUrlsTemporales: false });
  ensure(noFragments.documents.every(d => d.fragments.length === 0 && d.summary === null)
    && noFragments.sourceCoverage.documentsWithFragments === 0, 'SCRUM435_HTTP_FLAGS_IGNORED');
  const limited = await call('limited-output', { ...request, limits: { maxDocuments: 1, maxFragmentsPerDocument: 1, maxCharacters: 32 } });
  ensure(limited.documents.length <= 1 && limited.documents.flatMap(d => d.fragments).reduce((n, f) => n + f.text.length, 0) <= 32, 'SCRUM435_HTTP_LIMITS_IGNORED');
  ensure(limited.sourceCoverage.documentsFound === actual.sourceCoverage.documentsFound, 'SCRUM435_HTTP_COVERAGE_CHANGED_BY_LIMIT');
  await call('temporary-url-rejected', { ...request, incluirUrlsTemporales: true }, 400);
  await call('invalid-budget-rejected', { ...request, limits: { maxDocuments: 0 } }, 400);
  await call('unauthenticated-rejected', request, 401, false);
  if (emptyRequest) {
    const empty = await call('empty-existing-context', emptyRequest);
    ensure(empty.agentContext.contextStatus === 'empty' && empty.sourceCoverage.inventoryComplete === true
      && empty.sourceCoverage.documentsFound === 0 && empty.documents.length === 0
      && empty.agentContext.sources.length === 0, 'SCRUM435_REAL_EMPTY_NOT_PROVEN');
  }
  const swagger = await client.request({ method: 'GET', url: origin + '/swagger/v1/swagger.json' });
  ensure(swagger.statusCode === 200 && swagger.data.paths?.[endpoint]?.post, 'SCRUM435_OPENAPI_OPERATION_MISSING');
  const operation = swagger.data.paths[endpoint].post, schemas = {}, visitRefs = value => {
    if (!value || typeof value !== 'object') return;
    if (typeof value.$ref === 'string' && value.$ref.startsWith('#/components/schemas/')) {
      const key = value.$ref.slice('#/components/schemas/'.length);
      if (!schemas[key]) { ensure(swagger.data.components.schemas[key], 'SCRUM435_OPENAPI_SCHEMA_REF_MISSING'); schemas[key] = swagger.data.components.schemas[key]; visitRefs(schemas[key]); }
    }
    for (const v of Object.values(value)) if (v && typeof v === 'object') visitRefs(v);
  };
  visitRefs(operation);
  const requestSchema = Object.values(schemas).find(s => s.properties?.incluirFragmentos);
  ensure(requestSchema?.properties.incluirFragmentos.default === true && requestSchema.properties.incluirResumen.default === true
    && requestSchema.properties.incluirUrlsTemporales.default === false, 'SCRUM435_OPENAPI_DEFAULTS_MISMATCH');
  save(caseName + '/openapi-operation.json', { openapi: swagger.data.openapi, endpoint, operation, components: { schemas } });
  const after = snapshot(); save(caseName + '/http-tablas-despues.json', after);
  ensure(JSON.stringify(before) === JSON.stringify(after), 'SCRUM435_HTTP_CHANGED_PERSISTED_ROWS');
  return { status: 'passed', documents: actual.documents.length, fragments: comparison.fragments.length, state: comparison.state,
    characters: comparison.fragments.reduce((n, f) => n + f.characters, 0), requests: sequence, tablesUnchanged: true,
    emptyExistingContextVerified: !!emptyRequest,
    publicHttpComparedWithCommonText: true, normalLogin: true, syntheticJwt: false, mocks: false };
}

module.exports = { verificarHttpPreparado };
