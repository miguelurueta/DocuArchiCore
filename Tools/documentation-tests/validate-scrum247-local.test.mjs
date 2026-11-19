import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { validarDocumentacionLocal } from './validate-local.mjs';

const tools = path.dirname(fileURLToPath(import.meta.url));
const original = path.resolve(tools, '../../Docs/Email/Despacho/Core/SCRUM-247-proveedor-azure-acs');

// Real source/metadata resolution: a text-only manifest check would miss these defects.
for (const defect of ['none', 'missing', 'syntax', 'symbol', 'owner', 'parameters', 'return', 'constructor-relation', 'text-signature']) {
  test(`SCRUM-247 local structural contract: ${defect}`, { timeout: 120000 }, () => {
    const temporary = fs.mkdtempSync(path.join(os.tmpdir(), 'scrum247-local-contract-'));
    try {
      const docs = path.join(temporary, 'docs');
      fs.cpSync(original, docs, { recursive: true });
      const target = path.join(docs, 'Diagramas/02-Secuencia.md');
      const file = path.join(docs, 'diagram-contract.json');
      const contract = JSON.parse(fs.readFileSync(file, 'utf8'));
      const method = contract.symbols.find(s => s.name === 'SendAsync' && s.type.endsWith('.AzureCommunicationServicesEmailProvider'));
      if (defect === 'text-signature') {
        const textFile = path.join(docs, 'Esquema-Flujo-Tecnico.txt');
        fs.writeFileSync(textFile, fs.readFileSync(textFile, 'utf8').replaceAll(method.signature, 'MissingSignature()'));
      } else if (defect === 'missing') {
        fs.unlinkSync(target);
        contract.diagrams = contract.diagrams.filter(d => d.file !== 'Diagramas/02-Secuencia.md');
      } else if (defect === 'syntax') {
        fs.writeFileSync(target, fs.readFileSync(target, 'utf8').replace('sequenceDiagram', 'invalidDiagram'));
      } else if (defect === 'symbol') method.id += '.missing';
      else if (defect === 'owner') method.type = 'Missing.Owner';
      else if (defect === 'parameters') method.parameters = 'outbox: string';
      else if (defect === 'return') method.return = 'System.Threading.Tasks.Task<bool>';
      else if (defect === 'constructor-relation') {
        // A nullable mapper dependency exists. An unrelated health dependency does not.
        contract.relations.find(r => r.kind === 'constructor').to =
          contract.symbols.find(s => s.kind === 'type' && s.name === 'AzureCommunicationHealthCheck').type;
      }
      fs.writeFileSync(file, JSON.stringify(contract));
      const result = validarDocumentacionLocal({ configPath: path.join(docs, 'documentation-local.json'),
        reportPath: path.join(temporary, 'result.json'), refresh: true });
      if (defect === 'none') assert.equal(result.status, 'passed', JSON.stringify(result.findings));
      else {
        assert.equal(result.status, 'failed');
        assert.match(result.findings.join('\n'), {
          'text-signature': /Esquema-Flujo-Tecnico.txt.*referencia textual ausente/,
          missing: /02-Secuencia.md.*ausente/,
          syntax: /02-Secuencia.md.*sintaxis Mermaid/,
          symbol: /DOC_SYMBOL_MISSING/,
          owner: /AzureCommunicationServicesEmailProvider.cs.*Missing.Owner/,
          parameters: /parameters no coincide/,
          return: /return no coincide/,
          'constructor-relation': /DOC_RELATION:.*constructor sin respaldo/
        }[defect]);
      }
    } finally {
      // The directory was created by this test and never contains repository sources.
      fs.rmSync(temporary, { recursive: true, force: true });
    }
  });
}
