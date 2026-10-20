// Explicit oracle: request fields must not silently disappear from coverage.
const mappings = {
  aliasExpediente: 'ALEAS_EXPEDIENTE',
  temaExpediente: 'TEMA_EXPEDIENTE', asuntoExpediente: 'ASUNTO_EXPEDIENTE',
  observacionExpediente: 'OBSERVACION_EXPEDIENTE',
  nombreSolicitante: 'NOMBRE_PERSONA_EXPEDIENTE',
  identificacionSolicitante: 'IDENTIFICACION_PERSONA_EXPEDIENTE',
  idTipoExpediente: 'RA_TIP_EXPE_ID_TIPO_EXPEDIENTE',
  idTipoUnidadDocumental: 'ID_TIPO_UNIDAD_DOCUMENTAL',
  idInstrumento: 'id_instrumento', idCiclo: 'Id_tipos_ciclo_archivo',
  idFondo: 'ID_FONDO', idArea: 'CODIGO_AREA_TRD', idSerie: 'CODIGO_SERIE_TRD',
  idSubSerie: 'CODIGO_SUB_SERIE_TRD', fechaExtremaInicial: 'FECHA_EXTREMA_INICIAL',
  fechaExtremaFinal: 'FECHA_EXTREMA_FINAL', numeroFolios: 'NUMERO_FOLIOS_CONTENIDOS',
  nombreResponsable: 'NOMBRE_RESPONSABLE_EXPEDIENTE',
  identificacionResponsable: 'IDENFICACION_RESPONSABLE_EXPEDIENTE',
  idUnidadConservacion: 'TIPO_UNIDAD_ID_TIPO'
};
const createFields = ['nombreExpediente', 'idOrganigrama', ...Object.keys(mappings)];
const editFields = createFields.concat('rowVersion');
const unsupported = ['paginasDigitalizadas', 'documentosElectronicos'];
const requiredIds = ['idTipoExpediente', 'idTipoUnidadDocumental', 'idInstrumento',
  'idCiclo', 'idOrganigrama', 'idArea', 'idSerie'];
const optionalIds = ['idFondo', 'idSubSerie', 'idUnidadConservacion'];
const date = value => value == null ? null : String(value).slice(0, 10);
function check(condition, label) {
  // Deliberately omit actual values (DB rows or HTTP errors can contain secrets/PII).
  if (!condition) throw new Error(`SCRUM427_CHECK_FAILED: ${label}`);
}
function equal(actual, expected, label) {
  check(JSON.stringify(actual) === JSON.stringify(expected), label);
}
function validateFixtures(fixtures) {
  check(Array.isArray(fixtures) && fixtures.length === 2, 'dos fixtures: con y sin subserie');
  for (const fixture of fixtures) {
    for (const key of requiredIds) check(Number.isSafeInteger(fixture[key]) && fixture[key] > 0, `fixture ${key}`);
    for (const key of optionalIds) check(fixture[key] === null ||
      (Number.isSafeInteger(fixture[key]) && fixture[key] > 0), `fixture ${key} positivo o null`);
    check(Object.keys(fixture).every(k => [...requiredIds, ...optionalIds].includes(k)), 'fixture sin propiedades desconocidas');
  }
  check(fixtures.some(x => x.idSubSerie === null) && fixtures.some(x => x.idSubSerie > 0), 'cobertura subserie/null');
  for (const key of ['idFondo', 'idUnidadConservacion'])
    check(fixtures.some(x => x[key] > 0), `al menos un fixture informa ${key}`);
}
function buildCases(fixtures, marker) {
  validateFixtures(fixtures);
  check(/^SCRUM427-[a-zA-Z0-9-]{1,40}$/.test(marker), 'marcador QA');
  const base = (fixture, label) => ({
    ...fixture, nombreExpediente: `${marker}-${label}`,
    aliasExpediente: `${marker}-${label}-alias`,
    temaExpediente: `Tema ${marker}\nsegunda linea\tfin`,
    asuntoExpediente: `Asunto ${marker} distinto`,
    observacionExpediente: `Observacion ${marker}\ntexto\tindependiente`,
    nombreSolicitante: `Solicitante ${marker}`,
    identificacionSolicitante: `SOL-${marker}`,
    fechaExtremaInicial: '2026-01-15', fechaExtremaFinal: '2026-02-15',
    numeroFolios: 3, nombreResponsable: `QA ${marker}`,
    identificacionResponsable: `QA-ID-${marker}`
  });
  const cases = fixtures.map((f, i) => ({ name: i === 0 ? 'clasificacion-1' : 'clasificacion-2', body: base(f, String(i)) }));
  cases.push({ name: 'nombre-repetido', body: { ...base(fixtures[0], 'duplicado'), nombreExpediente: cases[0].body.nombreExpediente } });
  for (const [name, value] of [['omitido', undefined], ['null', null], ['vacio', ''], ['espacios', '   ']]) {
    const body = base(fixtures[0], name);
    if (value === undefined) delete body.nombreExpediente;
    else body.nombreExpediente = value;
    cases.push({ name: `nombre-${name}`, body });
  }
  cases.push({ name: 'nombre-70', body: { ...base(fixtures[0], '70'),
    nombreExpediente: marker.padEnd(70, 'X'), identificacionSolicitante: marker.padEnd(60, 'S') } });
  cases.push({ name: 'nombre-trim', body: { ...base(fixtures[0], 'trim'), nombreExpediente: `  ${marker}-trim  ` } });
  return cases;
}
function compareRequest(row, body, columns = mappings) {
  for (const [field, column] of Object.entries(columns)) {
    const expected = body[field] ?? null;
    equal(field.startsWith('fecha') ? date(row[column]) : row[column],
      expected, `persistencia ${field}/${column}`);
  }
  equal(row.TIPO_EXPEDIENTE, body.idTipoExpediente, 'TIPO_EXPEDIENTE');
}
function compareDetail(detail, row, body) {
  equal(detail.idExpediente, row.ID_EXPEDIENTE, 'lectura ID');
  equal(detail.codigoUnico, row.CODIGO_UNICO, 'lectura codigoUnico');
  equal(detail.nombreExpediente, row.CODIGO_UNICO, 'lectura nombreExpediente');
  equal(detail.paginasDigitalizadas, row.NUMERO_DIGITALIZADO_CONTENIDO, 'lectura contador digital');
  equal(detail.documentosElectronicos, row.NUMERO_ELECTRONICO_CONTENIDO, 'lectura contador electronico');
  equal(detail.idOrganigrama, body.idOrganigrama, 'lectura organigrama');
  for (const field of editFields.filter(x => !['nombreExpediente', 'rowVersion', 'idOrganigrama'].includes(x))) {
    check(Object.hasOwn(detail, field), `edit-model publica ${field}`);
    equal(field.startsWith('fecha') ? date(detail[field]) : detail[field],
      body[field] ?? null, `edit-model ${field}`);
  }
  equal(date(detail.fechaRetencionGestion), date(row.fecha_ret_gestion), 'lectura retencion gestion');
  equal(date(detail.fechaRetencionCentral), date(row.fecha_ret_central), 'lectura retencion central');
  equal(detail.estadoExpediente, row.ESTADO_EXPEDIENTE, 'lectura estado');
  equal(detail.estadoPublico, row.Estado_Publico_Sub_Expediente, 'lectura publicidad');
  check(typeof detail.rowVersion === 'string' && detail.rowVersion.length > 0, 'rowVersion disponible');
}
function compareUnchanged(before, after, allowed) {
  equal(Object.keys(after).sort(), Object.keys(before).sort(), 'mismas columnas SQL');
  for (const key of Object.keys(before)) {
    if (!allowed.includes(key)) equal(after[key], before[key], `columna preservada ${key}`);
  }
}

// Dependencies are adapters to the existing HTTP/auth/MySQL infrastructure.
// Unit tests exercise the oracle with intentionally broken adapters; only live mode proves persistence.
async function runLifecycle(io, fixtures, marker, evidence) {
  const cases = buildCases(fixtures, marker);
  evidence.unsupportedWrites = unsupported;
  evidence.editDescriptionPolicy = 'editar; omitido conserva; null explicito limpia';
  evidence.renamePolicy = 'nombre informado renombra hasta 70; omitido conserva; null invalido';
  evidence.createdIds = [];
  evidence.scenarios = [];
  evidence.status = 'running';
  const seen = new Set();
  let firstCode;
  async function step(name, action) {
    const item = { name, status: 'running', startedAtUtc: new Date().toISOString() };
    evidence.scenarios.push(item);
    await io.save(evidence);
    try {
      const result = await action();
      item.status = 'passed';
      return result;
    } catch (error) {
      item.status = 'failed';
      item.failure = String(error.message).startsWith('SCRUM427_') ? error.message : 'SCRUM427_EXTERNAL_FAILURE';
      throw new Error(item.failure);
    } finally {
      await io.save(evidence);
    }
  }
  try {
    // Resolve catalogs and expected names BEFORE creating any data.
    const catalogExpectations = [];
    for (const fixture of fixtures) catalogExpectations.push(await io.catalog(fixture));
    for (let index = 0; index < cases.length; index++) {
      const scenario = cases[index];
      await step(scenario.name, async () => {
        const body = scenario.body;
        if (scenario.name === 'nombre-repetido') body.nombreExpediente = firstCode;
        const expectedCatalog = catalogExpectations[index === 1 ? 1 : 0];
        const created = await io.api('POST', '/api/gestion-expedientes', body, 201);
        const id = created.idExpediente;
        check(Number.isSafeInteger(id) && id > 0 && !seen.has(id), 'nuevo ID unico');
        seen.add(id);
        // Save ID immediately: failed assertions must not leave an unreported fixture.
        evidence.createdIds.push(id);
        await io.save(evidence);
        const before = await io.snapshot(id);
        equal(before.ID_EXPEDIENTE, id, 'ID persistido');
        const supplied = body.nombreExpediente?.trim();
        check(typeof created.codigoUnico === 'string' && created.codigoUnico.length <= 70, 'codigo respuesta');
        if (supplied) equal(created.codigoUnico, supplied, 'nombre informado');
        else {
          check(Number.isSafeInteger(created.consecutivo) && created.consecutivo > 0, 'consecutivo generado');
          const year = String(before.FECHA_CREACION).slice(2, 4);
          equal(created.codigoUnico, year + String(created.consecutivo).padStart(8, '0'), 'nombre autogenerado');
        }
        if (index === 0) firstCode = created.codigoUnico;
        if (scenario.name === 'nombre-repetido') equal(created.codigoUnico, firstCode, 'duplicados permitidos');
        equal(before.CODIGO_UNICO, created.codigoUnico, 'codigo persistido');
        equal(before.CODIGO_LARGO, created.codigoCorto, 'codigo corto persistido');
        equal(created.aliasExpediente, body.aliasExpediente, 'alias respuesta creacion');
        equal(date(created.fechaRetencionGestion), date(before.fecha_ret_gestion), 'retencion creacion gestion');
        equal(date(created.fechaRetencionCentral), date(before.fecha_ret_central), 'retencion creacion central');
        compareRequest(before, body);
        for (const [column, value] of Object.entries(expectedCatalog)) equal(before[column], value, `catalogo ${column}`);
        equal(before.ID_USUARIO_GESTION, io.userId, 'autor del registro');
        equal(before.ID_EMPRESA_EXPEDIENTE, io.companyId, 'empresa del registro');
        equal(before.MODULO_PRODUCTOR, 'DOCUARCHI_API', 'modulo productor');
        equal(before.ESTADO_EXPEDIENTE, 1, 'estado inicial');
        equal(before.Estado_Publico_Sub_Expediente, 0, 'publicidad inicial');
        equal(before.NUMERO_DIGITALIZADO_CONTENIDO, 0, 'contador digital inicial');
        equal(before.NUMERO_ELECTRONICO_CONTENIDO, 0, 'contador electronico inicial');
        await io.verifyCreationDefaults(before, Object.keys(expectedCatalog));
        const auditBefore = await io.audit(id);
        equal(auditBefore, { create: 1, edit: 0 }, 'auditoria creacion');
        const xmlBefore = await io.xmlDigest(id, before.ID_DISCO);
        check(typeof xmlBefore === 'string' && xmlBefore.length === 64, 'XML creado y no vacio');
        const model = await io.api('GET', `/api/gestion-expedientes/${id}/edit-model`, undefined, 200);
        check(model.capabilities?.puedeEditar === true, 'capacidad editar');
        check(model.capabilities?.puedeCambiarResponsable === true, 'fixture permite cambiar responsable');
        compareDetail(model.expediente, before, body);
        const detailBefore = await io.api('GET', `/api/gestion-expedientes/${id}`, undefined, 200);
        equal(detailBefore.idExpediente, id, 'detalle antes ID');
        equal(detailBefore.codigoUnico, before.CODIGO_UNICO, 'detalle antes codigo');
        const edit = Object.fromEntries(editFields.filter(x => x !== 'rowVersion').map(key =>
          [key, key === 'nombreExpediente' ? created.codigoUnico : body[key]]));
        edit.rowVersion = model.expediente.rowVersion;
        // Case 1 renames to the first saved name; case 2 inserts that same name.
        edit.nombreExpediente = index === 7 ? marker.padEnd(70, 'R') : `${marker}-${index <= 2 ? 0 : index}-renamed`;
        edit.aliasExpediente = `${body.aliasExpediente}-edit`;
        edit.temaExpediente = `Tema edit ${marker}\nsegunda linea\tfin`;
        edit.asuntoExpediente = `Asunto edit ${marker}`;
        edit.observacionExpediente = `Observacion edit ${marker}`;
        edit.nombreSolicitante = `Solicitante edit ${marker}`;
        edit.identificacionSolicitante = index === 7 ? marker.padEnd(60, 'E') : `SOL-EDIT-${marker}`;
        edit.numeroFolios = 9;
        edit.nombreResponsable = `QA edit ${marker}`;
        edit.identificacionResponsable = `QA-EDIT-${marker}`;
        const edited = await io.api('PUT', `/api/gestion-expedientes/${id}`, edit, 200);
        equal(edited.idExpediente, id, 'PUT mismo ID');
        equal(edited.codigoUnico, edit.nombreExpediente, 'PUT nombre actualizado');
        if (index === 0) firstCode = edited.codigoUnico;
        equal(edited.actualizado, true, 'PUT actualizado');
        const after = await io.snapshot(id);
        compareRequest(after, { ...body, ...edit });
        compareUnchanged(before, after, ['CODIGO_UNICO', 'TEMA_EXPEDIENTE', 'ASUNTO_EXPEDIENTE',
          'OBSERVACION_EXPEDIENTE', 'NOMBRE_PERSONA_EXPEDIENTE', 'IDENTIFICACION_PERSONA_EXPEDIENTE',
          'ALEAS_EXPEDIENTE', 'NUMERO_FOLIOS_CONTENIDOS',
          'NOMBRE_RESPONSABLE_EXPEDIENTE', 'IDENFICACION_RESPONSABLE_EXPEDIENTE', 'fecha_registro']);
        check(before.fecha_registro !== after.fecha_registro, 'version SQL cambia');
        const reloaded = await io.api('GET', `/api/gestion-expedientes/${id}/edit-model`, undefined, 200);
        compareDetail(reloaded.expediente, after, edit);
        check(reloaded.expediente.rowVersion !== edit.rowVersion, 'rowVersion cambia');
        const detailAfter = await io.api('GET', `/api/gestion-expedientes/${id}`, undefined, 200);
        equal(detailAfter.idExpediente, id, 'detalle despues ID');
        equal(detailAfter.codigoUnico, edit.nombreExpediente, 'detalle despues codigo');
        equal(detailAfter.aliasExpediente, edit.aliasExpediente, 'detalle despues alias');
        for (const field of ['temaExpediente', 'asuntoExpediente', 'observacionExpediente',
          'nombreSolicitante', 'identificacionSolicitante'])
          equal(detailAfter[field], edit[field], `detalle despues ${field}`);
        equal(await io.audit(id), { create: 1, edit: 1 }, 'auditoria edicion');
        equal(await io.xmlDigest(id, after.ID_DISCO), xmlBefore, 'edicion no altera indice XML');
        // Failed write must leave EVERY column and audit unchanged.
        await io.api('PUT', `/api/gestion-expedientes/${id}`,
          { ...edit, aliasExpediente: `${marker}-STALE` }, 409, 'EXPEDIENTE_EDIT_CONCURRENCY');
        compareUnchanged(after, await io.snapshot(id), []);
        equal(await io.audit(id), { create: 1, edit: 1 }, 'rechazo no audita escritura');
        equal(await io.xmlDigest(id, after.ID_DISCO), xmlBefore, 'rechazo conserva XML');
        if (index === 0) {
          // Exercise all nullable omissions against an actual saved row, then explicit clears.
          const omitted = Object.fromEntries([...requiredIds, 'fechaExtremaInicial'].map(k => [k, edit[k]]));
          omitted.rowVersion = reloaded.expediente.rowVersion;
          await io.api('PUT', `/api/gestion-expedientes/${id}`, omitted, 200);
          const preserved = await io.snapshot(id);
          compareUnchanged(after, preserved, ['fecha_registro']);
          const preservedModel = await io.api('GET', `/api/gestion-expedientes/${id}/edit-model`, undefined, 200);
          compareDetail(preservedModel.expediente, preserved, edit);
          equal(await io.audit(id), { create: 1, edit: 2 }, 'omision audita una edicion');
          const clear = { ...omitted, rowVersion: preservedModel.expediente.rowVersion,
            aliasExpediente: null, temaExpediente: '', asuntoExpediente: null,
            observacionExpediente: null, nombreSolicitante: null, identificacionSolicitante: null,
            nombreResponsable: null, identificacionResponsable: null, fechaExtremaFinal: null,
            numeroFolios: null };
          await io.api('PUT', `/api/gestion-expedientes/${id}`, clear, 200);
          const cleared = await io.snapshot(id);
          const clearedBody = { ...edit, ...clear, numeroFolios: 0 };
          compareRequest(cleared, clearedBody);
          compareUnchanged(preserved, cleared, [...Object.keys(clear).filter(k => k in mappings).map(k => mappings[k]), 'fecha_registro']);
          const clearedModel = await io.api('GET', `/api/gestion-expedientes/${id}/edit-model`, undefined, 200);
          compareDetail(clearedModel.expediente, cleared, clearedBody);
          equal(await io.audit(id), { create: 1, edit: 3 }, 'null audita una edicion');
          for (const invalid of [
            { nombreExpediente: null }, { nombreExpediente: '' }, { nombreExpediente: '   ' },
            { nombreExpediente: 'X'.repeat(71) }, { identificacionSolicitante: 'X'.repeat(61) },
            { numeroFolios: -1 }, { paginasDigitalizadas: 5 }, { campoDesconocido: 'x' },
            { fechaExtremaInicial: '0999-01-01' }, { fechaExtremaInicial: '9999-12-31' }
          ]) {
            await io.api('PUT', `/api/gestion-expedientes/${id}`,
              { ...omitted, rowVersion: clearedModel.expediente.rowVersion, ...invalid }, 400);
          }
          compareUnchanged(cleared, await io.snapshot(id), []);
          equal(await io.audit(id), { create: 1, edit: 3 }, 'invalidos no escriben ni auditan');
          equal(await io.xmlDigest(id, cleared.ID_DISCO), xmlBefore, 'omision null e invalidos conservan XML');
          evidence.scenarios.at(-1).nullableAndValidation = 'omitted-preserved-explicit-null-cleared-10-invalid-edits-rejected';
        }
        evidence.scenarios.at(-1).verification = {
          idExpediente: id, createFields: Object.keys(body), editFields: Object.keys(edit),
          sqlColumnsCheckedForPreservation: Object.keys(before).length,
          catalogColumns: Object.keys(expectedCatalog), xml: 'created-and-preserved', stale: 'rejected-without-writes'
        };
      });
    }
    await step('nombre-71-rechazado-sin-insercion', async () => {
      const body = { ...cases[0].body, nombreExpediente: marker.padEnd(71, 'X'), aliasExpediente: `${marker}-REJECT71` };
      equal(await io.countAlias(body.aliasExpediente), 0, 'marcador negativo inexistente');
      await io.api('POST', '/api/gestion-expedientes', body, 400);
      equal(await io.countAlias(body.aliasExpediente), 0, 'nombre 71 no inserta');
    });
    await step('campos-invalidos-rechazados-sin-insercion', async () => {
      const alias = `${marker}-INVALID`;
      equal(await io.countAlias(alias), 0, 'marcador invalido inexistente');
      for (const invalid of [
        { identificacionSolicitante: 'X'.repeat(61) }, { documentosElectronicos: 1 },
        { campoDesconocido: 'x' }, { numeroFolios: -1 },
        { fechaExtremaInicial: '0999-01-01' }, { fechaExtremaInicial: '9999-12-31', fechaExtremaFinal: null }
      ]) {
        const body = { ...cases[0].body, ...invalid, aliasExpediente: alias };
        await io.api('POST', '/api/gestion-expedientes', body, 400);
      }
      equal(await io.countAlias(alias), 0, 'campos invalidos no insertan');
    });
    evidence.status = 'passed';
  } catch (error) {
    evidence.status = 'failed';
    throw error;
  } finally {
    evidence.finishedAtUtc = new Date().toISOString();
    await io.save(evidence);
  }
}
module.exports = { mappings, createFields, editFields, unsupported, check, equal,
  validateFixtures, buildCases, compareRequest, compareDetail, compareUnchanged, runLifecycle };
