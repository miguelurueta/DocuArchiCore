const assert = require('node:assert/strict');
const { mappings } = require('./scrum427ExpedienteLifecycle');

// Explicit read oracle, extending the existing lifecycle field inventory.
const detailMappings = {
  ...mappings,
  idExpediente: 'ID_EXPEDIENTE', codigoUnico: 'CODIGO_UNICO', nombreExpediente: 'CODIGO_UNICO',
  estadoExpediente: 'ESTADO_EXPEDIENTE', estadoPublico: 'Estado_Publico_Sub_Expediente',
  paginasDigitalizadas: 'NUMERO_DIGITALIZADO_CONTENIDO', documentosElectronicos: 'NUMERO_ELECTRONICO_CONTENIDO',
  fechaRetencionGestion: 'fecha_ret_gestion', fechaRetencionCentral: 'fecha_ret_central'
};
const dateFields = new Set(['fechaExtremaInicial','fechaExtremaFinal','fechaRetencionGestion','fechaRetencionCentral']);
function versionFromSql(value) {
  if (value == null) return null;
  const match = String(value).match(/^(\d{4})-(\d{2})-(\d{2})[ T](\d{2}):(\d{2}):(\d{2})(?:\.(\d{1,6}))?$/);
  assert.ok(match, 'fecha_registro SQL representable');
  const [, y, m, d, h, min, s, fraction = ''] = match;
  const millis = Date.UTC(Number(y), Number(m)-1, Number(d), Number(h), Number(min), Number(s));
  const ticks = BigInt(millis) * 10000n + 621355968000000000n + BigInt(fraction.padEnd(6,'0')) * 10n;
  const bytes = Buffer.alloc(8); bytes.writeBigInt64BE(ticks);
  return bytes.toString('base64url');
}
function assertDetailAgainstSql(data, readRows, id) {
  assert.ok(Number.isSafeInteger(id) && id > 0, 'ID autorizado entero positivo');
  const rows = readRows(`SELECT * FROM expediente_archivo WHERE ID_EXPEDIENTE=${id}`);
  assert.equal(rows.length, 1, 'una fila SQL por ID');
  const source = rows[0];
  const keys = [...Object.keys(detailMappings), 'idOrganigrama', 'rowVersion'];
  assert.equal(keys.length, 31, 'inventario explícito de las 31 propiedades');
  assert.deepEqual(Object.keys(data).sort(), keys.slice().sort(), 'JSON completo sin campos internos');
  for (const [field, column] of Object.entries(detailMappings)) {
    let expected = source[column] ?? null;
    if (expected !== null && dateFields.has(field)) expected = String(expected).slice(0,10) + 'T00:00:00';
    assert.deepEqual(data[field], expected, `fuente SQL de ${field}`);
  }
  let organizations = [];
  if (Number(source.CODIGO_AREA_TRD) > 0)
    organizations = readRows(`SELECT DISTINCT Registro_Organigrama_Id_Organigrama AS id FROM areas_depart_radicacion WHERE Codigo_Area=${Number(source.CODIGO_AREA_TRD)} AND Registro_Organigrama_Id_Organigrama>0 LIMIT 2`);
  assert.equal(data.idOrganigrama, organizations.length === 1 ? Number(organizations[0].id) : null, 'cardinalidad real de organigrama');
  assert.equal(data.rowVersion, versionFromSql(source.fecha_registro), 'token derivado de fecha SQL sin alterar precisión');
  return {propertiesChecked:31, nullProperties:keys.filter(key => data[key] === null),
    catalogTypeMatches:true, organizationMatches:true, versionMatches:true};
}
module.exports = { detailMappings, versionFromSql, assertDetailAgainstSql };
