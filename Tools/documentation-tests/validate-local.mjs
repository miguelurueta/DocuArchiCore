import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import crypto from 'node:crypto';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { validarRadiografia } from './validate-radiography.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const coordinator = path.resolve(here, '../..');
export const canonicalDiagrams = ['01-Casos-De-Uso.md', '02-Secuencia.md', '03-Estados.md', '04-Clases.md'].map(x => 'Diagramas/' + x);
const structuralFields = ['id', 'repo', 'file', 'type', 'kind', 'name', 'signature', 'parameters', 'return', 'access', 'required', 'jsonName', 'attributes', 'interfaces', 'dependencies', 'endpoint', 'typeKind', 'baseType'];
const project = path.join(here, 'source-contract/SourceContract.csproj');

/** Resuelve archivos locales contenidos en una raíz sin atravesar enlaces ni aceptar escapes. */
export function resolverRuta(raiz, relativa, mustExist = true) {
  if (typeof relativa !== 'string' || !relativa || path.isAbsolute(relativa)) throw Error(`DOC_PATH: ${relativa}: ruta relativa requerida`);
  const base = path.resolve(raiz), result = path.resolve(base, relativa);
  if (!result.startsWith(base + path.sep)) throw Error(`DOC_PATH: ${relativa}: escape de raíz`);
  let cursor = result;
  while (cursor !== base) {
    if (fs.existsSync(cursor) && fs.lstatSync(cursor).isSymbolicLink()) throw Error(`DOC_PATH: ${relativa}: enlace no permitido`);
    cursor = path.dirname(cursor);
  }
  if (mustExist && !fs.existsSync(result)) throw Error(`DOC_PATH: ${relativa}: archivo/directorio ausente`);
  return result;
}

/** Descubre fuentes independientemente del inventario documental; toda exclusión necesita motivo. */
function descubrirFuentes(root, include, exclude = []) {
  if (!Array.isArray(include) || !include.length) throw Error('DOC_SCOPE: include no puede estar vacío');
  for (const item of exclude) if (!item.path || !item.reason?.trim()) throw Error('DOC_SCOPE: exclusión sin ruta/motivo');
  const excluded = exclude.map(x => resolverRuta(root, x.path, false));
  const found = new Set();
  function visitar(absolute) {
    if (excluded.some(x => absolute === x || absolute.startsWith(x + path.sep))) return;
    if (fs.lstatSync(absolute).isSymbolicLink()) throw Error(`DOC_PATH: ${absolute}: enlace no permitido`);
    if (fs.statSync(absolute).isDirectory()) {
      for (const name of fs.readdirSync(absolute).sort()) {
        if (['.git', 'bin', 'obj'].includes(name)) continue;
        visitar(path.join(absolute, name));
      }
    } else if (absolute.endsWith('.cs')) found.add(path.relative(root, absolute).replaceAll('\\', '/'));
  }
  for (const entry of include) visitar(resolverRuta(root, entry));
  if (!found.size) throw Error('DOC_SCOPE: alcance sin fuentes C#; declarar alcance válido o no aplicabilidad en la política');
  return [...found].sort();
}

function leerJson(file) { return JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, '')); }
function hash(bytes) { return crypto.createHash('sha256').update(bytes).digest('hex'); }
/** Normaliza solo CRLF de fuentes C# cuando el alcance lo declara; DLL y cache conservan hashes exactos. */
export function hashFuente(bytes, file, lineEndings = 'exact') {
  afirmar(['exact', 'lf'].includes(lineEndings), 'DOC_SOURCE_LINE_ENDINGS: usar exact o lf');
  return hash(lineEndings === 'lf' && file.endsWith('.cs') ? bytes.toString('utf8').replaceAll('\r\n', '\n') : bytes);
}
function hashArchivos(files) { return files.map(file => ({ path: file, sha256: hash(fs.readFileSync(file)) })).sort((a, b) => a.path.localeCompare(b.path)); }
function ejecutar(program, args, timeout = 120000) {
  const result = spawnSync(program, args, { cwd: coordinator, encoding: 'utf8', timeout, windowsHide: true, maxBuffer: 32 * 1024 * 1024 });
  if (result.error) throw Error(`DOC_RUNNER: ${program}: ${result.error.code ?? result.error.name}`);
  if (result.status !== 0) throw Error(`DOC_RUNNER: ${program}: ${(result.stdout + '\n' + result.stderr).trim()}`);
  return result.stdout;
}
function afirmar(condition, message) { if (!condition) throw Error(message); }
function unico(items, key, context) { afirmar(new Set(items.map(x => x[key])).size === items.length, `DOC_DUPLICATE: ${context}: ${key} repetido`); }

/** Construye la fila canónica del inventario; conserva tipos/propietarios y descripciones revisadas. */
export function filaInventario(symbol) {
  const relations = [...symbol.interfaces.map(x => 'Interface: ' + x), ...symbol.dependencies.map(x => 'Dependency: ' + x)];
  if (symbol.kind === 'type' && symbol.baseType !== 'No aplica') relations.push('Base: ' + symbol.baseType);
  if (symbol.endpoint !== 'No aplica') relations.push(symbol.endpoint);
  if (symbol.kind === 'property') relations.push('DeclaredRequired: ' + symbol.required, 'JsonName: ' + symbol.jsonName);
  if (symbol.attributes) relations.push('Attributes: ' + symbol.attributes);
  const name = ['method', 'constructor', 'function'].includes(symbol.kind) ? symbol.signature.slice(0, symbol.signature.indexOf('(')) : symbol.name;
  return '| ' + [symbol.repo, symbol.kind === 'type' ? symbol.typeKind.toLowerCase() : symbol.kind, symbol.file, symbol.type, name, symbol.parameters, symbol.return,
    symbol.description, relations.join('; ') || 'No aplica'].map(x => String(x).replaceAll('|', '&#124;').replaceAll('`', '')).join(' | ') + ' |';
}

/** Obtiene referencias semánticas, documentos y archivos del alcance para validar y calcular vigencia. */
function prepararEntradas(configPath, repoMap) {
  const docs = path.dirname(configPath), config = leerJson(configPath);
  afirmar(['exact', 'lf'].includes(config.sourceDigestLineEndings ?? 'exact'), 'DOC_SOURCE_LINE_ENDINGS: usar exact o lf');
  afirmar(config.schemaVersion === 1, 'DOC_CONFIG: schemaVersion debe ser 1');
  afirmar(Array.isArray(config.repositories) && config.repositories.length, 'DOC_SCOPE: faltan repositorios');
  unico(config.repositories, 'name', 'repositories');
  const files = new Set([configPath, path.join(here, 'validate-local.mjs'), path.join(here, 'validate-diagrams.mjs'), path.join(here, 'validate-radiography.mjs'),
    project, path.join(here, 'source-contract/Program.cs'), path.join(here, 'package-lock.json')]);
  const sourceFiles = new Set();
  const repositories = config.repositories.map(repo => {
    afirmar(/^[\w.-]+$/.test(repo.name), `DOC_SCOPE: nombre de repositorio inválido ${repo.name}`);
    const root = path.resolve(repoMap?.[repo.name] ?? (repo.name === 'DocuArchiCore' ? coordinator : path.join(path.dirname(coordinator), repo.name)));
    afirmar(fs.existsSync(root), `DOC_SCOPE: repositorio ausente ${repo.name}`);
    const sources = descubrirFuentes(root, repo.include, repo.exclude);
    const contextSources = repo.context?.length ? descubrirFuentes(root, repo.context) : [];
    const references = repo.references ?? [];
    for (const file of [...sources, ...contextSources, ...references]) {
      const absolute = resolverRuta(root, file); files.add(absolute); sourceFiles.add(absolute);
    }
    return { name: repo.name, root, sources, contextSources, references, globalUsings: repo.globalUsings ?? [], defines: repo.defines ?? [] };
  });
  const required = [...new Set([...canonicalDiagrams, ...(config.requiredDiagrams ?? [])])];
  afirmar(config.contract && config.inventory && config.useCaseDocument, 'DOC_CONFIG: indicar contract, inventory y useCaseDocument');
  const requiredFiles = [...required, ...(config.requiredDocuments ?? []), config.contract, config.inventory, config.useCaseDocument];
  for (const file of requiredFiles) files.add(resolverRuta(docs, file));
  const declared = leerJson(resolverRuta(docs, config.contract));
  for (const diagram of declared.diagrams ?? []) files.add(resolverRuta(docs, diagram.file));
  if (config.qualityPolicy !== undefined) {
    for (const file of ['04-Funciones-Resumen.md', 'Diagramas/Visor.html', 'Evidencias/Revision-Calidad-Documental.md']) files.add(resolverRuta(docs, file));
    for (const entry of [...(declared.qualityReview?.visualReview ?? []), ...(declared.qualityReview?.e2e?.artifacts ?? [])]) files.add(resolverRuta(docs, entry.file));
    for (const file of declared.qualityReview?.sql?.files ?? []) files.add(resolverRuta(docs, file));
  }
  // Documentación adicional también invalida evidencia; nunca recorrer evidencias ni enlaces inadvertidamente.
  function documentos(dir) {
    for (const item of fs.readdirSync(dir, { withFileTypes: true })) {
      if (['Evidencias', '.git', 'node_modules'].includes(item.name)) continue;
      const absolute = path.join(dir, item.name);
      if (item.isSymbolicLink()) throw Error(`DOC_PATH: ${absolute}: enlace documental no permitido`);
      if (item.isDirectory()) documentos(absolute);
      else if (/\.(md|json|mmd|puml|txt)$/i.test(item.name)) files.add(absolute);
    }
  }
  documentos(docs);
  return { config, docs, repositories, required, files: [...files], sourceFiles: [...sourceFiles] };
}

/** Exporta símbolos usando solo la utilidad local; no compila la aplicación ni ejecuta restauraciones de repos hermanos. */
function inventariarFuentes(repositories) {
  const assets = path.join(here, 'source-contract/obj/project.assets.json');
  ejecutar('dotnet', ['build', project, '--nologo', '-v', 'quiet', ...(fs.existsSync(assets) ? ['--no-restore'] : [])]);
  const temporary = fs.mkdtempSync(path.join(os.tmpdir(), 'opsxj-doc-source-'));
  try {
    const request = path.join(temporary, 'request.json');
    fs.writeFileSync(request, JSON.stringify({ repositories }));
    return JSON.parse(ejecutar('dotnet', [path.join(here, 'source-contract/bin/Debug/net10.0/SourceContract.dll'), request]));
  } finally { fs.rmSync(temporary, { recursive: true, force: true }); }
}

/** Verifica contrato e inventario contra símbolos semánticos obtenidos independientemente. */
function validarSimbolos(input, actual) {
  const { config, docs, required } = input;
  const contract = leerJson(resolverRuta(docs, config.contract));
  afirmar(Array.isArray(contract.symbols) && contract.symbols.length, 'DOC_SYMBOLS: contrato sin símbolos');
  afirmar(Array.isArray(contract.diagrams), 'DOC_DIAGRAMS: falta inventario de diagramas');
  unico(contract.symbols, 'id', 'symbols'); unico(contract.diagrams, 'file', 'diagrams');
  const found = new Map(actual.map(x => [x.id, x]));
  const recorded = new Map(contract.symbols.map(x => [x.id, x]));
  const inventory = fs.readFileSync(resolverRuta(docs, config.inventory), 'utf8').replaceAll('`', '').replaceAll('\r', '');
  const headerText = inventory.normalize('NFD').replace(/\p{M}/gu, '');
  afirmar(/^\|\s*Repo(?:sitorio)?\s*\|\s*Tipo\s*\|\s*Ruta[^|]*\|\s*Clase[^|]*\|\s*Nombre[^|]*\|\s*Parametros[^|]*\|\s*Retorno\s*\|\s*Descripcion\s*\|\s*(?:Relaciones|Dependencias)[^|]*\|/im.test(headerText),
    `DOC_INVENTORY_HEADER: ${config.inventory}: tabla sin las nueve columnas requeridas`);
  for (const symbol of contract.symbols) {
    const source = found.get(symbol.id);
    afirmar(source, `DOC_SYMBOL_MISSING: ${symbol.file}: ${symbol.type}.${symbol.name}: símbolo inexistente ${symbol.id}`);
    for (const field of structuralFields) afirmar(JSON.stringify(symbol[field]) === JSON.stringify(source[field]),
      `DOC_SIGNATURE: ${symbol.file}: ${symbol.type}.${symbol.name}: ${field} no coincide con código: ${source.signature}`);
    afirmar(typeof symbol.description === 'string' && symbol.description.trim() && !/^(?:TODO|TBD|pendiente|por definir|no aplica)$/i.test(symbol.description.trim()), `DOC_DESCRIPTION: ${symbol.file}: ${symbol.id}: descripción ausente o pendiente`);
    afirmar(inventory.includes(filaInventario(symbol)), `DOC_INVENTORY: ${config.inventory}: ${symbol.file}: ${symbol.id}: fila ausente o inconsistente`);
  }
  for (const symbol of actual) afirmar(recorded.has(symbol.id), `DOC_INVENTORY_OMISSION: ${symbol.file}: ${symbol.id}: símbolo implementado sin inventariar`);
  for (const file of required) afirmar(contract.diagrams.some(x => x.file === file), `DOC_DIAGRAM_REQUIRED: ${file}: falta en contrato aunque se haya eliminado archivo y entrada`);
  for (const item of contract.diagrams) {
    resolverRuta(docs, item.file);
    afirmar(['sequence', 'class', 'flowchart', 'state', 'text'].includes(item.kind), `DOC_DIAGRAM_FORMAT: ${item.file}: formato no soportado; declarar Mermaid sequence/class/flowchart/state o text con referencias explicitas`);
    if (item.kind === 'text') {
      afirmar(Array.isArray(item.textSymbols) && item.textSymbols.length, `DOC_TEXT_SYMBOLS: ${item.file}: faltan referencias estructurales explicitas`);
      for (const id of item.textSymbols) afirmar(found.has(id), `DOC_TEXT_SYMBOL: ${item.file}: ${id}: simbolo inexistente`);
      afirmar(Array.isArray(item.textMarkers) && item.textMarkers.length, `DOC_TEXT_MARKERS: ${item.file}: faltan marcadores requeridos`);
    }
    afirmar(Array.isArray(item.nodes) && item.nodes.length, `DOC_DIAGRAM_NODES: ${item.file}: faltan nodos explícitos`);
    unico(item.nodes, 'id', item.file);
    for (const node of item.nodes) {
      if (node.category === 'code') afirmar(found.get(node.symbol)?.kind === 'type', `DOC_DIAGRAM_SYMBOL: ${item.file}: ${node.id}: tipo inexistente ${node.symbol}`);
      else afirmar(['external', 'concept'].includes(node.category) && node.reason?.trim() && node.label?.endsWith('[' + node.category + ']'),
        `DOC_DIAGRAM_CATEGORY: ${item.file}: ${node.id}: actor/concepto sin motivo explícito`);
    }
    for (const call of item.calls ?? []) afirmar(['method', 'constructor', 'function'].includes(found.get(call.symbol)?.kind),
      `DOC_DIAGRAM_CALL: ${item.file}: ${call.symbol}: método/función inexistente`);
  }
  for (const relation of contract.relations ?? []) {
    const from = actual.find(x => x.kind === 'type' && (x.type === relation.from || x.id === relation.from));
    const to = actual.find(x => x.kind === 'type' && (x.type === relation.to || x.id === relation.to));
    afirmar(from && to && (relation.kind === 'implements' ? from.interfaces.includes(to.type) : relation.kind === 'base' ? from.baseType === to.type : relation.kind === 'constructor' && from.dependencies.some(dependency => dependency === to.type || dependency === to.type + '?')),
      `DOC_RELATION: ${relation.from} -> ${relation.to}: ${relation.kind} sin respaldo semántico`);
  }
  return contract;
}

/** Comprueba casos de uso, fronteras HTTP y revisión declarada; no demuestra completitud del comportamiento. */
function validarCasosUso(input, contract, symbols, sourceDigest) {
  const { config, docs } = input;
  const review = contract.review;
  afirmar(review?.reviewedBy?.trim() && Number.isFinite(Date.parse(review.reviewedAtUtc)) && review.explanation?.trim(), 'DOC_BEHAVIOR_REVIEW: falta revisor, fecha o explicación del contraste con código');
  afirmar(review.sourceDigest === sourceDigest, 'DOC_BEHAVIOR_REVIEW: cambió el código o referencias desde la revisión; actualizar contraste y sourceDigest');
  afirmar(Array.isArray(review.pending) && review.pending.length === 0, 'DOC_PENDING: existen componentes/validaciones pendientes; no se declara cobertura completa');
  afirmar(Array.isArray(config.requiredUseCases) && config.requiredUseCases.length, 'DOC_USE_CASES: requiredUseCases no puede estar vacío');
  afirmar(Array.isArray(contract.useCases), 'DOC_USE_CASES: falta inventario de casos de uso');
  unico(contract.useCases, 'id', 'useCases');
  const text = fs.readFileSync(resolverRuta(docs, config.useCaseDocument), 'utf8');
  const ids = new Map(symbols.map(s => [s.id, s]));
  for (const required of config.requiredUseCases) afirmar(contract.useCases.some(x => x.id === required), `DOC_USE_CASE_REQUIRED: ${config.useCaseDocument}: ${required}: caso requerido ausente`);
  for (const useCase of contract.useCases) {
    afirmar(useCase.id && text.includes(useCase.id), `DOC_USE_CASE: ${config.useCaseDocument}: ${useCase.id}: identificador ausente`);
    for (const field of ['actors', 'preconditions', 'mainFlow', 'alternatives', 'errors', 'results']) {
      afirmar(typeof useCase[field] === 'string' && useCase[field].trim() && text.includes(useCase[field]), `DOC_USE_CASE: ${config.useCaseDocument}: ${useCase.id}: ${field} ausente o no documentado`);
    }
    afirmar(Array.isArray(useCase.symbols) && useCase.symbols.length, `DOC_USE_CASE: ${useCase.id}: sin endpoints/servicios/métodos participantes`);
    for (const id of useCase.symbols) afirmar(ids.has(id) && text.includes(ids.get(id).signature), `DOC_USE_CASE_SYMBOL: ${config.useCaseDocument}: ${useCase.id}: ${id}: referencia/firma ausente`);
  }
  for (const symbol of symbols.filter(x => x.endpoint !== 'No aplica')) {
    afirmar(contract.useCases.some(x => x.symbols.includes(symbol.id)), `DOC_ENDPOINT_USE_CASE: ${symbol.file}: ${symbol.id}: endpoint sin caso de uso`);
    const boundary = contract.endpoints?.find(x => x.symbol === symbol.id);
    afirmar(boundary?.authorizationReview?.trim() && boundary.validationReview?.trim(), `DOC_ENDPOINT_REVIEW: ${symbol.file}: ${symbol.id}: revisar autorización global y validaciones reales`);
    for (const field of ['inputDtos', 'outputDtos']) {
      afirmar(Array.isArray(boundary[field]) && boundary[field].length, `DOC_ENDPOINT_DTOS: ${symbol.id}: declarar ${field}, o No aplica justificado`);
      for (const id of boundary[field]) {
        afirmar(id === 'No aplica' ? boundary.noDtoReason?.trim() : ids.get(id)?.kind === 'type', `DOC_ENDPOINT_DTOS: ${symbol.id}: ${id}: DTO inexistente/no justificado`);
        if (id !== 'No aplica') {
          const dto = ids.get(id);
          const directlyDeclared = (field === 'inputDtos' ? symbol.parameters : symbol.return + ' ' + symbol.attributes).includes(dto.type);
          if (!directlyDeclared) {
            const explanation = boundary[field === 'inputDtos' ? 'inputDtoReview' : 'outputDtoReview'];
            afirmar(explanation?.trim() && text.includes(explanation), `DOC_ENDPOINT_DTOS: ${symbol.id}: ${id}: DTO no visible en firma/atributos; requiere contraste explícito del cuerpo documentado`);
          }
        }
      }
    }
    afirmar(text.includes(boundary.authorizationReview) && text.includes(boundary.validationReview), `DOC_ENDPOINT_REVIEW: ${config.useCaseDocument}: ${symbol.id}: revisión no documentada`);
  }
}

/** Ejecuta validación local o exportación, con caché vinculada al contenido de todas las entradas. */
export function validarDocumentacionLocal({ configPath, repoMap = {}, reportPath, exportPath, refresh = false }) {
  configPath = path.resolve(configPath);
  reportPath ??= path.join(coordinator, 'Tools/jira-open/.opsxj/local-documentation', hash(configPath).slice(0, 20) + '.json');
  let input, fingerprint;
  try {
    input = prepararEntradas(configPath, repoMap);
    const currentHeads = input.repositories.map(r => {
      const git = spawnSync('git', ['-C', r.root, 'rev-parse', 'HEAD'], { encoding: 'utf8', windowsHide: true });
      return { repo: r.name, root: r.root, head: git.status === 0 ? git.stdout.trim() : 'No disponible: fuente sin repositorio Git' };
    });
    const sdk = ejecutar('dotnet', ['--version']).trim();
    const hashes = hashArchivos(input.files);
    fingerprint = hash(JSON.stringify({ sdk, node: process.version, hashes }));
    const sourceDigest = hash(JSON.stringify(input.repositories.flatMap(r => [...new Set([...r.sources, ...r.contextSources, ...r.references])].sort().map(file => ({
      repo: r.name, file, sha256: hashFuente(fs.readFileSync(resolverRuta(r.root, file)), file, input.config.sourceDigestLineEndings ?? 'exact')
    }))).sort((a, b) => (a.repo + '/' + a.file).localeCompare(b.repo + '/' + b.file))));
    afirmar(!path.resolve(reportPath).startsWith(input.docs + path.sep), 'DOC_REPORT_PATH: el reporte/cache debe estar fuera de la documentación revisada');
    if (!exportPath && !refresh && fs.existsSync(reportPath)) {
      const previous = leerJson(reportPath);
      if (previous.status === 'passed' && previous.fingerprint === fingerprint) return { ...previous, cached: true, currentHeads, reportPath };
    }
    const actual = inventariarFuentes(input.repositories);
    afirmar(actual.status === 'inventory', 'DOC_SOURCE: no se obtuvo inventario válido');
    if (exportPath) {
      const candidate = { status: 'inventory', sourceDigest, symbols: actual.symbols.map(s => ({ ...s, description: '' })) };
      fs.writeFileSync(exportPath, JSON.stringify(candidate, null, 2) + '\n');
      return { status: 'inventory', exported: exportPath, symbols: actual.symbols.length, note: 'Candidato para revisión; no es PASS documental.' };
    }
    const contract = validarSimbolos(input, actual.symbols);
    validarCasosUso(input, contract, actual.symbols, sourceDigest);
    validarRadiografia({ ...input, contract, symbols: actual.symbols, resolve: resolverRuta });
    afirmar(fs.existsSync(path.join(here, 'node_modules/mermaid/package.json')), 'DOC_DEPENDENCY: instalar dependencias locales con npm.cmd --prefix Tools/documentation-tests ci; no se instala automáticamente');
    // Reutilizar el parser y las convenciones existentes sin añadir tareas a CI.
    afirmar(input.config.contract === 'diagram-contract.json', 'DOC_CONFIG: contract debe ser diagram-contract.json para reutilizar el validador existente');
    ejecutar(process.execPath, [path.join(here, 'validate-diagrams.mjs'), input.docs]);
    afirmar(hash(JSON.stringify({ sdk, node: process.version, hashes: hashArchivos(input.files) })) === fingerprint, 'DOC_CONCURRENT_CHANGE: cambiaron entradas durante la validación');
    const report = { status: 'passed', reviewedAtUtc: new Date().toISOString(), fingerprint, sourceDigest, cached: false,
      command: 'npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath ' + configPath,
      currentHeads, scope: input.repositories.map(r => ({ repo: r.name, root: r.root, sources: r.sources, contextSources: r.contextSources })),
      exclusions: input.config.repositories.flatMap(r => (r.exclude ?? []).map(e => ({ repo: r.name, ...e }))),
      symbols: actual.symbols.length, diagrams: contract.diagrams.length, useCases: contract.useCases.length,
      findings: [], pending: [], hashes, limits: ['Correspondencia estructural del alcance explícito; no prueba fidelidad completa del comportamiento ni totalidad de casos de uso.'] };
    fs.mkdirSync(path.dirname(reportPath), { recursive: true }); fs.writeFileSync(reportPath, JSON.stringify(report, null, 2) + '\n');
    return { ...report, reportPath };
  } catch (error) {
    const report = { status: 'failed', reviewedAtUtc: new Date().toISOString(), fingerprint, cached: false, findings: [error.message], reportPath };
    fs.mkdirSync(path.dirname(reportPath), { recursive: true }); fs.writeFileSync(reportPath, JSON.stringify(report, null, 2) + '\n');
    return report;
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  try {
    const args = process.argv.slice(2), values = {};
    for (let i = 0; i < args.length; i++) {
      if (args[i] === '--refresh') { values.refresh = true; continue; }
      afirmar(['--config', '--repo-map', '--report', '--export'].includes(args[i]) && args[i + 1], `DOC_ARGUMENT: ${args[i]}: opción inválida/sin valor`);
      values[args[i].slice(2)] = args[++i];
    }
    afirmar(values.config, 'DOC_ARGUMENT: indicar --config <documentation-local.json>');
    const result = validarDocumentacionLocal({ configPath: values.config, repoMap: values['repo-map'] ? leerJson(values['repo-map']) : {},
      reportPath: values.report, exportPath: values.export, refresh: values.refresh });
    console.log(JSON.stringify(result, null, 2)); process.exitCode = result.status === 'failed' ? 1 : 0;
  } catch (error) { console.error(error.message); process.exitCode = 1; }
}
