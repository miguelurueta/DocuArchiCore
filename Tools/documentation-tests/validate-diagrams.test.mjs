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

const scrum245Docs = path.resolve(here, '../../Docs/Email/Despacho/Core/SCRUM-245-mensaje-cola');
const scrum245Cases = [
  ['esquema de texto ausente', dir => fs.unlinkSync(path.join(dir, 'Diagramas/05-Flujo-Tecnico-Completo.txt')), /05-Flujo-Tecnico-Completo.txt: archivo requerido ausente/],
  ['firma del esquema textual alterada', dir => {
    mutateFile(dir, 'Diagramas/05-Flujo-Tecnico-Completo.txt', s => s.replace('EnviarAsync(request: SolicitudEnvioCorreoDto?, ct: CancellationToken)', 'EnviarAsync(request: string, ct: CancellationToken)'));
  }, /05-Flujo-Tecnico-Completo.txt: .*EnviarAsync.*referencia textual ausente o inconsistente/],
  ['archivo requerido ausente', dir => fs.unlinkSync(path.join(dir, 'Diagramas/06-Recuperacion.md')), /06-Recuperacion.md: archivo requerido ausente/],
  ['archivo y entrada del inventario ausentes', dir => {
    fs.unlinkSync(path.join(dir, 'Diagramas/07-Proveedores.md'));
    mutateManifest(dir, m => { m.diagrams = m.diagrams.filter(d => d.file !== 'Diagramas/07-Proveedores.md'); });
  }, /07-Proveedores.md: diagrama requerido ausente del inventario/],
  ['sintaxis Mermaid invalida', dir => {
    mutateFile(dir, 'Diagramas/06-Recuperacion.md', s => s.replace('sequenceDiagram', 'sequenceDiagram\nthis is invalid syntax'));
  }, /06-Recuperacion.md: sintaxis Mermaid inv/],
  ['clase inventada', dir => {
    mutateFile(dir, 'Diagramas/04-Clases.md', s => s.replace('ProcesadorMensajeCorreo [code]', 'ProcesadorInventado [code]'));
  }, /04-Clases.md: code_ProcesadorMensajeCorreo/],
  ['parametro inconsistente', dir => {
    mutateFile(dir, 'Diagramas/06-Recuperacion.md', s => s.replace('RecuperarAsync(defaultDbAlias: string, ct: CancellationToken): Task<int>', 'RecuperarAsync(defaultDbAlias: int, ct: CancellationToken): Task<int>'));
  }, /06-Recuperacion.md: .*RecuperarAsync.*firma inconsistente/],
  ['retorno inconsistente', dir => {
    mutateFile(dir, 'Diagramas/07-Proveedores.md', s => s.replace('SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>', 'SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<bool>'));
  }, /07-Proveedores.md: .*SendAsync.*firma inconsistente/],
  ['propietario incorrecto', dir => {
    mutateManifest(dir, m => { m.diagrams.find(d => d.file === 'Diagramas/06-Recuperacion.md').calls[0].owner = 'code_IRepositorioCorreo'; });
  }, /propietario de llamada incorrecto/],
  ['relacion de clases inventada', dir => {
    mutateFile(dir, 'Diagramas/04-Clases.md', s => s.replace('classDiagram', 'classDiagram\ncode_ProcesadorMensajeCorreo --> code_ControladorCorreo'));
  }, /relacion no inventariada/],
  ['actor de codigo no declarado', dir => {
    mutateFile(dir, 'Diagramas/01-Casos-De-Uso.md', s => s.replace('flowchart TD', 'flowchart TD\nFakeType[Inventado] --> code_ControladorCorreo'));
  }, /FakeType: s/]
];
function mutateManifest(dir, mutate) {
  const file = path.join(dir, 'diagram-contract.json');
  const manifest = JSON.parse(fs.readFileSync(file, 'utf8'));
  mutate(manifest);
  fs.writeFileSync(file, JSON.stringify(manifest));
}
function mutateFile(dir, relative, mutate) {
  const file = path.join(dir, relative);
  fs.writeFileSync(file, mutate(fs.readFileSync(file, 'utf8')));
}
for (const [name, mutate, expected] of scrum245Cases) test('SCRUM-245 rechaza: ' + name, () => {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'scrum245-docs-'));
  try {
    // Only copy the documentation contract and diagrams, never credentials or runtime fixtures.
    fs.mkdirSync(path.join(dir, 'Diagramas'));
    fs.copyFileSync(path.join(scrum245Docs, 'diagram-contract.json'), path.join(dir, 'diagram-contract.json'));
    for (const file of fs.readdirSync(path.join(scrum245Docs, 'Diagramas')))
      fs.copyFileSync(path.join(scrum245Docs, 'Diagramas', file), path.join(dir, 'Diagramas', file));
    mutate(dir);
    const result = spawnSync(process.execPath, [path.join(here, 'validate-diagrams.mjs'), dir], { encoding: 'utf8', timeout: 30000 });
    assert.equal(result.status, 1, result.stderr);
    assert.match(result.stderr, expected);
  } finally { fs.rmSync(dir, { recursive: true, force: true }); }
});
