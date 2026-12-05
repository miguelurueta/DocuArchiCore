import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import assert from 'node:assert/strict';

export async function ejecutarCasosSqlAutonomo({ok,sql,test,plan,create,exportPlan,file,verify,docs}){
  const configure=(text,responsable='201',destinatario)=>{
    text=text.replace(/^SET @responsable_id := .*;$/m,`SET @responsable_id := ${responsable};`);
    if(destinatario!==undefined)text=text.replace(/^SET @usuario_destinatario_id := .*;$/m,`SET @usuario_destinatario_id := ${destinatario};`);
    return text;
  };
  const generate=async p=>{
    const pkg=await exportPlan(p),texts={};
    for(const id of ['prevalidacion','ensayo','aplicacion','verificacion','manifiesto'])texts[id]=(await file(pkg,id)).text;
    return {pkg,...texts};
  };
  const p=await plan(create('QA_AUTONOMO',[{permisoCodigo:'ADM_MENU_VER',accion:'agregar',estadoEsperado:'ausente'}])),bundle=await generate(p);
  const state=()=>sql("SELECT COUNT(*) FROM adm_perfil WHERE codigo='QA_AUTONOMO'; SELECT COUNT(*) FROM adm_rbac_evento WHERE perfil_codigo='QA_AUTONOMO';");

  await test('autonomo-seis-archivos-version4-hashes-y-configuracion-en-cada-sql',async()=>{
    assert.equal(bundle.pkg.files.length,6);const manifest=JSON.parse(bundle.manifiesto);assert.equal(manifest.templateVersion,4);
    for(const descriptor of manifest.files){const text=(await file(bundle.pkg,descriptor.fileId)).text;assert.equal(crypto.createHash('sha256').update(text).digest('hex'),descriptor.sha256);assert.equal(Buffer.byteLength(text),descriptor.bytes);}
    for(const id of ['prevalidacion','ensayo','aplicacion','verificacion']){
      assert.match(bundle[id],/^SET @responsable_id := 101;$/m);assert.match(bundle[id],/^SET @usuario_destinatario_id := NULL;$/m);
      assert.ok(!/@asistente_(?:plan_validado|responsable_validado|destinatario_validado)/.test(bundle[id]));
    }
    for(const id of ['prevalidacion','ensayo','aplicacion'])assert.equal((bundle[id].match(/^START TRANSACTION;/gm)||[]).length,1);
    assert.match(bundle.prevalidacion,/ROLLBACK;\s*$/);assert.match(bundle.ensayo,/ROLLBACK;\s*$/);assert.match(bundle.aplicacion,/COMMIT;\s*$/);
    const body=s=>s.split(/\r?\n/).filter(l=>!l.startsWith('--')).join('\n').replace(/(?:ROLLBACK|COMMIT);\s*$/,'');assert.equal(body(bundle.ensayo),body(bundle.aplicacion));
    const directory=path.join(docs,'evidencias/ejemplos');fs.mkdirSync(directory,{recursive:true});
    for(const [id,name] of Object.entries({prevalidacion:'00-prevalidacion.sql',ensayo:'02-ensayo.sql',aplicacion:'02-aplicacion.sql',verificacion:'03-verificacion.sql'}))fs.writeFileSync(path.join(directory,name),bundle[id]);
  });
  await test('autonomo-diagnostico-cierra-transaccion-y-no-deja-autorizacion',async()=>{
    sql('CREATE TABLE qa_sonda_transaccion(id INT PRIMARY KEY) ENGINE=InnoDB;');
    assert.match(sql(bundle.prevalidacion+'\nINSERT INTO qa_sonda_transaccion VALUES(1); ROLLBACK;'),/^1(?:\r?\n|$)/);
    assert.equal(sql('SELECT COUNT(*) FROM qa_sonda_transaccion;'),'1');assert.equal(state(),'0\n0');
    assert.equal(sql(bundle.prevalidacion+'\nSELECT @asistente_aplicar;'),'1\n0');
  });
  await test('autonomo-ensayo-sin00-revierte-en-conexion-nueva',async()=>{
    assert.match(sql(bundle.ensayo),/^1(?:\r?\n|$)/);assert.equal(state(),'0\n0');
  });
  await test('autonomo-estado-previo-de-sesion-no-autoriza-personas-invalidas',async()=>{
    sql("INSERT INTO remit_dest_interno VALUES(403,'INACTIVO.AUTONOMO',0);");
    for(const invalid of ['NULL','0','-1','1.5',"'201x'",'4294967296','403','999999']){
      const result=sql('SET @asistente_aplicar=1; SET @asistente_plan_validado=\'ANTERIOR\';\n'+configure(bundle.aplicacion,invalid));
      assert.match(result,/^0(?:\r?\n|$)/);assert.match(result,/C\d{4}/);assert.equal(state(),'0\n0');
    }
    assert.match(sql(configure(bundle.aplicacion,'201','202')),/^0(?:\r?\n|$)/);assert.equal(state(),'0\n0');
  });
  await test('autonomo-revalida-cambio-posterior-a00-y-muestra-comprobacion-fallida',async()=>{
    assert.match(sql(bundle.prevalidacion),/^1(?:\r?\n|$)/);
    sql("UPDATE adm_permiso SET activo=0 WHERE codigo='ADM_MENU_VER';");
    try{const result=sql(bundle.aplicacion);assert.match(result,/^0(?:\r?\n|$)/);assert.match(result,/C\d{4}/);assert.equal(state(),'0\n0');}
    finally{sql("UPDATE adm_permiso SET activo=1 WHERE codigo='ADM_MENU_VER';");}
  });
  await test('autonomo-esquema-auditoria-incompatible-bloquea-aplicacion-aislada',async()=>{
    sql('ALTER TABLE adm_rbac_evento MODIFY motivo TEXT NOT NULL;');
    try{assert.match(sql(bundle.aplicacion),/^0(?:\r?\n|$)/);assert.equal(state(),'0\n0');}
    finally{sql('ALTER TABLE adm_rbac_evento MODIFY motivo VARCHAR(250) NOT NULL;');}
  });
  await test('autonomo-aplicacion-sin00-personas-propias-replay-y-verificacion-nueva-conexion',async()=>{
    const apply=configure(bundle.aplicacion);
    assert.match(sql('SET @responsable_id=NULL; SET @usuario_destinatario_id=999999;\n'+apply),/^1(?:\r?\n|$)/);assert.equal(state(),'1\n1');
    assert.equal(sql("SELECT creado_por FROM adm_perfil WHERE codigo='QA_AUTONOMO'; SELECT id_actor FROM adm_rbac_evento WHERE perfil_codigo='QA_AUTONOMO';"),'201\n201');
    const before=sql("SELECT CONCAT(clave_idempotencia,'|',fecha_utc) FROM adm_rbac_evento WHERE perfil_codigo='QA_AUTONOMO';");
    assert.match(sql(apply),/^1(?:\r?\n|$)/);assert.equal(state(),'1\n1');assert.equal(sql("SELECT CONCAT(clave_idempotencia,'|',fecha_utc) FROM adm_rbac_evento WHERE perfil_codigo='QA_AUTONOMO';"),before);
    assert.match(sql(configure(bundle.verificacion)),/^201\tNULL(?:\r?\n|$)/);
    assert.equal((await verify(p)).estado,'divergente');
    assert.match(sql(configure(bundle.aplicacion,'202')),/^0(?:\r?\n|$)/);assert.equal(state(),'1\n1');
  });
  await test('autonomo-comprobaciones-individuales-sin-union-masivo-ni-if-global',async()=>{
    assert.ok(!bundle.aplicacion.includes('UNION ALL'));assert.ok(bundle.aplicacion.includes("'C0001'"));
    assert.ok((bundle.aplicacion.match(/^SET @asistente_comprobadas := @asistente_comprobadas \+ IF/gm)||[]).length>10);
    const lengths=bundle.aplicacion.split(';').map(s=>Buffer.byteLength(s));assert.ok(Math.max(...lengths)<10000);
  });
  const template={version:1,modulo:{codigo:'QA_AUTO_MENU',version:'1.0.0',nombre:'QA autonomo'},menus:[{valueNode:'ADM-QA-AUTO',padreValueNode:'ADM-PR-00',nombre:'QA autonomo',tipo:'contenedor',ruta:'',icono:'fa-solid fa-gears',orden:30,tooltip:'QA autonomo',valueCard:''}],permisos:[{modo:'definir',codigo:'ADM_QA_AUTO',nombre:'Ver QA',descripcion:'QA',modulo:'QA_AUTO_MENU'}],perfiles:[],enlacesMenu:[{valueNode:'ADM-QA-AUTO',permisoCodigo:'ADM_QA_AUTO'}],ordenExistente:[]};
  await test('autonomo-menu-sin-perfil-ensayo-y-aplicacion-en-conexiones-distintas',async()=>{
    const q=await generate(await ok('/local/despliegues/planes',{connectionId:'a',plantilla:template,operadorGestionId:101,motivo:'QA autonomo menu',asignacion:null},201));
    assert.match(sql(q.ensayo),/^1(?:\r?\n|$)/);assert.equal(sql("SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode='ADM-QA-AUTO';"),'0');
    assert.match(sql(configure(q.aplicacion)),/^1(?:\r?\n|$)/);assert.equal(sql("SELECT mp.creado_por FROM adm_menu_permiso mp JOIN ra_menu_principal m ON m.IdMenuPrincipal=mp.id_menu_principal WHERE m.ValueNode='ADM-QA-AUTO';"),'201');
    assert.ok(!q.aplicacion.includes('INSERT INTO adm_usuario_perfil'));assert.match(sql(configure(q.verificacion)),/^201\tNULL(?:\r?\n|$)/);
  });
  await test('autonomo-destinatario-propio-solo-asignacion-solicitada-y03-filtra',async()=>{
    sql("INSERT INTO remit_dest_interno VALUES(401,'ORIGEN.AUTONOMO',1),(402,'DESTINO.AUTONOMO',1);");
    const q=await generate(await ok('/local/planes',{connectionId:'prueba',recorrido:'asignar-perfil',actor:{usuarioGestionId:401,operadorGestionId:101,motivo:'QA autonomo destinatario',reactivar:false},perfil:{origen:'existente',codigo:'QA_OTRO'}},201));
    for(const invalid of ['NULL','403','999999'])assert.match(sql(configure(q.aplicacion,'201',invalid)),/^0(?:\r?\n|$)/);
    assert.match(sql(configure(q.ensayo,'201','402')),/^1(?:\r?\n|$)/);assert.equal(sql('SELECT COUNT(*) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int IN(401,402);'),'0');
    assert.match(sql(configure(q.aplicacion,'201','402')),/^1(?:\r?\n|$)/);assert.equal(sql('SELECT CONCAT(id_Remit_Dest_Int,\'|\',asignado_por) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int IN(401,402);'),'402|201');
    const result=sql(configure(q.verificacion,'201','402'));assert.match(result,/^201\t402(?:\r?\n|$)/);assert.match(result,/402\t/);
  });
}
