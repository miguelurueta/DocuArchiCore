# Contrato e inventario incremental de perfil opcional

## Alcance

Fuentes DocuArchiCore: `Tools/administracion-local/plantillas.js`, `ayuda-campos.js`, `ayuda-perfiles.html`, README. Contexto: sesión/asistente.html, Normalizar-PlantillaRbac, Crear-ModeloDespliegueRbac, exportador SQL y transporte/diagnóstico existentes. Se excluyen C#, repos hermanos, API principal, DB/SQL de producción y CI porque no se modifican. El harness y las pruebas son fuente de verificación, no producción.

ERR-01..08 no aplican: frontend que sigue consumiendo validaciones/planes/paquetes con el mismo contrato y tratamiento HTTP. El valor UI ninguno no se envía como modo backend: se representa con perfiles:[] ya permitido. LEG C# no aplica. Revisión documental manual incremental de JS, inventario/efectos/casos/cuatro vistas y hashes vigentes; sin adoptar ni certificar Roslyn/DOC política v1. No se infiere comportamiento por un PASS textual o de sintaxis.

## Contrato observable y consumido

Panel de perfil abierto por defecto. Selector ninguno/definir/requerir. Ninguno oculta/deshabilita código/nombre/botón, permite continuar y no añade perfil. Elegir definir/requerir cambia borrador visible; botón Incluir perfil realiza declaración. Estado muestra cantidad real declarada.

Al elegir ninguno, se toma el JSON del editor, se valida una copia con perfiles vacíos mediante POST `/local/plantillas/validaciones` (cookie/CSRF/host/origen existentes) y solo tras éxito se reemplaza la definición. No se toca el destino. Si ya está vacío y no hay perfiles previos, se limpia asignación pendiente sin validar una definición vacía aún sin menús. Una propuesta inválida restaura el modo declarado anterior y mantiene el texto del editor para corregirlo.

POST `/local/despliegues/planes` sigue recibiendo plantilla, responsable/motivo, conexión y asignacion:null cuando no hay perfiles. POST `/local/paquetes` mantiene confirmaciones e inventario de cinco archivos. No se crean nuevas rutas/cuerpos/DTOs/status. Sin perfiles no hay registros de adm_perfil/adm_perfil_permiso/adm_usuario_perfil en el diff ni en el DML del ensayo; menú/adm_permiso/adm_menu_permiso siguen presentes. El paquete no revoca perfiles previos y termina en ROLLBACK. Backend sigue rechazando asignación fuera de conexiones de prueba y referencias inválidas.

## Inventario por miembro

Ruta base Tools/administracion-local; propietario JS IIFE de plantillas.js salvo indicación. Tipos observados, no anotados.

| Repo | Tipo | Ruta | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno observado | Propósito/dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Función nueva | plantillas.js | No aplica, IIFE | sincronizarDatosPerfil | plantilla:objeto, reiniciar:boolean=false | undefined, DOM | Refleja perfiles cargados, conserva borrador salvo sincronización explícita y limpia asignación si no quedan perfiles; sincronizarCondiciones |
| DocuArchiCore | Función nueva | plantillas.js | No aplica, IIFE | cambiarModoPerfil | Ninguno | Promise de undefined | Invalida plan, valida copia sin perfiles, restaura modo en fallo; desdeEditor, validarEditor, sincronizarDatosPerfil |
| DocuArchiCore | Función modificada | plantillas.js | No aplica, IIFE | sincronizarCondiciones | Ninguno | undefined, DOM | Datos/botón condicionales según modo/ocupado, estado y asignación solo con perfiles declarados |
| DocuArchiCore | Función modificada | plantillas.js | No aplica, IIFE | mostrarDefinicion | value:objeto, opciones:{sincronizarPerfil:boolean=false}={} | undefined, DOM/estado | Canonicaliza vista y sincroniza perfiles; sin borrar importados |
| DocuArchiCore | Función modificada | plantillas.js | No aplica, IIFE | validarEditor | opciones:{plantilla:string=editor.value,sincronizarPerfil:boolean=false}={} | Promise de respuesta | Permite validar copia sin modificar editor antes del éxito; contrato servidor intacto |
| DocuArchiCore | Función modificada | plantillas.js | No aplica, IIFE | cargarCatalogo | Ninguno | Promise de undefined | Reinicia modo a lo realmente declarado al cargar OCR/nueva definición |
| DocuArchiCore | Callbacks modificados | plantillas.js | No aplica, IIFE | portablePerfilModo.onchange, portableAgregarPerfil.onclick, portableArchivo.onchange | Ninguno declarado | undefined/Promise según callback | Cambio serializado por ejecutar, guardia en ninguno, importación refleja perfiles sin borrarlos |
| DocuArchiCore | DOM modificado | plantillas.js | No aplica | portablePerfilPanel, portablePerfilModo, portableEstadoPerfil, portablePerfilDatos | No aplica | DOM | Panel visible y modo inicial ninguno, datos condicionales y mensaje de cantidad declarada |
| DocuArchiCore | Contenido modificado | ayuda-campos.js | No aplica, IIFE | campos: portablePerfilModo | No aplica | Objeto de textos | Explica tres opciones y efecto solo en propuesta; render accesible existente |
| DocuArchiCore | HTML modificado | ayuda-perfiles.html | No aplica | sin-perfil, índice y ejemplo de ampliación | No aplica | HTML | Guía de omitir perfiles y vínculos, asignación/importación |

Revisión semántica: ningún valor ninguno alcanza Normalizar-PlantillaRbac; perfiles vacíos usan contrato actual. Se clona mediante JSON del editor, no se muta la última definición válida antes de respuesta. Omisión invalida plan/paquete y limpia checkbox, perfil destino, destinatario/login y reactivar pendientes; responsable/motivo y menús se conservan. Error de JSON no limpia silenciosamente perfiles y restaura vista previa; posterior exportación exige JSON válido. Cargar/importar sincroniza modo explícitamente; incluir una opción normal no convierte un borrador de perfil en declaración. Un perfil importado con modo requerir conserva todos los demás perfiles y datos; la omisión explícita elimina todas las declaraciones, no solo el primero.

## Casos y pruebas

| Caso | Actor/precondición | Flujo y resultado | Alternativas/errores |
|---|---|---|---|
| UC-01 Solo menú | Persona con sesión y catálogo OCR/nueva definición | Dejar ninguno, completar menú/destino, planificar/confirmar/exportar; SQL de navegación sin DML de perfil | No exige código/nombre; mantiene permisos del menú |
| UC-02 Incluir y retirar perfil | Definir/requerir e Incluir perfil | Elegir ninguno retira perfiles de propuesta y conserva menús/permisos | No revoca DB ni integrantes; se replanifica |
| UC-03 Importar | JSON válido con perfiles múltiples | Preserva todos, refleja primero y cantidad; descarga conserva array | JSON inválido al omitir conserva editor y modo previo para corregir |
| UC-04 Limpiar prueba | Conexión test aislada y asignación pendiente | Volver a definición, elegir ninguno; checkbox/identidad/reactivar se limpian y plan asignacion no-solicitada | Sin perfiles no se habilita asignación; reglas backend intactas |

Ocho casos de `tests/perfil-opcional-navegador.mjs` observan UI/HTTP/diff/SQL descargado. Harness existente añade switch PerfilOpcional solo QA para purpose=test; sin switch conserva comportamiento previo. Regresiones: ayuda6, bloqueo8, selector10. No DB real ni DML aplicado. Evidencias/capturas/sources SHA256 y comandos en revision-local.json. No CI.

## Cuatro vistas requeridas

code_* resuelve a inventario; actores/estados son externos/conceptuales explícitos.

```mermaid
flowchart TD
  external_persona["Persona [external]"] --> code_modo["portablePerfilModo [code]"]
  code_modo --> code_cambio["cambiarModoPerfil() [code]"]
  code_cambio --> code_validar["validarEditor(opciones) [code]"]
  code_validar --> code_mostrar["mostrarDefinicion(value, opciones) [code]"]
  code_mostrar --> code_sincronizar["sincronizarDatosPerfil(plantilla, reiniciar) [code]"]
```

```mermaid
sequenceDiagram
  actor external_persona as Persona [external]
  participant code_cambio as cambiarModoPerfil() [code]
  participant code_validar as validarEditor(opciones) [code]
  participant external_api as API validaciones existente [external]
  participant code_mostrar as mostrarDefinicion(value, opciones) [code]
  external_persona->>code_cambio: Elegir No incluir perfil
  code_cambio->>code_validar: Copia con perfiles vacíos, sin cambiar editor
  code_validar->>external_api: POST /local/plantillas/validaciones
  external_api-->>code_validar: Plantilla normalizada
  code_validar->>code_mostrar: Reemplazar solo tras éxito
  code_mostrar-->>external_persona: Sin perfiles declarados y sin asignación pendiente
```

```mermaid
flowchart LR
  code_ui["plantillas.js [code]"] --> code_campos["sincronizarCondiciones() [code]"]
  code_ui --> code_estado["sincronizarDatosPerfil(plantilla, reiniciar) [code]"]
  code_ayuda["ayuda-campos.js [code]"] --> code_manual["ayuda-perfiles.html [code]"]
  code_ui --> external_validacion["Validación backend existente [external]"]
  external_validacion --> concept_json["perfiles:[] o perfiles expresos [concept]"]
```

```mermaid
stateDiagram-v2
  [*] --> SinPerfil
  SinPerfil --> Borrador: Elegir crear o reutilizar
  Borrador --> Declarado: Incluir perfil
  Declarado --> SinPerfil: Elegir ninguno y validar copia
  Declarado --> Declarado: Fallo de omisión conserva modo y datos previos
  SinPerfil --> Declarado: Importar plantilla con perfiles
  Declarado --> SinPerfil: Cargar catálogo sin perfiles
```

Los estados describen intención del formulario, no nuevas clases/servicios. Su consistencia documental no acredita funcionalidad completa del acceso final.
