import assert from 'node:assert/strict';
import path from 'node:path';
import {createRequire} from 'node:module';

export async function ejecutarCasosPermisosUx({ok,request,sql,test,plan,create,exportPlan,packageSql,url,cookie,docs}){
  const catalogo=(extra={})=>({connectionId:'a',perfilCodigo:'QA_UX',page:1,pageSize:25,buscar:'',modulo:'',estado:'activo',...extra});
  sql("INSERT INTO adm_perfil(codigo,nombre,descripcion,activo,creado_en) VALUES('QA_UX','Perfil UX','Fixture navegación',1,NOW());");
  sql(Array.from({length:160},(_,i)=>`INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en) VALUES('ADM_UX_${String(i).padStart(3,'0')}','Permiso ${i}','Descripción de consulta ${i}','${i<80?'CONTEXTO_HISTORICO':'OCR'}',${i===159?0:1},NOW());`).join('\n'));
  sql("INSERT INTO adm_perfil_permiso(id_perfil,id_permiso,activo,asignado_en,asignado_por) SELECT f.id_perfil,p.id_permiso,IF(p.codigo<'ADM_UX_017',1,0),'2020-01-01',101 FROM adm_perfil f JOIN adm_permiso p ON p.codigo>='ADM_UX_000' AND p.codigo<'ADM_UX_022' WHERE f.codigo='QA_UX';");
  await test('ux-catalogo-sql-paginado-conteos-modulos-y-estados',async()=>{
    const r=await ok('/local/perfiles/catalogo',catalogo());assert.equal(r.items.length,17);assert.equal(r.conteos.activo,17);assert.equal(r.conteos.inactivo,5);assert.ok(r.conteos.ausente>=138);assert.ok(r.modulos.includes('OCR'));assert.equal(r.limiteCambios,100);
    const a=await ok('/local/perfiles/catalogo',catalogo({estado:'ausente',pageSize:3})),b=await ok('/local/perfiles/catalogo',catalogo({estado:'ausente',pageSize:3,page:2}));assert.equal(a.items.length,3);assert.equal(b.items.length,3);assert.ok(a.items.every(x=>!b.items.some(y=>x.codigo===y.codigo)));assert.equal(a.total,b.total);
    const nuevo=await ok('/local/perfiles/catalogo',catalogo({perfilCodigo:'',estado:'activo'}));assert.equal(nuevo.total,0);assert.equal(nuevo.perfil,null);
  });
  await test('ux-busqueda-sql-acentos-modulo-y-caracteres-literales',async()=>{
    const r=await ok('/local/perfiles/catalogo',catalogo({estado:'ausente',buscar:'descripcion de consulta 150',modulo:'OCR'}));assert.equal(r.total,1);assert.equal(r.items[0].codigo,'ADM_UX_150');
    for(const buscar of ["' OR 1=1 --",'%','_no_existe_'])assert.equal((await ok('/local/perfiles/catalogo',catalogo({buscar}))).total,0);
    assert.equal((await ok('/local/perfiles/catalogo',catalogo({modulo:'OCR'}))).total,0);
  });
  await test('ux-contrato-invalido-cerrado-y-compatibilidad-previa',async()=>{
    for(const extra of [{pageSize:201},{estado:'todos'},{sql:'SECRETO_SQL_QA'},{perfilCodigo:'ADMIN_SEGURIDAD_RBAC'},{buscar:'x'.repeat(121)}]){const r=await request('/local/perfiles/catalogo',catalogo(extra));assert.ok([400,403].includes(r.status));assert.equal(r.body.success,false);assert.equal(r.headers.get('x-request-id'),r.body.meta.RequestId);assert.ok(!r.text.includes('SECRETO_SQL_QA'));}
    assert.equal((await request('/local/perfiles/catalogo',catalogo(),{'X-CSRF-Token':'incorrecto'})).status,403);
    assert.equal((await request('/local/perfiles/catalogo')).status,405);
    const old=await ok('/local/perfiles/consultas',{connectionId:'a',perfilCodigo:'QA_UX',page:1,pageSize:200});assert.equal(old.items.length,167);assert.ok(!Object.hasOwn(old,'conteos'));
  });
  const cambios=Array.from({length:101},(_,i)=>({permisoCodigo:'ADM_UX_'+String(i+22).padStart(3,'0'),accion:'agregar',estadoEsperado:'ausente'}));
  await test('ux-limite-100-y-101-en-plan-y-sql-solo-cambios',async()=>{
    const p=await plan(create('QA_UX_CIEN',cambios.slice(0,100)));assert.equal(p.impactoPerfil.addedPermissions.length,100);const pkg=await exportPlan(p);const text=await packageSql(pkg);assert.ok(!/INSERT INTO (?:ra_menu_principal|adm_usuario_perfil|adm_permiso)\s/.test(text));assert.equal((await request('/local/perfiles/planes',create('QA_UX_CIENTOUNO',cambios))).status,400);
  });
  const {chromium}=createRequire(import.meta.url)(process.env.ASISTENTE_QA_PLAYWRIGHT||'D:/imagenesda/React/DocuArchiCore.react/node_modules/playwright');
  const browser=await chromium.launch({headless:true,executablePath:process.env.ASISTENTE_QA_CHROME||'C:/Users/maum_/AppData/Local/ms-playwright/chromium-1234/chrome-win64/chrome.exe'});
  try{
    const context=await browser.newContext({viewport:{width:1280,height:900}}),[name,value]=cookie.split('=');await context.addCookies([{name,value,url}]);const page=await context.newPage(),errors=[],queries=[],plans=[];
    page.on('pageerror',e=>errors.push(e.message));page.on('request',r=>{if(r.url().endsWith('/local/perfiles/catalogo'))queries.push(r.postDataJSON());if(r.url().endsWith('/local/perfiles/planes'))plans.push(r.postDataJSON());});
    const idle=()=>page.waitForFunction(()=>!document.getElementById('perfilConsultar').disabled);
    const tab=async vista=>{await page.click('[data-vista='+vista+']');await idle();};
    const pending=async n=>assert.match(await page.locator('#perfilResumenCambios').textContent(),new RegExp(n+'/100 cambios'));
    const search=async text=>{await page.fill('#perfilFiltro',text);await page.click('#perfilAplicarFiltros');await idle();};
    await page.goto(url);await page.getByRole('status').filter({hasText:'Sesión local iniciada'}).waitFor();await page.selectOption('#modoAsistente','perfiles');await page.selectOption('#perfilOperacion','mantener');await page.click('#perfilConsultar');await idle();await page.selectOption('#perfilSeleccionado','QA_UX');await idle();
    await test('seleccion-siete-sin-preparar-bloquea-ambos-accesos-sin-post',async()=>{
      for(let i=0;i<7;i++)await page.locator('[data-permiso=ADM_UX_'+String(i).padStart(3,'0')+']').check();
      await pending(0);assert.match(await page.locator('#perfilSeleccionSinPreparar').textContent(),/Hay 7 permisos seleccionados sin preparar.*Preparar retiro/s);assert.equal(await page.locator('#perfilPrepararSeleccion').isVisible(),true);
      const antes=plans.length;
      for(const boton of ['#perfilRevisarPropuesta','#perfilPreparar']){await page.click(boton);await idle();assert.equal(await page.locator('#perfilEdicion').isVisible(),true);assert.match(await page.locator('#perfilError').textContent(),/Hay 7 permisos seleccionados sin preparar.*Preparar retiro/s);assert.equal(await page.evaluate(()=>document.activeElement.id),'perfilError');await pending(0);}
      assert.equal(plans.length,antes);await page.click('#perfilCancelarSeleccion');assert.equal(await page.locator('#perfilSeleccionSinPreparar').isVisible(),false);assert.equal(await page.locator('#perfilPrepararSeleccion').isVisible(),false);
    });
    await test('ux-vista-asignados-casilla-sin-cambio-y-retiro-explicito',async()=>{
      assert.equal(await page.locator('#perfilVistaActivo').getAttribute('aria-pressed'),'true');assert.equal(await page.locator('#perfilListaPermisos tbody tr').count(),17);
      await page.locator('[data-permiso=ADM_UX_000]').check();await pending(0);await page.click('#perfilPrepararSeleccion');await idle();await pending(1);assert.equal(await page.locator('#perfilSeleccionSinPreparar').isVisible(),false);assert.match(await page.locator('[data-codigo=ADM_UX_000]').textContent(),/Quitar pendiente/);
    });
    await test('seleccion-mixta-agregar-reactivar-no-omite-ni-pierde-cambio-previo',async()=>{
      for(const [vista,accion]of [['ausente','Agregar seleccionados'],['inactivo','Reactivar seleccionados']]){
        await tab(vista);const checkbox=page.locator('[data-permiso]:enabled').first();await checkbox.check();await pending(1);const antes=plans.length;
        for(const boton of ['#perfilRevisarPropuesta','#perfilPreparar']){await page.click(boton);await idle();assert.match(await page.locator('#perfilError').textContent(),new RegExp('Hay 1 permiso seleccionado sin preparar.*'+accion,'s'));await pending(1);}
        assert.equal(plans.length,antes);await checkbox.uncheck();assert.equal(await page.locator('#perfilSeleccionSinPreparar').isVisible(),false);
      }await tab('activo');
    });
    await test('ux-pagina-busqueda-y-modulo-conservan-cambios-sin-descargar-todo',async()=>{
      const antes=queries.length;await tab('ausente');assert.equal(queries.length,antes+1);assert.equal(queries.at(-1).pageSize,25);assert.equal(await page.locator('#perfilListaPermisos tbody tr').count(),25);
      await page.click('#perfilSiguiente');await idle();assert.equal(queries.at(-1).page,2);await pending(1);
      await search('ADM_UX_150');assert.equal(await page.locator('#perfilListaPermisos tbody tr').count(),1);await page.selectOption('#perfilModulo','OCR');await idle();await page.locator('[data-permiso=ADM_UX_150]').check();await page.click('#perfilAccionLote');await idle();await pending(2);
      await page.click('#perfilLimpiarFiltros');await idle();await tab('inactivo');await page.locator('[data-permiso=ADM_UX_017]').check();await page.click('#perfilAccionLote');await idle();await pending(3);
    });
    await test('ux-pendientes-estado-propuesto-y-deshacer-individual',async()=>{
      await tab('pendientes');assert.equal(await page.locator('#perfilListaPermisos tbody tr').count(),3);assert.match(await page.locator('[data-codigo=ADM_UX_017]').textContent(),/Retirado.*Reactivar pendiente/s);
      await page.getByRole('button',{name:'Deshacer ADM_UX_150',exact:true}).click();await pending(2);assert.equal(await page.locator('#perfilListaPermisos tbody tr').count(),2);
    });
    await test('ux-descarte-de-perfil-operacion-y-conexion-se-puede-cancelar',async()=>{
      for(const [selector,value,expected]of [['#perfilSeleccionado','QA_OTRO','QA_UX'],['#perfilOperacion','crear','mantener'],['#perfilConexion','b','a']]){
        page.once('dialog',d=>d.dismiss());await page.selectOption(selector,value);assert.equal(await page.locator(selector).inputValue(),expected);await pending(2);
      }
    });
    await test('ux-revision-compartida-reactivacion-y-paquete-existente',async()=>{
      await page.fill('#perfilResponsable','101');await page.fill('#perfilMotivo','Prueba UX por lotes');await page.click('#perfilRevisarPropuesta');await page.locator('#perfilRevision').waitFor({state:'visible'});assert.match(await page.locator('#perfilDiff').textContent(),/Quitar.*ADM_UX_000/s);assert.equal(await page.locator('#perfilConfirmarReactivarLabel').isVisible(),true);await page.check('#perfilConfirmarRevision');await page.check('#perfilConfirmarReactivar');await page.click('#perfilExportar');await page.locator('#perfilPaquete').waitFor({state:'visible'});assert.equal(await page.locator('#perfilArchivos a').count(),6);await page.click('#perfilVolver');
    });
    await test('ux-lote-no-incluye-otras-paginas-ni-catalogo-inactivo',async()=>{
      page.once('dialog',d=>d.accept());await page.click('#perfilConsultar');await idle();await page.selectOption('#perfilSeleccionado','QA_UX');await idle();await tab('ausente');await search('ADM_UX_159');assert.equal(await page.locator('[data-permiso=ADM_UX_159]').isDisabled(),true);assert.equal(await page.locator('#perfilSeleccionarPagina').isDisabled(),true);await search('ADM_UX_');await page.check('#perfilSeleccionarPagina');assert.match(await page.locator('#perfilCantidadSeleccionados').textContent(),/^25 seleccionados/);await pending(0);await page.click('#perfilAccionLote');await idle();await pending(25);
      for(let i=0;i<3;i++){await page.click('#perfilSiguiente');await idle();await page.check('#perfilSeleccionarPagina');await page.click('#perfilAccionLote');await idle();}await pending(100);
      await page.click('#perfilSiguiente');await idle();await page.check('#perfilSeleccionarPagina');await page.click('#perfilAccionLote');await idle();await page.locator('#perfilError').waitFor({state:'visible'});assert.match(await page.locator('#perfilError').textContent(),/No se agregó ningún cambio/);await pending(100);
    });
    await test('ux-teclado-cabecera-persistente-y-ancho320',async()=>{
      await page.focus('#perfilFiltro');await page.keyboard.press('Tab');assert.equal(await page.evaluate(()=>document.activeElement.id),'perfilModulo');
      await page.locator('#perfilListaPermisos tbody tr').last().scrollIntoViewIfNeeded();const box=await page.locator('.perfil-cabecera').boundingBox();assert.ok(box.y>=-1&&box.y<30);await page.screenshot({path:path.join(docs,'evidencias/ux-escritorio.png'),fullPage:false});
      await page.setViewportSize({width:320,height:850});assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));await page.screenshot({path:path.join(docs,'evidencias/ux-320.png'),fullPage:true});assert.deepEqual(errors,[]);
    });
  }finally{await browser.close();}
}
