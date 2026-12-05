import {spawn} from 'node:child_process';
import fs from 'node:fs';
import {createRequire} from 'node:module';
import path from 'node:path';
import net from 'node:net';
import assert from 'node:assert/strict';

export async function probarNavegador({herramienta,configPath,entorno,salida,evidencia,provocarConflicto}) {
 const {chromium}=createRequire(import.meta.url)(process.env.ASISTENTE_QA_PLAYWRIGHT);
 const puerto=await new Promise(r=>{const s=net.createServer();s.listen(0,'127.0.0.1',()=>{const p=s.address().port;s.close(()=>r(p));});});
 const url='http://127.0.0.1:'+puerto;
 const servidor=spawn('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(herramienta,'iniciar-asistente.ps1'),'-Configuracion',configPath,'-Puerto',String(puerto),'-Salida',path.join(salida,'navegador-'+Date.now())],{env:entorno,windowsHide:true});
 let texto='',browser;servidor.stdout.on('data',d=>texto+=d);servidor.stderr.on('data',d=>texto+=d);
 try {
  let secreto;for(let i=0;i<100;i++){secreto=texto.match(/#([a-f0-9]{64})/)?.[1];if(secreto)break;if(servidor.exitCode!==null)throw new Error(texto);await new Promise(r=>setTimeout(r,100));}assert.ok(secreto);
  browser=await chromium.launch({headless:true,...(process.env.ASISTENTE_QA_CHROME?{executablePath:process.env.ASISTENTE_QA_CHROME}:{})});
  const page=await browser.newPage({viewport:{width:1280,height:900},colorScheme:'light'}),errores=[];let exportaciones=0;
  page.on('pageerror',e=>errores.push(e.message));page.on('request',r=>{if(r.url().endsWith('/local/paquetes')&&r.method()==='POST')exportaciones++;});
  await page.goto(url+'/#'+secreto);await page.selectOption('#modoAsistente','local');await page.getByRole('status').filter({hasText:'Sesión local iniciada'}).waitFor();
  assert.equal(new URL(page.url()).hash,'');assert.equal(await page.evaluate(()=>localStorage.length+sessionStorage.length),0);
  assert.equal(await page.locator('[data-paso]:visible').count(),1);assert.match(await page.locator('#tituloPaso').textContent(),/¿Qué conexión utilizará/);
  assert.match(await page.locator('#detalleConexion').textContent(),/127.0.0.1/);assert.match(await page.locator('#detalleConexion').textContent(),/fixture/);
  assert.equal(await page.locator('.rbac-terminal').evaluate(e=>getComputedStyle(e).fontFamily.includes('monospace')),true);
  assert.equal(await page.locator('.rbac-workspace').evaluate(e=>getComputedStyle(e).gridTemplateColumns.split(' ')[0]),'145px');
  await page.screenshot({path:path.join(evidencia,'interfaz-maqueta-escritorio.png'),fullPage:true});
  await page.setViewportSize({width:320,height:900});assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
  await page.locator('#conexion').focus();await page.keyboard.press('Tab');assert.equal(await page.locator('#ayuda-conexion summary').evaluate(e=>e===document.activeElement),true);
  await page.keyboard.press('Enter');assert.equal(await page.locator('#ayuda-conexion').getAttribute('open'),'');await page.keyboard.press('Enter');
  await page.screenshot({path:path.join(evidencia,'interfaz-maqueta-320.png'),fullPage:true});

  async function siguiente(){const anterior=await page.locator('#formulario [data-paso]:visible').getAttribute('data-paso');await page.locator('#preparar:visible,#continuar:visible').click();await page.waitForFunction(clave=>!document.getElementById('revision').hidden||!document.getElementById('error').hidden||document.querySelector('#formulario [data-paso]:not([hidden])')?.dataset.paso!==clave,anterior);assert.equal(await page.locator('#error').isVisible(),false,await page.locator('#error').textContent());}
  async function paso(clave){await page.locator(`[data-clave-paso="${clave}"]`).click();await page.locator(`[data-paso="${clave}"]`).waitFor({state:'visible'});}
  async function recorrer(flujo,usuario=100){
   for(let i=0;i<22;i++){
    if(await page.locator('#revision').isVisible())return;
    const clave=await page.locator('#formulario [data-paso]:visible').getAttribute('data-paso');
    switch(clave){
     case 'operacion':await page.locator('#recorrido').selectOption(flujo);break;
     case 'responsable':await page.locator('#loginOperador').fill('QA.OPERADOR');await page.locator('#buscarOperador').click();await page.waitForFunction(()=>document.getElementById('operador').value==='200');break;
     case 'menu':await page.locator('#nombreMenu').fill('<img src=x onerror=alert(1)>');await page.locator('#valueNode').fill('ADM-QA-UI-01');break;
     case 'ubicacion':await page.locator('#padre').selectOption('ADM-PR-00');assert.match(await page.locator('#ubicacionVista').textContent(),/Administrador/);assert.equal(await page.locator('#ubicacionVista img').count(),0);break;
     case 'ruta':await page.locator('#ruta').fill('/dashboard/administrador/qa-ui');break;
     case 'permiso':await page.locator('#origenPermiso').selectOption('existente');await page.locator('#permiso').fill('ADM_MENU_VER');break;
     case 'perfil':if(flujo==='nuevo-menu')await page.locator('#origenPerfil').selectOption('existente');await page.locator('#perfil').fill(flujo==='verificar'?'QA_ADMIN':'COMPARTIDO');break;
     case 'usuario':if(usuario===100){await page.locator('#login').fill('QA.USUARIO');await page.locator('#buscar').click();await page.waitForFunction(()=>document.getElementById('usuario').value==='100');}else await page.locator('#usuario').fill(String(usuario));break;
     case 'motivo':await page.locator('#motivo').fill('Navegador QA');break;
     case 'reactivacion':assert.equal(usuario,101);assert.equal(await page.locator('#reactivar').isChecked(),false);break;
    }
    await siguiente();
   }
   throw new Error('El asistente no llego a la revision');
  }
  await siguiente();await siguiente();
  await page.locator('#continuar').click();await page.locator('#error').waitFor({state:'visible'});
  assert.equal(await page.locator('[data-paso="responsable"]').isVisible(),true);
  await recorrer('nuevo-menu');
  assert.match(await page.locator('#resumen').textContent(),/revisable/);assert.equal(await page.locator('#revision img').count(),0);
  await paso('menu');assert.equal(await page.locator('#nombreMenu').inputValue(),'<img src=x onerror=alert(1)>');
  await page.locator('#tipo').selectOption('contenedor');assert.equal(await page.locator('[data-clave-paso="ruta"]').count(),0);
  await page.locator('#tipo').selectOption('pantalla');assert.equal(await page.locator('#ruta').inputValue(),'/dashboard/administrador/qa-ui');
  await paso('motivo');await siguiente();
  await page.locator('[data-confirmacion]').evaluateAll(es=>es.forEach(e=>e.click()));
  const antes=exportaciones;await page.locator('#exportar').evaluate(e=>{e.click();e.click();});
  await page.locator('#paquete').waitFor({state:'visible'});await page.locator('#descargarArchivo').filter({hasText:'01-resumen.html'}).waitFor();
  assert.equal(exportaciones,antes+1);assert.equal(await page.locator('#archivos button').count(),6);
  await page.locator('[data-archivo="ensayo"]').click();await page.waitForFunction(()=>document.getElementById('vistaArchivo').textContent.trim().endsWith('ROLLBACK;'));
  assert.match(await page.locator('#descargarArchivo').getAttribute('href'),/\/archivos\/ensayo$/);assert.equal(await page.locator('#paquete img').count(),0);
  await page.locator('[data-archivo="aplicacion"]').click();await page.waitForFunction(()=>document.getElementById('vistaArchivo').textContent.trim().endsWith('COMMIT;'));
  assert.match(await page.locator('[data-archivo="aplicacion"]').textContent(),/Aplicación definitiva.*guarda/);
  const [definitivo]=await Promise.all([page.waitForEvent('download'),page.locator('#descargarArchivo').click()]);assert.equal(definitivo.suggestedFilename(),'02-aplicacion.sql');assert.match(fs.readFileSync(await definitivo.path(),'utf8'),/COMMIT;\s*$/);
  await page.locator('#volverResumen').click();await page.locator('#editar').click();await paso('menu');await page.locator('#nombreMenu').fill('Cambio conservado');
  assert.equal(await page.locator('#perfil').inputValue(),'COMPARTIDO');assert.equal(await page.locator('#revision').isVisible(),false);
  await paso('motivo');await siguiente();provocarConflicto();await page.locator('[data-confirmacion]').evaluateAll(es=>es.forEach(e=>e.click()));await page.locator('#exportar').click();await page.locator('#error').waitFor({state:'visible'});
  assert.match(await page.locator('#error').textContent(),/Solicitud [a-f0-9]{32}/);assert.equal(await page.locator('#nombreMenu').inputValue(),'Cambio conservado');assert.equal(await page.locator('#revision').isVisible(),false);
  await paso('operacion');await recorrer('ocr-completo');await page.locator('[data-confirmacion]').evaluateAll(es=>es.forEach(e=>e.click()));await page.locator('#exportar').click();await page.locator('#paquete').waitFor({state:'visible'});await page.locator('#cambiarRespuestas').click();
  await recorrer('asignar-perfil',101);assert.match(await page.locator('#avisos').textContent(),/revocada/);await page.locator('[data-confirmacion]').evaluateAll(es=>es.forEach(e=>e.click()));await page.locator('#exportar').click();await page.locator('#paquete').waitFor({state:'visible'});await page.locator('#cambiarRespuestas').click();
  await recorrer('verificar');assert.equal(await page.locator('#menuCampos').isVisible(),false);assert.equal(await page.locator('#exportar').isVisible(),false);await page.locator('#verificar').click();await page.getByRole('status').filter({hasText:'Datos coincidente'}).waitFor();
  assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);await page.screenshot({path:path.join(evidencia,'interfaz-320.png'),fullPage:true});
  await page.setViewportSize({width:1280,height:900});await page.screenshot({path:path.join(evidencia,'interfaz-maqueta-revision.png'),fullPage:true});
  await page.locator('#editar').click();await page.emulateMedia({colorScheme:'dark'});await page.screenshot({path:path.join(evidencia,'interfaz-maqueta-oscuro.png'),fullPage:true});
  assert.deepEqual(errores,[]);
 } finally {if(browser)await browser.close();servidor.kill();}
}
