const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const test = require('node:test');

test('SCRUM-428: captured HTTP errors remain readable by the actual React shared helper', {
  skip: !process.env.SCRUM428_REACT_ROOT && 'set SCRUM428_REACT_ROOT to inspect the real consumer source'
}, () => {
  const react = process.env.SCRUM428_REACT_ROOT;
  const ts = require(path.join(react, 'node_modules/typescript'));
  const source = fs.readFileSync(path.join(react, 'src/shared/api/appResponseError.ts'), 'utf8');
  const compiled = ts.transpileModule(source, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText;
  const exports = {};
  vm.runInNewContext(compiled, { exports, console: { log() {}, warn() {}, error() {}, debug() {}, groupCollapsed() {}, groupEnd() {} } });
  const core = path.resolve(__dirname, '../../..');
  const captured = JSON.parse(fs.readFileSync(path.join(core, 'Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/evidencias/live-workflow.json'), 'utf8'));
  assert.equal(captured.status, 'passed');
  const responses = captured.scenarios.filter(x => x.http >= 400);
  assert(responses.length >= 4, 'captured read/write/configuration errors required');
  for (const response of responses) {
    assert.equal(exports.getAppResponseErrorCode(response.body), response.body.errors[0].Code);
    assert.equal(exports.getAppResponseRequestId(response.body), response.requestId);
    assert.equal(exports.getUserVisibleAppResponseMessage(response.body, 'fallback'), response.body.errors[0].UserMessage);
  }
  // No endpoint-specific mutation/retry implementation was found in this checkout.
  const axios = fs.readFileSync(path.join(react, 'src/api/Clienteaxios.ts'), 'utf8');
  assert(axios.includes('Promise.reject(error)'));
});
