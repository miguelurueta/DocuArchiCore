const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const root = process.cwd();
const front = process.env.SCRUM429_REACT_ROOT || 'D:/imagenesda/React/DocuArchiCore.react';
const esbuild = require(path.join(front, 'node_modules/esbuild'));
const files = [];
function load(relative) {
  const file = path.join(front, 'src', relative);
  files.push({file: relative, sha256: crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex')});
  const built = esbuild.buildSync({entryPoints:[file],write:false,bundle:true,platform:'node',format:'cjs',logLevel:'silent'});
  const module = {exports:{}};
  vm.runInNewContext(built.outputFiles[0].text,{module,exports:module.exports,require,window:{},console});
  return module.exports;
}
const adapter = load('modules/gestionExpedientes/adapters/expediente.adapter.ts');
const normalizer = load('modules/gestionExpedientes/utils/gestionExpedientesError.ts');
const source = 'Docs/GestorDocumental/Expedientes/Core/SCRUM-429-expediente-actualizar-detalle/evidencias/implementacion/live-detail.json';
const evidence = JSON.parse(fs.readFileSync(source,'utf8'));
const results = [];
for (const scenario of evidence.scenarios.filter(x => x.response)) {
  const payload = scenario.response;
  if (payload.success) {
    const actual = adapter.adaptExpedienteDetalleResponse(payload);
    assert.equal(actual.data.idExpediente,payload.data.idExpediente);
    assert.equal(actual.data.estadoPublico,payload.data.estadoPublico);
    assert.equal(actual.data.idTipoExpediente,payload.data.idTipoExpediente ?? undefined);
    assert.equal(actual.data.rowVersion,payload.data.rowVersion ?? undefined);
    for(const [key,value] of Object.entries(actual.data)) assert.deepEqual(value,payload.data[key]);
    results.push({scenario:scenario.name,status:'passed',kind:'actual adapter',acceptedFields:Object.keys(actual.data),ignoredFields:Object.keys(payload.data).filter(k => !(k in actual.data))});
  } else {
    const error = normalizer.createFunctionalGestionExpedientesError(payload,'fallback',scenario.http);
    assert.equal(error.requestId,payload.meta.RequestId);
    assert.equal(error.code,payload.errors[0].Code);
    assert.equal(error.message,payload.errors[0].UserMessage);
    const baseline=JSON.parse(JSON.stringify(payload)); delete baseline.meta.Metadata;
    assert.equal(JSON.stringify(error),JSON.stringify(normalizer.createFunctionalGestionExpedientesError(baseline,'fallback',scenario.http)));
    results.push({scenario:scenario.name,status:'passed',kind:'actual error normalizer',code:error.code,message:error.message,requestId:error.requestId,metadataChangesUserMessage:false});
  }
}
const result={status:'passed',executedAtUtc:new Date().toISOString(),source,files,noReactFilesWritten:true,noBrowserExecuted:true,results};
fs.writeFileSync(process.env.SCRUM429_REACT_EVIDENCE || '.tmp/scrum429-react-compatibility.json',JSON.stringify(result,null,2));
console.log(JSON.stringify({status:result.status,scenarios:results.length,ignoredFields:results.find(x=>x.ignoredFields)?.ignoredFields}));
