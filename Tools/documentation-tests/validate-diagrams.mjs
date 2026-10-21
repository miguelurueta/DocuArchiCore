import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { JSDOM } from 'jsdom';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const docs = process.argv[2] ? path.resolve(process.argv[2]) : path.join(root, 'Docs/Email/Despacho/Core/SCRUM-244-controlador-correo');
const manifest = JSON.parse(fs.readFileSync(path.join(docs, 'diagram-contract.json'), 'utf8'));
const window = new JSDOM('').window;
globalThis.window = window;
globalThis.document = window.document;
const { default: mermaid } = await import('mermaid');
mermaid.initialize({ startOnLoad: false, securityLevel: 'strict' });
const errors = [];
for (const item of manifest.diagrams) {
  const file = path.join(docs, item.file);
  if (!fs.existsSync(file)) { errors.push(`${item.file}: archivo requerido ausente`); continue; }
  const text = fs.readFileSync(file, 'utf8');
  for (const symbolId of item.textSymbols ?? []) {
    const symbol = manifest.symbols.find(s => s.id === symbolId);
    if (!symbol || !text.includes(symbol.signature)) errors.push(`${item.file}: ${symbolId}: referencia textual ausente o inconsistente`);
  }
  const blocks = [...text.matchAll(/```mermaid\r?\n([\s\S]*?)```/g)];
  if (item.file.endsWith('.md') && blocks.length !== 1) errors.push(`${item.file}: se requiere exactamente un bloque Mermaid cerrado`);
  for (const [, block] of blocks) {
    try { await mermaid.parse(block); } catch (error) { errors.push(`${item.file}: sintaxis Mermaid inválida: ${error.message}`); }
    // This documented subset requires every declared node/participant/class/state to be classified.
    const definitions = item.kind === 'sequence' ? [...block.matchAll(/^\s*(?:participant|actor)\s+(\w+)\s+as\s+(.+)$/gm)]
      : item.kind === 'class' ? [...block.matchAll(/^\s*class\s+(\w+)\["(.+)"\]/gm)]
      : [...block.matchAll(/^\s*(\w+)\["(.+)"\]/gm)];
    const actual = new Map(definitions.map(m => [m[1], m[2]]));
    const expected = new Map(item.nodes.map(n => [n.id, n.label]));
    for (const [id, label] of actual) if (expected.get(id) !== label) errors.push(`${item.file}: ${id}: símbolo/etiqueta sin correspondencia en contrato`);
    for (const node of item.nodes) {
      if (actual.get(node.id) !== node.label) errors.push(`${item.file}: ${node.id}: declaración ausente o alterada`);
      if (!['code', 'external', 'concept'].includes(node.category) || !node.id.startsWith(node.category + '_')) errors.push(`${item.file}: ${node.id}: clasificación inválida`);
      if (node.category === 'code') {
        const symbol = manifest.symbols.find(s => s.id === node.symbol && s.kind === 'type');
        if (!symbol || node.label !== symbol.type.split('.').at(-1) + ' [code]') errors.push(`${item.file}: ${node.id}: referencia/etiqueta de código no inventariada`);
      }
    }
    // Every call label is an exact compiler-derived signature, attached to an owner participant.
    for (const call of item.calls ?? []) {
      const symbol = manifest.symbols.find(s => s.id === call.symbol);
      if (!symbol || !text.includes(call.line) || !call.line.endsWith(': ' + symbol.signature)) errors.push(`${item.file}: ${call.symbol}: llamada ausente o firma inconsistente`);
      const owner = item.nodes.find(n => n.id === call.owner);
      if (!owner || manifest.symbols.find(s => s.id === owner.symbol)?.type !== symbol?.type || !call.line.includes('>' + call.owner + ':')) errors.push(`${item.file}: ${call.symbol}: propietario de llamada incorrecto`);
    }
    const declared = new Set(actual.keys());
    for (const match of block.matchAll(/\b(?:code|external|concept)_\w+\b/g)) if (!declared.has(match[0])) errors.push(`${item.file}: ${match[0]}: nodo sin declaración`);
    if (item.kind === 'sequence') {
      for (const line of block.split('\n').filter(l => /^\s*\w+\s*(?:->>|-->>)/.test(l))) {
        if (!item.calls.some(c => c.line === line.trim()) && !/\[concept\]|\[external\]/.test(line)) errors.push(`${item.file}: mensaje sin clasificación ni firma: ${line.trim()}`);
      }
    }
  }
  // Mermaid's database gives structural node/participant IDs, including implicit nodes.
  for (const [, block] of blocks) {
    try {
      const diagram = await mermaid.mermaidAPI.getDiagramFromText(block);
      const db = diagram.db;
      let ids;
      if (item.kind === 'sequence') { const actors = db.getActors(); ids = actors instanceof Map ? [...actors.keys()] : Object.keys(actors); }
      else if (item.kind === 'class') { const classes = db.getClasses(); ids = classes instanceof Map ? [...classes.keys()] : Object.keys(classes); }
      else { const vertices = db.getVertices(); ids = vertices instanceof Map ? [...vertices.keys()] : Object.keys(vertices); }
      for (const id of ids) if (!item.nodes.some(n => n.id === id)) errors.push(`${item.file}: ${id}: símbolo implícito/sin clasificación en AST Mermaid`);
    } catch (error) { errors.push(`${item.file}: no se pudo inspeccionar AST Mermaid: ${error.message}`); }
  }
}
if (errors.length) { console.error(errors.join('\n')); process.exitCode = 1; }
else console.log(`PASS: ${manifest.diagrams.length} diagramas requeridos; sintaxis Mermaid y referencias clasificadas.`);
