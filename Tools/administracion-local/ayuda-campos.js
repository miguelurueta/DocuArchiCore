/* Contenido público de ayuda. Se comparte entre el formulario y el manual local. */
(() => {
  'use strict';
  const etapas = ['Inicio', 'Definición del menú', 'Perfil opcional', 'Destino y responsable', 'Usuario de prueba opcional', 'Revisión'];
  const campos = [
    {id:'modoAsistente',etapa:0,nombre:'Área de trabajo',explicacion:'Elige el recorrido de esta misma aplicación que vas a utilizar.',ejemplo:'Plantillas de menús reutilizables prepara navegación; Perfiles y permisos crea perfiles sin menús o mantiene sus permisos existentes.',detalle:'Herramientas locales de prueba y consulta conserva el recorrido anterior. Todas las áreas comparten iniciador, sesión, conexiones y paquetes. Para perfiles independientes consulta la sección correspondiente del manual.'},
    {id:'portableCatalogo',etapa:1,nombre:'Punto de partida',explicacion:'Elige una configuración preparada o comienza un módulo nuevo. La selección se carga automáticamente y reemplaza la propuesta anterior.',ejemplo:'Para crear Administración de usuarios, selecciona Un módulo nuevo: el resumen debe indicar cero opciones. Completa sus campos y pulsa Agregar a la definición.',detalle:'OCR de almacenamiento incluye solamente sus dos opciones preparadas. Un módulo nuevo empieza sin esas opciones. Cargar definición reinicia el punto de partida. Una importación válida se identifica como Plantilla importada. Cambiar la selección reemplaza la definición; los campos personalizados conservados deben agregarse o descartarse expresamente.'},
    {id:'portableArchivo',etapa:1,nombre:'Importar plantilla JSON',explicacion:'Recupera un archivo de configuración que guardaste para reutilizarlo en otra instalación.',ejemplo:'Opcional: selecciona ADMIN_OCR_ALMACENAMIENTO.json si ya dispones de esa plantilla.',detalle:'Puedes dejarlo vacío al cargar OCR desde Punto de partida. Admite JSON de hasta 50.000 bytes; aquí no se importa SQL. La importación reemplaza la definición que estás preparando.'},
    {id:'portableNombre',etapa:1,nombre:'Nombre visible',explicacion:'Es el texto que la persona verá en el menú.',ejemplo:'OCR de almacenamiento.',detalle:'Obligatorio al agregar una opción personalizada. Máximo 70 caracteres. Escribe un nombre claro; no necesitas conocer SQL.'},
    {id:'portableCodigo',etapa:1,nombre:'Código estable del menú',explicacion:'Es la identificación permanente de la opción en todas las instalaciones.',ejemplo:'ADM-PDOC-OCR-01.',detalle:'Obligatorio al agregar una opción. Comienza por ADM- y usa mayúsculas, números y guiones. No lo cambies para representar la misma función ni lo reutilices para otra. El número interno lo genera MySQL.'},
    {id:'portableConexionUbicacion',etapa:1,nombre:'Instalación para consultar ubicaciones',explicacion:'Elige la instalación cuyos grupos quieres ver antes de agregar una opción.',ejemplo:'Selecciona una conexión aprobada y pulsa Consultar grupos de la base de datos.',detalle:'La consulta solo lee el menú. Esta instalación también queda seleccionada como destino. Si cambias de conexión, se retira la lista anterior; debes volver a consultar. Puedes construir una definición sin consultar una base.'},
    {id:'portableUbicacion',etapa:1,nombre:'¿Dónde desea agregar esta opción?',explicacion:'Selecciona el grupo donde aparecerá tu pantalla o subgrupo, usando su nombre y ubicación.',ejemplo:'Después de consultar, selecciona Administrador / Terceros. El código padre se completa automáticamente.',detalle:'La lista incluye Administrador, contenedores de tu definición y grupos administrativos válidos de la instalación consultada. Debajo verás sus opciones actuales y propuestas. Las pantallas se muestran como contenido del grupo y no pueden elegirse como padre.'},
    {id:'portablePadre',etapa:1,nombre:'Código del contenedor padre',explicacion:'Indica dentro de qué grupo aparecerá tu opción y se completa al elegir la ubicación.',ejemplo:'Seleccionar Administrador coloca ADM-PR-00. Elegir Terceros coloca el código estable de ese grupo.',detalle:'También puedes escribir un código conocido como opción avanzada. El padre debe ser un contenedor existente o incluido en tu definición. Una opción no puede ser su propio padre. La selección del grupo no copia sus permisos al perfil.'},
    {id:'portableTipo',etapa:1,nombre:'Tipo',explicacion:'Decide si la opción agrupa otras opciones o abre una pantalla.',ejemplo:'Procesamiento documental es Contenedor. OCR de almacenamiento es Pantalla.',detalle:'Un contenedor funciona como una carpeta. Una pantalla tiene una dirección para abrir su contenido.'},
    {id:'portableRuta',etapa:1,nombre:'Ruta de pantalla',explicacion:'Es la dirección interna que se abrirá al seleccionar la opción.',ejemplo:'/dashboard/administrador/procesamiento-documental/ocr-almacenamiento',detalle:'Obligatoria para Pantalla. En Contenedor se deshabilita y queda vacía. Pide la ruta a quien desarrolla la pantalla: registrar un menú no construye esa pantalla. Debe comenzar por /dashboard/administrador/.'},
    {id:'portableIcono',etapa:1,nombre:'Icono',explicacion:'Elige el dibujo que acompañará al nombre del menú.',ejemplo:'Documento para OCR; Configuración para un grupo de procesamiento.',detalle:'Selecciona una opción de la lista. No necesitas escribir el código técnico del dibujo.'},
    {id:'portableOrden',etapa:1,nombre:'Orden entre hermanos',explicacion:'Define la posición entre opciones que están dentro del mismo grupo.',ejemplo:'10, 20 y 30 dejan espacio para insertar después una opción con orden 15.',detalle:'Admite un número entero de 0 a 9999. Los menores se ordenan primero. Este valor no reordena automáticamente las opciones vecinas existentes.'},
    {id:'portablePermiso',etapa:1,nombre:'Código del permiso de navegación',explicacion:'Identifica la autorización para ver la opción del menú.',ejemplo:'ADM_OCR_ALMACENAMIENTO_CONSULTA.',detalle:'Obligatorio al agregar una opción. Comienza por ADM_ y usa mayúsculas, números y guiones bajos. El constructor propone definir ese permiso; para exigir uno existente se usa la definición avanzada. Las operaciones de la pantalla tienen sus propias autorizaciones.'},
    {id:'portablePerfilModo',etapa:2,nombre:'Definición del perfil',explicacion:'Elige si prepararás solo el menú o también declararás perfiles que agrupen sus permisos.',ejemplo:'No incluir perfil es la opción inicial. Para uno nuevo, selecciona Crear o conservar equivalente; para ampliar uno existente, elige Reutilizar perfil existente.',detalle:'No incluir perfil oculta los datos y retira todos los perfiles de esta propuesta, sin borrar ni revocar perfiles en la base. Crear o conservar equivalente propone crearlo o completar permisos faltantes si es compatible; bloquea datos diferentes o permisos adicionales. Reutilizar conserva los permisos adicionales. Los perfiles importados se conservan y se muestran; solo se retiran al elegir expresamente No incluir perfil.'},
    {id:'portablePerfilConexion',etapa:2,nombre:'Instalación para consultar perfiles',explicacion:'Elige la instalación cuyos perfiles existentes quieres consultar para escoger uno.',ejemplo:'Selecciona la conexión aprobada y pulsa Consultar perfiles existentes. Con una sola conexión disponible se usa esa instalación al abrir el modo de perfil.',detalle:'Solo ayuda a completar código, nombre y descripción. No cambia automáticamente el destino final ni se guarda en la plantilla JSON. Cambiar de instalación retira la lista anterior y conserva los campos escritos y la definición para revisarlos.'},
    {id:'portablePerfilFiltro',etapa:2,nombre:'Buscar perfil por nombre, código o descripción',explicacion:'Reduce la lista de candidatos sin cambiar el perfil que elegiste ni incluirlo automáticamente.',ejemplo:'Escribe OCR, Administrador o parte del código. La búsqueda no distingue mayúsculas ni tildes.',detalle:'Se muestran como máximo100 resultados del filtro y se mantiene visible el candidato elegido. Si hay más coincidencias, afina el texto. La lista solo se ofrece cuando terminó la consulta completa; una página fallida retira los resultados parciales.'},
    {id:'portablePerfilExistente',etapa:2,nombre:'Perfiles existentes para elegir',explicacion:'Escoge un perfil consultado por nombre, código y estado para completar los campos del borrador.',ejemplo:'Elige Consulta de OCR · ADMIN_OCR_CONSULTA · activo y después pulsa Incluir perfil.',detalle:'Los perfiles inactivos no se pueden seleccionar y el perfil de seguridad reservado no se ofrece. Elegir no asigna personas ni certifica equivalencia. Crear o conservar equivalente exige datos compatibles y ausencia de permisos adicionales en cada destino; Reutilizar conserva sus datos y permisos adicionales. También puedes escribir el código manualmente.'},
    {id:'portablePerfilCodigo',etapa:2,nombre:'Código del perfil',explicacion:'Es la identificación permanente del grupo de permisos.',ejemplo:'ADMIN_OCR_CONSULTA para un perfil dedicado a la consulta OCR.',detalle:'Obligatorio solo si pulsas Incluir perfil. Usa de 2 a 80 caracteres, comenzando con letra mayúscula; admite mayúsculas, números y guion bajo. El código debe corresponder al perfil que deseas crear o reutilizar.'},
    {id:'portablePerfilNombre',etapa:2,nombre:'Nombre al definir perfil',explicacion:'Es el nombre legible para reconocer el perfil.',ejemplo:'Consulta de OCR de almacenamiento.',detalle:'Obligatorio al definir un perfil, hasta 120 caracteres. Al reutilizar un perfil existente, el campo se deshabilita y se conserva su nombre. Incluir el perfil no lo asigna a personas.'},
    {id:'portablePerfilDescripcion',etapa:2,nombre:'Descripción al definir perfil',explicacion:'Explica qué representa el perfil y forma parte de la comparación al conservar uno equivalente.',ejemplo:'Consulta y auditoría documental. Al elegir un candidato se copia su descripción real.',detalle:'Obligatoria en Crear o conservar equivalente, una sola línea de hasta250 caracteres. Las descripciones importadas se conservan. Reutilizar deshabilita el campo y conserva el texto del destino. Si el candidato no tiene descripción, usa Reutilizar para conservar sus datos; no inventes una descripción para declararlo equivalente.'},
    {id:'portableJson',etapa:1,nombre:'Contenido portable · definición JSON avanzada',explicacion:'Contiene la configuración completa del menú y los perfiles en un formato técnico reutilizable.',ejemplo:'Si estás usando el catálogo OCR y los campos del constructor, puedes dejar este apartado cerrado.',detalle:'Uso avanzado: permite varios menús/perfiles y exigir permisos existentes. No escribas personas, números internos de destino, conexiones, contraseñas ni SQL. Aumentar la versión del módulo no reemplaza automáticamente registros diferentes.'},
    {id:'portableConexion',etapa:3,nombre:'Conexión aprobada',explicacion:'Selecciona la instalación y la base de datos donde se preparará el menú.',ejemplo:'Comprueba el servidor y la base que aparecen debajo antes de continuar.',detalle:'Obligatoria para preparar la propuesta. Las conexiones disponibles fueron configuradas previamente. La consulta no instala el menú; prepara archivos para revisión.'},
    {id:'portableLoginOperador',etapa:3,nombre:'Login exacto del responsable',explicacion:'Es el usuario de la persona que quedará registrada como responsable de esta configuración.',ejemplo:'Escribe el login que utiliza esa persona en la instalación y pulsa Buscar responsable.',detalle:'Es una alternativa a escribir un ID conocido. La persona debe existir y estar activa en el destino. No es la cuenta de MySQL ni tiene que ser quien recibirá el acceso.'},
    {id:'portableOperador',etapa:3,nombre:'ID del responsable en este destino',explicacion:'Es el número interno con el que esta instalación identifica al responsable.',ejemplo:'Buscar responsable completa este dato automáticamente. También puedes escribir un ID que ya conozcas.',detalle:'Obligatorio. El servidor comprueba que exista y esté activo. El mismo login puede tener números diferentes en otras instalaciones; busca al responsable en cada destino.'},
    {id:'portableMotivo',etapa:3,nombre:'Motivo',explicacion:'Explica por qué necesitas preparar esta configuración.',ejemplo:'Habilitar el menú y perfil de consulta OCR para la administración documental.',detalle:'Obligatorio, en una sola línea y hasta 250 caracteres. Se guarda en el informe privado y, si hay asignación de prueba, en esa relación. No se incluye en la plantilla reutilizable.'},
    {id:'portableAsignar',etapa:4,nombre:'Asignar un usuario para probar (opcional)',explicacion:'Añade a la propuesta la entrega de un perfil a una persona para probarlo.',ejemplo:'Déjalo desmarcado si solo necesitas crear los menús y el perfil.',detalle:'Solo aparece en conexiones habilitadas para pruebas locales. Requiere incluir un perfil en la definición. En destinos de despliegue no se permite asignar usuarios con esta herramienta.'},
    {id:'portablePerfilAsignar',etapa:4,nombre:'Perfil de la plantilla',explicacion:'Selecciona el perfil que recibirá la persona de prueba.',ejemplo:'ADMIN_OCR_CONSULTA, si lo incluiste previamente.',detalle:'Necesario únicamente si activaste la asignación de prueba. Si la lista está vacía, vuelve a Definición e incluye un perfil.'},
    {id:'portableLoginUsuario',etapa:4,nombre:'Login exacto del destinatario',explicacion:'Es el usuario de la persona que recibirá el perfil para realizar la prueba.',ejemplo:'Escribe su login en esta instalación y pulsa Buscar usuario.',detalle:'Puedes buscarlo por login o indicar un ID conocido. Responsable y destinatario cumplen funciones distintas: uno queda registrado como autor y el otro recibe el acceso.'},
    {id:'portableUsuario',etapa:4,nombre:'ID del destinatario en este destino',explicacion:'Es el número interno de quien recibirá el perfil de prueba.',ejemplo:'Buscar usuario completa este dato. Comprueba que corresponda a la persona correcta.',detalle:'Obligatorio al solicitar asignación. Debe existir y estar activo en este destino. No copies automáticamente el número de otra instalación.'},
    {id:'portableReactivar',etapa:4,nombre:'Proponer reactivación si su asignación está revocada',explicacion:'Solicita recuperar una asignación usuario/perfil que se había deshabilitado.',ejemplo:'Márcalo solo si necesitas recuperar ese acceso para la prueba.',detalle:'Es opcional y requiere confirmación posterior. Si no lo marcas, una asignación revocada permanece revocada. No reactiva por sí solo a un usuario deshabilitado.'},
    {id:'portableConfirmarRevision',etapa:5,nombre:'Revisé destino, jerarquía, permisos y perfiles',explicacion:'Confirma que la propuesta corresponde a lo que necesitas.',ejemplo:'Comprueba base de datos, ubicación de OCR, permisos y perfil antes de marcarla.',detalle:'Obligatoria para generar el paquete. Confirmar prepara archivos; no ejecuta el SQL ni guarda los cambios en la base de datos.'},
    {id:'portableConfirmarImpacto',etapa:5,nombre:'Revisé miembros afectados y permisos adicionales de los perfiles',explicacion:'Confirma que conoces el efecto de ampliar un perfil que ya utilizan otras personas.',ejemplo:'Revisa cuántas personas lo tienen y qué permisos conservarán o recibirán.',detalle:'Aparece cuando la propuesta requiere revisar un perfil compartido. Sus integrantes actuales pueden recibir el acceso agregado aunque no asignes una persona nueva.'},
    {id:'portableConfirmarReactivar',etapa:5,nombre:'Confirmo la reactivación de la asignación de prueba',explicacion:'Confirma que deseas recuperar el acceso previamente revocado.',ejemplo:'Comprueba destinatario y perfil antes de marcarla.',detalle:'Aparece cuando corresponde esa reactivación. Volver a preparar la propuesta reinicia las confirmaciones para que revises el resultado vigente.'}
  ];
  const acciones = [
    ['Cargar definición','Reinicia OCR o Un módulo nuevo según el punto de partida. La selección ya se carga automáticamente. Reemplaza la definición en preparación.'],
    ['Consultar grupos de la base de datos','Lee todas las páginas del menú de la instalación elegida y permite seleccionar contenedores administrativos por nombre y ubicación. No crea ni modifica registros.'],
    ['Agregar a la definición','Incorpora la opción personalizada y su permiso. Escribir campos no la incorpora: mientras estén pendientes, no podrás descargar ni continuar. Revisa la estructura antes de incluir el perfil.'],
    ['Descartar campos de esta opción','Limpia el borrador del constructor para continuar sin incluirlo. No elimina opciones ya incorporadas en el resumen ni modifica la base de datos.'],
    ['Incluir perfil','Agrega o reemplaza por código el perfil en la plantilla y agrupa los permisos que esta declara en ese momento. Si después agregas más opciones, vuelve a incluir el perfil para que recoja sus permisos.'],
    ['Validar y descargar JSON','Revisa y guarda una definición reutilizable. No instala registros ni incluye usuarios/responsables.'],
    ['Preparar en un destino','Valida la definición y pasa a elegir la instalación y el responsable.'],
    ['Preparar propuesta','Compara la definición con lo que existe en el destino. Muestra registros nuevos, conservados o cambios y posibles conflictos. No ejecuta escrituras.'],
    ['Generar paquete SQL','Prepara seis archivos cuando la propuesta es aplicable y las confirmaciones están completas, incluidas las alternativas de ensayo y aplicación definitiva.'],
    ['Ver y Descargar','Ver muestra el contenido en el asistente. Descargar guarda una copia del archivo en el equipo.'],
    ['Verificar registros después de la aplicación','Consulta la base y compara los registros con lo esperado. No comprueba por sí solo el inicio de sesión, la pantalla ni las operaciones OCR.']
  ];
  const archivos = [
    ['00-prevalidacion.sql','Diagnóstico opcional y autónomo: configura personas, comprueba el destino y cierra su transacción con ROLLBACK. No habilita otros archivos.'],
    ['01-resumen.html','Informe privado de la propuesta y sus instrucciones de aplicación. Se abre en el navegador.'],
    ['02-ensayo.sql','Ensayo autónomo: configura personas, inicia transacción, vuelve a validar y revierte con ROLLBACK. No requiere ejecutar 00.'],
    ['02-aplicacion.sql','Aplicación autónoma: configura personas, inicia transacción, vuelve a validar y guarda con COMMIT. No requiere ejecutar ni repetir 00.'],
    ['03-verificacion.sql','Verificación autónoma en una conexión nueva: configura en este archivo las personas usadas al aplicar y consulta los registros.'],
    ['manifiesto.json','Inventario técnico de los archivos y datos para comprobar su integridad.']
  ];

  /** Crea un elemento con texto seguro, sin interpretar contenido como HTML. */
  function crearElementoAyuda(etiqueta, texto, clase) {
    const elemento = document.createElement(etiqueta);
    if (texto !== undefined) elemento.textContent = texto;
    if (clase) elemento.className = clase;
    return elemento;
  }

  /** Devuelve la explicación de un campo compartida por el formulario y el manual. */
  function crearContenidoCampo(campo) {
    const contenido = crearElementoAyuda('div', undefined, 'ayuda-campo-texto');
    contenido.append(crearElementoAyuda('p', campo.explicacion));
    const ejemplo = crearElementoAyuda('p', undefined, 'ayuda-ejemplo');
    ejemplo.append(crearElementoAyuda('strong', 'Ejemplo / cómo completarlo: '), document.createTextNode(campo.ejemplo));
    contenido.append(ejemplo, crearElementoAyuda('p', campo.detalle));
    return contenido;
  }

  /** Instala una explicación visible y accesible por control, conservando valores y eventos. */
  function instalarAyudaFormulario() {
    for (const campo of campos) {
      const control = document.getElementById(campo.id), id = 'guia-' + campo.id;
      if (!control || document.getElementById(id)) continue;
      const ayuda = crearContenidoCampo(campo); ayuda.id = id; ayuda.classList.add('rbac-ayuda-visible');
      const enlace = crearElementoAyuda('a', 'Consultar este campo en el manual');
      enlace.href = 'ayuda-perfiles.html#campo-' + campo.id; enlace.target = '_blank'; enlace.rel = 'noopener noreferrer';
      ayuda.append(enlace);
      (control.closest('label.rbac-check') || control).after(ayuda);
      const descripciones = new Set((control.getAttribute('aria-describedby') || '').split(/\s+/).filter(Boolean));
      descripciones.add(id); control.setAttribute('aria-describedby', [...descripciones].join(' '));
    }
  }

  /** Completa el manual por etapas y las tablas de acciones/archivos, sin consultar red ni datos. */
  function mostrarManualAyuda() {
    const destino = document.getElementById('manualCampos');
    if (!destino) return;
    etapas.forEach((nombre, indice) => {
      const seccion = crearElementoAyuda('section'); seccion.id = 'etapa-' + indice;
      seccion.append(crearElementoAyuda('h2', nombre));
      for (const campo of campos.filter(c => c.etapa === indice)) {
        const articulo = crearElementoAyuda('article'); articulo.id = 'campo-' + campo.id;
        articulo.append(crearElementoAyuda('h3', campo.nombre), crearContenidoCampo(campo)); seccion.append(articulo);
      }
      destino.append(seccion);
    });
    for (const [id, filas] of [['manualAcciones', acciones], ['manualArchivos', archivos]]) {
      const tabla = document.getElementById(id);
      for (const [nombre, detalle] of filas) {
        const fila = crearElementoAyuda('tr'), encabezado = crearElementoAyuda('th', nombre); encabezado.scope = 'row';
        fila.append(encabezado, crearElementoAyuda('td', detalle)); tabla.append(fila);
      }
    }
    document.getElementById('imprimirManual').addEventListener('click', () => window.print());
    if (location.hash) document.getElementById(location.hash.slice(1))?.scrollIntoView();
  }

  window.DocuArchiAyuda = Object.freeze({instalarAyudaFormulario});
  mostrarManualAyuda();
})();
