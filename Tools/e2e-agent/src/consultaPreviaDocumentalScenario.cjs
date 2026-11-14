'use strict';
const assert = require('node:assert/strict');

const identifier = value => {
  assert.match(String(value ?? ''), /^[A-Za-z_][A-Za-z0-9_]{0,99}$/, 'identificador documental inválido');
  return '`' + value + '`';
};
const literal = value => 'CONVERT(0x' + Buffer.from(String(value), 'utf8').toString('hex') + ' USING utf8)';
const positiveId = value => {
  const id = Number(value);
  assert.ok(Number.isSafeInteger(id) && id > 0 && id <= 2147483647, 'plantilla explícita inválida');
  return id;
};

// Oráculo de descubrimiento propio de pruebas. No invoca ni importa el resolvedor productivo.
function discoverConsultaPreviaScenario(rows, options = {}) {
  const id = options.idPlantilla == null || options.idPlantilla === '' || Number(options.idPlantilla) === 0
    ? null : positiveId(options.idPlantilla);
  const templates = rows('SELECT id_Plantilla, Nombre_Plantilla_Radicado, Tipo_Plantilla, Estado_Plantilla FROM system_plantilla_radicado'
    + (id === null ? '' : ' WHERE id_Plantilla = ' + id) + ' ORDER BY id_Plantilla');
  assert.ok(templates.length > 0, 'no existe la configuración de plantilla solicitada');
  const requestedType = options.tipo ? String(options.tipo).trim().toLowerCase() : null;
  assert.ok(requestedType === null || ['entrante', 'saliente'].includes(requestedType), 'dirección explícita inválida');
  let indexColumns;
  if (options.indexed) {
    const names = rows('SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = '
      + literal('ra_registro_general_radicacion')).map(r => r[0]);
    const column = alternatives => {
      const found = names.find(n => alternatives.some(a => a.toLowerCase() === String(n).toLowerCase()));
      assert.ok(found, 'esquema del índice documental incompatible');
      return identifier(found);
    };
    indexColumns = {
      document: column(['id_Radicado_plantilla', 'id_radicado']),
      template: column(['System_Plantilla_Radicado_id_Plantilla', 'id_plantilla']),
      table: column(['Nombre_plantilla_radicado', 'nombre_plantilla']),
      sequence: column(['Consecutivo_Rad', 'consecutivo'])
    };
  }
  for (const [rawId, table, configuredType, active] of templates) {
    const templateId = positiveId(rawId);
    const direction = { 'RADICACION ENTRANTE': 'entrante', 'RADICACION SALIENTE': 'saliente' }[String(configuredType).trim().toUpperCase()];
    if (!direction || (requestedType && requestedType !== direction)) {
      assert.ok(id === null, 'dirección solicitada no coincide con configuración');
      continue;
    }
    const tableSql = identifier(table);
    const columns = rows('SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = '
      + literal(table)).map(r => String(r[0]).toLowerCase());
    const compatible = ['id_radicado', 'consecutivo_rad', 'system_plantilla_radicado_id_plantilla'].every(n => columns.includes(n));
    assert.ok(compatible, 'tabla documental configurada sin columnas de identidad requeridas');
    const visible = Number(rows('SELECT COUNT(*) FROM detalle_plantilla_radicado WHERE System_Plantilla_Radicado_id_Plantilla = '
      + templateId + ' AND COALESCE(Estado_Campo, 0) = 1')[0]?.[0] ?? 0);
    if (visible === 0) { assert.ok(id === null, 'plantilla explícita sin campos visibles'); continue; }
    const scope = 'r.System_Plantilla_Radicado_id_Plantilla = ' + templateId;
    const total = Number(rows('SELECT COUNT(*) FROM ' + tableSql + ' r WHERE ' + scope)[0]?.[0] ?? 0);
    if (total === 0) { assert.ok(id === null, 'plantilla explícita sin documentos existentes'); continue; }
    let join = '';
    let indexGuard = '';
    if (indexColumns) {
      const c = indexColumns;
      join = ' INNER JOIN ra_registro_general_radicacion g ON g.' + c.document + ' = r.id_Radicado AND g.' + c.template
        + ' = r.System_Plantilla_Radicado_id_Plantilla AND g.' + c.sequence + ' = r.Consecutivo_Rad AND g.' + c.table + ' = ' + literal(table);
      indexGuard = ' AND (SELECT COUNT(*) FROM ra_registro_general_radicacion g2 WHERE g2.' + c.sequence + ' = r.Consecutivo_Rad) = 1';
    }
    const sequenceGuard = options.radicado ? ' AND r.Consecutivo_Rad = ' + literal(options.radicado) : '';
    const documents = rows('SELECT r.Consecutivo_Rad, r.id_Radicado FROM ' + tableSql + ' r' + join + ' WHERE ' + scope
      + " AND r.Consecutivo_Rad IS NOT NULL AND TRIM(r.Consecutivo_Rad) <> ''" + indexGuard + sequenceGuard + ' ORDER BY r.id_Radicado DESC LIMIT 1');
    if (!documents.length) { assert.ok(id === null, 'documento explícito ausente o identidad no acreditada por índice/configuración/fila'); continue; }
    return { idPlantilla: templateId, tipo: direction, table, active: Number(active) === 1,
      totalRadicados: total, radicado: String(documents[0][0]), idRadicado: Number(documents[0][1]),
      camposVisibles: visible, source: 'configuracion + esquema + tabla documental' + (indexColumns ? ' + indice unico' : '') };
  }
  assert.fail('no existe escenario documental que cumpla el alcance solicitado; no se sustituye por una tabla fija');
}

module.exports = { discoverConsultaPreviaScenario, identifier, literal };
