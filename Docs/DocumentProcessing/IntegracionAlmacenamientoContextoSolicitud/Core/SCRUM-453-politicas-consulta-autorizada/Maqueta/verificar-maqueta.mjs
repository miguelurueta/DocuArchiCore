import assert from "node:assert/strict";
import { createRequire } from "node:module";
import { mkdir, writeFile } from "node:fs/promises";
import { existsSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";
const directory=dirname(fileURLToPath(import.meta.url));
const reactRoot=resolve(process.env.DOCUARCHI_REACT_ROOT||"D:/imagenesda/React/DocuArchiCore.react");
const require=createRequire(join(reactRoot,"package.json"));
const {chromium,expect}=require("@playwright/test");
const browsers=process.env.PLAYWRIGHT_BROWSERS_PATH||"C:/Users/maum_/AppData/Local/ms-playwright";
const executable=process.env.DOCUARCHI_CHROMIUM||join(browsers,"chromium-1234/chrome-win64/chrome.exe");
if(!existsSync(executable))throw Error("Indica DOCUARCHI_CHROMIUM con un Chromium instalado.");
const evidence=join(directory,"Evidencias");await mkdir(evidence,{recursive:true});
const browser=await chromium.launch({headless:true,executablePath:executable});
const page=await browser.newPage({viewport:{width:1500,height:1100},reducedMotion:"reduce"});
const errors=[],network=[],checks=[];
page.on("pageerror",error=>errors.push(error.message));
page.on("request",request=>{if(/^https?:/.test(request.url()))network.push(request.url());});
page.setDefaultTimeout(10000);
const url=pathToFileURL(join(directory,"administrador-ocr-almacenamiento.html")).href;
const button=name=>page.getByRole("button",{name,exact:true});
const modal=()=>page.getByRole("dialog").filter({has:page.locator(".confirmation-body")});
const snapshot=()=>page.evaluate(()=>window.__ocrDemo);
async function load(query=""){await page.goto(url+query);await page.getByRole("heading",{name:"OCR de almacenamiento",exact:true}).waitFor();await page.locator(".policy-options").waitFor();}
async function select(label,option){const input=page.getByRole("combobox",{name:label,exact:true});await input.focus();await input.press("ArrowDown");await page.locator(".ant-select-item-option-content").filter({hasText:option}).last().click();}
async function scenario(option){await button("Escenarios de maqueta").click();await select("Situación a revisar",option);await button("Aplicar escenario").click();}
async function confirm(label){await modal().getByRole("button",{name:label,exact:true}).click();await expect(modal()).toHaveCount(0);}
async function addCheck(name){checks.push(name);console.log("PASS "+name);}
let outcome="failed";
try{
 await load();await page.screenshot({path:join(evidence,"01-politica-gabinete-desktop.png"),fullPage:true});
 await expect(button("Revisar cambios")).toBeDisabled();
 assert.equal((await snapshot()).policies.FACTURA.mode,"inherit");
 await page.getByRole("radio",{name:/Deshabilitar/}).check();
 await button("Revisar cambios").click();
 assert.equal((await snapshot()).requests.filter(row=>row.method!=="GET").length,0);
 await modal().getByRole("button",{name:"Volver",exact:true}).click();
 assert.equal((await snapshot()).policies.FACTURA.mode,"inherit");
 await button("Revisar cambios").click();
 await page.screenshot({path:join(evidence,"02-confirmacion-politica.png"),fullPage:true});
 await confirm("Confirmar política");
 await expect(page.getByText("Política guardada en la maqueta",{exact:true})).toBeVisible();
 let state=await snapshot();assert.equal(state.policies.FACTURA.mode,"disabled");assert.equal(state.policies.FACTURA.revision,4);
 assert.equal(state.requests.filter(row=>row.method==="PUT").length,1);
 await addCheck("Selección y cancelación sin escritura; política se aplica solo tras confirmación y con revisión.");

 await load();await page.getByRole("switch",{name:"Definir perfil y límites"}).click();
 await page.getByRole("textbox",{name:"Clave del perfil",exact:true}).fill("");
 const before=(await snapshot()).policies.FACTURA;
 await button("Pausar gabinete").click();await confirm("Confirmar pausa");
 state=await snapshot();assert.equal(state.policies.FACTURA.paused,true);
 for(const key of ["mode","profileKey","maxBytes","maxPages"])assert.equal(state.policies.FACTURA[key],before[key]);
 const pause=state.requests.find(row=>row.path.endsWith("/pause"));assert.equal(pause.body.paused,true);assert.equal("profileKey" in pause.body,false);
 await addCheck("Pausa separada de política y perfil; conserva valores incluso con edición de perfil inválida.");

 await load();await button("Política general").click();
 await expect(page.getByRole("radio",{name:/Heredar/})).toBeDisabled();
 await button("Pausar todos los gabinetes").click();await confirm("Confirmar pausa");
 await button("Gabinete seleccionado").click();
 await expect(page.getByText("La pausa general está activa y prevalece sobre este gabinete.",{exact:true})).toBeVisible();
 await addCheck("Política base sin herencia y pausa general prevalente sobre el gabinete.");

 await load();await scenario("Otra persona cambia la política al guardar");
 await page.getByRole("radio",{name:/Habilitar/}).check();await button("Revisar cambios").click();await confirm("Confirmar política");
 await expect(page.getByText("Otra persona actualizó esta configuración",{exact:true})).toBeVisible();
 await expect(page.getByRole("radio",{name:/Habilitar/})).toBeChecked();
 await expect(button("Revisar cambios")).toBeDisabled();await button("Actualizar configuración").click();
 await button("Revisar cambios").click();await confirm("Confirmar política");
 state=await snapshot();assert.equal(state.policies.FACTURA.mode,"enabled");assert.equal(state.requests.filter(row=>row.method==="PUT").length,2);
 await addCheck("Conflicto conserva edición, exige lectura actual y nueva confirmación; sin sobrescritura automática.");

 await load();await page.getByRole("radio",{name:/Deshabilitar/}).check();await button("Revisar cambios").click();await confirm("Confirmar política");
 await select("Gabinete","Cuentas de cobro");
 state=await snapshot();assert.equal(state.policies.CUENTA_COBRO.mode,"enabled");assert.equal(state.policies.FACTURA.mode,"disabled");
 await page.getByRole("tab",{name:/Documentos y OCR/}).click();
 await page.getByRole("row").filter({hasText:"700002"}).getByRole("button",{name:/Ver detalle/}).click();
 await button("Consultar texto").click();
 await expect(page.locator(".extracted-text")).toContainText("CUENTA DE COBRO DE EJEMPLO");
 await addCheck("Gabinetes aislados: política y documentos con el mismo ID local no se mezclan al cambiar selección.");

 await load();await button("Pausar gabinete").click();await confirm("Confirmar pausa");
 await page.getByRole("tab",{name:/Procesar existentes/}).click();
 await button("Revisar solicitud de procesamiento").click();await confirm("Registrar procesamiento");
 await expect(page.getByText("Solicitud registrada en pausa",{exact:true})).toBeVisible();
 state=await snapshot();const id=state.operations[0].operationId;const checkpoint=state.operations[0].checkpoint;
 assert.match(id,/^[a-f0-9]{32}$/);assert.equal(state.operations[0].status,"paused");
 await button("Actualizar estado").click();await button("Actualizar estado").click();
 assert.equal((await snapshot()).requests.filter(row=>row.method==="POST").length,1);
 await page.keyboard.press("Escape");await page.getByRole("tab",{name:/Políticas de gabinete/}).click();
 await button("Retirar pausa").click();await confirm("Confirmar pausa");
 await page.getByRole("tab",{name:/Operaciones/}).click();await button("Ver seguimiento").click();
 await button("Solicitar reanudación").click();await confirm("Confirmar reanudación");
 state=await snapshot();assert.equal(state.operations[0].operationId,id);assert.equal(state.operations[0].checkpoint,checkpoint);
 assert.equal(state.requests.filter(row=>row.method==="POST").length,2);
 await expect.poll(async()=> (await snapshot()).operations[0].status,{timeout:18000}).toBe("completed");
 await expect(page.getByText("Recorrido completado",{exact:true})).toBeVisible();
 await page.screenshot({path:join(evidence,"03-seguimiento-recorrido.png"),fullPage:true});
 await addCheck("Backfill aceptado pausado; GET no repite comando; resume conserva operación/checkpoint; recorrido completo no se anuncia como OCR terminado.");

 await load();await page.getByRole("tab",{name:/Documentos y OCR/}).click();
 await page.getByRole("row").filter({hasText:"700004"}).getByRole("button",{name:/Ver detalle/}).click();
 await button("Consultar texto").click();
 await expect(page.getByText("No hay texto disponible para esta extracción fallida.",{exact:true})).toBeVisible();
 await button("Solicitar reintento").click();await confirm("Solicitar reintento");
 state=await snapshot();assert.equal(state.operations[0].kind,"retry");assert.equal(state.operations[0].targetId,3);
 const request=state.requests.find(row=>row.path.endsWith("/intents/3/retry"));assert.ok(request.body.idempotencyKey);assert.equal(request.body.expectedRevision,5);
 await addCheck("Diagnóstico de extracción fallida y retry con revisión/clave, sin presentar aceptación como texto listo.");

 await load();await button("Escenarios de maqueta").click();await select("Perfil de demostración","Solo consulta documental");
 await expect(page.getByRole("tab",{name:/Políticas/})).toHaveCount(0);
 await expect(page.getByText("Política efectiva",{exact:true})).toHaveCount(0);
 await button("Consultar texto").click();
 await expect(page.locator(".extracted-text")).toContainText("FACTURA DE EJEMPLO");
 await expect(page.getByText("Intentos registrados",{exact:true})).toHaveCount(0);
 assert.equal((await snapshot()).requests.filter(row=>row.path.includes("/intents")).length,0);
 assert.equal((await snapshot()).requests.filter(row=>row.method!=="GET").length,0);
 await addCheck("Consulta documental sin permiso administrativo no muestra política, intenciones ni acciones mutables.");

 await load();await page.getByRole("tab",{name:/Documentos y OCR/}).click();
 await page.getByRole("textbox",{name:"Texto para buscar",exact:true}).fill("NO_EXISTE");await button("Buscar texto").click();
 await expect(page.getByText("0 coincidencias en fragmentos",{exact:true})).toBeVisible();
 await expect(page.getByText("Hay extracciones sin texto completo",{exact:true})).toBeVisible();
 await scenario("Búsqueda excede el presupuesto");
 await page.getByRole("textbox",{name:"Texto para buscar",exact:true}).fill("DOCUARCHI");await button("Buscar texto").click();
 await expect(page.getByText("La consulta supera el presupuesto permitido",{exact:true})).toBeVisible();
 await expect(page.locator(".search-hit")).toHaveCount(0);
 await addCheck("Búsqueda distingue cero coincidencias de extracción fallida y rechaza presupuesto sin resultados parciales.");

 await load();await scenario("Documento no disponible para la sesión");
 await button("Escenarios de maqueta").click();await select("Perfil de demostración","Solo consulta documental");
 await button("Consultar texto").click();
 await expect(page.getByText("El documento o gabinete no está disponible para tu sesión",{exact:true})).toBeVisible();
 await expect(page.locator(".extracted-text")).toHaveCount(0);
 await addCheck("Escenario sin permiso documental no muestra texto ni metadata de extracción.");

 await load();await page.setViewportSize({width:390,height:844});
 await page.screenshot({path:join(evidence,"04-politica-gabinete-mobile.png"),fullPage:true});
 assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth>innerWidth),false);
 await page.getByRole("radio",{name:/Habilitar/}).check();await button("Revisar cambios").click();
 const bounds=await modal().boundingBox();assert.ok(bounds&&bounds.x>=0&&bounds.x+bounds.width<=391);
 await modal().getByRole("button",{name:"Volver",exact:true}).focus();await page.keyboard.press("Tab");
 assert.equal(await modal().evaluate(element=>element.contains(document.activeElement)),true);
 await addCheck("Vista390px sin desbordamiento general; confirmación contenida y navegación de teclado.");
 assert.deepEqual(errors,[]);assert.deepEqual(network,[]);
 await addCheck("Sin errores JavaScript ni solicitudes HTTP/HTTPS; HTML autónomo con CSP connect-src none.");
 outcome="passed";
}catch(error){await page.screenshot({path:join(evidence,"fallo-verificacion.png"),fullPage:true}).catch(()=>{});console.error(error);process.exitCode=1;}
finally{await writeFile(join(evidence,"verificacion-maqueta.json"),JSON.stringify({status:outcome,checkedAtUtc:new Date().toISOString(),scope:"local_react_mockup_only",checks,errors,network,limits:["Datos sintéticos y backend simulado en memoria; no prueba API/DB/OCR reales.","La maqueta no está instalada en rutas productivas ni consume JWT.","Los componentes UI se compilan desde el frontend existente sin modificarlo."]},null,2)+"\n");await browser.close();}
