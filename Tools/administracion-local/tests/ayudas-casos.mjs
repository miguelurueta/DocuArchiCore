// Verificación aislada de guías explicativas: sin HTTP, MySQL ni aplicación de planes.
import fs from 'node:fs';import path from 'node:path';import {pathToFileURL,fileURLToPath} from 'node:url';import {createRequire} from 'node:module';import assert from 'node:assert/strict';
const herramienta=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..'),repo=path.resolve(herramienta,'../..');
if(!process.env.ASISTENTE_QA_PLAYWRIGHT)throw new Error('Configure ASISTENTE_QA_PLAYWRIGHT para la prueba de interfaz.');
const {chromium}=createRequire(import.meta.url)(process.env.ASISTENTE_QA_PLAYWRIGHT);
const browser=await chromium.launch({headless:true,...(process.env.ASISTENTE_QA_CHROME?{executablePath:process.env.ASISTENTE_QA_CHROME}:{})});
const evidencia=path.join(repo,'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-asistente-html-powershell/evidencias');fs.mkdirSync(evidencia,{recursive:true});
try{
 const p=await browser.newPage({viewport:{width:1280,height:1000},colorScheme:'light'}),errores=[],red=[];
 p.on('pageerror',e=>errores.push(e.message));p.on('request',r=>{if(/^https?:/.test(r.url()))red.push(r.url());});
 await p.goto(pathToFileURL(path.join(herramienta,'asistente.html')).href);await p.locator('#ayuda-recorrido').waitFor({state:'attached'});
 await p.evaluate(()=>{document.getElementById('error').hidden=true;document.getElementById('estado').textContent='Prueba de guías · sin conexión a base de datos';document.querySelector('.rbac-demo').textContent='Prueba de interfaz';pasoActual=1;mostrarPaso();document.getElementById('nombreMenu').value='Respuesta conservada';document.getElementById('motivo').value='Motivo conservado';});
 for(const [caso,titulo]of [['nuevo-menu','Agregar una opción de menú'],['ocr-completo','Usar la plantilla de OCR'],['asignar-perfil','Dar a un usuario'],['verificar','Consultar si una configuración']]){
  await p.locator('#recorrido').selectOption(caso);assert.equal(await p.locator('#guiaCasoSeleccionado').getAttribute('data-caso'),caso);assert.ok((await p.locator('#guiaCasoSeleccionado h3').textContent()).startsWith(titulo));assert.equal(await p.locator('#guiaCasoSeleccionado p').count(),4);
 }
 assert.equal(await p.locator('#comparacionCasos [data-caso-operacion]').count(),4);
 const comparador=p.locator('[data-paso="operacion"] details:has(#comparacionCasos) > summary');await comparador.focus();await p.keyboard.press('Enter');assert.equal(await p.locator('#comparacionCasos').isVisible(),true);await p.keyboard.press('Enter');
 await p.locator('#recorrido').selectOption('ocr-completo');assert.match(await p.locator('#guiaCasoSeleccionado').textContent(),/Contexto Histórico y Terceros/);
 assert.equal(await p.locator('#nombreMenu').inputValue(),'Respuesta conservada');assert.equal(await p.locator('#motivo').inputValue(),'Motivo conservado');
 await p.screenshot({path:path.join(evidencia,'ayuda-casos-operacion.png'),fullPage:true});
 await p.setViewportSize({width:320,height:900});assert.equal(await p.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
 const tipos=['conservar','insertar','reordenar','reactivar','mantener-revocada','verificar'];
 await p.evaluate(tipos=>{plan={recorrido:'ocr-completo',estado:'borrador',diff:[...tipos,'insertar'].map(action=>({action}))};vista='revision';mostrarPaso();},tipos);
 await p.locator('#guiaTiposCambio > summary').focus();await p.keyboard.press('Enter');assert.equal(await p.locator('#tiposCambioPresentes [data-tipo-cambio]').count(),6);
 for(const tipo of tipos)assert.equal(await p.locator(`[data-tipo-cambio="${tipo}"]`).count(),1);
 assert.match(await p.locator('#ayudaEstadoPlan').textContent(),/Borrador: faltan IDs/);
 assert.match(await p.locator('[data-tipo-cambio="mantener-revocada"]').textContent(),/permanece inactiva/);
 await p.locator('#guiaTiposCambio').screenshot({path:path.join(evidencia,'ayuda-tipos-cambio-320.png')});
 await p.evaluate(()=>{plan.estado='revisable';mostrarPaso();});assert.match(await p.locator('#ayudaEstadoPlan').textContent(),/lista para revisión/);
 await p.evaluate(()=>{plan.recorrido='verificar';mostrarPaso();});assert.match(await p.locator('#ayudaEstadoPlan').textContent(),/consultando datos/);
 assert.equal(await p.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);assert.deepEqual(errores,[]);assert.deepEqual(red,[]);
 fs.writeFileSync(path.join(evidencia,'ayudas-casos.json'),JSON.stringify({resultado:'PASS',fechaUtc:new Date().toISOString(),alcance:'Guías de interfaz con estados de presentación sintéticos; no valida HTTP, SQL ni base de datos.',casos:['Cuatro operaciones explicadas y comparación con teclado','OCR advierte cambios de orden del preset','Conservar, insertar, reordenar, reactivar, mantener-revocada y verificar','Solo aparecen tipos presentes; sin duplicados','Borrador, revisable y consulta diferenciados','Respuestas conservadas al leer la guía','320 px sin desbordamiento','Sin solicitudes HTTP ni errores JavaScript']},null,2));
 console.log('Guías: cuatro operaciones y seis tipos de cambio PASS');
}finally{await browser.close();}
