'use strict';

// Comparte el contrato real de revision de impacto de SCRUM-505, sin provisionar datos.
async function prepararCambioConImpactoRbac(consultar, perfilCodigo, operacion, usuarioId, motivo) {
  if (!/^[A-Z][A-Z0-9_]{0,79}$/.test(perfilCodigo)
      || !['activar', 'desactivar', 'asignar', 'revocar'].includes(operacion)
      || (usuarioId != null && (!Number.isSafeInteger(usuarioId) || usuarioId <= 0))) {
    throw Error('SCRUM505_HTTP_REVISION_ARGUMENTOS_INVALIDOS');
  }
  const route = '/perfiles/' + encodeURIComponent(perfilCodigo) + '?OperacionImpacto=' + operacion
    + (usuarioId == null ? '' : '&UsuarioImpactoId=' + usuarioId);
  const value = await consultar(route);
  const impact = value?.meta?.Metadata?.Impacto;
  if (!impact || !/^[a-f0-9]{64}$/.test(impact.HuellaImpacto)
      || !['ausente', 'activo', 'inactivo'].includes(impact.EstadoAnterior)) {
    throw Error('SCRUM505_HTTP_REVISION_INVALIDA');
  }
  return { Motivo: motivo, EstadoEsperado: impact.EstadoAnterior, HuellaImpactoEsperada: impact.HuellaImpacto };
}

module.exports = { prepararCambioConImpactoRbac };
