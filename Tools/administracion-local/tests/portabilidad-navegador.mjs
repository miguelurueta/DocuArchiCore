import {spawn} from 'node:child_process';
import {createRequire} from 'node:module';
import fs from 'node:fs';
import path from 'node:path';
import net from 'node:net';
import assert from 'node:assert/strict';

export async function probarPlantillasNavegador({herramienta,configPath,entorno,salida,evidencia}){
  const {chromium}=createRequire(import.meta.url)(process.env.ASISTENTE_QA_PLAYWRIGHT);
  const puerto=await new Promise(resolve=>{const s=net.createServer();s.listen(0,'127.0.0.1',()=>{const p=s.address().port;s.close(()=>resolve(p));});});
  const url='http://127.0.0.1:'+puerto;
  const servidor=spawn('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(herramienta,'iniciar-asistente.ps1'),'-Configuracion',configPath,'-Puerto',String(puerto),'-Salida',path.join(salida,'portable-ui-'+Date.now())],{env:entorno,windowsHide:true});
  let texto='',browser;servidor.stdout.on('data',d=>texto+=d);servidor.stderr.on('data',d=>texto+=d);
  try{
    let secreto;for(let i=0;i<100;i++){secreto=texto.match(/#([a-f0-9]{64})/)?.[1];if(secreto)break;if(servidor.exitCode!==null)throw new Error('No inicio el servidor QA portable.');await new Promise(r=>setTimeout(r,100));}assert.ok(secreto);
    browser=await chromium.launch({headless:true,...(process.env.ASISTENTE_QA_CHROME?{executablePath:process.env.ASISTENTE_QA_CHROME}:{})});
    const page=await browser.newPage({viewport:{width:1280,height:900}}),errors=[];page.on('pageerror',e=>errors.push(e.message));
    await page.goto(url+'/#'+secreto);await page.getByRole('status').filter({hasText:'Sesión local iniciada'}).waitFor();
    assert.equal(await page.locator('#modoAsistente').inputValue(),'plantillas');await page.locator('#portableResumen').filter({hasText:'2 opciones'}).waitFor();
    assert.equal(await page.locator('#flujoLocal').isVisible(),false);
    await page.locator('#portableDescargar').focus();const [download]=await Promise.all([page.waitForEvent('download'),page.keyboard.press('Enter')]);assert.equal(download.suggestedFilename(),'ADMIN_OCR_ALMACENAMIENTO.json');const definition=JSON.parse(fs.readFileSync(await download.path(),'utf8'));assert.equal(definition.perfiles.length,0);assert.ok(!JSON.stringify(definition).includes('usuarioGestionId'));
    await page.locator('#portableArchivo').setInputFiles({name:'duplicado.json',mimeType:'application/json',buffer:Buffer.from('{"a":1,"A":2}')});await page.locator('#portableError').waitFor({state:'visible'});
    await page.selectOption('#portableCatalogo','nuevo');await page.click('#portableCargar');await page.locator('#portableResumen').filter({hasText:'0 opciones'}).waitFor();
    const name='Opcion QA <img src=x onerror=alert(1)>';
    await page.fill('#portableNombre',name);await page.fill('#portableCodigo','ADM-UI-PORTABLE-01');await page.fill('#portableRuta','/dashboard/administrador/ui-portable');await page.fill('#portablePermiso','ADM_UI_PORTABLE_CONSULTA');await page.click('#portableAgregar');await page.locator('#portableResumen').filter({hasText:'1 opciones'}).waitFor();assert.equal(await page.locator('#flujoPortable img').count(),0);
    await page.click('#portableContinuar');await page.locator('#portableDestino').waitFor({state:'visible'});assert.equal(await page.locator('[data-reserva-codigo]').count(),0);
    await page.selectOption('#portableConexion','deployment');await page.locator('#portableBase').filter({hasText:'Configuración sin asignación'}).waitFor();assert.equal(await page.locator('#portablePrueba').isVisible(),false);
    await page.selectOption('#portableConexion','fixture');await page.locator('#portablePrueba').waitFor({state:'visible'});assert.equal(await page.isChecked('#portableAsignar'),false);
    await page.fill('#portableOperador','200');await page.fill('#portableMotivo','QA navegador portable');await page.click('#portablePlanificar');await page.locator('#portableRevision').waitFor({state:'visible'});assert.equal(await page.isDisabled('#portableExportar'),true);assert.match(await page.locator('#portableEstado').textContent(),/Propuesta para revisión/);assert.match(await page.locator('#portableEstado').textContent(),/no-solicitada/);assert.ok((await page.locator('#portableArbol').textContent()).includes(name));assert.equal(await page.locator('#flujoPortable img').count(),0);
    await page.check('#portableConfirmarRevision');await page.click('#portableExportar');await page.locator('#portablePaquete').waitFor({state:'visible'});assert.equal(await page.locator('#portableArchivos a').count(),6);
    await page.getByRole('button',{name:'Ver 02-ensayo.sql',exact:true}).click();await page.locator('#portableContenido').filter({hasText:'ROLLBACK'}).waitFor();assert.ok(!(await page.locator('#portableContenido').textContent()).includes('INSERT INTO adm_usuario_perfil'));
    await page.click('#portableVerificar');await page.locator('#portableVerificacion').filter({hasText:'pendiente'}).waitFor();
    await page.setViewportSize({width:320,height:740});assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=321));await page.screenshot({path:path.join(evidencia,'plantillas-320px.png'),fullPage:true});
    await page.click('#portableNuevo');await page.locator('#portableDefinicion').waitFor({state:'visible'});assert.equal(await page.locator('#flujoPortable img').count(),0);assert.deepEqual(errors,[]);
    await page.setViewportSize({width:1280,height:900});await page.screenshot({path:path.join(evidencia,'plantillas-escritorio.png'),fullPage:true});
  }finally{if(browser)await browser.close();servidor.kill();}
}
