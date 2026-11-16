import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const script = path.join(path.dirname(fileURLToPath(import.meta.url)), 'validate-worker-diagrams.mjs');
const original = path.resolve(path.dirname(script), '../../Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono');
for (const defect of ['missing', 'syntax', 'symbol', 'owner', 'signature']) {
  test(`SCRUM-246 rejects ${defect}`, () => {
    const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'scrum246-diagrams-'));
    try {
      fs.mkdirSync(path.join(tmp, 'Diagramas'));
      fs.cpSync(path.join(original, 'Diagramas'), path.join(tmp, 'Diagramas'), { recursive: true });
      for (const file of ['worker-symbols.json', 'worker-diagrams.json']) fs.copyFileSync(path.join(original, file), path.join(tmp, file));
      const target = path.join(tmp, 'Diagramas/02-Secuencia.md');
      if (defect === 'missing') fs.unlinkSync(target);
      else if (defect === 'syntax') fs.writeFileSync(target, fs.readFileSync(target, 'utf8').replace('sequenceDiagram', 'invalidDiagram'));
      else {
        const contract = JSON.parse(fs.readFileSync(path.join(tmp, 'worker-diagrams.json'), 'utf8'));
        const ref = contract.find(x => x.file === '02-Secuencia.md').references[0];
        if (defect === 'owner') ref.owner = 'Missing.Owner';
        else if (defect === 'symbol') ref.kind = 'missing';
        else ref.signature = 'Missing(CancellationToken ct)';
        fs.writeFileSync(path.join(tmp, 'worker-diagrams.json'), JSON.stringify(contract));
      }
      const result = spawnSync(process.execPath, [script, tmp], { encoding: 'utf8', timeout: 30000 });
      assert.equal(result.status, 1, result.stdout + result.stderr);
      assert.match(result.stderr, /02-Secuencia.md/);
    } finally { fs.rmSync(tmp, { recursive: true, force: true }); }
  });
}
