import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { JSDOM } from 'jsdom';

export const requiredDiagrams = Object.freeze([
  '01-Casos-De-Uso.md', '02-Secuencia.md', '03-Estados.md', '04-Clases.md',
  '05-Flujo-Tecnico.txt', '06-Secuencia-HTTP.md', '07-Secuencia-Adjuntos.md',
  '08-Secuencia-Recuperacion.md', '09-Componentes.md',
]);
const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
export async function validateEmailArchitecture(docs) {
  const errors = [];
  const fail = (file, symbol, reason) => errors.push(`${file}: ${symbol}: ${reason}`);
  const inventory = JSON.parse(fs.readFileSync(path.join(docs, 'email-source-inventory.json'), 'utf8'));
  const manifest = JSON.parse(fs.readFileSync(path.join(docs, 'email-diagrams.json'), 'utf8'));
  const symbols = new Map(inventory.symbols.map(s => [s.identity, s]));
  globalThis.window ??= new JSDOM('').window;
  globalThis.document ??= window.document;
  const { default: mermaid } = await import('mermaid');
  mermaid.initialize({ startOnLoad: false, securityLevel: 'strict' });
  for (const file of requiredDiagrams) {
    const spec = manifest.diagrams.find(d => d.file === file);
    const target = path.join(docs, 'Diagramas', file);
    if (!spec || !fs.existsSync(target)) { fail(file, '<diagram>', 'required diagram or manifest entry missing'); continue; }
    const text = fs.readFileSync(target, 'utf8');
    const bindings = new Map();
    for (const n of spec.nodes) {
      if (bindings.has(n.id)) fail(file, n.id, 'duplicate participant/node');
      bindings.set(n.id, n);
      if (!['code', 'external', 'concept'].includes(n.category) || !n.id.startsWith(n.category + '_')) fail(file, n.id, 'invalid category convention');
      if (n.category === 'code') {
        const s = symbols.get(n.symbol);
        if (!s || !['class', 'interface', 'struct', 'enum', 'delegate'].includes(s.kind)) fail(file, n.id, 'code type absent from semantic inventory');
        else if (s.owner !== n.owner || !text.includes(s.owner)) fail(file, n.id, 'wrong type owner or missing traceability');
      } else if (n.symbol || n.owner) fail(file, n.id, 'only code nodes may reference source symbols');
      if (!text.includes(`[${n.category.toUpperCase()}]`)) fail(file, n.id, 'category label missing');
    }
    for (const ref of spec.references) {
      const s = symbols.get(ref.identity);
      if (!s || s.owner !== ref.owner || s.signature !== ref.signature || s.file !== ref.file || s.repo !== ref.repo)
        fail(file, ref.identity, 'source file, class/interface owner, overload, parameters or return mismatch');
      if (!text.includes(ref.signature) || !text.includes(ref.file)) fail(file, ref.identity, 'signature or relative source path not documented');
    }
    for (const call of spec.calls) {
      const s = symbols.get(call.symbol); const to = bindings.get(call.to);
      if (!s || !['method', 'function'].includes(s.kind) || to?.owner !== s.owner) fail(file, call.symbol, 'method does not belong to receiver');
      if (!text.split(/\r?\n/).some(l => l.trim() === call.line.trim()) || (s && !call.line.includes(s.signature)))
        fail(file, call.symbol, 'call signature absent or changed');
    }
    if (file.endsWith('.txt')) {
      for (const marker of ['[HTTP]', '[ASYNC]', '[DECISION]', '[CODE]', '[EXTERNAL]', '[CONCEPT]'])
        if (!text.includes(marker)) fail(file, marker, 'required textual convention missing');
      continue;
    }
    const blocks = [...text.matchAll(/```mermaid\r?\n([\s\S]*?)```/g)];
    if (blocks.length !== 1) { fail(file, '<syntax>', 'exactly one Mermaid diagram required'); continue; }
    try {
      const diagram = await mermaid.mermaidAPI.getDiagramFromText(blocks[0][1]);
      const db = diagram.db;
      const nodes = spec.kind === 'sequence' ? db.getActors() : spec.kind === 'class' ? db.getClasses()
        : spec.kind === 'state' ? db.getStates() : db.getVertices();
      for (const [id] of nodes) {
        if (spec.kind === 'state' && !/^(code|external|concept)_/.test(id) && (id.endsWith('_start') || id.endsWith('_end') || id === 'root')) continue; // Mermaid pseudo states only.
        if (!bindings.has(id)) fail(file, id, 'diagram node is unbound; code cannot bypass semantic resolution');
      }
      for (const n of spec.nodes) {
        if (!nodes.has(n.id)) fail(file, n.id, 'declared binding absent from parsed diagram');
        // The visible label itself must carry the category and exact owner for CODE.
        const declaration = blocks[0][1].split('\n').find(l => new RegExp(`(?:^|\\s)${n.id}(?:\\s|\\[)`).test(l) && l.includes(`[${n.category.toUpperCase()}]`));
        const stateDeclaration = spec.kind === 'state' && blocks[0][1].split('\n').find(l => l.includes(`as ${n.id}`) && l.includes(`[${n.category.toUpperCase()}]`));
        if (!declaration && !stateDeclaration) fail(file, n.id, 'visible category declaration missing');
        if (n.category === 'code' && declaration && !declaration.includes(n.owner)) fail(file, n.id, 'visible code class differs from binding');
      }
      if (spec.kind === 'class') {
        for (const [id, parsed] of nodes) {
          const owner = bindings.get(id)?.owner;
          for (const member of [...parsed.methods, ...parsed.members]) {
            const signature = member.id.replace(/^[+#~-]/, '').trim();
            if (!spec.references.some(r => r.owner === owner && r.signature === signature))
              fail(file, `${owner}.${signature}`, 'class member has no exact semantic reference; use the inventory signature');
          }
        }
      }
      if (spec.kind === 'sequence') {
        for (const message of db.getMessages()) {
          if (!message.from || !message.to || typeof message.message !== 'string') continue;
          // Dashed arrows are returns. Calls to CODE need an exact bound method;
          // notes/guards are Mermaid control records and do not enter this branch.
          const lines = blocks[0][1].split('\n');
          const isCall = lines.some(l => l.trim().startsWith(message.from + '->>' + message.to + ':') && l.includes(message.message));
          if (isCall && bindings.get(message.to)?.category === 'code') {
            if (!spec.calls.some(c => c.from === message.from && c.to === message.to && c.line.endsWith(': ' + message.message)))
              fail(file, message.to, 'unbound code call; exact method and signature required');
          }
        }
      }
    } catch (error) { fail(file, '<syntax>', `invalid Mermaid syntax or unsupported diagram structure: ${String(error.message).split('\n')[0]}`); }
  }
  for (const d of manifest.diagrams) if (!requiredDiagrams.includes(d.file)) fail(d.file, '<manifest>', 'unexpected diagram; update explicit required inventory');
  for (const rel of manifest.relations) {
    const from = inventory.symbols.find(s => s.owner === rel.from && ['class', 'interface'].includes(s.kind));
    if (!from?.dependencies.includes(rel.to)) fail('email-diagrams.json', `${rel.from} -> ${rel.to}`, 'interface/base relationship absent from semantic type');
  }
  return errors;
}
if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  try {
    const errors = await validateEmailArchitecture(process.argv[2] || path.join(root, 'Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono'));
    if (errors.length) { console.error(errors.join('\n')); process.exitCode = 1; }
    else console.log(`Email: ${requiredDiagrams.length} required diagrams; Mermaid AST, participants, exact overloads, signatures and traceability verified. Behavioral fidelity requires manual review.`);
  } catch (error) { console.error(`email-diagrams.json: <contract>: ${error.message}`); process.exitCode = 1; }
}
