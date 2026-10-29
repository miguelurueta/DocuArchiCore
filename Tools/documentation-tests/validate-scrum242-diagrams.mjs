import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { JSDOM } from 'jsdom';

const here = path.dirname(fileURLToPath(import.meta.url));
const docs = process.argv[2] ? path.resolve(process.argv[2]) : path.resolve(here, '../../Docs/Email/Despacho/Core/SCRUM-242-servicio-despacho-correo');
// Explicit inventory: absence cannot pass merely because a directory scan finds fewer files.
const required = ['01-Casos-De-Uso.md', '02-Secuencia.md', '03-Estados.md', '04-Clases.md'];
const window = new JSDOM('').window;
globalThis.window = window;
globalThis.document = window.document;
const { default: mermaid } = await import('mermaid');
mermaid.initialize({ startOnLoad: false, securityLevel: 'strict' });
const errors = [];
for (const name of required) {
  const file = path.join(docs, 'Diagramas', name);
  if (!fs.existsSync(file)) { errors.push(`${name}: required diagram missing`); continue; }
  const text = fs.readFileSync(file, 'utf8');
  const blocks = [...text.matchAll(/```mermaid\s*\r?\n([\s\S]*?)```/g)];
  if (blocks.length !== 1) { errors.push(`${name}: exactly one closed Mermaid block required`); continue; }
  try { await mermaid.parse(blocks[0][1]); }
  catch (error) { errors.push(`${name}: invalid Mermaid syntax: ${error.message}`); }
}
if (errors.length) { console.error(errors.join('\n')); process.exitCode = 1; }
else console.log('PASS SCRUM-242: four required diagrams parsed by Mermaid; compiled references are checked by DocumentationDiagramsContractTests.');
