import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { JSDOM } from 'jsdom';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const docs = process.argv[2] || path.join(root, 'Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono');
const required = ['01-Casos-De-Uso.md', '02-Secuencia.md', '03-Estados.md', '04-Clases.md', '05-Flujo-Tecnico.txt'];
const symbols = JSON.parse(fs.readFileSync(path.join(docs, 'worker-symbols.json'), 'utf8'));
const contract = JSON.parse(fs.readFileSync(path.join(docs, 'worker-diagrams.json'), 'utf8'));
globalThis.window = new JSDOM('').window;
globalThis.document = window.document;
const { default: mermaid } = await import('mermaid');
mermaid.initialize({ startOnLoad: false, securityLevel: 'strict' });
const errors = [];
for (const name of required) {
  const item = contract.find(x => x.file === name);
  const file = path.join(docs, 'Diagramas', name);
  if (!item || !fs.existsSync(file)) { errors.push(`${name}: archivo/inventario requerido ausente`); continue; }
  const text = fs.readFileSync(file, 'utf8');
  for (const ref of item.references) {
    if (!symbols.some(s => s.owner === ref.owner && s.signature === ref.signature && s.kind === ref.kind))
      errors.push(`${name}: ${ref.owner}: simbolo/firma/propietario inexistente: ${ref.signature}`);
    if (!text.includes(ref.signature)) errors.push(`${name}: ${ref.owner}: firma no documentada: ${ref.signature}`);
  }
  if (name.endsWith('.txt')) {
    for (const marker of ['[HTTP]', '[ASYNC]', '[DECISION]', '[CODE]', '[EXTERNAL]', '[CONCEPT]', '->'])
      if (!text.includes(marker)) errors.push(`${name}: elemento textual ausente: ${marker}`);
    continue;
  }
  const blocks = [...text.matchAll(/```mermaid\r?\n([\s\S]*?)```/g)];
  if (blocks.length !== 1) { errors.push(`${name}: se requiere un bloque Mermaid`); continue; }
  try { await mermaid.parse(blocks[0][1]); }
  catch { errors.push(`${name}: sintaxis Mermaid invalida`); }
}
if (errors.length) { console.error(errors.join('\n')); process.exitCode = 1; }
else console.log('SCRUM-246: five required diagrams, Mermaid syntax and structured symbol references verified; text boxes are not Mermaid.');
