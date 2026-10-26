import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const docs = path.resolve(here, '../../Docs/GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario');
const cases = [
  ['diagrama requerido ausente', dir => fs.unlinkSync(path.join(dir, 'Diagramas/06-Composicion.md')), /06-Composicion.md: archivo requerido ausente/],
  ['sintaxis Mermaid inválida', dir => {
    const file = path.join(dir, 'Diagramas/02-Secuencia.md');
    fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('sequenceDiagram', 'sequenceDiagram\nthis is invalid syntax'));
  }, /02-Secuencia.md: sintaxis Mermaid inválida/],
  ['parámetro inconsistente', dir => {
    const file = path.join(dir, 'Diagramas/02-Secuencia.md');
    fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('respuestaId: long', 'respuestaId: string'));
  }, /02-Secuencia.md: .*Preparar.*firma inconsistente/],
  ['propietario de llamada incorrecto', dir => {
    const file = path.join(dir, 'diagram-contract.json');
    const manifest = JSON.parse(fs.readFileSync(file, 'utf8'));
    manifest.diagrams.find(d => d.kind === 'sequence').calls[0].owner = 'code_PreparacionRespuestaService';
    fs.writeFileSync(file, JSON.stringify(manifest));
  }, /propietario de llamada incorrecto/],
  ['símbolo sin clasificación', dir => {
    const file = path.join(dir, 'Diagramas/01-Casos-De-Uso.md');
    fs.writeFileSync(file, fs.readFileSync(file, 'utf8').replace('flowchart TD', 'flowchart TD\n  FakeNode[ClaseInventada] --> code_PreparacionRespuestaController'));
  }, /FakeNode: símbolo implícito/]
];
for (const [name, mutate, expected] of cases) test('SCRUM-472 rechaza ' + name, () => {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'scrum472-docs-'));
  try {
    fs.cpSync(docs, dir, { recursive: true });
    mutate(dir);
    const result = spawnSync(process.execPath, [path.join(here, 'validate-diagrams.mjs'), dir], { encoding: 'utf8', timeout: 30000 });
    assert.equal(result.status, 1, result.stderr);
    assert.match(result.stderr, expected);
  } finally { fs.rmSync(dir, { recursive: true, force: true }); }
});
