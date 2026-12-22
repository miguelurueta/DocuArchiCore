'use strict';

// Reutiliza login, cliente HTTP y oráculo SQL del agente existente.
// Solo lee datos de negocio existentes. El login real conserva sus efectos normales de sesión.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const net = require('node:net');
const { once } = require('node:events');
const { resolveEnvPlaceholders, validateConfig } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const { leerSql } = require('./run-scrum495-contextos-real.cjs');
const { esConexionLocal } = require('./src/scrum495ConfiguracionHost');
const root = path.resolve(__dirname, '../..');
const api = path.resolve(root, '../DocuArchi.Api');
const endpoint = '/api/GestionCorrespondencia/solicitudes/contexto-documental';
const docs = path.join(root, 'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Evidencias/E2E-Datos-Existentes');
const sha = value => crypto.createHash('sha256').update(typeof value === 'string' || Buffer.isBuffer(value) ? value : JSON.stringify(value)).digest('hex');
const textoSql = value => "'" + String(value).replaceAll("'", "''").replaceAll('\\', '\\\\') + "'";
const identificador = value => { if (!/^[A-Za-z0-9_]{1,80}$/.test(value)) throw Error('SQL_IDENTIFIER_INVALID'); return '`' + value + '`'; };
const esperar = ms => new Promise(resolve => setTimeout(resolve, ms));

// Criterios reutilizados de scrum407ListaDocumentosWorkflow.live.e2e.test.js:
// identidad Gestión/WF persistida, asignación directa, actividad y estado operativo.
function descubrirWorkflow(conexiones, usuario, gabinete) {
  const [gestion] = leerSql(conexiones.MySqlConnection_DA,
    [`SELECT Relacion_Workflow AS usuarioWorkflow FROM remit_dest_interno WHERE id_Remit_Dest_Int=${usuario} LIMIT 2`]);
  const usuarioWorkflow = Number(gestion[0]?.usuarioWorkflow);
  if (gestion.length !== 1 || !Number.isSafeInteger(usuarioWorkflow) || usuarioWorkflow <= 0) return null;
  const [identidad] = leerSql(conexiones.MySqlConnection_WF,
    [`SELECT u.Grupos_Workflow_Rutas_Workflow_id_Ruta AS ruta,g.id_Actividad AS actividad,r.Nombre_Ruta AS nombreRuta FROM usuario_workflow u INNER JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo INNER JOIN rutas_workflow r ON r.id_Ruta=u.Grupos_Workflow_Rutas_Workflow_id_Ruta WHERE u.idU_suario=${usuarioWorkflow} LIMIT 2`]);
  if (identidad.length !== 1) return null;
  const ruta = Number(identidad[0].ruta), actividad = Number(identidad[0].actividad);
  if (!Number.isSafeInteger(ruta) || ruta <= 0 || !Number.isSafeInteger(actividad) || actividad <= 0) return null;
  const tabla = identificador('DAT_ADIC_TAR' + identidad[0].nombreRuta);
  const [tareas] = leerSql(conexiones.MySqlConnection_WF,
    [`SELECT etw.Inicio_Tareas_Workflow_id_Tarea AS tarea,DAT.RADICADO AS radicado,DAT.estado_modulo_radicado AS estadoModulo,agw.Tipo_Actividad AS tipoActividad FROM estados_tarea_workflow etw INNER JOIN ${tabla} DAT ON DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea INNER JOIN listado_actividades_workflow law ON law.Id_Actividad=etw.Id_Actividad INNER JOIN actividades_generales_workflow agw ON agw.Id_Actividad_General=law.Actividades_Generales_Workflow_Id_Actividad_General INNER JOIN configuracion_gabinete c ON c.id_Gabinete=DAT.ID_GABINETE WHERE etw.id_usuario=${usuarioWorkflow} AND etw.id_actividad=${actividad} AND etw.estado_tarea=0 AND etw.ESTADO_ACTIVIDA_MODULO_RAD=0 AND etw.Fecha_Seleccion IS NULL AND etw.Fecha_Fin IS NULL AND c.Nombre_Gabinete=${textoSql(gabinete)} AND COALESCE(TRIM(DAT.RADICADO),'')<>'' ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC LIMIT 100`]);
  const tarea = tareas.find(t => tareas.filter(x => Number(x.tarea) === Number(t.tarea)).length === 1
    && (Number(t.estadoModulo) === 1 || Number(t.estadoModulo) === 0 || String(t.tipoActividad).toUpperCase() === 'ENLASE'));
  return tarea ? { resolutionSource: 'WORKFLOW', radicado: tarea.radicado, idRutaWorkflow: ruta,
    idTareaWorkflow: Number(tarea.tarea), workflowAccessMode: Number(tarea.estadoModulo) === 1 ? 'GESTION_RESPUESTA' : 'WORKFLOW_INBOX' } : null;
}

async function main() {
  if (!process.argv.includes('--live') || !process.argv.includes('--existing-data-authorized')) throw Error('EXPLICIT_EXISTING_DATA_AUTHORIZATION_REQUIRED');
  const indiceScope = process.argv.indexOf('--scope-key');
  const scopeSeleccionado = indiceScope >= 0 ? process.argv[indiceScope + 1] : null;
  if (indiceScope >= 0 && (!scopeSeleccionado || scopeSeleccionado.length > 120 || scopeSeleccionado !== scopeSeleccionado.trim()
      || /[\u0000-\u001f]/.test(scopeSeleccionado))) throw Error('EXPLICIT_SCOPE_KEY_INVALID');
  const indiceRadicado = process.argv.indexOf('--radicado');
  const radicadoSeleccionado = indiceRadicado >= 0 ? process.argv[indiceRadicado + 1] : null;
  if (indiceRadicado >= 0 && (!radicadoSeleccionado || radicadoSeleccionado.length > 100 || /[\u0000-\u001f]/.test(radicadoSeleccionado)))
    throw Error('EXPLICIT_RADICADO_INVALID');
  const paraScrum433 = process.argv.includes('--scrum433');
  const destinoEvidencia = paraScrum433
    ? path.join(root, 'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/Evidencias/E2E-Contexto-Existente')
    : docs;
  const marca = new Date().toISOString().replaceAll(':', '-') + '-' + crypto.randomBytes(3).toString('hex');
  const salida = path.join(destinoEvidencia, marca), privado = path.join(root, '.tmp/scrum431-e2e', marca);
  fs.mkdirSync(salida, { recursive: true }); fs.mkdirSync(privado, { recursive: true });
  const informe = { issueKey: paraScrum433 ? 'SCRUM-433' : 'SCRUM-431', sourceRunner: 'Tools/e2e-agent/run-scrum431-existing-data.cjs', status: 'running', startedAtUtc: new Date().toISOString(),
    hostingEnvironment: 'Production', syntheticJwt: false, mocks: false, clonedDatabase: false,
    businessWritesExecuted: 0, sqlExecutedByRunner: 'SELECT only', textPreparationIntegrated: false,
    realLogins: 0, exchanges: [], snapshots: [], gaps: [], runnerSha256: sha(fs.readFileSync(__filename)) };
  let proceso, origen, conexion, snapshots;
  const guardar = () => fs.writeFileSync(path.join(salida, 'resultado.json'), JSON.stringify(informe, null, 2) + '\n');
  const sql = consultas => leerSql(conexion, consultas);
  const intercambio = async (cliente, nombre, entrada, token, esperado) => {
    const respuesta = await cliente.request({ method: 'POST', url: origen + endpoint,
      headers: { 'Content-Type': 'application/json', ...(token ? { Authorization: 'Bearer ' + token } : {}) }, data: entrada });
    const registro = { name: nombre, request: { method: 'POST', path: endpoint, body: entrada },
      response: { httpStatus: respuesta.statusCode, requestId: respuesta.headers?.['x-request-id'], body: respuesta.data },
      expectedHttpStatus: esperado, passed: respuesta.statusCode === esperado };
    informe.exchanges.push(registro); guardar();
    if (!registro.passed) throw Error('HTTP_EXPECTATION_FAILED_' + nombre);
    const texto = JSON.stringify(respuesta.data);
    if (/password|connectionstring|physicalpath|SqlGeneral|stacktrace/i.test(texto)) throw Error('PUBLIC_CONTRACT_LEAK');
    if (!respuesta.data?.meta?.RequestId || respuesta.headers?.['x-request-id'] !== respuesta.data.meta.RequestId)
      throw Error('HTTP_CORRELATION_FAILED');
    return respuesta;
  };
  try {
    const produccion = JSON.parse(fs.readFileSync(path.join(api, 'appsettings.Production.json'), 'utf8').replace(/^\uFEFF/, ''));
    if (!Object.values(produccion.ConnectionStrings || {}).every(esConexionLocal)) throw Error('LOCAL_DATABASES_REQUIRED');
    conexion = produccion.ConnectionStrings.MySqlConnection_DA;
    const helperDll = path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
    if (fs.existsSync(helperDll)) process.env.SCRUM307_MYSQL_DATA_DLL = helperDll;
    const [tablas] = sql(["SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_respuesta_radicado','ra_rad_estados_modulo_radicacion','ra_docproc_storage_policy','ra_docproc_storage_intent') ORDER BY TABLE_NAME"]);
    const nombres = tablas.map(t => t.TABLE_NAME);
    const tablasScope = nombres.filter(t => ['ra_docproc_storage_policy','ra_docproc_storage_intent'].includes(t));
    const scopes = tablasScope.length ? sql([tablasScope.map(t => 'SELECT DISTINCT scope_key FROM ' + identificador(t)).join(' UNION ')])[0] : [];
    if (scopeSeleccionado && !scopes.some(s => s.scope_key === scopeSeleccionado)) throw Error('EXISTING_SCOPE_KEY_REQUIRED');
    if (scopeSeleccionado) informe.scopeConfiguration = { source: 'existing persisted scope selected for this execution', scopeKeySha256: sha(scopeSeleccionado), configuredInOwnedHostOnly: true };
    else if (scopes.length === 1) informe.scopeConfiguration = { source: 'unique existing storage scope in current database', configuredInOwnedHostOnly: true };
    else informe.gaps.push(scopes.length ? 'STORAGE_SCOPE_AMBIGUOUS' : 'STORAGE_SCOPE_NOT_CONFIGURED');
    const configuracion = JSON.parse(fs.readFileSync(path.join(__dirname, 'config.local.json'), 'utf8'));
    configuracion.auth = resolveEnvPlaceholders(configuracion.auth); delete configuracion.authProfiles;
    validateConfig(configuracion);
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    const puerto = listener.address().port; await new Promise(resolve => listener.close(resolve));
    origen = 'http://127.0.0.1:' + puerto; configuracion.baseUrl = origen;
    const entorno = { ...process.env, DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production', DbEngine: 'mysql',
      EmailDispatch__Broker__UseAzureServiceBus: 'false', DocumentProcessing__OcrWorker__Enabled: 'false',
      DocumentProcessing__OfficeWorker__Enabled: 'false', Logging__EventLog__LogLevel__Default: 'None',
      RuntimePaths__Root: privado, DataProtection__KeysPath: path.join(privado, 'keys') };
    for (const [nombre, valor] of Object.entries(produccion.ConnectionStrings)) entorno['ConnectionStrings__' + nombre] = valor;
    for (const [nombre, valor] of Object.entries(produccion.Jwt)) entorno['Jwt__' + nombre] = valor;
    if (scopeSeleccionado || scopes.length === 1) entorno.DocumentProcessing__StorageIntegration__BaseScopes__DA = scopeSeleccionado || scopes[0].scope_key;
    for (const nombre of ['Temp', 'Uploads', 'Avatars', 'Exports', 'Logs']) {
      const carpeta = path.join(privado, nombre); fs.mkdirSync(carpeta, { recursive: true }); entorno['StoragePaths__' + nombre] = carpeta;
    }
    const runtime = path.join(api, 'bin/Debug/net10.0');
    informe.runtimeHashes = Object.fromEntries(['DocuArchi.Api','MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs']
      .map(nombre => [nombre, sha(fs.readFileSync(path.join(runtime, nombre + '.dll')))]));
    const fd = fs.openSync(path.join(privado, 'api.private.log'), 'w');
    try { proceso = cp.spawn('dotnet', [path.join(runtime, 'DocuArchi.Api.dll'), '--urls', origen],
      { cwd: api, env: entorno, windowsHide: true, stdio: ['ignore', fd, fd] }); }
    finally { fs.closeSync(fd); }
    proceso.on('error', () => {});
    informe.ownedProcessId = proceso.pid; guardar();
    const cliente = createHttpClient(configuracion);
    let disponible = false;
    const limiteInicio = Date.now() + 60000;
    for (let intento = 0; intento < 120 && Date.now() < limiteInicio; intento++) {
      if (proceso.exitCode !== null) throw Error('OWNED_API_EXITED');
      const prueba = await cliente.request({ method: 'POST', url: origen + endpoint, data: {} });
      if (prueba.statusCode === 401) { disponible = true; break; }
      await esperar(250);
    }
    if (!disponible) throw Error('OWNED_API_NOT_READY');
    const sesion = await login(configuracion, cliente); informe.realLogins++;
    const claims = JSON.parse(Buffer.from(sesion.token.split('.')[1], 'base64url').toString('utf8'));
    const radicador = Number(claims.IdUsuarioRadicador), usuario = Number(claims.usuarioid);
    if (!Number.isSafeInteger(radicador) || radicador <= 0 || !Number.isSafeInteger(usuario) || usuario <= 0) throw Error('REAL_ACTOR_CLAIMS_REQUIRED');
    informe.actor = { usuarioId: usuario, idUsuarioRadicador: radicador, idUsuarioDa: Number(claims.IdUsuarioDa) };
    const filtroRadicado = radicadoSeleccionado ? ' AND r.consecutivo_radicado=' + textoSql(radicadoSeleccionado) : '';
    const [candidatas] = sql([`SELECT r.consecutivo_radicado AS radicado,CASE t.tipo_tramite_entrante_saliente WHEN 1 THEN 'entrante' WHEN 2 THEN 'saliente' END AS tipo,t.nombre_gabinete_workflow AS gabinete FROM ra_rad_estados_modulo_radicacion r INNER JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante WHERE r.id_usuario_radicado=${radicador} AND t.tipo_tramite_entrante_saliente IN (1,2) AND TRIM(t.nombre_gabinete_workflow)<>''${filtroRadicado} ORDER BY r.id_estado_radicado DESC LIMIT 15`]);
    if (!candidatas.length) throw Error('REAL_RADICACION_FIXTURE_UNAVAILABLE');
    const candidata = candidatas.find(c => /^[A-Za-z0-9_]{1,80}$/.test(c.gabinete));
    if (!candidata) throw Error('REAL_CABINET_FIXTURE_UNAVAILABLE');
    const gabinete = identificador(candidata.gabinete), radicadoSql = textoSql(candidata.radicado);
    snapshots = [
      `SELECT ID,DBT,PAG,TIPODOCUMENTO,ESTADO_FIRMA_DIGITAL,ENLASE FROM ${gabinete} WHERE ENLASE=${radicadoSql} ORDER BY ID`,
      `SELECT ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_AREA,ID_RUTA_WF,ID_TAREA_WF,GABINETE,ID_IMAGEN,UPDATED_AT FROM ra_respuesta_radicado WHERE RADICADO=${radicadoSql} ORDER BY ID_RESPUESTA_RADICADO`,
      `SELECT consecutivo_radicado,id_usuario_radicado,id_tarea_workflow,tipo_doc_entrante_id_Tipo_Doc_Entrante FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado=${radicadoSql} ORDER BY id_estado_radicado`
    ];
    const antes = sql(snapshots);
    fs.writeFileSync(path.join(salida, 'tablas-antes.json'), JSON.stringify({ tables: [candidata.gabinete, 'ra_respuesta_radicado','ra_rad_estados_modulo_radicacion'], rows: antes }, null, 2));
    if (scopeSeleccionado) {
      const [vinculos] = sql([`SELECT scope_key,cabinet,document_id,status FROM ra_docproc_storage_intent WHERE scope_key=${textoSql(scopeSeleccionado)} AND cabinet=${textoSql(candidata.gabinete)} ORDER BY id DESC LIMIT 100`]);
      const vinculado = vinculos.find(v => antes[0].some(d => Number(d.ID) === Number(v.document_id)));
      if (!vinculado) throw Error('EXISTING_SCOPE_FIXTURE_LINK_REQUIRED');
      informe.scopeConfiguration.persistedFixture = vinculado;
    }
    informe.snapshotBefore = { sha256: sha(antes), selectedRadicado: candidata.radicado,
      tables: [candidata.gabinete, 'ra_respuesta_radicado','ra_rad_estados_modulo_radicacion'],
      rowsPerTable: antes.map(filas => filas.length), sourceDocumentIds: antes[0].map(fila => fila.ID) };
    informe.fixture = candidata;
    await intercambio(cliente, 'sin-autenticacion', {}, null, 401);
    await intercambio(cliente, 'request-sin-referencias', {}, sesion.token, 400);
    await intercambio(cliente, 'identificador-cero', { idRespuestaRadicado: 0 }, sesion.token, 400);
    const entrada = { radicado: candidata.radicado, resolutionSource: 'RADICACION', tipo: candidata.tipo, limits: { maxDocuments: 2 } };
    const lectura = await intercambio(cliente, 'radicacion-sin-id-respuesta', entrada, sesion.token, 200);
    const contexto = lectura.data?.data?.agentContext;
    if (!['partial','empty'].includes(contexto?.contextStatus)) throw Error('BASE_CONTEXT_STATE_INVALID');
    if (lectura.data.data.documents.length && contexto.contextStatus !== 'partial') throw Error('METADATA_CANNOT_BE_READY');
    for (const documento of lectura.data.data.documents) {
      if (!/^[a-f0-9]{64}$/.test(documento.stableSourceId) || documento.fragments.length || documento.summary !== null
          || documento.sourceVersion !== null || documento.extractionRef !== null) throw Error('BASE_DOCUMENT_CONTRACT_INVALID');
    }
    await intercambio(cliente, 'radicacion-id-respuesta-null', { ...entrada, idRespuestaRadicado: null }, sesion.token, 200);
    await intercambio(cliente, 'limite-no-admitido', { ...entrada, limits: { maxDocuments: 101 } }, sesion.token, 400);
    await intercambio(cliente, 'respuesta-inexistente', { idRespuestaRadicado: 4294967295 }, sesion.token, 404);
    const [respuestasActor] = sql([`SELECT ID_RESPUESTA_RADICADO AS idRespuestaRadicado,RADICADO AS radicado,ID_RUTA_WF AS idRutaWorkflow,ID_TAREA_WF AS idTareaWorkflow FROM ra_respuesta_radicado WHERE ID_REMIT_DEST_INT=${usuario} ORDER BY ID_RESPUESTA_RADICADO DESC LIMIT 6`]);
    if (respuestasActor.length) {
      informe.fixtureDiscovery = [];
      let seleccion;
      for (const candidataRespuesta of respuestasActor) {
        const entradaRespuesta = { idRespuestaRadicado: candidataRespuesta.idRespuestaRadicado };
        const observada = await cliente.request({ method: 'POST', url: origen + endpoint, headers: { Authorization: 'Bearer ' + sesion.token }, data: entradaRespuesta });
        if (observada.statusCode === 200) { seleccion = candidataRespuesta; break; }
        informe.fixtureDiscovery.push({ request: entradaRespuesta, httpStatus: observada.statusCode,
          code: observada.data?.errors?.[0]?.Code, disposition: 'not_an_accredited_positive_fixture' }); guardar();
        if (![403,404,409].includes(observada.statusCode)) throw Error('RESPONSE_FIXTURE_DISCOVERY_UNEXPECTED_FAILURE');
      }
      if (seleccion) {
        await intercambio(cliente, 'gestion-respuesta-con-id', { idRespuestaRadicado: seleccion.idRespuestaRadicado }, sesion.token, 200);
        await intercambio(cliente, 'gestion-respuesta-sin-id', { resolutionSource: 'GESTION_RESPUESTA', radicado: seleccion.radicado }, sesion.token, 200);
        await intercambio(cliente, 'respuesta-radicado-discordante', { idRespuestaRadicado: seleccion.idRespuestaRadicado, radicado: candidata.radicado }, sesion.token, 409);
      } else informe.gaps.push('GESTION_RESPUESTA_POSITIVE_FIXTURE_NOT_ACCREDITED');
    } else informe.gaps.push('GESTION_RESPUESTA_FIXTURE_UNAVAILABLE');
    const workflow = descubrirWorkflow(produccion.ConnectionStrings, usuario, candidata.gabinete);
    if (workflow) await intercambio(cliente, 'workflow-sin-id-respuesta', workflow, sesion.token, 200);
    else informe.gaps.push('WORKFLOW_POSITIVE_REAL_FIXTURE_NOT_EXECUTED');
    informe.status = informe.gaps.length ? 'passed_with_coverage_gaps' : 'passed';
  } catch (error) {
    informe.status = 'blocked_or_failed';
    const codigo = String(error?.message || 'UNKNOWN_FAILURE').toUpperCase();
    informe.errorCode = /^[A-Z0-9_-]{1,100}$/.test(codigo) ? codigo : 'CONTROLLED_RUNNER_FAILURE';
  } finally {
    if (snapshots && conexion) {
      try {
        const despues = sql(snapshots);
        fs.writeFileSync(path.join(salida, 'tablas-despues.json'), JSON.stringify({ tables: informe.snapshotBefore?.tables, rows: despues }, null, 2));
        informe.snapshotAfter = { sha256: sha(despues), rowsPerTable: despues.map(filas => filas.length) };
        informe.businessSnapshotUnchanged = informe.snapshotBefore?.sha256 === informe.snapshotAfter.sha256;
        if (!informe.businessSnapshotUnchanged) { informe.status = 'failed'; informe.errorCode = 'BUSINESS_SNAPSHOT_CHANGED'; }
      } catch { informe.snapshotVerificationError = 'READ_ONLY_SNAPSHOT_FAILED'; informe.status = 'failed'; }
    }
    if (proceso && proceso.exitCode === null) {
      proceso.kill(); const limite = Date.now() + 10000;
      while (proceso.exitCode === null && proceso.signalCode === null && Date.now() < limite) await esperar(100);
    }
    informe.ownedHostStopped = !proceso || proceso.exitCode !== null || proceso.signalCode !== null;
    if (!informe.ownedHostStopped) { informe.status = 'failed'; informe.errorCode = 'OWNED_HOST_NOT_STOPPED'; }
    informe.finishedAtUtc = new Date().toISOString(); guardar();
    fs.writeFileSync(path.join(salida, 'entradas-http.json'), JSON.stringify(informe.exchanges.map(e => ({ name: e.name, ...e.request })), null, 2));
    fs.writeFileSync(path.join(salida, 'salidas-http.json'), JSON.stringify(informe.exchanges.map(e => ({ name: e.name, ...e.response })), null, 2));
    fs.writeFileSync(path.join(salida, 'comando.json'), JSON.stringify({ command: ['node','Tools/e2e-agent/run-scrum431-existing-data.cjs',...process.argv.slice(2)].join(' '), runnerSha256: sha(fs.readFileSync(__filename)) }, null, 2));
  }
  console.log(JSON.stringify({ status: informe.status, errorCode: informe.errorCode, realLogins: informe.realLogins,
    exchanges: informe.exchanges.length, businessSnapshotUnchanged: informe.businessSnapshotUnchanged,
    report: path.relative(root, path.join(salida, 'resultado.json')) }));
  process.exitCode = informe.status.startsWith('passed') ? 0 : 1;
}

if (require.main === module) main().catch(() => { console.error('SCRUM431_RUNNER_FAILED'); process.exitCode = 1; });
