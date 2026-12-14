import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import crypto from 'node:crypto';
import { validarRadiografia } from './validate-radiography.mjs';
import { resolverRuta } from './validate-local.mjs';

function fixture() {
  const docs = fs.mkdtempSync(path.join(os.tmpdir(), 'opsxj-radiography-'));
  const write = (file, text) => { fs.mkdirSync(path.dirname(path.join(docs, file)), { recursive: true }); fs.writeFileSync(path.join(docs, file), text); };
  const artifact = (file, role) => ({ file, role, sha256: crypto.createHash('sha256').update(fs.readFileSync(path.join(docs, file))).digest('hex') });
  const controller = { id: 'controller', repo: 'API', kind: 'type', type: 'Demo.Controller', name: 'Controller', attributes: 'Microsoft.AspNetCore.Mvc.ServiceFilterAttribute(typeof(Demo.Frontier))' };
  const filter = { id: 'filter', repo: 'API', kind: 'type', type: 'Demo.Frontier', name: 'Frontier' };
  const get = { id: 'get', repo: 'API', kind: 'method', type: controller.type, name: 'Consultar', endpoint: 'GET /demo | Auth: Authorize' };
  const put = { ...get, id: 'put', name: 'Guardar', endpoint: 'PUT /demo | Auth: Authorize' };
  const field = { id: 'field', repo: 'API', kind: 'field', type: controller.type, name: '_servicio' };
  const callback = { id: 'callback', repo: 'API', kind: 'method', type: filter.type, name: 'OnActionExecutionAsync' };
  const helper = { ...callback, id: 'helper', name: 'ObtenerCorrelacion' };
  const symbols = [controller, filter, get, put, field, callback, helper];
  const nodes = [{ id: 'code_controller', category: 'code', symbol: controller.id }, { id: 'code_filter', category: 'code', symbol: filter.id }];
  const diagrams = [get, put].map(endpoint => ({ file: `Diagramas/${endpoint.id}.md`, kind: 'sequence', endpoint: endpoint.endpoint.split(' | ')[0], viewRole: 'endpoint', nodes, calls: [{ symbol: endpoint.id }, { symbol: callback.id }, { symbol: helper.id }] }));
  const members = [field, get, put].map(s => ({ owner: 'code_controller', symbol: s.id, line: `code_controller : +${s.name}${s.kind === 'method' ? '()' : ' string'}` }));
  diagrams.push({ file: 'Diagramas/clases.md', kind: 'class', nodes: [nodes[0]], members });
  for (const diagram of diagrams) write(diagram.file, diagram.kind === 'class' ? '```mermaid\nclassDiagram\n' + members.map(m => m.line).join('\n') + '\n```' : 'fixture de secuencia, sintaxis y firmas cubiertas por test-local');
  const config = { qualityPolicy: 'radiografia-v1', requiredDiagrams: diagrams.map(d => d.file) };
  const qualityReview = {
    explanation: 'Orden, retornos, cortocircuitos y ramas de excepcion contrastados con fuentes de prueba.',
    endpoints: [get, put].map(s => ({ symbol: s.id, explanation: `Recorrido revisado de ${s.name}.`, collaborators: [{ symbol: filter.id, methods: [callback.id, helper.id], explanation: 'MVC llama al callback, el controlador consume el helper.' }] })),
    visualReview: [], e2e: { status: 'not-run', reason: 'Prueba del validador documental, sin aplicación viva.' }, sql: { status: 'not-applicable', reason: 'Sin cambios de tablas en esta fixture.' }
  };
  const contract = { diagrams, qualityReview };
  write('04-Funciones-Resumen.md', '| Repo | Ruta | Funcion | Responsabilidad |\n|---|---|---|---|\n| API | Controller.cs | Consultar | Leer |');
  write('Evidencias/Revision-Calidad-Documental.md', [qualityReview.explanation, ...qualityReview.endpoints.flatMap(e => [e.explanation, ...e.collaborators.map(c => c.explanation)])].join('\n'));
  write('Diagramas/Visor.html', '<html><button>zoom</button>' + diagrams.map(d => `<option>${path.basename(d.file, '.md')}</option>`).join('') + '</html>');
  qualityReview.visualReview.push(artifact('Diagramas/Visor.html'));
  for (const diagram of diagrams) {
    const name = path.basename(diagram.file, '.md');
    write(`Diagramas/Exportados/${name}.svg`, '<svg xmlns="http://www.w3.org/2000/svg" width="1" height="1"><text>fixture</text></svg>');
    write(`Diagramas/Exportados/${name}.png`, Buffer.from('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=', 'base64'));
    qualityReview.visualReview.push(artifact(`Diagramas/Exportados/${name}.svg`), artifact(`Diagramas/Exportados/${name}.png`));
  }
  return { config, docs, contract, symbols, resolve: resolverRuta, write, artifact };
}

test('radiografia exige cobertura por API, miembros, frontera y evidencia vigente', async t => {
  const cases = [
    ['caso completo', () => {}, null],
    ['histórico sin política conserva comportamiento', f => { delete f.config.qualityPolicy; delete f.contract.qualityReview; }, null],
    ['política desconocida', f => { f.config.qualityPolicy = 'desconocida'; }, /DOC_QUALITY_POLICY/],
    ['endpoint y su diagrama eliminados de ambos inventarios', f => { f.contract.diagrams.shift(); f.config.requiredDiagrams.shift(); }, /DOC_QUALITY_ENDPOINT/],
    ['dos principales para el mismo endpoint', f => { f.contract.diagrams.push({ ...f.contract.diagrams[0], file: 'Diagramas/duplicado.md' }); }, /DOC_QUALITY_ENDPOINT/],
    ['acción inventariada pero no llamada', f => { f.contract.diagrams[0].calls.shift(); }, /DOC_QUALITY_ACTION/],
    ['falta registro independiente', f => { f.config.requiredDiagrams.shift(); }, /DOC_QUALITY_REQUIRED/],
    ['secuencia de otro endpoint no cubre helper', f => { f.contract.diagrams[0].calls.pop(); }, /DOC_QUALITY_FILTER/],
    ['filtro oculto como nota', f => { f.contract.qualityReview.endpoints[0].collaborators = []; }, /DOC_QUALITY_FILTER/],
    ['filtro atribuido a actor conceptual', f => { f.contract.diagrams[0].nodes = [f.contract.diagrams[0].nodes[0]]; }, /DOC_QUALITY_COLLABORATOR/],
    ['atributo omitido', f => { f.contract.diagrams[2].members.shift(); }, /DOC_QUALITY_MEMBER/],
    ['operación solo declarada en JSON', f => { f.write('Diagramas/clases.md', 'classDiagram'); }, /DOC_QUALITY_MEMBER/],
    ['miembros fuera del bloque Mermaid no acreditan el diagrama', f => { f.write('Diagramas/clases.md', '```mermaid\nclassDiagram\n```\n' + f.contract.diagrams[2].members.map(m => m.line).join('\n')); }, /DOC_QUALITY_MEMBER/],
    ['operación atribuida a otro propietario', f => { f.contract.diagrams[2].members[1].owner = 'code_filter'; }, /DOC_QUALITY_MEMBER/],
    ['resumen sin rutas', f => { f.write('04-Funciones-Resumen.md', 'Repo Funcion Responsabilidad'); }, /DOC_QUALITY_SUMMARY/],
    ['revisión semántica ausente', f => { delete f.contract.qualityReview.explanation; }, /DOC_QUALITY_REVIEW/],
    ['exportación eliminada de revisión', f => { f.contract.qualityReview.visualReview.pop(); }, /DOC_QUALITY_VISUAL/],
    ['exportación editada tras revisión', f => { f.write('Diagramas/Exportados/get.svg', '<svg>cambio</svg>'); }, /DOC_QUALITY_HASH/],
    ['visor no contiene una vista', f => { f.write('Diagramas/Visor.html', '<html>zoom get put</html>'); f.contract.qualityReview.visualReview[0] = f.artifact('Diagramas/Visor.html'); }, /DOC_QUALITY_VIEWER/],
    ['mock declarado como E2E', f => { f.contract.qualityReview.e2e = { status: 'executed', reason: 'Prueba', executionKind: 'mock' }; }, /DOC_QUALITY_E2E/],
    ['E2E sin entradas reales', f => { f.contract.qualityReview.e2e = { status: 'executed', reason: 'Prueba', executionKind: 'live', database: { applies: false, reason: 'Sin persistencia' }, artifacts: [] }; }, /DOC_QUALITY_E2E/],
    ['SQL requerido sin archivo', f => { f.contract.qualityReview.sql = { status: 'required', reason: 'Tabla nueva', files: [] }; }, /DOC_QUALITY_SQL/],
    ['SQL requerido con archivo presente', f => { f.write('Sql/crear.sql', 'CREATE TABLE ejemplo (id INT);'); f.contract.qualityReview.sql = { status: 'required', reason: 'Tabla nueva', files: ['Sql/crear.sql'] }; }, null],
    ['E2E con evidencia antes/después declarada y hasheada', f => {
      const roles = ['commands', 'inputs', 'outputs', 'database-before', 'database-after'];
      f.contract.qualityReview.e2e = { status: 'executed', executionKind: 'live', reason: 'Fixture del contrato de evidencia, no ejecución real de esta suite.', database: { applies: true, reason: 'Verificación del registro de tablas.' }, artifacts: roles.map(role => {
        const file = `Evidencias/${role}.json`; f.write(file, JSON.stringify({ role, fixture: true })); return f.artifact(file, role);
      }) };
    }, null]
  ];
  for (const [name, mutate, expected] of cases) await t.test(name, () => {
    const f = fixture();
    try { mutate(f); if (expected) assert.throws(() => validarRadiografia(f), expected); else assert.doesNotThrow(() => validarRadiografia(f)); }
    finally { fs.rmSync(f.docs, { recursive: true, force: true }); }
  });
});
