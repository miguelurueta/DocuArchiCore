/* Interfaz nativa: definicion portable separada de personas y conexiones. */
(() => {
  'use strict';
  const host=document.getElementById('flujoPortable');
  const el=id=>document.getElementById(id);
  let definicion=null, revision=null, paquete=null, fase=0, ocupado=false, destinos=[], menuDestino=[], menuDestinoConexion='', catalogoCargado='ocr', opcionIncorporada=null;
  let perfilesConsultados=[],perfilesConsultaConexion='',perfilCandidato=null;
  const descripcionPerfilPredeterminada='Permisos de navegacion declarados en esta plantilla; APIs validan sus propios permisos';
  const paneles=['portableDefinicion','portableDestino','portableRevision','portablePaquete'];
  const labels=['Definición','Destino','Revisión','Paquete'];
  host.innerHTML=`
  <div id="portableError" class="rbac-error" role="alert" tabindex="-1" hidden></div>
  <section id="portableDefinicion"><div class="rbac-overline">1 · Definición reutilizable</div><h2>¿Qué menú desea preparar?</h2>
  <p class="rbac-help">Defina las opciones una vez y genere un plan nuevo al consultar cada destino. Aquí no se eligen personas.</p>
  <p class="rbac-note"><a id="guiaRelacionesManual" href="ayuda-perfiles.html#guia-relaciones" target="_blank" rel="noopener noreferrer">Empieza aquí: cómo se relacionan usuario, perfil, permisos y nodos</a>.</p>
  <p class="rbac-note"><a id="politicaPermisosManual" href="ayuda-perfiles.html#politica-visibilidad" target="_blank" rel="noopener noreferrer">Cómo se muestran menús y submenús: política con once ejemplos claros</a>.</p>
  <p class="rbac-note">Ejemplos paso a paso: <a href="ayuda-perfiles.html#ejemplo-ocr" target="_blank" rel="noopener noreferrer">Preparar perfil OCR</a> · <a id="ejemploModuloNuevo" href="ayuda-perfiles.html#ejemplo-modulo-nuevo" target="_blank" rel="noopener noreferrer">Crear un módulo nuevo con menú y perfil</a> · <a id="ejemploModuloExistente" href="ayuda-perfiles.html#ejemplo-modulo-existente" target="_blank" rel="noopener noreferrer">Agregar pantallas o subgrupos a un módulo existente</a>.</p>
  <div class="rbac-field"><label for="portableCatalogo">Punto de partida</label><select id="portableCatalogo"><option value="ocr">OCR de almacenamiento</option><option value="nuevo">Un módulo nuevo</option></select></div>
  <button type="button" id="portableCargar">Cargar definición</button>
  <p class="rbac-note">El punto de partida se carga al seleccionarlo y reemplaza la propuesta. Cargar definición permite reiniciarlo. Para un módulo nuevo, agregue sus opciones y compruebe el resumen antes de continuar.</p>
  <div class="rbac-field"><label for="portableArchivo">Importar plantilla JSON</label><input id="portableArchivo" type="file" accept=".json,application/json"></div>
  <details id="portableConstructor"><summary>Agregar una opción personalizada</summary>
  <div class="rbac-field"><label for="portableNombre">Nombre visible</label><input id="portableNombre" maxlength="70"></div>
  <div class="rbac-field"><label for="portableCodigo">Código estable del menú</label><input id="portableCodigo" placeholder="ADM-MI-MENU-01" maxlength="70"></div>
  <div class="rbac-field"><label for="portableConexionUbicacion">Instalación para consultar ubicaciones</label><select id="portableConexionUbicacion"><option value="">Seleccione una instalación para consultar sus grupos</option></select><button type="button" id="portableConsultarUbicaciones">Consultar grupos de la base de datos</button></div>
  <p id="portableEstadoUbicacion" class="rbac-note" role="status" aria-live="polite">Puede elegir Administrador o un grupo de la definición. Para consultar grupos existentes, seleccione una instalación.</p>
  <div class="rbac-field"><label for="portableUbicacion">¿Dónde desea agregar esta opción?</label><select id="portableUbicacion"></select></div>
  <div class="rbac-field-detail"><strong>Opciones en la ubicación elegida</strong><ul id="portableContenidoUbicacion"></ul></div>
  <div class="rbac-field"><label for="portablePadre">Código del contenedor padre</label><input id="portablePadre" value="ADM-PR-00" maxlength="70"></div>
  <div class="rbac-field"><label for="portableTipo">Tipo</label><select id="portableTipo"><option value="pantalla">Pantalla</option><option value="contenedor">Contenedor</option></select></div>
  <div class="rbac-field"><label for="portableRuta">Ruta de pantalla</label><input id="portableRuta" placeholder="/dashboard/administrador/mi-opcion" maxlength="300"></div>
  <div class="rbac-field"><label for="portableIcono">Icono</label><select id="portableIcono"><option value="fa-solid fa-file-lines">Documento</option><option value="fa-solid fa-gears">Configuración</option><option value="fa-solid fa-users">Personas</option><option value="fa-solid fa-clock-rotate-left">Historial</option><option value="fa-solid fa-shield-halved">Administración</option></select></div>
  <div class="rbac-field"><label for="portableOrden">Orden entre hermanos</label><input id="portableOrden" type="number" min="0" max="9999" value="10"></div>
  <div class="rbac-field"><label for="portablePermiso">Código del permiso de navegación</label><input id="portablePermiso" placeholder="ADM_MI_MENU_CONSULTA" maxlength="120"></div>
  <button type="button" id="portableAgregar">Agregar a la definición</button>
  <button type="button" id="portableDescartarOpcion">Descartar campos de esta opción</button></details>
  <details id="portablePerfilPanel" open><summary>Preparar también un perfil de navegación (opcional)</summary>
  <p class="rbac-help">Puede preparar menús sin perfiles. Un perfil agrupa permisos; elegirlo aquí no asigna personas.</p>
  <div class="rbac-field"><label for="portablePerfilModo">Definición del perfil</label><select id="portablePerfilModo"><option value="ninguno">No incluir perfil</option><option value="definir">Crear o conservar equivalente</option><option value="requerir">Reutilizar perfil existente</option></select></div>
  <p id="portableEstadoPerfil" class="rbac-note" role="status" aria-live="polite"></p>
  <div id="portablePerfilDatos" hidden>
  <div class="rbac-field"><label for="portablePerfilConexion">Instalación para consultar perfiles</label><select id="portablePerfilConexion"><option value="">Seleccione una instalación</option></select><button type="button" id="portableConsultarPerfiles">Consultar perfiles existentes</button></div>
  <p id="portableEstadoConsultaPerfiles" class="rbac-note" role="status" aria-live="polite">Seleccione una instalación y consulte sus perfiles. La consulta ayuda a elegir; el destino final se comprobará después.</p>
  <div class="rbac-field"><label for="portablePerfilFiltro">Buscar perfil por nombre, código o descripción</label><input id="portablePerfilFiltro" maxlength="120" placeholder="Por ejemplo, Administrador u OCR"></div>
  <div class="rbac-field"><label for="portablePerfilExistente">Perfiles existentes para elegir</label><select id="portablePerfilExistente"><option value="">Consulte primero una instalación</option></select></div>
  <p id="portableDetallePerfilExistente" class="rbac-note" role="status" aria-live="polite">Elegir un candidato no certifica equivalencia. Puede también escribir un código manualmente; Incluir perfil es el paso que lo declara en la plantilla.</p>
  <div class="rbac-field"><label for="portablePerfilCodigo">Código del perfil</label><input id="portablePerfilCodigo" value="ADMIN_MENU_CONSULTA" maxlength="80"></div>
  <div class="rbac-field"><label for="portablePerfilNombre">Nombre al definir perfil</label><input id="portablePerfilNombre" value="Consulta del menu administrativo" maxlength="120"></div>
  <div class="rbac-field"><label for="portablePerfilDescripcion">Descripción al definir perfil</label><input id="portablePerfilDescripcion" maxlength="250" value="${descripcionPerfilPredeterminada}"></div>
  <p class="rbac-note">Incluir perfil reúne los permisos declarados en este momento. Si después agregas otras opciones, vuelve a incluir el perfil para recoger sus permisos.</p>
  <button type="button" id="portableAgregarPerfil">Incluir perfil</button></div></details>
  <p id="portablePendientes" class="rbac-warning" role="status" aria-live="polite"></p>
  <div id="portableResumen" class="rbac-note" aria-live="polite"></div><pre id="portableArbolDefinicion" class="rbac-code"></pre>
  <details><summary>Definición JSON avanzada</summary><label for="portableJson">Contenido portable</label><textarea id="portableJson" rows="15" spellcheck="false" style="width:100%;box-sizing:border-box"></textarea><p class="rbac-note">Las colecciones permiten varios menús y perfiles. No escriba IDs, usuarios, conexiones ni SQL. Versionar el módulo no actualiza automáticamente registros diferentes en destino: se informan como conflicto.</p></details>
  <div class="rbac-field-actions"><button type="button" id="portableDescargar">Validar y descargar JSON</button><button type="button" id="portableContinuar">Preparar en un destino →</button></div></section>
  <section id="portableDestino" hidden><div class="rbac-overline">2 · Datos del destino</div><h2>¿Dónde preparará este menú?</h2>
  <div class="rbac-field"><label for="portableConexion">Conexión aprobada</label><select id="portableConexion"></select></div><p id="portableBase" class="rbac-note"></p>
  <div class="rbac-field"><label for="portableLoginOperador">Login exacto del responsable</label><input id="portableLoginOperador" autocomplete="off" maxlength="120"><button type="button" id="portableBuscarOperador">Buscar responsable</button></div>
  <div class="rbac-field"><label for="portableOperador">ID del responsable en este destino</label><input id="portableOperador" type="number" min="1" max="2147483647"></div>
  <div class="rbac-field"><label for="portableMotivo">Motivo</label><textarea id="portableMotivo" maxlength="250" rows="3"></textarea></div>
  <p class="rbac-note">MySQL asignará automáticamente los IDs de los menús nuevos al aplicar el SQL. El asistente relaciona padres, hijos y permisos por sus códigos estables.</p>
  <section id="portablePrueba" hidden><label class="rbac-check"><input id="portableAsignar" type="checkbox"><span>Asignar un usuario para probar (opcional)</span></label>
  <div id="portableAsignacionCampos" hidden><div class="rbac-field"><label for="portablePerfilAsignar">Perfil de la plantilla</label><select id="portablePerfilAsignar"></select></div>
  <div class="rbac-field"><label for="portableLoginUsuario">Login exacto del destinatario</label><input id="portableLoginUsuario" autocomplete="off" maxlength="120"><button type="button" id="portableBuscarUsuario">Buscar usuario</button></div>
  <div class="rbac-field"><label for="portableUsuario">ID del destinatario en este destino</label><input id="portableUsuario" type="number" min="1" max="2147483647"></div>
  <label class="rbac-check"><input id="portableReactivar" type="checkbox"><span>Proponer reactivación si su asignación está revocada</span></label><p class="rbac-note">Se pedirá confirmación en revisión. Sin esta opción, una asignación revocada permanece así.</p></div></section>
  <div class="rbac-field-actions"><button type="button" id="portableVolverDef">← Definición</button><button type="button" id="portablePlanificar">Preparar propuesta</button></div></section>
  <section id="portableRevision" hidden><div class="rbac-overline">3 · Revisión</div><h2>Revise el resultado propuesto</h2><p id="portableEstado" class="rbac-warning"></p><pre id="portableArbol" class="rbac-code"></pre><div id="portableCambios"></div><pre id="portableImpacto" class="rbac-code"></pre>
  <details><summary>Detalle técnico para el DBA</summary><pre id="portableDetalle" class="rbac-code"></pre></details>
  <label class="rbac-check"><input id="portableConfirmarRevision" type="checkbox"><span>Revisé destino, jerarquía, permisos y perfiles.</span></label>
  <label id="portableImpactoLabel" class="rbac-check" hidden><input id="portableConfirmarImpacto" type="checkbox"><span>Revisé miembros afectados y permisos adicionales de los perfiles.</span></label>
  <label id="portableReactivarLabel" class="rbac-check" hidden><input id="portableConfirmarReactivar" type="checkbox"><span>Confirmo la reactivación de la asignación de prueba.</span></label>
  <div id="portableDisponibilidadSql" class="rbac-warning" role="status" aria-live="polite"><p id="portableMotivoBloqueoSql"></p></div>
  <div class="rbac-field-actions"><button type="button" id="portableVolverDestino">← Destino</button><button type="button" id="portableExportar" aria-describedby="portableMotivoBloqueoSql">Generar paquete SQL</button></div></section>
  <section id="portablePaquete" hidden><div class="rbac-overline">4 · Paquete privado</div><h2>Archivos para revisión del DBA</h2><p class="rbac-help">Cada SQL es autónomo y puede ejecutarse en una conexión distinta. Configure responsable y destinatario en el bloque editable del archivo que va a ejecutar. 00-prevalidacion.sql es un diagnóstico opcional y cierra su transacción. Elija 02-ensayo.sql para revertir (ROLLBACK) o 02-aplicacion.sql para guardar (COMMIT): cada alternativa inicia su transacción y vuelve a validar; no requiere ejecutar ni repetir 00. Ejecute el archivo completo en una conexión dedicada sin transacciones pendientes, con parada al primer error; si falla, ejecute ROLLBACK y no continúe hasta COMMIT. 03-verificacion.sql tiene su propio bloque de personas: use los valores aplicados. Regenerar paquetes anteriores; no mezclar fragmentos de distintos paquetes.</p><div id="portableArchivos" class="rbac-field-actions"></div><pre id="portableContenido" class="rbac-code"></pre><button type="button" id="portableVerificar">Verificar registros después de la aplicación</button><pre id="portableVerificacion" class="rbac-code" aria-live="polite"></pre><button type="button" id="portableNuevo">Volver a la definición</button></section>`;
  window.DocuArchiAyuda.instalarAyudaFormulario();
  function limpiarErrorCampo(campo){
    if(!campo?.id)return;
    const id=campo.id+'-error',descripciones=(campo.getAttribute('aria-describedby')||'').split(/\s+/).filter(v=>v&&v!==id);
    el(id)?.remove();campo.removeAttribute('aria-invalid');
    if(descripciones.length)campo.setAttribute('aria-describedby',descripciones.join(' '));else campo.removeAttribute('aria-describedby');
  }
  function rechazarCampo(id,mensaje){const fallo=new Error(mensaje);fallo.campoId=id;throw fallo;}
  function nombreCampo(id){return el(id).labels?.[0]?.textContent.trim()||'Este campo';}
  function textoCampo(id,maximo,{opcional=false,patron=null,formato=''}={}){
    const valor=el(id).value.trim(),nombre=nombreCampo(id);
    if(!valor&&!opcional)rechazarCampo(id,nombre+': complete este campo.');
    if(valor.length>maximo)rechazarCampo(id,nombre+': use como máximo '+maximo+' caracteres.');
    if(/[\x00-\x1F\x7F]/.test(valor))rechazarCampo(id,nombre+': escriba el texto en una sola línea, sin caracteres de control.');
    if(valor&&patron&&!patron.test(valor))rechazarCampo(id,nombre+': '+formato);
    return valor;
  }
  function sincronizarCondiciones(){
    const modo=el('portablePerfilModo').value,sinPerfil=modo==='ninguno',cantidad=definicion?.perfiles?.length||0;
    el('portableRuta').disabled=el('portableTipo').value==='contenedor';
    el('portablePerfilDatos').hidden=sinPerfil;el('portablePerfilCodigo').disabled=ocupado||sinPerfil;el('portablePerfilNombre').disabled=ocupado||modo!=='definir';el('portablePerfilDescripcion').disabled=ocupado||modo!=='definir';el('portableAgregarPerfil').disabled=ocupado||sinPerfil;
    el('portablePerfilConexion').disabled=ocupado||sinPerfil;el('portableConsultarPerfiles').disabled=ocupado||sinPerfil||!el('portablePerfilConexion').value;
    const catalogoVigente=!!perfilesConsultaConexion&&perfilesConsultaConexion===el('portablePerfilConexion').value;
    el('portablePerfilFiltro').disabled=ocupado||sinPerfil||!catalogoVigente;el('portablePerfilExistente').disabled=ocupado||sinPerfil||!catalogoVigente||!perfilesConsultados.length;
    el('portableAsignar').disabled=ocupado||cantidad===0;
    el('portableEstadoPerfil').textContent=cantidad?`La plantilla declara ${cantidad} perfil(es). No incluir perfil retira todas esas declaraciones de esta propuesta; no modifica perfiles existentes en la base.`:sinPerfil?'No incluir perfil: se prepararán el menú y sus permisos de navegación, sin declarar perfiles ni asignar usuarios.':'Todavía no hay perfiles declarados. Complete los datos y pulse Incluir perfil para incorporarlo a la propuesta.';
    el('portableConsultarUbicaciones').disabled=ocupado||!el('portableConexionUbicacion').value;
    actualizarBorradores();
  }
  function error(e){
    el('portableError').textContent=e.message;el('portableError').hidden=false;
    const campo=e.campoId&&el(e.campoId);
    if(!campo){el('portableError').focus();return;}
    limpiarErrorCampo(campo);const aviso=document.createElement('p');aviso.id=campo.id+'-error';aviso.className='rbac-error-campo';aviso.textContent=e.message;campo.after(aviso);
    campo.setAttribute('aria-invalid','true');campo.setAttribute('aria-describedby',((campo.getAttribute('aria-describedby')||'')+' '+aviso.id).trim());
    for(let padre=campo.parentElement;padre&&padre!==host;padre=padre.parentElement)if(padre.tagName==='DETAILS')padre.open=true;
  }
  async function ejecutar(tarea){
    if(ocupado)return;ocupado=true;el('portableError').hidden=true;
    host.querySelectorAll('[aria-invalid="true"]').forEach(limpiarErrorCampo);
    host.querySelectorAll('button,input,select,textarea').forEach(b=>b.disabled=true);let campoError=null;
    try{await tarea();}catch(e){error(e);campoError=e.campoId&&el(e.campoId);}
    finally{ocupado=false;host.querySelectorAll('button,input,select,textarea').forEach(b=>b.disabled=false);sincronizarCondiciones();actualizarEstadoExportacion();if(campoError){campoError.focus();campoError.scrollIntoView({block:'center',behavior:'smooth'});}}
  }
  function etapa(n){fase=n;paneles.forEach((id,i)=>el(id).hidden=i!==n);const nav=el('pasos');if(el('modoAsistente').value==='plantillas'){nav.replaceChildren();labels.forEach((label,i)=>{const b=document.createElement('button');b.type='button';b.className='rbac-step'+(i===n?' rbac-step-active':'');b.textContent=`${i+1}. ${label}`;b.disabled=true;nav.append(b);});}host.querySelector(`#${paneles[n]} h2`)?.focus();}
  function invalidarPortable(){revision=null;paquete=null;el('portableVerificacion').textContent='';actualizarEstadoExportacion();}
  function mostrarDefinicion(value,{sincronizarPerfil=false}={}){definicion=structuredClone(value);el('portableJson').value=JSON.stringify(definicion,null,2);invalidarPortable();el('portableResumen').textContent=`${value.modulo.codigo} · ${value.modulo.version} · ${value.menus.length} opciones · ${value.perfiles.length} perfiles · sin personas`;el('portableArbolDefinicion').textContent=value.menus.map(m=>`${m.padreValueNode} → ${m.nombre} (${m.valueNode})`).join('\n');sincronizarSelectorPadres();sincronizarDatosPerfil(value,sincronizarPerfil);}

  /** Refleja perfiles cargados sin eliminar importaciones ni aplicar un borrador de campos. */
  function sincronizarDatosPerfil(plantilla,reiniciar=false){
    const perfiles=plantilla?.perfiles||[];
    if(reiniciar||(el('portablePerfilModo').value==='ninguno'&&perfiles.length)){
      const primero=perfiles[0];el('portablePerfilModo').value=primero?.modo||'ninguno';
      perfilCandidato=null;el('portablePerfilExistente').value='';
      if(primero){el('portablePerfilCodigo').value=primero.codigo;el('portablePerfilNombre').value=primero.nombre||'';el('portablePerfilDescripcion').value=primero.descripcion??descripcionPerfilPredeterminada;}
    }
    if(!perfiles.length){el('portableAsignar').checked=false;el('portableAsignacionCampos').hidden=true;el('portableUsuario').value='';el('portableLoginUsuario').value='';el('portableReactivar').checked=false;el('portablePerfilAsignar').replaceChildren();}
    sincronizarCondiciones();
  }

  /** Omite perfiles solo en la propuesta, despues de validar, sin revocar registros del destino. */
  async function cambiarModoPerfil(){
    invalidarPortable();
    if(el('portablePerfilModo').value!=='ninguno'){sincronizarCondiciones();if(el('portablePerfilConexion').value&&perfilesConsultaConexion!==el('portablePerfilConexion').value)await consultarPerfilesExistentes();return;}
    try{
      const propuesta=desdeEditor();if(!Array.isArray(propuesta.perfiles))rechazarCampo('portableJson','Contenido portable: revise la colección de perfiles antes de omitirla.');
      if(propuesta.perfiles.length||(definicion?.perfiles?.length||0)){propuesta.perfiles=[];await validarEditor({plantilla:JSON.stringify(propuesta),sincronizarPerfil:true});}
      else sincronizarDatosPerfil(propuesta,true);
    }catch(fallo){sincronizarDatosPerfil(definicion,true);throw fallo;}
  }
  const nueva=()=>({version:1,modulo:{codigo:'ADMIN_PERSONALIZADO',version:'1.0.0',nombre:'Menús administrativos'},menus:[],permisos:[{modo:'requerir',codigo:'ADM_MENU_VER'}],perfiles:[],enlacesMenu:[],ordenExistente:[]});
  function numero(id,minimo=1,maximo=2147483647){const texto=el(id).value.trim(),valor=Number(texto);if(!texto||!Number.isSafeInteger(valor)||valor<minimo||valor>maximo)rechazarCampo(id,nombreCampo(id)+': ingrese un número entero entre '+minimo+' y '+maximo+'.');return valor;}
  function desdeEditor(){try{return JSON.parse(el('portableJson').value);}catch{rechazarCampo('portableJson','Contenido portable: revise la sintaxis JSON de la definición avanzada.');}}
  async function validarEditor({plantilla=el('portableJson').value,sincronizarPerfil=false}={}){await inicioSesionLocal;if(!sesionLista)throw new Error(errorSesionLocal||'Vuelva a iniciar el asistente para abrir una sesión local.');const result=await solicitar('/local/plantillas/validaciones',{plantilla});mostrarDefinicion(result.plantillaNormalizada,{sincronizarPerfil});return result;}
  /** Carga la selección inmediatamente; ante un fallo conserva la definición y su origen anteriores. */
  async function cargarCatalogo(){
    const elegido=el('portableCatalogo').value;
    try{
      if(elegido==='importada')rechazarCampo('portableCatalogo','La plantilla importada ya está cargada. Seleccione OCR o Un módulo nuevo para reiniciar la propuesta.');
      let plantilla;
      if(elegido==='nuevo')plantilla=nueva();
      else{const r=await fetch('/local/catalogo/administracion-ocr',{credentials:'same-origin'});if(!r.ok)throw new Error('No fue posible cargar el catálogo incluido.');plantilla=await r.json();}
      opcionIncorporada=null;mostrarDefinicion(plantilla,{sincronizarPerfil:true});catalogoCargado=elegido;
      el('portableCatalogo').querySelector('option[value="importada"]')?.remove();
      if(elegido==='nuevo')el('portableConstructor').open=true;
    }catch(fallo){el('portableCatalogo').value=catalogoCargado;throw fallo;}
  }

  const camposOpcion=['portableNombre','portableCodigo','portablePadre','portableTipo','portableRuta','portableIcono','portableOrden','portablePermiso'];
  /** Identifica diferencias respecto de los campos incorporados con éxito, sin incorporar automáticamente. */
  function huellaOpcion(){return JSON.stringify(camposOpcion.map(id=>el(id).value.trim()));}
  function hayOpcionPendiente(){return ['portableNombre','portableCodigo','portableRuta','portablePermiso'].some(id=>el(id).value.trim())&&huellaOpcion()!==opcionIncorporada;}
  function hayPerfilPendiente(plantilla=definicion){
    const modo=el('portablePerfilModo').value;if(modo==='ninguno')return false;
    const perfil=plantilla?.perfiles?.find(p=>p.codigo===el('portablePerfilCodigo').value.trim());
    return !perfil||perfil.modo!==modo||(modo==='definir'&&(perfil.nombre!==el('portablePerfilNombre').value.trim()||perfil.descripcion!==el('portablePerfilDescripcion').value.trim()));
  }
  function actualizarBorradores(){
    const pendientes=[];
    if(hayOpcionPendiente())pendientes.push('Tiene campos de una opción pendientes. Pulse Agregar a la definición para incluirla, o Descartar campos de esta opción para omitir el borrador.');
    if(hayPerfilPendiente())pendientes.push('Tiene un perfil pendiente. Pulse Incluir perfil, o elija No incluir perfil.');
    el('portablePendientes').textContent=pendientes.join(' ');el('portablePendientes').hidden=pendientes.length===0;
  }
  /** Evita descargar o planificar una definición que omita el borrador visible. */
  function comprobarBorradores(){
    if(hayOpcionPendiente())rechazarCampo('portableAgregar','La opción escrita todavía no está en la propuesta. Pulse Agregar a la definición o Descartar campos de esta opción antes de continuar o descargar.');
    if(hayPerfilPendiente(desdeEditor()))rechazarCampo('portableAgregarPerfil','El perfil escrito todavía no está incorporado. Pulse Incluir perfil o elija No incluir perfil antes de continuar o descargar.');
  }
  function descartarCamposOpcion(){
    for(const id of ['portableNombre','portableCodigo','portableRuta','portablePermiso'])el(id).value='';
    el('portablePadre').value='ADM-PR-00';el('portableTipo').value='pantalla';el('portableIcono').value='fa-solid fa-file-lines';el('portableOrden').value='10';
    opcionIncorporada=null;sincronizarSelectorPadres();sincronizarCondiciones();
  }
  async function consultar(operation,parameters={}){const items=[];let page=1,total=0;do{const r=await solicitar('/local/consultas',{connectionId:el('portableConexion').value,operation,parameters:{...parameters,page,pageSize:200}});items.push(...r.items);total=r.total;page++;if(page>101)throw new Error('El catálogo supera el límite de lectura.');}while(items.length<total);return items;}
  function opcion(select,value,label){const n=document.createElement('option');n.value=value;n.textContent=label;select.append(n);}

  /** Retira datos de consulta sin borrar la plantilla ni el borrador escrito por el operador. */
  function limpiarConsultaPerfiles(){perfilesConsultados=[];perfilesConsultaConexion='';perfilCandidato=null;el('portablePerfilFiltro').value='';el('portablePerfilExistente').replaceChildren();opcion(el('portablePerfilExistente'),'','Consulte primero una instalación');el('portableDetallePerfilExistente').textContent='Elegir un candidato no certifica equivalencia. Puede escribir un código manualmente; la plantilla y los campos escritos se conservan.';sincronizarCondiciones();}
  /** Consulta todas las paginas del catalogo autorizado; no publica resultados parciales. */
  async function consultarPerfilesExistentes(){
    const connectionId=textoCampo('portablePerfilConexion',60);limpiarConsultaPerfiles();el('portableEstadoConsultaPerfiles').textContent='Consultando perfiles existentes…';
    try{
      const filas=[];let page=1,total=-1;
      do{const r=await solicitar('/local/consultas',{connectionId,operation:'perfiles',parameters:{page,pageSize:200}});if(total!==-1&&r.total!==total)throw new Error('El catálogo cambió durante la consulta. Vuelva a consultar.');total=r.total;if(total>20000||(!r.items.length&&filas.length<total))throw new Error('La consulta no está completa o supera el límite operativo. Revise el catálogo antes de reintentar.');filas.push(...r.items);page++;if(page>101&&filas.length<total)throw new Error('El catálogo supera el límite de lectura.');}while(filas.length<total);
      if(el('portablePerfilConexion').value!==connectionId)return;
      perfilesConsultados=filas.filter(p=>p.codigo!=='ADMIN_SEGURIDAD_RBAC').map(p=>({codigo:p.codigo,nombre:p.nombre,descripcion:p.descripcion,activo:p.activo}));perfilesConsultaConexion=connectionId;renderizarPerfilesConsultados();
    }catch(fallo){limpiarConsultaPerfiles();el('portableEstadoConsultaPerfiles').textContent='No se pudo completar la consulta. Se retiró la lista anterior; la plantilla y sus campos se conservan. Vuelva a consultar.';throw fallo;}
  }
  /** Filtra candidatos como texto y limita opciones visibles sin perder una seleccion explicita. */
  function renderizarPerfilesConsultados(){
    const normalizar=t=>String(t||'').normalize('NFD').replace(/[\u0300-\u036f]/g,'').toLocaleLowerCase(),filtro=normalizar(el('portablePerfilFiltro').value);
    const filas=perfilesConsultados.filter(p=>normalizar([p.codigo,p.nombre,p.descripcion].join(' ')).includes(filtro)).sort((a,b)=>a.nombre.localeCompare(b.nombre)||a.codigo.localeCompare(b.codigo)),visibles=filas.slice(0,100),select=el('portablePerfilExistente');
    select.replaceChildren();opcion(select,'','Elija un perfil consultado o escriba su código');
    if(perfilCandidato&&!visibles.some(p=>p.codigo===perfilCandidato.codigo))visibles.unshift(perfilCandidato);
    for(const p of visibles){opcion(select,p.codigo,p.nombre+' · '+p.codigo+(p.activo===1?' · activo':' · inactivo: no utilizable'));select.lastElementChild.disabled=p.activo!==1;}
    if(perfilCandidato)select.value=perfilCandidato.codigo;
    const c=destinos.find(c=>c.connectionId===perfilesConsultaConexion);el('portableEstadoConsultaPerfiles').textContent=(c?.label||perfilesConsultaConexion)+' · '+perfilesConsultados.length+' perfiles consultados. '+filas.length+' coinciden'+(filas.length>100?'; mostrando los primeros100. Afine la búsqueda para encontrar otros.':'.')+' No se certifica equivalencia hasta preparar el destino.';
    sincronizarCondiciones();
  }
  /** Copia solamente datos de perfil a campos visibles; Incluir conserva el control explicito. */
  function seleccionarPerfilExistente(){
    const codigo=el('portablePerfilExistente').value;
    if(!codigo){perfilCandidato=null;return;}
    const p=perfilesConsultaConexion===el('portablePerfilConexion').value&&perfilesConsultados.find(p=>p.codigo===codigo);
    if(!p||p.activo!==1||p.codigo==='ADMIN_SEGURIDAD_RBAC')rechazarCampo('portablePerfilExistente','Seleccione un perfil activo del catálogo vigente.');
    perfilCandidato=p;el('portablePerfilCodigo').value=p.codigo;el('portablePerfilNombre').value=p.nombre;el('portablePerfilDescripcion').value=p.descripcion??'';
    el('portableDetallePerfilExistente').textContent='Elegido: '+p.nombre+' · '+p.codigo+'. Descripción: '+(p.descripcion||'(sin descripción)')+'. Reutilizar conserva sus permisos adicionales; Crear o conservar equivalente exige compatibilidad en el destino. Pulse Incluir perfil para declararlo.';
    invalidarPortable();actualizarBorradores();
  }

  /** Ofrece solo contenedores ADM visibles con una cadena completa y sin ciclos hasta Administrador. */
  function obtenerContenedoresDestino(){
    if(menuDestinoConexion!==el('portableConexion').value)return [];
    const porId=new Map(),duplicados=new Set(),codigos=new Map();
    for(const nodo of menuDestino){const id=Number(nodo.IdMenuPrincipal);if(porId.has(id))duplicados.add(id);porId.set(id,nodo);codigos.set(nodo.ValueNode,(codigos.get(nodo.ValueNode)||0)+1);}
    const resultado=[];
    for(const nodo of menuDestino){
      const visitados=new Set(),ruta=[];let actual=nodo,valido=false;
      while(actual){
        const id=Number(actual.IdMenuPrincipal);
        if(!Number.isSafeInteger(id)||id<=0||duplicados.has(id)||visitados.has(id)||codigos.get(actual.ValueNode)!==1||actual.TIpoModulo!=='ADM'||Number(actual.VisibleNode)!==1||actual.UrlNode!=='')break;
        visitados.add(id);ruta.unshift(actual.NombreModulo);
        if(actual.ValueNode==='ADM-PR-00'){valido=Number(actual.IdPadre)===0;break;}
        actual=porId.get(Number(actual.IdPadre));
      }
      if(valido)resultado.push({codigo:nodo.ValueNode,ruta:ruta.join(' / '),nodo});
    }
    return resultado.sort((a,b)=>a.ruta.localeCompare(b.ruta)||a.codigo.localeCompare(b.codigo));
  }

  /** Combina ubicaciones del destino y contenedores propuestos sin cambiar el código padre ingresado. */
  function sincronizarSelectorPadres(){
    const selector=el('portableUbicacion'),codigo=el('portablePadre').value,consultados=obtenerContenedoresDestino();selector.replaceChildren();
    opcion(selector,'','Seleccione una ubicación o indique un código conocido');
    const propios=document.createElement('optgroup');propios.label='Administrador y grupos de esta definición';selector.append(propios);
    const raiz=consultados.find(n=>n.codigo==='ADM-PR-00');opcion(propios,'ADM-PR-00',(raiz?.ruta||'Administrador')+' · ADM-PR-00');
    const propuestas=(definicion?.menus||[]).filter(n=>n.tipo==='contenedor'),porCodigo=new Map((definicion?.menus||[]).map(n=>[n.valueNode,n]));
    for(const nodo of propuestas){
      const ruta=[nodo.nombre],vistos=new Set([nodo.valueNode]);let padre=nodo.padreValueNode;
      while(porCodigo.has(padre)&&!vistos.has(padre)){vistos.add(padre);const anterior=porCodigo.get(padre);ruta.unshift(anterior.nombre);padre=anterior.padreValueNode;}
      const externo=consultados.find(n=>n.codigo===padre);ruta.unshift(externo?.ruta||(padre==='ADM-PR-00'?'Administrador':padre));
      opcion(propios,nodo.valueNode,ruta.join(' / ')+' · '+nodo.valueNode+' [en definición]');
    }
    const existentes=consultados.filter(n=>n.codigo!=='ADM-PR-00'&&!porCodigo.has(n.codigo));
    if(existentes.length){const grupo=document.createElement('optgroup');grupo.label='Grupos existentes en '+(destinos.find(c=>c.connectionId===menuDestinoConexion)?.label||'el destino');selector.append(grupo);for(const nodo of existentes)opcion(grupo,nodo.codigo,nodo.ruta+' · '+nodo.codigo);}
    selector.value=[...selector.options].some(o=>o.value===codigo)?codigo:'';mostrarContenidoUbicacion();
  }

  /** Muestra opciones existentes y propuestas del padre elegido, siempre como texto. */
  function mostrarContenidoUbicacion(){
    const lista=el('portableContenidoUbicacion'),codigo=el('portablePadre').value,filas=new Map();lista.replaceChildren();
    if(menuDestinoConexion===el('portableConexion').value){const padre=menuDestino.find(n=>n.ValueNode===codigo);if(padre)for(const nodo of menuDestino.filter(n=>Number(n.IdPadre)===Number(padre.IdMenuPrincipal)))filas.set(nodo.ValueNode,`${nodo.NombreModulo} · ${nodo.UrlNode?'Pantalla':'Grupo'} · ${nodo.ValueNode}${Number(nodo.VisibleNode)===1?'':' [oculto]'}`);}
    for(const nodo of (definicion?.menus||[]).filter(n=>n.padreValueNode===codigo))filas.set(nodo.valueNode,`${nodo.nombre} · ${nodo.tipo==='pantalla'?'Pantalla':'Grupo'} · ${nodo.valueNode} [en definición]`);
    if(!filas.size){const texto=document.createElement('li');texto.textContent=menuDestinoConexion===el('portableConexion').value&&menuDestino.some(n=>n.ValueNode===codigo)?'Este grupo no tiene opciones directas.':'Sin opciones propuestas aquí. Consulte la base para ver su contenido actual.';lista.append(texto);}
    for(const texto of filas.values()){const item=document.createElement('li');item.textContent=texto;lista.append(item);}
  }

  /** Reutiliza las conexiones aprobadas cargadas por la sesión y conserva la selección del destino. */
  async function cargarConexionesUbicacion(){
    await inicioSesionLocal;if(!sesionLista)throw new Error(errorSesionLocal||'Vuelva a iniciar el asistente.');
    const anterior=el('portableConexion').value,consulta=el('portableConexionUbicacion').value,consultaPerfil=el('portablePerfilConexion').value;destinos=conexiones;
    el('portableConexion').replaceChildren();el('portableConexionUbicacion').replaceChildren();el('portablePerfilConexion').replaceChildren();opcion(el('portableConexionUbicacion'),'','Seleccione una instalación para consultar sus grupos');opcion(el('portablePerfilConexion'),'','Seleccione una instalación para consultar perfiles');
    for(const c of destinos){opcion(el('portableConexion'),c.connectionId,c.label);opcion(el('portableConexionUbicacion'),c.connectionId,c.label);opcion(el('portablePerfilConexion'),c.connectionId,c.label);}
    if(destinos.some(c=>c.connectionId===anterior))el('portableConexion').value=anterior;
    if(destinos.some(c=>c.connectionId===consulta))el('portableConexionUbicacion').value=consulta;
    if(destinos.some(c=>c.connectionId===consultaPerfil))el('portablePerfilConexion').value=consultaPerfil;
    else if(destinos.length===1)el('portablePerfilConexion').value=destinos[0].connectionId;
  }

  /** Borra el catálogo anterior antes de consultar todas las páginas del destino seleccionado. */
  async function consultarUbicacionesDestino(){
    menuDestino=[];menuDestinoConexion='';sincronizarSelectorPadres();
    const id=el('portableConexion').value,c=destinos.find(c=>c.connectionId===id);el('portableEstadoUbicacion').textContent='Consultando grupos de '+(c?.label||'la instalación')+'…';
    try{const filas=await consultar('menu');menuDestino=filas;menuDestinoConexion=id;sincronizarSelectorPadres();el('portableEstadoUbicacion').textContent=`Consulta completada: ${c?.label||id} · ${c?.server||''} · ${c?.database||''}. ${obtenerContenedoresDestino().length} grupos válidos. La propuesta se volverá a comprobar al preparar el destino.`;}
    catch(fallo){el('portableEstadoUbicacion').textContent='No se pudo consultar este destino. Se retiraron sus ubicaciones; revise la conexión y vuelva a consultar.';throw fallo;}
  }

  async function cargarDestino(){invalidarPortable();el('portableAsignar').checked=false;el('portableAsignacionCampos').hidden=true;el('portableOperador').value='';el('portableUsuario').value='';el('portableReactivar').checked=false;const c=destinos.find(c=>c.connectionId===el('portableConexion').value);el('portableConexionUbicacion').value=c?.connectionId||'';el('portableBase').textContent=c?`${c.server} · ${c.database} · ${c.assignmentAllowed?'Prueba local habilitada':'Configuración sin asignación de usuarios'}`:'Seleccione una conexión configurada.';el('portablePrueba').hidden=!c?.assignmentAllowed;el('portablePerfilAsignar').replaceChildren();for(const p of definicion.perfiles)opcion(el('portablePerfilAsignar'),p.codigo,p.codigo);if(!c){menuDestino=[];menuDestinoConexion='';sincronizarSelectorPadres();return;}await consultarUbicacionesDestino();}
  async function buscar(operador){const campo=operador?'portableLoginOperador':'portableLoginUsuario',login=textoCampo(campo,120);const result=await solicitar('/local/consultas',{connectionId:el('portableConexion').value,operation:'usuario-exacto',parameters:{login}});if(result.items.length!==1)rechazarCampo(campo,'El login no identifica un usuario único en este destino.');el(operador?'portableOperador':'portableUsuario').value=result.items[0].id_Remit_Dest_Int;invalidarPortable();}
  function arbol(nodos){const byId=new Map(nodos.filter(n=>n.id!==null).map(n=>[n.id,n]));const parents=new Map();for(const n of nodos){const code=n.parentCode||byId.get(n.parentId)?.code||'';if(!parents.has(code))parents.set(code,[]);parents.get(code).push(n);}const lines=[],seen=new Set();function walk(parent,level){const children=(parents.get(parent)||[]).slice().sort((a,b)=>a.order-b.order||a.code.localeCompare(b.code));for(const n of children){if(seen.has(n.code))continue;seen.add(n.code);lines.push('  '.repeat(level)+(level?'└─ ':'')+n.name+(n.proposed?' [nuevo]':''));walk(n.code,level+1);}}walk('',0);for(const n of nodos)if(!seen.has(n.code)){lines.push(n.name);walk(n.code,1);}return lines.join('\n');}
  function mostrarRevision(p){revision=p;paquete=null;el('portableEstado').textContent=`${p.estado==='borrador'?'Propuesta no aplicable':'Propuesta para revisión'} · ${p.metadata.server}/${p.metadata.database} · ${p.alcance} · asignación ${p.asignacion}`;el('portableArbol').textContent=arbol(p.arbol);el('portableCambios').replaceChildren();for(const d of p.diff){const line=document.createElement('p');line.className='rbac-note';line.textContent=`${d.table} · ${d.action} · ${d.details.fields?.ValueNode||d.details.fields?.codigo||d.details.nodeCode||d.details.profileCode||d.details.existing?.ValueNode||''}`;el('portableCambios').append(line);}el('portableImpacto').textContent=JSON.stringify(p.impactoPerfil,null,2);el('portableDetalle').textContent=JSON.stringify(p,null,2);for(const id of ['portableConfirmarRevision','portableConfirmarImpacto','portableConfirmarReactivar'])el(id).checked=false;el('portableImpactoLabel').hidden=!p.confirmacionesRequeridas.impactoCompartido;el('portableReactivarLabel').hidden=!p.confirmacionesRequeridas.reactivacion;actualizarEstadoExportacion();etapa(2);}
  function actualizarEstadoExportacion(){
    const aviso=el('portableMotivoBloqueoSql'),boton=el('portableExportar');
    boton.disabled=true;
    if(!revision){aviso.textContent='Prepare una propuesta vigente para generar el paquete SQL.';return;}
    if(revision.aplicable!==true){
      aviso.textContent='Esta propuesta no está habilitada para generar SQL. Vuelva al destino y prepare una propuesta vigente; consulte sus advertencias en el detalle técnico.';return;
    }
    const controles={revisionRevisada:'portableConfirmarRevision',impactoCompartido:'portableConfirmarImpacto',reactivacion:'portableConfirmarReactivar'},nombres={revisionRevisada:'revisión de destino, jerarquía, permisos y perfiles',impactoCompartido:'impacto en los miembros del perfil compartido',reactivacion:'reactivación de la asignación de prueba'};
    const pendientes=Object.entries(revision.confirmacionesRequeridas||{}).filter(([clave,requerida])=>requerida===true&&!el(controles[clave])?.checked);
    if(pendientes.length){aviso.textContent='Falta confirmar: '+pendientes.map(([clave])=>nombres[clave]||'confirmación requerida por el plan').join('; ')+'.';return;}
    aviso.textContent=ocupado?'Se está procesando la solicitud. Espere a que termine.':'Propuesta preparada: puede generar el paquete SQL para revisión del DBA. El asistente no ejecuta el SQL.';
    boton.disabled=ocupado;
  }
  async function planificar(){
    const connectionId=textoCampo('portableConexion',120),operadorGestionId=numero('portableOperador'),motivo=textoCampo('portableMotivo',250);
    let asignacion=null;
    if(el('portableAsignar').checked){
      if(!definicion.perfiles.length)rechazarCampo('portableAsignar','Incluya un perfil en la definición antes de proponer asignación de prueba.');
      asignacion={perfilCodigo:textoCampo('portablePerfilAsignar',80),usuarioGestionId:numero('portableUsuario'),reactivar:el('portableReactivar').checked};
    }
    const p=await solicitar('/local/despliegues/planes',{connectionId,plantilla:definicion,operadorGestionId,motivo,asignacion});mostrarRevision(p);
  }
  function descargar(value,name){const blob=new Blob([JSON.stringify(value,null,2)],{type:'application/json;charset=utf-8'});const url=URL.createObjectURL(blob),a=document.createElement('a');a.href=url;a.download=name;a.click();setTimeout(()=>URL.revokeObjectURL(url),1500);}
  function mostrarArchivos(p){paquete=p;el('portableArchivos').replaceChildren();el('portableContenido').textContent='Seleccione un archivo para revisar su contenido.';for(const file of p.files){const a=document.createElement('a');a.className='rbac-download';a.textContent='Descargar '+file.nombre;a.href=`/local/paquetes/${p.packageId}/archivos/${file.fileId}`;a.download=file.nombre;const b=document.createElement('button');b.type='button';b.textContent='Ver '+file.nombre;b.onclick=()=>ejecutar(async()=>{const r=await fetch(a.href,{credentials:'same-origin'});if(!r.ok)throw new Error('No fue posible leer el archivo de esta sesión.');const text=await r.text();el('portableContenido').textContent=file.mediaType==='text/html'?new DOMParser().parseFromString(text,'text/html').body.textContent:text;});el('portableArchivos').append(a,b);}etapa(3);}
  el('portableCargar').onclick=()=>ejecutar(cargarCatalogo);
  el('portableCatalogo').onchange=()=>ejecutar(cargarCatalogo);
  el('portableDescartarOpcion').onclick=()=>ejecutar(descartarCamposOpcion);
  el('portableAgregar').onclick=()=>ejecutar(async()=>{
    const nombre=textoCampo('portableNombre',70),codigo=textoCampo('portableCodigo',70,{patron:/^ADM-[A-Z0-9]+(?:-[A-Z0-9]+)*$/,formato:'use ADM- seguido de segmentos en mayúsculas, números y guiones.'}),padre=textoCampo('portablePadre',70,{patron:/^ADM-[A-Z0-9]+(?:-[A-Z0-9]+)*$/,formato:'use el código ADM- de un contenedor.'}),tipo=el('portableTipo').value;
    const ruta=tipo==='contenedor'?'':textoCampo('portableRuta',300,{patron:/^\/dashboard\/administrador\/[a-z0-9]+(?:[/_-][a-z0-9]+)*$/,formato:'use una ruta interna como /dashboard/administrador/mi-opcion.'}),orden=numero('portableOrden',0,9999),permiso=textoCampo('portablePermiso',120,{patron:/^ADM_[A-Z0-9]+(?:_[A-Z0-9]+)+$/,formato:'use ADM_ seguido de segmentos en mayúsculas, separados por guion bajo.'});
    if(permiso.startsWith('ADM_RBAC_'))rechazarCampo('portablePermiso','Código del permiso: las capacidades ADM_RBAC_ están reservadas para administración de seguridad.');
    const d=desdeEditor();if(codigo==='ADM-PR-00'||d.menus?.some(m=>m.valueNode===codigo))rechazarCampo('portableCodigo','Código estable del menú: este código ya existe en la definición o pertenece a la raíz.');
    if(codigo===padre)rechazarCampo('portablePadre','Código del contenedor padre: un menú no puede ser su propio padre.');
    if(ruta&&d.menus?.some(m=>m.ruta===ruta))rechazarCampo('portableRuta','Ruta de pantalla: esta ruta ya existe en la definición.');
    d.menus.push({valueNode:codigo,padreValueNode:padre,nombre,tipo,ruta,icono:el('portableIcono').value,orden,tooltip:nombre,valueCard:''});
    if(!d.permisos.some(p=>p.codigo===permiso))d.permisos.push({modo:'definir',codigo:permiso,nombre:'Ver '+nombre,descripcion:'Entrada administrativa de menu. Las APIs autorizan por separado.',modulo:'ADMINISTRADOR'});
    d.enlacesMenu.push({valueNode:codigo,permisoCodigo:permiso});await validarEditor({plantilla:JSON.stringify(d)});opcionIncorporada=huellaOpcion();
  });
  el('portableAgregarPerfil').onclick=()=>ejecutar(async()=>{
    if(el('portablePerfilModo').value==='ninguno')return;
    const codigo=textoCampo('portablePerfilCodigo',80,{patron:/^[A-Z][A-Z0-9_]{1,79}$/,formato:'use de 2 a 80 caracteres, iniciando con letra mayúscula; solo letras, números y guion bajo.'}),modo=el('portablePerfilModo').value,nombre=modo==='definir'?textoCampo('portablePerfilNombre',120):null;
    if(codigo==='ADMIN_SEGURIDAD_RBAC')rechazarCampo('portablePerfilCodigo','Código del perfil: ADMIN_SEGURIDAD_RBAC está reservado para administración de seguridad.');
    const d=desdeEditor(),p={modo,codigo,permisos:d.permisos.map(p=>p.codigo)};
    if(modo==='definir'){
      if(perfilCandidato?.codigo===codigo&&!el('portablePerfilDescripcion').value.trim())rechazarCampo('portablePerfilDescripcion','Este perfil no tiene descripción. Para reutilizarlo conservando sus datos, elija Reutilizar perfil existente; Crear o conservar equivalente exige una descripción válida.');
      Object.assign(p,{nombre,descripcion:textoCampo('portablePerfilDescripcion',250)});
    }
    d.perfiles=d.perfiles.filter(p=>p.codigo!==codigo);d.perfiles.push(p);await validarEditor({plantilla:JSON.stringify(d)});
  });
  el('portableArchivo').onchange=()=>ejecutar(async()=>{const file=el('portableArchivo').files?.[0];if(!file)return;if(file.size>50000)throw new Error('La plantilla supera el límite de 50.000 bytes.');await validarEditor({plantilla:await file.text(),sincronizarPerfil:true});opcionIncorporada=null;if(!el('portableCatalogo').querySelector('option[value="importada"]'))opcion(el('portableCatalogo'),'importada','Plantilla importada');el('portableCatalogo').value='importada';catalogoCargado='importada';});
  el('portableDescargar').onclick=()=>ejecutar(async()=>{comprobarBorradores();const result=await validarEditor();descargar(result.plantillaNormalizada,result.plantillaNormalizada.modulo.codigo+'.json');});
  el('portableContinuar').onclick=()=>ejecutar(async()=>{comprobarBorradores();await validarEditor();await cargarConexionesUbicacion();if(!destinos.length)throw new Error('No hay destinos configurados. Puede validar y descargar la plantilla para otra instalación.');etapa(1);await cargarDestino();});
  el('portableConexion').onchange=()=>ejecutar(cargarDestino);
  el('portableConexionUbicacion').onchange=()=>ejecutar(async()=>{el('portableConexion').value=el('portableConexionUbicacion').value;invalidarPortable();menuDestino=[];menuDestinoConexion='';sincronizarSelectorPadres();el('portableEstadoUbicacion').textContent='Destino cambiado. Pulse Consultar grupos de la base de datos para elegir una ubicación de esta instalación.';});
  el('portableConsultarUbicaciones').onclick=()=>ejecutar(consultarUbicacionesDestino);
  el('portableConsultarPerfiles').onclick=()=>ejecutar(consultarPerfilesExistentes);
  el('portablePerfilConexion').onchange=()=>ejecutar(async()=>{limpiarConsultaPerfiles();el('portableEstadoConsultaPerfiles').textContent='Instalación de consulta cambiada. La plantilla se conserva; se comprobará de nuevo en el destino final.';if(el('portablePerfilConexion').value&&el('portablePerfilModo').value!=='ninguno')await consultarPerfilesExistentes();});
  el('portablePerfilFiltro').oninput=renderizarPerfilesConsultados;
  el('portablePerfilExistente').onchange=()=>ejecutar(seleccionarPerfilExistente);
  el('portablePerfilCodigo').addEventListener('input',()=>{perfilCandidato=null;el('portablePerfilExistente').value='';el('portableDetallePerfilExistente').textContent='Código escrito manualmente. Se validará al preparar la propuesta en cada destino.';});
  el('portableUbicacion').onchange=()=>{if(el('portableUbicacion').value)el('portablePadre').value=el('portableUbicacion').value;mostrarContenidoUbicacion();};
  el('portablePadre').addEventListener('input',sincronizarSelectorPadres);
  el('portableBuscarOperador').onclick=()=>ejecutar(()=>buscar(true));el('portableBuscarUsuario').onclick=()=>ejecutar(()=>buscar(false));
  el('portableAsignar').onchange=()=>{el('portableAsignacionCampos').hidden=!el('portableAsignar').checked;invalidarPortable();};
  el('portableVolverDef').onclick=()=>{invalidarPortable();etapa(0);};el('portableVolverDestino').onclick=()=>{invalidarPortable();etapa(1);};
  el('portablePlanificar').onclick=()=>ejecutar(planificar);
  for(const id of ['portableConfirmarRevision','portableConfirmarImpacto','portableConfirmarReactivar'])el(id).addEventListener('change',actualizarEstadoExportacion);
  el('portableExportar').onclick=()=>ejecutar(async()=>{if(!revision)throw new Error('Prepare un plan vigente.');const p=await solicitar('/local/paquetes',{planId:revision.planId,revision:revision.revision,fingerprint:revision.fingerprint,confirmaciones:{revisionRevisada:el('portableConfirmarRevision').checked,impactoCompartido:el('portableConfirmarImpacto').checked,reactivacion:el('portableConfirmarReactivar').checked}});mostrarArchivos(p);});
  el('portableVerificar').onclick=()=>ejecutar(async()=>{if(!revision||!paquete)throw new Error('Prepare primero un paquete.');const r=await solicitar('/local/verificaciones',{planId:revision.planId,revision:revision.revision});el('portableVerificacion').textContent=JSON.stringify(r,null,2);});
  el('portableNuevo').onclick=()=>{invalidarPortable();etapa(0);};
  host.addEventListener('input',e=>{limpiarErrorCampo(e.target);actualizarBorradores();});host.addEventListener('change',e=>{limpiarErrorCampo(e.target);actualizarBorradores();});
  el('portableTipo').onchange=sincronizarCondiciones;el('portablePerfilModo').onchange=()=>ejecutar(cambiarModoPerfil);sincronizarCondiciones();
  el('portableMotivo').required=true;el('portableOperador').required=true;
  el('portableJson').addEventListener('input',invalidarPortable);el('portableDestino').addEventListener('input',invalidarPortable);
  el('modoAsistente').onchange=()=>{const portable=el('modoAsistente').value==='plantillas';host.hidden=!portable;el('flujoLocal').hidden=portable;if(portable)etapa(fase);else mostrarPaso();};
  el('modoAsistente').value='plantillas';el('modoAsistente').dispatchEvent(new Event('change'));ejecutar(async()=>{await cargarCatalogo();await cargarConexionesUbicacion();});
})();
