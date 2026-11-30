// Comprobación documental local, sin modificar archivos ni ejecutar APIs/SQL.
const fs = require('node:fs');
const path = require('node:path');
const base = path.resolve(__dirname, '..');
const read = file => fs.readFileSync(path.join(base, file), 'utf8');
const contract = JSON.parse(read('diagram-contract.json'));
const problems = [];
const checks = { jsonExamples: 0, endpointResponseExamples: 0, functionSheets: 0, localLinks: 0 };
const files = [];
function walk(directory) {
  for (const entry of fs.readdirSync(directory, { withFileTypes: true })) {
    const file = path.join(directory, entry.name);
    if (entry.isDirectory()) walk(file);
    else files.push(file);
  }
}
walk(base);
const api = read('05-Contratos-Api.md');
for (const match of api.matchAll(/```json\n([\s\S]*?)\n```/g)) {
  try { JSON.parse(match[1]); checks.jsonExamples++; }
  catch { problems.push('JSON ilustrativo inválido en05.'); }
}
function verifyDto(type, value, location) {
  const properties = contract.symbols.filter(symbol => symbol.kind === 'property' && symbol.type === type);
  const expected = properties.map(property => property.jsonName).sort();
  const actual = value && typeof value === 'object' ? Object.keys(value).sort() : [];
  if (JSON.stringify(expected) !== JSON.stringify(actual)) {
    problems.push(location + ': nombres de campo distintos de ' + type);
    return;
  }
  for (const property of properties) {
    const nested = /IReadOnlyList<([^>]+)>/.exec(property.return);
    if (!nested) continue;
    const values = value[property.jsonName];
    if (!Array.isArray(values)) problems.push(location + '.' + property.jsonName + ': no es array');
    else for (const item of values) verifyDto(nested[1], item, location + '.' + property.jsonName);
  }
}
const sections = api.split(/^### \d{2}\. /m).slice(1);
if (sections.length !== 11) problems.push('Se requieren once contratos de endpoint.');
for (const section of sections) {
  const action = /StorageProcessingController\.(\w+)/.exec(section)?.[1];
  const symbol = contract.symbols.find(item => item.repo === 'DocuArchi.Api' && item.name === action && item.endpoint !== 'No aplica');
  const outputType = /AppResponses<([^>]+)>/.exec(symbol?.return ?? '')?.[1];
  const example = /Data de respuesta success:\s*```json\n([\s\S]*?)\n```/.exec(section)?.[1];
  if (!outputType || !example) problems.push('Contrato sin action/DTO/ejemplo reconocible: ' + action);
  else { verifyDto(outputType, JSON.parse(example), action); checks.endpointResponseExamples++; }
}
// Los documentos individuales deben cubrir una vez cada verbo/ruta real.
const integrationIndexPath = path.join(base, 'Integracion', 'indice-endpoints.json');
if (fs.existsSync(integrationIndexPath)) {
  const index = JSON.parse(fs.readFileSync(integrationIndexPath, 'utf8'));
  const endpoints = contract.symbols.filter(symbol => symbol.repo === 'DocuArchi.Api' && symbol.endpoint !== 'No aplica');
  const seen = new Set();
  checks.individualIntegrationDocuments = 0;
  checks.integrationJsonExamples = 0;
  for (const entry of index.endpoints) {
    const symbol = endpoints.find(item => item.id === entry.symbol);
    const canonical = symbol?.endpoint.split(' | ')[0].replace(/:long(?=\})/g, '');
    if (!symbol || entry.endpoint !== canonical || seen.has(entry.symbol)) {
      problems.push('Índice de integración: endpoint ausente, duplicado o inconsistente: ' + entry.endpoint);
      continue;
    }
    seen.add(entry.symbol);
    const file = path.join(base, 'Integracion', entry.file);
    if (!fs.existsSync(file)) { problems.push('Falta documento de integración ' + entry.file); continue; }
    const text = fs.readFileSync(file, 'utf8');
    if (!text.includes('**Endpoint:** `' + canonical + '`') || !text.includes(symbol.signature)) problems.push(entry.file + ': ruta/firma inconsistente');
    for (let n = 1; n <= 15; n++) if (!new RegExp('^## ' + n + '\\. ', 'm').test(text)) problems.push(entry.file + ': falta sección ' + n);
    const schema = /AppResponses<([^>]+)>/.exec(symbol.return)?.[1];
    const json = [...text.matchAll(/```json\n([\s\S]*?)\n```/g)].map(match => {
      try { checks.integrationJsonExamples++; return JSON.parse(match[1]); }
      catch { problems.push(entry.file + ': JSON inválido'); return null; }
    }).filter(Boolean);
    if (!json.some(value => value.success === true) || !json.some(value => value.success === false)) problems.push(entry.file + ': falta éxito/error completo');
    for (const value of json) {
      if (value.success === true && schema) verifyDto(schema, value.data, entry.file);
      if (!value.meta?.RequestId || !Array.isArray(value.errors)) problems.push(entry.file + ': envelope incompleto');
      if (value.success === false && !value.errors.some(error => error.Code && error.UserMessage)) problems.push(entry.file + ': error funcional incompleto');
    }
    const inputType = entry.inputDto;
    const inputFields = inputType ? new Set(contract.symbols.filter(item => item.kind === 'property' && item.type === inputType).map(item => item.jsonName)) : new Set();
    const http = /```http\n([\s\S]*?)\n```/.exec(text)?.[1];
    if (!http) problems.push(entry.file + ': falta request HTTP');
    else if (http.includes('\n{')) {
      const body = JSON.parse(http.slice(http.indexOf('\n{') + 1));
      for (const key of Object.keys(body)) if (!inputFields.has(key)) problems.push(entry.file + ': campo de body ajeno al DTO: ' + key);
      for (const property of contract.symbols.filter(item => item.kind === 'property' && item.type === inputType && /RequiredAttribute/.test(item.attributes))) if (!(property.jsonName in body)) problems.push(entry.file + ': falta campo obligatorio ' + property.jsonName);
    }
    checks.individualIntegrationDocuments++;
  }
  if (seen.size !== endpoints.length || seen.size !== 11) problems.push('La integración debe cubrir exactamente las once rutas.');
}
const diagramIndexPath = path.join(base, 'Integracion', 'Diagramas', 'indice-diagramas.json');
if (fs.existsSync(diagramIndexPath)) {
  const matrix = JSON.parse(fs.readFileSync(diagramIndexPath, 'utf8'));
  const expectedViews = ['use_case', 'sequence', 'states', 'class'];
  const formats = { use_case: 'flowchart', sequence: 'sequence', states: 'flowchart', class: 'class' };
  const config = JSON.parse(read('documentation-local.json'));
  const endpointIndex = JSON.parse(fs.readFileSync(integrationIndexPath, 'utf8'));
  const seen = new Set();
  checks.endpointsWithDiagrams = 0;
  checks.individualEndpointDiagrams = 0;
  for (const entry of matrix.endpoints) {
    const source = endpointIndex.endpoints.find(item => item.symbol === entry.symbol && item.endpoint === entry.endpoint);
    if (!source || seen.has(entry.symbol)) { problems.push('Diagramas: endpoint duplicado o desconocido ' + entry.endpoint); continue; }
    seen.add(entry.symbol);
    const kinds = entry.diagrams.map(diagram => diagram.kind).sort();
    if (JSON.stringify(kinds) !== JSON.stringify([...expectedViews].sort())) problems.push(entry.endpoint + ': requiere las cuatro vistas propias');
    const integration = read(entry.document);
    for (const diagram of entry.diagrams) {
      const fullPath = path.join(base, diagram.file);
      const manifest = contract.diagrams.find(item => item.file === diagram.file);
      if (!fs.existsSync(fullPath) || manifest?.kind !== formats[diagram.kind] || !config.requiredDiagrams.includes(diagram.file)) {
        problems.push(diagram.file + ': falta archivo/contrato/requerimiento independiente');
        continue;
      }
      const content = fs.readFileSync(fullPath, 'utf8');
      if (!content.includes(entry.endpoint)) problems.push(diagram.file + ': falta identificación del endpoint');
      if ([...content.matchAll(/```mermaid\r?\n/g)].length !== 1) problems.push(diagram.file + ': requiere un Mermaid propio');
      const reference = path.relative(path.join(base, 'Integracion'), fullPath).replaceAll('\\', '/');
      if (!integration.includes('](' + reference + ')')) problems.push(entry.document + ': diagrama sin enlace individual ' + diagram.file);
      checks.individualEndpointDiagrams++;
    }
    checks.endpointsWithDiagrams++;
  }
  if (checks.endpointsWithDiagrams !== 11 || checks.individualEndpointDiagrams !== 44) problems.push('Se requieren44 diagramas distribuidos en11 endpoints.');
}
for (const file of files.filter(item => item.endsWith('.md'))) {
  const text = fs.readFileSync(file, 'utf8');
  if (path.dirname(file) === path.join(base, 'Funciones') && path.basename(file) !== 'README.md') {
    for (const section of text.split(/^## /m).slice(1)) {
      checks.functionSheets++;
      for (const key of ['Namespace', 'Firma exacta', 'Responsabilidad', 'Validaciones y comportamiento', 'Parámetros', 'Retorno', 'Errores/excepciones', 'Dependencias', 'Observabilidad', 'Pruebas que lo cubren', 'Compatibilidad']) {
        if (!section.includes('**' + key + ':**')) problems.push(path.basename(file) + ': falta ' + key);
      }
      const signature = /```text\n([\s\S]*?)\n```/.exec(section)?.[1];
      if (!contract.symbols.some(symbol => symbol.signature === signature)) problems.push(path.basename(file) + ': firma no inventariada');
    }
  }
  for (const match of text.matchAll(/\[[^\]]*\]\(([^)]+)\)/g)) {
    const target = match[1].replace(/^<|>$/g, '').split('#')[0];
    if (!target || /^[a-z]+:\/\//i.test(target)) continue;
    checks.localLinks++;
    if (!fs.existsSync(path.resolve(path.dirname(file), decodeURI(target)))) problems.push(path.relative(base, file) + ': enlace roto ' + target);
  }
}
if (checks.functionSheets !== 126) problems.push('Se esperaban126 fichas; observadas ' + checks.functionSheets);
const result = {
  status: problems.length ? 'failed' : 'passed',
  checkedAtUtc: new Date().toISOString(),
  checks, problems,
  limits: ['Comprueba ejemplos, firmas, presencia de secciones y destinos de enlaces, sin validar anchors.', 'No ejecuta HTTP, SQL, extracción, pruebas UI ni acredita comportamiento de todas las ramas.', 'Complementa DOC local y revisión manual; no sustituye ninguno de los dos.']
};
process.stdout.write(JSON.stringify(result, null, 2) + '\n');
process.exitCode = problems.length ? 1 : 0;
