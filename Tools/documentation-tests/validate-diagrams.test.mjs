import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { parseDocument } from 'yaml';

const here = path.dirname(fileURLToPath(import.meta.url));
const docs = path.resolve(here, '../../Docs/Email/Despacho/Core/SCRUM-244-controlador-correo');
test('sintaxis YAML de los workflows modificados', () => {
  for (const name of ['multirepo-backend-build.yml', 'reusable-multirepo-backend-build.yml']) {
    const doc = parseDocument(fs.readFileSync(path.resolve(here, '../../.github/workflows', name), 'utf8'), { uniqueKeys: true });
    assert.deepEqual(doc.errors.map(e => e.message), [], name);
    assert.ok(doc.toJS().jobs, `${name}: jobs ausentes`);
  }
});
const cases = [
  ['diagrama ausente', dir => fs.unlinkSync(path.join(dir, 'Diagramas/04-Clases.md')), /04-Clases.md: archivo requerido ausente/],
  ['sintaxis inválida', dir => {
    const file = path.join(dir, 'Diagramas/02-Secuencia.md');
    fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('sequenceDiagram', 'sequenceDiagram\nthis is invalid syntax'));
  }, /02-Secuencia.md: sintaxis Mermaid inválida/],
  ['clase inexistente', dir => {
    const file = path.join(dir, 'Diagramas/04-Clases.md');
    fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('ControladorCorreo [code]', 'ControladorInventado [code]'));
  }, /04-Clases.md: code_ControladorCorreo/],
  ['firma inconsistente', dir => {
    const file = path.join(dir, 'Diagramas/02-Secuencia.md');
    fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('request: SolicitudEnvioCorreoDto?', 'request: string'));
  }, /02-Secuencia.md: .*EnviarAsync.*firma inconsistente/],
  ['método en propietario incorrecto', dir => {
    const file = path.join(dir, 'diagram-contract.json');
    const manifest = JSON.parse(fs.readFileSync(file, 'utf8'));
    manifest.diagrams.find(d => d.kind === 'sequence').calls[0].owner = 'code_Service';
    fs.writeFileSync(file, JSON.stringify(manifest));
  }, /propietario de llamada incorrecto/],
  ['nodo implícito no inventariado', dir => {
    const file = path.join(dir, 'Diagramas/01-Casos-De-Uso.md');
    fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('flowchart TD', 'flowchart TD\n  FakeNode[ClaseInventada] --> code_Controller'));
  }, /FakeNode: símbolo implícito/]
];
for (const [name, mutate, expected] of cases) test(name, () => {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'scrum244-docs-'));
  try {
    fs.cpSync(docs, dir, { recursive: true });
    mutate(dir);
    const result = spawnSync(process.execPath, [path.join(here, 'validate-diagrams.mjs'), dir], { encoding: 'utf8', timeout: 30000 });
    assert.equal(result.status, 1, result.stderr);
    assert.match(result.stderr, expected);
  } finally { fs.rmSync(dir, { recursive: true, force: true }); }
});
