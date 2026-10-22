const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const { createHttpClient } = require('../src/httpClient');
const { assertDetailAgainstSql } = require('../src/scrum429ExpedienteDetail');

test('SCRUM-429 detalle completo: JWT, API Production y MySQL reales, sin escrituras por GET', {
  skip: process.env.SCRUM429_LIVE !== '1' ? 'Requiere run-scrum429-real.cjs --live y entorno aislado autorizado' : false
}, async () => {
  const context = JSON.parse(fs.readFileSync(process.env.SCRUM429_CONTEXT,'utf8'));
  assert.match(context.container,/^scrum429-\d+-[a-f0-9]+$/);
  const client = createHttpClient({probe:{timeoutMs:20000,disableKeepAlive:true}});
  const reportDir = path.resolve(__dirname,'../reports/scrum-429-expediente-detail',context.marker);
  const evidence = {issueKey:'SCRUM-429',status:'running',environment:'Production',
    authentication:'actual JWT from authorized real login',persistence:'actual MySQL 5.7 and Dapper',
    identityOrRepositoryDoubles:false,scenarios:[],startedAtUtc:new Date().toISOString()};
  function readBatch(queries) {
    assert.ok(queries.every(sql=>/^SELECT\s/i.test(sql)&&!sql.includes(';')),'SQL de comprobación solo SELECT');
    const output = cp.execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.resolve(__dirname,'../src/scrum426ReadCatalog.ps1')],
      {input:JSON.stringify(queries),encoding:'utf8',timeout:120000,windowsHide:true,stdio:['pipe','pipe','pipe'],env:process.env});
    return JSON.parse(output.replace(/^\uFEFF/,''));
  }
  const read = sql => readBatch([sql])[0].rows;
  function executeFixture(sql) {
    assert.equal(context.database,'scrum429_detail');
    cp.execFileSync('docker',['exec','-i','-e','MYSQL_PWD',context.container,'mysql','--default-character-set=utf8mb4','-uroot',context.database],
      {input:sql,encoding:'utf8',timeout:120000,windowsHide:true,stdio:['pipe','pipe','pipe'],env:{...process.env,MYSQL_PWD:process.env.SCRUM429_CONTAINER_PASSWORD}});
  }
  const snapshot = () => readBatch(['SELECT * FROM expediente_archivo ORDER BY ID_EXPEDIENTE',
    'SELECT * FROM areas_depart_radicacion ORDER BY Codigo_Area',
    'SELECT * FROM ra_log_expediente ORDER BY id']);
  const hashXml = () => crypto.createHash('sha256').update(fs.readFileSync(context.xml)).digest('hex');
  async function request(method, route, token=process.env.E2E_BEARER_TOKEN, data) {
    return client.request({method,url:context.baseUrl+route,data,headers:token?{Authorization:'Bearer '+token}:{}});
  }
  function safeLog(requestId) {
    const lines=fs.readFileSync(context.logFile,'utf8').split(/\r?\n/);
    const entries=lines.flatMap(line=>{try{return[JSON.parse(line)];}catch{return[];}});
    const match=entries.find(entry=>entry.Category?.endsWith('ExpedienteService') && String(entry.Message).includes(requestId));
    assert.ok(match,'evento real con RequestId');
    assert.ok(!match.Exception,'logger no recibe excepción cruda');
    assert.ok(!JSON.stringify(match).includes('private_sentinel'),'evento sin nombres privados de fixture');
    return match.State;
  }
  async function scenario(name, action) {
    const before=snapshot();const xmlBefore=hashXml();
    const proof=await action();
    const after=snapshot();
    assert.deepEqual(after,before,'GET/consulta no modifica datos, fecha ni auditoría');
    assert.equal(hashXml(),xmlBefore,'XML existente sin cambios');
    evidence.scenarios.push({name,status:'passed',...proof,readOnly:true,xmlUnchanged:true});
  }
  async function success(id) {
    const response=await request('GET','/api/gestion-expedientes/'+id);
    assert.equal(response.statusCode,200,'HTTP detalle exitoso');
    assert.equal(response.data.success,true);
    assert.equal(response.data.message,'OK');
    const checked=assertDetailAgainstSql(response.data.data,read,id);
    return {http:200,requestId:response.data.meta.RequestId,...checked,response:response.data};
  }
  async function failure(operation, code) {
    const response=await request('GET','/api/gestion-expedientes/648');
    assert.equal(response.statusCode,400,'HTTP técnico legacy conservado');
    assert.equal(response.data.message,'EXPEDIENTE_READ_FAILED');
    assert.equal(response.data.errors[0].Code,'EXPEDIENTE_READ_FAILED');
    assert.equal(response.data.errors[0].UserMessage,'No fue posible consultar el expediente.');
    const meta=response.data.meta;const diagnostic=meta.Metadata;
    assert.equal(diagnostic.Operation,operation);
    assert.equal(diagnostic.TechnicalCode,code);
    assert.match(diagnostic.TechnicalDetail,/Una columna requerida/);
    const raw=JSON.stringify(response.data);
    assert.ok(!/SELECT\s|fecha_registro|Registro_Organigrama_Id_Organigrama|private_sentinel/.test(raw),'sin SQL ni identificadores internos');
    const fields=safeLog(meta.RequestId);
    for(const key of ['Stage','Operation','TechnicalCode','TechnicalDetail'])assert.equal(fields[key],diagnostic[key]);
    assert.equal(fields.RequestId,meta.RequestId);
    assert.equal(fields.UsuarioId,141);
    return {http:400,requestId:meta.RequestId,response:response.data,log:fields};
  }
  try {
    await scenario('todos-los-campos-y-tipo-FK-distinto',()=>success(648));
    await scenario('null-reales-estado-cero-sin-version-ni-organigrama',()=>success(649));
    executeFixture('UPDATE expediente_archivo SET Estado_Publico_Sub_Expediente=0 WHERE ID_EXPEDIENTE=648;');
    await scenario('estado-publico-cero-persistido',()=>success(648));
    executeFixture('UPDATE expediente_archivo SET Estado_Publico_Sub_Expediente=2 WHERE ID_EXPEDIENTE=648;');
    // Deliberately divergent fixture only: the inspected source has a primary key on Codigo_Area.
    executeFixture('ALTER TABLE areas_depart_radicacion DROP PRIMARY KEY; INSERT INTO areas_depart_radicacion VALUES (23,59);');
    try { await scenario('organigrama-ambiguo-no-elige-primero',()=>success(648)); }
    finally {executeFixture('DELETE FROM areas_depart_radicacion WHERE Codigo_Area=23 AND Registro_Organigrama_Id_Organigrama=59; ALTER TABLE areas_depart_radicacion ADD PRIMARY KEY (Codigo_Area);');}
    for(const [name,route,token,status] of [
      ['sin-JWT','/api/gestion-expedientes/648',null,401],
      ['JWT-firma-invalida','/api/gestion-expedientes/648',(()=>{const p=process.env.E2E_BEARER_TOKEN.split('.');p[2]=(p[2][0]==='a'?'b':'a')+p[2].slice(1);return p.join('.');})(),401],
      ['ID-invalido','/api/gestion-expedientes/0',process.env.E2E_BEARER_TOKEN,400],
      ['ID-inexistente','/api/gestion-expedientes/999',process.env.E2E_BEARER_TOKEN,404]
    ]) await scenario(name,async()=>{const response=await request('GET',route,token);assert.equal(response.statusCode,status);return{http:status};});
    executeFixture('ALTER TABLE expediente_archivo CHANGE COLUMN fecha_registro private_sentinel_registration DATETIME NULL;');
    try {await scenario('columna-ausente-MySQL-1054-real',()=>failure('read-expediente','EXPEDIENTE_DETAIL_QUERY_FAILED'));}
    finally {executeFixture('ALTER TABLE expediente_archivo CHANGE COLUMN private_sentinel_registration fecha_registro DATETIME NULL;');}
    executeFixture('ALTER TABLE areas_depart_radicacion CHANGE COLUMN Registro_Organigrama_Id_Organigrama private_sentinel_organization INT UNSIGNED NOT NULL;');
    try {await scenario('relacion-fallida-MySQL-1054-real',()=>failure('resolve-organization','EXPEDIENTE_DETAIL_ORGANIZATION_FAILED'));}
    finally {executeFixture('ALTER TABLE areas_depart_radicacion CHANGE COLUMN private_sentinel_organization Registro_Organigrama_Id_Organigrama INT UNSIGNED NOT NULL;');}
    await scenario('regresion-busqueda-y-seleccion',async()=>{
      const search=await request('POST','/api/gestion-expedientes/search',process.env.E2E_BEARER_TOKEN,{texto:'Lectura',limit:20,offset:0,soloActivos:true,incluirCerrados:false});
      assert.equal(search.statusCode,200);assert.ok(search.data.data.items.some(item=>item.idExpediente===648&&item.seleccionable===true));
      const selection=await request('POST','/api/gestion-expedientes/648/validar-seleccion',process.env.E2E_BEARER_TOKEN,{moduloOrigen:'RADICACION',operacion:'RELACIONAR_EXPEDIENTE'});
      assert.equal(selection.statusCode,200);assert.equal(selection.data.data.seleccionable,true);return{http:200};
    });
    await scenario('lectura-correcta-despues-de-fallos',()=>success(648));
    evidence.status='passed';
    evidence.finalRows=read('SELECT * FROM expediente_archivo ORDER BY ID_EXPEDIENTE');
    evidence.finalAuditRows=read('SELECT COUNT(*) AS total FROM ra_log_expediente')[0].total;
    evidence.limits=['Synthetic records persisted in disposable MySQL, not source business records',
      'No browser executed','No product POST/PUT invoked by this GET-only E2E',
      'Console JSON captured here; Production without Console verified separately by HTTP tests',
      'Organization ambiguity uses an explicitly divergent isolated fixture; original Codigo_Area PK unchanged'];
  } finally {
    evidence.finishedAtUtc=new Date().toISOString();fs.mkdirSync(reportDir,{recursive:true});
    fs.writeFileSync(path.join(reportDir,'summary.json'),JSON.stringify(evidence,null,2));
  }
});
