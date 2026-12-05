// Prueba aislada de la ayuda estática. No conecta a MySQL ni simula una aceptación del backend.
import fs from 'node:fs';import path from 'node:path';import {pathToFileURL,fileURLToPath} from 'node:url';import {createRequire} from 'node:module';import assert from 'node:assert/strict';
const herramienta=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..'),repo=path.resolve(herramienta,'../..');
const modulo=process.env.ASISTENTE_QA_PLAYWRIGHT;if(!modulo)throw new Error('Indique ASISTENTE_QA_PLAYWRIGHT para esta prueba de interfaz.');
const {chromium}=createRequire(import.meta.url)(modulo);
const navegador=await chromium.launch({headless:true,...(process.env.ASISTENTE_QA_CHROME?{executablePath:process.env.ASISTENTE_QA_CHROME}:{})});
const evidencia=path.join(repo,'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-menus-auto-increment/evidencias');fs.mkdirSync(evidencia,{recursive:true});
try{
 const pagina=await navegador.newPage({viewport:{width:1280,height:1000},colorScheme:'light'}),errores=[],red=[];
 pagina.on('pageerror',e=>errores.push(e.message));pagina.on('request',r=>{if(/^https?:/.test(r.url()))red.push(r.url());});
 await pagina.goto(pathToFileURL(path.join(herramienta,'asistente.html')).href);
 await pagina.locator('#ayuda-permisosOcr').waitFor({state:'attached'});
 const campos=await pagina.locator('#formulario input[id],#formulario select[id],#formulario textarea[id]').evaluateAll(es=>es.map(e=>({id:e.id,descripcion:e.getAttribute('aria-describedby'),ayuda:Boolean(document.getElementById('ayuda-'+e.id)),resumen:Boolean(document.getElementById('ayuda-'+e.id+'-resumen'))})));
 assert.ok(campos.length>=15);for(const c of campos){assert.equal(c.ayuda,true,c.id);assert.equal(c.resumen,true,c.id);assert.ok(c.descripcion.includes('ayuda-'+c.id+'-resumen'),c.id);}
 await pagina.evaluate(()=>{document.getElementById('modoAsistente').value='local';document.getElementById('error').hidden=true;document.getElementById('estado').textContent='Prueba aislada de ayudas · sin conexión a base de datos';document.querySelector('.rbac-demo').textContent='Prueba de interfaz';window.enviosAyuda=0;document.getElementById('formulario').addEventListener('submit',e=>{window.enviosAyuda++;e.preventDefault();});});
 await pagina.locator('#ayuda-conexion summary').focus();await pagina.keyboard.press('Enter');assert.equal(await pagina.locator('#ayuda-conexion').getAttribute('open'),'');await pagina.keyboard.press('Enter');assert.equal(await pagina.locator('#ayuda-conexion').getAttribute('open'),null);
 await pagina.evaluate(()=>{document.getElementById('recorrido').value='ocr-completo';pasoActual=3;mostrarPaso();});
 const anteriores=await pagina.locator('#formulario input[id],#formulario select[id],#formulario textarea[id]').evaluateAll(es=>es.map(e=>({id:e.id,valor:e.value,marcado:e.checked})));
 for(const id of ['perfilOcrValor','permisosOcr']){const ayuda=pagina.locator('#ayuda-'+id);await ayuda.locator('summary').click();assert.equal(await ayuda.getAttribute('open'),'');assert.equal(await ayuda.locator('.rbac-ayuda-contenido strong').count(),4);}
 assert.match(await pagina.locator('#ocrCampos').innerText(),/MySQL genera los IDs/);assert.equal(await pagina.locator('#reservaPdoc,#reservaOcr,#refOcr,#reserva,#refReserva').count(),0);
 await pagina.screenshot({path:path.join(evidencia,'ayudas-auto-escritorio.png'),fullPage:true});
 await pagina.setViewportSize({width:320,height:900});assert.equal(await pagina.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
 await pagina.screenshot({path:path.join(evidencia,'ayudas-auto-320.png'),fullPage:true});
 const posteriores=await pagina.locator('#formulario input[id],#formulario select[id],#formulario textarea[id]').evaluateAll(es=>es.map(e=>({id:e.id,valor:e.value,marcado:e.checked})));
 assert.deepEqual(posteriores,anteriores);assert.equal(await pagina.evaluate(()=>window.enviosAyuda),0);
 await pagina.evaluate(()=>{asignacionRevocada=true;pasoActual=secuenciaPasos().indexOf('reactivacion');mostrarPaso();});
 assert.equal(await pagina.locator('#ayuda-reactivar').evaluate(e=>e.closest('label')),null);
 await pagina.locator('#ayuda-reactivar summary').click();assert.equal(await pagina.locator('#reactivar').isChecked(),false);
 await pagina.emulateMedia({colorScheme:'dark'});assert.equal(await pagina.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
 assert.deepEqual(errores,[]);assert.deepEqual(red,[]);
 fs.writeFileSync(path.join(evidencia,'ayudas-campos.json'),JSON.stringify({resultado:'PASS',fechaUtc:new Date().toISOString(),alcance:'Ayudas nativas de interfaz; sin HTTP ni base de datos. La matriz de integración se conserva en aceptacion.json.',camposCubiertos:campos.map(c=>c.id),casos:['Cada campo editable tiene resumen, ayuda y aria-describedby','Abrir y cerrar con teclado','IDs automaticos explicados, sin campos de reserva','Sin modificación de valores ni envíos de formulario','Ayuda de reactivación fuera del label: no marca la casilla','320 px sin desbordamiento','Esquema oscuro','Sin solicitudes HTTP ni errores JavaScript']},null,2));
 console.log('Ayudas: '+campos.length+' campos cubiertos, teclado y 320 px PASS');
}finally{await navegador.close();}
