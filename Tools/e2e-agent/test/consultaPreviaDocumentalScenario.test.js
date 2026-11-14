const test = require('node:test');
const assert = require('node:assert/strict');
const { discoverConsultaPreviaScenario } = require('../src/consultaPreviaDocumentalScenario.cjs');

function catalog(config) {
  const calls = [];
  return { calls, rows(sql) {
    calls.push(sql);
    if (sql.startsWith('SELECT id_Plantilla')) return [config];
    if (sql.includes('INFORMATION_SCHEMA')) return [['id_Radicado'], ['Consecutivo_Rad'], ['System_Plantilla_Radicado_id_Plantilla']];
    if (sql.includes('detalle_plantilla')) return [['3']];
    if (sql.startsWith('SELECT COUNT(*)')) return [['7']];
    return [['000123', '9']];
  } };
}

test('descubre saliente desde configuración aun sin columna de modalidad ni TipoRadicado', () => {
  const db = catalog(['69', 'OTRA_TABLA', 'RADICACION SALIENTE', '0']);
  const s = discoverConsultaPreviaScenario(db.rows, { idPlantilla: 69, tipo: 'saliente' });
  assert.equal(s.table, 'OTRA_TABLA'); assert.equal(s.tipo, 'saliente'); assert.equal(s.active, false);
  assert.equal(s.radicado, '000123'); assert.equal(s.totalRadicados, 7);
  assert.ok(db.calls.some(sql => sql.includes('FROM `OTRA_TABLA` r WHERE r.System_Plantilla_Radicado_id_Plantilla = 69')));
  assert.ok(db.calls.every(sql => !/Tipo_radicado_plantilla|FROM rad_gestion/i.test(sql)));
});
test('no acepta dirección ajena ni sustituye una configuración explícita insegura', () => {
  assert.throws(() => discoverConsultaPreviaScenario(catalog(['67', 'UNA_TABLA', 'RADICACION ENTRANTE', '1']).rows,
    { idPlantilla: 67, tipo: 'saliente' }), /no coincide/);
  assert.throws(() => discoverConsultaPreviaScenario(catalog(['67', 'tabla; DROP', 'RADICACION ENTRANTE', '1']).rows,
    { idPlantilla: 67 }), /identificador/);
});
test('rechaza ID fuera de rango antes de consultar', () => {
  assert.throws(() => discoverConsultaPreviaScenario(() => assert.fail('no debe consultar'), { idPlantilla: 2147483648 }), /inválida/);
});
