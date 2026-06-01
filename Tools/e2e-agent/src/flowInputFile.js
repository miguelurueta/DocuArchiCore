function hasValue(value) {
  if (value === null || value === undefined) return false;
  if (typeof value === 'string' && value.trim() === '') return false;
  return true;
}

function mergeInputDefaults(config, input = {}) {
  const defaults = Object.fromEntries(
    Object.entries(input.defaults || {}).filter(([, value]) => hasValue(value))
  );
  const requestDefaults = {
    ...(input.requestDefaults || {}),
    ...(input.optionalRequestDefaults || {}),
    ...(input.payloadOverrides || {})
  };
  const filtered = Object.fromEntries(
    Object.entries(requestDefaults).filter(([, value]) => hasValue(value))
  );
  config.defaults = {
    ...(config.defaults || {}),
    ...defaults
  };
  config.requestDefaults = {
    ...(config.requestDefaults || {}),
    ...filtered
  };
  return config;
}

function normalizeName(value) {
  return String(value || '').toLowerCase().replace(/[^a-z0-9]/g, '');
}

function csvEscape(value) {
  const text = value === null || value === undefined ? '' : String(value);
  return /[",\r\n]/.test(text) ? `"${text.replace(/"/g, '""')}"` : text;
}

function csvLine(values) {
  return values.map(csvEscape).join(',');
}

function xmlEscape(value) {
  return String(value === null || value === undefined ? '' : value)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;');
}

function xmlUnescape(value) {
  return String(value || '')
    .replace(/&quot;/g, '"')
    .replace(/&gt;/g, '>')
    .replace(/&lt;/g, '<')
    .replace(/&amp;/g, '&');
}

function parseCsv(text) {
  const rows = [];
  let row = [];
  let value = '';
  let quoted = false;
  for (let index = 0; index < text.length; index += 1) {
    const char = text[index];
    const next = text[index + 1];
    if (quoted) {
      if (char === '"' && next === '"') {
        value += '"';
        index += 1;
      } else if (char === '"') {
        quoted = false;
      } else {
        value += char;
      }
      continue;
    }
    if (char === '"') {
      quoted = true;
    } else if (char === ',') {
      row.push(value);
      value = '';
    } else if (char === '\n') {
      row.push(value);
      rows.push(row);
      row = [];
      value = '';
    } else if (char !== '\r') {
      value += char;
    }
  }
  if (value || row.length) {
    row.push(value);
    rows.push(row);
  }
  return rows;
}

function parseCsvObjects(text) {
  const rows = parseCsv(text).filter((row) => row.some((cell) => String(cell).trim() !== ''));
  const [headers = [], ...items] = rows;
  return items.map((row) => Object.fromEntries(headers.map((header, index) => [header, row[index] ?? ''])));
}

const excelHeaders = [
  ['Valor a diligenciar', 'value'],
  ['Campo', 'field'],
  ['Grupo', 'section'],
  ['API', 'api'],
  ['Requerido', 'required'],
  ['Editable', 'editable'],
  ['Tipo', 'type'],
  ['Formato', 'format'],
  ['Min', 'min'],
  ['Max', 'max'],
  ['Enum', 'enum'],
  ['Ruta en body', 'path'],
  ['Ayuda', 'notes'],
  ['_kind', 'kind'],
  ['_mode', 'mode'],
  ['_itemKey', 'itemKey'],
  ['_source', 'source']
];

const excelHeaderAliases = Object.fromEntries(excelHeaders.map(([label, key]) => [label, key]));

function parseExcelObjects(text) {
  const rows = [...String(text).matchAll(/<Row\b[^>]*>([\s\S]*?)<\/Row>/gi)]
    .map((rowMatch) => [...rowMatch[1].matchAll(/<Cell\b[^>]*>([\s\S]*?)<\/Cell>/gi)]
      .map((cellMatch) => {
        const dataMatch = /<Data\b[^>]*>([\s\S]*?)<\/Data>/i.exec(cellMatch[1]);
        return dataMatch ? xmlUnescape(dataMatch[1]) : '';
      }))
    .filter((row) => row.some((cell) => String(cell).trim() !== ''));
  const [headers = [], ...items] = rows;
  const normalizedHeaders = headers.map((header) => excelHeaderAliases[header] || header);
  return items.map((row) => Object.fromEntries(normalizedHeaders.map((header, index) => [header, row[index] ?? ''])));
}

function parseTypedValue(rawValue, type) {
  if (!hasValue(rawValue)) return undefined;
  if (type === 'boolean') return String(rawValue).toLowerCase() === 'true';
  if (type === 'integer' || type === 'number') return Number(rawValue);
  try {
    return JSON.parse(rawValue);
  } catch {
    return rawValue;
  }
}

function fieldMeta(template, name) {
  return (template.allFields || []).find((field) => normalizeName(field.name) === normalizeName(name)) || {};
}

function buildFlowInputCsv(template) {
  const headers = ['value', 'field', 'section', 'api', 'required', 'editable', 'type', 'format', 'min', 'max', 'enum', 'path', 'notes', 'kind', 'mode', 'itemKey', 'source'];
  const rows = [headers];
  for (const [name, value] of Object.entries(template.requestDefaults || {})) {
    const meta = fieldMeta(template, name);
    rows.push([value, name, 'requestDefaults', meta.api || '', meta.required === true, meta.editable !== false, meta.type || '', meta.format || '', limitMin(meta), limitMax(meta), enumText(meta), meta.path || name, 'Editable required/default value', 'requestDefault', '', '', meta.source || 'input_file_or_config']);
  }
  for (const [name, value] of Object.entries(template.optionalRequestDefaults || {})) {
    const meta = fieldMeta(template, name);
    rows.push([value, name, 'optionalRequestDefaults', meta.api || '', false, true, meta.type || '', meta.format || '', limitMin(meta), limitMax(meta), enumText(meta), meta.path || name, 'Leave value empty to omit', 'optionalDefault', '', '', 'optional_user_decision']);
  }
  for (const section of template.dynamicPayloadSections || []) {
    const children = (template.allFields || []).filter((field) =>
      String(field.path || '').startsWith(`${section.path}.`) ||
      String(field.path || '').startsWith(`${section.path}[]`)
    );
    if (!children.length) {
      rows.push(['', section.name, section.name, section.api, false, true, section.type, '', '', '', '', section.path, 'Dynamic section', 'payloadOverride', section.type === 'array' ? 'array' : 'object', section.type === 'array' ? '1' : '', 'user_defined']);
      continue;
    }
    for (const child of children) {
      rows.push(['', child.name, section.name, child.api || section.api, child.required === true, child.editable !== false, child.type || '', child.format || '', limitMin(child), limitMax(child), enumText(child), child.path, 'Fill value to include in payloadOverrides', 'payloadOverride', section.type === 'array' ? 'array' : 'object', section.type === 'array' ? '1' : '', 'user_defined']);
    }
  }
  for (const field of template.requiredFields || []) {
    if (field.editable === false) {
      rows.push(['', field.name, 'flow_output', field.step || '', true, false, field.type || '', field.format || '', limitMin(field), limitMax(field), enumText(field), field.path, 'Produced by previous API call; do not edit', 'flowOutput', '', '', 'flow_output']);
    }
  }
  return `${rows.map(csvLine).join('\n')}\n`;
}

function limitMin(field) {
  return field.minLength ?? field.minimum ?? '';
}

function limitMax(field) {
  return field.maxLength ?? field.maximum ?? '';
}

function enumText(field) {
  return Array.isArray(field.enum) ? field.enum.join('|') : '';
}

function buildFlowInputExcel(template) {
  const rows = parseCsv(buildFlowInputCsv(template));
  const headers = rows[0] || [];
  const displayHeaders = headers.map((header) => excelHeaders.find(([, key]) => key === header)?.[0] || header);
  const displayRows = [displayHeaders, ...rows.slice(1)];
  const columnWidths = [160, 140, 150, 320, 90, 90, 90, 90, 70, 70, 160, 220, 280, 80, 80, 80, 140];
  const body = displayRows.map((row, rowIndex) => {
    const styleId = rowIndex === 0 ? 'Header' : row[5] === 'false' ? 'Locked' : 'Default';
    const cells = headers.map((_, index) => {
      const value = row[index] ?? '';
      return `<Cell ss:StyleID="${styleId}"><Data ss:Type="String">${xmlEscape(value)}</Data></Cell>`;
    }).join('');
    return `<Row>${cells}</Row>`;
  }).join('\n');

  return `<?xml version="1.0"?>
<?mso-application progid="Excel.Sheet"?>
<Workbook xmlns="urn:schemas-microsoft-com:office:spreadsheet"
 xmlns:o="urn:schemas-microsoft-com:office:office"
 xmlns:x="urn:schemas-microsoft-com:office:excel"
 xmlns:ss="urn:schemas-microsoft-com:office:spreadsheet">
 <Styles>
  <Style ss:ID="Default"><Alignment ss:Vertical="Top" ss:WrapText="1"/></Style>
  <Style ss:ID="Header"><Font ss:Bold="1"/><Interior ss:Color="#D9EAF7" ss:Pattern="Solid"/><Alignment ss:Vertical="Top" ss:WrapText="1"/></Style>
  <Style ss:ID="Locked"><Interior ss:Color="#F2F2F2" ss:Pattern="Solid"/><Alignment ss:Vertical="Top" ss:WrapText="1"/></Style>
 </Styles>
 <Worksheet ss:Name="Completar">
  <Table>
${columnWidths.map((width) => `   <Column ss:Width="${width}"/>`).join('\n')}
${body}
  </Table>
  <WorksheetOptions xmlns="urn:schemas-microsoft-com:office:excel">
   <FreezePanes/>
   <FrozenNoSplit/>
   <SplitHorizontal>1</SplitHorizontal>
   <TopRowBottomPane>1</TopRowBottomPane>
   <ActivePane>2</ActivePane>
  </WorksheetOptions>
 </Worksheet>
 <Worksheet ss:Name="Instrucciones">
  <Table>
   <Column ss:Width="760"/>
   <Row><Cell ss:StyleID="Header"><Data ss:Type="String">Como llenar este archivo</Data></Cell></Row>
   <Row><Cell><Data ss:Type="String">1. Edite solo la columna "Valor a diligenciar".</Data></Cell></Row>
   <Row><Cell><Data ss:Type="String">2. Use las columnas Campo, Grupo, API, Requerido, Editable, Tipo, Formato, Min, Max, Enum y Ayuda para decidir que valores llenar.</Data></Cell></Row>
   <Row><Cell><Data ss:Type="String">3. No edite columnas que empiezan por guion bajo: _kind, _mode, _itemKey, _source.</Data></Cell></Row>
   <Row><Cell><Data ss:Type="String">4. Las filas con Editable=false son producidas por otra API del flujo y no deben modificarse.</Data></Cell></Row>
   <Row><Cell><Data ss:Type="String">5. Guarde el archivo como .xls y ejecute input:import-excel para actualizar el .inputs.json.</Data></Cell></Row>
  </Table>
 </Worksheet>
</Workbook>
`;
}

function applyCsvToInputTemplate(template, csvText) {
  const rows = parseCsvObjects(csvText);
  return applyRowsToInputTemplate(template, rows);
}

function applyExcelToInputTemplate(template, excelText) {
  const rows = parseExcelObjects(excelText);
  return applyRowsToInputTemplate(template, rows);
}

function applyRowsToInputTemplate(template, rows) {
  const next = {
    ...template,
    requestDefaults: { ...(template.requestDefaults || {}) },
    optionalRequestDefaults: { ...(template.optionalRequestDefaults || {}) },
    payloadOverrides: { ...(template.payloadOverrides || {}) }
  };
  const arraySections = new Map();
  const objectSections = new Map();

  for (const row of rows) {
    const value = parseTypedValue(row.value, row.type);
    if (value === undefined) continue;
    if (row.kind === 'requestDefault') {
      next.requestDefaults[row.field] = value;
    } else if (row.kind === 'optionalDefault') {
      next.optionalRequestDefaults[row.field] = value;
    } else if (row.kind === 'payloadOverride') {
      const section = row.section;
      if (row.mode === 'object') {
        if (!objectSections.has(section)) objectSections.set(section, {});
        objectSections.get(section)[row.field] = value;
      } else {
        const key = `${section}::${row.itemKey || '1'}`;
        if (!arraySections.has(key)) arraySections.set(key, { section, item: {} });
        arraySections.get(key).item[row.field] = value;
      }
    }
  }

  for (const [section, item] of objectSections.entries()) {
    next.payloadOverrides[section] = item;
  }
  const groupedArrays = new Map();
  for (const { section, item } of arraySections.values()) {
    if (!groupedArrays.has(section)) groupedArrays.set(section, []);
    groupedArrays.get(section).push(item);
  }
  for (const [section, items] of groupedArrays.entries()) {
    next.payloadOverrides[section] = items;
  }
  return next;
}

function buildFlowInputTemplate({ report, plan, config, generated }) {
  const fields = generated.fields || [];
  const requestDefaults = {
    ...(config?.requestDefaults || {}),
    ...(generated.defaults || {})
  };
  const resolvedNames = new Set(Object.keys(requestDefaults).map(normalizeName));
  const producedNames = new Set((plan.autoMappings || []).map((mapping) => normalizeName(mapping.field)));
  for (const step of plan.steps || []) {
    for (const output of Object.keys(step.save || {})) {
      producedNames.add(normalizeName(output));
    }
  }
  const requiredFields = fields
    .filter((field) => field.required)
    .map((field) => {
      const producedByFlow = producedNames.has(normalizeName(field.name));
      return {
        step: field.step,
        path: field.path,
        name: field.name,
        type: field.type,
        format: field.format,
        minLength: field.minLength,
        maxLength: field.maxLength,
        minimum: field.minimum,
        maximum: field.maximum,
        enum: field.enum,
        editable: !producedByFlow,
        source: producedByFlow ? 'flow_output' : 'input_file_or_config'
      };
    });
  const allFields = fields.map((field) => {
    const producedByFlow = producedNames.has(normalizeName(field.name));
    const alreadyResolved = resolvedNames.has(normalizeName(field.name));
    return {
      step: field.step,
      api: field.step,
      path: field.path,
      name: field.name,
      type: field.type,
      format: field.format,
      minLength: field.minLength,
      maxLength: field.maxLength,
      minimum: field.minimum,
      maximum: field.maximum,
      enum: field.enum,
      required: field.required === true,
      nullable: field.nullable === true,
      editable: !producedByFlow,
      source: producedByFlow
        ? 'flow_output'
        : alreadyResolved
          ? 'input_file_or_config'
          : 'optional_user_decision'
    };
  });
  const dynamicPayloadSections = fields
    .filter((field) =>
      !field.required &&
      !resolvedNames.has(normalizeName(field.name)) &&
      !producedNames.has(normalizeName(field.name)) &&
      ['object', 'array'].includes(field.type) &&
      !String(field.path || '').includes('.') &&
      !String(field.path || '').includes('[]')
    )
    .map((field) => ({
      api: field.step,
      path: field.path,
      name: field.name,
      type: field.type,
      format: field.format,
      minLength: field.minLength,
      maxLength: field.maxLength,
      minimum: field.minimum,
      maximum: field.maximum,
      enum: field.enum,
      mode: 'manual',
      source: 'user_defined',
      reason: 'optional_array_or_object_not_resolvable_from_openapi'
    }));
  const dynamicNames = new Set(dynamicPayloadSections.map((field) => normalizeName(field.name)));
  const dynamicPaths = dynamicPayloadSections.map((field) => String(field.path || ''));
  const isDynamicDescendant = (field) => dynamicPaths.some((dynamicPath) =>
    String(field.path || '').startsWith(`${dynamicPath}.`) ||
    String(field.path || '').startsWith(`${dynamicPath}[]`)
  );
  const optionalFields = fields
    .filter((field) =>
      !field.required &&
      !resolvedNames.has(normalizeName(field.name)) &&
      !dynamicNames.has(normalizeName(field.name)) &&
      !isDynamicDescendant(field)
    )
    .map((field) => ({
      step: field.step,
      path: field.path,
      name: field.name,
      type: field.type,
      format: field.format,
      minLength: field.minLength,
      maxLength: field.maxLength,
      minimum: field.minimum,
      maximum: field.maximum,
      enum: field.enum,
      nullable: field.nullable === true
    }));
  const optionalRequestDefaults = Object.fromEntries(
    optionalFields.map((field) => [field.name, null])
  );
  const payloadOverrides = Object.fromEntries(
    dynamicPayloadSections.map((field) => [field.name, null])
  );

  return {
    runId: report.runId,
    flow: plan.flow,
    mode: plan.mode,
    generatedAt: report.finishedAt,
    target: plan.filters?.target || null,
    usage: {
      dryRun: `npm.cmd --prefix Tools/e2e-agent run flow:dry${plan.filters?.target ? ` -- --target ${plan.filters.target}` : ''}`,
      realRun: `npm.cmd --prefix Tools/e2e-agent run flow:auto${plan.filters?.target ? ` -- --target ${plan.filters.target}` : ''} --input-file <this-file> --allow-mutations`
    },
    requestDefaults,
    requiredFields,
    optionalRequestDefaults,
    optionalFields,
    payloadOverrides,
    dynamicPayloadSections,
    allFields,
    missingInputs: report.missingInputs || [],
    plannedSteps: (plan.steps || []).map((step) => ({
      name: step.name,
      method: step.method,
      path: step.path,
      mutating: step.mutating === true,
      destructive: step.destructive === true
    })),
    notes: [
      'Complete optionalRequestDefaults only for optional business fields that must be included in this test.',
      'Complete payloadOverrides for optional dynamic object/array sections that must be included in this test.',
      'You may edit requestDefaults for required fields whose source is input_file_or_config.',
      'Required fields whose source is flow_output are produced by a previous API call and override manual values.',
      'Null optional values are ignored when --input-file is used.',
      'Do not store passwords, JWTs, cookies or connection strings in this file.'
    ]
  };
}

module.exports = {
  applyCsvToInputTemplate,
  applyExcelToInputTemplate,
  buildFlowInputCsv,
  buildFlowInputExcel,
  buildFlowInputTemplate,
  mergeInputDefaults,
  parseExcelObjects,
  parseCsvObjects
};
