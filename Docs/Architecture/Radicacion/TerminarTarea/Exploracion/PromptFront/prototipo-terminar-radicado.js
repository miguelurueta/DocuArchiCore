/* Simulación local. El núcleo createWorkflowPreview no conoce Radicación,
   política, comandos, navegación ni los controles del laboratorio. */
'use strict';
function createWorkflowPreview({host, loadPreview, onSelect}) {
  let version = 0;
  function reset() { version++; host.replaceChildren(); }
  async function open(taskId) {
    reset(); const current = version;
    if (!Number.isSafeInteger(taskId) || taskId <= 0) { host.textContent = 'Tarea no válida.'; return; }
    host.textContent = 'Consultando transiciones disponibles…';
    try {
      const data = await loadPreview(taskId);
      if (current !== version) return;
      host.replaceChildren();
      if (!data.connectors.length) { host.textContent = 'No hay transiciones disponibles.'; return; }
      const table = document.createElement('table');
      table.className = 'connectorTable';
      table.innerHTML = '<caption>Transiciones autorizadas · selecciona una opción</caption><thead><tr><th>Conector / destino</th><th>Origen</th><th>Disponibilidad</th></tr></thead>';
      const body = document.createElement('tbody');
      for (const connector of data.connectors) {
        const row = document.createElement('tr');
        const action = document.createElement('button');
        action.textContent = connector.name;
        action.disabled = !connector.allowed;
        action.dataset.connector = connector.id;
        action.addEventListener('click', () => {
          body.querySelectorAll('tr').forEach(item => item.classList.remove('selected'));
          row.classList.add('selected');
          onSelect({connector, tokenVersion:data.tokenVersion});
        });
        const cell = document.createElement('td'); cell.append(action);
        const destination = document.createElement('small'); destination.textContent=connector.destination; cell.append(destination); row.append(cell);
        for (const text of [connector.source,connector.allowed ? 'Seleccionable':'No permitida']) {
          const td=document.createElement('td');td.textContent=text;row.append(td);
        }
        body.append(row);
      }
      table.append(body);host.append(table);
    } catch {
      if(current !== version)return;
      host.textContent='No fue posible consultar las transiciones. ';
      const retry=document.createElement('button');retry.textContent='Recargar preview';retry.onclick=()=>open(taskId);host.append(retry);
    }
  }
  return {open,reset};
}

// Fixtures sólo del prototipo; nunca datos operativos ni contratos backend verificados.
const demoConnectors = [
  {id:'n1',name:'Enviar a revisión',destination:'Equipo de revisión',source:'Ruta',allowed:true,requirements:['ANEXO · Anexo requerido · ConfiguracionWorkflow']},
  {id:'n2',name:'Enviar a análisis',destination:'Equipo de análisis',source:'Flujo',allowed:true,requirements:['AUTORIZACION · Autorización requerida · ConfiguracionWorkflow']},
  {id:'f1',name:'Enviar a archivo',destination:'Archivo',source:'Ruta',allowed:true,requirements:[]},
  {id:'n3',name:'Revisión restringida',destination:'Área restringida',source:'Ruta',allowed:false,requirements:[]}
];
// Exclusivamente servidor ficticio: la clasificación no viaja en el preview.
function simulateServerResult(command) {
  return {tipo:command.connectorId==='f1'?'Final':'Normal'};
}
const delay=ms=>new Promise(resolve=>setTimeout(resolve,ms));
const $=id=>document.getElementById(id);
const modal=$('confirmation');
let generation=0,timer,pending=false,intent=null,attempt=0,closed=false,eligible=true,sequence=0,selected=null,policy='close';
const trace=[];
function log(message){trace.push(message);$('trace').textContent=trace.join('\n');$('trace').scrollTop=$('trace').scrollHeight;}
function notice(message,tone='info'){$('notice').className='notice '+tone;$('noticeText').textContent=message;}
function intentInfo(){$('intentSummary').textContent=intent?`Intención simulada ${intent.ordinal} · ${attempt} intento(s) · ${pending?'en proceso':'conservada en memoria'} · llave no mostrada.`:'Sin intención pendiente.';}
function label(){return policy==='close'?'Terminar radicado':policy==='managed'?'Enviar a gestión':'Enviar por ruta o flujo';}
function renderAction(){$('closeAction').hidden=!eligible||closed||Boolean(intent&&!pending);$('closeAction').disabled=pending;$('closeAction').textContent=pending?'Procesando…':label();}
function setBusy(value){pending=value;modal.setAttribute('aria-busy',String(value));$('confirm').disabled=value;$('cancel').disabled=value;['policy','scenario','task','documental','previewCase','reset','retry','reload'].forEach(id=>$(id).disabled=value);renderAction();intentInfo();}
function documentView(){const ready=$('documental').value==='ready';$('paper').hidden=!ready;$('captureEmpty').hidden=ready;$('cabinetLabel').textContent=ready?'Gabinete de correspondencia':'Sin gabinete disponible';$('docEmpty').hidden=ready;$('documentRows').innerHTML=ready?'<tr><td>Comunicación recibida.pdf</td><td>1</td></tr>':'';}
function clearSelection(){selected=null;$('preparation').hidden=true;$('continue').disabled=true;}
const preview=createWorkflowPreview({host:$('previewHost'),loadPreview:async taskId=>{
  const variant=$('previewCase').value;log(`GET simulado /api/workflow/tareas/${taskId}/transiciones · núcleo independiente.`);
  await delay(350);if(variant==='error')throw new Error('simulated');
  return {tokenVersion:7,connectors:variant==='empty'?[]:demoConnectors};
},onSelect:value=>{
  selected=value;$('preparation').hidden=false;$('selectionTitle').textContent=value.connector.name;
  $('requirements').replaceChildren();
  for(const text of value.connector.requirements){const li=document.createElement('li');li.textContent=text;$('requirements').append(li);}
  $('requirementState').textContent='Requisitos informativos, sin evaluación publicada. El servidor los validará al ejecutar.';
  $('continue').disabled=false;$('continue').textContent='Revisar transición';
  log(`Selección explícita · origen ${value.connector.source} · sin escritura ni clasificación.`);
}});
function setup(){generation++;clearTimeout(timer);if(modal.open)modal.close();preview.reset();clearSelection();pending=false;intent=null;attempt=0;closed=false;eligible=true;trace.length=0;sequence=0;policy=$('policy').value;$('trace').textContent='';$('retry').hidden=true;$('reload').hidden=true;$('previewRegion').hidden=true;$('workspace').hidden=false;$('finished').hidden=true;$('dialogState').textContent='';$('stateBadge').textContent='Radicado activo';setBusy(false);documentView();
 $('scenario').querySelector('[value="rule"]').disabled=policy==='close';
 $('previewCase').disabled=policy!=='connectors';
 const scenario=$('scenario').value;
 const modes={close:'CloseRadication',connectors:'WorkflowConnectorSelection',managed:'WorkflowManagedDestination'};
 log('GET política simulado · '+modes[policy]+'.');
 if(scenario==='invalid'){eligible=false;notice('No se pudo validar la política. La acción no está disponible.','warning');log('Descriptor incompleto · se falla cerrado.');}
 else if(scenario==='loading'){eligible=false;notice('Consultando las acciones disponibles…');}
 else if(policy!=='close'&&$('task').value==='none'){eligible=false;notice('La tarea asociada no está disponible. Recarga la información para continuar.','warning');log('Guardia del consumidor · tarea ausente · no se consulta preview.');}
 else {notice(policy==='close'?'El radicado está activo. Puedes finalizarlo cuando hayas completado su revisión.':policy==='managed'?'Puedes enviar este trámite al destino definido para su gestión.':'Selecciona una transición autorizada para continuar con este trámite.');}
 log(policy==='close'?'Cierre independiente · la tarea Workflow no participa.':'La política del consumidor gobierna la activación; el núcleo no conoce Radicación.');renderAction();intentInfo();
}
function openConfirmation(){if(pending||!eligible||closed)return;
 if(policy==='connectors'&&(!selected||$('continue').disabled))return;
 $('dialogTitle').textContent=policy==='close'?'Terminar radicado':policy==='managed'?'Enviar a gestión':'Confirmar transición';
 $('dialogDescription').textContent=policy==='close'?'Esta acción finalizará el radicado. No terminará una tarea Workflow.':policy==='managed'?'El trámite se enviará al destino indicado. El servidor volverá a validar su disponibilidad.':'Se ejecutará la transición seleccionada. El servidor validará los requisitos y determinará el resultado.';
 $('dialogDetail').textContent=policy==='close'?'Radicado 2026-ENT-000128 · Correspondencia informativa':policy==='managed'?'Destino: Equipo de gestión documental (dato ficticio del preview gestionado).':`${selected.connector.name} · ${selected.connector.destination} · Origen ${selected.connector.source}`;
 $('confirm').textContent=policy==='close'?'Terminar radicado':policy==='managed'?'Enviar a gestión':'Confirmar transición';
 $('dialogState').textContent='';modal.showModal();$('cancel').focus();
}
function openAction(){if(pending||!eligible||closed||intent)return;if(policy==='connectors'){$('previewRegion').hidden=false;clearSelection();preview.open(731);$('previewRegion').scrollIntoView({block:'nearest',behavior:'smooth'});}else openConfirmation();}
function finish(replayed,response){closed=true;eligible=false;setBusy(false);if(modal.open)modal.close();$('retry').hidden=true;$('reload').hidden=true;$('previewRegion').hidden=true;preview.reset();$('finished').hidden=false;
 const kind=intent.policy==='close'?'close':intent.policy==='managed'?'managed':response.tipo;
 const results={close:['Radicado finalizado','El cierre quedó confirmado. Se limpió el contexto activo de esta simulación.','estado Radicación 0 → 2'],managed:['Trámite enviado a gestión','El destino gestionado quedó confirmado: Equipo de gestión documental.','destino gestionado confirmado'],Normal:['Transición completada','La tarea continúa en el destino seleccionado. Tarea sucesora confirmada por el servidor simulado.','tarea sucesora simulada 732'],Final:['Tarea Workflow finalizada','La finalización quedó confirmada sin tarea sucesora activa. Este resultado no se presenta como un cierre directo de Radicación.','Final · sin sucesora activa']};
 const result=results[kind];$('finishedTitle').textContent=result[0];$('finishedDescription').textContent=result[1];$('finishedNext').textContent=kind==='close'?'Ya puedes continuar con otra radicación.':'El contexto se reconcilia con el resultado confirmado. No se infiere un cambio de estado de Radicación.';
 $('workspace').hidden=kind==='close';$('stateBadge').textContent=kind==='close'?'Radicado finalizado':'Acción confirmada';notice(result[0]+'.','success');
 log(`HTTP simulado 200 · ${kind==='close'?'replayed='+replayed:'meta.Status='+(replayed?'replayed':'completed')+' · tipo='+response.tipo} · ${result[2]}.`);log(kind==='close'?'Política y bandejas actualizadas · contexto activo limpiado.':'Preview/política invalidados · resultado tipado entregado al consumidor.');
 intent=null;intentInfo();renderAction();$('notice').focus();
}
function send(){if(pending||closed||!eligible)return;
 if(!intent){if(policy==='connectors'&&(!selected||$('continue').disabled))return;intent={ordinal:++sequence,policy,connectorId:policy==='connectors'?selected.connector.id:null,path:policy==='close'?'/api/radicacion/estados/128/cierre':'/api/workflow/tareas/731/terminaciones'};}
 attempt++;const turn=generation,scenario=$('scenario').value;setBusy(true);$('retry').hidden=true;$('dialogState').innerHTML='<span class="spinner" aria-hidden="true"></span>Procesando…';notice('Procesando la solicitud. Espera la confirmación.');
 log(`POST simulado ${intent.path} · intención ${intent.ordinal} · intento ${attempt}.`);
 log(policy==='close'?'Body: policyVersion + confirmed; sin tarea ni conector.':policy==='managed'?'Body: policyVersion + tokenVersion + managedDestinationPreviewToken; sin idConector.':'Body: idConector + tokenVersion; sin destino ni usuario.');
 timer=setTimeout(()=>{if(turn!==generation)return;
   if(scenario==='success'||(['replay','unavailable'].includes(scenario)&&attempt>1)){finish(scenario==='replay',simulateServerResult(intent));return;}
   setBusy(false);if(modal.open)modal.close();$('dialogState').textContent='';
   if(['replay','unavailable'].includes(scenario)){notice(scenario==='replay'?'No se recibió la confirmación. Reintenta la misma solicitud para recuperar su resultado.':'El servicio no está disponible temporalmente. Puedes reintentar la misma solicitud.','warning');$('retry').hidden=false;$('retry').textContent='Reintentar misma solicitud';log(scenario==='replay'?'Red simulada · respuesta perdida tras commit · resultado incierto.':'HTTP simulado 503 · sin escritura.');log('Misma intención conservada en memoria.');$('retry').focus();}
   else {intent=null;eligible=false;preview.reset();clearSelection();$('previewRegion').hidden=true;const errors={conflict:['La información cambió. Recarga antes de continuar.','409 · conflicto de concurrencia'],forbidden:['No tienes autorización para esta acción.','403 · acceso denegado'],unauthorized:['Tu sesión venció. Inicia sesión nuevamente.','401 · sesión finalizada'],notfound:['El registro o tarea ya no está disponible.','404 · no disponible'],rule:['No se cumplen los requisitos de la operación. Recarga la información.','422 · regla incumplida']};const error=errors[scenario];notice(error[0]+' Referencia: demo-request-128.','error');log('HTTP simulado '+error[1]+'.');log('Intención y preparación obsoletas limpiadas.');$('reload').hidden=scenario==='unauthorized';$('notice').focus();}
   renderAction();intentInfo();
 },800);
}
$('closeAction').addEventListener('click',openAction);$('continue').addEventListener('click',openConfirmation);
$('cancel').addEventListener('click',()=>{if(!pending){modal.close();(policy==='connectors'?$('continue'):$('closeAction')).focus();}});
modal.addEventListener('cancel',event=>{if(pending)event.preventDefault();});
$('confirm').addEventListener('click',send);$('retry').addEventListener('click',send);
$('reload').addEventListener('click',()=>{log('GET simulado · recarga autoritativa · acción permanece no disponible.');notice('Información actualizada. La acción no está disponible.','warning');$('reload').hidden=true;});
['policy','scenario','task','documental','previewCase'].forEach(id=>$(id).addEventListener('change',()=>{
 if(id==='policy'){$('task').value=$('policy').value==='close'?'none':'positive';if($('policy').value==='close'&&$('scenario').value==='rule')$('scenario').value='success';}
 setup();
}));$('reset').addEventListener('click',setup);
$('remount').addEventListener('click',()=>{const old=$('closeAction'),fresh=old.cloneNode(true);old.replaceWith(fresh);fresh.addEventListener('click',openAction);renderAction();log('Remount acción · propietario de intención y pending conservados.');intentInfo();});
$('guide').addEventListener('click',()=>{$('sources').open=true;$('sources').scrollIntoView({behavior:'smooth',block:'center'});});
// Segundo consumidor: prueba visual del mismo preview, sin política ni comando de Radicación.
const standalone=createWorkflowPreview({host:$('standaloneHost'),loadPreview:async()=>{await delay(200);return {tokenVersion:1,connectors:demoConnectors};},onSelect:({connector})=>{$('standaloneResult').textContent=`Callback onSelect: ${connector.name}. Este consumidor sólo selecciona; no ejecuta comandos.`;}});
$('standaloneOpen').addEventListener('click',()=>{$('standalone').showModal();$('standaloneResult').textContent='';standalone.open(900);});
$('standaloneClose').addEventListener('click',()=>{$('standalone').close();standalone.reset();});
$('standalone').addEventListener('cancel',()=>standalone.reset());
setup();
