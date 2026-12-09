// QA aislado del SQL documental. No implementa ni prueba endpoints futuros.
import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const folder=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..');
const root=path.resolve(folder,'../../../../..');
const seed=fs.readFileSync(path.join(folder,'Sql/01-bootstrap-permisos-gestion-rbac.sql'),'utf8');
const audit=fs.readFileSync(path.join(folder,'Sql/02-auditoria-permisos-perfil.sql'),'utf8');
const base=fs.readFileSync(path.join(root,'Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql'),'utf8').split('-- Seeds base idempotentes.')[0];
const name='docuarchi-rbac-bootstrap-'+crypto.randomBytes(5).toString('hex');
const evidencePath=path.resolve(process.env.RBAC_SQL_BOOTSTRAP_EVIDENCE_PATH||path.join(folder,'evidencias/sql-docker.json'));
assert.ok(evidencePath.startsWith(root+path.sep),'evidence must remain inside the coordinator');
const cases=[];let created=false;
const hash=text=>crypto.createHash('sha256').update(text).digest('hex');
function docker(args,input,allowError=false){
  const result=spawnSync('docker',args,{input,encoding:'utf8',windowsHide:true,maxBuffer:4*1024*1024});
  if(!allowError && result.status!==0)throw new Error(result.stderr||String(result.error));
  return allowError?result:result.stdout.trim();
}
function sql(text,db='fixture',allowError=false){
  return docker(['exec','-i',name,'mysql','-uroot','--batch','--raw','--skip-column-names',...(db?[db]:[])],text,allowError);
}
function reset(db='fixture',offset=0){
  assert.match(db,/^fixture(?:_b)?$/);
  sql(`DROP DATABASE IF EXISTS ${db}; CREATE DATABASE ${db} CHARACTER SET latin1;`,null);
  sql(`CREATE TABLE remit_dest_interno(id_Remit_Dest_Int INT(10) UNSIGNED NOT NULL PRIMARY KEY,Login_Usuario VARCHAR(80),Estado_Usuario INT) ENGINE=InnoDB;
CREATE TABLE ra_menu_principal(IdMenuPrincipal INT NOT NULL PRIMARY KEY) ENGINE=InnoDB;
${base}
INSERT INTO remit_dest_interno VALUES(${101+offset},'operador.qa',1),(${202+offset},'admin.qa',1);
ALTER TABLE adm_perfil AUTO_INCREMENT=${1+offset}; ALTER TABLE adm_permiso AUTO_INCREMENT=${1+offset};`,db);
}
function configured({db='fixture',operator=101,enable=0,user=null,commit=false}={}){
  let text=seed.replace("SET @rbac_base_esperada := 'REEMPLAZAR_BASE';",`SET @rbac_base_esperada := '${db}';`)
    .replace('SET @rbac_operador_gestion_id := NULL;',`SET @rbac_operador_gestion_id := ${operator};`)
    .replace('SET @rbac_habilitar_primer_usuario := 0;',`SET @rbac_habilitar_primer_usuario := ${enable};`)
    .replace('SET @rbac_primer_usuario_id := NULL;',`SET @rbac_primer_usuario_id := ${user??'NULL'};`);
  if(commit){assert.match(text,/ROLLBACK;\s*$/);text=text.replace(/ROLLBACK;\s*$/,'COMMIT;\n');}
  return text;
}
const counts=(db='fixture')=>sql('SELECT (SELECT COUNT(*) FROM adm_permiso),(SELECT COUNT(*) FROM adm_perfil),(SELECT COUNT(*) FROM adm_perfil_permiso),(SELECT COUNT(*) FROM adm_usuario_perfil);',db);
const snapshot=()=>sql("SELECT codigo,nombre,activo,creado_en,creado_por FROM adm_permiso ORDER BY codigo; SELECT codigo,activo,creado_en,creado_por FROM adm_perfil ORDER BY codigo; SELECT id_perfil,id_permiso,activo,asignado_en,asignado_por FROM adm_perfil_permiso ORDER BY id_permiso; SELECT * FROM adm_usuario_perfil;");
function test(title,run){run();cases.push({case:title,result:'passed'});process.stdout.write('PASS '+title+'\n');}
const delay=ms=>new Promise(resolve=>setTimeout(resolve,ms));
try{
  docker(['run','-d','--network','none','--label','docuarchi.qa=rbac-bootstrap','--name',name,'-e','MYSQL_ALLOW_EMPTY_PASSWORD=yes','mysql:5.7']);created=true;
  let ready=false;
  // El servidor temporal de inicializacion solo escucha socket Unix. Esperar TCP
  // evita empezar pruebas antes de su apagado y del arranque definitivo.
  for(let i=0;i<90;i++){if(docker(['exec',name,'mysqladmin','--protocol=TCP','-h127.0.0.1','-uroot','ping'],undefined,true).status===0){ready=true;break;}await delay(1000);}
  assert.ok(ready,'fixture did not start');
  const version=sql('SELECT VERSION();',null);
  test('parametros-default-no-escriben',()=>{reset();assert.match(sql(seed),/\t0(?:\r?\n|$)/);assert.equal(counts(),'0\t0\t0\t0');});
  test('ensayo-configurado-revierte',()=>{reset();sql(configured());assert.equal(counts(),'0\t0\t0\t0');});
  test('bootstrap-selectivo-sin-usuarios',()=>{reset();sql(configured({commit:true}));assert.equal(counts(),'4\t1\t4\t0');assert.equal(sql('SELECT COUNT(*) FROM adm_perfil_permiso WHERE asignado_por=101;'),'4');assert.deepEqual(sql('SELECT codigo FROM adm_permiso ORDER BY codigo;').split(/\r?\n/),['ADM_RBAC_ASIGNAR','ADM_RBAC_AUDITORIA_CONSULTAR','ADM_RBAC_CONSULTAR','ADM_RBAC_REVOCAR']);});
  test('replay-conserva-auditoria',()=>{const before=snapshot();sql(configured({commit:true}));assert.equal(snapshot(),before);});
  test('primer-operador-explicito',()=>{reset();sql(configured({enable:1,user:202,commit:true}));assert.equal(counts(),'4\t1\t4\t1');assert.equal(sql('SELECT id_Remit_Dest_Int,asignado_por FROM adm_usuario_perfil;'),'202\t101');});
  test('bandera-con-id-de-usuario-rechaza-todo',()=>{reset();sql(configured({enable:141,user:202,commit:true}));assert.equal(counts(),'0\t0\t0\t0');});
  test('no-reactiva-usuario-revocado',()=>{reset();sql(configured({enable:1,user:202,commit:true}));sql('UPDATE adm_usuario_perfil SET activo=0,revocado_por=101,revocado_en=UTC_TIMESTAMP();');const before=snapshot();sql(configured({enable:1,user:202,commit:true}));assert.equal(snapshot(),before);});
  test('base-equivocada-no-escribe',()=>{reset();sql(configured({db:'otra_base',commit:true}));assert.equal(counts(),'0\t0\t0\t0');});
  test('operador-ausente-no-escribe',()=>{reset();sql(configured({operator:999,commit:true}));assert.equal(counts(),'0\t0\t0\t0');});
  test('destinatario-ausente-rechaza-todo',()=>{reset();sql(configured({enable:1,user:999,commit:true}));assert.equal(counts(),'0\t0\t0\t0');});
  for(const code of ['ADM_RBAC_ASIGNAR','ADM_RBAC_CONSULTAR','ADM_RBAC_AUDITORIA_CONSULTAR']){
    test('permiso-incompatible-no-se-sobrescribe-'+code,()=>{reset();sql(`INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por) VALUES('${code}','Otro significado','Otra definicion','OTRO',1,UTC_TIMESTAMP(),101);`);const before=snapshot();sql(configured({commit:true}));assert.equal(snapshot(),before);assert.equal(counts(),'1\t0\t0\t0');});
  }
  test('codigo-ambiguo-por-mayusculas-rechazado',()=>{reset();sql("INSERT INTO adm_permiso(codigo,nombre,modulo,activo,creado_en) VALUES('adm_rbac_asignar','Otro','ADMINISTRADOR',1,UTC_TIMESTAMP());");const before=snapshot();sql(configured({commit:true}));assert.equal(snapshot(),before);});
  for(const code of ['ADM_RBAC_ASIGNAR','ADM_RBAC_CONSULTAR','ADM_RBAC_AUDITORIA_CONSULTAR']){
    test('permiso-inactivo-no-se-reactiva-'+code,()=>{reset();sql(configured({commit:true}));sql(`UPDATE adm_permiso SET activo=0 WHERE codigo='${code}';`);const before=snapshot();sql(configured({commit:true}));assert.equal(snapshot(),before);});
  }
  test('relacion-inactiva-no-se-reactiva',()=>{reset();sql(configured({commit:true}));sql('UPDATE adm_perfil_permiso SET activo=0 LIMIT 1;');const before=snapshot();sql(configured({commit:true}));assert.equal(snapshot(),before);});
  test('perfil-con-otros-permisos-bloqueado',()=>{reset();sql(configured({commit:true}));sql("INSERT INTO adm_permiso(codigo,nombre,modulo,activo,creado_en) VALUES('ADM_OTRO','Otro','ADMINISTRADOR',1,UTC_TIMESTAMP()); INSERT INTO adm_perfil_permiso SELECT p.id_perfil,pe.id_permiso,1,UTC_TIMESTAMP(),101 FROM adm_perfil p JOIN adm_permiso pe ON pe.codigo='ADM_OTRO';");const before=snapshot();sql(configured({commit:true}));assert.equal(snapshot(),before);});
  test('segundo-destino-resuelve-ids-y-actores-locales',()=>{reset();sql(configured({commit:true}));const first=sql('SELECT id_perfil FROM adm_perfil;');reset('fixture_b',1000);sql(configured({db:'fixture_b',operator:1101,enable:1,user:1202,commit:true}),'fixture_b');assert.notEqual(sql('SELECT id_perfil FROM adm_perfil;','fixture_b'),first);assert.equal(sql('SELECT id_Remit_Dest_Int,asignado_por FROM adm_usuario_perfil;','fixture_b'),'1202\t1101');});
  test('ddl-auditoria-instalable-e-idempotente',()=>{reset();sql(configured({commit:true}));sql(audit);sql(audit);assert.equal(sql("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND ENGINE='InnoDB';"),'1');assert.equal(sql("SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND REFERENCED_TABLE_NAME IS NOT NULL;"),'3');});
  const event=`INSERT INTO adm_rbac_evento(clave_idempotencia,huella_solicitud,id_perfil,id_permiso,perfil_codigo,permiso_codigo,id_actor,operacion,estado_anterior,estado_actual,cambio_aplicado,motivo,usuarios_afectados,request_id,fecha_utc)
SELECT '00000000-0000-4000-8000-000000000001',REPEAT('a',64),p.id_perfil,pe.id_permiso,p.codigo,pe.codigo,101,'ASIGNAR','ausente','activo',1,'Fixture',0,'qa-request-001',UTC_TIMESTAMP() FROM adm_perfil p JOIN adm_permiso pe ON pe.codigo='ADM_RBAC_ASIGNAR';`;
  test('auditoria-insert-y-unique-idempotencia',()=>{sql(event);assert.equal(sql('SELECT COUNT(*) FROM adm_rbac_evento;'),'1');const duplicate=sql(event,'fixture',true);assert.notEqual(duplicate.status,0);assert.match(duplicate.stderr,/1062/);assert.equal(sql('SELECT COUNT(*) FROM adm_rbac_evento;'),'1');});
  test('auditoria-y-cambio-revierten-juntos',()=>{const before=sql('SELECT SUM(activo) FROM adm_perfil_permiso;');sql(`START TRANSACTION; UPDATE adm_perfil_permiso SET activo=0; ${event.replace('000000000001','000000000002')} ROLLBACK;`);assert.equal(sql('SELECT SUM(activo) FROM adm_perfil_permiso;'),before);assert.equal(sql('SELECT COUNT(*) FROM adm_rbac_evento;'),'1');});
  fs.mkdirSync(path.dirname(evidencePath),{recursive:true});
  fs.writeFileSync(evidencePath,JSON.stringify({checkedAtUtc:new Date().toISOString(),outcome:'passed',mysql:version,cases,scope:'SQL documental en fixture aislado; no APIs, no bases reales, no certifica MySQL 5.1',command:'node Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-api-permisos-perfil/tests/validar-sql-bootstrap.mjs',sources:[{file:'Sql/01-bootstrap-permisos-gestion-rbac.sql',sha256:hash(seed)},{file:'Sql/02-auditoria-permisos-perfil.sql',sha256:hash(audit)},{file:'tests/validar-sql-bootstrap.mjs',sha256:hash(fs.readFileSync(fileURLToPath(import.meta.url)))}]},null,2)+'\n');
  process.stdout.write(JSON.stringify({outcome:'passed',cases:cases.length,mysql:version})+'\n');
}finally{
  if(created){const labels=JSON.parse(docker(['inspect','--format','{{json .Config.Labels}}',name]));if(labels['docuarchi.qa']!=='rbac-bootstrap')throw new Error('Refusing cleanup of unowned container');docker(['rm','-f','-v',name]);}
}
