'use strict';
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),assert=require('node:assert/strict');
const root=require('./scrum496Fixtures.cjs').root,folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias');
const file=path.join(folder,'comparacion-http-version-anterior.json'),original=JSON.parse(fs.readFileSync(file,'utf8'));
function normalize(value,location='$'){
 if(Array.isArray(value))return value.map((v,i)=>normalize(v,location+'.'+i));
 if(value&&typeof value==='object')return Object.fromEntries(Object.entries(value).sort(([a],[b])=>a.localeCompare(b)).map(([k,v])=>{
  const next=location+'.'+k;
  if(k==='RequestId'&&typeof v==='string')return[k,'$REQUEST_ID'];
  if(next==='$.data.MetadataOperativa.DurationMs'){assert.ok(typeof v==='number'&&Number.isFinite(v)&&v>=0);return[k,'$NON_NEGATIVE_DURATION_MS'];}
  return[k,normalize(v,next)];
 }));
 return value;
}
const checks=[];
assert.equal(original.versions.before.http.length,11);assert.equal(original.versions.after.http.length,11);
for(let n=0;n<11;n++){
 const a=original.versions.before.http[n],b=original.versions.after.http[n];assert.equal(a.name,b.name);assert.equal(a.method,b.method);
 assert.equal(a.httpStatus,200);assert.equal(b.httpStatus,200);assert.equal(a.body.success,true);assert.equal(b.body.success,true);
 assert.deepEqual(normalize(a.body),normalize(b.body),a.name);
 checks.push({operation:a.name,method:a.method,route:a.route,httpStatusBefore:200,httpStatusAfter:200,equivalent:true,
  responseBeforeSha256:crypto.createHash('sha256').update(JSON.stringify(a.body)).digest('hex'),responseAfterSha256:crypto.createHash('sha256').update(JSON.stringify(b.body)).digest('hex')});
}
const report={issueKey:'SCRUM-496',reviewedAtUtc:new Date().toISOString(),result:'passed',scope:'eleven_positive_serialized_contracts_real_old_and_new_apis',
 sourceReport:'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/comparacion-http-version-anterior.json',
 sourceReportSha256:crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex'),
 normalization:[{field:'RequestId',rule:'Identificador opaco; se conserva presencia, tipo y nulabilidad.'},
  {field:'$.data.MetadataOperativa.DurationMs',rule:'Duración medida: ambos valores numéricos finitos y no negativos; se compara el contrato, no su valor de rendimiento.'}],
 checks,notes:['La primera comparación estricta señaló únicamente DurationMs de tomar; ese resultado original se conserva.',
  'Baseline reconstruido después del cambio desde commits anteriores registrados antes de editar; no se presenta como captura temporal anterior.',
  'Las dos versiones usaron copias independientes equivalentes de datos sintéticos propios, con saliente sin marca para compatibilidad del selector anterior.',
  'La selección nueva con saliente marcada y mayor ID tiene su prueba independiente en e2e-recorrido-real.json.',
  'No es una medición de rendimiento; baseline Release e implementación Debug.']};
fs.writeFileSync(path.join(folder,'comparacion-http-compatible.json'),JSON.stringify(report,null,2)+'\n');
console.log('SCRUM496_CONTRATOS_COMPATIBLES: once pares HTTP; solo requestId y duración medida normalizados.');
