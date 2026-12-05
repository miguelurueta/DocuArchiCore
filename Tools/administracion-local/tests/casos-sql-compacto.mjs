import fs from 'node:fs';
import path from 'node:path';
import assert from 'node:assert/strict';

export async function ejecutarCasosSqlCompacto({sql,test,plan,create,exportPlan,file,docs}){
  const p=await plan(create('QA_COMPACTO',[{permisoCodigo:'ADM_MENU_VER',accion:'agregar',estadoEsperado:'ausente'}]));
  const pkg=await exportPlan(p),app=(await file(pkg,'aplicacion')).text;
  const schemas=[...app.matchAll(/SET @asistente_comprobadas := @asistente_comprobadas \+ IF[\s\S]*?;/g)].map(m=>m[0]).filter(s=>s.includes('information_schema.COLUMNS')&&s.includes('CASE BINARY COLUMN_NAME'));
  assert.ok(schemas.length>=3&&schemas.length<=8);
  const schemaSql="SET @asistente_fallos=_binary''; SET @asistente_comprobadas=0;\n"+schemas.join('\n')+"\nSELECT IF(@asistente_fallos=_binary'' AND @asistente_comprobadas="+schemas.length+",1,0);";
  const state=()=>sql("SELECT COUNT(*) FROM adm_perfil WHERE codigo='QA_COMPACTO'; SELECT COUNT(*) FROM adm_rbac_evento WHERE perfil_codigo='QA_COMPACTO';");
  await test('compacto-esquema-exacto-por-tabla-sin-hash-ni-concatenacion-agregada',async()=>{
    assert.equal(sql(schemaSql),'1');assert.ok(!/GROUP_CONCAT|MD5\(|SHA[12]?\(/i.test(app));assert.ok(!app.includes('@asistente_condicion_ok'));
    assert.ok(!app.includes('si falla, revisar esta condicion'));assert.equal(state(),'0\n0');
  });
  const mutation=async(name,change,restore)=>test(name,async()=>{
    sql(change);
    try{assert.equal(sql(schemaSql),'0');assert.match(sql(app),/^0(?:\r?\n|$)/);assert.equal(state(),'0\n0');}
    finally{sql(restore);}
    assert.equal(sql(schemaSql),'1');
  });
  await mutation('compacto-detecta-tipo-y-longitud','ALTER TABLE adm_perfil MODIFY nombre VARCHAR(121) NOT NULL;','ALTER TABLE adm_perfil MODIFY nombre VARCHAR(120) NOT NULL;');
  await mutation('compacto-detecta-nullable','ALTER TABLE adm_perfil MODIFY nombre VARCHAR(120) NULL;','ALTER TABLE adm_perfil MODIFY nombre VARCHAR(120) NOT NULL;');
  await mutation('compacto-detecta-charset','ALTER TABLE adm_perfil MODIFY nombre VARCHAR(120) CHARACTER SET utf8mb4 NOT NULL;','ALTER TABLE adm_perfil MODIFY nombre VARCHAR(120) CHARACTER SET latin1 NOT NULL;');
  await test('compacto-detecta-extra-auto-increment',async()=>{
    // Una copia sin referencias externas permite variar EXTRA sin desmontar las FK del fixture.
    sql('CREATE TABLE qa_metadatos_perfil LIKE adm_perfil;');
    const query=schemaSql.replace("BINARY TABLE_NAME=BINARY 'adm_perfil'","BINARY TABLE_NAME=BINARY 'qa_metadatos_perfil'");assert.notEqual(query,schemaSql);
    try{assert.equal(sql(query),'1');sql('ALTER TABLE qa_metadatos_perfil MODIFY id_perfil INT UNSIGNED NOT NULL;');assert.equal(sql(query),'0');assert.equal(state(),'0\n0');}
    finally{sql('DROP TABLE qa_metadatos_perfil;');}
  });
  await test('compacto-columna-ausente-detectada-sin-perder-datos',async()=>{
    sql('ALTER TABLE adm_perfil CHANGE descripcion descripcion_qa VARCHAR(250) NULL;');
    try{assert.equal(sql(schemaSql),'0');assert.throws(()=>sql(app),/descripcion/);assert.equal(state(),'0\n0');}
    finally{sql('ALTER TABLE adm_perfil CHANGE descripcion_qa descripcion VARCHAR(250) NULL;');}
    assert.equal(sql(schemaSql),'1');
  });
  await test('compacto-columna-extra-ajena-no-invalida',async()=>{
    sql('ALTER TABLE adm_perfil ADD qa_fuera_alcance INT NULL;');
    try{assert.equal(sql(schemaSql),'1');}finally{sql('ALTER TABLE adm_perfil DROP qa_fuera_alcance;');}
  });
  await test('compacto-marcadores-null-vacio-distinguidos',async()=>{
    assert.ok(schemaSql.includes(':~:~:'));assert.equal(sql(schemaSql.replace(':~:~:', ':::')),'0');assert.equal(sql(schemaSql),'1');
  });
  await test('compacto-aplicacion-autonoma-y-replay-despues-de-validar-esquema',async()=>{
    assert.match(sql(app),/^1(?:\r?\n|$)/);assert.equal(state(),'1\n1');assert.match(sql(app),/^1(?:\r?\n|$)/);assert.equal(state(),'1\n1');
    const dir=path.join(docs,'evidencias/ejemplos');fs.mkdirSync(dir,{recursive:true});fs.writeFileSync(path.join(dir,'02-aplicacion-compacta.sql'),app);
  });
}
