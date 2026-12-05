# Contrato e inventario del incremento de ayuda

## Alcance y fuentes

Repositorio DocuArchiCore. Fuentes documentadas: `Tools/administracion-local/ayuda-campos.js`, `ayuda-perfiles.html`, integración en `plantillas.js`, `asistente.html`, ruta estática de `src/ServidorLocal.ps1` y README de herramienta. Contexto leído: catálogo OCR, DesplieguesRbac, PlantillasRbac, PlanRbac, diagnóstico y pruebas de bloqueo. El resto de PS, consultas/SQL e iniciador no se modifican; sirven de contexto. Repos hermanos/C#/API principal/DB quedan excluidos porque no son necesarios para ayudar a completar el formulario.

ERR-01..08 no aplican a este incremento: solo recursos estáticos y presentación, sin nuevas APIs ni modificación explícita de contrato/manejo de errores de API. Las rutas literales se añaden al mismo servicio estático; método/origen/host y tratamiento existente se conservan y prueban. LEG-01..08 C# no aplica. Revisión documental manual incremental PS/JS: inventario, efectos, controles/casos/diagramas y hashes vigentes; no se adopta ni se certifica Roslyn/DOC política v1.

## Contrato observable

| Recurso | Entrada/autorización | Salida y límites |
|---|---|---|
| GET `/ayuda-perfiles.html` | Host loopback/origen permitido; sin sesión. Contenido público genérico. | HTML UTF-8 con CSP propia: scripts locales, estilos inline, sin conexiones DB o scripts remotos; no-store/nosniff/frame DENY. |
| GET `/ayuda-campos.js` | Mismos controles de host/origen; sin sesión. | JavaScript UTF-8 estático con contenido público; no sesión/destino/credenciales. |
| Métodos diferentes de GET sobre esos recursos | Tratamiento existente de origen primero y método después. | Con origen válido, 405 del mecanismo existente; no implementación alternativa de error. |
| Enlace de campo | Pestaña nueva, `noopener noreferrer`, hash `campo-<id-control>`. | Abre explicación equivalente y conserva formulario. |
| Manual file local | HTML y JS en la misma carpeta, JavaScript habilitado. | Funciona offline; ejemplo/instrucciones estáticos y fallback noscript. |

Las rutas son una lista literal, no un servidor genérico de archivos. No se agregan DTOs, cuerpos de solicitud o rutas para aplicar SQL. No cambian los cinco archivos del paquete ni 00+02 en la misma conexión; el manual explica el protocolo existente.

## Inventario incremental

Ruta base: `Tools/administracion-local`. Las funciones JS son privadas de la IIFE de `ayuda-campos.js`; solo la instalación se expone por el objeto global de ayuda. Tipos JS observados, no anotaciones estáticas.

| Repo | Tipo | Ruta | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno observado | Descripción | Dependencias |
|---|---|---|---|---|---|---|---|---|
| DocuArchiCore | Función JS nueva | ayuda-campos.js | No aplica, IIFE | crearElementoAyuda | etiqueta:string, texto:string/undefined, clase:string/undefined | HTMLElement | Elemento con textContent y clase opcional | document.createElement |
| DocuArchiCore | Función JS nueva | ayuda-campos.js | No aplica, IIFE | crearContenidoCampo | campo:objeto con id/etapa/nombre/explicacion/ejemplo/detalle | HTMLDivElement | Explicación común y ejemplo | crearElementoAyuda, document.createTextNode |
| DocuArchiCore | Función JS nueva | ayuda-campos.js | No aplica, IIFE | instalarAyudaFormulario | Ninguno | undefined, efectos DOM | Ayuda visible por control, inserción idempotente, descripciones accesibles sin perder las existentes | campos, crearContenidoCampo, closest/after, Set |
| DocuArchiCore | Función JS nueva | ayuda-campos.js | No aplica, IIFE | mostrarManualAyuda | Ninguno | undefined, efectos DOM | Secciones y tablas del manual; impresión y ancla inicial | etapas/campos/acciones/archivos, crearContenidoCampo, window.print |
| DocuArchiCore | Constantes JS nuevas | ayuda-campos.js | No aplica, IIFE | etapas, campos, acciones, archivos | No aplica | arrays de textos públicos | Contenido compartido; 27 controles, 9 acciones y 5 archivos | IDs reales del formulario portable |
| DocuArchiCore | Objeto global nuevo | ayuda-campos.js | No aplica | window.DocuArchiAyuda | propiedad instalarAyudaFormulario:function | Object.freeze | Punto de integración de lectura de ayuda | instalarAyudaFormulario |
| DocuArchiCore | IIFE modificada | plantillas.js | No aplica | IIFE principal | Ninguno | undefined | Reemplaza ayudas colapsadas parciales con llamada tras construir el DOM; agrega nota Incluir perfil | window.DocuArchiAyuda.instalarAyudaFormulario() |
| DocuArchiCore | HTML/CSS modificado | asistente.html | No aplica | abrirManualPerfiles, rbac-ayuda-visible | No aplica | DOM/estilos | Enlace, estilos claros/oscuros y carga del recurso antes de plantillas.js | ayuda-campos.js, plantillas.js |
| DocuArchiCore | HTML nuevo | ayuda-perfiles.html | No aplica | manualCampos, manualAcciones, manualArchivos, imprimirManual | No aplica | DOM/estilos | Manual con índice, ejemplo OCR y media print | ayuda-campos.js relativo y local |
| DocuArchiCore | Función PS modificada | src/ServidorLocal.ps1 | No aplica | Resolver-PeticionAsistente | Estado y Contexto: sin tipo declarado | Sin retorno funcional, escribe HTTP | Añade dos recursos estáticos literales y CSP para manual | ReadAllBytes, Crear-RespuestaAsistente, diagnóstico existente |

Efectos/validación semántica: textContent evita interpretar texto de ayuda como HTML; no se lee ninguna respuesta del usuario para construir la ayuda. Instalar no modifica valores, checks, eventos ni políticas. Conserva aria-describedby previo y la validación posterior conserva la ayuda al agregar/quitar mensajes de error. Ayuda de checkbox se inserta después del label, sin alterar su layout. Controles opcionales permanecen dentro de sus secciones/labels condicionales. Manual sin host específico no intenta iniciar una sesión.

## Casos de uso y verificación

Actor externo: persona que configura menús/perfiles; responsable DB ejecuta archivos después, fuera del alcance de este cambio.

| Caso | Precondiciones | Flujo principal y resultado | Alternativas/errores |
|---|---|---|---|
| UC-01 Leer ayuda al definir perfil | Sesión local abierta y catálogo OCR cargado | Abrir perfil opcional, leer ayudas de modo/código/nombre, incluir perfil con permisos del catálogo | Campo vacío conserva explicación y agrega error asociado; reutilizar perfil deshabilita nombre sin ocultar ayuda |
| UC-02 Abrir manual contextual | Campo con ayuda | Tab o clic al enlace, nueva pestaña con ancla; formulario conserva valores | File local disponible con sus recursos; noscript explica JS requerido |
| UC-03 Preparar y exportar | Perfil incluido; destino y responsable válidos | Propuesta, revisión y confirmación; cinco archivos y perfil en SQL; sin asignación individual | Botón bloqueado sin confirmar; asignación solo donde se habilitó previamente |
| UC-04 Leer manual offline/imprimir | Archivos HTML/JS locales | Índice por etapa, ejemplos, tabla de archivos; CSS impresión/PDF | No consulta datos ni puede aplicar SQL; verificar registros no certifica React/login |
| UC-05 Crear módulo nuevo siguiendo el ejemplo | Un módulo nuevo, Administrador y ADM_MENU_VER existentes en el destino | Agregar contenedor Contratos, pantalla Consulta de contratos y perfil ADMIN_CONTRATOS_CONSULTA, con los valores de las tablas; tres permisos y paquete5 | Ruta/nombres de ejemplo requieren revisión antes de aplicar; la pantalla no se implementa con el asistente. Crear dos opciones antes de incluir perfil |
| UC-06 Ampliar módulo existente | Terceros con ValueNode ADM-TER-01 existente, visible, tipo ADM y contenedor, con ancestros válidos | Nueva pantalla y subgrupo bajo Terceros; otra pantalla bajo subgrupo nuevo. Plan conserva padre y solo inserta tres opciones | El permiso de ancestros no se copia al perfil; conservar/revisar acceso previo o solicitar definición avanzada. Código/ruta/padre incompatibles bloquean |

Prueba `tests/ayuda-perfiles-navegador.mjs`: seis casos que observan DOM/HTTP serializado/navegación real del navegador, anclas/teclado/aria, construcción perfil OCR, datos conservados, error/cambio de modo, paquete5, file offline, móvil320/oscuro/print, GET200 y POST405 con origen válido. Harness usa módulos reales y snapshot sintético; no abre DB ni aplica SQL. Regresión `tests/bloqueo-sql.mjs`: ocho casos del flujo de bloqueo/confirmaciones/exportación y perfil compartido. `tests/validar-sintaxis.ps1`: sintaxis de PS actual. Evidencias y comandos/hashes en revision-local.json. No se atribuye verificación de DML/MySQL a estas pruebas de ayuda.

Comprobación documental adicional: `node .tmp/comprobar-ejemplo-modulo-nuevo.mjs`, script temporal local de revisión, no nueva suite permanente. Lee valores de las tablas del manual y los introduce en controles reales; verifica contenedor/pantalla/perfil con tres permisos, descarga ADMIN_PERSONALIZADO.json, plan/confirmación/paquete y ROLLBACK sin personas, enlace contextual y ancho320. Ocho pasos registrados en `evidencias/ejemplo-modulo-nuevo.json`; screenshot de ese apartado. El código de negocio/SQL no cambió al agregar el ejemplo.

Comprobación de ampliación: `node .tmp/comprobar-ejemplo-modulo-existente.mjs`, temporal sin suite permanente nueva, introduce las tres tablas del ejemplo en el constructor, observa `arbol`/`diff` HTTP: padre 900002 existente, tres menús propuestos y jerarquía por códigos correcta. Paquete5, tres INSERT de menú, cero UPDATE, sin usuarios y ROLLBACK; enlace y ancho320. Seis pasos en `evidencias/ejemplo-modulo-existente.json`. La nota sobre permisos de ancestros se contrastó con la composición declarada en `Crear-ModeloDespliegueRbac`: resuelve el padre y agrupa únicamente permisos expresos del perfil; la planificación no certifica login/pantalla.

## Diagramas requeridos

Cuatro vistas incrementales; símbolos code_* resuelven a miembros/rutas del inventario anterior. Actores/conceptos se explicitan y no sustituyen código.

```mermaid
flowchart LR
  external_persona["Persona que completa el formulario [external]"] --> code_formulario["plantillas.js: IIFE principal [code]"]
  code_formulario --> code_instalar["instalarAyudaFormulario() [code]"]
  code_instalar --> code_contenido["crearContenidoCampo(campo) [code]"]
  code_contenido --> concept_ayuda["Explicación visible y enlace contextual [concept]"]
```

```mermaid
sequenceDiagram
  actor external_persona as Persona [external]
  participant code_formulario as plantillas.js IIFE [code]
  participant code_instalar as instalarAyudaFormulario() [code]
  participant code_manual as mostrarManualAyuda() [code]
  external_persona->>code_formulario: Abre definición/perfil
  code_formulario->>code_instalar: instalarAyudaFormulario()
  code_instalar-->>external_persona: Ayuda visible, aria-describedby y enlace
  external_persona->>code_manual: Abre ayuda-perfiles.html con hash de campo
  code_manual-->>external_persona: Manual con el mismo contenido
```

```mermaid
flowchart TD
  code_datos["ayuda-campos.js: campos/acciones/archivos [code]"] --> code_instalar["instalarAyudaFormulario() [code]"]
  code_datos --> code_manual["mostrarManualAyuda() [code]"]
  code_instalar --> code_asistente["asistente.html [code]"]
  code_manual --> code_html["ayuda-perfiles.html [code]"]
  code_servidor["Resolver-PeticionAsistente(Estado, Contexto) [code]"] --> code_html
  code_servidor --> code_datos
  external_archivo["Navegador file local sin sesión [external]"] --> code_html
```

```mermaid
stateDiagram-v2
  [*] --> Definicion
  Definicion --> Manual: Enlace abre otra pestaña
  Manual --> Definicion: Regresar a pestaña del formulario
  Definicion --> Destino: Validar y continuar
  Destino --> Revision: Preparar propuesta
  Revision --> Paquete: Confirmaciones y generar archivos
  Revision --> Destino: Corregir datos
  Paquete --> [*]
```

Los estados son conceptos del recorrido existente, no clases ni métodos nuevos. Cambiar de pestaña no avanza por sí mismo la etapa del formulario. La validación documental es incremental y manual; no acredita totalidad de casos ni comportamiento de la API principal.
