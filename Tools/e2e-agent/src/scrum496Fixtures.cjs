// SCRUM-496: deriva autenticación, clonación solo de estructura y limpieza del fixture SCRUM-499.
// Conserva su fuente histórica; agrega direcciones/catálogos propios y no copia filas de negocio.
'use strict';
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const { configString, readBatch } = require('../run-scrum485-real.cjs');
const { executeSql } = require('./workflowLiveFixtures');
const root = path.resolve(__dirname, '../../..');
const directory = path.join(root, '.tmp/scrum496-live');
const manifestPath = path.join(directory, 'environment-private.json');
const identifier = value => {
  if (!/^[\p{L}_][\p{L}\p{N}_]{0,63}$/u.test(value)) throw new Error('SCRUM496_IDENTIFIER_INVALID');
  return '`' + value + '`';
};
const literal = value => value === null ? 'NULL' : value === '' ? "''" : typeof value === 'number' ? String(value)
  : 'CONVERT(0x' + Buffer.from(String(value), 'utf8').toString('hex') + ' USING utf8)';
function save(value) {
  fs.mkdirSync(directory, { recursive: true });
  fs.writeFileSync(manifestPath, JSON.stringify(value, null, 2), { mode: 0o600 });
}
function sourceConnections() {
  const result = {};
  for (const name of ['appsettings.json', 'appsettings.Development.json']) {
    const text = fs.readFileSync(path.resolve(root, '../DocuArchi.Api', name), 'utf8');
    for (const role of ['DA', 'WF']) result[role] = configString(text, 'MySqlConnection_' + role) || result[role];
  }
  if (!result.DA || !result.WF) throw new Error('SCRUM496_SOURCE_CONNECTION_REQUIRED');
  for (const connection of Object.values(result)) if (!/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connection)) throw new Error('SCRUM496_LOCAL_SERVER_REQUIRED');
  return result;
}
function replaceDatabase(connection, database) {
  if (!/(?:^|;)\s*(?:database|initial catalog)\s*=/i.test(connection)) throw new Error('SCRUM496_DATABASE_REQUIRED');
  return connection.replace(/((?:^|;)\s*(?:database|initial catalog)\s*=)[^;]*/i, (_, prefix) => prefix + database);
}
function assertOwned(environment) {
  if (!/^[0-9a-f]{12}$/.test(environment.id)) throw new Error('SCRUM496_MANIFEST_INVALID');
  for (const role of ['DA', 'WF']) {
    if (environment.schemas[role] !== 'scrum496_' + role.toLowerCase() + '_' + environment.id)
      throw new Error('SCRUM496_DATABASE_NOT_OWNED');
    const configured = environment.connections[role].match(/(?:^|;)\s*(?:database|initial catalog)\s*=([^;]+)/i)?.[1];
    if (configured !== environment.schemas[role]) throw new Error('SCRUM496_CONNECTION_NOT_ISOLATED');
  }
}
function encryptSyntheticPassword(password) {
  // Produce únicamente credenciales sintéticas en el formato vigente; el login real las valida.
  const source = fs.readFileSync(path.resolve(root, '../MiApp.Services/Service/Crypto/CryptoHelper.cs'), 'utf8');
  const compatibilityKey = source.match(/OLD_PASSWORD\s*=\s*"([^"\r\n]+)"/)?.[1];
  const iterations = Number(source.match(/PBKDF2_ITER\s*=\s*(\d+)/)?.[1]);
  if (!compatibilityKey || iterations !== 600000) throw new Error('SCRUM496_CRYPTO_FORMAT_REVIEW_REQUIRED');
  const salt = crypto.randomBytes(16), iv = crypto.randomBytes(16);
  const key = crypto.pbkdf2Sync(compatibilityKey, salt, iterations, 32, 'sha256');
  const cipher = crypto.createCipheriv('aes-256-cbc', key, iv);
  return Buffer.concat([salt, iv, cipher.update(password, 'utf8'), cipher.final()]).toString('base64');
}
function insertSql(columns, table, overrides) {
  const values = new Map(Object.entries(overrides).map(([key, value]) => [key.toLowerCase(), value]));
  const fields = [], expressions = [];
  for (const column of columns.filter(row => row.TABLE_NAME.toLowerCase() === table.toLowerCase())) {
    const key = column.COLUMN_NAME.toLowerCase();
    if (/generated/i.test(column.EXTRA || '')) continue;
    let value;
    if (values.has(key)) value = values.get(key);
    else if (/auto_increment/i.test(column.EXTRA || '') || column.COLUMN_DEFAULT !== null || column.IS_NULLABLE === 'YES') continue;
    else if (/^(?:tinyint|smallint|mediumint|int|bigint|decimal|float|double|bit)/i.test(column.COLUMN_TYPE)) value = 0;
    else if (/^(?:date|timestamp)/i.test(column.COLUMN_TYPE)) value = '2026-11-10 00:00:00';
    else if (/^time\b/i.test(column.COLUMN_TYPE)) value = '00:00:00';
    else if (/^enum\(/i.test(column.COLUMN_TYPE)) value = column.COLUMN_TYPE.match(/^enum\('([^']*)'/i)?.[1] || '';
    else value = '';
    fields.push(identifier(column.COLUMN_NAME)); expressions.push(literal(value));
  }
  if (!fields.length) throw new Error('SCRUM496_SEED_COLUMNS_REQUIRED');
  return 'INSERT INTO ' + identifier(table) + '(' + fields.join(',') + ') VALUES(' + expressions.join(',') + ')'
    + ' ON DUPLICATE KEY UPDATE ' + fields[0] + '=VALUES(' + fields[0] + ')';
}
function ensureCreationInputs(environment) {
  assertOwned(environment);
  const [columns]=readBatch(environment.connections.DA,["SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='destinatario_externo' ORDER BY ORDINAL_POSITION"]);
  executeSql(environment.connections.DA,insertSql(columns,'destinatario_externo',{id_Dest_Ext:9001,Nombre_Dest:'Peticionario sintetico SCRUM496',Estado_Usuario:1}));
  executeSql(environment.connections.WF,"UPDATE rutas_workflow SET Fecha_Creacion='2026-11-10 00:00:00' WHERE id_Ruta=9001;UPDATE grupos_workflow SET Fecha_Creacion='2026-11-10 00:00:00' WHERE Id_Grupo IN (9001,9002);UPDATE usuario_workflow SET Fecha_Creacion='2026-11-10 00:00:00' WHERE idU_suario IN (11001,11002,11003,11004,11005)");
}
function prepareEnvironment({ fromCreation = true } = {}) {
  process.env.SCRUM307_MYSQL_DATA_DLL ||= path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  const sources = sourceConnections();
  let environment;
  if (fs.existsSync(manifestPath)) { environment = JSON.parse(fs.readFileSync(manifestPath, 'utf8')); assertOwned(environment); }
  else {
    const id = crypto.randomBytes(6).toString('hex');
    environment = { id, mode: fromCreation ? 'real_creation' : 'bridge', state: 'creating', schemas: {}, connections: {}, actors: {}, jwtKey: crypto.randomBytes(48).toString('base64url') };
    for (const role of ['DA', 'WF']) {
      environment.schemas[role] = 'scrum496_' + role.toLowerCase() + '_' + id;
      environment.connections[role] = replaceDatabase(sources[role], environment.schemas[role]);
    }
    for (const [index, name] of ['A', 'B', 'C', 'SIN_PERMISO', 'OTRA_EMPRESA'].entries()) {
      const password = crypto.randomBytes(24).toString('base64url');
      environment.actors[name] = { id: 10001 + index, workflowId: 11001 + index, login: 'scrum496_' + name.toLowerCase(), password,
        cipher: encryptSyntheticPassword(password), companyId: name === 'OTRA_EMPRESA' ? 9002 : 9001, areaId: name === 'A' ? 9001 : 9002 };
    }
    save(environment);
  }
  assertOwned(environment);
  if ((environment.mode || 'bridge') !== (fromCreation ? 'real_creation' : 'bridge')) throw new Error('SCRUM496_FIXTURE_MODE_MISMATCH');
  if (environment.state === 'seeded') {if(fromCreation)ensureCreationInputs(environment);return environment;}
  const metadata = {};
  const requiredDA = ['gestor_modulos','empresa_gestion_documental','remit_dest_interno','remit_dest_interno_perfil_produccion',
    'usuario_radicador','perfilar_usuario_radicador','usuarios_da','areas_dep_radicacion','sedes_empresa',
    'ra_respuesta_radicado','ra_rad_estados_modulo_radicacion','system_plantilla_radicado','tipo_doc_entrante','ra_tipo_respuesta',
    'ra_cd_solicitudes_aprobacion','ra_ra_registro_down_formato','ra_editor_documents','ra_editor_document_context',
    'ra_editor_context_definitions','ra_ra_realcion_firmas_autorizadas','adm_usuario_perfil','adm_perfil','adm_perfil_permiso','adm_permiso',
    'log_usuario_gestion','log_usuario_radicado','log_usuario','logdocuarchi',
    'areas_depart_radicacion','detalle_plantilla_radicado','ra_rad_config_plantilla_radicacion',
    'system_plantilla_consecutivo_radicado','ra_registro_general_radicacion','ra_entr_relacion_radicados',
    'ra_log_respuesta_radicado','ra_registro_pqr','destinatario_externo',
    'ra_relacion_ruta_plantilla','ra_campos_relacionados_ruta_plantilla',
    'ra_script_actividades','relacion_script_plantilla','campos_plantilla_validacion','plantilla_validacion',
    'rea_001_feriados','ra_rad_tipo_radicacion','ra_valores_campos_seleccion_plantilla_radicado'];
  for (const role of ['DA','WF']) {
    const [schemaRows, tableRows, columns] = readBatch(sources[role], ['SELECT DATABASE() AS SchemaName',
      "SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE'",
      'SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() ORDER BY TABLE_NAME,ORDINAL_POSITION']);
    const available = tableRows.map(row => row.TABLE_NAME);
    metadata[role] = { source: schemaRows[0].SchemaName, columns, available };
    const selected = role === 'DA' ? available.filter(table => requiredDA.includes(table.toLowerCase())) : available;
    if (!environment.createdSchemas?.includes(role)) {
      executeSql(sources[role], 'CREATE DATABASE ' + identifier(environment.schemas[role]) + ' CHARACTER SET utf8 COLLATE utf8_bin');
      environment.createdSchemas ||= []; environment.createdSchemas.push(role); save(environment);
    }
    const ddl = selected.map(table => 'CREATE TABLE IF NOT EXISTS ' + identifier(environment.schemas[role]) + '.' + identifier(table)
      + ' LIKE ' + identifier(metadata[role].source) + '.' + identifier(table));
    executeSql(sources[role], ddl.join(';'));
  }
  const sourceTemplate = metadata.DA.available.find(table => table.toLowerCase() === 'rad_gestion');
  const sourceOperational = metadata.WF.available.find(table => table.toLowerCase() === 'dat_adic_tarcontabilidadccv');
  if (!sourceTemplate || !sourceOperational) throw new Error('SCRUM496_SCHEMA_TEMPLATE_REQUIRED');
  for (const [role, target, source] of [['DA','scrum496_tramite',sourceTemplate],['DA','scrum496_saliente',sourceTemplate],['DA','scrum496_historica',sourceTemplate],['WF','dat_adic_tarscrum496',sourceOperational]]) {
    executeSql(environment.connections[role], 'CREATE TABLE IF NOT EXISTS ' + identifier(target) + ' LIKE '
      + identifier(metadata[role].source) + '.' + identifier(source));
    metadata[role].columns.push(...metadata[role].columns.filter(row=>row.TABLE_NAME===source).map(row=>({...row,TABLE_NAME:target})));
  }
  environment.state = 'schema_ready'; save(environment);
  // Los fixtures deben satisfacer el gate transaccional real; convertir solo tablas propias.
  for (const role of ['DA','WF']) {
    const [engines] = readBatch(environment.connections[role], ['SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE()']);
    const conversion = engines.filter(row => String(row.ENGINE).toLowerCase() !== 'innodb')
      .map(row => 'ALTER TABLE ' + identifier(row.TABLE_NAME) + ' ENGINE=InnoDB');
    if (conversion.length) executeSql(environment.connections[role], conversion.join(';'));
  }
  const da = [], wf = [];
  const add = (role, table, row) => (role === 'DA' ? da : wf).push(insertSql(metadata[role].columns,table,row));
  for (const company of [9001,9002]) add('DA','empresa_gestion_documental',{ID_EMPRESA:company,RAZON_SOCIAL_EMPRESA:'SCRUM496 empresa sintetica',ESTADO_EMPRESA:1});
  for (const area of [9001,9002]) add('DA','areas_dep_radicacion',{id_Areas_Dep:area,Area_Radicado:'SCRUM496 area '+area,Estado_Area:1});
  for (const area of [9001,9002]) add('DA','areas_depart_radicacion',{Codigo_Area:area,Nombre_Area:'SCRUM496 area '+area});
  add('DA','sedes_empresa',{ID_SEDES_EMPRESA:9001,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9001,NOMBRE_SEDE:'SCRUM496 sede sintetica',ESTADO_SEDE:1});
  for (const company of [9001,9002]) {
    add('DA','gestor_modulos',{ID_MODULO:company===9001?9001:9003,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:company,NOMBRE_MODULO:'SCRUM496 Gestion',TIPO_MODULO:'GESTOR DOCUMENTAL',ESTADO_MODULO:1,defaultDbAlias:'DA',RequiereSegundoFactor:0});
  }
  add('DA','gestor_modulos',{ID_MODULO:9002,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9001,NOMBRE_MODULO:'SCRUM496 Workflow',TIPO_MODULO:'WORKFLOW DOCUMENTAL',ESTADO_MODULO:1,defaultDbAlias:'WF',WF_DEFAULT_GESTOR:9001});
  add('DA','gestor_modulos',{ID_MODULO:9004,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9002,NOMBRE_MODULO:'SCRUM496 Workflow externo',TIPO_MODULO:'WORKFLOW DOCUMENTAL',ESTADO_MODULO:1,defaultDbAlias:'WF',WF_DEFAULT_GESTOR:9003});
  for (const [name, actor] of Object.entries(environment.actors)) {
    add('DA','remit_dest_interno',{id_Remit_Dest_Int:actor.id,Areas_Dep_Radicacion_id_Areas_Dep:actor.areaId,Nombre_Remitente:'Sintetico '+name,Cargo_Remite:'Gestor sintetico',Login_Usuario:actor.login,PASW_ENCRIPT:actor.cipher,Estado_Usuario:1,
      Empresa_Gestion_Documental_id_empresa:actor.companyId,Relacion_Workflow:actor.workflowId,RELACION_DA:actor.id,RELACION_ID_USUARIO_RADICACION:actor.id,estado_usuario_para_gestion_respuesta:1,fecha_limite_acceso:'2099-01-01 00:00:00'});
    add('DA','remit_dest_interno_perfil_produccion',{remit_dest_interno_idremit_dest_interno:actor.id});
    add('DA','usuario_radicador',{id_usuario:actor.id,login_Usuario:actor.login,Nombre_Usuario:'Sintetico '+name,Empresa_Gestion_Documental_id_empresa:actor.companyId,Relacion_Gestion:actor.id,SEDES_EMPRESA_ID_SEDES_EMPRESA:9001});
    add('DA','perfilar_usuario_radicador',{Usuario_Radicador_id_usuario:actor.id,Permiso_Gestion_Respuesta:name==='SIN_PERMISO'?0:1,Permiso_Radicado:1,Permiso_Gestion_Correspondencia:1});
    add('DA','usuarios_da',{Clave_Usuario:actor.id,idusuario:actor.login,nombre:'Sintetico '+name,Relacion_Gestion:actor.id,EstadoUsuario:1,Estado_Usuario:1});
    add('WF','usuario_workflow',{idU_suario:actor.workflowId,Grupos_Workflow_Rutas_Workflow_id_Ruta:9001,Grupos_Workflow_Id_Grupo:name==='A'?9001:9002,login_Usuario:actor.login,Nombre_Usuario:'Sintetico '+name,Relacion_Gestion:actor.id,ESTADO_USUARIO:1,Fecha_Creacion:'2026-11-10 00:00:00'});
    add('WF','permisos_usuario_workflow',{Usuario_Workflow_idU_suario:actor.workflowId,Seleccion_Manual:1,RESPUESTA_TRAMITE:1});
    add('WF','wf_perfil_diagramador',{usuario_workflow_idu_suario:actor.workflowId});
  }
  add('WF','rutas_workflow',{id_Ruta:9001,Nombre_Ruta:'SCRUM496',Descripcion_Ruta:'Fixture sintetico',Estado_Ruta:1,Fecha_Creacion:'2026-11-10 00:00:00'});
  for (const activity of [9001,9002]) {
    add('WF','listado_actividades_workflow',{Id_Actividad:activity,Rutas_Workflow_id_Ruta:9001,Nombre_Actividad:'SCRUM496 actividad '+activity,actividad_final:0,estado_envio_correo:0});
    add('WF','grupos_workflow',{Id_Grupo:activity,Rutas_Workflow_id_Ruta:9001,Nombre_Grupo:'SCRUM496 grupo '+activity,Estado_Grupo:1,id_Actividad:activity,Fecha_Creacion:'2026-11-10 00:00:00'});
  }
  add('WF','configuracion_listado_ruta',{Id_Configuracion:9001,Rutas_Workflow_id_Ruta:9001,id_Campo:1,Nombre_Campo:'RADICADO',campo_radicado:1,Tipo_Campo:'VARCHAR'});
  add('DA','system_plantilla_radicado',{id_Plantilla:9001,Nombre_Plantilla_Radicado:'scrum496_tramite',Tipo_Plantilla:'RADICACION ENTRANTE',Estado_Plantilla:1,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9001,util_default_radicado:1,Consecutivo_Rad:0,Consecutivo_CodBarra:0});
  add('DA','tipo_doc_entrante',{id_Tipo_Doc_Entrante:9001,Descripcion_Doc:'SCRUM496 tramite',system_plantilla_radicado_id_plantilla:9001,id_ruta:9001,requiere_respuesta:1,util_tipo_modulo_envio:2,estado_tipo_documento:1,tipo_tramite:1,flow_tipo:0,codigo_gabinete_workflow:9001,nombre_gabinete_workflow:'SCRUM496',numero_dias_vence:10,resp_correo_fisico_electronico:0,util_firma_digital_protocolo_respuesta:0,util_envio_correo_certificado:0});
  add('DA','system_plantilla_radicado',{id_Plantilla:9999,Nombre_Plantilla_Radicado:'scrum496_saliente',Tipo_Plantilla:'RADICACION SALIENTE',Estado_Plantilla:1,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9001,util_default_radicado:1});
  add('DA','system_plantilla_radicado',{id_Plantilla:8999,Nombre_Plantilla_Radicado:'scrum496_historica',Tipo_Plantilla:'RADICACION ENTRANTE',Estado_Plantilla:0,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9001,util_default_radicado:1});
  add('DA','tipo_doc_entrante',{id_Tipo_Doc_Entrante:9999,Descripcion_Doc:'SCRUM496 tramite saliente',system_plantilla_radicado_id_plantilla:9999,estado_tipo_documento:1,numero_dias_vence:3,tipo_tramite:1,util_tipo_modulo_envio:3});
  add('DA','rea_001_feriados',{FECHA_FERIADO:'2026-11-02',ESTADO_DIA:1});
  add('DA','ra_rad_tipo_radicacion',{IdTipoRadicado:1,TipoRadicado:'EXTERNA'});
  add('DA','detalle_plantilla_radicado',{id_detalle_plantilla_radicado:9001,System_Plantilla_Radicado_id_Plantilla:9001,Campo_Plantilla:'ASUNTO',Tipo_Campo:'VARCHAR',Comportamiento_Campo:'DIGITACION',Alias_Campo:'SCRUM496 ENTRANTE',Estado_Campo:1,Descripcion_Campo:'SCRUM496 campo entrante',Campo_Obligatorio:0,Campo_rad_interno:1,Campo_rad_externo:1,Campo_rad_simple:1,tam_campo:240,TagSesion:'CESPECIAL'});
  add('DA','detalle_plantilla_radicado',{id_detalle_plantilla_radicado:9999,System_Plantilla_Radicado_id_Plantilla:9999,Campo_Plantilla:'ASUNTO',Tipo_Campo:'VARCHAR',Comportamiento_Campo:'DIGITACION',Alias_Campo:'SCRUM496 SALIENTE',Estado_Campo:1,Descripcion_Campo:'SCRUM496 campo saliente',Campo_Obligatorio:0,Campo_rad_interno:1,Campo_rad_externo:1,Campo_rad_simple:1,tam_campo:240,TagSesion:'CESPECIAL'});
  add('DA','scrum496_tramite',{id_Radicado:30001,Consecutivo_Rad:'SCRUM496-ENTRANTE-HISTORICO',ASUNTO:'SCRUM496 token entrante',Usuario_Radicador_id_usuario:environment.actors.A.id,tipo_doc_entrante_id_tipo_doc_entrante:9001});
  add('DA','scrum496_saliente',{id_Radicado:30002,Consecutivo_Rad:'SCRUM496-SALIENTE-EXCLUSIVO',ASUNTO:'SCRUM496 token saliente',Usuario_Radicador_id_usuario:environment.actors.A.id,tipo_doc_entrante_id_tipo_doc_entrante:9999});
  if (fromCreation) {
    add('DA','system_plantilla_consecutivo_radicado',{Consecutivo_Rad:0,Consecutivo_CodBarra:0});
    add('DA','ra_rad_config_plantilla_radicacion',{id_rad_config_plantilla_radicacion:9001,system_plantilla_radicado_id_Plantilla:9001,Tipo_radicacion_plantilla:1,Descripcion_tipo_radicacion:'NUEVO',util_notificacion_remitente:0,util_notificacion_destinatario:0,util_valida_restriccion_radicacion:0});
    add('DA','ra_relacion_ruta_plantilla',{ID_RELACION_RUTA_PLANTILLA:9001,system_plantilla_radicado_id_Plantilla:9001,ID_RUTA:9001});
    // Satisfacer el contrato físico clonado mediante relaciones reales, sin relajar columnas obligatorias.
    const relaciones = [
      ['Consecutivo_Rad','RADICADO','VARCHAR',40],
      ['Fecha_Radicado','FECHARADICADO','DATETIME',0],
      ['Remitente_Cor','BENEFICIARIO','VARCHAR',60],
      ['FECHALIMITERESPUESTA','FECHAVENCIMIENTO','DATE',0],
      ['Descripcion_Documento','TRAMITE','VARCHAR',120]
    ];
    for (const [index,[campoPlantilla,campoRuta,tipo,dimension]] of relaciones.entries())
      add('DA','ra_campos_relacionados_ruta_plantilla',{ID_CAMPOS_RELACIONADOS_RUTA_PLANTILLA:9001+index,RA_RELACION_RUTA_PLANTILLA_ID_RELACION_RUTA_PLANTILLA:9001,NOMBRE_CAMPO_PLANTILLA:campoPlantilla,TIPO_CAMPO_PLANTILLA:tipo,DIMENSION_CAMPO_PLANTILLA:dimension,NOMBRE_CAMPO_RUTA:campoRuta,TIPO_CAMPO_RUTA:tipo,DIMENSION_CAMPO_RUTA:dimension});
  }
  add('DA','ra_tipo_respuesta',{id_tipo_respuesta:9001,descripcion:'SCRUM496 respuesta',estado:1});
  for (const index of (fromCreation ? [2] : [1,2])) {
    const id=20000+index, radicado='999499000000'+index, owner=index===1?environment.actors.A:environment.actors.B;
    add('DA','scrum496_tramite',{id_Radicado:id,Consecutivo_Rad:radicado,tipo_doc_entrante_id_tipo_doc_entrante:9001,Destinatario_Externo_id_Dest_Ext:environment.actors.B.id});
    add('DA','ra_rad_estados_modulo_radicacion',{id_estado_radicado:id,system_plantilla_radicado_id_Plantilla:9001,id_radicado:id,consecutivo_radicado:radicado,estado:0,id_usuario_radicado:owner.id,id_tarea_workflow:id,tipo_doc_entrante_id_Tipo_Doc_Entrante:9001});
    add('DA','ra_respuesta_radicado',{ID_RESPUESTA_RADICADO:id,ID_REMIT_DEST_INT:environment.actors.B.id,ID_AREA:environment.actors.B.areaId,system_plantilla_radicado_id_plantilla:9001,RADICADO:radicado,ID_RUTA_WF:9001,ID_TAREA_WF:id,id_usuario_gestion_propietario:owner.id,FECHA_VENCE:'2099-01-01 00:00:00',ESTADO_RESPUESTA:0,ID_TIPO_DOC_RESPUESTA:0,codigo_dest_externo:0});
    add('WF','inicio_tareas_workflow',{id_Tarea:id,Rutas_Workflow_id_Ruta:9001});
    add('WF','estados_tarea_workflow',{id_Estado:id,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta:9001,Inicio_Tareas_Workflow_id_Tarea:id,Id_Actividad:index===1?9001:9002,Id_Usuario:owner.workflowId,Fecha_Inicio:'2026-11-10 00:00:00',Fecha_Fin:null,Fecha_Seleccion:'2026-11-10 00:00:00',Estado_Tarea:0,ESTADO_ACTIVIDA_MODULO_RAD:0});
    add('WF','dat_adic_tarscrum496',{INICIO_TAREAS_WORKFLOW_ID_TAREA:id,RADICADO:radicado,estado_modulo_radicado:1});
  }
  if (environment.state !== 'seeded') {
    executeSql(environment.connections.DA,'START TRANSACTION;'+da.join(';')+';COMMIT');
    executeSql(environment.connections.WF,'START TRANSACTION;'+wf.join(';')+';COMMIT');
  }
  environment.state='seeded'; environment.createdAtUtc=new Date().toISOString(); save(environment);
  if(fromCreation)ensureCreationInputs(environment);
  return environment;
}
function cleanupEnvironment(environment) {
  assertOwned(environment);
  const receipt = { executedAtUtc: new Date().toISOString(), status: 'pending', fixtureRun: environment.id, schemas: [] };
  const targets=[];
  if(environment.comparison){
    const profile=environment.comparison;
    if(!/^[0-9a-f]{12}$/.test(profile.id)||profile.sourceFixtureRun!==environment.id)throw Error('SCRUM496_COMPARE_CLEANUP_OWNERSHIP_REQUIRED');
    for(const version of ['before','after'])for(const role of ['WF','DA']){
      const context=profile.contexts[version],schema=context.schemas[role];
      if(schema!=='scrum496_'+version+'_'+role.toLowerCase()+'_'+profile.id)throw Error('SCRUM496_COMPARE_SCHEMA_NOT_OWNED');
      targets.push({role:version+'_'+role,schema,connection:context.connections[role]});
    }
  }
  if(environment.isolation){
    if(environment.isolation.schema!=='scrum496_ctx_'+environment.id)throw Error('SCRUM496_CONTEXT_NOT_OWNED');
    targets.push({role:'CTX',schema:environment.isolation.schema,connection:environment.isolation.connection});
  }
  for (const role of ['WF','DA']) targets.push({role,schema:environment.schemas[role],connection:environment.connections[role]});
  // Valida todos los destinos antes de la primera eliminación y usa conexión al catálogo.
  for(const target of targets){
    const configured=target.connection.match(/(?:^|;)\s*(?:database|initial catalog)\s*=([^;]+)/i)?.[1];
    if(configured!==target.schema||!/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(target.connection))throw Error('SCRUM496_CLEANUP_CONNECTION_NOT_OWNED');
  }
  for (const {role,schema,connection} of targets) {
    const serverConnection = replaceDatabase(connection, 'information_schema');
    executeSql(serverConnection, 'DROP DATABASE IF EXISTS ' + identifier(schema));
    const [rows] = readBatch(serverConnection, ['SELECT SCHEMA_NAME FROM information_schema.SCHEMATA WHERE SCHEMA_NAME=' + literal(schema)]);
    if (rows.length) throw new Error('SCRUM496_CLEANUP_NOT_CONFIRMED');
    receipt.schemas.push({ role, schema, absentAfter: true });
  }
  environment.state='cleaned'; save(environment);
  const history=path.join(directory,'history'); fs.mkdirSync(history,{recursive:true});
  fs.renameSync(manifestPath,path.join(history,'environment-private-'+environment.id+'.json'));
  receipt.status='passed'; return receipt;
}
module.exports={root,directory,manifestPath,prepareEnvironment,cleanupEnvironment,assertOwned,identifier,literal,readBatch,executeSql,insertSql};
