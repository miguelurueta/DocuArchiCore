// UI/HTTP reales con snapshot de prueba: sin conexion DB ni ejecucion SQL.
import fs from 'node:fs';import path from 'node:path';import net from 'node:net';import assert from 'node:assert/strict';
import {spawn} from 'node:child_process';import {createRequire} from 'node:module';import {fileURLToPath,pathToFileURL} from 'node:url';
const tests=path.dirname(fileURLToPath(import.meta.url)),root=path.resolve(tests,'../../..'),evidence=process.env.ASISTENTE_QA_EVIDENCIA||path.join(root,'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-ayuda-visible-perfiles/evidencias');fs.mkdirSync(evidence,{recursive:true});
const {chromium}=createRequire(import.meta.url)(process.env.ASISTENTE_QA_PLAYWRIGHT||'D:/imagenesda/React/DocuArchiCore.react/node_modules/playwright');
const port=await new Promise(resolve=>{const s=net.createServer();s.listen(0,'127.0.0.1',()=>{const p=s.address().port;s.close(()=>resolve(p));});}),url='http://127.0.0.1:'+port;
const server=spawn('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(tests,'servidor-bloqueo-sql.ps1'),'-Puerto',String(port),'-Salida',path.join(root,'.tmp','ayuda-perfiles-'+port)],{windowsHide:true,env:{...process.env,ASPNETCORE_ENVIRONMENT:'Production'}});
let output='',browser;server.stdout.on('data',d=>output+=d);server.stderr.on('data',d=>output+=d);const pause=ms=>new Promise(r=>setTimeout(r,ms)),cases=[];
async function test(nombre,run){await run();cases.push({nombre,resultado:'passed'});console.log('PASS '+nombre);}
try{
  let secret;for(let i=0;i<100;i++){secret=output.match(/#([a-f0-9]{64})/)?.[1];if(secret)break;if(server.exitCode!==null)throw Error('No inicio harness');await pause(100);}assert.ok(secret);
  browser=await chromium.launch({headless:true,executablePath:process.env.ASISTENTE_QA_CHROME||'C:/Users/maum_/AppData/Local/ms-playwright/chromium-1234/chrome-win64/chrome.exe'});
  const page=await browser.newPage({viewport:{width:1200,height:900}}),errors=[];page.on('pageerror',e=>errors.push(e.message));
  await page.goto(url+'/#'+secret);await page.getByRole('status').filter({hasText:'Sesión local iniciada'}).waitFor();await page.locator('#portableResumen').filter({hasText:'2 opciones'}).waitFor();
  await test('cobertura-de-campos-ayuda-visible-y-descripcion-accesible',async()=>{
    const missing=await page.locator('#flujoPortable input,#flujoPortable select,#flujoPortable textarea,#modoAsistente').evaluateAll(controls=>controls.filter(c=>{const h=document.getElementById('guia-'+c.id);return !h||!(c.getAttribute('aria-describedby')||'').split(/\s+/).includes(h.id)||h.closest('details.rbac-ayuda');}).map(c=>c.id));assert.deepEqual(missing,[]);
    assert.equal(await page.locator('#guia-portableCatalogo').isVisible(),true);assert.equal(await page.locator('#guia-portableArchivo').isVisible(),true);
    await page.locator('#portablePerfilCodigo').evaluate(e=>e.closest('details').open=true);
    await page.selectOption('#portablePerfilModo','definir');await page.waitForFunction(()=>!document.getElementById('portablePerfilCodigo').disabled);
    assert.equal(await page.locator('#guia-portablePerfilCodigo').isVisible(),true);assert.match(await page.locator('#guia-portablePerfilNombre').textContent(),/no lo asigna a personas/);
  });
  await test('perfil-ocr-se-construye-y-ayuda-contextual-conserva-respuestas',async()=>{
    await page.fill('#portablePerfilCodigo','ADMIN_OCR_CONSULTA');await page.fill('#portablePerfilNombre','Consulta de OCR de almacenamiento');
    await page.locator('#portablePerfilCodigo').focus();await page.keyboard.press('Tab');assert.equal(await page.locator('#guia-portablePerfilCodigo a').evaluate(e=>e===document.activeElement),true);
    const [manual]=await Promise.all([page.waitForEvent('popup'),page.locator('#guia-portablePerfilCodigo a').click()]);await manual.waitForLoadState();assert.ok(manual.url().endsWith('#campo-portablePerfilCodigo'));assert.equal(await manual.locator('#campo-portablePerfilCodigo').isVisible(),true);await manual.close();
    assert.equal(await page.inputValue('#portablePerfilCodigo'),'ADMIN_OCR_CONSULTA');assert.equal(await page.inputValue('#portablePerfilNombre'),'Consulta de OCR de almacenamiento');
    await page.click('#portableAgregarPerfil');await page.locator('#portableResumen').filter({hasText:'1 perfiles'}).waitFor();const definition=JSON.parse(await page.inputValue('#portableJson'));
    assert.equal(definition.perfiles[0].codigo,'ADMIN_OCR_CONSULTA');assert.deepEqual(definition.perfiles[0].permisos.sort(),['ADM_MENU_VER','ADM_OCR_ALMACENAMIENTO_CONSULTA'].sort());
  });
  await test('ayuda-conservada-al-validar-campo-y-cambio-de-modo-perfil',async()=>{
    await page.selectOption('#portablePerfilModo','requerir');assert.equal(await page.isDisabled('#portablePerfilNombre'),true);assert.equal(await page.locator('#guia-portablePerfilNombre').isVisible(),true);
    await page.selectOption('#portablePerfilModo','definir');await page.fill('#portablePerfilCodigo','');await page.click('#portableAgregarPerfil');await page.locator('#portablePerfilCodigo-error').waitFor();
    const descriptions=await page.locator('#portablePerfilCodigo').getAttribute('aria-describedby');assert.ok(descriptions.includes('guia-portablePerfilCodigo'));assert.ok(descriptions.includes('portablePerfilCodigo-error'));
    await page.fill('#portablePerfilCodigo','ADMIN_OCR_CONSULTA');assert.ok((await page.locator('#portablePerfilCodigo').getAttribute('aria-describedby')).includes('guia-portablePerfilCodigo'));
    await page.setViewportSize({width:320,height:850});assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));await page.screenshot({path:path.join(evidence,'perfil-ayuda-320.png'),fullPage:true});
    await page.setViewportSize({width:1200,height:900});await page.emulateMedia({colorScheme:'dark'});await page.screenshot({path:path.join(evidence,'perfil-ayuda-oscuro.png'),fullPage:true});await page.emulateMedia({colorScheme:'light'});
  });
  await test('destino-revision-y-paquete-seis-archivos-con-perfil-sin-personas',async()=>{
    await page.click('#portableContinuar');await page.waitForFunction(()=>!document.getElementById('portablePlanificar').disabled);assert.equal(await page.locator('#portablePrueba').isVisible(),false);
    assert.equal(await page.locator('#guia-portableOperador').isVisible(),true);await page.fill('#portableOperador','101');await page.fill('#portableMotivo','Preparar perfil OCR de consulta con ayuda visible');await page.click('#portablePlanificar');await page.locator('#portableRevision').waitFor({state:'visible'});
    assert.equal(await page.isDisabled('#portableExportar'),true);assert.equal(await page.locator('#guia-portableConfirmarRevision').isVisible(),true);assert.equal(await page.locator('#guia-portableConfirmarImpacto').isVisible(),false);assert.equal(await page.locator('#guia-portableConfirmarReactivar').isVisible(),false);await page.check('#portableConfirmarRevision');await page.click('#portableExportar');await page.locator('#portablePaquete').waitFor({state:'visible'});
    assert.equal(await page.locator('#portableArchivos a').count(),6);await page.getByRole('button',{name:'Ver 02-ensayo.sql',exact:true}).click();await page.locator('#portableContenido').filter({hasText:'ROLLBACK'}).waitFor();const sql=await page.locator('#portableContenido').innerText();assert.match(sql,/INSERT INTO adm_perfil \(/);assert.match(sql,/ADMIN_OCR_CONSULTA/);assert.ok(!sql.includes('INSERT INTO adm_usuario_perfil'));assert.match(sql,/ROLLBACK;\s*$/);
    await page.getByRole('button',{name:'Ver 02-aplicacion.sql',exact:true}).click();await page.waitForFunction(()=>document.getElementById('portableContenido').textContent.trim().endsWith('COMMIT;'));assert.match(await page.locator('#portablePaquete .rbac-help').textContent(),/Ensayo:.*revierte.*Aplicación definitiva:.*guarda/s);
    const [aplicacion]=await Promise.all([page.waitForEvent('download'),page.getByRole('link',{name:'Descargar 02-aplicacion.sql',exact:true}).click()]);assert.equal(aplicacion.suggestedFilename(),'02-aplicacion.sql');assert.match(fs.readFileSync(await aplicacion.path(),'utf8'),/COMMIT;\s*$/);
  });
  await test('manual-http-sin-sesion-csp-y-metodo-exacto',async()=>{
    const response=await fetch(url+'/ayuda-perfiles.html');assert.equal(response.status,200);assert.match(response.headers.get('content-type'),/text\/html/);assert.match(response.headers.get('content-security-policy'),/default-src 'none'/);assert.match(await response.text(),/Construir un menú y un perfil/);
    const script=await fetch(url+'/ayuda-campos.js');assert.equal(script.status,200);assert.match(script.headers.get('content-type'),/javascript/);
    for(const route of ['/ayuda-perfiles.html','/ayuda-campos.js']){const r=await fetch(url+route,{method:'POST',headers:{Origin:url}});assert.equal(r.status,405);assert.match((await r.json()).errors[0].Code,/METHOD_NOT_ALLOWED/);}
  });
  await test('manual-local-sin-red-con-indice-movil-oscuro-e-impresion',async()=>{
    const context=await browser.newContext({offline:true,viewport:{width:320,height:850}}),manual=await context.newPage(),external=[];manual.on('pageerror',e=>errors.push(e.message));manual.on('request',r=>{if(/^https?:/.test(r.url()))external.push(r.url());});
    await manual.goto(pathToFileURL(path.join(root,'Tools/administracion-local/ayuda-perfiles.html')).href);assert.equal(await manual.locator('#manualCampos article').count(),33);assert.equal(await manual.locator('#manualArchivos tr').count(),6);assert.deepEqual(external,[]);
    await manual.getByRole('link',{name:'Campos del perfil',exact:true}).click();assert.match(manual.url(),/#etapa-2$/);assert.ok(await manual.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));await manual.screenshot({path:path.join(evidence,'manual-local-320.png'),fullPage:true});
    await manual.setViewportSize({width:1200,height:900});await manual.emulateMedia({colorScheme:'dark'});await manual.screenshot({path:path.join(evidence,'manual-local-oscuro.png'),fullPage:true});
    await manual.emulateMedia({media:'print'});assert.equal(await manual.locator('#imprimirManual').isVisible(),false);assert.equal(await manual.locator('#campo-portablePerfilCodigo').isVisible(),true);await context.close();assert.deepEqual(errors,[]);
  });
  fs.writeFileSync(path.join(evidence,'aceptacion-ayuda.json'),JSON.stringify({resultado:'passed',fechaUtc:new Date().toISOString(),ambiente:'Production',alcance:'Ayuda en UI/HTTP real con snapshot sintetico. Manual file offline y recursos locales. Sin conexiones DB ni SQL ejecutado.',casos:cases},null,2)+'\n');console.log('Ayuda perfiles: '+cases.length+' PASS');
}finally{if(browser)await browser.close();server.kill();}
