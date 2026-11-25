# Prompts candidatos para actualizar el listado documental

Estado: propuesta arquitectónica de división del trabajo. Estos identificadores son etiquetas de este catálogo, no tickets SCRUM ni prompts ejecutables aprobados. No se ha implementado código ni creado un cambio OpenSpec por redactar este documento.

Fuente: revisión completa de las 828 líneas, incluida la línea final vacía, de [la exploración consolidada](2026-11-24-exploracion-listado-documentos-permisos-por-modulo.md), SHA256 `b18294187c85983e6aad6704320ea77f8826a4eec5a3dfa95b6cee10b6778fe1`. Las referencias de líneas de este catálogo corresponden únicamente a esa revisión. La [trazabilidad por línea](Evidencias/2026-11-24-trazabilidad-lineas-prompts-candidatos.json) y su copia de la fuente permiten conservarlas si cambia el documento principal.

Se proponen **dos prompts principales**: uno de backend y otro de frontend. Los antiguos BE-00 a BE-06, FE-01 a FE-05 e INT-01 quedan como bloques internos de alcance, dependencias y verificación; no requieren prompts ni sesiones independientes. Las tres ampliaciones condicionadas siguen identificadas sin incorporarse por omisión. Cada implementación deberá recibir su SCRUM real y documentación propia, enlazando sus antecedentes sin acumular cambios en SCRUM-405 o SCRUM-500.

## Resultado exigido por el solicitante

La entrega debe garantizar listado y cambio de tipología integrados realmente con SCRUM-500. Las otras opciones deben estar implementadas hasta su punto de integración: estructura completa devuelta por la API, autorización/elegibilidad en backend, emisión JWT, componentes y flujos del consumidor, contratos y adaptadores probados. Cuando una API ejecutora no esté conectada, se conserva la estructura de la opción autorizada con su estado real de disponibilidad. El siguiente trabajo debe ser conectar esa API y verificar su integración, sin tener que definir permisos, construir interfaces o corregir identidades que se omitieron ahora.

La escritura de tipología vigente admite WF/RA; el soporte de lectura de Gestión de Respuesta no amplía ese PATCH. La apertura no incorpora permiso funcional, propiedad ni firma como barreras. Consulta conserva sus restricciones de lectura. Las políticas propias DocuArchi y las diferencias de eliminación WF/RA no se reemplazan por permisos nuevos inferidos.

## Preguntas funcionales planteadas y límites de lo conocido

Estas preguntas fueron presentadas al solicitante durante la revisión. Mientras no lleguen respuestas, sus efectos permanecen condicionados; no se toma una opción por omisión.

| ID | Decisión requerida | Evidencia que impide asumirla | Prompts afectados |
|---|---|---|---|
| Q-01 | Incorporar ahora resolvers de Producción, DocuArchi y Migración o conservar los consumidores y resolvers actuales con extensiones posteriores | El listado operacional solo admite resolución WF/RA. `PRODUCCION` como entrada transitoria RA no crea un resolver de Producción independiente. | BE-00, BE-01/03/04, FE-01, INT-01 y COND-02. |
| Q-02 | Política objetivo para eliminar archivos ajenos en Radicación: API actual de Producción, recorrido legado de propiedad/maestro WF o política RA explícita | Los dos recorridos inspeccionados no exigen la misma autoridad. | BE-00, BE-06, capacidades de eliminación de BE-03/04 y pruebas de FE-01/INT-01. |
| Q-03 | Habilitación y concesión de firma para RA/COR/MIG, donde no se acreditó fuente específica | Existen fuentes WF, GD y DA por gabinete; no hay una concesión específica verificada para los otros tres contextos. | BE-00, BE-02/03/04 y FE-03. |

Otros puntos se resuelven como entregables explícitos del diseño: fuente/códigos de consulta de versiones; semántica y códigos de maestros de restaurar/eliminar; contrato JSON de capacidades/disponibilidad; ActionIds; operación interna, datos y errores de cada puerto de integración. No se inventan columnas, endpoints o formatos externos para presentar esos puntos como terminados.

## Catálogo principal

| ID | Entorno | Prompt candidato | Objetivo y alcance | Entregable |
|---|---|---|---|---|
| P-BE | Backend | Actualizar integralmente el listado documental y sus acciones | Definir y materializar contrato, proteger contexto, completar JWT, evaluar capacidades y propietarios en backend, devolver estructuras completas e integrar la elegibilidad de tipología con SCRUM-500. Reutilizar las políticas existentes y resolver únicamente decisiones confirmadas. Incluye pruebas backend y su parte de INT-01. | API actualizada, contrato final con ejemplos y referencia de versión/commit, evidencia de pruebas y paquete de traspaso al frontend. |
| P-FE | Frontend | Integrar el listado y completar los flujos documentales | Consumir el contrato P-BE en el workbench existente, integrar tipología con GET/PATCH reales y completar firma, historial, versiones y reemplazo hasta sus adaptadores. Conservar tarea, contexto, navegación y estados. Incluye pruebas frontend y su parte de INT-01. | Consumidor implementado, tipología integrada realmente y otras opciones preparadas para conectar sus APIs, con evidencia que distinga pruebas reales y dobles. |

Se ejecuta primero P-BE en backend y después P-FE en frontend, entregando el contrato final entre ambos. Cada prompt contiene tareas internas secuenciales y puntos de verificación. Consolidar los prompts no elimina pruebas, dependencias ni las preguntas Q-01/Q-02/Q-03; tampoco autoriza a decidirlas automáticamente.

## Desglose interno de los dos prompts

Esta tabla conserva los identificadores anteriores para no perder trazabilidad. BE-00 a BE-06 pertenecen a P-BE; FE-01 a FE-05 pertenecen a P-FE; INT-01 reparte sus comprobaciones entre ambos. Las referencias a estos identificadores en el detalle describen bloques internos, no ejecuciones de prompts separados.

| Bloque | Área | Trabajo interno | Objetivo | Descripción del alcance | Dependencias internas |
|---|---|---|---|---|---|
| BE-00 | Backend | Definir el contrato del listado y el traspaso al frontend | Entregar una especificación que backend implemente y frontend pueda consumir desde su repositorio | Contrato aditivo Dynamic UI, estructura por acción, contexto, capacidades, disponibilidad, entradas/salidas y errores; matriz de fuentes y decisiones pendientes. Entregar ejemplos JSON identificados como especificación, compatibilidad y referencia de versión del contrato. | Exploración y fuentes backend; Q-01/Q-02/Q-03 para las decisiones afectadas. No requiere modificar React. |
| BE-01 | Backend | Proteger contexto documental y desacoplarlo del borrado | Garantizar que todas las acciones operen sobre la fila y contexto autorizados | Corregir H01; impedir que filtros del cliente sustituyan el predicado canónico de relación. Mantener `SOURCE_MODULE` y `Meta.SourceModule` independientemente de `CanDelete`. Preservar contratos de consulta/operacional y `documentsOnly`. | BE-00 para ampliaciones; la corrección del comportamiento vigente tiene evidencia propia. |
| BE-02 | Backend | Completar permisos JWT y corregir metadata | Emitir concesiones específicas, trazables y compatibles | Mapear flags RA/COR/PR/DA/MIG por acción; emitir maestro general de reemplazo desde su flag propio; conservar WF, tipología y agregados existentes. Corregir las ocho divergencias acreditadas. Cerrar y materializar las fuentes pendientes diseñadas, sin otorgamientos automáticos. | BE-00; las fuentes no definidas impiden cerrar su combinación módulo/acción. |
| BE-03 | Backend | Evaluar autorización y elegibilidad de lectura por acción | Obtener decisiones del servidor sin ejecutar mutaciones | Composición de políticas por documento y, cuando proceda, por versión; propiedad e identidades reales, firma, versionamiento, estado y maestros. Separar permiso, restricciones y conexión de API. Delegar eliminación en su política y tipología en BE-05. | BE-01/02 y BE-00; cierre de eliminación sujeto a BE-06. |
| BE-04 | Backend | Devolver estructuras Dynamic UI completas y preparar acciones | Entregar todos los descriptores autorizados y sus contratos de integración | Ampliar los DTOs existentes de forma compatible, generar menús y grupos independientes del borrado, asociar contexto/payloads canónicos y resolver la preparación/despacho de acciones hacia adaptadores. No ejecutar una mutación para pintar el menú ni publicar URLs ficticias. | BE-00, BE-01/03/05; BE-06 para la política de eliminación afectada. |
| BE-05 | Backend | Integrar elegibilidad de tipología con SCRUM-500 | Alinear el menú con la política real de actualización sin duplicar el PATCH | Extraer/reutilizar la política de lectura pertinente, diferenciando acceso al listado de autorización de escritura. Conservar permiso, contrato, validaciones transaccionales y errores del PATCH. No invocar PATCH/no-op/null de retirada como consulta. | BE-01, contrato BE-00 y dependencia SCRUM-500 fijada por fuentes/commits. |
| BE-06 | Backend | Reconciliar y reutilizar la política de eliminación documental | Evitar que la nueva estructura anuncie una autoridad diferente de la operación real | Caracterizar WF/RA, fuente de maestro e identidad comparada. Aplicar la decisión de Q-02; conservar las políticas propias DocuArchi, integridad de tarea y pipeline existente. No crear un permiso normal WF por su ausencia ni confundir eliminación de documento con versión. | BE-00 y Q-02. Los cambios ejecutores concretos dependen de la política elegida. |
| FE-01 | Frontend | Consumir catálogo y capacidades Dynamic UI | Renderizar y despachar todas las opciones autorizadas desde la respuesta backend | Tipos, mappers, registro de handlers/adaptadores y estado del consumidor compartido. Preservar apertura, eliminación existente, selección, filtros, paginación y guards. La integración pendiente no oculta una opción autorizada; no comparar propietarios en React. | Contrato BE-00, BE-01/04; BE-06 para verificar el DELETE afectado. |
| FE-02 | Frontend | Implementar cambio de tipología de punta a punta | Completar la acción prioritaria con GET/PATCH reales | Selector sobre catálogo existente, adaptación de nombres/IDs y null de retirada, cliente tipado del PATCH, errores/no-op y reconciliación con clasificación persistida. Preservar la tarea y evitar respuestas tardías de otro contexto. | FE-01, BE-05 y API SCRUM-500 disponible con contrato verificado. |
| FE-03 | Frontend | Implementar flujo de firma digital hasta su puerto | Dejar la opción funcionalmente preparada para conectar la API de firma | Consumir estructura/capacidades, confirmación e inputs definidos por BE-00, invocación al adaptador y manejo de estados/errores/refresco. No reutilizar anotación de firma o consulta de estado como ejecución de certificado. | FE-01, BE-03/04 y decisión Q-03 para los contextos afectados. |
| FE-04 | Frontend | Implementar historial y acciones sobre versiones | Dejar vista, selección, restauración y eliminación preparadas para conexión | Listado de versiones y estados de carga/vacío/error, selección por identidad de versión, confirmaciones, permisos independientes y adaptadores. No deducir propiedad de versión desde propietario del documento ni sustituir historial documental por versiones del editor. | FE-01, BE-03/04 y contratos/fuentes de historial cerrados en BE-00. |
| FE-05 | Frontend | Implementar flujo de reemplazo normal y maestro | Preparar la misma acción cuando autorice el permiso normal o el maestro general | Selección de archivo y validaciones de entrada acordadas, confirmación, contrato de adaptación, disponibilidad y reconciliación de resultado. Con maestro general no exigir el permiso normal RA/DA u otro módulo; no enviar propietario o uso maestro como autoridad del cliente. | FE-01, BE-02/03/04. Conexión real condicionada a corregir H03 en la API ejecutora. |
| INT-01 | Backend y frontend | Verificar entrega integrada y preparación de las demás APIs | Demostrar el criterio de cierre con evidencia que distinga ejecución real y dobles | JSON serializado, JWT firmado/validado, backend sin escrituras al evaluar, interfaz completa por permisos, cancelaciones/errores y compatibilidad. Tipología real GET/PATCH; otras operaciones contra sus contratos hasta el adaptador y pruebas reales de conexiones verificadas. Revisiones ERR/LEG/DOC y documentación por SCRUM. | Bloques de cada prompt y ampliaciones que entren en alcance. |

## Detalle de salida y aceptación por bloque interno

### BE-00 — Contrato backend y entrega al frontend

Este bloque sustituye al anterior ARQ-00 y forma parte de P-BE. Se realiza en el entorno backend del coordinador, inspeccionando sus repositorios relacionados. Su resultado es documental: contrato, ejemplos JSON, decisiones y traspaso; P-BE continúa con implementación y pruebas de los demás bloques. No requiere disponer del frontend en esa sesión ni editar sus archivos. Las políticas de negocio sin respuesta se registran como pendientes y se consultan al solicitante; la responsabilidad backend no permite inventarlas.

El traspaso debe contener: versión o commit del contrato, rutas y métodos verificados, requests y responses, campos de contexto, estructura completa de las acciones, significado de las capacidades, restricciones y disponibilidad, confirmaciones, errores y reglas de refresco. Los ejemplos de firma/historial/reemplazo pendientes de conexión se identifican como especificación del puerto interno; no acreditan endpoints externos existentes.

FE-01 se ejecuta por separado en el repositorio React y recibe ese paquete como entrada. Allí se verifica su correspondencia con los tipos, mappers, datasource y componentes existentes, y se implementa el consumo. Una incompatibilidad se devuelve al backend como diferencia concreta del contrato; el frontend no redefine permisos, propiedad o reglas de negocio.

Debe entregar un diseño revisable con los valores definitivos del contrato aditivo y la matriz de pruebas. La semántica de `CanReplace`, por ejemplo, no puede servir a la vez para ocultar una acción por falta de integración y para expresar su autoridad: la exploración exige conservar su estructura. El diseño debe fijar qué representa cada indicador, sin presentar `Meta.Capabilities` u otros nombres candidatos como ya aprobados.

Definir contratos internos de puertos para las APIs desconectadas permite desarrollar sus consumidores. No equivale a declarar existente un contrato HTTP externo: el futuro adaptador realizará ese mapeo. Identificar expresamente los datos y decisiones necesarios ahora para evitar prometer que solo falta transporte cuando aún falta diseñar la interacción o el permiso.

Salida verificable: decisiones Q-01/02/03 resueltas o combinaciones expresamente pendientes; contrato completo por acción incluida; compatibilidad con los dos modos de respuesta de `IncludeConfig`; alcance y evidencia diferenciados de SCRUM-500. Este candidato no autoriza DDL, concesiones a usuarios o nuevas políticas de negocio por inferencia.

### BE-01 — Contexto y relación documental

El repositorio asigna el filtro desde el contexto acreditado y después acepta `StructuredFilters`; el mismo campo puede sobrescribirse. Proteger el predicado canónico también frente a variantes de mayúsculas/aliases permitidos y comprobar el total de paginación, sin relajar la política existente de relación `ENLASE` ni el catálogo de gabinetes.

Salida verificable: pruebas de dos radicados del mismo gabinete, intento de cruce mediante filtros, origen no nulo con `CanDelete=false` y coherencia `Values`/`Meta`; consulta sin mutaciones y apertura conservadas. Las fuentes funcionales actuales siguen siendo WF/RA y Consulta hasta que Q-01 incorpore una extensión explícita.

### BE-02 — Concesiones y emisión JWT

Reutilizar los 18 flags normales de versiones comprobados en esquema; los tres WF ya tienen códigos separados y los otros 15 siguen agregados en GD. Emitir el maestro general de reemplazo desde `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO`, no desde el agregado `gd.ver.version.reemplazar`. El inicio directo de WF no carga el perfil GD: seguir todos los puntos de emisión y la relación de identidades, sin incorporar de forma indiscriminada derechos de otros perfiles.

La firma DA tiene fuente por usuario/gabinete; un claim de capacidad no puede convertirla en concesión universal. Conservar la distinción entre `UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO` y `UTIL_VER_MIG_REMPLAZA_VERSION_DOCUMENTO`. Los nuevos permisos de historial, firma pendiente y códigos de otros maestros se concretan desde BE-00, no se inventan como efecto secundario del builder.

Salida verificable: valores 0/1, perfil ausente, permisos exclusivos de otro módulo, maestro sin normal, códigos históricos conservados, token firmado/validado y lectura por backend. Verificar la selección determinista del perfil y renovación real utilizada; no asumir actualización de JWT ya emitidos.

### BE-03 — Políticas de lectura, propiedad y estado

Separar autoridad de la acción, restricciones del documento/versión y disponibilidad de la integración. Un maestro general válido debe permitir preparar reemplazo ajeno sin normal del módulo, conservando contexto y demás restricciones. Un error técnico al evaluar no debe parecer una denegación conocida ni producir una autorización inventada.

Resolver actor, propietario del archivo, asignatario de tarea y propietario del radicado como identidades diferentes. Para operaciones sobre versiones, caracterizar su propietario y estado propios. El legado incluso reutiliza el maestro WF de reemplazo como excepción de propiedad en restauración cuando existe permiso de restaurar; esto no autoriza a inferir que el reemplazo concede la acción. Las políticas se caracterizan por operación, no se copian desde la fórmula de reemplazo.

Salida verificable: capacidades independientes del borrado, maestro general sin normal, restricciones no exceptuadas, prueba de consulta sin SQL/archivo/auditoría mutados, rechazo de referencias de propietario del cliente y motivo seguro sin datos de otros usuarios. No invocar escritores VB, preparadores de SQL/XML o APIs de mutación para consultar una capacidad.

### BE-04 — Estructura completa y preparación/despacho

Usar `UiActionDto`, `DynamicUiActionRequestDto` y la estructura actual de tabla. Devolver identificador, presentación, grupos/hijos autorizados, confirmación, comportamiento, mapeo de datos canónicos, estado de integración y contrato de resultado/refresco. La ubicación exacta de campos nuevos se establece en BE-00. Mantener versiones/configuración compatibles con los consumidores existentes.

No hacer depender el grupo completo de acciones de `deleteActionsAvailable`. Mantener la estructura de firma/historial/reemplazo aunque el usuario no pueda borrar. Restaurar/eliminar versiones conservan autorizaciones propias, incluida la selección cuando todavía no hay versión cargada. Al evaluar no se marca una operación como ejecutada. Retirar la exposición de Agregar que devuelve `added` sin almacenar, sin construir una nueva API de carga fuera de este alcance.

Salida verificable: pruebas del JSON completo, todas las opciones con sus permisos, maestro general como única vía de reemplazo, integración ausente con descriptor presente, contexto correcto en request, caso sin autorización, `IncludeConfig=false` y refresco de configuración al cambiar contexto/permisos.

### BE-05 — Elegibilidad y compatibilidad de tipología

El acceso del listado WF y la escritura SCRUM-500 no tienen las mismas reglas de selección ni propietario efectivo. Reutilizar el núcleo de política que corresponda a escritura con una evaluación de lectura sin selección ficticia, conservando que la API ejecutora vuelve a comprobar todo. No alterar auditoría, recuperación o coordinación SQL/XML para resolver el menú.

Salida verificable: permiso de tipología con borrado denegado; permiso de otro módulo; documento/inventario y referencias inconsistentes; estado/firma/expediente; no-op y retirada condicionada en la API real. Mantener ausencia de `WorkflowAccessMode` y `VersionContrato` en el PATCH actual; el soporte GR general permanece en COND-01.

### BE-06 — Eliminación documental y compatibilidad

En WF, el legado utiliza propiedad o `MASTER_ELIMINA_GABINETE_WORKFLOW`, mientras la regla moderna inspeccionada consulta el maestro UG por gabinete. También compara un login de procedencia diferente. El alcance de la reconciliación debe fijar fuente, identidad y revalidación sin crear un flag normal WF inexistente ni copiar el guard VB `id_tarea <> 0 Or id_tarea <> -1`.

En RA, aplicar la política elegida en Q-02. Conservar las políticas propias de consulta/eliminación DocuArchi; no moverlas al catálogo nuevo por encontrar sus columnas en la base. Reutilizar endpoint y pipeline; no implementar eliminación real en `/action` ni usar el maestro de reemplazo como permiso de borrar.

Salida verificable: coincidencia de capacidad y ejecución, pruebas de identidad/maestro con fuentes opuestas, propietario ajeno, documento principal sin sustituto, relaciones activas, firmas y expediente; revalidación del DELETE y evidencia de compatibilidad del comportamiento elegido. Si se conserva la política actual RA, documentar expresamente que no se está certificando paridad con el recorrido legado.

### FE-01 — Consumo común de acciones

Entrada obligatoria: contrato y ejemplos entregados por BE-00; para conectar la API real, referencia del contrato efectivamente implementado por BE-04 y entorno accesible. Si las sesiones no comparten archivos, adjuntar o copiar el paquete de traspaso al contexto del frontend. No depender de memoria de una conversación backend ni de acceso local a sus repositorios. El consumo puede desarrollarse contra ejemplos contractuales explícitos; la aceptación real exige contrastarlos con la respuesta HTTP del backend.

Ampliar el workbench, datasource, tipos y mappers existentes en `D:/imagenesda/React/DocuArchiCore.react`. La copia bajo `GestorDocumental` es un antecedente diferente. El consumidor operacional y DELETE ya existen: conservarlos y agregar rutas de despacho por acción, evitando que toda opción desconocida termine en el `/action` que hoy solo soporta ver/agregar y rechaza eliminar.

Salida verificable: el menú proviene del contrato del servidor; `CanDelete=false` no borra otras opciones o el contexto; abrir mantiene su comportamiento; integración pendiente, cancelación y error no simulan éxito; navegación/tarea/filtros/paginación y guards vigentes se conservan. No convertir `RequiredClaimsAny/All` o valores enviados por el cliente en autoridad backend.

### FE-02 — Tipología real

Reutilizar los clientes GET existentes y agregar el cliente/adaptador del PATCH donde falte. El listado usa `IdTareaWorkflow`/`IdRutaWorkflow`; el PATCH utiliza `IdTareaWf`/`IdRutaWf`. La selección del catálogo corresponde al ID canónico de tipología, no al ID de regla. Diferenciar selección inicial, omisión y null explícito de retirada.

Salida verificable: GET/PATCH reales para los contextos admitidos, petición con campos exactos, clasificación de la respuesta persistida, `CambioAplicado=false`, conflictos y errores `Code`/`UserMessage`/`RequestId`, cancelación de lectura, respuesta tardía y ausencia de reintento automático del PATCH incierto. No mapear GR a RA para superar una denegación.

### FE-03 — Firma preparada

Construir el flujo desde la estructura autorizada y el contrato interno cerrado en BE-00. Los inputs de firma no se suponen desde el video, que solo acredita una confirmación cancelada. Conservar su diferencia con anotaciones y páginas anotadas; no crear una URL de firma tomando la de consulta de estado.

Salida verificable: opciones autorizadas, confirmación/cancelación, adaptación de identidad documental, integración pendiente visible y errores/resultados contra un doble del puerto. El doble se limita a pruebas; la operación de firma con certificado no se declara ejecutada hasta conectarla y verificarla.

### FE-04 — Historial y operaciones de versión

La vista debe permitir representar y seleccionar versiones conforme al contrato interno acordado; los estados activo, firmado o propietario solo habilitan operaciones mediante decisiones del backend. Restaurar/eliminar conservan permisos separados de consulta y entre sí. No fabricar un historial cuando el adaptador real no está conectado.

Salida verificable: permiso de lectura con mutaciones ausentes, permisos parciales, ausencia de selección, ID de versión canónico, confirmaciones, cancelación, carga/vacío/error y actualización tras resultado confirmado. Registrar qué escenarios usan dobles y qué conexión real aún falta.

### FE-05 — Reemplazo preparado

Usar un mismo flujo de reemplazo para vía normal o maestra, según capacidad backend; no forzar la concesión normal cuando autoriza el maestro general. Aplicar las validaciones de archivo acordadas en BE-00 y no inferir formato admitido por cualquier módulo desde la existencia de una API PDF. Conservar la diferencia entre reemplazo completo y persistencia de páginas anotadas.

Salida verificable: apertura del flujo con solo maestro general, propiedad ajena resuelta por backend, archivo inválido, confirmación/cancelación, integración ausente y resultados del puerto sin cambios optimistas falsos. H03 y auditoría de actor/propietario son condición para conectar el endpoint ejecutor existente; no se cierran por agregar un selector de archivo.

### INT-01 — Cierre demostrado

Comprobar tanto configuración completa como respuestas de solo filas y consumo React. Probar permisos cruzados, maestros, restricciones y ausencia de escrituras durante evaluación. La interacción de tipología requiere una API SCRUM-500 cuyo checkout/commit y configuración se hayan verificado; las pruebas históricas consultadas no prueban el consumidor nuevo.

Para las demás opciones, la prueba debe recorrer interfaz → datasource → adaptador → contrato de resultado/error, utilizando dobles controlados si la API está pendiente. Registrar por acción qué se ejecutó realmente, qué se probó hasta el puerto y qué integración queda pendiente. Probar Production, correlación y sanitización de las fronteras modificadas, con los límites de los contratos existentes. No incorporar nuevas tareas a CI por esta propuesta.

## Ampliaciones condicionadas y dependencias externas

| ID | Área | Objetivo | Condición y alcance |
|---|---|---|---|
| COND-01 | Backend y frontend | Extender escritura de tipología para Gestión de Respuesta | Si se incorpora ese objetivo, formalizar el refinamiento 26 en un cambio dependiente propio. No mandar un campo nuevo al PATCH vigente ni ampliar estados WF por inferencia. Incluye contrato, autorización GR, persistencia y nueva E2E; no se da por implementado en SCRUM-500. |
| COND-02 | Backend y frontend | Agregar contextos operacionales no soportados | Si Q-01 incluye ahora Producción/DocuArchi/Migración, caracterizar sus resolvers, identidades, acceso y consumidores, y agregarlos con contrato y pruebas propios. Los flags físicos no resuelven su pertenencia documental; no se deducen nuevos SourceModule desde prefijos de claims. |
| COND-03 | Backend, con validación de integración frontend | Autorizar y auditar la API ejecutora de reemplazo antes de conectarla | H03, lectura del propietario real, actor separado y uso maestro en ambos recorridos PDF; consistencia archivo/auditoría y errores. Es una dependencia del ejecutor, no un resultado de las pruebas con doble de FE-05. Requiere su diseño/alcance propio cuando vaya a conectarse. |

La construcción de APIs ejecutoras de firma, historial, restauración o eliminación de versiones donde no existan es una dependencia futura diferenciada. Este catálogo no inventa sus rutas HTTP ni las convierte silenciosamente en tareas del listado; exige que las opciones, permisos, contratos internos y adaptadores del listado queden completos.

## Orden de trabajo y traspasos

La separación de repositorios se conserva durante toda la ejecución:

| Paso | Entorno de ejecución | Entrada | Resultado que se entrega al siguiente entorno |
|---|---|---|---|
| 1. P-BE completo | Backend | Exploración, código y decisiones confirmadas | Contrato, implementación, evidencia backend y paquete final de traspaso. BE-00 a BE-06 y verificaciones backend de INT-01 son sus tareas internas. |
| 2. P-FE completo | Frontend | Paquete final de P-BE y acceso al entorno cuando se integre | Consumidor, flujos y evidencia frontend/E2E. FE-01 a FE-05 y verificaciones del consumidor de INT-01 son sus tareas internas. |

INT-01 describe un criterio de aceptación compartido. No exige un repositorio combinado: las comprobaciones backend se incorporan a los prompts BE y las del consumidor a los FE, con referencias cruzadas a sus resultados. Para tipología deben fijarse tanto la versión del listado como la de SCRUM-500 utilizada.

BE-00 cierra los contratos y políticas. BE-01 y las concesiones ya acreditadas de BE-02 pueden prepararse con sus fuentes, sin fabricar decisiones pendientes. BE-05 se apoya en SCRUM-500 y puede avanzarse en paralelo técnico con los proveedores restantes de BE-03. BE-06 resuelve la eliminación incluida; BE-04 compone los resultados y FE-01 fija el consumo común. FE-02/03/04/05 son flujos distintos sobre esa base; INT-01 verifica el conjunto. Esta secuencia de dependencias no autoriza a desplegar componentes incompletos ni implica delegación a agentes.

En cada prompt ejecutable se deberán fijar objetivo, área/repositorios, contratos afectados, entradas/salidas, exclusiones, dependencias, decisiones resueltas, pruebas y evidencia. Asignar el SCRUM real antes de implementar/publicar y enlazar documentación previa. No crear tickets ficticios ni alterar el plan activo de SCRUM-500 como efecto de este catálogo.

Los traspasos a repos hermanos deben enlazar explícitamente [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01 a LEG-08](../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01 a DOC-08](../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Declarar aplicabilidad real por bloque. Los prompts backend que creen/modifiquen contratos o errores deben exigir inspección de consumidores, propagación de causa, sanitización antes de truncar, correlación y diagnóstico en Production, compatibilidad HTTP serializada y evidencia vigente `architecture-review.json.apiErrorReview`. No acreditar cumplimiento por compilación o `prompt-review`.

Para C# nuevo/modificado, exigir nombres descriptivos en español, XML útil por método/interfaz/constructor y revisión semántica por miembro con SHA256, incluyendo excepciones de compatibilidad justificadas. El cierre documental adoptado registra inventario, diagramas, casos y evidencia local propia; no introduce CI ni declara fidelidad funcional total por consistencia estructural. En frontend, consumir y preservar el diagnóstico API; no prometer que una etiqueta de UI sustituye evidencia backend.

## Hallazgos que condicionan la redacción final

1. La fórmula ilustrativa de `CanReplace` incluye disponibilidad de funcionalidad, mientras el alcance exige describir la acción aunque falte integración. Separar autoridad/visibilidad de ejecución en BE-00 y BE-03/04; no esconder la opción por usar un único booleano.
2. `CanRestoreVersion` y `CanDeleteVersion` no pueden certificar una versión no seleccionada o no cargada. El contrato debe distinguir permiso del documento/contexto y elegibilidad de la versión elegida.
3. La tabla original junta listar y visualizar y presenta lectura de versiones por acceso/configuración; las aclaraciones posteriores separan apertura y exigen permiso de historial. Conservar literalmente la tabla aprobada y transportar las aclaraciones, sin restaurar la interpretación inicial.
4. La matriz es objetivo; los resolvers operacionales reales son WF/RA. Preparar un catálogo transversal no prueba que ya existan contextos operacionales de todos los módulos.
5. Un claim emitido por builder no prueba que llegue al JWT del inicio directo WF ni que el endpoint lo consuma. BE-02 e INT-01 deben observar la cadena completa.
6. El `master` de reemplazo, el maestro WF de eliminación y los maestros UG/GG son concesiones diferentes. Sus fuentes y excepciones no se sustituyen entre prompts.
7. Existe implementación operacional y DELETE en el React actual. Crear otra variante basada en el checkout viejo introduciría duplicación y perdería sus regresiones.
8. El PATCH de tipología y el GET tienen contratos distintos; el mapper genérico de `/action` no puede reenviar al PATCH todo su payload.
9. El endpoint `/action` existente devuelve una instrucción `added` sin persistir. Ese resultado no es una operación nueva válida ni una referencia para simular firma/restauración/reemplazo.
10. SCRUM-500 continúa como dependencia con su cierre propio; los commits y los resultados antiguos de sus pruebas no equivalen a despliegue ni validación de esta implementación nueva.

## Base local inspeccionada

| Repositorio / checkout | HEAD observado al revisar |
|---|---|
| Coordinador | `dc950f726b7dd02100e3501e21648153937ecf14` |
| MiApp.Services | `68f1b7c536ab182d718335691e819ef36e3e3c32` |
| MiApp.DTOs | `9b24f259366c997f0264b80e5d87abf739bc29e5` |
| MiApp.Repository | `dc77938a2adeb4380d9248edf1cc80a3b54b4bb8` |
| MiApp.Models | `bdcaffebe88549756182dcd8cbf9bb7c964cd3e0` |
| DocuArchi.Api principal | `c51c35f1150f73f97d57d55f43302f8b52701392` |
| DocuArchi.Api worktree SCRUM-500 | `dac6749e7ad6bb3551be0dd68d0fdfc0663c6484` |
| React en `D:/imagenesda/React/DocuArchiCore.react` | `4ae555098f169dceaef1b5899045f59ca12c327c` |

Estos HEAD identifican el estado leído y no son una orden de cambiar ramas. El inventario de cambios locales y hashes de las fuentes de esta revisión se conserva en la evidencia por línea. Revalidar la base antes de ejecutar prompts.

Verificación realizada para este catálogo: lectura completa de la exploración y normas, contraste estático de fuentes relevantes y consumidores, existencia de referencias, hashes y estado de checkouts. No se ejecutaron APIs, migraciones, eliminación, firma, reemplazo o pruebas funcionales durante la preparación de esta lista. No se marca un PASS de implementación ni se afirma que estén cerradas las preguntas pendientes.
