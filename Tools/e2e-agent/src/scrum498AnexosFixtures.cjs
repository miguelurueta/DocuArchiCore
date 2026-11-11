'use strict';
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const {configString,readBatch}=require('../run-scrum485-real.cjs');
const {executeSql}=require('./workflowLiveFixtures');
const root=path.resolve(__dirname,'../../..'),directory=path.join(root,'.tmp/scrum498-live');
const manifestPath=path.join(directory,'environment-private.json');
const identifier=value=>{if(!/^[\p{L}_][\p{L}\p{N}_]{0,63}$/u.test(value))throw Error('SCRUM498_IDENTIFIER_INVALID');return '`'+value+'`';};
const literal=value=>value==null?'NULL':value===''?"''":typeof value==='number'?String(value):'CONVERT(0x'+Buffer.from(String(value),'utf8').toString('hex')+' USING utf8)';
const save=e=>{fs.mkdirSync(directory,{recursive:true});fs.writeFileSync(manifestPath,JSON.stringify(e,null,2),{mode:0o600});};
const replaceDatabase=(connection,database)=>{if(!/(?:^|;)\s*database\s*=/i.test(connection))throw Error('SCRUM498_DATABASE_REQUIRED');return connection.replace(/((?:^|;)\s*database\s*=)[^;]*/i,(_,prefix)=>prefix+database);};
function assertOwned(e){
  if(!/^[0-9a-f]{12}$/.test(e.id))throw Error('SCRUM498_MANIFEST_INVALID');
  for(const role of ['DA','WF'])if(e.schemas[role]!=='scrum498_'+role.toLowerCase()+'_'+e.id||!e.connections[role].includes('='+e.schemas[role]))throw Error('SCRUM498_NOT_ISOLATED');
  if(e.cabinet!=='S498'+e.id.slice(0,6))throw Error('SCRUM498_CABINET_INVALID');
  if(path.resolve(e.files)!==path.resolve(directory,'files-'+e.id))throw Error('SCRUM498_PATH_NOT_OWNED');
}
function insert(columns,table,values){
  const map=new Map(Object.entries(values).map(([k,v])=>[k.toLowerCase(),v]));const fields=[],expressions=[];
  for(const c of columns.filter(c=>c.TABLE_NAME.toLowerCase()===table.toLowerCase())){
    const key=c.COLUMN_NAME.toLowerCase();if(/generated/i.test(c.EXTRA||''))continue;
    let value;if(map.has(key))value=map.get(key);
    else if(/auto_increment/i.test(c.EXTRA||'')||c.COLUMN_DEFAULT!==null||c.IS_NULLABLE==='YES')continue;
    else if(/^(tinyint|smallint|mediumint|int|bigint|decimal|float|double|bit)/i.test(c.COLUMN_TYPE))value=0;
    else if(/^(date|timestamp)/i.test(c.COLUMN_TYPE))value='2026-11-10 00:00:00';else value='';
    fields.push(identifier(c.COLUMN_NAME));expressions.push(literal(value));
  }
  if(!fields.length)throw Error('SCRUM498_TABLE_MISSING');
  return 'INSERT INTO '+identifier(table)+'('+fields.join(',')+') VALUES('+expressions.join(',')+')';
}
function encrypt(password){
  const source=fs.readFileSync(path.resolve(root,'../MiApp.Services/Service/Crypto/CryptoHelper.cs'),'utf8');
  const secret=source.match(/OLD_PASSWORD\s*=\s*"([^"\r\n]+)"/)?.[1];
  if(!secret||!source.includes('600000'))throw Error('SCRUM498_CRYPTO_REVIEW_REQUIRED');
  const salt=crypto.randomBytes(16),iv=crypto.randomBytes(16),key=crypto.pbkdf2Sync(secret,salt,600000,32,'sha256');
  const cipher=crypto.createCipheriv('aes-256-cbc',key,iv);
  return Buffer.concat([salt,iv,cipher.update(password,'utf8'),cipher.final()]).toString('base64');
}
function prepareEnvironment(){
  process.env.SCRUM307_MYSQL_DATA_DLL||=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  if(fs.existsSync(manifestPath)){const e=JSON.parse(fs.readFileSync(manifestPath,'utf8'));assertOwned(e);if(e.state!=='seeded')throw Error('SCRUM498_RECONCILE_REQUIRED');return e;}
  const sources={};for(const name of ['appsettings.json','appsettings.Development.json']){const text=fs.readFileSync(path.resolve(root,'../DocuArchi.Api',name),'utf8');for(const role of ['DA','WF'])sources[role]=configString(text,'MySqlConnection_'+role)||sources[role];}
  if(!sources.DA||!sources.WF)throw Error('SCRUM498_SOURCE_REQUIRED');
  const id=crypto.randomBytes(6).toString('hex'),password=crypto.randomBytes(24).toString('base64url');
  const e={id,state:'creating',schemas:{},connections:{},createdSchemas:[],cabinet:'S498'+id.slice(0,6),files:path.join(directory,'files-'+id),jwtKey:crypto.randomBytes(48).toString('base64url'),actor:{id:10001,workflowId:11001,companyId:9001,login:'scrum498_synthetic',password}};
  for(const role of ['DA','WF']){e.schemas[role]='scrum498_'+role.toLowerCase()+'_'+id;e.connections[role]=replaceDatabase(sources[role],e.schemas[role]);}
  assertOwned(e);save(e);const metadata={};
  for(const role of ['DA','WF']){
    const [schema,tables,columns]=readBatch(sources[role],['SELECT DATABASE() AS Name',"SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE'",'SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() ORDER BY TABLE_NAME,ORDINAL_POSITION']);
    metadata[role]=columns;
    // Copiar exclusivamente estructura. No se copian filas ni documentos de negocio.
    executeSql(sources[role],'CREATE DATABASE '+identifier(e.schemas[role])+' CHARACTER SET utf8 COLLATE utf8_bin');
    e.createdSchemas.push(role);save(e);
    const requiredDA=new Set(['empresa_gestion_documental','gestor_modulos','areas_dep_radicacion','areas_depart_radicacion','sedes_empresa','remit_dest_interno','remit_dest_interno_perfil_produccion','usuario_radicador','perfilar_usuario_radicador','usuarios_da','adm_usuario_perfil','adm_perfil','adm_perfil_permiso','adm_permiso','log_usuario_gestion','log_usuario_radicado','log_usuario','logdocuarchi','system1','system1rut','disco_detalle','detalle_gabienete','registro_producion_documental','ra_anexos_respuesta','ra_respuesta_radicado','da_extension','ra_tipo_documento','correspo','ra_cert_indice_expediente','ra_log_sotorage_compensacion','ra_tipo_unidad_documental','area_departamento','ra_serie','ra_sub_serie']);
    const selected=role==='DA'?tables.filter(t=>requiredDA.has(t.TABLE_NAME.toLowerCase())):tables;
    executeSql(e.connections[role],selected.map(t=>'CREATE TABLE '+identifier(t.TABLE_NAME)+' LIKE '+identifier(schema[0].Name)+'.'+identifier(t.TABLE_NAME)).join(';'));
    const [engines]=readBatch(e.connections[role],['SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE()']);
    const alterations=engines.filter(t=>String(t.ENGINE).toLowerCase()!=='innodb').map(t=>'ALTER TABLE '+identifier(t.TABLE_NAME)+' ENGINE=InnoDB');
    if(alterations.length)executeSql(e.connections[role],alterations.join(';'));
    if(role==='DA')executeSql(e.connections.DA,'CREATE TABLE '+identifier(e.cabinet)+' LIKE '+identifier('correspo'));
  }
  // Única diferencia estructural del fixture: la fuente usa aprobación unsigned.
  // El modelo int? y el rechazo negativo se ejercitan con signed solo en la copia propia.
  executeSql(e.connections.DA,'ALTER TABLE ra_respuesta_radicado MODIFY ESTADO_APROBACION INT NULL');
  e.schemaDifferences=[{table:'ra_respuesta_radicado',column:'ESTADO_APROBACION',source:'int unsigned nullable',fixture:'int signed nullable',reason:'Ejercitar el predicado negativo existente con un valor representable por el modelo C#; no modifica el esquema fuente.'}];save(e);
  const da=[],wf=[],add=(role,table,row)=>(role==='DA'?da:wf).push(insert(metadata[role],table,row));
  add('DA','empresa_gestion_documental',{ID_EMPRESA:9001,RAZON_SOCIAL_EMPRESA:'SCRUM498 empresa sintetica',ESTADO_EMPRESA:1});
  add('DA','gestor_modulos',{ID_MODULO:9001,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9001,NOMBRE_MODULO:'SCRUM498 Gestion',TIPO_MODULO:'GESTOR DOCUMENTAL',ESTADO_MODULO:1,defaultDbAlias:'DA',RequiereSegundoFactor:0});
  add('DA','gestor_modulos',{ID_MODULO:9002,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9001,NOMBRE_MODULO:'SCRUM498 Workflow',TIPO_MODULO:'WORKFLOW DOCUMENTAL',ESTADO_MODULO:1,defaultDbAlias:'WF',WF_DEFAULT_GESTOR:9001});
  add('DA','areas_dep_radicacion',{id_Areas_Dep:9001,Area_Radicado:'SCRUM498 area',Estado_Area:1});
  add('DA','sedes_empresa',{ID_SEDES_EMPRESA:9001,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA:9001,NOMBRE_SEDE:'SCRUM498 sede',ESTADO_SEDE:1});
  add('DA','remit_dest_interno',{id_Remit_Dest_Int:e.actor.id,Areas_Dep_Radicacion_id_Areas_Dep:9001,Nombre_Remitente:'SCRUM498 sintetico',Login_Usuario:e.actor.login,PASW_ENCRIPT:encrypt(password),Estado_Usuario:1,Empresa_Gestion_Documental_id_empresa:9001,Relacion_Workflow:e.actor.workflowId,RELACION_DA:e.actor.id,RELACION_ID_USUARIO_RADICACION:e.actor.id,estado_usuario_para_gestion_respuesta:1,fecha_limite_acceso:'2099-01-01 00:00:00'});
  add('DA','remit_dest_interno_perfil_produccion',{remit_dest_interno_idremit_dest_interno:e.actor.id});
  add('DA','usuario_radicador',{id_usuario:e.actor.id,login_Usuario:e.actor.login,Nombre_Usuario:'SCRUM498 sintetico',Empresa_Gestion_Documental_id_empresa:9001,Relacion_Gestion:e.actor.id,SEDES_EMPRESA_ID_SEDES_EMPRESA:9001});
  add('DA','perfilar_usuario_radicador',{Usuario_Radicador_id_usuario:e.actor.id,Permiso_Gestion_Respuesta:1,Permiso_Radicado:1,Permiso_Gestion_Correspondencia:1});
  add('DA','usuarios_da',{Clave_Usuario:e.actor.id,idusuario:e.actor.login,nombre:'SCRUM498 sintetico',Relacion_Gestion:e.actor.id,EstadoUsuario:1,Estado_Usuario:1});
  add('WF','usuario_workflow',{idU_suario:e.actor.workflowId,Grupos_Workflow_Rutas_Workflow_id_Ruta:9001,Grupos_Workflow_Id_Grupo:9001,login_Usuario:e.actor.login,Nombre_Usuario:'SCRUM498 sintetico',Relacion_Gestion:e.actor.id,ESTADO_USUARIO:1,Fecha_Creacion:'2026-11-10 00:00:00'});
  add('WF','permisos_usuario_workflow',{Usuario_Workflow_idU_suario:e.actor.workflowId,Seleccion_Manual:1,RESPUESTA_TRAMITE:1});
  add('WF','wf_perfil_diagramador',{usuario_workflow_idu_suario:e.actor.workflowId});
  add('WF','rutas_workflow',{id_Ruta:9001,Nombre_Ruta:'SCRUM498',Descripcion_Ruta:'Equivalente aislado TUTELAS',Estado_Ruta:1,Fecha_Creacion:'2026-11-10 00:00:00'});
  add('WF','listado_actividades_workflow',{Id_Actividad:9001,Rutas_Workflow_id_Ruta:9001,Nombre_Actividad:'SCRUM498 preparacion',actividad_final:0});
  add('WF','grupos_workflow',{Id_Grupo:9001,Rutas_Workflow_id_Ruta:9001,Nombre_Grupo:'SCRUM498',Estado_Grupo:1,id_Actividad:9001,Fecha_Creacion:'2026-11-10 00:00:00'});
  add('DA','system1',{NOMBRE:e.cabinet,DISCO:1,PROXID:1,TAMDISC:'572523149',NUMCARP:1,NUMPAG_CARP:0,INVENTARIO_DOCUMENTAL:1,APLICA_TRD:0,ASIGNA_UNIDAD:0});
  add('DA','detalle_gabienete',{GABINETE:e.cabinet,IDENTI:1,CAMPO:'ASUNTO',TIPO:'VARCHAR',ESTADO:0,VISIBLE:1,IS_REQUIRED_BACKEND:0});
  add('DA','system1rut',{gabinete:e.cabinet,Est_rut:'1',tipo_rut:1,ruta_gabi:e.files,orden_rut:1});
  // La política legacy considera un contador cero como disco sin sincronizar.
  add('DA','disco_detalle',{GABINETE:e.cabinet,DISCO:1,'TAMAÑO':'572523149',CANTIDAD_CARPETA:1,ULTICARP:1,NUMERO_IMAGENES:1,NUMPAG_CARP:0});
  add('DA','da_extension',{ID:1,ESTENSION:'PDF',ESTADO_NORMAL:-1,ESTADO_ADJUNTO:-2,ESTADO_LINK:-3,TIPO_ARCHIVO:'PDF',PROGRAMA:'PDF'});
  add('DA','ra_tipo_documento',{ID_TIPO_DOCUMENTO:9001,DOCUMENTO:'Fallo sintetico SCRUM498',ESTADO_DOCUMENTO:1});
  for(const [index,state,approval] of [[1,0,null],[2,0,0],[3,1,1],[4,0,-1]])add('DA','ra_respuesta_radicado',{ID_RESPUESTA_RADICADO:20000+index,ID_REMIT_DEST_INT:e.actor.id,id_usuario_gestion_propietario:e.actor.id,ID_AREA:9001,RADICADO:'999498000000'+index,ID_RUTA_WF:9001,ID_TAREA_WF:20000+index,ESTADO_RESPUESTA:state,ESTADO_APROBACION:approval,FECHA_VENCE:'2099-01-01 00:00:00'});
  executeSql(e.connections.DA,'START TRANSACTION;'+da.join(';')+';COMMIT');executeSql(e.connections.WF,'START TRANSACTION;'+wf.join(';')+';COMMIT');
  fs.mkdirSync(e.files,{recursive:true});e.state='seeded';save(e);return e;
}
function cleanupEnvironment(e){
  assertOwned(e);const schemas=[];
  for(const role of ['WF','DA']){executeSql(e.connections[role],'DROP DATABASE '+identifier(e.schemas[role]));const [rows]=readBatch(replaceDatabase(e.connections[role],'information_schema'),['SELECT SCHEMA_NAME FROM information_schema.SCHEMATA WHERE SCHEMA_NAME='+literal(e.schemas[role])]);if(rows.length)throw Error('SCRUM498_CLEANUP_FAILED');schemas.push({role,name:e.schemas[role],absentAfter:true});}
  e.state='cleaned';save(e);fs.renameSync(manifestPath,path.join(directory,'environment-private-'+e.id+'.json'));
  return {status:'passed',schemas};
}
module.exports={root,directory,prepareEnvironment,cleanupEnvironment,assertOwned,readBatch,literal};
