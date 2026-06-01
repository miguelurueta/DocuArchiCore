const test = require('node:test');
const assert = require('node:assert/strict');
const { applyCsvToInputTemplate, applyExcelToInputTemplate, buildFlowInputCsv, buildFlowInputExcel, buildFlowInputTemplate, mergeInputDefaults, parseCsvObjects, parseExcelObjects } = require('../src/flowInputFile');

test('mergeInputDefaults applies request and non-null optional defaults', () => {
  const config = { defaults: { IdEmpresa: 2 }, requestDefaults: { NombreDocumento: 'base.pdf' } };
  mergeInputDefaults(config, {
    defaults: { idAlmacen: '{{range:15576:16150}}' },
    requestDefaults: { IdDocumento: 'DOC-1' },
    optionalRequestDefaults: {
      IdExpediente: 10,
      FullText: null,
      Empty: ''
    },
    payloadOverrides: {
      CamposIndexacion: [
        { NombreCampo: 'RADICADO', Valor: 'TEST-001', EsObligatorio: true }
      ]
    }
  });

  assert.deepEqual(config.defaults, {
    IdEmpresa: 2,
    idAlmacen: '{{range:15576:16150}}'
  });
  assert.deepEqual(config.requestDefaults, {
    NombreDocumento: 'base.pdf',
    IdDocumento: 'DOC-1',
    IdExpediente: 10,
    CamposIndexacion: [
      { NombreCampo: 'RADICADO', Valor: 'TEST-001', EsObligatorio: true }
    ]
  });
});

test('buildFlowInputTemplate includes current defaults and optional field catalog', () => {
  const template = buildFlowInputTemplate({
    report: {
      runId: 'api-e2e-auto-test',
      finishedAt: '2026-05-29T00:00:00.000Z',
      missingInputs: []
    },
    config: {
      requestDefaults: { NombreDocumento: 'small.pdf' }
    },
    plan: {
      flow: 'auto',
      mode: 'inferred',
      filters: { target: 'almacenamiento' },
      autoMappings: [{ field: 'ArchivoTemporalId', producerStep: 'init', consumerStep: 'store' }],
      steps: [{ name: 'store', method: 'POST', path: '/api/store', mutating: true, destructive: false }]
    },
    generated: {
      defaults: { IdDocumento: 'DOC-1' },
      fields: [
        { step: 'store', path: 'IdDocumento', name: 'IdDocumento', type: 'string', required: true },
        { step: 'store', path: 'Documentos[].ArchivoTemporalId', name: 'ArchivoTemporalId', type: 'string', required: true },
        { step: 'store', path: 'CamposIndexacion', name: 'CamposIndexacion', type: 'array', required: false },
        { step: 'store', path: 'CamposIndexacion[].NombreCampo', name: 'NombreCampo', type: 'string', required: false },
        { step: 'store', path: 'Expediente', name: 'Expediente', type: 'object', required: false },
        { step: 'store', path: 'Expediente.IdExpediente', name: 'IdExpediente', type: 'integer', required: false },
        { step: 'store', path: 'NombreDocumento', name: 'NombreDocumento', type: 'string', required: false }
      ]
    }
  });

  assert.equal(template.requestDefaults.NombreDocumento, 'small.pdf');
  assert.equal(template.requestDefaults.IdDocumento, 'DOC-1');
  assert.equal(template.requiredFields.find((field) => field.name === 'IdDocumento').editable, true);
  assert.equal(template.requiredFields.find((field) => field.name === 'ArchivoTemporalId').editable, false);
  assert.equal(template.payloadOverrides.CamposIndexacion, null);
  assert.equal(template.payloadOverrides.Expediente, null);
  assert.equal(template.dynamicPayloadSections.length, 2);
  assert.equal(Object.prototype.hasOwnProperty.call(template.optionalRequestDefaults, 'NombreCampo'), false);
  assert.equal(Object.prototype.hasOwnProperty.call(template.optionalRequestDefaults, 'IdExpediente'), false);
  assert.equal(Object.prototype.hasOwnProperty.call(template.optionalRequestDefaults, 'NombreDocumento'), false);
  assert.equal(Object.prototype.hasOwnProperty.call(template.optionalRequestDefaults, 'Expediente'), false);
  assert.equal(template.allFields.length, 7);
  assert.equal(template.allFields.find((field) => field.name === 'Expediente').source, 'optional_user_decision');
  assert.equal(template.allFields.find((field) => field.name === 'ArchivoTemporalId').source, 'flow_output');
});

test('buildFlowInputCsv creates editable rows and import applies values', () => {
  const template = {
    requestDefaults: { NombreGabinete: 'small.pdf' },
    optionalRequestDefaults: { FullText: null },
    payloadOverrides: { CamposIndexacion: null, Expediente: null },
    requiredFields: [{ name: 'RutaTemporalId', path: 'RutaTemporalId', type: 'string', editable: false, step: 'POST /api/store' }],
    dynamicPayloadSections: [
      { api: 'POST /api/store', path: 'CamposIndexacion', name: 'CamposIndexacion', type: 'array' },
      { api: 'POST /api/store', path: 'Expediente', name: 'Expediente', type: 'object' }
    ],
    allFields: [
      { api: 'POST /api/store', path: 'NombreGabinete', name: 'NombreGabinete', type: 'string', required: true, editable: true, source: 'input_file_or_config', maxLength: 20 },
      { api: 'POST /api/store', path: 'CamposIndexacion[].NombreCampo', name: 'NombreCampo', type: 'string', editable: true },
      { api: 'POST /api/store', path: 'CamposIndexacion[].EsObligatorio', name: 'EsObligatorio', type: 'boolean', editable: true },
      { api: 'POST /api/store', path: 'Expediente.IdExpediente', name: 'IdExpediente', type: 'integer', editable: true }
    ]
  };
  const csv = buildFlowInputCsv(template);
  const rows = parseCsvObjects(csv);
  assert.equal(rows.find((row) => row.field === 'NombreGabinete').max, '20');
  const updatedCsv = rows.map((row) => {
    if (row.kind === 'requestDefault' && row.field === 'NombreGabinete') return { ...row, value: 'GD_PRODUCCION' };
    if (row.section === 'CamposIndexacion' && row.field === 'NombreCampo') return { ...row, value: 'NUMERO_RADICADO' };
    if (row.section === 'CamposIndexacion' && row.field === 'EsObligatorio') return { ...row, value: 'true' };
    if (row.section === 'Expediente' && row.field === 'IdExpediente') return { ...row, value: '123' };
    return row;
  });
  const headers = Object.keys(rows[0]);
  const editedCsv = [
    headers.join(','),
    ...updatedCsv.map((row) => headers.map((header) => row[header]).join(','))
  ].join('\n');
  const updated = applyCsvToInputTemplate(template, editedCsv);

  assert.equal(updated.requestDefaults.NombreGabinete, 'GD_PRODUCCION');
  assert.deepEqual(updated.payloadOverrides.CamposIndexacion, [{ NombreCampo: 'NUMERO_RADICADO', EsObligatorio: true }]);
  assert.deepEqual(updated.payloadOverrides.Expediente, { IdExpediente: 123 });
});

test('buildFlowInputExcel creates Spanish headers and import applies values', () => {
  const template = {
    requestDefaults: { NombreGabinete: 'small.pdf' },
    optionalRequestDefaults: {},
    payloadOverrides: { CamposIndexacion: null },
    requiredFields: [],
    dynamicPayloadSections: [
      { api: 'POST /api/store', path: 'CamposIndexacion', name: 'CamposIndexacion', type: 'array' }
    ],
    allFields: [
      { api: 'POST /api/store', path: 'NombreGabinete', name: 'NombreGabinete', type: 'string', required: true, editable: true, source: 'input_file_or_config', format: 'uuid' },
      { api: 'POST /api/store', path: 'CamposIndexacion[].NombreCampo', name: 'NombreCampo', type: 'string', editable: true },
      { api: 'POST /api/store', path: 'CamposIndexacion[].EsObligatorio', name: 'EsObligatorio', type: 'boolean', editable: true }
    ]
  };
  const excel = buildFlowInputExcel(template);
  assert.match(excel, /Valor a diligenciar/);
  assert.match(excel, /Formato/);
  assert.match(excel, /Como llenar este archivo/);

  const rows = parseExcelObjects(excel);
  assert.equal(rows[0].field, 'NombreGabinete');
  assert.equal(rows[0].format, 'uuid');
  assert.equal(rows[0].value, 'small.pdf');

  const editedExcel = excel
    .replace('<Data ss:Type="String">small.pdf</Data>', '<Data ss:Type="String">GD_PRODUCCION</Data>')
    .replace('<Data ss:Type="String"></Data></Cell><Cell ss:StyleID="Default"><Data ss:Type="String">NombreCampo</Data>', '<Data ss:Type="String">NUMERO_RADICADO</Data></Cell><Cell ss:StyleID="Default"><Data ss:Type="String">NombreCampo</Data>')
    .replace('<Data ss:Type="String"></Data></Cell><Cell ss:StyleID="Default"><Data ss:Type="String">EsObligatorio</Data>', '<Data ss:Type="String">true</Data></Cell><Cell ss:StyleID="Default"><Data ss:Type="String">EsObligatorio</Data>');
  const updated = applyExcelToInputTemplate(template, editedExcel);

  assert.equal(updated.requestDefaults.NombreGabinete, 'GD_PRODUCCION');
  assert.deepEqual(updated.payloadOverrides.CamposIndexacion, [{ NombreCampo: 'NUMERO_RADICADO', EsObligatorio: true }]);
});
