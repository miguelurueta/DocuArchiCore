'use strict';

const { isDeepStrictEqual } = require('node:util');

class PruebaContextoError extends Error {
  constructor(codigo, pendiente = false) {
    super(codigo);
    this.codigo = codigo;
    this.pendiente = pendiente;
  }
}

function exigir(condicion, codigo, pendiente = false) {
  if (!condicion) throw new PruebaContextoError(codigo, pendiente);
}

// Solo se observa el payload obtenido por login real. La API verifica el JWT en cada solicitud.
function leerContextoAutenticado(token) {
  let claims;
  try { claims = JSON.parse(Buffer.from(token.split('.')[1], 'base64url').toString('utf8')); }
  catch { throw new PruebaContextoError('TOKEN_DE_LOGIN_NO_LEGIBLE'); }
  const actor = Number(claims.usuarioid);
  const alias = String(claims.defaulalias || '').trim();
  exigir(Number.isSafeInteger(actor) && actor > 0 && /^[A-Za-z][A-Za-z0-9_]{0,39}$/.test(alias), 'CONTEXTO_DE_LOGIN_INCOMPLETO');
  return { actor, alias: alias.toUpperCase(), empresa: String(claims.emp ?? ''), modulo: String(claims.mod ?? '') };
}

function compararContextos(a, b) {
  return { usuarioDiferente: a.actor !== b.actor, aliasDiferente: a.alias !== b.alias,
    empresaDiferente: a.empresa !== b.empresa, moduloDiferente: a.modulo !== b.modulo };
}

function perfilesEquivalentes(a, b) {
  const identidad = config => {
    const body = config.auth.body;
    return [body.IdEmpresa, body.IdModulo, String(body.User ?? '').trim()];
  };
  return isDeepStrictEqual(identidad(a), identidad(b));
}

function identificarSql(valor) {
  exigir(typeof valor === 'string' && /^[A-Za-z_][A-Za-z0-9_]{0,99}$/.test(valor), 'IDENTIFICADOR_SQL_NO_ACREDITADO', true);
  return '`' + valor + '`';
}

function literalSql(valor) {
  // MySQL local 5.1 no admite utf8mb4; el catálogo acreditado utiliza utf8.
  return 'CONVERT(0x' + Buffer.from(String(valor), 'utf8').toString('hex') + ' USING utf8)';
}

function patronContieneLiteral(texto) {
  return '%' + texto.replace(/!/g, '!!').replace(/%/g, '!%').replace(/_/g, '!_') + '%';
}

function comprobarRespuesta(respuesta, escenario, requestIds) {
  const esperado = escenario.esperado;
  exigir(respuesta.statusCode === esperado.httpStatus, 'HTTP_NO_COINCIDE_CON_ORACULO');
  const cuerpo = respuesta.data;
  const requestId = cuerpo?.meta?.RequestId;
  exigir(typeof requestId === 'string' && /^[A-Za-z0-9_.:-]{1,128}$/.test(requestId), 'CORRELACION_AUSENTE');
  exigir(respuesta.headers?.['x-request-id'] === requestId, 'CORRELACION_HTTP_INCONSISTENTE');
  exigir(!requestIds.has(requestId), 'RESPUESTA_DE_SOLICITUD_ANTERIOR_REUTILIZADA');
  requestIds.add(requestId);
  exigir(/(?:^|,)\s*no-store\b/i.test(respuesta.headers?.['cache-control'] || ''), 'RESPUESTA_SIN_NO_STORE');
  if (esperado.httpStatus === 200) {
    exigir(cuerpo?.success === true && cuerpo.message === 'Consulta de radicados realizada.', 'ENVOLTURA_DE_EXITO_INVALIDA');
    exigir(isDeepStrictEqual(cuerpo.data?.items, esperado.items), 'ITEMS_NO_COINCIDEN_CON_ORACULO');
    exigir(cuerpo.data?.hasMore === esperado.hasMore, 'HAS_MORE_NO_COINCIDE_CON_ORACULO');
    exigir(cuerpo.meta.Total === esperado.items.length && cuerpo.meta.Page === 1 && cuerpo.meta.PageSize === escenario.solicitud.limite && cuerpo.meta.Status === 'ok', 'META_NO_COINCIDE_CON_CONSULTA');
  } else {
    exigir(cuerpo?.success === false && cuerpo.data === null && cuerpo.errors?.[0]?.Code === esperado.codigo, 'ERROR_NO_COINCIDE_CON_ORACULO');
  }
  return requestId;
}

/** A → B → consulta de A bajo B → A. El mismo resultado entre usuarios puede ser correcto. */
async function ejecutarCambioContexto({ autenticar, prepararEscenario, consultar, consultarSinSesion, alCompletarCaso = () => {} }) {
  const casos = [], requestIds = new Set();
  async function ejecutar(etiqueta, sesion, escenario) {
    const respuesta = await consultar(sesion, escenario.solicitud);
    const requestId = comprobarRespuesta(respuesta, escenario, requestIds);
    const caso = { etiqueta, httpStatus: respuesta.statusCode, requestId, durationMs: respuesta.durationMs,
      items: respuesta.data?.data?.items?.length ?? null, oraculoCoincide: true };
    casos.push(caso);
    // Actor se mantiene únicamente en memoria para contrastar el evento correlacionado.
    await alCompletarCaso(caso, sesion.contexto);
  }
  const a = await autenticar('A');
  const escenarioA = await prepararEscenario(a);
  await ejecutar('A_inicial', a, escenarioA);
  const b = await autenticar('B');
  const diferencias = compararContextos(a.contexto, b.contexto);
  exigir(Object.values(diferencias).some(Boolean), 'CONTEXTOS_AUTENTICADOS_EQUIVALENTES', true);
  const escenarioB = await prepararEscenario(b);
  await ejecutar('B_actual', b, escenarioB);
  const escenarioAEnB = await prepararEscenario(b, escenarioA.solicitud);
  await ejecutar('B_consulta_de_A', b, escenarioAEnB);
  // Se vuelve a consultar el oráculo; una mutación concurrente no se acepta como lectura estable.
  const retornoA = await prepararEscenario(a, escenarioA.solicitud);
  exigir(isDeepStrictEqual(retornoA.esperado, escenarioA.esperado), 'FUENTE_CAMBIO_DURANTE_LA_PRUEBA');
  await ejecutar('A_retorno', a, retornoA);
  const anonima = await consultarSinSesion(escenarioA.solicitud);
  exigir(anonima.statusCode === 401, 'SOLICITUD_ANONIMA_REUTILIZA_AUTENTICACION');
  const casoAnonimo = { etiqueta: 'sin_sesion_despues_de_B', httpStatus: 401, durationMs: anonima.durationMs };
  casos.push(casoAnonimo);
  await alCompletarCaso(casoAnonimo, null);
  return { casos, diferencias, mismoAlias: !diferencias.aliasDiferente, mismaFuentePermitida: true,
    mismosResultadosEntreUsuariosPermitidos: true, filtrosDePropietarioAgregados: false };
}

function verificarEventosCorrelacionados(eventos, mensajes) {
  exigir(eventos.every(evento => mensajes.some(mensaje => {
    const campos = String(mensaje).split(/\s+/);
    return campos.includes('requestId=' + evento.requestId) && campos.includes('usuarioId=' + evento.actor);
  })), 'ACTOR_DE_LOG_NO_COINCIDE_CON_SESION');
}

function resumirError(error) {
  return { status: error instanceof PruebaContextoError && error.pendiente ? 'pending' : 'failed',
    errorCode: error instanceof PruebaContextoError ? error.codigo : 'EJECUCION_E2E_FALLIDA' };
}

module.exports = { PruebaContextoError, exigir, leerContextoAutenticado, compararContextos, perfilesEquivalentes,
  identificarSql, literalSql, patronContieneLiteral, comprobarRespuesta, ejecutarCambioContexto, verificarEventosCorrelacionados, resumirError };
