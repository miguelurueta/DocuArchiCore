// Real JWT + complete API in Production + disposable MySQL. No mocked readers or responses.
// Reuses existing auth/httpClient and the MySQL integration suite's canonical four-table schema.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const crypto = require('node:crypto');
const net = require('node:net');
const { once } = require('node:events');
const test = require('node:test');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { login } = require('../src/auth');
const { createHttpClient } = require('../src/httpClient');
const core = path.resolve(__dirname, '../../..');
const configurationCore = process.env.SCRUM416_CONFIG_CORE || core;
const originalApi = path.resolve(configurationCore, '../DocuArchi.Api');
const binary = path.resolve(core, '../DocuArchi.Api/bin/Debug/net10.0/DocuArchi.Api.dll');
const delay = ms => new Promise(resolve => setTimeout(resolve, ms));

test('SCRUM-416 live: documentary/configuration failures and DB causes survive real HTTP and MySQL', {
  skip: process.env.RUN_SCRUM416_LIVE_E2E !== '1' && 'set RUN_SCRUM416_LIVE_E2E=1', timeout: 300000
}, async () => {
  const marker = 'scrum416-' + Date.now() + '-' + crypto.randomBytes(3).toString('hex');
  const owned = path.join(core, '.tmp', marker);
  const database = 'scrum416_owned';
  const report = { issueKey: 'SCRUM-416', status: 'preparing', scenarios: [], limitations: [
    'Real authenticated API and database with synthetic isolated Workflow records; not a browser test.',
    'Uses the configured real account only for authentication; all mutations target synthetic records in an owned container.'
  ] };
  const processes = [];
  let started = false;
  const password = crypto.randomBytes(24).toString('hex');
  fs.mkdirSync(owned, { recursive: true });
  const reports = path.join(core, 'Docs/Radicacion/Tramite/Core/SCRUM-416-tomar-pendiente-modulos-2-y-3/evidencias');
  fs.mkdirSync(reports, { recursive: true });
  const save = () => fs.writeFileSync(path.join(reports, 'live-tomar-pendiente.json'), JSON.stringify(report, null, 2));
  save();
  const run = (exe, args, extra = {}) => cp.execFileSync(exe, args, { windowsHide: true, encoding: 'utf8', stdio: ['pipe', 'pipe', 'pipe'], ...extra });
  const sql = script => {
    assert(started && /^scrum416-\d+-[a-f0-9]+$/.test(marker));
    return run('docker', ['exec', '-i', '-e', 'MYSQL_PWD', marker, 'mysql', '--default-character-set=utf8mb4', '-N', '-B', '-uroot', database],
      { input: script, env: { ...process.env, MYSQL_PWD: password } }).trim();
  };
  const configurationValue = (text, key) => {
    const match = text.match(new RegExp('"' + key + '"\\s*:\\s*("(?:\\\\.|[^"\\\\])*")'));
    return match ? JSON.parse(match[1]) : undefined;
  };
  async function host(name, environment, extra = {}) {
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    const port = listener.address().port; await new Promise(resolve => listener.close(resolve));
    const url = 'http://127.0.0.1:' + port;
    const log = path.join(owned, name + '.jsonl'); const fd = fs.openSync(log, 'w');
    const child = cp.spawn('dotnet', [binary, '--urls', url, '--environment', environment], {
      cwd: originalApi, windowsHide: true, stdio: ['ignore', fd, fd], env: { ...process.env,
        DOTNET_ENVIRONMENT: environment, ASPNETCORE_ENVIRONMENT: environment,
        Logging__LogLevel__Default: 'Critical', Logging__LogLevel__Microsoft: 'Critical',
        Logging__EventLog__LogLevel__Default: 'None',
        'Logging__LogLevel__MiApp.Services.Service.Radicacion.Tramite.TomarRadicadoPendienteService': 'Information',
        Logging__Console__FormatterName: 'json', EmailDispatch__EnableDispatchService: 'false',
        RuntimePaths__Root: path.join(owned, name), StoragePaths__Logs: path.join(owned, name, 'logs'),
        DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false', ...extra
      }
    });
    fs.closeSync(fd); processes.push(child);
    const probe = createHttpClient({ probe: { timeoutMs: 1000 } });
    for (let attempt = 0; attempt < 100; attempt++) {
      assert.equal(child.exitCode, null, 'owned API exited before readiness');
      const response = await probe.request({ method: 'GET', url: url + '/api/radicacion/pendientes/estado-activo' });
      if (response.statusCode === 401) return { url, log };
      await delay(300);
    }
    throw new Error('Owned API readiness failed');
  }
  try {
    require('dotenv').config({ path: path.join(configurationCore, 'Tools/e2e-agent/.env'), quiet: true });
    assert.equal((process.env.E2E_USER || '').toUpperCase(), 'LUZ.AGUILERA');
    for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) {
      process.env[prefix + '_USER'] = process.env.E2E_USER; process.env[prefix + '_PASSWORD'] = process.env.E2E_PASSWORD;
    }
    const loginHost = await host('login', 'Development');
    const config = configForAuthProfile(loadConfig(path.join(configurationCore, 'Tools/e2e-agent/config.scrum402.local.json')), 'instrumentosManager');
    config.baseUrl = loginHost.url;
    const auth = await login(config, createHttpClient(config));
    const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
    const claim = name => Object.entries(claims).find(([key]) => key.toLowerCase() === name.toLowerCase())?.[1];
    const workflowUser = Number(claim('IdUsuarioWorkflow'));
    const user = Number(claim('usuarioid') || claim('uid'));
    const workflowAlias = claim('defaulaliaswf');
    assert(workflowUser > 0 && user > 0 && /^[A-Za-z_][A-Za-z0-9_]*$/.test(workflowAlias), 'real Workflow claims required');
    const jwt = {};
    for (const name of ['appsettings.json', 'appsettings.Development.json']) {
      const file = path.join(originalApi, name); if (!fs.existsSync(file)) continue;
      const text = fs.readFileSync(file, 'utf8'); const section = text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
      if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configurationValue(section[1], key) || jwt[key];
    }
    assert(jwt.Key && jwt.Issuer && jwt.Audience, 'private JWT configuration unavailable');
    run('docker', ['run', '-d', '--name', marker, '--label', 'scrum416.owner=' + marker,
      '-e', 'MYSQL_ROOT_PASSWORD', '-e', 'MYSQL_DATABASE=' + database, '-p', '127.0.0.1::3306', 'mysql:5.7'],
      { env: { ...process.env, MYSQL_ROOT_PASSWORD: password } }); started = true;
    const port = JSON.parse(run('docker', ['inspect', marker]))[0].NetworkSettings.Ports['3306/tcp'][0].HostPort;
    let ready = false;
    for (let i = 0; i < 100; i++) { try { sql('SELECT 1;'); ready = true; break; } catch { await delay(500); } }
    assert(ready, 'isolated MySQL not ready');
    const canonical = fs.readFileSync(path.join(core, 'tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteMySqlTests.cs'), 'utf8');
    const schema = canonical.match(/(?:private|internal) const string Schema="""([\s\S]*?)""";/);
    assert(schema, 'canonical SCRUM-416 integration schema required');
    sql(schema[1]);
    sql(`UPDATE remit_dest_interno SET id_Remit_Dest_Int=${user},Relacion_Workflow=${workflowUser};
      UPDATE usuario_workflow SET idU_suario=${workflowUser};`);
    const connection = `server=127.0.0.1;port=${port};database=${database};uid=root;pwd=${password};SslMode=Preferred;`;
    const settings = { DbEngine: 'mysql', ['ConnectionStrings__MySqlConnection_' + workflowAlias]: connection,
      DataProtection__KeysPath: path.join(owned, 'keys'),
      WorkflowTermination__ManagedDestinationPreviewToken__TimeToLive: '00:05:00',
      WorkflowTermination__ManagedDestinationPreviewToken__SharedKeyRingConfirmed: 'true' };
    if (claim('defaulalias')) settings['ConnectionStrings__MySqlConnection_' + claim('defaulalias')] = connection;
    for (const [key, value] of Object.entries(jwt)) settings['Jwt__' + key] = value;
    const api = await host('production', 'Production', settings);
    const client = createHttpClient({ probe: { timeoutMs: 20000 } });
    const swagger=await client.request({method:'GET',url:api.url+'/swagger/radicacion/swagger.json'});
    assert.equal(swagger.statusCode,200,'real OpenAPI must be available');
    const schemaName=Object.keys(swagger.data.components.schemas).find(name=>name.endsWith('TomarRadicadoPendienteResponseDto'));
    assert(schemaName,'response schema required');
    const taskSchema=swagger.data.components.schemas[schemaName].properties.IdTareaWorkflow;
    assert(taskSchema.nullable===true || taskSchema.type?.includes?.('null'),'OpenAPI task must be nullable');
    assert(swagger.data.paths['/api/radicacion/pendientes/{idEstadoRadicado}/tomar'].post.responses['403']);
    report.openApi={nullableTask:true,ownership403:true};
    const reset = (module, task = null) => sql(`UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=${module};
      UPDATE ra_rad_estados_modulo_radicacion SET estado=1,id_usuario_radicado=55,system_plantilla_radicado_id_Plantilla=100,id_tarea_workflow=${task===null?'NULL':Number(task)};`);
    const snapshot = () => sql(`SELECT CONCAT_WS(':',estado,COALESCE(id_tarea_workflow,'NULL'),id_usuario_radicado,system_plantilla_radicado_id_Plantilla,
      (SELECT COUNT(*) FROM INICIO_TAREAS_WORKFLOW),(SELECT COUNT(*) FROM DAT_ADIC_TARTEST),(SELECT COUNT(*) FROM ESTADOS_TAREA_WORKFLOW))
      FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=99;`);
    const responses=[];
    const post = async(name,expected,payload={IdTareaWorkflow:999}) => {
      const before=snapshot();
      const response=await client.request({method:'POST',url:api.url+'/api/radicacion/pendientes/99/tomar',
        headers:{Authorization:'Bearer '+auth.token,'Content-Type':'application/json'},data:payload});
      const body=response.data;
      assert.equal(response.statusCode,expected,name+': expected HTTP status');
      assert(body?.meta?.RequestId,name+': correlation required');
      if(expected!==200){
        assert(body.errors.length>0);
        for(const error of body.errors){assert(error.Code);assert(error.UserMessage?.trim());}
        assert(body.meta.Metadata.TechnicalDetail?.trim());
      }
      responses.push({name,http:response.statusCode,body,requestId:body.meta.RequestId,before,after:snapshot()});
      report.scenarios=responses;save();return body;
    };
    for(const task of [null,0,123]){
      reset(3,task);const body=await post('module3-task-'+task,200);
      assert.equal(body.data.IdTareaWorkflow,null);assert.equal(body.data.MetadataOperativa.WorkflowFueCreado,false);
      assert.equal(snapshot(),`0:${task===null?'NULL':task}:55:100:0:0:0`);
    }
    reset(2,123);const reused=await post('module2-reuse-over-hint',200);
    assert.equal(reused.data.IdTareaWorkflow,123);assert.equal(snapshot(),'0:123:55:100:0:0:0');
    reset(2);const recovered=await post('module2-recover-ignoring-hint',200);
    assert(recovered.data.IdTareaWorkflow>0);assert.notEqual(recovered.data.IdTareaWorkflow,999);
    assert.equal(recovered.data.MetadataOperativa.WorkflowFueCreado,true);
    const committedTask=recovered.data.IdTareaWorkflow;
    assert.equal(snapshot(),`0:${committedTask}:55:100:1:1:1`);
    for(const module of [0,1,-1,4]){
      reset(module);await post('unsupported-'+module,400);assert.equal(snapshot(),'1:NULL:55:100:1:1:1');
    }
    reset(3);sql('UPDATE ra_rad_estados_modulo_radicacion SET id_usuario_radicado=56;');
    await post('ownership-denied',403);assert.equal(snapshot(),'1:NULL:56:100:1:1:1');
    reset(3);sql('UPDATE ra_rad_estados_modulo_radicacion SET system_plantilla_radicado_id_Plantilla=101;');
    await post('template-denied',403);assert.equal(snapshot(),'1:NULL:55:101:1:1:1');
    reset(3);sql('UPDATE ra_rad_estados_modulo_radicacion SET estado=2;');
    await post('invalid-state',400);assert.equal(snapshot(),'2:NULL:55:100:1:1:1');
    reset(3);sql("INSERT INTO ra_rad_estados_modulo_radicacion VALUES(100,78,'fixture-other',NULL,0,55,100,7,'fixture');");
    await post('another-active',400);assert.equal(snapshot(),'1:NULL:55:100:1:1:1');
    sql('DELETE FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=100;');
    reset(3,123);
    const concurrent=await Promise.all([client.request({method:'POST',url:api.url+'/api/radicacion/pendientes/99/tomar',headers:{Authorization:'Bearer '+auth.token,'Content-Type':'application/json'},data:{}}),
      client.request({method:'POST',url:api.url+'/api/radicacion/pendientes/99/tomar',headers:{Authorization:'Bearer '+auth.token,'Content-Type':'application/json'},data:{}})]);
    assert.deepEqual(concurrent.map(x=>x.statusCode).sort(),[200,400]);assert.equal(snapshot(),'0:123:55:100:1:1:1');
    report.concurrency={statuses:concurrent.map(x=>x.statusCode),after:snapshot(),scope:'same row only'};
    reset(2);sql('ALTER TABLE ESTADOS_TAREA_WORKFLOW CHANGE Id_Actividad fixture_hidden_activity INT;');
    const writeFailure=await post('workflow-write-failure-real-rollback',400);
    assert.equal(writeFailure.meta.Metadata.TechnicalCode,'RADICACION_TOMAR_PENDIENTE_DB_SCHEMA_MISMATCH');
    assert.equal(writeFailure.meta.Metadata.Operation,'register-wf-task:Q04');
    sql('ALTER TABLE ESTADOS_TAREA_WORKFLOW CHANGE fixture_hidden_activity Id_Actividad INT;');assert.equal(snapshot(),'1:NULL:55:100:1:1:1');
    reset(3);sql("CREATE TRIGGER fixture_reject_update BEFORE UPDATE ON ra_rad_estados_modulo_radicacion FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='private-write-sentinel';");
    const updateFailure=await post('database-update-failure',400);
    assert.equal(updateFailure.meta.Metadata.TechnicalCode,'RADICACION_TOMAR_PENDIENTE_DB_UPDATE_FAILED');
    assert.equal(snapshot(),'1:NULL:55:100:1:1:1');sql('DROP TRIGGER fixture_reject_update;');
    sql('ALTER TABLE tipo_doc_entrante CHANGE COLUMN util_tipo_modulo_envio fixture_hidden_module INT;');
    const queryFailure=await post('query-failure-is-not-not-found',400);
    assert.equal(queryFailure.meta.Metadata.TechnicalCode,'RADICACION_TOMAR_PENDIENTE_DB_SCHEMA_MISMATCH');
    assert(!queryFailure.errors.some(x=>x.Code.endsWith('_NOT_FOUND')));assert.equal(snapshot(),'1:NULL:55:100:1:1:1');
    await delay(200);const logs=fs.readFileSync(api.log,'utf8');
    for(const response of responses)assert(logs.includes(response.requestId),'response/log correlation required');
    const output=JSON.stringify(responses)+logs;
    for(const secret of [password,auth.token,'private-write-sentinel','fixture_hidden_module','MySqlException','GetAllAsync '])assert(!output.includes(secret),'raw sensitive details must not escape');
    report.status='passed';report.sanitizationVerified=true;report.correlatedRequests=responses.map(x=>x.requestId);
    report.environment={account:'LUZ.AGUILERA',api:'Production',database:'disposable-mysql-5.7',authentication:'real-login'};
  } catch (error) {
    report.status = 'failed'; report.failure = { type: error.name, code: error.code || 'LIVE_ASSERTION_FAILED' };
    throw error;
  } finally {
    for (const child of processes) if (child.exitCode === null) { child.kill(); await Promise.race([once(child, 'exit'), delay(3000)]); }
    if (started) {
      const inspect = JSON.parse(run('docker', ['inspect', marker]))[0];
      assert.equal(inspect.Config.Labels['scrum416.owner'], marker);
      run('docker', ['rm', '-f', marker]); report.ownedContainerRemoved = true;
    }
    save();
  }
});
