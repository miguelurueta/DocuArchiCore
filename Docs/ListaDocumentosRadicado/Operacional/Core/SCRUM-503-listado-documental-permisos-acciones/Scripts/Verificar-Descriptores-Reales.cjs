'use strict';
// Run from the coordinator root, after the approved read-only manifest and native checkpoint.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const root = process.cwd(), agent = path.join(root, 'Tools/e2e-agent');
const { configForAuthProfile, resolveEnvPlaceholders } = require(path.join(agent, 'src/config'));
const { createHttpClient } = require(path.join(agent, 'src/httpClient'));
const { login } = require(path.join(agent, 'src/auth'));
const hash = value => crypto.createHash('sha256').update(value).digest('hex');
const read = file => JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, ''));
const check = (ok, code) => { if (!ok) throw Error(code); };
const docs = path.dirname(__dirname), manifest = read(path.join(docs, 'E2E/manifest-listado-solo-lectura.json'));
const routes = ['/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query', '/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query'];
const report = { issue: 'SCRUM-503', startedAtUtc: new Date().toISOString(), documentMutations: false, frontendExecuted: false, steps: [] };
async function main() {
  check(process.argv.includes('--supervised') && manifest.supervision.confirmed, 'SUPERVISION_REQUIRED');
  require(path.join(root, 'Tools/jira-open/local-delivery.cjs')).apiCheck(root, 'SCRUM-503');
  const raw = read(path.join(root, manifest.configPath)), cache = new Map();
  const legacy = manifest.fixtures.find(f => f.request.ResolutionSource === 'RADICACION');
  check(legacy, 'LEGACY_RA_FIXTURE_REQUIRED');
  for (const fixture of [...manifest.fixtures, { ...legacy, id: 'RA-LEGACY', request: { ...legacy.request, SourceModule: 'PRODUCCION' } }]) {
    const profile = fixture.authProfile ?? manifest.authProfile;
    if (!cache.has(profile)) {
      const selected = configForAuthProfile(raw, profile === 'default' ? undefined : profile);
      const config = { baseUrl: raw.baseUrl, auth: resolveEnvPlaceholders(selected.auth), probe: { timeoutMs: 60000, disableKeepAlive: true } };
      const client = createHttpClient(config), auth = await login(config, client);
      cache.set(profile, { client, token: auth.token });
    }
    const { client, token } = cache.get(profile);
    for (const route of routes) {
      const response = await client.request({ method: 'POST', url: new URL(route, raw.baseUrl).href,
        headers: { 'Content-Type': 'application/json', Authorization: 'Bearer ' + token },
        data: { ...fixture.request, IncludeConfig: true, DocumentActionsVersion: 2, ViewMode: 'flatDocuments', Page: 1, PageSize: 5000, SortField: 'ID', SortDir: 'ASC' } });
      check(response.statusCode === 200 && response.data?.success, 'DESCRIPTOR_HTTP_FAILED');
      const data = response.data.data, consulta = route === routes[1];
      const source = consulta ? 'CONSULTA' : fixture.request.ResolutionSource;
      check(JSON.stringify(data.Rows.map(r => Number(r.Values.ID)).sort((a,b) => a-b)) === JSON.stringify([...fixture.expected.Ids].sort((a,b) => a-b)), 'DESCRIPTOR_IDS_FAILED');
      for (const row of data.Rows) {
        const c = row.Meta.DocumentContext;
        check(c?.ResolutionSource === fixture.request.ResolutionSource && c.SourceModule === source && c.NombreGabinete.toUpperCase() === fixture.expected.NombreGabinete.toUpperCase(), 'DESCRIPTOR_CONTEXT_FAILED');
        check(row.Values.ID_ALMACEN === row.Values.ID && row.Meta.IdAlmacen === row.Values.ID && row.Values.SOURCE_MODULE === source, 'DELETE_REFERENCE_FAILED');
        for (const key of ['IdRegistroProduccionDocumental', 'IdRegistroMigracion', 'IdExpediente', 'Radicado', 'Tipo', 'IdRutaWorkflow', 'IdTareaWorkflow'])
          if (fixture.request[key] !== undefined) check(c[key] === fixture.request[key], 'DESCRIPTOR_ORIGIN_REFERENCE_FAILED');
        if (['PRODUCCION', 'DOCUARCHI', 'MIGRACION'].includes(c.ResolutionSource)) check(c.IdDocumento === row.Values.ID && !Object.hasOwn(c, 'Radicado'), 'DESCRIPTOR_DOCUMENT_REFERENCE_FAILED');
        check(!row.Meta.DocumentActions, 'UNEXPECTED_CAPABILITY_MATRIX');
      }
      for (const action of data.MenuActions) {
        const expected = action.ActionId === 'eliminar_item' ? { IdAlmacen: 'ID_ALMACEN', NombreGabinete: 'NOMBRE_GABINETE', SourceModule: 'SOURCE_MODULE' } : { IdDocumento: 'ID', NombreGabinete: 'NOMBRE_GABINETE' };
        check(JSON.stringify(action.Request?.PayloadFields) === JSON.stringify(expected), 'ACTION_PAYLOAD_MAPPING_FAILED');
      }
      report.steps.push({ fixture: fixture.id, route, status: 'PASS', httpStatus: response.statusCode,
        ids: fixture.expected.Ids, source, contexts: data.Rows.map(r => r.Meta.DocumentContext), canDelete: data.Rows.map(r => r.Meta.CanDelete),
        descriptors: data.MenuActions.map(a => ({ ActionId: a.ActionId, Request: a.Request })), responseSha256: hash(JSON.stringify(response.data)), requestId: response.data.meta.RequestId });
      // Public sample deliberately excludes document labels/content and user claims.
      if (!consulta && fixture.id === 'PR-01') {
        const publicResponse = structuredClone(response.data);
        publicResponse.data.Rows.forEach(r => { for (const values of [r.Values, r.Cells]) for (const key of Object.keys(values)) if (!['ID','NOMBRE_GABINETE','ID_ALMACEN','SOURCE_MODULE'].includes(key)) delete values[key]; });
        delete publicResponse.data.UserClaims;
        fs.writeFileSync(path.join(docs, 'Contratos/HTTP-Observado/029-operacional-produccion-real-proyeccion.json'), JSON.stringify({ projection: 'Document content values and existing UserClaims omitted; retained values, menu, context and HTTP envelope observed unchanged.', originalResponseSha256: hash(JSON.stringify(response.data)), response: publicResponse }, null, 2) + '\n');
      }
    }
  }
  check(report.steps.some(s => s.canDelete.includes(false) && s.descriptors.length === 5), 'CANDELETE_FALSE_MENU_NOT_OBSERVED');
  report.status = 'PASS';
}
main().catch(e => { report.status = 'FAIL'; report.errorCode = /^[A-Z0-9_]+$/.test(e.message) ? e.message : 'DESCRIPTOR_OPERATION_FAILED'; process.exitCode = 1; }).finally(() => {
  report.completedAtUtc = new Date().toISOString();
  const file = path.join(root, '.tmp/scrum503-real/descriptores-' + Date.now() + '.json');
  fs.writeFileSync(file, JSON.stringify(report, null, 2) + '\n');
  console.log(JSON.stringify({ status: report.status, cases: report.steps.length, errorCode: report.errorCode, report: file }));
});
