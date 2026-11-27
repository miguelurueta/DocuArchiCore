// JWT real + API completa Production + MySQL desechable. No reemplaza servicios ni lectores.
// Reutiliza auth/httpClient y el patrón de aislamiento SCRUM-428; no ejecuta runners históricos.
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
const apiRoot = path.resolve(core, '../DocuArchi.Api');
const binary = path.join(apiRoot, 'bin/Debug/net10.0/DocuArchi.Api.dll');
const wait = ms => new Promise(resolve => setTimeout(resolve, ms));

// Lee nombres de conexión de JSON/JSONC sin publicar ni reescribir sus valores privados.
function connectionKeys(text) {
  const tokens = (text.match(/"(?:\\.|[^"\\])*"|\/\/[^\r\n]*|\/\*[\s\S]*?\*\/|[{}:[\],]/g) || [])
    .filter(token => !token.startsWith('//') && !token.startsWith('/*'));
  const stack = [], keys = new Set(); let pending;
  for (let i = 0; i < tokens.length; i++) {
    if (tokens[i].startsWith('"') && tokens[i+1] === ':') {
      pending = JSON.parse(tokens[i]);
      if (stack.some(key => String(key).toLowerCase() === 'connectionstrings')) keys.add(pending);
    } else if (tokens[i] === '{') { stack.push(pending); pending = undefined; }
    else if (tokens[i] === '}') stack.pop();
  }
  return keys;
}

test('SCRUM-488 live: siete grupos de política con fixtures propias y GET sin escrituras', {
  skip: process.env.RUN_SCRUM488_LIVE_E2E !== '1' && 'Pendiente opt-in, autorización y supervisión; skip no acredita PASS',
  timeout: 360000
}, async () => {
  // La autorización debe proceder del usuario; el runner nunca la genera ni infiere por timeout.
  assert(process.env.SCRUM488_AUTHORIZATION_FILE, 'Falta autorización explícita de entorno/cuenta/fixtures');
  const authorization = JSON.parse(fs.readFileSync(process.env.SCRUM488_AUTHORIZATION_FILE, 'utf8').replace(/^\uFEFF/, ''));
  assert.equal(authorization.issueKey, 'SCRUM-488');
  assert.equal(authorization.approvedByUser, true);
  assert.equal(authorization.supervised, true);
  assert.equal(authorization.fixtureScope, 'disposable-container-only');
  assert.equal(authorization.loginScope, 'existing-account-read-only');
  assert.equal(authorization.environment, 'local-complete-api-production');
  assert(typeof authorization.account === 'string' && authorization.account.trim());
  const marker = 'scrum488-' + Date.now() + '-' + crypto.randomBytes(3).toString('hex');
  const owned = path.join(core, '.tmp', marker);
  const database = 'scrum488_policy';
  const password = crypto.randomBytes(24).toString('hex');
  const reportPath = path.join(core, 'Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/evidencias/live-policy.json');
  const report = { issueKey: 'SCRUM-488', status: 'preparing', scenarios: [], groups: [], limitations: [
    'API real con JWT de login real y proveedor MySQL en contenedor propio; no certifica navegador ni datos históricos.',
    'Incompletitud artificial de Success=true, cancelación y causas sin excepción imposibles de forzar por esquema se cubren por focal/HTTP con dobles identificados.'
  ] };
  const processes = []; let created = false;
  fs.mkdirSync(owned, { recursive: true });
  const save = () => fs.writeFileSync(reportPath, JSON.stringify(report, null, 2) + '\n');
  const run = (exe, args, options = {}) => cp.execFileSync(exe, args, {
    windowsHide: true, encoding: 'utf8', timeout: 60000, stdio: ['pipe', 'pipe', 'pipe'], ...options
  });
  function inspectOwner() {
    assert(created && /^scrum488-\d+-[a-f0-9]{6}$/.test(marker));
    const inspect = JSON.parse(run('docker', ['inspect', marker]))[0];
    assert.equal(inspect.Name, '/' + marker);
    assert.equal(inspect.Config.Labels['scrum488.owner'], marker);
    return inspect;
  }
  function sql(script) {
    inspectOwner();
    return run('docker', ['exec', '-i', '-e', 'MYSQL_PWD', marker, 'mysql', '--default-character-set=utf8mb4', '-N', '-B', '-uroot', database],
      { input: script, env: { ...process.env, MYSQL_PWD: password } }).trim();
  }
  async function host(name, environment, settings = {}) {
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    const port = listener.address().port; await new Promise(resolve => listener.close(resolve));
    const url = 'http://127.0.0.1:' + port, log = path.join(owned, name + '.jsonl');
    const fd = fs.openSync(log, 'w');
    const inherited = Object.fromEntries(Object.entries(process.env).filter(([key]) =>
      !/^(?:(?:ASPNETCORE|DOTNET)_)?ConnectionStrings(?:__|:)/i.test(key)));
    const child = cp.spawn('dotnet', [binary, '--urls', url, '--environment', environment], {
      cwd: apiRoot, windowsHide: true, stdio: ['ignore', fd, fd], env: { ...inherited,
        DOTNET_ENVIRONMENT: environment, ASPNETCORE_ENVIRONMENT: environment,
        DOCUARCHI_EMAIL_CONFIG_FILE: '',
        Logging__LogLevel__Default: 'None', Logging__LogLevel__Microsoft: 'None', Logging__EventLog__LogLevel__Default: 'None',
        Logging__Console__FormatterName: 'json',
        'Logging__LogLevel__DocuArchi.Api.Controllers.Radicacion.Terminar.RadicationCompletionPolicyController': 'Information',
        'Logging__LogLevel__MiApp.Services.Service.Radicacion.Terminar.WorkflowTerminationPolicyGateway': 'Information',
        EmailDispatch__EnableDispatchService: 'false', EmailDispatch__Broker__UseAzureServiceBus: 'false',
        DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false',
        RuntimePaths__Root: path.join(owned, name), StoragePaths__Logs: path.join(owned, name, 'logs'),
        StoragePaths__Temp: path.join(owned, name, 'uploads'), ...settings
      }
    });
    fs.closeSync(fd); processes.push(child);
    const probe = createHttpClient({ probe: { timeoutMs: 1000 } });
    for (let attempt = 0; attempt < 100; attempt++) {
      assert.equal(child.exitCode, null, 'API propia terminó antes de readiness');
      const response = await probe.request({ method: 'GET', url: url + '/api/radicacion/estados/1001/politica-terminacion' });
      if (response.statusCode === 401) return { url, log };
      await wait(250);
    }
    throw new Error('API propia no alcanzó readiness');
  }
  try {
    report.authorization = { account: authorization.account, fixtureScope: authorization.fixtureScope, approvedByUser: true, supervised: true };
    report.binarySha256 = crypto.createHash('sha256').update(fs.readFileSync(binary)).digest('hex');
    report.sources = ['MiApp.Models', 'MiApp.Repository', 'MiApp.Services', 'DocuArchi.Api'].map(repo => ({
      repo, head: run('git', ['-C', path.resolve(core, '..', repo), 'rev-parse', 'HEAD']).trim(),
      diffSha256: crypto.createHash('sha256').update(run('git', ['-C', path.resolve(core, '..', repo), 'diff', '--no-ext-diff', 'HEAD', '--', '*.cs'])).digest('hex')
    }));
    save();
    run('docker', ['info', '--format', '{{.ServerVersion}}']);
    require('dotenv').config({ path: path.join(core, 'Tools/e2e-agent/.env'), quiet: true });
    assert.equal((process.env.E2E_USER || '').toUpperCase(), authorization.account.toUpperCase(), 'La cuenta configurada debe ser la autorizada');
    for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) {
      process.env[prefix+'_USER'] = process.env.E2E_USER;
      process.env[prefix+'_PASSWORD'] = process.env.E2E_PASSWORD;
    }
    const config = configForAuthProfile(loadConfig(path.join(core, 'Tools/e2e-agent/config.scrum402.local.json')), 'instrumentosManager');
    // Usar el login real ya configurado; no iniciar un host con conexiones documentales reales.
    config.baseUrl = process.env.SCRUM488_LOGIN_BASE_URL || config.baseUrl;
    const loginUrl = new URL(config.baseUrl);
    assert(['localhost','127.0.0.1','[::1]'].includes(loginUrl.hostname), 'Login local autorizado requerido');
    const auth = await login(config, createHttpClient(config));
    const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
    const claim = name => Object.entries(claims).find(([key]) => key.toLowerCase() === name.toLowerCase())?.[1];
    const user = Number(claim('usuarioid') || claim('uid')), workflowUser = Number(claim('IdUsuarioWorkflow'));
    const daAlias = claim('defaulalias'), wfAlias = claim('defaulaliaswf');
    assert(Number.isSafeInteger(user) && user > 0 && Number.isSafeInteger(workflowUser) && workflowUser > 0);
    for (const alias of [daAlias, wfAlias]) assert(/^[A-Za-z_][A-Za-z0-9_]*$/.test(alias), 'Aliases reales requeridos');
    // Se leen claves privadas en memoria. Nunca se guardan ni imprimen.
    const jwt = {};
    for (const name of ['appsettings.json', 'appsettings.Development.json']) {
      const file = path.join(apiRoot, name); if (!fs.existsSync(file)) continue;
      const section = fs.readFileSync(file, 'utf8').match(/"Jwt"\s*:\s*\{([^}]+)\}/);
      if (section) for (const key of ['Key', 'Issuer', 'Audience']) {
        const match = section[1].match(new RegExp('"' + key + '"\\s*:\\s*("(?:\\\\.|[^"\\\\])*")'));
        if (match) jwt[key] = JSON.parse(match[1]);
      }
    }
    assert(jwt.Key && jwt.Issuer && jwt.Audience, 'Configuración JWT privada no disponible');
    run('docker', ['run', '-d', '--name', marker, '--label', 'scrum488.owner=' + marker,
      '-e', 'MYSQL_ROOT_PASSWORD', '-e', 'MYSQL_DATABASE=' + database, '-p', '127.0.0.1::3306', 'mysql:5.7'],
      { env: { ...process.env, MYSQL_ROOT_PASSWORD: password } }); created = true;
    const port = inspectOwner().NetworkSettings.Ports['3306/tcp'][0].HostPort;
    let ready = false;
    for (let attempt = 0; attempt < 100; attempt++) { try { sql('SELECT 1;'); ready = true; break; } catch { await wait(400); } }
    assert(ready, 'MySQL propio no listo');
    const canonical = fs.readFileSync(path.join(core, 'Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationMySqlIntegrationTests.cs'), 'utf8');
    const schema = canonical.match(/private async Task CreateWorkflowSchemaAsync\(\)[\s\S]*?"""([\s\S]*?)"""\);/);
    assert(schema, 'Esquema MySQL canónico no encontrado'); sql(schema[1]);
    sql(`CREATE TABLE ra_rad_estados_modulo_radicacion(id_estado_radicado BIGINT PRIMARY KEY,id_tarea_workflow BIGINT,estado INT NOT NULL,id_usuario_radicado INT,system_plantilla_radicado_id_Plantilla INT,tipo_doc_entrante_id_Tipo_Doc_Entrante INT,consecutivo_radicado VARCHAR(60));
      CREATE TABLE remit_dest_interno(id_Remit_Dest_Int INT PRIMARY KEY,Relacion_Id_Usuario_Radicacion INT,Relacion_Workflow INT);
      INSERT INTO remit_dest_interno VALUES(${user},55,${workflowUser});
      CREATE TABLE tipo_doc_entrante(id_Tipo_Doc_Entrante INT PRIMARY KEY,system_plantilla_radicado_id_plantilla INT,util_tipo_modulo_envio INT,requiere_respuesta INT);
      INSERT INTO tipo_doc_entrante VALUES(9,100,2,0);
      CREATE TABLE system_plantilla_radicado(id_Plantilla INT PRIMARY KEY,Nombre_Plantilla_Radicado VARCHAR(60)); INSERT INTO system_plantilla_radicado VALUES(100,'SCRUM488');
      CREATE TABLE usuario_workflow(idU_suario INT PRIMARY KEY,Relacion_Gestion INT,Grupos_Workflow_Id_Grupo INT,Grupos_Workflow_Rutas_Workflow_id_Ruta INT,ESTADO_USUARIO INT,Nombre_Usuario VARCHAR(60));
      INSERT INTO usuario_workflow VALUES(${workflowUser},${user},1,1,1,'SCRUM488');
      CREATE TABLE rutas_workflow(ID_RUTA INT PRIMARY KEY,NOMBRE_RUTA VARCHAR(60)); INSERT INTO rutas_workflow VALUES(1,'SCRUM488');
      CREATE TABLE listado_actividades_workflow(ID_ACTIVIDAD INT PRIMARY KEY,RUTAS_WORKFLOW_ID_RUTA INT,NOMBRE_ACTIVIDAD VARCHAR(60)); INSERT INTO listado_actividades_workflow VALUES(10,1,'Origen'),(20,1,'Destino');
      CREATE TABLE grupos_workflow(ID_GRUPO INT PRIMARY KEY,Rutas_Workflow_id_Ruta INT,ID_ACTIVIDAD INT); INSERT INTO grupos_workflow VALUES(1,1,20);
      CREATE TABLE ra_cd_solicitudes_aprobacion(ID_SOLICITUDES_APROBACION BIGINT PRIMARY KEY,Ra_Respuesta_Radicado_ID_RESPUESTA_RADICADO BIGINT,FECHA_REGISTRO_APROBACION DATETIME NULL);
      CREATE TABLE ra_respuesta_radicado(ID_RESPUESTA_RADICADO BIGINT PRIMARY KEY,RADICADO VARCHAR(60),ID_TAREA_WF BIGINT,ID_RUTA_WF INT,ID_REMIT_DEST_INT INT,FECHA_RESPUETA DATETIME NULL,RADICADO_RESPUESTA VARCHAR(60),ID_IMAGEN_RESPUESTA BIGINT,GABINETE_RESPUESTA VARCHAR(60),MEDIO_ENVIO VARCHAR(60),EMPRESA_ENVIO VARCHAR(60),GUIA_ENVIO VARCHAR(60),FECHA_ENVIO DATETIME NULL,ESTADO_RESPUESTA INT,ESTADO_APROBACION INT,FECHA_REGISTRO_APROBACION DATETIME NULL,ID_SOLICITUDES_APROBACION_RESP BIGINT,ID_TIPO_DOC_RESPUESTA INT);`);
    const connection = `server=127.0.0.1;port=${port};database=${database};uid=root;pwd=${password};SslMode=Preferred;`;
    const settings = { DbEngine: 'mysql', ['ConnectionStrings__MySqlConnection_' + daAlias]: connection,
      ['ConnectionStrings__MySqlConnection_' + wfAlias]: connection,
      DataProtection__KeysPath: path.join(owned, 'keys'), FeatureFlags__RADICACION_TERMINATION_POLICY: 'true',
      WorkflowTermination__ManagedDestinationPreviewToken__TimeToLive: '00:05:00', WorkflowTermination__ManagedDestinationPreviewToken__SharedKeyRingConfirmed: 'true' };
    // El worker de recuperación enumera todos los aliases: redirigirlos todos, incluidos los no usados por el GET.
    const configuredKeys = new Set();
    for (const name of ['appsettings.json','appsettings.Production.json','appsettings.Development.json']) {
      const file = path.join(apiRoot,name);
      if(fs.existsSync(file)) for(const key of connectionKeys(fs.readFileSync(file,'utf8'))) configuredKeys.add(key);
    }
    for(const key of Object.keys(process.env)) {
      const match=key.match(/^(?:(?:ASPNETCORE|DOTNET)_)?ConnectionStrings(?:__|:)(.+)$/i);
      if(match) configuredKeys.add(match[1]);
    }
    assert(configuredKeys.size>0,'Catálogo de conexiones requerido para aislamiento completo');
    for(const key of configuredKeys) settings['ConnectionStrings__'+key]=connection;
    for (const [key, value] of Object.entries(jwt)) settings['Jwt__' + key] = value;
    const api = await host('production', 'Production', settings);
    const disabled = await host('disabled', 'Production', { ...settings, FeatureFlags__RADICACION_TERMINATION_POLICY: 'false' });
    const client = createHttpClient({ probe: { timeoutMs: 20000 } });
    const tables = ['inicio_tareas_workflow','estados_tarea_workflow','ra_rad_estados_modulo_radicacion','ra_respuesta_radicado','ra_cd_solicitudes_aprobacion','tipo_doc_entrante','remit_dest_interno','usuario_workflow','grupos_workflow','wf_log_workflow','workflow_terminaciones_idempotencia'];
    const snapshot = () => crypto.createHash('sha256').update(tables.map(table => sql('SELECT * FROM '+table+' ORDER BY 1;')).join('\n')).digest('hex');
    const reset = () => sql(`DELETE FROM ra_cd_solicitudes_aprobacion; DELETE FROM ra_respuesta_radicado; DELETE FROM ra_rad_estados_modulo_radicacion; DELETE FROM estados_tarea_workflow; DELETE FROM inicio_tareas_workflow;
      UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2,requiere_respuesta=0;
      UPDATE remit_dest_interno SET Relacion_Id_Usuario_Radicacion=55,Relacion_Workflow=${workflowUser};
      UPDATE usuario_workflow SET Relacion_Gestion=${user},Grupos_Workflow_Id_Grupo=1;
      INSERT INTO inicio_tareas_workflow VALUES(501,1,NOW(),0,1);
      INSERT INTO estados_tarea_workflow VALUES(901,501,1,10,${workflowUser},0,0,0,0,0,NOW(),NOW(),NULL,NULL,NULL,0,0);
      INSERT INTO ra_rad_estados_modulo_radicacion VALUES(1001,501,0,55,100,9,'SCRUM488_OWNED');`);
    const responseReady = () => sql(`INSERT INTO ra_respuesta_radicado VALUES(601,'SCRUM488_OWNED',501,1,${user},NOW(),'SCRUM488_RESPONSE',2,'OWNED','ELECTRONICO',NULL,NULL,NULL,2,NULL,NULL,NULL,1);`);
    async function get(group, name, status, technicalCode, host = api, id = 1001, mode) {
      report.activeScenario = {group,name}; save();
      assert([1001,9999].includes(id), 'Solo IDs propios o ausentes de la base aislada');
      const before = snapshot();
      const response = await client.request({ method: 'GET', url: host.url+`/api/radicacion/estados/${id}/politica-terminacion`, headers:{ Authorization:'Bearer '+auth.token } });
      assert.equal(response.statusCode, status, name+' HTTP');
      const body = response.data; assert(body && typeof body === 'object' && body.meta, name+' envelope');
      const after = snapshot(); assert.equal(after, before, name+' GET no escribe');
      const requestId = body.meta.RequestId; assert(/^[A-Za-z0-9._:-]{1,128}$/.test(requestId));
      if(status>=400) {
        assert(body.message.includes(requestId));
        assert.equal(body.meta.Metadata.TechnicalCode, technicalCode, name+' causa');
        assert(body.meta.Metadata.TechnicalDetail.includes('(motivo:'));
        assert(body.meta.Metadata.TechnicalDetail.length<=512);
        assert(body.errors[0].Code && body.errors[0].UserMessage);
      } else { assert.equal(body.success,true); assert.equal(body.data.Mode,mode); }
      if(mode==='WorkflowManagedDestination') {
        assert(body.data.Workflow.ManagedDestinationPreview.PreviewToken.length>20);
        assert.equal(body.data.Workflow.ManagedDestinationPreview.DestinationLabel,'SCRUM488 - Destino');
        assert.equal(body.data.NextAction.CommandUri,'/api/workflow/tareas/501/terminaciones');
      }
      if(mode==='WorkflowConnectorSelection') assert.equal(body.data.Workflow.TransitionsPreviewUri,'/api/workflow/tareas/501/transiciones');
      const serialized=JSON.stringify(body);
      for(const secret of [password,auth.token,jwt.Key,'MySqlException','unavailable_sensitive_column','SELECT secret','Password=']) assert(!serialized.includes(secret),name+' no filtra datos');
      await wait(100);
      const lines=fs.readFileSync(host.log,'utf8').split(/\r?\n/).filter(Boolean).flatMap(line=>{try{return [JSON.parse(line)];}catch{return [];}});
      const entry=lines.find(line=>line.Category?.endsWith('RadicationCompletionPolicyController') && line.State?.RequestId===requestId);
      assert(entry,'Log HTTP correlacionado requerido');
      for(const field of ['Stage','Operation','MetaStatus','DurationMs']) assert(Object.hasOwn(entry.State,field));
      if(status>=400) { assert.equal(entry.State.ErrorCode,body.errors[0].Code); assert.equal(entry.State.Stage,body.meta.Metadata.Stage); assert.equal(entry.State.Operation,body.meta.Metadata.Operation); }
      if(name!=='disabled') assert.equal(entry.State.UsuarioId,user);
      report.scenarios.push({group,name,http:status,publicCode:body.errors?.[0]?.Code,technicalCode:body.meta.Metadata?.TechnicalCode,requestId,hostIdHasColon:requestId.includes(':'),before,after,correlated:true}); save();
    }
    reset(); await get(1,'disabled',503,'RADICATION_POLICY_FEATURE_DISABLED',disabled);
    await get(1,'missing',404,'RADICATION_RECORD_NOT_FOUND',api,9999);
    sql('UPDATE ra_rad_estados_modulo_radicacion SET estado=1;'); await get(1,'inactive',404,'RADICATION_RECORD_NOT_ACTIVE');
    reset(); sql('UPDATE ra_rad_estados_modulo_radicacion SET id_tarea_workflow=0;'); await get(2,'task-link',409,'RADICATION_TASK_LINK_MISSING');
    reset(); sql('UPDATE estados_tarea_workflow SET FECHA_SELECCION=NULL;'); await get(2,'lookup-excluded',409,'WORKFLOW_TASK_LOOKUP_EMPTY');
    reset(); sql(`UPDATE ra_rad_estados_modulo_radicacion SET id_usuario_radicado=56;`); await get(3,'owner-da',403,'RADICATION_RECORD_OWNER_DENIED');
    reset(); sql(`UPDATE estados_tarea_workflow SET Id_Usuario=${workflowUser+1000000};`); await get(3,'owner-wf',409,'WORKFLOW_TASK_OWNER_DENIED');
    reset(); sql(`UPDATE usuario_workflow SET Relacion_Gestion=${user+1000000};`); await get(3,'identity-unavailable',409,'WORKFLOW_IDENTITY_UNAVAILABLE');
    reset(); sql('UPDATE tipo_doc_entrante SET requiere_respuesta=1;'); await get(4,'response-required',503,'WORKFLOW_MANAGED_RESPONSE_REQUIRED');
    responseReady(); sql('UPDATE ra_respuesta_radicado SET FECHA_RESPUETA=NULL;'); await get(4,'response-incomplete',503,'WORKFLOW_MANAGED_RESPONSE_INCOMPLETE');
    sql('UPDATE ra_respuesta_radicado SET FECHA_RESPUETA=NOW(); INSERT INTO ra_cd_solicitudes_aprobacion VALUES(1,601,NULL);'); await get(4,'approval',503,'WORKFLOW_MANAGED_APPROVAL_PENDING');
    sql('DELETE FROM ra_cd_solicitudes_aprobacion; UPDATE remit_dest_interno SET Relacion_Workflow=0;'); await get(4,'destination',503,'WORKFLOW_MANAGED_DESTINATION_INVALID');
    reset(); sql('ALTER TABLE ra_rad_estados_modulo_radicacion CHANGE COLUMN estado unavailable_sensitive_column INT NOT NULL;');
    try { await get(5,'real-schema-fault',404,'WORKFLOW_RADICACION_PREPARATION_QUERY_FAILED'); }
    finally { sql('ALTER TABLE ra_rad_estados_modulo_radicacion CHANGE COLUMN unavailable_sensitive_column estado INT NOT NULL;'); }
    reset(); await get(6,'manual-route',200,undefined,api,1001,'WorkflowConnectorSelection');
    sql(`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=7,ID_ACTIVIDAD_FLUJO_TRABAJO=8,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=${workflowUser};`);
    await get(6,'manual-flow',200,undefined,api,1001,'WorkflowConnectorSelection');
    reset(); sql('UPDATE tipo_doc_entrante SET requiere_respuesta=1;'); responseReady(); await get(6,'managed',200,undefined,api,1001,'WorkflowManagedDestination');
    reset(); sql('UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=3;'); await get(6,'close',200,undefined,api,1001,'CloseRadication');
    assert(report.scenarios.some(s=>s.hostIdHasColon),'ID real Kestrel con dos puntos requerido');
    const logs=fs.readFileSync(api.log,'utf8')+fs.readFileSync(disabled.log,'utf8');
    for(const secret of [password,auth.token,jwt.Key,'unavailable_sensitive_column','MySqlException','SELECT secret','Password=']) assert(!logs.includes(secret),'Logs sin secretos ni detalle crudo');
    for(const group of [1,2,3,4,5,6]) assert(report.scenarios.some(s=>s.group===group),'Grupo requerido '+group);
    report.groups=[1,2,3,4,5,6,7].map(group=>({group,status:'passed',evidence:group===7?'Todas las respuestas Production correlacionadas y logs sanitizados':'Escenarios del grupo'}));
    delete report.activeScenario;
    report.status='passed'; report.environment={api:'Production',database:'disposable-mysql-5.7',authentication:'real-login'};
  } catch(error) {
    report.status='failed'; report.failure={type:error.name,code:error.code||'LIVE_ASSERTION_FAILED'};
    // No propagar objetos de auth/HTTP/procesos que puedan contener credenciales o stdout del proveedor.
    throw new Error('SCRUM488_LIVE_FAILED: '+error.name+'; consultar reporte sanitizado y aserción bajo supervisión');
  } finally {
    for(const child of processes) if(child.exitCode===null) { child.kill(); await Promise.race([once(child,'exit'),wait(3000)]); }
    if(created) { inspectOwner(); run('docker',['rm','-f',marker]); report.ownedContainerRemoved=true; }
    save();
  }
});
