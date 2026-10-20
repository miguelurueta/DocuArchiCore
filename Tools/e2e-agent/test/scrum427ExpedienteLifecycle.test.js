const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { mappings, createFields, editFields, buildCases, compareUnchanged, runLifecycle } = require('../src/scrum427ExpedienteLifecycle');

const fixtures = [
  { idTipoExpediente: 1, idTipoUnidadDocumental: 1, idInstrumento: 1, idCiclo: 1,
    idFondo: 1, idOrganigrama: 1, idArea: 1, idSerie: 1, idSubSerie: 1, idUnidadConservacion: 1 },
  { idTipoExpediente: 2, idTipoUnidadDocumental: 1, idInstrumento: 1, idCiclo: 1,
    idFondo: null, idOrganigrama: 1, idArea: 1, idSerie: 2, idSubSerie: null, idUnidadConservacion: null }
];
const marker = 'SCRUM427-unit';
const clone = value => JSON.parse(JSON.stringify(value));

// This is a test of the test runner, not persistence evidence.
function fakeIo(fault) {
  const rows = new Map(), bodies = new Map(), audit = new Map();
  const calls = [];
  let nextId = 100;
  function detail(id) {
    const row = rows.get(id);
    return { ...bodies.get(id), idExpediente: id, nombreExpediente: row.CODIGO_UNICO,
      codigoUnico: row.CODIGO_UNICO, estadoExpediente: 1, estadoPublico: 0,
      paginasDigitalizadas: 0, documentosElectronicos: 0,
      fechaRetencionGestion: null, fechaRetencionCentral: null, rowVersion: row.fecha_registro };
  }
  const io = {
    userId: 1, companyId: 2,
    save: async () => {},
    catalog: async () => ({}),
    verifyCreationDefaults: async () => {},
    snapshot: async id => clone(rows.get(id)),
    audit: async id => clone(audit.get(id)),
    xmlDigest: async () => 'a'.repeat(64),
    countAlias: async alias => [...rows.values()].filter(row => row.ALEAS_EXPEDIENTE === alias).length,
    api: async (method, route, body, expected) => {
      calls.push({ method, route, body: clone(body ?? null) });
      if (method === 'POST') {
        if (expected === 400) return;
        const id = nextId++;
        const code = body.nombreExpediente?.trim() || `26${String(id).padStart(8, '0')}`;
        const row = {
          ID_EXPEDIENTE: id, CODIGO_UNICO: code, CODIGO_LARGO: `26-2-1-${id}`,
          FECHA_CREACION: '2026-10-20', fecha_registro: '2026-10-20 10:00:00',
          ID_USUARIO_GESTION: 1, ID_EMPRESA_EXPEDIENTE: 2, MODULO_PRODUCTOR: 'DOCUARCHI_API',
          ESTADO_EXPEDIENTE: 1, Estado_Publico_Sub_Expediente: 0, ID_DISCO: 1,
          TIPO_EXPEDIENTE: body.idTipoExpediente,
          NUMERO_DIGITALIZADO_CONTENIDO: 0, NUMERO_ELECTRONICO_CONTENIDO: 0,
          fecha_ret_gestion: null, fecha_ret_central: null,
          OBSERVACION_EXPEDIENTE: null, arbitraryLegacyColumn: 'preserve'
        };
        for (const [key, column] of Object.entries(mappings)) row[column] = body[key] ?? null;
        if (fault === 'omitTema') row.TEMA_EXPEDIENTE = null;
        rows.set(id, row); bodies.set(id, clone(body)); audit.set(id, { create: 1, edit: 0 });
        return { idExpediente: id, codigoUnico: code, codigoCorto: row.CODIGO_LARGO,
          consecutivo: id, aliasExpediente: body.aliasExpediente,
          fechaRetencionGestion: null, fechaRetencionCentral: null };
      }
      const id = Number(route.split('/')[3]);
      const row = rows.get(id);
      if (method === 'PUT') {
        if (expected === 400) return;
        if (expected === 409) {
          if (fault === 'staleWrites') row.ALEAS_EXPEDIENTE = body.aliasExpediente;
          if (fault === 'staleAudit') audit.get(id).edit++;
          return;
        }
        for (const key of Object.keys(mappings))
          if (Object.hasOwn(body, key)) row[mappings[key]] = key === 'numeroFolios' ? body[key] ?? 0 : body[key];
        if (Object.hasOwn(body, 'nombreExpediente')) row.CODIGO_UNICO = body.nombreExpediente;
        if (fault === 'omittedCleared' && !Object.hasOwn(body, 'asuntoExpediente')) row.ASUNTO_EXPEDIENTE = null;
        if (fault === 'nullIgnored' && body.asuntoExpediente === null) row.ASUNTO_EXPEDIENTE = 'not cleared';
        row.fecha_registro = `2026-10-20 10:00:0${audit.get(id).edit + 1}`;
        if (fault === 'clobberOther') row.arbitraryLegacyColumn = 'changed';
        if (fault === 'clobberAsunto') row.ASUNTO_EXPEDIENTE = body.nombreExpediente;
        if (fault === 'rename') row.CODIGO_UNICO = 'unexpected-code';
        bodies.set(id, { ...bodies.get(id), ...body });
        bodies.get(id).numeroFolios = row.NUMERO_FOLIOS_CONTENIDOS;
        audit.get(id).edit++;
        return { idExpediente: id, codigoUnico: row.CODIGO_UNICO, actualizado: true };
      }
      if (route.endsWith('/edit-model')) return {
        expediente: detail(id), capabilities: { puedeEditar: true, puedeCambiarResponsable: true }
      };
      return detail(id);
    }
  };
  return { io, calls };
}

test('oraculo cubre exactamente los campos de DTO crear/editar actuales', () => {
  const dto = fs.readFileSync(path.resolve(__dirname,
    '../../../../MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs'), 'utf8');
  for (const [className, fields] of [['CrearExpedienteRequestDto', createFields], ['EditarExpedienteRequestDto', editFields]]) {
    const body = dto.split(`public sealed class ${className}`)[1].split('public sealed class ')[0];
    const properties = [...body.matchAll(/JsonPropertyName\("([^"]+)"\)/g)].map(x => x[1]);
    assert.deepEqual([...fields].sort(), properties.sort(), 'Si cambia contrato, agregar cobertura explicita');
  }
});
test('matriz incluye subserie/null, duplicados, variantes de ausencia y limites', () => {
  const cases = buildCases(fixtures, marker);
  assert.equal(cases.length, 9);
  assert.equal(cases[2].body.nombreExpediente, cases[0].body.nombreExpediente);
  assert.equal(Object.hasOwn(cases[3].body, 'nombreExpediente'), false);
  assert.equal(cases[4].body.nombreExpediente, null);
  assert.equal(cases[7].body.nombreExpediente.length, 70);
  assert.throws(() => buildCases([fixtures[0], fixtures[0]], marker));
});
test('recorrido completo registra, consulta y edita cada ID creado antes del siguiente', async () => {
  const { io, calls } = fakeIo();
  const evidence = {};
  await runLifecycle(io, fixtures, marker, evidence);
  assert.equal(evidence.status, 'passed');
  assert.equal(evidence.createdIds.length, 9);
  assert.equal(evidence.scenarios.length, 11);
  assert.ok(evidence.scenarios.every(x => x.status === 'passed'));
  const creates = calls.map((call, index) => ({ ...call, index })).filter(x => x.method === 'POST').slice(0, 9);
  for (let i = 0; i < creates.length; i++) {
    const between = calls.slice(creates[i].index + 1, creates[i + 1]?.index ?? calls.length);
    const edits = between.filter(x => x.method === 'PUT');
    assert.ok(edits.length >= 2);
    assert.ok(edits.every(x => x.route === `/api/gestion-expedientes/${100 + i}`));
  }
  assert.ok(calls.some(x => x.method === 'PUT' && !Object.hasOwn(x.body, 'nombreExpediente')));
});
for (const fault of ['omitTema', 'clobberOther', 'clobberAsunto', 'rename', 'staleWrites', 'staleAudit',
  'omittedCleared', 'nullIgnored']) {
  test(`el oraculo detecta ${fault}, conserva ID y marca fallo sin seguir creando`, async () => {
    const { io, calls } = fakeIo(fault);
    const evidence = {};
    await assert.rejects(runLifecycle(io, fixtures, marker, evidence), /SCRUM427_CHECK_FAILED/);
    assert.equal(evidence.status, 'failed');
    assert.equal(evidence.scenarios[0].status, 'failed');
    assert.deepEqual(evidence.createdIds, [100]);
    assert.equal(calls.filter(x => x.method === 'POST').length, 1);
  });
}
test('distingue null, vacio, saltos de linea y columnas extra al comparar snapshots', () => {
  assert.throws(() => compareUnchanged({ A: null }, { A: '' }, []));
  assert.throws(() => compareUnchanged({ A: 'a\nb' }, { A: 'a b' }, []));
  assert.throws(() => compareUnchanged({ A: 1 }, { A: 1, B: 2 }, []));
});
test('fallos externos no exponen secretos ni dejan escenario running', async () => {
  const { io } = fakeIo();
  io.snapshot = async () => { throw new Error('password=PRIVATE;server=PRIVATE'); };
  const evidence = {};
  await assert.rejects(runLifecycle(io, fixtures, marker, evidence), /SCRUM427_EXTERNAL_FAILURE/);
  assert.equal(evidence.status, 'failed');
  assert.ok(!JSON.stringify(evidence).includes('PRIVATE'));
});
