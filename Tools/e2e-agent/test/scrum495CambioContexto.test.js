'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const http = require('node:http');
const { once } = require('node:events');
const { createHttpClient } = require('../src/httpClient');
const prueba = require('../src/scrum495CambioContexto');

const contexto = actor => ({ actor, alias: 'DA', empresa: '1', modulo: '2' });
const item = id => ({ idRadicado: id, idPlantilla: 67, radicado: '000' + id, label: '000' + id,
  tipo: 'entrante', asunto: null, remitente: null, fechaRadicacion: '2026-11-19' });
const consulta = texto => ({ idPlantilla: 67, texto, tipo: 'entrante', limite: 2 });
const escenario = texto => ({ solicitud: consulta(texto), esperado: { httpStatus: 200, items: [item(texto === 'alpha' ? 1 : 2)], hasMore: false } });

// HTTP controlado del runner; no representa la API .NET ni un login real de producción.
async function arnes(t, options = {}) {
  let contador = 0;
  const solicitudes = [], eventos = [];
  const server = http.createServer(async (req, res) => {
    let raw = ''; for await (const chunk of req) raw += chunk;
    const body = JSON.parse(raw);
    solicitudes.push({ token: req.headers.authorization, texto: body.texto });
    if (!req.headers.authorization && !options.anonimaConAutenticacion) { res.writeHead(401); res.end(); return; }
    const requestId = options.correlationReused ? 'correlation-reused' : 'request-' + (++contador);
    let resultItem = item(body.texto === 'alpha' ? 1 : 2);
    if (options.staleB && req.headers.authorization === 'Bearer token-B' && body.texto === 'beta') resultItem = item(1);
    if (options.staleReturn && contador === 4) resultItem = item(2);
    const payload = { success: true, message: 'Consulta de radicados realizada.', data: { items: [resultItem], hasMore: false },
      meta: { Total: 1, Page: 1, PageSize: 2, Status: 'ok', RequestId: requestId } };
    res.writeHead(200, { 'Content-Type': 'application/json', 'X-Request-Id': requestId, 'Cache-Control': 'no-store' });
    res.end(JSON.stringify(payload));
  });
  server.listen(0, '127.0.0.1'); await once(server, 'listening');
  t.after(() => new Promise(resolve => { server.closeAllConnections(); server.close(resolve); }));
  const url = 'http://127.0.0.1:' + server.address().port;
  const client = createHttpClient({ probe: { timeoutMs: 3000, disableKeepAlive: true } });
  return {
    solicitudes, eventos,
    ejecutar: () => prueba.ejecutarCambioContexto({
      autenticar: async etiqueta => { eventos.push('login-' + etiqueta); return { etiqueta, token: 'token-' + etiqueta,
        contexto: contexto(etiqueta === 'A' || options.sameContext ? 10 : 20) }; },
      prepararEscenario: async (sesion, request) => request ? { ...escenario(request.texto), solicitud: request } : escenario(sesion.etiqueta === 'A' ? 'alpha' : 'beta'),
      consultar: (sesion, request) => client.request({ method: 'POST', url, data: request, headers: { Authorization: 'Bearer ' + sesion.token } }),
      consultarSinSesion: request => client.request({ method: 'POST', url, data: request }),
      alCompletarCaso: (caso, ctx) => eventos.push(caso.etiqueta + ':' + (ctx?.actor ?? 'anonimo'))
    })
  };
}

test('A→B→A cambia Authorization en el mismo transporte y permite los mismos documentos entre usuarios', async t => {
  const runner = await arnes(t);
  const result = await runner.ejecutar();
  assert.deepEqual(runner.solicitudes.map(row => row.token), ['Bearer token-A', 'Bearer token-B', 'Bearer token-B', 'Bearer token-A', undefined]);
  assert.deepEqual(runner.eventos, ['login-A', 'A_inicial:10', 'login-B', 'B_actual:20', 'B_consulta_de_A:20', 'A_retorno:10', 'sin_sesion_despues_de_B:anonimo']);
  assert.equal(result.casos.length, 5);
  assert.equal(result.mismaFuentePermitida, true);
  assert.equal(result.mismosResultadosEntreUsuariosPermitidos, true);
  assert.equal(result.filtrosDePropietarioAgregados, false);
  assert.deepEqual(result.diferencias, { usuarioDiferente: true, aliasDiferente: false, empresaDiferente: false, moduloDiferente: false });
});

test('detecta una respuesta anterior al cambiar a B', async t => {
  const runner = await arnes(t, { staleB: true });
  await assert.rejects(runner.ejecutar(), { codigo: 'ITEMS_NO_COINCIDEN_CON_ORACULO' });
});

test('detecta que el retorno a A conserva resultados de B', async t => {
  const runner = await arnes(t, { staleReturn: true });
  await assert.rejects(runner.ejecutar(), { codigo: 'ITEMS_NO_COINCIDEN_CON_ORACULO' });
});

test('dos logins del mismo contexto no completan BE-02', async t => {
  const runner = await arnes(t, { sameContext: true });
  await assert.rejects(runner.ejecutar(), { codigo: 'CONTEXTOS_AUTENTICADOS_EQUIVALENTES', pendiente: true });
  assert.equal(runner.solicitudes.length, 1);
});

test('detecta autenticación retenida cuando se omite el bearer', async t => {
  const runner = await arnes(t, { anonimaConAutenticacion: true });
  await assert.rejects(runner.ejecutar(), { codigo: 'SOLICITUD_ANONIMA_REUTILIZA_AUTENTICACION' });
});

test('rechaza una correlación reutilizada aunque los documentos coincidan', async t => {
  const runner = await arnes(t, { correlationReused: true });
  await assert.rejects(runner.ejecutar(), { codigo: 'RESPUESTA_DE_SOLICITUD_ANTERIOR_REUTILIZADA' });
});

test('exige que cada requestId se registre con su actor real, sin coincidencias por prefijo', () => {
  const eventos = [{ requestId: 'request-1', actor: 10 }, { requestId: 'request-2', actor: 20 }];
  prueba.verificarEventosCorrelacionados(eventos, ['stage=consulta usuarioId=10 requestId=request-1', 'requestId=request-2 usuarioId=20']);
  assert.throws(() => prueba.verificarEventosCorrelacionados(eventos, ['usuarioId=100 requestId=request-10', 'usuarioId=10 requestId=request-2']), { codigo: 'ACTOR_DE_LOG_NO_COINCIDE_CON_SESION' });
});

test('una diferencia de empresa no es necesaria; cambiar módulo o alias también distingue contexto', () => {
  assert.equal(prueba.compararContextos(contexto(10), contexto(20)).usuarioDiferente, true);
  assert.equal(prueba.compararContextos(contexto(10), { ...contexto(10), modulo: '3' }).moduloDiferente, true);
  assert.equal(prueba.compararContextos(contexto(10), { ...contexto(10), alias: 'DA2' }).aliasDiferente, true);
});

test('observa únicamente las claves de contexto del JWT; no usa su renovación como cambio de usuario', () => {
  const token = claims => 'header.' + Buffer.from(JSON.stringify(claims)).toString('base64url') + '.signature';
  const claims = { usuarioid: '10', defaulalias: 'da', emp: '1', mod: '2', name: 'no-publicar' };
  assert.deepEqual(prueba.leerContextoAutenticado(token(claims)), contexto(10));
  assert.deepEqual(prueba.leerContextoAutenticado(token({ ...claims, jti: 'otra-sesion' })), contexto(10));
  assert.throws(() => prueba.leerContextoAutenticado(token({ ...claims, usuarioid: '0' })), { codigo: 'CONTEXTO_DE_LOGIN_INCOMPLETO' });
});

test('una contraseña diferente en la misma cuenta no constituye otro perfil de contexto', () => {
  const config = password => ({ auth: { body: { User: 'qa', Password: password, IdEmpresa: 1, IdModulo: 2 } } });
  assert.equal(prueba.perfilesEquivalentes(config('valor-a'), config('valor-b')), true);
  assert.equal(prueba.perfilesEquivalentes(config('valor-a'), { auth: { body: { User: 'otra-cuenta', IdEmpresa: 1, IdModulo: 2 } } }), false);
});

test('el oráculo escapa comodines literales y rechaza identificadores SQL no acreditados', () => {
  assert.equal(prueba.patronContieneLiteral('00!%_'), '%00!!!%!_%');
  assert.equal(prueba.literalSql("x'"), 'CONVERT(0x7827 USING utf8)');
  assert.equal(prueba.identificarSql('rad_gestion'), '`rad_gestion`');
  assert.throws(() => prueba.identificarSql('rad_gestion; DROP'), { codigo: 'IDENTIFICADOR_SQL_NO_ACREDITADO' });
});

test('los errores públicos distinguen pendiente/fallo y nunca copian mensajes sensibles', () => {
  assert.deepEqual(prueba.resumirError(new prueba.PruebaContextoError('SEGUNDO_PERFIL_REQUERIDO', true)), { status: 'pending', errorCode: 'SEGUNDO_PERFIL_REQUERIDO' });
  const error = prueba.resumirError(new Error('Password=privado; SELECT datos; C:\\ruta\\privada'));
  assert.deepEqual(error, { status: 'failed', errorCode: 'EJECUCION_E2E_FALLIDA' });
});
