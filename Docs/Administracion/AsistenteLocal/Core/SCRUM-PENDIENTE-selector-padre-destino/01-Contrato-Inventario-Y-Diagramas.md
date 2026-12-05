# Contrato e inventario incremental

## Alcance y normas

Repositorio DocuArchiCore. Fuentes documentadas: `Tools/administracion-local/plantillas.js`, `ayuda-campos.js`, `ayuda-perfiles.html`, README. Contexto de producción: sesión/carga de conexiones en `asistente.html`, transporte en `src/ServidorLocal.ps1`, `ConsultasRbac.ps1`, `ConfiguracionRbac.ps1`, `DesplieguesRbac.ps1`, `PlantillasRbac.ps1`, `PaquetesSql.ps1` y `Diagnostico.ps1`. No se modifican esos archivos de producción. Backend/SQL/C#/repos hermanos excluidos de implementación porque las consultas y validación necesarias ya existen.

ERR-01..08 no aplican: solo consumidor frontend de APIs existentes, sin rutas/cuerpos/serialización/status/errores/autorización nuevos o modificados. LEG C# no aplica. Nombres/comentarios/firmas/efectos JS revisados por miembro. Revisión documental manual incremental: inventario, contratos consumidos, casos y cuatro diagramas/hashes; sin adoptar ni declarar certificación Roslyn/DOC política v1. La compilación o OpenSpec no sustituyen esta revisión ni las pruebas observadas.

## Contrato consumido y fronteras

| Operación existente | Entrada | Autorización observada | Uso/salida |
|---|---|---|---|
| POST `/local/session` | Bootstrap del iniciador o reanudación existente | Secreto/cookie local según recorrido existente | Establece sesión; no alterado |
| GET `/local/conexiones` | Ninguna de negocio | Sesión local existente | Conexiones aprobadas cargadas por inicioSesionLocal; se reutilizan en ambos selectores |
| POST `/local/consultas` | connectionId, operation=`menu`, parameters.page/pageSize=200 | Cookie de sesión y token CSRF existentes; host/origen loopback | items/total/page; consultar recorre todas las páginas con límite existente; backend ejecuta catálogo SELECT y lee snapshot RBAC |
| POST `/local/despliegues/planes` | Plantilla/códigos, conexión, responsable/motivo y asignación opcional existente | Sesión/CSRF, validación de padre/raíz/esquema/relaciones actuales | Revalida dependencias en el destino; frontend no acredita permisos ni autoridad por seleccionar un grupo |

La plantilla conserva referencias ValueNode sin connectionId/IDs físicos. El catálogo del selector está ligado a menuDestinoConexion y nunca viaja en el JSON. Consulta paginada no equivale a un snapshot atómico entre peticiones; el plan backend y la prevalidación SQL existentes vuelven a comprobar las dependencias. No se cambia ese contrato ni la forma de aplicar 00+02.

## Inventario por miembro

Ruta base `Tools/administracion-local`. Funciones privadas dentro de IIFE de `plantillas.js`; tipos JS observados, no declarados.

| Repo | Tipo | Ruta | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno observado | Descripción | Dependencias |
|---|---|---|---|---|---|---|---|---|
| DocuArchiCore | Estado nuevo | plantillas.js | No aplica, IIFE | menuDestinoConexion | No aplica | string | Vínculo del catálogo a la conexión consultada | menuDestino, portableConexion |
| DocuArchiCore | Función nueva | plantillas.js | No aplica, IIFE | obtenerContenedoresDestino | Ninguno | array de objetos codigo/ruta/nodo | Recorre ancestros, detecta ciclos/IDs/códigos duplicados, exige contenedor ADM visible hasta raíz válida | menuDestino, menuDestinoConexion, Map/Set |
| DocuArchiCore | Función nueva | plantillas.js | No aplica, IIFE | sincronizarSelectorPadres | Ninguno | undefined, DOM | Combina raíz, grupos de definición y destino con rutas; conserva código manual | obtenerContenedoresDestino, opcion, mostrarContenidoUbicacion |
| DocuArchiCore | Función nueva | plantillas.js | No aplica, IIFE | mostrarContenidoUbicacion | Ninguno | undefined, DOM | Muestra hijos directos existentes/propuestos; textos sin interpretar HTML | menuDestino, definicion, Map, createElement/textContent |
| DocuArchiCore | Función nueva | plantillas.js | No aplica, IIFE | cargarConexionesUbicacion | Ninguno | Promise de undefined | Reutiliza conexiones aprobadas de sesión y conserva selección en ambos selectores | inicioSesionLocal, conexiones, opcion |
| DocuArchiCore | Función nueva | plantillas.js | No aplica, IIFE | consultarUbicacionesDestino | Ninguno | Promise de undefined | Vacía catálogo antes de consultar, publica solo respuesta completa, conserva vacío si falla | consultar('menu'), sincronizarSelectorPadres, estado visible |
| DocuArchiCore | Función modificada | plantillas.js | No aplica, IIFE | cargarDestino | Ninguno | Promise de undefined | Sincroniza conexión, reinicia identidades/asignación y consulta catálogo nuevamente | invalidarPortable, consultarUbicacionesDestino |
| DocuArchiCore | Función modificada | plantillas.js | No aplica, IIFE | mostrarDefinicion | value:objeto | undefined, DOM/estado | Actualiza también contenedores propuestos del selector | sincronizarSelectorPadres |
| DocuArchiCore | Función modificada | plantillas.js | No aplica, IIFE | sincronizarCondiciones | Ninguno | undefined | Habilita consulta solo con conexión elegida y sin operación ocupada | ocupado, DOM |
| DocuArchiCore | Callbacks modificados/nuevos | plantillas.js | No aplica, IIFE | portableContinuar.onclick, portableConexionUbicacion.onchange, portableConsultarUbicaciones.onclick, portableUbicacion.onchange, portablePadre input, inicialización | Event cuando lo proporciona navegador; funciones sin parámetros declarados | undefined o Promise según callback | Continuar conserva destino; cambiar conexión invalida; elegir ubicación completa código; código manual sincroniza selección | ejecutar, helpers anteriores |
| DocuArchiCore | Datos modificados | ayuda-campos.js | No aplica, IIFE | campos, acciones | No aplica | arrays de contenido público | Dos controles nuevos, código padre automático y acción de consulta, manual compartido | IDs portableConexionUbicacion/portableUbicacion |
| DocuArchiCore | HTML modificado | ayuda-perfiles.html | No aplica | ejemplo-modulo-existente | No aplica | HTML | Guía de consulta y selección, contenido/permiso de ancestros | ayuda-campos.js |

Revisión semántica: destino limpio antes de cada lectura, incluso refresco mismo destino; resultados de páginas se guardan en variable local del lector y solo se publican al terminar; cambiar conexión invalida plan/paquete. Selector ofrece solo contenedores con ruta raíz completa, excluye pantallas/ocultos/no ADM/huérfanos/ciclos/descendientes de pantallas. Validación cliente de ubicaciones es más estricta en tipo de ancestros que la comprobación histórica backend; no cambia backend ni autoriza peticiones manuales. Código manual/importación siguen pudiendo expresar referencias que se revisan al planificar. No se infieren permisos de ancestros. textContent protege nombres/códigos recibidos. Al agregar contenedor normalizado, se ofrece como [en definición] sin insertar IDs ni conexión en la plantilla. Eventos se serializan con ejecutar y controles deshabilitados durante consultas, sin permitir al usuario mezclar páginas de conexiones desde la UI.

## Casos y alternativas

| Caso | Actor/precondición | Flujo/resultado | Alternativa/error |
|---|---|---|---|
| UC-01 Elegir ubicación existente | Persona con sesión local y conexión aprobada | Consultar grupos, elegir ruta por nombre, revisar contenido, agregar pantalla con código padre completado | Padre ausente/oculto/no ADM/pantalla no se ofrece; código avanzado se comprueba al preparar |
| UC-02 Agregar bajo propuesta | Definición con contenedor | Selector muestra grupo [en definición]; nueva pantalla referencia su ValueNode | JSON no lleva IDs ni connectionId; backend comprueba cadena completa |
| UC-03 Cambiar destino | Catálogo A consultado | Cambiar a B elimina A antes de consulta y conserva B al continuar | Falla B o segunda página: no quedan opciones parciales ni de A; grupos propuestos/raíz siguen como definición |
| UC-04 Preparar/exportar | Definición y responsable válidos | Reconsulta en Destino, planifica con esa conexión, confirma y obtiene paquete5 con ROLLBACK | Petición con padre pantalla obtiene409 existente; seleccionar no evade backend/CSRF |
| UC-05 Comprobar base real | Configuración local ya autorizada y flag explícito del script | Lectura menu por proveedor real y selección de grupo; evidencia de conteos/banderas | No se generan planes/paquetes ni se guarda catálogo; no certifica permisos/login/OCR |

Diez pruebas de selector en `selector-ubicacion-navegador.mjs`, seis de ayuda y ocho de bloqueo existentes adaptados al inventario de 29 controles. Harness `servidor-bloqueo-sql.ps1 -SelectorUbicacion` añade cuatro conexiones y más de 200 filas, nodos inválidos y lectura parcial fallida, solo en modo QA; recorrido anterior sin switch conserva fixture previo. No se agrega CI. Ver resultados actuales y límites en revision-local.json.

## Diagramas requeridos

Cuatro vistas incrementales. code_* corresponde al inventario/contrato consumido; external_* representa persona/backend fuera del cambio, concept_* estados de interacción.

```mermaid
flowchart TD
  external_persona["Persona [external]"] --> code_consulta["consultarUbicacionesDestino() [code]"]
  code_consulta --> external_catalogo["POST /local/consultas existente [external]"]
  code_consulta --> code_selector["sincronizarSelectorPadres() [code]"]
  code_selector --> code_filtro["obtenerContenedoresDestino() [code]"]
  code_selector --> code_contenido["mostrarContenidoUbicacion() [code]"]
  code_contenido --> concept_padre["Código padre completado [concept]"]
```

```mermaid
sequenceDiagram
  actor external_persona as Persona [external]
  participant code_consulta as consultarUbicacionesDestino() [code]
  participant external_api as /local/consultas existente [external]
  participant code_selector as sincronizarSelectorPadres() [code]
  external_persona->>code_consulta: Consultar grupos
  code_consulta->>code_selector: Vaciar catálogo antes de leer
  loop Páginas de 200
    code_consulta->>external_api: menu, connectionId, page, pageSize
    external_api-->>code_consulta: items y total
  end
  code_consulta->>code_selector: Publicar resultado completo ligado a conexión
  code_selector-->>external_persona: Grupos por nombre/ruta y contenido
```

```mermaid
flowchart LR
  code_sesion["asistente.html: inicioSesionLocal [code]"] --> code_conexiones["cargarConexionesUbicacion() [code]"]
  code_conexiones --> code_catalogo["menuDestino y menuDestinoConexion [code]"]
  code_definicion["mostrarDefinicion(value) [code]"] --> code_selector["sincronizarSelectorPadres() [code]"]
  code_catalogo --> code_selector
  code_ayuda["ayuda-campos.js [code]"] --> code_manual["ayuda-perfiles.html [code]"]
  code_ayuda --> code_selector
```

```mermaid
stateDiagram-v2
  [*] --> SinConsulta
  SinConsulta --> Consultando: Conexión elegida y botón
  Consultando --> Disponible: Todas las páginas correctas
  Consultando --> SinConsulta: Fallo, catálogo vacío
  Disponible --> SinConsulta: Cambio de conexión
  Disponible --> Consultando: Refrescar retira catálogo previo
  Disponible --> Propuesta: Elegir grupo y agregar opción
  Propuesta --> Consultando: Continuar a destino reconsulta
```

Estados son conceptos de interacción, no métodos nuevos. Lecturas reales no constituyen aplicación de SQL ni pruebas de fidelidad completa del comportamiento administrativo.
