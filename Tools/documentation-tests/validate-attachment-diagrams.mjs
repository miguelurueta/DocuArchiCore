import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { JSDOM } from 'jsdom';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const docs = path.join(root, 'Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/Diagramas');
globalThis.window = new JSDOM('').window;
globalThis.document = window.document;
const { default: mermaid } = await import('mermaid');
mermaid.initialize({ startOnLoad: false, securityLevel: 'strict' });
for (const name of ['01-Casos-De-Uso.md', '02-Secuencia.md', '03-Estados.md', '04-Clases.md']) {
  const file = path.join(docs, name);
  const text = fs.readFileSync(file, 'utf8');
  const blocks = [...text.matchAll(/```mermaid\r?\n([\s\S]*?)```/g)];
  if (blocks.length !== 1) throw new Error(`${name}: expected one Mermaid diagram`);
  await mermaid.parse(blocks[0][1]);
}
console.log('SCRUM-246 attachments: four required diagrams parsed; syntax validation only, not behavioral certification.');
