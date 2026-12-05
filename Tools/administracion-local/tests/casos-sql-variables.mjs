import assert from 'node:assert/strict';

export async function ejecutarCasosVariablesSql({ok,sql,test,plan,create,exportPlan,file,verify}){
  const archivo=async(p,id)=>(await file(p,id)).text;
  // Solo el bloque SET documentado es editable; nunca sustituir IDs por coincidencia numerica.
  const configurar=(s,responsable='201',destinatario)=>{
    s=s.replace(/^SET @responsable_id := .*;$/m,`SET @responsable_id := ${responsable};`);
    if(destinatario!==undefined)s=s.replace(/^SET @usuario_destinatario_id := .*;$/m,`SET @usuario_destinatario_id := ${destinatario};`);
    return s;
  };
  const generar=async p=>{const pkg=await exportPlan(p);return {pkg,pre:await archivo(pkg,'prevalidacion'),app:await archivo(pkg,'aplicacion'),ensayo:await archivo(pkg,'ensayo'),ver:await archivo(pkg,'verificacion')};};
  const perfil=await plan(create('QA_SQL_PERSONAS',[{permisoCodigo:'ADM_CTX_HIST_CONFIG',accion:'agregar',estadoEsperado:'ausente'}])),p=await generar(perfil);
  const estado=()=>sql("SELECT COUNT(*) FROM adm_perfil WHERE codigo='QA_SQL_PERSONAS'; SELECT COUNT(*) FROM adm_rbac_evento WHERE perfil_codigo='QA_SQL_PERSONAS';");
  await test('variables-configuracion-unica-seis-archivos-y-ambos-modos',async()=>{
    assert.equal(p.pkg.files.length,6);assert.match(p.pre,/SET @responsable_id := 101;/);assert.match(p.pre,/SET @usuario_destinatario_id := NULL;/);
    assert.match(p.app,/SET @responsable_id := 101;/);assert.match(p.app,/@responsable_id/);assert.match(p.ensayo,/ROLLBACK;\s*$/);assert.match(p.app,/COMMIT;\s*$/);
    assert.match(sql(configurar(p.ensayo)),/^1(?:\r?\n|$)/);assert.equal(estado(),'0\n0');
  });
  await test('variables-responsable-invalido-inactivo-nulo-y-destinatario-no-solicitado-bloquean',async()=>{
    sql("INSERT INTO remit_dest_interno VALUES(303,'INACTIVO.QA',0);");
    for(const id of ['NULL','0','-1','1.5',"'201x'",'4294967296','303','999999']){assert.match(sql(configurar(p.app,id)),/^0(?:\r?\n|$)/);assert.equal(estado(),'0\n0');}
    assert.match(sql(configurar(p.app,'201','202')),/^0(?:\r?\n|$)/);assert.equal(estado(),'0\n0');
  });
  await test('variables-cada-archivo-configura-personas-sin-heredar-de00',async()=>{
    for(const cambio of ['SET @responsable_id=202;','SET @usuario_destinatario_id=202;']){assert.match(sql(cambio+'\n'+configurar(p.ensayo)),/^1(?:\r?\n|$)/);assert.equal(estado(),'0\n0');}
    assert.ok(!p.app.includes('INSERT INTO adm_usuario_perfil'));
  });
  await test('variables-responsable-distinto-en-perfil-relacion-evento-y-verificacion-sql',async()=>{
    const salida=sql(configurar(p.app)+'\n'+configurar(p.ver));assert.match(salida,/^1\r?\n201\tNULL/);
    assert.equal(sql("SELECT creado_por FROM adm_perfil WHERE codigo='QA_SQL_PERSONAS'; SELECT pp.asignado_por FROM adm_perfil_permiso pp JOIN adm_perfil f ON f.id_perfil=pp.id_perfil WHERE f.codigo='QA_SQL_PERSONAS'; SELECT id_actor FROM adm_rbac_evento WHERE perfil_codigo='QA_SQL_PERSONAS';"),'201\n201\n201');
    assert.equal((await verify(perfil)).estado,'divergente'); // HTTP conserva expresamente el plan original.
  });
  await test('variables-replay-mismo-actor-conserva-y-otro-actor-no-reescribe-evento',async()=>{
    assert.match(sql(configurar(p.app)),/^1(?:\r?\n|$)/);assert.equal(estado(),'1\n1');
    assert.match(sql(configurar(p.app,'202')),/^0(?:\r?\n|$)/);assert.equal(estado(),'1\n1');
  });
  await test('variables-revocar-preserva-auditoria-historica-con-mismo-id-numerico',async()=>{
    const antes=sql("SELECT CONCAT(pp.asignado_en,'|',pp.asignado_por) FROM adm_perfil_permiso pp JOIN adm_perfil f ON f.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE f.codigo='QA_BASE' AND pe.codigo='ADM_MENU_VER';");
    const q=await generar(await plan({connectionId:'a',operacion:'mantener',perfil:{codigo:'QA_BASE'},operadorGestionId:101,motivo:'QA variables revocacion',cambios:[{permisoCodigo:'ADM_MENU_VER',accion:'quitar',estadoEsperado:'activo'}]}));
    sql(configurar(q.app));
    assert.equal(sql("SELECT CONCAT(pp.asignado_en,'|',pp.asignado_por) FROM adm_perfil_permiso pp JOIN adm_perfil f ON f.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE f.codigo='QA_BASE' AND pe.codigo='ADM_MENU_VER';"),antes);
    assert.equal(sql("SELECT id_actor FROM adm_rbac_evento WHERE perfil_codigo='QA_BASE' AND permiso_codigo='ADM_MENU_VER';"),'201');
  });
  await test('variables-plantilla-menu-permiso-y-relaciones-usan-responsable-sin-personas',async()=>{
    const plantilla={version:1,modulo:{codigo:'QA_PERSONAS',version:'1.0.0',nombre:'QA variables'},menus:[{valueNode:'ADM-QA-PERSONAS',padreValueNode:'ADM-PR-00',nombre:'QA personas',tipo:'contenedor',ruta:'',icono:'fa-solid fa-gears',orden:20,tooltip:'QA personas',valueCard:''}],permisos:[{modo:'definir',codigo:'ADM_QA_PERSONAS',nombre:'Ver QA',descripcion:'QA variables',modulo:'QA_PERSONAS'}],perfiles:[{modo:'definir',codigo:'QA_PERSONAS_MENU',nombre:'QA personas menu',descripcion:'QA',permisos:['ADM_QA_PERSONAS']}],enlacesMenu:[{valueNode:'ADM-QA-PERSONAS',permisoCodigo:'ADM_QA_PERSONAS'}],ordenExistente:[]};
    const q=await generar(await ok('/local/despliegues/planes',{connectionId:'a',plantilla,operadorGestionId:101,motivo:'QA variables menu',asignacion:null},201));
    assert.match(sql(configurar(q.app)),/^1(?:\r?\n|$)/);
    assert.equal(sql("SELECT creado_por FROM adm_permiso WHERE codigo='ADM_QA_PERSONAS'; SELECT mp.creado_por FROM adm_menu_permiso mp JOIN ra_menu_principal m ON m.IdMenuPrincipal=mp.id_menu_principal WHERE m.ValueNode='ADM-QA-PERSONAS';"),'201\n201');
    assert.ok(!q.app.includes('INSERT INTO adm_usuario_perfil'));
  });
  sql("INSERT INTO remit_dest_interno VALUES(301,'ORIGEN.QA',1),(302,'DESTINO.QA',1),(304,'REACTIVAR.QA',1);");
  const asignacion=async(usuario,reactivar=false)=>ok('/local/planes',{connectionId:'prueba',recorrido:'asignar-perfil',actor:{usuarioGestionId:usuario,operadorGestionId:101,motivo:'QA destinatario SQL',reactivar},perfil:{origen:'existente',codigo:'QA_OTRO'}},201);
  const asignar=await generar(await asignacion(301));
  await test('variables-destinatario-invalido-y-cambio-despues-de00-no-asignan',async()=>{
    for(const id of ['NULL','303','999999'])assert.match(sql(configurar(asignar.app,'201',id)),/^0(?:\r?\n|$)/);
    assert.match(sql('SET @usuario_destinatario_id=301;\n'+configurar(asignar.ensayo,'201','302')),/^1(?:\r?\n|$)/);
    assert.equal(sql('SELECT COUNT(*) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int IN (301,302);'),'0');
  });
  await test('variables-destinatario-distinto-asigna-solo-al-elegido-y03-lo-filtra',async()=>{
    assert.match(sql(configurar(asignar.app,'201','302')+'\n'+configurar(asignar.ver,'201','302')),/^1\r?\n201\t302/);
    assert.equal(sql("SELECT CONCAT(id_Remit_Dest_Int,'|',asignado_por) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int IN (301,302);"),'302|201');
    assert.match(asignar.ver,/WHERE up.id_Remit_Dest_Int=@usuario_destinatario_id/);
    assert.match(sql(configurar(asignar.app,'201','302')),/^1(?:\r?\n|$)/);
  });
  await test('variables-destinatario-con-relacion-incompatible-no-se-reactiva',async()=>{
    sql("INSERT INTO adm_usuario_perfil(id_Remit_Dest_Int,id_perfil,activo,asignado_en,asignado_por,motivo) SELECT 304,id_perfil,0,'2020-01-01',101,'Anterior' FROM adm_perfil WHERE codigo='QA_OTRO';");
    assert.match(sql(configurar(asignar.app,'201','304')),/^0(?:\r?\n|$)/);
    assert.equal(sql('SELECT activo FROM adm_usuario_perfil WHERE id_Remit_Dest_Int=304;'),'0');
  });
  await test('variables-reactivar-usa-responsable-y-conservar-no-renueva-auditoria',async()=>{
    const q=await generar(await asignacion(304,true));assert.match(sql(configurar(q.app,'201','304')),/^1(?:\r?\n|$)/);
    assert.equal(sql('SELECT asignado_por FROM adm_usuario_perfil WHERE id_Remit_Dest_Int=304;'),'201');
    const antes=sql("SELECT CONCAT(asignado_en,'|',asignado_por) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int=304;");
    const r=await generar(await asignacion(304));assert.match(sql(configurar(r.app,'202','304')),/^1(?:\r?\n|$)/);
    assert.equal(sql("SELECT CONCAT(asignado_en,'|',asignado_por) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int=304;"),antes);
  });
}
