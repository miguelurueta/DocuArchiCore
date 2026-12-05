/* Extension de la misma aplicacion: planes de perfiles, sin ejecutar SQL. */
(() => {
  'use strict';
  const el=id=>document.getElementById(id),host=el('flujoPerfiles');
  let ocupado=false,plan=null,paquete=null,permisos=[],cambios=new Map(),etapaActual=0,perfilCargado=null,conexionCargada='';
  let vista='ausente',pagina=1,total=0,conteos={activo:0,ausente:0,inactivo:0},seleccionados=new Set(),operacionCargada='crear';
  const tamanoPagina=25,limiteCambios=100;
  const normalizar=t=>String(t||'').normalize('NFD').replace(/[\u0300-\u036f]/g,'').toLocaleLowerCase();
  const nombresEstado={activo:'Asignado',ausente:'Disponible',inactivo:'Retirado'};
  const nombresAccion={agregar:'Agregar',quitar:'Quitar',reactivar:'Reactivar'};
  host.innerHTML=`
  <style>
  #docuarchi-rbac-preview:has(#flujoPerfiles:not([hidden])) .rbac-terminal{overflow:clip}
  #flujoPerfiles .perfil-cabecera{position:sticky;top:0;z-index:3;background:var(--r-panel);border:1px solid var(--r-line);border-radius:8px;padding:12px;margin:16px 0;box-shadow:0 2px 8px #0001;font:14px/1.5 system-ui,sans-serif}
  #flujoPerfiles .perfil-cabecera p{margin:4px 0;overflow-wrap:anywhere}
  #flujoPerfiles .perfil-herramientas{display:flex;gap:8px;flex-wrap:wrap;align-items:center;margin:10px 0}
  #flujoPerfiles .perfil-vistas button[aria-pressed=true]{background:var(--r-soft);border-color:var(--r-active);font-weight:700}
  #flujoPerfiles .perfil-filtros{display:grid;grid-template-columns:minmax(0,2fr) minmax(0,1fr);gap:12px;margin-top:16px}
  #flujoPerfiles .perfil-tabla{width:100%;border-collapse:collapse;table-layout:fixed;font:14px/1.45 system-ui,sans-serif}
  #flujoPerfiles .perfil-tabla th,#flujoPerfiles .perfil-tabla td{padding:10px 8px;border-bottom:1px solid var(--r-line);text-align:left;vertical-align:top;overflow-wrap:anywhere}
  #flujoPerfiles .perfil-tabla th:first-child{width:44px}
  #flujoPerfiles .perfil-tabla th:nth-child(2){width:42%}
  #flujoPerfiles .perfil-tabla input[type=checkbox]{width:18px;height:18px;display:inline-block;padding:0;accent-color:var(--r-active)}
  #flujoPerfiles .perfil-tabla small{display:block;color:var(--r-muted);font-size:12px;margin-top:3px}
  #flujoPerfiles .perfil-tabla tr:has(input:checked){background:var(--r-soft)}
  #flujoPerfiles .perfil-tabla button{padding:5px 8px;font-size:12px}
  #flujoPerfiles .perfil-tabla .perfil-pendiente{display:block;font-weight:600;color:var(--r-active);margin:4px 0}
  #flujoPerfiles .perfil-tabla details{font-size:12px;margin-top:5px}
  #flujoPerfiles button:disabled{opacity:.55;cursor:not-allowed}
  #flujoPerfiles .perfil-vacio{padding:20px;border:1px dashed var(--r-line);border-radius:6px;font:14px/1.5 system-ui,sans-serif}
  @media(max-width:650px){#flujoPerfiles .perfil-filtros{grid-template-columns:minmax(0,1fr)}#flujoPerfiles .perfil-cabecera{padding:8px}#flujoPerfiles .perfil-tabla thead{position:absolute;width:1px;height:1px;overflow:hidden;clip-path:inset(50%)}#flujoPerfiles .perfil-tabla tr{display:grid;grid-template-columns:30px minmax(0,1fr);padding:10px 0;border-bottom:1px solid var(--r-line)}#flujoPerfiles .perfil-tabla td{display:block;border:0;padding:3px 5px}#flujoPerfiles .perfil-tabla td:first-child{grid-row:1/4}#flujoPerfiles .perfil-tabla td:not(:first-child){grid-column:2}#flujoPerfiles .perfil-tabla td[data-label]:before{content:attr(data-label) ': ';font-weight:600}#flujoPerfiles .perfil-herramientas button{padding:8px}}
  </style>
  <div id="perfilError" class="rbac-error" role="alert" tabindex="-1" hidden></div>
  <section id="perfilEdicion"><div class="rbac-overline">1 · Perfiles y permisos</div><h2>Prepare un perfil o sus permisos</h2>
  <p class="rbac-help">Esta sección amplía el mismo asistente. Puede crear un perfil vacío o mantener sus permisos sin preparar menús. El DBA revisa y aplica los archivos generados.</p>
  <p><a href="ayuda-perfiles.html#perfiles-independientes" target="_blank" rel="noopener noreferrer">Abrir la ayuda de perfiles y mantenimiento</a></p>
  <div class="rbac-field"><label for="perfilConexion">Conexión aprobada</label><select id="perfilConexion"></select><p class="rbac-note">Elija dónde consultar y preparar el cambio. Los códigos se resuelven en esa base; no se copian IDs de otra instalación.</p></div>
  <div class="rbac-field"><label for="perfilOperacion">¿Qué desea preparar?</label><select id="perfilOperacion"><option value="crear">Crear un perfil</option><option value="mantener">Administrar permisos de un perfil existente</option></select><p class="rbac-note">Crear permite dejarlo sin permisos. Administrar permite agregar, quitar o reactivar relaciones ya existentes.</p></div>
  <div id="perfilNuevoDatos"><div class="rbac-field"><label for="perfilCodigoNuevo">Código estable del perfil</label><input id="perfilCodigoNuevo" maxlength="80" placeholder="ADMIN_OCR_CONSULTA"><p class="rbac-note">Use mayúsculas, números y guion bajo, comenzando por una letra. Identifica el perfil entre instalaciones; no es su número interno.</p></div>
  <div class="rbac-field"><label for="perfilNombreNuevo">Nombre del perfil</label><input id="perfilNombreNuevo" maxlength="120"><p class="rbac-note">Nombre comprensible, por ejemplo Consulta de OCR de almacenamiento.</p></div>
  <div class="rbac-field"><label for="perfilDescripcionNueva">Descripción del perfil</label><input id="perfilDescripcionNueva" maxlength="250"><p class="rbac-note">Opcional: explique para qué se utilizará. Un nombre no limita por sí solo los permisos concedidos.</p></div></div>
  <div id="perfilExistenteDatos" hidden><div class="rbac-field"><label for="perfilSeleccionado">Perfil existente</label><select id="perfilSeleccionado"></select><p class="rbac-note">Seleccione el perfil consultado en este destino. Un perfil inactivo requiere revisión; aquí no se reactiva el perfil completo.</p></div></div>
  <button type="button" id="perfilConsultar">Consultar perfiles y permisos</button><p id="perfilEstadoConsulta" class="rbac-note" role="status" aria-live="polite">Consulte el catálogo antes de preparar cambios.</p>
  <div class="perfil-cabecera" aria-label="Perfil y propuesta actual"><strong id="perfilContexto">Consulte un destino para comenzar.</strong><p id="perfilResumenCambios" role="status" aria-live="polite"></p><p id="perfilSeleccionSinPreparar" class="rbac-warning" role="status" aria-live="polite" hidden></p><div class="perfil-herramientas"><button type="button" id="perfilPrepararSeleccion" hidden></button><button type="button" id="perfilVerPendientes">Ver cambios pendientes</button><button type="button" id="perfilRevisarPropuesta">Revisar propuesta →</button></div></div>
  <div class="perfil-herramientas perfil-vistas" role="group" aria-label="Vistas de permisos"><button type="button" id="perfilVistaActivo" data-vista="activo">Asignados</button><button type="button" id="perfilVistaAusente" data-vista="ausente">Disponibles para agregar</button><button type="button" id="perfilVistaInactivo" data-vista="inactivo">Retirados</button><button type="button" id="perfilVistaPendientes" data-vista="pendientes">Cambios pendientes</button></div>
  <div class="perfil-filtros"><div><label for="perfilFiltro">Buscar permiso</label><input id="perfilFiltro" maxlength="120" placeholder="Nombre, código, módulo o descripción"></div><div><label for="perfilModulo">Módulo</label><select id="perfilModulo"><option value="">Todos los módulos</option></select></div></div>
  <div class="perfil-herramientas"><button type="button" id="perfilAplicarFiltros">Buscar / aplicar filtros</button><button type="button" id="perfilLimpiarFiltros">Limpiar filtros</button></div>
  <p class="rbac-note">Las casillas solo seleccionan. Pulse la acción del lote para preparar cambios; buscar o cambiar de página conserva su propuesta.</p>
  <div class="perfil-herramientas" id="perfilLote"><label class="rbac-check"><input type="checkbox" id="perfilSeleccionarPagina"><span>Seleccionar administrables de esta página</span></label><span id="perfilCantidadSeleccionados" role="status" aria-live="polite"></span><button type="button" id="perfilAccionLote"></button><button type="button" id="perfilCancelarSeleccion">Limpiar selección</button></div>
  <div id="perfilListaPermisos" aria-busy="false"></div><div class="perfil-herramientas" aria-label="Paginación de permisos"><button type="button" id="perfilAnterior">← Anterior</button><span id="perfilPagina" role="status" aria-live="polite"></span><button type="button" id="perfilSiguiente">Siguiente →</button></div>
  <details><summary>¿Qué significa agregar, quitar o reactivar?</summary><p class="rbac-note">Agregar incorpora un permiso disponible; quitar desactiva solo su relación con este perfil; reactivar vuelve a habilitar una relación retirada. Puede deshacer cualquier cambio antes de revisar. Un permiso del catálogo inactivo no se puede administrar. Los cambios del perfil afectan a sus miembros; otro perfil puede conservar el permiso. Nada se aplica hasta que el DBA ejecute el SQL revisado.</p></details>
  <div class="rbac-field"><label for="perfilLoginResponsable">Login exacto del responsable</label><input id="perfilLoginResponsable" maxlength="120"><button type="button" id="perfilBuscarResponsable">Buscar responsable</button><p class="rbac-note">Persona existente del destino que queda en la auditoría. Buscarla no la autentica ni le asigna permisos.</p></div>
  <div class="rbac-field"><label for="perfilResponsable">ID del responsable en este destino</label><input id="perfilResponsable" type="number" min="1"><p class="rbac-note">Se completa al buscar el login. Debe corresponder a Gestión Documental en esta base.</p></div>
  <div class="rbac-field"><label for="perfilMotivo">Motivo del cambio</label><input id="perfilMotivo" maxlength="250"><p class="rbac-note">Obligatorio: explique la solicitud y su referencia en una sola línea. Se conserva en la auditoría privada de los cambios.</p></div>
  <button type="button" id="perfilPreparar">Preparar propuesta →</button></section>
  <section id="perfilRevision" hidden><div class="rbac-overline">2 · Revisión</div><h2>Revise los cambios del perfil</h2><p id="perfilResumenPlan" class="rbac-note"></p><div id="perfilDiff"></div><div id="perfilImpacto" class="rbac-note"></div><ul id="perfilAdvertencias"></ul>
  <label class="rbac-check"><input type="checkbox" id="perfilConfirmarRevision"><span>Revisé destino, perfil y acciones seleccionadas.</span></label>
  <label id="perfilConfirmarImpactoLabel" class="rbac-check" hidden><input type="checkbox" id="perfilConfirmarImpacto"><span>Revisé el impacto sobre los miembros y las vías alternativas de permisos.</span></label>
  <label id="perfilConfirmarReactivarLabel" class="rbac-check" hidden><input type="checkbox" id="perfilConfirmarReactivar"><span>Confirmo las reactivaciones de relaciones elegidas.</span></label>
  <p id="perfilBloqueo" class="rbac-warning" role="status" aria-live="polite"></p><details><summary>Detalle técnico para el DBA</summary><pre id="perfilDetallePlan" class="rbac-code"></pre></details>
  <button type="button" id="perfilEditar">← Editar</button> <button type="button" id="perfilExportar">Generar paquete SQL</button></section>
  <section id="perfilPaquete" hidden><div class="rbac-overline">3 · Paquete privado</div><h2>Archivos del perfil para el DBA</h2><p class="rbac-help">Cada SQL es autónomo y puede ejecutarse en una conexión distinta. Configure responsable y destinatario en el bloque editable del archivo que va a ejecutar. 00-prevalidacion.sql es un diagnóstico opcional y cierra su transacción. Elija 02-ensayo.sql para revertir (ROLLBACK) o 02-aplicacion.sql para guardar (COMMIT): cada alternativa inicia su transacción y vuelve a validar; no requiere ejecutar ni repetir 00. Ejecute el archivo completo en una conexión dedicada sin transacciones pendientes, con parada al primer error; si falla, ejecute ROLLBACK y no continúe hasta COMMIT. 03-verificacion.sql tiene su propio bloque de personas: use los valores aplicados. Regenerar paquetes anteriores; no mezclar fragmentos de distintos paquetes.</p>
  <div id="perfilArchivos" class="rbac-field-actions"></div><pre id="perfilContenidoArchivo" class="rbac-code"></pre><button type="button" id="perfilVerificar">Verificar datos aplicados externamente</button><pre id="perfilResultadoVerificacion" class="rbac-code" aria-live="polite"></pre><button type="button" id="perfilVolver">Volver al perfil</button></section>`;

  function invalidar(){plan=null;paquete=null;actualizarExportacion();}
  function mostrarEtapa(n){etapaActual=n;['perfilEdicion','perfilRevision','perfilPaquete'].forEach((id,i)=>el(id).hidden=i!==n);if(el('modoAsistente').value==='perfiles'){el('pasos').replaceChildren();['Perfil y permisos','Revisión','Paquete'].forEach((nombre,i)=>{const b=document.createElement('button');b.type='button';b.disabled=true;b.className='rbac-step'+(i===n?' rbac-step-active':'');b.textContent=(i+1)+'. '+nombre;el('pasos').append(b);});}}
  function actualizarCondiciones(){const crear=el('perfilOperacion').value==='crear';el('perfilNuevoDatos').hidden=!crear;el('perfilExistenteDatos').hidden=crear;actualizarControles();actualizarExportacion();}
  async function ejecutar(tarea){if(ocupado)return;ocupado=true;el('perfilError').hidden=true;host.querySelectorAll('button,input,select').forEach(e=>e.disabled=true);el('perfilListaPermisos').setAttribute('aria-busy','true');try{await inicioSesionLocal;if(!sesionLista)throw Error(errorSesionLocal||'Inicie una sesión nueva.');await tarea();}catch(e){el('perfilError').textContent=e.message;el('perfilError').hidden=false;el('perfilError').focus();}finally{ocupado=false;host.querySelectorAll('button,input,select').forEach(e=>e.disabled=false);el('perfilListaPermisos').setAttribute('aria-busy','false');actualizarCondiciones();}}
  function texto(id,max,{opcional=false}={}){const t=el(id).value.trim();if((!t&&!opcional)||t.length>max||/[\x00-\x1f\x7f]/.test(t)){el(id).focus();throw Error((el(id).labels?.[0]?.textContent||'Campo')+': complete un texto válido en una sola línea, máximo '+max+' caracteres.');}return t;}
  function opcion(select,value,label){const o=document.createElement('option');o.value=value;o.textContent=label;select.append(o);}
  async function todas(consulta){let page=1,items=[];while(true){const r=await consulta(page);items.push(...r.items);if(items.length>=r.total)return items;if(page++>=100)throw Error('El catálogo supera el límite de lectura.');}}
  function confirmarDescarte(){return !cambios.size||window.confirm('Hay '+cambios.size+' cambios pendientes. ¿Desea descartarlos y continuar?');}
  function limpiarConsulta(){cambios.clear();seleccionados.clear();permisos=[];perfilCargado=null;conexionCargada='';total=0;conteos={activo:0,ausente:0,inactivo:0};pagina=1;vista=el('perfilOperacion').value==='crear'?'ausente':'activo';el('perfilFiltro').value='';el('perfilModulo').replaceChildren();opcion(el('perfilModulo'),'','Todos los módulos');el('perfilSeleccionado').replaceChildren();renderizarPermisos();invalidar();el('perfilEstadoConsulta').textContent='Consulta pendiente para este destino.';}
  async function consultar(){
    if(!confirmarDescarte())return;limpiarConsulta();
    const connectionId=texto('perfilConexion',60);
    if(el('perfilOperacion').value==='mantener'){
      const lista=await todas(page=>solicitar('/local/perfiles/consultas',{connectionId,perfilCodigo:'',page,pageSize:200}));
      for(const p of lista)opcion(el('perfilSeleccionado'),p.codigo,p.nombre+' · '+p.codigo+(p.activo===1?'':' [inactivo]'));
      if(!lista.length)throw Error('No hay perfiles administrables en este destino.');
    }
    await cargarPerfil();
  }
  async function cargarPerfil(){
    cambios.clear();seleccionados.clear();permisos=[];perfilCargado=null;conexionCargada='';pagina=1;vista=el('perfilOperacion').value==='crear'?'ausente':'activo';el('perfilFiltro').value='';el('perfilModulo').value='';invalidar();
    await consultarPagina();
  }
  async function consultarPagina(){
    seleccionados.clear();
    if(vista==='pendientes'){renderizarPermisos();return;}
    const connectionId=texto('perfilConexion',60),perfilCodigo=el('perfilOperacion').value==='crear'?'':texto('perfilSeleccionado',80);
    permisos=[];el('perfilListaPermisos').textContent='Consultando página de permisos…';
    // La página anterior deja de ser seleccionable si falla la nueva consulta.
    total=0;actualizarControles();
    const r=await solicitar('/local/perfiles/catalogo',{connectionId,perfilCodigo,page:pagina,pageSize:tamanoPagina,buscar:texto('perfilFiltro',120,{opcional:true}),modulo:el('perfilModulo').value,estado:vista});
    if(r.total>0&&pagina>Math.ceil(r.total/tamanoPagina)){pagina=Math.ceil(r.total/tamanoPagina);await consultarPagina();return;}
    permisos=r.items;total=r.total;conteos=r.conteos;perfilCargado=r.perfil;conexionCargada=connectionId;operacionCargada=el('perfilOperacion').value;
    const modulo=el('perfilModulo').value;el('perfilModulo').replaceChildren();opcion(el('perfilModulo'),'','Todos los módulos');for(const m of r.modulos)opcion(el('perfilModulo'),m,m);el('perfilModulo').value=modulo;
    el('perfilEstadoConsulta').textContent=(perfilCargado?perfilCargado.nombre+' · '+(perfilCargado.activo===1?'activo':'inactivo: no se puede mantener'):'Catálogo para crear un perfil, incluso vacío')+' · auditoría '+(r.auditoriaDisponible?'compatible':'pendiente de revisión/instalación manual del DBA');
    renderizarPermisos();
  }
  function filasPendientes(){const filtro=normalizar(el('perfilFiltro').value),modulo=el('perfilModulo').value;return [...cambios.values()].map(c=>c.permiso).filter(p=>(!modulo||p.modulo===modulo)&&normalizar([p.codigo,p.nombre,p.modulo,p.descripcion].join(' ')).includes(filtro));}
  function filasVisibles(){return vista==='pendientes'?filasPendientes().slice((pagina-1)*tamanoPagina,pagina*tamanoPagina):permisos;}
  function administrable(p){return p.activo===1&&!cambios.has(p.codigo)&&(el('perfilOperacion').value==='crear'||perfilCargado?.activo===1);}
  function actualizarControles(){
    const listo=!!conexionCargada,filas=filasVisibles(),elegibles=filas.filter(administrable),n=seleccionados.size;
    for(const id of ['perfilAplicarFiltros','perfilLimpiarFiltros','perfilFiltro','perfilModulo','perfilVerPendientes','perfilRevisarPropuesta'])el(id).disabled=ocupado||!listo;
    for(const b of host.querySelectorAll('[data-vista]'))b.disabled=ocupado||!listo;
    el('perfilAnterior').disabled=ocupado||!listo||pagina<=1;el('perfilSiguiente').disabled=ocupado||!listo||pagina*tamanoPagina>=total;
    el('perfilSeleccionarPagina').disabled=ocupado||!listo||!elegibles.length;el('perfilSeleccionarPagina').checked=!!elegibles.length&&elegibles.every(p=>seleccionados.has(p.codigo));el('perfilSeleccionarPagina').indeterminate=n>0&&!el('perfilSeleccionarPagina').checked;
    el('perfilCantidadSeleccionados').textContent=n+' seleccionados en esta página';
    el('perfilAccionLote').textContent=({activo:'Preparar retiro',ausente:'Agregar seleccionados',inactivo:'Reactivar seleccionados'})[vista]||'Preparar cambios';
    el('perfilSeleccionSinPreparar').textContent=mensajeSeleccionSinPreparar();el('perfilSeleccionSinPreparar').hidden=!n;
    el('perfilPrepararSeleccion').textContent=el('perfilAccionLote').textContent+' ('+n+')';el('perfilPrepararSeleccion').hidden=!n;el('perfilPrepararSeleccion').disabled=ocupado||!listo||!n;
    el('perfilAccionLote').disabled=ocupado||!listo||!n;el('perfilCancelarSeleccion').disabled=ocupado||!n;
    el('perfilLote').hidden=vista==='pendientes';
    host.querySelectorAll('[data-permiso]').forEach(c=>{const p=filas.find(p=>p.codigo===c.dataset.permiso);c.disabled=ocupado||!p||!administrable(p);});
  }
  function renderizarPermisos(){
    if(vista==='pendientes'){total=filasPendientes().length;pagina=Math.max(1,Math.min(pagina,Math.ceil(total/tamanoPagina)||1));}
    const lista=el('perfilListaPermisos'),filas=filasVisibles();lista.replaceChildren();
    for(const b of host.querySelectorAll('[data-vista]')){const v=b.dataset.vista,n=v==='pendientes'?cambios.size:conteos[v];b.setAttribute('aria-pressed',String(v===vista));b.textContent=({activo:'Asignados',ausente:'Disponibles para agregar',inactivo:'Retirados',pendientes:'Cambios pendientes'})[v]+' ('+n+')';}
    if(!filas.length){const p=document.createElement('p');p.className='perfil-vacio';p.textContent=!conexionCargada?'Consulte el destino para explorar permisos.':vista==='pendientes'?'No hay cambios pendientes que coincidan con los filtros.':el('perfilFiltro').value||el('perfilModulo').value?'No hay permisos que coincidan. Limpie los filtros o cambie de vista.':({activo:'Este perfil no tiene permisos asignados. Abra Disponibles para agregar.',ausente:'No hay permisos disponibles para agregar en este catálogo.',inactivo:'Este perfil no tiene relaciones retiradas.'})[vista];lista.append(p);}
    else{
      const tabla=document.createElement('table');tabla.className='perfil-tabla';const caption=document.createElement('caption');caption.textContent='Permisos · '+({activo:'Asignados',ausente:'Disponibles para agregar',inactivo:'Retirados',pendientes:'Cambios pendientes'})[vista];caption.className='rbac-overline';tabla.append(caption);const head=document.createElement('thead'),hr=document.createElement('tr');for(const text of ['Elegir','Permiso','Módulo','Estado / propuesta']){const th=document.createElement('th');th.scope='col';th.textContent=text;hr.append(th);}head.append(hr);tabla.append(head);const body=document.createElement('tbody');
      for(const p of filas){const tr=document.createElement('tr'),sel=document.createElement('td'),nombre=document.createElement('td'),modulo=document.createElement('td'),estado=document.createElement('td'),c=cambios.get(p.codigo);tr.dataset.codigo=p.codigo;
        if(vista!=='pendientes'){const check=document.createElement('input');check.type='checkbox';check.dataset.permiso=p.codigo;check.setAttribute('aria-label','Seleccionar '+p.nombre+' · '+p.codigo);check.checked=seleccionados.has(p.codigo);check.disabled=!administrable(p);check.onchange=()=>{if(check.checked)seleccionados.add(p.codigo);else seleccionados.delete(p.codigo);actualizarControles();};sel.append(check);}else sel.textContent='•';
        const strong=document.createElement('strong'),code=document.createElement('small');strong.textContent=p.nombre;code.textContent=p.codigo;nombre.append(strong,code);if(p.descripcion){const details=document.createElement('details'),summary=document.createElement('summary'),desc=document.createElement('p');summary.textContent='Qué permite';desc.textContent=p.descripcion;details.append(summary,desc);nombre.append(details);}
        modulo.dataset.label='Módulo';modulo.textContent=p.modulo;estado.dataset.label='Estado';estado.append(document.createTextNode(nombresEstado[p.estado]+(p.activo===1?'':' · catálogo inactivo')));
        if(c){const propuesta=document.createElement('span'),undo=document.createElement('button');propuesta.className='perfil-pendiente';propuesta.textContent=nombresAccion[c.accion]+' pendiente';undo.type='button';undo.textContent='Deshacer';undo.setAttribute('aria-label','Deshacer '+p.codigo);undo.onclick=()=>{invalidar();cambios.delete(p.codigo);seleccionados.delete(p.codigo);renderizarPermisos();};estado.append(propuesta,undo);}
        tr.append(sel,nombre,modulo,estado);body.append(tr);
      }tabla.append(body);lista.append(tabla);
    }
    el('perfilPagina').textContent='Página '+pagina+' de '+(Math.ceil(total/tamanoPagina)||1)+' · '+total+' resultados';actualizarResumen();actualizarControles();
  }
  function actualizarResumen(){const n={agregar:0,quitar:0,reactivar:0};for(const c of cambios.values())n[c.accion]++;el('perfilResumenCambios').textContent='Propuesta sin aplicar · '+n.agregar+' para agregar · '+n.quitar+' para quitar · '+n.reactivar+' para reactivar · '+cambios.size+'/'+limiteCambios+' cambios';el('perfilContexto').textContent=conexionCargada?(perfilCargado?perfilCargado.nombre+' · '+perfilCargado.codigo:'Perfil nuevo')+' · '+el('perfilConexion').selectedOptions[0].textContent+' · '+conteos.activo+' permisos asignados':'Consulte un destino para comenzar.';}
  function prepararLote(){
    const filas=filasVisibles().filter(p=>seleccionados.has(p.codigo)&&administrable(p));if(!filas.length)return;
    if(cambios.size+filas.length>limiteCambios)throw Error('El lote supera el límite de100 cambios por propuesta. No se agregó ningún cambio de este lote. Quite selecciones o complete esta propuesta primero.');
    const accion=({activo:'quitar',ausente:'agregar',inactivo:'reactivar'})[vista];if(!accion)return;
    invalidar();for(const p of filas)cambios.set(p.codigo,{permisoCodigo:p.codigo,accion,estadoEsperado:p.estado,permiso:{...p}});seleccionados.clear();renderizarPermisos();
  }
  async function cambiarVista(nueva){vista=nueva;pagina=1;seleccionados.clear();await consultarPagina();}
  function mensajeSeleccionSinPreparar(){return seleccionados.size?'Hay '+seleccionados.size+(seleccionados.size===1?' permiso seleccionado':' permisos seleccionados')+' sin preparar. Pulse «'+el('perfilAccionLote').textContent+'» para preparar la selección, o «Limpiar selección» para descartarla. Marcar casillas no prepara cambios.':'';}
  async function preparar(){if(conexionCargada!==el('perfilConexion').value)throw Error('Consulte primero los perfiles y permisos de este destino.');if(seleccionados.size)throw Error(mensajeSeleccionSinPreparar());const operacion=el('perfilOperacion').value;const perfil=operacion==='crear'?{codigo:texto('perfilCodigoNuevo',80),nombre:texto('perfilNombreNuevo',120),descripcion:texto('perfilDescripcionNueva',250,{opcional:true})}:{codigo:texto('perfilSeleccionado',80)};const operador=Number(el('perfilResponsable').value);if(!Number.isSafeInteger(operador)||operador<=0)throw Error('Busque o complete el ID válido del responsable de este destino.');
    plan=await solicitar('/local/perfiles/planes',{connectionId:texto('perfilConexion',60),operacion,perfil,operadorGestionId:operador,motivo:texto('perfilMotivo',250),cambios:[...cambios.values()].map(({permisoCodigo,accion,estadoEsperado})=>({permisoCodigo,accion,estadoEsperado}))});mostrarRevision();mostrarEtapa(1);
  }
  function mostrarRevision(){el('perfilResumenPlan').textContent=plan.perfil.nombre+' · '+plan.perfil.codigo+' · '+plan.metadata.server+'/'+plan.metadata.database;el('perfilDiff').replaceChildren();const nombres={insertar:'Agregar',conservar:'Conservar',ausente:'Conservar ausencia',revocar:'Quitar',reactivar:'Reactivar'};for(const d of plan.diff.filter(d=>d.table==='adm_perfil'||d.table==='adm_perfil_permiso')){const p=document.createElement('p');p.className='rbac-note';p.textContent=(nombres[d.action]||d.action)+' · '+(d.details.permissionCode||d.details.fields?.codigo||'perfil');el('perfilDiff').append(p);}const impacto=plan.impactoPerfil;el('perfilImpacto').replaceChildren();const p=document.createElement('p');p.textContent=impacto.total+' miembros potencialmente afectados. Los tokens ya emitidos conservan sus claims hasta renovarse.';el('perfilImpacto').append(p);for(const c of impacto.cambios||[]){const item=document.createElement('p');item.textContent=c.permiso+': '+c.potenciales+' miembros; '+c.conservanPorOtroPerfil+' conservan por otro perfil; '+c.pierdenEnNuevaSesion+' pierden esta capacidad al resolver de nuevo sus permisos.';el('perfilImpacto').append(item);}el('perfilAdvertencias').replaceChildren();for(const aviso of plan.advertencias){const li=document.createElement('li');li.textContent=aviso;el('perfilAdvertencias').append(li);}for(const id of ['perfilConfirmarRevision','perfilConfirmarImpacto','perfilConfirmarReactivar'])el(id).checked=false;el('perfilConfirmarImpactoLabel').hidden=!plan.confirmacionesRequeridas.impactoCompartido;el('perfilConfirmarReactivarLabel').hidden=!plan.confirmacionesRequeridas.reactivacion;el('perfilDetallePlan').textContent=JSON.stringify(plan,null,2);actualizarExportacion();}
  function actualizarExportacion(){const b=el('perfilExportar');b.disabled=true;const aviso=el('perfilBloqueo');if(!plan){aviso.textContent='Prepare una propuesta vigente.';return;}if(!plan.aplicable){aviso.textContent='No se puede generar este mantenimiento: requiere auditoría compatible instalada por el DBA. Puede volver, conservar el borrador y consultar después de su revisión.';return;}const requeridas=plan.confirmacionesRequeridas,pendiente=!el('perfilConfirmarRevision').checked||(requeridas.impactoCompartido&&!el('perfilConfirmarImpacto').checked)||(requeridas.reactivacion&&!el('perfilConfirmarReactivar').checked);aviso.textContent=pendiente?'Complete las confirmaciones de esta revisión.':'Puede generar el paquete para revisión del DBA.';b.disabled=ocupado||pendiente;}
  async function exportar(){if(!plan)throw Error('Prepare un plan vigente.');paquete=await solicitar('/local/paquetes',{planId:plan.planId,revision:plan.revision,fingerprint:plan.fingerprint,confirmaciones:{revisionRevisada:el('perfilConfirmarRevision').checked,impactoCompartido:el('perfilConfirmarImpacto').checked,reactivacion:el('perfilConfirmarReactivar').checked}});el('perfilArchivos').replaceChildren();el('perfilContenidoArchivo').textContent='Seleccione un archivo para revisarlo.';el('perfilResultadoVerificacion').textContent='';for(const f of paquete.files){const a=document.createElement('a'),b=document.createElement('button');a.href='/local/paquetes/'+paquete.packageId+'/archivos/'+f.fileId;a.download=f.nombre;a.textContent='Descargar '+f.nombre;a.className='rbac-download';b.type='button';b.textContent='Ver '+f.nombre;b.onclick=()=>ejecutar(async()=>{const r=await fetch(a.href,{credentials:'same-origin'});if(!r.ok)throw Error('No fue posible leer el archivo de esta sesión.');const text=await r.text();el('perfilContenidoArchivo').textContent=f.mediaType==='text/html'?new DOMParser().parseFromString(text,'text/html').body.textContent:text;});el('perfilArchivos').append(a,b);}mostrarEtapa(2);}
  el('perfilConsultar').onclick=()=>ejecutar(consultar);
  el('perfilSeleccionado').onchange=()=>{if(!confirmarDescarte()){el('perfilSeleccionado').value=perfilCargado?.codigo||'';return;}ejecutar(cargarPerfil);};
  el('perfilConexion').onchange=()=>{if(!confirmarDescarte()){el('perfilConexion').value=conexionCargada;return;}limpiarConsulta();el('perfilResponsable').value='';el('perfilLoginResponsable').value='';};
  el('perfilOperacion').onchange=()=>{if(!confirmarDescarte()){el('perfilOperacion').value=operacionCargada;return;}operacionCargada=el('perfilOperacion').value;limpiarConsulta();actualizarCondiciones();};
  const aplicarFiltros=()=>ejecutar(async()=>{pagina=1;await consultarPagina();});
  el('perfilAplicarFiltros').onclick=aplicarFiltros;el('perfilModulo').onchange=aplicarFiltros;
  el('perfilFiltro').onkeydown=e=>{if(e.key==='Enter'){e.preventDefault();aplicarFiltros();}};
  el('perfilLimpiarFiltros').onclick=()=>{el('perfilFiltro').value='';el('perfilModulo').value='';aplicarFiltros();};
  for(const b of host.querySelectorAll('[data-vista]'))b.onclick=()=>ejecutar(()=>cambiarVista(b.dataset.vista));
  el('perfilVerPendientes').onclick=()=>ejecutar(()=>cambiarVista('pendientes'));
  el('perfilAnterior').onclick=()=>ejecutar(async()=>{pagina--;await consultarPagina();});el('perfilSiguiente').onclick=()=>ejecutar(async()=>{pagina++;await consultarPagina();});
  el('perfilSeleccionarPagina').onchange=()=>{seleccionados.clear();if(el('perfilSeleccionarPagina').checked)for(const p of filasVisibles().filter(administrable))seleccionados.add(p.codigo);host.querySelectorAll('[data-permiso]').forEach(c=>c.checked=seleccionados.has(c.dataset.permiso));actualizarControles();};
  el('perfilCancelarSeleccion').onclick=()=>{seleccionados.clear();renderizarPermisos();};el('perfilAccionLote').onclick=()=>ejecutar(prepararLote);
  el('perfilPrepararSeleccion').onclick=()=>ejecutar(prepararLote);
  el('perfilRevisarPropuesta').onclick=()=>ejecutar(preparar);
  el('perfilBuscarResponsable').onclick=()=>ejecutar(async()=>{const r=await solicitar('/local/consultas',{connectionId:texto('perfilConexion',60),operation:'usuario-exacto',parameters:{login:texto('perfilLoginResponsable',120)}});if(r.items.length!==1)throw Error('El login no identifica un responsable único del destino.');el('perfilResponsable').value=r.items[0].id_Remit_Dest_Int;invalidar();});el('perfilPreparar').onclick=()=>ejecutar(preparar);el('perfilExportar').onclick=()=>ejecutar(exportar);el('perfilEditar').onclick=()=>{invalidar();mostrarEtapa(0);};el('perfilVolver').onclick=()=>{invalidar();mostrarEtapa(0);};el('perfilVerificar').onclick=()=>ejecutar(async()=>{if(!plan||!paquete)throw Error('Genere primero el paquete de este plan.');const r=await solicitar('/local/verificaciones',{planId:plan.planId,revision:plan.revision});el('perfilResultadoVerificacion').textContent=JSON.stringify(r,null,2);});
  for(const id of ['perfilConfirmarRevision','perfilConfirmarImpacto','perfilConfirmarReactivar'])el(id).onchange=actualizarExportacion;
  el('perfilEdicion').addEventListener('input',e=>{if(['perfilCodigoNuevo','perfilNombreNuevo','perfilDescripcionNueva','perfilResponsable','perfilLoginResponsable','perfilMotivo'].includes(e.target.id))invalidar();});
  window.addEventListener('beforeunload',e=>{if(cambios.size&&!paquete){e.preventDefault();e.returnValue='';}});
  const selector=el('modoAsistente'),anterior=selector.onchange;selector.onchange=function(e){anterior?.call(this,e);const activo=this.value==='perfiles';host.hidden=!activo;if(activo){el('flujoPortable').hidden=true;el('flujoLocal').hidden=true;mostrarEtapa(etapaActual);}};
  renderizarPermisos();actualizarCondiciones();inicioSesionLocal.then(()=>{if(sesionLista){for(const c of conexiones)opcion(el('perfilConexion'),c.connectionId,c.label);}});
})();
