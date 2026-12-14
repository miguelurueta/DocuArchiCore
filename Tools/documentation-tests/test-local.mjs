import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import crypto from 'node:crypto';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { validarDocumentacionLocal, filaInventario, canonicalDiagrams } from './validate-local.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const read = file => JSON.parse(fs.readFileSync(file, 'utf8'));
const write = (file, value) => fs.writeFileSync(file, JSON.stringify(value, null, 2));
const fixtureSource = `namespace Demo;
public interface IConsulta { int Consultar(int id); string Consultar(string nombre); }
public sealed class SolicitudDto { public required string Nombre { get; init; } }
public sealed class Servicio : IConsulta {
  private readonly int factor;
  public Servicio(int factor) { this.factor = factor; }
  public int Consultar(int id) => id * factor;
  public string Consultar(string nombre) => nombre;
  private int Duplicar(int valor) => valor * 2;
  public int Contar() { int Local(int valor) => valor + 1; return Local(factor); }
}`;

/** Construye documentación real de prueba sin ejecutar servicios ni escribir repos hermanos. */
function crearFixture() {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'opsxj-doc-local-'));
  const repo = path.join(root, 'repo'), docs = path.join(root, 'docs');
  fs.mkdirSync(repo); fs.mkdirSync(path.join(docs, 'Diagramas'), { recursive: true });
  fs.writeFileSync(path.join(repo, 'Servicio.cs'), fixtureSource);
  const configPath = path.join(docs, 'documentation-local.json');
  const config = { schemaVersion: 1, repositories: [{ name: 'Prueba', include: ['Servicio.cs'] }],
    contract: 'diagram-contract.json', inventory: '04-Funciones.md', useCaseDocument: '02-Casos.md',
    requiredDiagrams: canonicalDiagrams, requiredDocuments: ['04-Funciones.md', '02-Casos.md'], requiredUseCases: ['UC-01'] };
  write(configPath, config); write(path.join(docs, config.contract), {});
  for (const file of [...canonicalDiagrams, config.inventory, config.useCaseDocument]) fs.writeFileSync(path.join(docs, file), 'Pendiente de completar');
  return { root, repo, docs, config, configPath, repoMap: { Prueba: repo }, reportPath: path.join(root, 'report.json') };
}

/** Usa el inventario exportado para crear contrato candidato y documentación coherente verificable. */
function completarFixture(f) {
  const exportPath = path.join(f.root, 'candidate.json');
  const exported = validarDocumentacionLocal({ ...f, exportPath });
  assert.equal(exported.status, 'inventory', JSON.stringify(exported));
  const candidate = read(exportPath);
  const symbols = candidate.symbols.map(s => ({ ...s, description: 'Contrato implementado para ' + s.name }));
  const service = symbols.find(s => s.kind === 'type' && s.name === 'Servicio');
  const api = symbols.find(s => s.type === 'Demo.Servicio' && s.name === 'Consultar' && s.parameters === 'id: int');
  assert.ok(service && api, JSON.stringify(symbols));
  const diagrams = canonicalDiagrams.map((file, index) => {
    if (index === 1) {
      const line = 'external_Usuario->>code_Servicio: ' + api.signature;
      fs.writeFileSync(path.join(f.docs, file), '# Secuencia\n```mermaid\nsequenceDiagram\n  actor external_Usuario as Usuario [external]\n  participant code_Servicio as Servicio [code]\n  ' + line + '\n```\n');
      return { file, kind: 'sequence', nodes: [
        { id: 'external_Usuario', label: 'Usuario [external]', category: 'external', reason: 'Actor humano fuera del código.' },
        { id: 'code_Servicio', label: 'Servicio [code]', category: 'code', symbol: service.id }
      ], calls: [{ symbol: api.id, owner: 'code_Servicio', line }] };
    }
    const kind = index === 3 ? 'class' : 'flowchart';
    fs.writeFileSync(path.join(f.docs, file), '# Diagrama\n```mermaid\n' + (kind === 'class' ? 'classDiagram\n  class code_Servicio["Servicio [code]"]' : 'flowchart TD\n  code_Servicio["Servicio [code]"]') + '\n```\n');
    return { file, kind, nodes: [{ id: 'code_Servicio', label: 'Servicio [code]', category: 'code', symbol: service.id }], calls: [], ...(kind === 'class' ? { edges: [] } : {}) };
  });
  const useCase = { id: 'UC-01', actors: 'Usuario autorizado', preconditions: 'Servicio disponible', mainFlow: 'Consultar el identificador',
    alternatives: 'No aplica: consulta de ejemplo', errors: 'No aplica: operación de ejemplo', results: 'Identificador calculado', symbols: [api.id] };
  const contract = { schemaVersion: 1, symbols, diagrams, relations: [], useCases: [useCase],
    review: { reviewedBy: 'Revisor fixture', reviewedAtUtc: new Date().toISOString(), sourceDigest: candidate.sourceDigest,
      explanation: 'Se contrastaron inventario y caso de prueba con el código de la fixture.', pending: [] } };
  write(path.join(f.docs, f.config.contract), contract);
  fs.writeFileSync(path.join(f.docs, f.config.inventory), '| Repo | Tipo | Ruta | Clase | Nombre exacto | Parametros y tipos | Retorno | Descripcion | Dependencias |\n|---|---|---|---|---|---|---|---|---|\n' + symbols.map(filaInventario).join('\n') + '\n');
  fs.writeFileSync(path.join(f.docs, f.config.useCaseDocument), Object.values(useCase).flat().map(x => typeof x === 'string' ? x : '').join('\n') + '\n' + api.signature + '\n');
  return { contract, service, api };
}

test('validación local real: alcance, símbolos, diagramas, inventario, casos y caché', { timeout: 180000 }, async t => {
  const f = crearFixture();
  try {
    const { contract, api } = completarFixture(f);
    await t.test('Roslyn distingue propietarios, sobrecargas, privados, DTOs y funciones locales', () => {
      assert.equal(contract.symbols.filter(s => s.type === 'Demo.Servicio' && s.name === 'Consultar').length, 2);
      assert.ok(contract.symbols.some(s => s.name === 'Duplicar' && s.access === 'Private'));
      assert.ok(contract.symbols.some(s => s.kind === 'function' && s.name === 'Local'));
      assert.ok(contract.symbols.some(s => s.kind === 'property' && s.name === 'Nombre' && s.required));
      assert.ok(contract.symbols.some(s => s.kind === 'type' && s.name === 'IConsulta' && s.typeKind === 'Interface'));
    });
    const passed = validarDocumentacionLocal(f);
    assert.equal(passed.status, 'passed', JSON.stringify(passed));
    await t.test('PASS vigente se reutiliza sin ejecutar compilador/parser', () => {
      const cached = validarDocumentacionLocal(f);
      assert.equal(cached.status, 'passed'); assert.equal(cached.cached, true); assert.equal(cached.fingerprint, passed.fingerprint);
    });
    await t.test('editar documentación invalida caché aunque el código no cambie', () => {
      fs.appendFileSync(path.join(f.docs, f.config.inventory), '\nTexto revisado adicional.\n');
      const checked = validarDocumentacionLocal(f);
      assert.equal(checked.status, 'passed', JSON.stringify(checked)); assert.equal(checked.cached, false);
      assert.notEqual(checked.fingerprint, passed.fingerprint);
    });
    await t.test('radiografia se integra al runner y rechaza omitir resumen aunque exista PASS anterior', () => {
      write(f.configPath, { ...f.config, qualityPolicy: 'radiografia-v1' });
      const checked = validarDocumentacionLocal(f);
      assert.equal(checked.status, 'failed');
      assert.match(checked.findings.join(' '), /04-Funciones-Resumen/);
      write(f.configPath, f.config);
    });
    const mutations = [
      ['diagrama requerido y entrada eliminados', () => { fs.unlinkSync(path.join(f.docs, canonicalDiagrams[3])); contract.diagrams.pop(); }, /ausente|DOC_DIAGRAM_REQUIRED/],
      ['firma inconsistente del método', () => { contract.symbols.find(s => s.id === api.id).return = 'string'; }, /DOC_SIGNATURE.*return/],
      ['método atribuido a otro propietario', () => { contract.symbols.find(s => s.id === api.id).type = 'Demo.Otro'; }, /DOC_SIGNATURE.*type/],
      ['interfaz declarada como clase', () => { contract.symbols.find(s => s.name === 'IConsulta').typeKind = 'Class'; }, /DOC_SIGNATURE.*typeKind/],
      ['implementación de interfaz omitida', () => { contract.symbols.find(s => s.kind === 'type' && s.name === 'Servicio').interfaces = []; }, /DOC_SIGNATURE.*interfaces/],
      ['obligatoriedad DTO inconsistente', () => { contract.symbols.find(s => s.kind === 'property' && s.name === 'Nombre').required = false; }, /DOC_SIGNATURE.*required/],
      ['símbolo implementado omitido del contrato', () => { contract.symbols = contract.symbols.filter(s => s.id !== api.id); }, /DOC_INVENTORY_OMISSION/],
      ['fila ausente del inventario', () => { fs.writeFileSync(path.join(f.docs, f.config.inventory), '# Sin tabla'); }, /DOC_INVENTORY/],
      ['actor sin motivo de exclusión', () => { delete contract.diagrams[1].nodes[0].reason; }, /DOC_DIAGRAM_CATEGORY/],
      ['símbolo inventado en diagrama', () => { contract.diagrams[1].nodes[1].symbol = 'Inexistente'; }, /DOC_DIAGRAM_SYMBOL/],
      ['caso de uso sin flujo alternativo', () => { delete contract.useCases[0].alternatives; }, /DOC_USE_CASE/],
      ['caso requerido omitido', () => { contract.useCases = []; }, /DOC_USE_CASE_REQUIRED/],
      ['componente pendiente', () => { contract.review.pending = ['Validación no revisada']; }, /DOC_PENDING/],
      ['fuente agregada sin inventariar', () => { fs.appendFileSync(path.join(f.repo, 'Servicio.cs'), '\npublic class Agregada {}'); }, /DOC_INVENTORY_OMISSION/],
      ['comportamiento cambiado invalida revisión', () => { fs.writeFileSync(path.join(f.repo, 'Servicio.cs'), fixtureSource.replace('id * factor', 'id + factor')); }, /DOC_BEHAVIOR_REVIEW/],
      ['sintaxis Mermaid inválida', () => { const file = path.join(f.docs, canonicalDiagrams[1]); fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('sequenceDiagram', 'sequenceDiagram\ninvalid syntax here')); }, /sintaxis Mermaid/],
      ['llamada con parámetros incorrectos', () => { const file = path.join(f.docs, canonicalDiagrams[1]); fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('id: int', 'id: string')); }, /firma inconsistente/]
    ];
    const pristine = JSON.parse(JSON.stringify(contract));
    const inventory = fs.readFileSync(path.join(f.docs, f.config.inventory), 'utf8');
    const diagramTexts = new Map(canonicalDiagrams.map(file => [file, fs.readFileSync(path.join(f.docs, file), 'utf8')]));
    for (const [name, mutate, expected] of mutations) await t.test(name, () => {
      for (const key of Object.keys(contract)) delete contract[key]; Object.assign(contract, JSON.parse(JSON.stringify(pristine)));
      fs.writeFileSync(path.join(f.repo, 'Servicio.cs'), fixtureSource);
      fs.writeFileSync(path.join(f.docs, f.config.inventory), inventory);
      for (const [file, text] of diagramTexts) fs.writeFileSync(path.join(f.docs, file), text);
      mutate(); write(path.join(f.docs, f.config.contract), contract);
      const result = validarDocumentacionLocal(f);
      assert.equal(result.status, 'failed', JSON.stringify(result)); assert.match(result.findings.join('\n'), expected);
    });
    await t.test('CLI conserva salida 1 ante contrato ausente', () => {
      const result = spawnSync(process.execPath, [path.join(here, 'validate-local.mjs'), '--config', path.join(f.root, 'missing.json'), '--report', f.reportPath], { encoding: 'utf8', timeout: 30000 });
      assert.equal(result.status, 1); assert.match(result.stdout, /failed/);
    });
    await t.test('tipos homónimos, constructores primarios y tipos no resueltos', () => {
      const extra = crearFixture();
      try {
        fs.writeFileSync(path.join(extra.repo, 'Contexto.cs'), 'namespace A { public class Dato {} } namespace B { public class Dato {} }');
        extra.config.repositories[0].context = ['Contexto.cs']; write(extra.configPath, extra.config);
        fs.writeFileSync(path.join(extra.repo, 'Servicio.cs'), fixtureSource + '\npublic sealed class Primario(int valor) { public int Mezclar(A.Dato dato) => valor; public int Mezclar(B.Dato dato) => valor; }');
        const output = path.join(extra.root, 'candidate.json');
        assert.equal(validarDocumentacionLocal({ ...extra, exportPath: output }).status, 'inventory');
        const data = read(output);
        assert.equal(data.symbols.filter(s => s.name === 'Mezclar').length, 2);
        assert.ok(data.symbols.some(s => s.name === 'Mezclar' && s.parameters === 'dato: A.Dato'));
        assert.ok(data.symbols.some(s => s.name === 'Mezclar' && s.parameters === 'dato: B.Dato'));
        assert.ok(data.symbols.some(s => s.kind === 'constructor' && s.type === 'Demo.Primario'));
        fs.appendFileSync(path.join(extra.repo, 'Servicio.cs'), '\npublic class Invalida { public TipoInexistente Obtener() => null!; }');
        const invalid = validarDocumentacionLocal({ ...extra, exportPath: output });
        assert.equal(invalid.status, 'failed'); assert.match(invalid.findings.join(), /DOC_UNRESOLVED_TYPE/);
      } finally { fs.rmSync(extra.root, { recursive: true, force: true }); }
    });
    await t.test('frontera HTTP declarada exige caso y revisión explícita de DTOs/autorización/validaciones', () => {
      const endpoint = crearFixture();
      try {
        // Atributos mínimos de fixture para probar extracción semántica sin ejecutar ASP.NET.
        fs.writeFileSync(path.join(endpoint.repo, 'Atributos.cs'), 'namespace Microsoft.AspNetCore.Mvc { public class RouteAttribute(string template) : System.Attribute {} public class HttpGetAttribute(string template) : System.Attribute {} }');
        endpoint.config.repositories[0].context = ['Atributos.cs']; write(endpoint.configPath, endpoint.config);
        fs.appendFileSync(path.join(endpoint.repo, 'Servicio.cs'), '\n[Microsoft.AspNetCore.Mvc.Route("api/[controller]")] public class ConsultaController { [Microsoft.AspNetCore.Mvc.HttpGet("{id:int}")] public int Consultar(int id) => id; }');
        const populated = completarFixture(endpoint);
        const action = populated.contract.symbols.find(s => s.endpoint !== 'No aplica');
        assert.ok(action.endpoint.includes('GET /api/Consulta/{id:int}'));
        let result = validarDocumentacionLocal(endpoint);
        assert.equal(result.status, 'failed'); assert.match(result.findings.join(), /DOC_ENDPOINT_USE_CASE/);
        populated.contract.useCases[0].symbols.push(action.id);
        const boundary = { symbol: action.id, inputDtos: ['No aplica'], outputDtos: ['No aplica'], noDtoReason: 'Entrada y salida primitivas en fixture.', authorizationReview: 'Sin políticas globales en esta fixture aislada.', validationReview: 'Parámetro primitivo int en la ruta de fixture.' };
        populated.contract.endpoints = [boundary]; write(path.join(endpoint.docs, endpoint.config.contract), populated.contract);
        fs.appendFileSync(path.join(endpoint.docs, endpoint.config.useCaseDocument), '\n' + action.signature + '\n' + boundary.authorizationReview + '\n' + boundary.validationReview);
        result = validarDocumentacionLocal(endpoint); assert.equal(result.status, 'passed', JSON.stringify(result));
        // Inventario Roslyn y parser Mermaid reales, sin ejecutar la aplicación.
        endpoint.config.qualityPolicy = 'radiografia-v1';
        const sequenceFile = 'Diagramas/05-Secuencia-GET.md';
        endpoint.config.requiredDiagrams = [...endpoint.config.requiredDiagrams, sequenceFile];
        write(endpoint.configPath, endpoint.config);
        const controller = populated.contract.symbols.find(s => s.kind === 'type' && s.type === action.type);
        const call = 'external_Usuario->>code_Controller: ' + action.signature;
        fs.writeFileSync(path.join(endpoint.docs, sequenceFile), '```mermaid\nsequenceDiagram\nactor external_Usuario as Usuario [external]\nparticipant code_Controller as ConsultaController [code]\n' + call + '\n```\n');
        populated.contract.diagrams.push({ file: sequenceFile, kind: 'sequence', endpoint: action.endpoint.split(' | ')[0], viewRole: 'endpoint', nodes: [
          { id: 'external_Usuario', category: 'external', label: 'Usuario [external]', reason: 'Cliente de la fixture.' },
          { id: 'code_Controller', category: 'code', label: 'ConsultaController [code]', symbol: controller.id }
        ], calls: [{ symbol: action.id, owner: 'code_Controller', line: call }] });
        const classes = populated.contract.diagrams.find(d => d.kind === 'class');
        classes.members = populated.contract.symbols.filter(s => s.type === populated.service.type && ['field', 'property', 'constructor', 'method'].includes(s.kind)).map(s => {
          const name = s.kind === 'constructor' ? populated.service.name : s.name;
          const parameters = [...s.parameters.matchAll(/(?:^|,\s*)([\w]+):/g)].map(m => m[1]).join(', ');
          return { owner: 'code_Servicio', symbol: s.id, line: 'code_Servicio : +' + name + (['constructor', 'method'].includes(s.kind) ? '(' + parameters + ')' : ' int') };
        });
        fs.writeFileSync(path.join(endpoint.docs, classes.file), '```mermaid\nclassDiagram\nclass code_Servicio["Servicio [code]"]\n' + classes.members.map(m => m.line).join('\n') + '\n```\n');
        fs.writeFileSync(path.join(endpoint.docs, '04-Funciones-Resumen.md'), '| Repo | Ruta | Funcion | Responsabilidad |\n|---|---|---|---|\n| Prueba | Servicio.cs | Consultar | Leer |');
        fs.mkdirSync(path.join(endpoint.docs, 'Evidencias'));
        fs.mkdirSync(path.join(endpoint.docs, 'Diagramas/Exportados'));
        const quality = { explanation: 'Revisión de código de prueba, retornos y legibilidad declarada de fixture.', endpoints: [{ symbol: action.id, explanation: 'MVC ejecuta la consulta primitiva de fixture, sin filtros propios.', collaborators: [] }],
          visualReview: [], e2e: { status: 'not-run', reason: 'Esta prueba valida documentación y no ejecuta APIs.' }, sql: { status: 'not-applicable', reason: 'No hay base de datos en la fixture.' } };
        fs.writeFileSync(path.join(endpoint.docs, 'Evidencias/Revision-Calidad-Documental.md'), quality.explanation + '\n' + quality.endpoints[0].explanation);
        fs.writeFileSync(path.join(endpoint.docs, 'Diagramas/Visor.html'), '<html>zoom ' + populated.contract.diagrams.map(d => path.basename(d.file, '.md')).join(' ') + '</html>');
        const exported = ['Diagramas/Visor.html'];
        for (const diagram of populated.contract.diagrams) {
          const stem = 'Diagramas/Exportados/' + path.basename(diagram.file, '.md');
          fs.writeFileSync(path.join(endpoint.docs, stem + '.svg'), '<svg xmlns="http://www.w3.org/2000/svg" width="1" height="1"/>');
          fs.writeFileSync(path.join(endpoint.docs, stem + '.png'), Buffer.from('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=', 'base64'));
          exported.push(stem + '.svg', stem + '.png');
        }
        quality.visualReview = exported.map(file => ({ file, sha256: crypto.createHash('sha256').update(fs.readFileSync(path.join(endpoint.docs, file))).digest('hex') }));
        populated.contract.qualityReview = quality;
        write(path.join(endpoint.docs, endpoint.config.contract), populated.contract);
        result = validarDocumentacionLocal(endpoint); assert.equal(result.status, 'passed', JSON.stringify(result));
        fs.appendFileSync(path.join(endpoint.docs, 'Diagramas/Exportados/05-Secuencia-GET.svg'), '<!-- alterado -->');
        result = validarDocumentacionLocal(endpoint); assert.equal(result.status, 'failed'); assert.match(result.findings.join(' '), /DOC_QUALITY_HASH/);
      } finally { fs.rmSync(endpoint.root, { recursive: true, force: true }); }
    });
  } finally { fs.rmSync(f.root, { recursive: true, force: true }); }
});
