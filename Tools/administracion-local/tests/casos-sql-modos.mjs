import fs from 'node:fs';import path from 'node:path';import crypto from 'node:crypto';import assert from 'node:assert/strict';import {createRequire} from 'node:module';
export async function ejecutarCasosModosSql({ok,request,sql,test,plan,create,exportPlan,file,verify,url,cookie,docs,out}){
  const p=await plan(create('QA_SQL_MODOS',[{permisoCodigo:'ADM_CTX_HIST_CONFIG',accion:'agregar',estadoEsperado:'ausente'}]));
  const otro=await plan(create('QA_SQL_OTRO')),pkg=await exportPlan(p),otroPkg=await exportPlan(otro);
  const pre=(await file(pkg,'prevalidacion')).text,ensayo=(await file(pkg,'ensayo')).text,app=(await file(pkg,'aplicacion')).text;
  const estado=()=>sql("SELECT COUNT(*) FROM adm_perfil WHERE codigo='QA_SQL_MODOS'; SELECT COUNT(*) FROM adm_rbac_evento WHERE perfil_codigo='QA_SQL_MODOS';");
  await test('modos-seis-archivos-manifiesto-v3-y-dml-identico',async()=>{
    assert.equal(pkg.files.length,6);assert.deepEqual(pkg.files.map(f=>f.fileId),['prevalidacion','resumen','ensayo','aplicacion','verificacion','manifiesto']);
    assert.match(ensayo,/ROLLBACK;\s*$/);assert.match(app,/COMMIT;\s*$/);assert.match(app,/APLICACION DEFINITIVA/);
    const cuerpo=s=>s.split(/\r?\n/).filter(l=>!l.startsWith('--')).join('\n').replace(/(?:ROLLBACK|COMMIT);\s*$/,'');assert.equal(cuerpo(ensayo),cuerpo(app));
    const manifest=JSON.parse((await file(pkg,'manifiesto')).text);assert.equal(manifest.templateVersion,4);assert.equal(manifest.files.length,5);
    for(const f of manifest.files){const r=await file(pkg,f.fileId);assert.equal(r.status,200);assert.equal(crypto.createHash('sha256').update(r.text).digest('hex'),f.sha256);assert.equal(Buffer.byteLength(r.text),f.bytes);}
    assert.equal((await exportPlan(p)).packageId,pkg.packageId);const report=(await file(pkg,'resumen')).text;assert.ok(report.includes('02-aplicacion.sql'));assert.ok(!report.includes('preparar una copia de 02 con COMMIT'));
  });
  await test('modos-ensayo-autonomo-sin00-o-tras-diagnostico-de-otro-plan',async()=>{
    assert.equal(estado(),'0\n0');assert.match(sql(ensayo),/^1(?:\r?\n|$)/);assert.equal(estado(),'0\n0');
    const otraPre=(await file(otroPkg,'prevalidacion')).text;assert.match(sql(otraPre),/^1(?:\r?\n|$)/);assert.match(sql(ensayo),/^1(?:\r?\n|$)/);assert.equal(estado(),'0\n0');
  });
  await test('modos-ensayo-revierte-y-puede-repetirse-sin00',async()=>{
    assert.match(sql(ensayo),/^1(?:\r?\n|$)/);assert.equal(estado(),'0\n0');
    assert.match(sql(ensayo),/^1(?:\r?\n|$)/);assert.equal(estado(),'0\n0');assert.equal((await verify(p)).estado,'pendiente');
  });
  await test('modos-aplicacion-autonoma-commit-y-replay-no-duplica-auditoria',async()=>{
    assert.match(sql(app),/^1(?:\r?\n|$)/);assert.equal(estado(),'1\n1');assert.equal((await verify(p)).estado,'coincidente');
    sql(app);assert.equal(estado(),'1\n1');
  });
  await test('modos-descarga-autenticada-y-hash-con-errores-seguros-correlacionados',async()=>{
    const route='/local/paquetes/'+pkg.packageId+'/archivos/aplicacion',r=await request(route);assert.equal(r.status,200);assert.equal(r.headers.get('content-disposition'),'attachment; filename="02-aplicacion.sql"');assert.ok(r.headers.get('x-request-id'));assert.match(r.text,/COMMIT;\s*$/);
    assert.equal((await request(route,undefined,{Cookie:''})).status,401);assert.equal((await request(route,undefined,{Origin:'http://sitio-no-admitido.test'})).status,403);assert.equal((await request(route,{})).status,405);assert.equal((await request(route.replace(pkg.packageId,'f'.repeat(32)))).status,404);
    const disk=path.join(out,'paquetes',pkg.packageId,'02-aplicacion.sql'),bytes=fs.readFileSync(disk);try{fs.appendFileSync(disk,'\n-- QA hash alterado');const bad=await request(route);assert.equal(bad.status,409);assert.equal(bad.headers.get('x-request-id'),bad.body.meta.RequestId);assert.ok(!bad.text.includes(out));}finally{fs.writeFileSync(disk,bytes);}
  });
  await test('modos-navegador-perfiles-elige-y-descarga-aplicacion-definitiva',async()=>{
    const {chromium}=createRequire(import.meta.url)(process.env.ASISTENTE_QA_PLAYWRIGHT||'D:/imagenesda/React/DocuArchiCore.react/node_modules/playwright');const browser=await chromium.launch({headless:true,executablePath:process.env.ASISTENTE_QA_CHROME||'C:/Users/maum_/AppData/Local/ms-playwright/chromium-1234/chrome-win64/chrome.exe'});
    try{const context=await browser.newContext({viewport:{width:1200,height:900}}),[name,value]=cookie.split('=');await context.addCookies([{name,value,url}]);const page=await context.newPage();await page.goto(url);await page.getByRole('status').filter({hasText:'Sesión local iniciada'}).waitFor();await page.selectOption('#modoAsistente','perfiles');await page.click('#perfilConsultar');await page.waitForFunction(()=>!document.getElementById('perfilConsultar').disabled);await page.fill('#perfilCodigoNuevo','QA_UI_SQL_MODOS');await page.fill('#perfilNombreNuevo','Perfil dos alternativas');await page.fill('#perfilResponsable','101');await page.fill('#perfilMotivo','QA elegir SQL definitivo');await page.click('#perfilPreparar');await page.locator('#perfilRevision').waitFor({state:'visible'});await page.check('#perfilConfirmarRevision');await page.click('#perfilExportar');await page.locator('#perfilPaquete').waitFor({state:'visible'});
      const texto=await page.locator('#perfilPaquete').textContent();assert.match(texto,/Cada SQL es autónomo/);assert.match(texto,/no requiere ejecutar ni repetir 00/);assert.equal(await page.locator('#perfilArchivos a').count(),6);await page.getByRole('button',{name:'Ver 02-aplicacion.sql',exact:true}).click();await page.locator('#perfilContenidoArchivo').filter({hasText:'COMMIT;'}).waitFor();
      const [download]=await Promise.all([page.waitForEvent('download'),page.getByRole('link',{name:'Descargar 02-aplicacion.sql',exact:true}).click()]);assert.equal(download.suggestedFilename(),'02-aplicacion.sql');assert.match(fs.readFileSync(await download.path(),'utf8'),/COMMIT;\s*$/);await page.screenshot({path:path.join(docs,'evidencias/eleccion-sql.png'),fullPage:true});
    }finally{await browser.close();}
  });
}
