import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import { fileURLToPath } from 'node:url';
import { requiredDiagrams, validateEmailArchitecture } from './validate-email-architecture.mjs';

const original = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono');
test('Email architecture accepts the reviewed documentation', async () => {
  assert.deepEqual(await validateEmailArchitecture(original), []);
});
for (const defect of ['missing', 'missing-inventory-and-file', 'syntax', 'type', 'owner', 'parameters', 'return', 'overload', 'unbound-node', 'unbound-call', 'unbound-class-method', 'external-code-disguise', 'relation']) {
  test(`Email architecture rejects ${defect} with file and reason`, async () => {
    const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'email-architecture-'));
    try {
      fs.mkdirSync(path.join(tmp, 'Diagramas'));
      for (const f of requiredDiagrams) fs.copyFileSync(path.join(original, 'Diagramas', f), path.join(tmp, 'Diagramas', f));
      for (const f of ['email-diagrams.json', 'email-source-inventory.json']) fs.copyFileSync(path.join(original, f), path.join(tmp, f));
      const manifestPath = path.join(tmp, 'email-diagrams.json');
      const manifest = JSON.parse(fs.readFileSync(manifestPath, 'utf8'));
      const spec = manifest.diagrams.find(d => d.file === '06-Secuencia-HTTP.md');
      const target = path.join(tmp, 'Diagramas', spec.file);
      let text = fs.readFileSync(target, 'utf8');
      const reference = spec.references.find(r => r.signature.startsWith('SolicitarEnvioAsync('));
      if (defect.startsWith('missing')) {
        fs.unlinkSync(target);
        if (defect === 'missing-inventory-and-file') manifest.diagrams = manifest.diagrams.filter(d => d !== spec);
      } else if (defect === 'syntax') text = text.replace('sequenceDiagram', 'notMermaid');
      else if (defect === 'type') spec.nodes.find(n => n.category === 'code').symbol = 'T:Missing.Type';
      else if (defect === 'owner') reference.owner = 'Missing.Owner';
      else if (defect === 'parameters') reference.signature = reference.signature.replace('idEmpresa: int', 'idEmpresa: long');
      else if (defect === 'return') reference.signature += '?';
      else if (defect === 'overload') reference.identity += '(System.Int64)';
      else if (defect === 'unbound-node') text = text.replace('sequenceDiagram', 'sequenceDiagram\n  participant Unregistered as FabricatedClass');
      else if (defect === 'unbound-call') text = text.replace('sequenceDiagram', 'sequenceDiagram\n  code_controller->>code_service: FabricatedAsync(value: int): void');
      else if (defect === 'unbound-class-method') {
        const classFile = path.join(tmp, 'Diagramas/04-Clases.md');
        fs.writeFileSync(classFile, fs.readFileSync(classFile, 'utf8').replace('classDiagram', 'classDiagram\n  code_ServicioDespachoCorreo : +FabricatedAsync()'));
      }
      else if (defect === 'external-code-disguise') spec.nodes.find(n => n.category === 'code').category = 'external';
      else if (defect === 'relation') manifest.relations[0].to = 'Missing.Interface';
      if (!defect.startsWith('missing')) fs.writeFileSync(target, text);
      fs.writeFileSync(manifestPath, JSON.stringify(manifest));
      const errors = await validateEmailArchitecture(tmp);
      assert.ok(errors.length > 0, `${defect} was silently accepted`);
      assert.ok(errors.some(e => e.includes(defect === 'relation' ? 'email-diagrams.json' : defect === 'unbound-class-method' ? '04-Clases.md' : '06-Secuencia-HTTP.md')), errors.join('\n'));
    } finally { fs.rmSync(tmp, { recursive: true, force: true }); }
  });
}
