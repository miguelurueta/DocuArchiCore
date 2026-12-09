import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const validator = fileURLToPath(new URL('./validate-diagrams.mjs', import.meta.url));
const states = [
  { id: 'concept_recibida', category: 'concept', label: 'Recibida [concept]', reason: 'Estado contractual de una petición.' },
  { id: 'concept_resuelta', category: 'concept', label: 'Resuelta [concept]', reason: 'Resultado contractual, no un tipo C#.' },
];
const diagram = 'stateDiagram-v2\nstate "Recibida [concept]" as concept_recibida\nstate "Resuelta [concept]" as concept_resuelta\n[*] --> concept_recibida\nconcept_recibida --> concept_resuelta\nconcept_resuelta --> [*]';

function comprobarDiagramaEstados(block, nodes = states) {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'doc-state-'));
  try {
    fs.writeFileSync(path.join(dir, 'estado.md'), '```mermaid\n' + block + '\n```\n');
    fs.writeFileSync(path.join(dir, 'diagram-contract.json'), JSON.stringify({ symbols: [], relations: [],
      diagrams: [{ file: 'estado.md', kind: 'state', nodes, calls: [] }] }));
    return spawnSync(process.execPath, [validator, dir], { encoding: 'utf8', windowsHide: true });
  } finally {
    // Se elimina solamente el directorio temporal único creado en esta función.
    if (!path.resolve(dir).startsWith(path.resolve(os.tmpdir()) + path.sep)) throw Error('TEMP_SCOPE');
    fs.rmSync(dir, { recursive: true, force: true });
  }
}
test('stateDiagram-v2 valida estados explícitos y pseudoestados inicial/final', () => {
  const r = comprobarDiagramaEstados(diagram); assert.equal(r.status, 0, r.stderr);
});
test('un estado implícito en una transición no elude el inventario', () => {
  const r = comprobarDiagramaEstados(diagram + '\nconcept_recibida --> concept_oculta');
  assert.notEqual(r.status, 0); assert.match(r.stderr, /concept_oculta.*(?:declaración|declarado|clasificación)/);
});
test('la etiqueta de un estado debe coincidir con el contrato', () => {
  const r = comprobarDiagramaEstados(diagram.replace('Recibida [concept]', 'Otra [concept]'));
  assert.notEqual(r.status, 0); assert.match(r.stderr, /concept_recibida.*(?:etiqueta|alterada)/);
});
test('un estado de código no inventariado se rechaza', () => {
  const r = comprobarDiagramaEstados(diagram + '\nstate "NoExiste [code]" as code_falsa', [...states,
    { id: 'code_falsa', category: 'code', label: 'NoExiste [code]', symbol: 'Api|T:NoExiste' }]);
  assert.notEqual(r.status, 0); assert.match(r.stderr, /code_falsa.*(?:código|inventariada)/);
});
