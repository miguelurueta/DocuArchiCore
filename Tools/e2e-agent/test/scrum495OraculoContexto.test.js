'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const { crearFuente } = require('../run-scrum495-contextos-real.cjs');

// Dobles SQL del oráculo: no abren conexiones ni representan una ejecución real de 8.5.
function fuenteControlada(options = {}) {
  const sql = [];
  let snapshots = 0;
  const table = options.table || 'documentos_contexto';
  const registros = Array.from({ length: options.rows ?? 1 }, (_, i) => ({ id_Radicado: i + 1,
    System_Plantilla_Radicado_id_Plantilla: 67, Consecutivo_Rad: '000' + (i + 1),
    Asunto: 'Asunto completo', Remitente_Cor: '  ', FechaCivil: '2026-11-19' }));
  const source = crearFuente('conexion-controlada', (_connection, statements) => {
    assert.ok(statements.every(statement => /^SELECT\s/i.test(statement) && !statement.includes(';')));
    sql.push(...statements);
    if (statements.length > 1) {
      snapshots++;
      return statements.map(() => [{ marcador: options.changed && snapshots > 1 ? 2 : 1 }]);
    }
    const statement = statements[0];
    if (statement.startsWith('SELECT id_Plantilla')) return [[{ id_Plantilla: 67, Nombre_Plantilla_Radicado: table,
      Tipo_Plantilla: 'RADICACION ENTRANTE', Estado_Plantilla: 1, util_default_radicado: 1 }]];
    if (statement.startsWith('SELECT COLUMN_NAME')) return [(options.missingColumn ? ['id_Radicado'] :
      ['id_Radicado', 'System_Plantilla_Radicado_id_Plantilla', 'Consecutivo_Rad', 'Asunto', 'Remitente_Cor', 'Fecha_Radicado']).map(COLUMN_NAME => ({ COLUMN_NAME }))];
    if (statement.startsWith('SELECT d.Consecutivo_Rad')) return [[{ Consecutivo_Rad: '0001' }]];
    if (statement.startsWith('SELECT id_Radicado,')) return [registros];
    if (statement.startsWith('SELECT id_Radicado_plantilla,')) {
      const refs = registros.map(row => ({ ...row, id_Radicado_plantilla: row.id_Radicado, Nombre_plantilla_radicado: table }));
      if (options.ambiguousReference) refs.push({ ...refs[0], id_Radicado_plantilla: 999 });
      return [refs];
    }
    throw new Error('Consulta inesperada del doble controlado');
  });
  return { source, sql };
}

test('el oráculo proyecta contexto civil y null, comprueba plantilla y mide limite+1', () => {
  const { source, sql } = fuenteControlada({ rows: 3 });
  const request = { idPlantilla: 67, texto: ' 00%_! ', tipo: 'entrante', limite: 2 };
  const result = source.consulta('entrante', request);
  assert.equal(result.solicitud.texto, '00%_!');
  assert.equal(result.esperado.httpStatus, 200);
  assert.equal(result.esperado.items.length, 2);
  assert.equal(result.esperado.hasMore, true);
  assert.equal(result.esperado.items[0].remitente, null);
  assert.equal(result.esperado.items[0].fechaRadicacion, '2026-11-19');
  assert.equal(result.esperado.items[0].asunto, 'Asunto completo');
  assert.ok(sql.some(statement => statement.includes('WHERE System_Plantilla_Radicado_id_Plantilla=67 AND Consecutivo_Rad LIKE CONVERT(0x') && statement.endsWith('LIMIT 3')));
  assert.equal(source.verificarSinEscrituras().unchanged, true);
});

test('el oráculo detecta referencia ambigua en lugar de descartar el documento', () => {
  const { source } = fuenteControlada({ ambiguousReference: true });
  assert.equal(source.consulta('entrante', { idPlantilla: 67, texto: '00', tipo: 'entrante', limite: 2 }).esperado.codigo, 'RADICADOS_AUTOCOMPLETE_IDENTIDAD_INCONSISTENTE');
});

test('una plantilla de A inexistente en B se contrasta con 404, sin añadir permisos de propietario', () => {
  const { source } = fuenteControlada();
  assert.deepEqual(source.consulta('entrante', { idPlantilla: 99, texto: '00', tipo: 'entrante', limite: 2 }).esperado,
    { httpStatus: 404, codigo: 'RADICADOS_AUTOCOMPLETE_PLANTILLA_NO_ENCONTRADA' });
});

test('una fuente sin el mapeo acreditado queda pendiente; no fabrica contexto null', () => {
  const { source } = fuenteControlada({ missingColumn: true });
  assert.throws(() => source.consulta('entrante'), { codigo: 'MAPEO_DOCUMENTAL_NO_ACREDITADO', pendiente: true });
});

test('un snapshot cambiado impide acreditar ausencia de escrituras', () => {
  const { source } = fuenteControlada({ changed: true });
  assert.throws(() => source.verificarSinEscrituras(), { codigo: 'SNAPSHOT_DOCUMENTAL_CAMBIO' });
});

test('un identificador malicioso del catálogo se rechaza antes de leer documentos', () => {
  assert.throws(() => fuenteControlada({ table: 'documentos; DROP' }), { codigo: 'IDENTIFICADOR_SQL_NO_ACREDITADO' });
});
