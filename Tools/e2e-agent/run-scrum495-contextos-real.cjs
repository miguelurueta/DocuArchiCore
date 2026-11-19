'use strict';

const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const net = require('node:net');
const { once } = require('node:events');
const { parseArgs } = require('node:util');
const { createHttpClient } = require('./src/httpClient');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { login } = require('./src/auth');
const { configString } = require('./run-scrum485-real.cjs');
const prueba = require('./src/scrum495CambioContexto');

const root = path.resolve(__dirname, '../..');
const api = path.resolve(root, '../DocuArchi.Api');
const endpoint = '/api/radicacion/radicados/autocomplete';
const evidence = path.join(root, 'Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias');
const ci = (o, k) => o?.[Object.keys(o).find(n => n.toLowerCase() === k.toLowerCase())];
const hash = value => crypto.createHash('sha256').update(Buffer.isBuffer(value) ? value : JSON.stringify(value)).digest('hex');
const esperar = ms => new Promise(resolve => setTimeout(resolve, ms));
const entero = value => { const n = Number(value); prueba.exigir(Number.isSafeInteger(n) && n > 0, 'IDENTIDAD_DE_ORACULO_INVALIDA', true); return n; };
const normalizarTexto = value => value == null || !String(value).trim() ? null : String(value);

function leerSql(connection, statements) {
  prueba.exigir(statements.every(sql => /^SELECT\s/i.test(sql) && !sql.includes(';')), 'ORACULO_SOLO_LECTURA');
  const result = cp.spawnSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(__dirname, 'src/scrum426ReadCatalog.ps1')], {
    input: JSON.stringify(statements), encoding: 'utf8', windowsHide: true, timeout: 180000,
    maxBuffer: 64 * 1024 * 1024, env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connection }
  });
  // Nunca publicar stderr, SQL ni mensajes del proveedor.
  if (result.status !== 0) {
    const error = new prueba.PruebaContextoError('LECTURA_SQL_DEL_ORACULO_FALLIDA');
    const diagnostic = String(result.stderr || '').match(/SCRUM426_READ_ONLY_BATCH_FAILED query=(\d+) type=([A-Za-z]+)(?: phase=([A-Za-z]+))?/);
    error.diagnostico = { queryIndex: diagnostic ? Number(diagnostic[1]) : null,
      helperErrorType: diagnostic?.[2] ?? null, phase: diagnostic?.[3] ?? null,
      timedOut: result.error?.code === 'ETIMEDOUT', processExitCode: result.status };
    throw error;
  }
  return JSON.parse(result.stdout.replace(/^\uFEFF/, '')).map(result => result.rows);
}

function leerConfiguracionHost() {
  const connections = {}, jwt = {};
  for (const name of ['appsettings.json', 'appsettings.Development.json']) {
    const file = path.join(api, name);
    if (!fs.existsSync(file)) continue;
    const content = fs.readFileSync(file, 'utf8');
    for (const match of content.matchAll(/"(MySqlConnection_([A-Za-z0-9_]+))"\s*:/g)) {
      connections[match[2].toUpperCase()] = configString(content, match[1]) || connections[match[2].toUpperCase()];
    }
    const section = content.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  return { connections, jwt };
}

function conexionLocal(connections, alias) {
  const connection = connections[alias];
  prueba.exigir(connection && /(?:^|;)\s*(?:server|host|data source)\s*=\s*(localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connection), 'CONEXION_LOCAL_DEL_CONTEXTO_REQUERIDA', true);
  return connection;
}

/** Oráculo independiente, limitado a las columnas documentales acreditadas para SCRUM-495. */
function crearFuente(connection, consultarSql = leerSql) {
  const [plantillas] = consultarSql(connection, ['SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla']);
  const operativa = tipo => {
    const rows = plantillas.filter(row => String(ci(row, 'Tipo_Plantilla')).trim().toUpperCase() === 'RADICACION ' + (tipo === 'entrante' ? 'ENTRANTE' : 'SALIENTE') && Number(ci(row, 'Estado_Plantilla')) === 1);
    prueba.exigir(rows.length === 1 && Number(ci(rows[0], 'util_default_radicado')) === 1, 'CONFIGURACION_OPERATIVA_NO_DISPONIBLE', true);
    return rows[0];
  };
  const tablas = [...new Set(plantillas.filter(row => Number(ci(row, 'Estado_Plantilla')) === 1 && /^RADICACION (ENTRANTE|SALIENTE)$/i.test(String(ci(row, 'Tipo_Plantilla')).trim())).map(row => String(ci(row, 'Nombre_Plantilla_Radicado'))))];
  tablas.forEach(prueba.identificarSql);
  const snapshotQueries = [
    ...tablas.map(table => 'SELECT * FROM ' + prueba.identificarSql(table) + ' ORDER BY id_Radicado'),
    ...['ra_registro_general_radicacion', 'ra_entr_relacion_radicados', 'ra_relacion_radicados_respuestas', 'ra_relacion_radicado_externo_expediente', 'system_plantilla_consecutivo_radicado', 'system_plantilla_radicado'].map(table => 'SELECT * FROM ' + table + ' ORDER BY 1'),
    "SELECT TABLE_NAME,AUTO_INCREMENT FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA=DATABASE() ORDER BY TABLE_NAME"
  ];
  const before = hash(consultarSql(connection, snapshotQueries));
  const columnasVerificadas = new Set();
  function verificarColumnas(table) {
    if (columnasVerificadas.has(table)) return;
    const [columns] = consultarSql(connection, ['SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=' + prueba.literalSql(table)]);
    const available = new Set(columns.map(row => String(ci(row, 'COLUMN_NAME')).toLowerCase()));
    prueba.exigir(['id_Radicado', 'System_Plantilla_Radicado_id_Plantilla', 'Consecutivo_Rad', 'Asunto', 'Remitente_Cor', 'Fecha_Radicado'].every(column => available.has(column.toLowerCase())), 'MAPEO_DOCUMENTAL_NO_ACREDITADO', true);
    columnasVerificadas.add(table);
  }
  function consulta(tipo, solicitud) {
    if (solicitud) solicitud = { ...solicitud, texto: solicitud.texto.trim() };
    const plantilla = solicitud ? plantillas.find(row => Number(ci(row, 'id_Plantilla')) === solicitud.idPlantilla) : operativa(tipo);
    if (!plantilla) return { solicitud, esperado: { httpStatus: 404, codigo: 'RADICADOS_AUTOCOMPLETE_PLANTILLA_NO_ENCONTRADA' } };
    if (solicitud && (String(ci(plantilla, 'Tipo_Plantilla')).trim().toUpperCase() !== 'RADICACION ' + (tipo === 'entrante' ? 'ENTRANTE' : 'SALIENTE') || Number(ci(plantilla, 'Estado_Plantilla')) !== 1 || Number(ci(operativa(tipo), 'id_Plantilla')) !== solicitud.idPlantilla)) {
      return { solicitud, esperado: { httpStatus: 400, codigo: 'RADICADOS_AUTOCOMPLETE_TIPO_INVALIDO' } };
    }
    const id = entero(ci(plantilla, 'id_Plantilla')), table = String(ci(plantilla, 'Nombre_Plantilla_Radicado'));
    const identifier = prueba.identificarSql(table);
    verificarColumnas(table);
    if (!solicitud) {
      const [candidates] = consultarSql(connection, [`SELECT d.Consecutivo_Rad FROM ${identifier} d INNER JOIN ra_registro_general_radicacion g ON g.System_Plantilla_Radicado_id_Plantilla=d.System_Plantilla_Radicado_id_Plantilla AND g.id_Radicado_plantilla=d.id_Radicado AND g.Consecutivo_Rad=d.Consecutivo_Rad AND LOWER(g.Nombre_plantilla_radicado)=LOWER(${prueba.literalSql(table)}) WHERE d.System_Plantilla_Radicado_id_Plantilla=${id} AND CHAR_LENGTH(TRIM(d.Consecutivo_Rad)) BETWEEN 2 AND 60 GROUP BY d.Consecutivo_Rad HAVING COUNT(*)=1 ORDER BY d.Consecutivo_Rad DESC LIMIT 20`]);
      for (const row of candidates) {
        const candidate = consulta(tipo, { idPlantilla: id, texto: String(ci(row, 'Consecutivo_Rad')), tipo, limite: 2 });
        if (candidate.esperado.httpStatus === 200 && candidate.esperado.items.length > 0) return candidate;
      }
      throw new prueba.PruebaContextoError('CANDIDATO_REAL_NO_DISPONIBLE', true);
    }
    const pattern = prueba.literalSql(prueba.patronContieneLiteral(solicitud.texto));
    const [rows] = consultarSql(connection, [`SELECT id_Radicado,System_Plantilla_Radicado_id_Plantilla,Consecutivo_Rad,Asunto,Remitente_Cor,DATE_FORMAT(Fecha_Radicado,'%Y-%m-%d') AS FechaCivil FROM ${identifier} WHERE System_Plantilla_Radicado_id_Plantilla=${id} AND Consecutivo_Rad LIKE ${pattern} ESCAPE '!' ORDER BY Consecutivo_Rad ASC,System_Plantilla_Radicado_id_Plantilla ASC,id_Radicado ASC LIMIT ${solicitud.limite + 1}`]);
    let references = [];
    if (rows.length) [references] = consultarSql(connection, [`SELECT id_Radicado_plantilla,System_Plantilla_Radicado_id_Plantilla,Consecutivo_Rad,Nombre_plantilla_radicado FROM ra_registro_general_radicacion WHERE System_Plantilla_Radicado_id_Plantilla=${id} AND Consecutivo_Rad IN (${rows.map(row => prueba.literalSql(ci(row, 'Consecutivo_Rad'))).join(',')})`]);
    const consistent = rows.every(row => {
      const sequence = String(ci(row, 'Consecutivo_Rad'));
      const matches = references.filter(reference => String(ci(reference, 'Consecutivo_Rad')) === sequence);
      return Number.isSafeInteger(Number(ci(row, 'id_Radicado'))) && Number(ci(row, 'id_Radicado')) > 0 && rows.filter(other => String(ci(other, 'Consecutivo_Rad')) === sequence).length === 1 && matches.length === 1 && Number(ci(matches[0], 'id_Radicado_plantilla')) === Number(ci(row, 'id_Radicado')) && String(ci(matches[0], 'Nombre_plantilla_radicado')).toLowerCase() === table.toLowerCase();
    });
    if (!consistent) return { solicitud, esperado: { httpStatus: 409, codigo: 'RADICADOS_AUTOCOMPLETE_IDENTIDAD_INCONSISTENTE' } };
    const items = rows.slice(0, solicitud.limite).map(row => ({ idRadicado: entero(ci(row, 'id_Radicado')), idPlantilla: id,
      radicado: String(ci(row, 'Consecutivo_Rad')), label: String(ci(row, 'Consecutivo_Rad')), tipo,
      asunto: normalizarTexto(ci(row, 'Asunto')), remitente: normalizarTexto(ci(row, 'Remitente_Cor')), fechaRadicacion: ci(row, 'FechaCivil') ?? null }));
    return { solicitud, esperado: { httpStatus: 200, items, hasMore: rows.length > solicitud.limite } };
  }
  return { consulta, verificarSinEscrituras() {
    const after = hash(consultarSql(connection, snapshotQueries));
    prueba.exigir(before === after, 'SNAPSHOT_DOCUMENTAL_CAMBIO');
    return { beforeSha256: before, afterSha256: after, unchanged: true, queryCount: snapshotQueries.length,
      scope: 'Tablas documentales activas, índice, relaciones, consecutivos, catálogo y auto-increments; login fuera de esta acreditación de escritura documental.' };
  } };
}

async function main(argv = process.argv.slice(2)) {
  const runDirectory = path.join(root, '.tmp', 'scrum495-contextos-' + Date.now() + '-' + crypto.randomBytes(3).toString('hex'));
  fs.mkdirSync(runDirectory, { recursive: true });
  const report = { issueKey: 'SCRUM-495', task: '8.5', acceptanceCase: 'BE-02', scope: 'preflight', status: 'running',
    startedAtUtc: new Date().toISOString(), realLogins: 0, syntheticJwt: false, cases: [], databaseWritesExecuted: 0,
    liveHttpExecuted: false, browserE2EExecuted: false, productionCodeModified: false, filtrosDePropietarioAgregados: false };
  const save = () => fs.writeFileSync(path.join(runDirectory, 'resultado.json'), JSON.stringify(report, null, 2));
  let child, baseUrl, exitCode = 0, cancelled = false, hostStartFailed = false;
  const cancelar = () => { cancelled = true; if (child && child.exitCode === null) child.kill(); };
  process.once('SIGINT', cancelar); process.once('SIGTERM', cancelar);
  const comprobarCancelacion = () => prueba.exigir(!cancelled, 'EJECUCION_CANCELADA');
  const sources = new Map(), expectedEvents = [];
  try {
    const { values } = parseArgs({ args: argv, options: {
      live: { type: 'boolean' }, 'current-test-db': { type: 'boolean' },
      'config-a': { type: 'string', default: 'Tools/e2e-agent/config.local.json' }, 'profile-a': { type: 'string' },
      'config-b': { type: 'string' }, 'profile-b': { type: 'string' },
      'tipo-a': { type: 'string', default: 'entrante' }, 'tipo-b': { type: 'string', default: 'entrante' }
    } });
    prueba.exigir(['entrante', 'saliente'].includes(values['tipo-a']) && ['entrante', 'saliente'].includes(values['tipo-b']), 'DIRECCION_DEL_ESCENARIO_INVALIDA');
    prueba.exigir(values['profile-b'] || values['config-b'], 'SEGUNDO_PERFIL_REQUERIDO', true);
    require('dotenv').config({ path: path.join(__dirname, '.env'), quiet: true });
    for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) {
      process.env[prefix + '_USER'] ??= process.env.E2E_USER;
      process.env[prefix + '_PASSWORD'] ??= process.env.E2E_PASSWORD;
    }
    let configs;
    try {
      configs = { A: configForAuthProfile(loadConfig(path.resolve(root, values['config-a'])), values['profile-a']),
        B: configForAuthProfile(loadConfig(path.resolve(root, values['config-b'] || values['config-a'])), values['profile-b']) };
    } catch { throw new prueba.PruebaContextoError('CONFIGURACION_DE_PERFILES_INCOMPLETA', true); }
    prueba.exigir(!prueba.perfilesEquivalentes(configs.A, configs.B), 'PERFILES_CONFIGURADOS_EQUIVALENTES', true);
    report.preflightReady = true;
    if (!values.live) { report.status = 'preflight_ready'; return { exitCode: 2, report, runDirectory }; }
    prueba.exigir(values['current-test-db'], 'OPT_IN_BASE_LOCAL_REQUERIDO');
    report.scope = 'real_api_database';
    const delivery = require('../jira-open/local-delivery.cjs');
    let receipt;
    try { receipt = delivery.apiCheck(root, 'SCRUM-495', path.join(api, 'DocuArchi.Api.csproj')); }
    catch { throw new prueba.PruebaContextoError('ENTREGA_LOCAL_NO_VERIFICADA', true); }
    prueba.exigir(receipt.state === 'verified', 'ENTREGA_LOCAL_NO_VERIFICADA', true);
    report.runtimeUnit = receipt.repos;
    const { connections, jwt } = leerConfiguracionHost();
    const extra = { DbEngine: 'mysql' };
    for (const alias of Object.keys(connections)) {
      // Ningún alias remoto entra al host local de la prueba.
      if (/(?:^|;)\s*(?:server|host|data source)\s*=\s*(localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connections[alias])) extra['ConnectionStrings__MySqlConnection_' + alias] = connections[alias];
      else throw new prueba.PruebaContextoError('CONFIGURACION_REMOTA_NO_ADMITIDA', true);
    }
    conexionLocal(connections, 'DA'); conexionLocal(connections, 'WF');
    for (const [key, value] of Object.entries(jwt)) extra['Jwt__' + key] = value;
    const dll = path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
    if (fs.existsSync(dll)) process.env.SCRUM307_MYSQL_DATA_DLL = dll;
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    const port = listener.address().port; await new Promise(resolve => listener.close(resolve));
    baseUrl = 'http://127.0.0.1:' + port;
    const logPath = path.join(runDirectory, 'api-private.jsonl'), fd = fs.openSync(logPath, 'w');
    child = cp.spawn('dotnet', [path.join(api, 'bin/Debug/net10.0/DocuArchi.Api.dll'), '--urls', baseUrl, '--environment', 'Production'], {
      cwd: api, windowsHide: true, stdio: ['ignore', fd, fd], env: { ...process.env, ...extra,
        DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production',
        Logging__LogLevel__Default: 'Critical', Logging__LogLevel__Microsoft: 'Critical', Logging__EventLog__LogLevel__Default: 'None',
        'Logging__LogLevel__MiApp.Services.Service.Radicacion.Radicados.Autocomplete': 'Information', Logging__Console__FormatterName: 'json',
        DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false', Radicacion__E2ERequestDump__Enabled: 'false',
        RuntimePaths__Root: path.join(runDirectory, 'runtime'), RuntimePaths__Logs: path.join(runDirectory, 'logs'), StoragePaths__Logs: path.join(runDirectory, 'logs') }
    }); fs.closeSync(fd);
    child.once('error', () => { hostStartFailed = true; });
    const client = createHttpClient({ probe: { timeoutMs: 60000, disableKeepAlive: true } });
    const readinessClient = createHttpClient({ probe: { timeoutMs: 2000, disableKeepAlive: true } });
    let ready = false;
    for (let attempt = 0; attempt < 90; attempt++) {
      comprobarCancelacion();
      prueba.exigir(!hostStartFailed && child.exitCode === null, 'HOST_TERMINO_ANTES_DE_INICIAR');
      const response = await readinessClient.request({ method: 'POST', url: baseUrl + endpoint, data: {} });
      if (response.statusCode > 0) report.liveHttpExecuted = true;
      if (response.statusCode === 401) { ready = true; break; }
      await esperar(500);
    }
    prueba.exigir(ready, 'HOST_NO_DISPONIBLE');
    const result = await prueba.ejecutarCambioContexto({
      autenticar: async etiqueta => {
        comprobarCancelacion();
        const config = structuredClone(configs[etiqueta]);
        // Configuración de login solo de la API propia; no seguir destinos de autenticación externos.
        prueba.exigir(new URL(config.auth.loginUrl, baseUrl).origin === baseUrl, 'LOGIN_FUERA_DEL_HOST_PROPIO');
        config.baseUrl = baseUrl;
        const auth = await login(config, client);
        report.realLogins++; save();
        return { etiqueta, token: auth.token, contexto: prueba.leerContextoAutenticado(auth.token) };
      },
      prepararEscenario: async (sesion, solicitud) => {
        comprobarCancelacion();
        const alias = sesion.contexto.alias;
        if (!sources.has(alias)) sources.set(alias, crearFuente(conexionLocal(connections, alias)));
        return sources.get(alias).consulta(solicitud?.tipo || values[sesion.etiqueta === 'A' ? 'tipo-a' : 'tipo-b'], solicitud);
      },
      consultar: (sesion, solicitud) => { comprobarCancelacion(); return client.request({ method: 'POST', url: baseUrl + endpoint, data: solicitud,
        headers: { Accept: 'application/json', Authorization: 'Bearer ' + sesion.token } }); },
      consultarSinSesion: solicitud => client.request({ method: 'POST', url: baseUrl + endpoint, data: solicitud, headers: { Accept: 'application/json' } }),
      alCompletarCaso: (caso, contexto) => { report.cases.push(caso); if (contexto) expectedEvents.push({ requestId: caso.requestId, actor: contexto.actor }); save(); }
    });
    report.contextDifference = result.diferencias;
    report.sameSourceAllowed = result.mismaFuentePermitida;
    report.sameAlias = result.mismoAlias;
    report.sameResultsBetweenUsersAllowed = true;
    await esperar(350);
    const logs = fs.readFileSync(logPath, 'utf8').split(/\r?\n/).filter(Boolean).flatMap(line => {
      try { const row = JSON.parse(line); return [{ message: row.Message || row.State?.Message || '' }]; } catch { return []; }
    });
    prueba.verificarEventosCorrelacionados(expectedEvents, logs.map(log => log.message));
    report.correlatedActorsVerified = true;
    report.snapshots = [...sources.values()].map(source => source.verificarSinEscrituras());
    report.status = 'passed';
  } catch (error) {
    Object.assign(report, prueba.resumirError(error));
    if (error.diagnostico) report.oracleDiagnostic = error.diagnostico;
    exitCode = report.status === 'pending' ? 2 : 1;
  } finally {
    // También comprobar snapshots tras fallos; no convertir una excepción en ausencia de escrituras.
    if (sources.size && !report.snapshots) {
      try { report.snapshots = [...sources.values()].map(source => source.verificarSinEscrituras()); }
      catch (error) { Object.assign(report, prueba.resumirError(error)); exitCode = 1; }
    }
    if (child && child.exitCode === null && child.signalCode === null) {
      child.kill(); await Promise.race([once(child, 'exit'), esperar(5000)]);
    }
    report.ownedHostStopped = !child || !child.pid || child.exitCode !== null || child.signalCode !== null;
    if (baseUrl) {
      const response = await createHttpClient({ probe: { timeoutMs: 1500 } }).request({ method: 'POST', url: baseUrl + endpoint, data: {} });
      report.ownedPortClosed = response.statusCode === 0;
    }
    if (!report.ownedHostStopped || report.ownedPortClosed === false) {
      report.status = 'failed'; report.errorCode = 'HOST_PROPIO_NO_CERRADO'; exitCode = 1;
    }
    if (cancelled) { report.status = 'failed'; report.errorCode = 'EJECUCION_CANCELADA'; exitCode = 130; }
    report.finishedAtUtc = new Date().toISOString();
    report.runnerSha256 = hash(fs.readFileSync(__filename));
    report.scenarioSha256 = hash(fs.readFileSync(path.join(__dirname, 'src/scrum495CambioContexto.js')));
    save();
    // Evidencia nueva por ejecución; nunca reemplazar las corridas históricas de 8.5.
    fs.mkdirSync(evidence, { recursive: true });
    fs.copyFileSync(path.join(runDirectory, 'resultado.json'), path.join(evidence, path.basename(runDirectory) + '.json'));
    process.removeListener('SIGINT', cancelar); process.removeListener('SIGTERM', cancelar);
  }
  return { exitCode, report, runDirectory };
}

if (require.main === module) main().then(result => {
  console.log(JSON.stringify({ status: result.report.status, errorCode: result.report.errorCode, realLogins: result.report.realLogins,
    cases: result.report.cases.length, ownedHostStopped: result.report.ownedHostStopped, report: path.relative(root, path.join(result.runDirectory, 'resultado.json')) }));
  process.exitCode = result.exitCode;
}).catch(() => { console.log(JSON.stringify({ status: 'failed', errorCode: 'RUNNER_NO_COMPLETO' })); process.exitCode = 1; });

module.exports = { main, crearFuente, leerConfiguracionHost, conexionLocal, leerSql };
