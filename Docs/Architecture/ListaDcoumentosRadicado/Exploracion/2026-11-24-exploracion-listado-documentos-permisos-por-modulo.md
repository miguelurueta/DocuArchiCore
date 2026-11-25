# Exploración del listado documental y sus permisos por módulo

Fecha de consolidación: 2026-11-24. Revisión arquitectónica de la exploración del 23 y 24 de noviembre de 2026.

El listado documental puede compartir interfaz y servicios entre módulos, pero cada acción debe conservar la autorización del módulo funcional y del documento. Existen permisos históricos suficientes para buena parte del versionamiento; el problema principal es que su traducción actual al JWT agrupa módulos distintos y algunas operaciones modernas no acreditan esos permisos.

Este archivo consolida el código observado, los hallazgos y la propuesta de organización. Las matrices objetivo no representan funcionalidades ya implementadas ni permisos concedidos a usuarios. No introduce código, cambios de base de datos, un nuevo SCRUM ni modificaciones de SCRUM-500. Una implementación posterior deberá tener su carpeta técnica propia identificada por SCRUM y enlazar este antecedente.

## Alcance de entrega confirmado: tipología integrada y demás opciones implementadas para conectar sus APIs

Alcance precisado por el solicitante el 2026-11-24: se debe garantizar la integridad del listado de tareas/documentos y la integración real del cambio de tipología. Las demás opciones deben quedar implementadas en el listado y su consumidor, con permisos, capacidades, contratos y puntos de integración probados, para que posteriormente solo falte conectarlas con sus APIs específicas. Esta precisión amplía el mínimo anterior de emitir permisos JWT: no basta entregar claims, botones declarados o tareas futuras de interfaz. Las matrices funcionales se conservan; esta sección define la entrega requerida, no certifica que esté implementada.

| Frente inmediato | Resultado que debe garantizarse | Evidencia de cierre |
|---|---|---|
| Listado de tareas, documentos y cambio de tipología | Identidad y contexto canónicos, capacidad independiente de borrar, integración con SCRUM-500 y refresco consistente después del cambio | Pruebas de contrato y recorrido integrado sobre el checkout real, con casos autorizados, denegados y cambio de contexto concurrente |
| Permisos para las demás opciones | Catálogo, fuente de concesión y emisión de claims `perm` diferenciados por módulo/acción, incluidos los maestros aplicables | Matriz flag/concesión → código → punto de emisión → permiso observado al validar el JWT firmado, con casos positivos y negativos |
| Implementación de todas las opciones del listado | Catálogo de acciones, capacidades backend, datos canónicos, eventos y flujos del consumidor, contratos y adaptadores preparados para las APIs específicas | Pruebas del recorrido completo hasta cada punto de integración, usando dobles de contrato en pruebas y sin éxitos simulados en producción |
| Integración posterior con APIs específicas | Conectar o configurar el adaptador de la operación y ejecutar las pruebas reales del contrato | No debe requerir crear después menú, modal, selección de versión, emisión JWT, evaluación de propiedad o definición pendiente de permisos |

### Estructura completa de las opciones autorizadas en la respuesta del listado

Precisado por el solicitante: si el usuario tiene la autorización correspondiente, la API debe listar la estructura completa de firma, historial, reemplazo y las demás opciones aplicables. No basta devolver los claims, nombres o booleanos `Can*`; tampoco se debe omitir la opción porque todavía no se haya conectado su API ejecutora. La disponibilidad de esa integración determina la ejecución, no la existencia del descriptor de la opción autorizada.

La respuesta de configuración debe construir el catálogo de acciones desde el backend, independiente de `CanDelete`. Reutilizar el contrato [Dynamic UI existente][S65]: `MenuActions`, `RowActions`, `CellActions`, `Children`, `ActionId`, `Label`, `Icon`, `Placement`, `Presentation`, `Behavior`, `BehaviorConfig`, `Request` y las reglas de presentación que correspondan. Extenderlo de forma aditiva solo donde sea necesario para comunicar capacidades, preparación, integración y motivos. El consumidor adapta ese contrato y resuelve sus handlers; no reconstruye un menú paralelo ni decide por su cuenta los permisos. El [mapper actual React][S66] ya transforma acciones Dynamic UI a eventos del consumidor; conservar y ampliar ese recorrido.

| Parte de la estructura de cada opción | Información exigida |
|---|---|
| Identificación y presentación | Identificador estable de acción, etiqueta, icono, ubicación y agrupación, incluidos hijos autorizados cuando corresponda. |
| Autorización y elegibilidad | Resultado calculado por backend por documento/versión, separado del estado de integración; motivo funcional seguro cuando una restricción impide continuar. Los permisos del JWT o de políticas existentes se acreditan en servidor. |
| Referencia documental | ID canónico de almacenamiento, gabinete y contexto acreditado. Para operaciones de versión, contrato que indique cómo obtener o seleccionar el ID de versión autorizado. |
| Flujo de interacción | Handler/comportamiento, confirmación y datos de entrada definidos para selector de tipología, firma, historial, archivo de reemplazo y acciones sobre versiones. |
| Integración | Identificador de operación/adaptador y mapeo de parámetros. Usar rutas reales cuando exista una integración validada; para una API no conectada conservar su referencia lógica y estado pendiente, sin inventar URLs o verbos HTTP. |
| Resultado y actualización | Contrato de resultado/error y comportamiento de refresco o reconciliación de fila/tarea después de una ejecución confirmada. No declarar ejecutada una operación solo por abrir o confirmar su flujo. |

La autorización para presentar una opción no elimina sus restricciones de negocio. Si el usuario tiene permiso de reemplazar pero el archivo ajeno exige una excepción que no posee, la opción mantiene su estructura y comunica el bloqueo calculado en backend. Si acredita el maestro general, debe devolverse la estructura de reemplazo aunque no tenga el permiso normal del módulo. Cuando firma, expediente o estado bloquean una acción, la respuesta conserva esa distinción sin exponer al propietario ni obligar al frontend a compararlo. Para Workflow y DocuArchi se respetan sus políticas existentes; no se exige un claim normal inexistente para representar la autorización que ellas resuelven.

Para acciones sin autorización no se agregan nuevas opciones operables; la representación exacta de denegaciones y los campos de compatibilidad existentes se fijan en el contrato. El historial puede incluir restaurar/eliminar solo con sus autorizaciones independientes: tener lectura no concede mutaciones, ni una mutación concede implícitamente lectura. La falta de un dato o prerrequisito se comunica como tal, no se convierte en una concesión por analogía. Las mutaciones siguen excluidas de Consulta aun cuando el usuario disponga del maestro general.

La estructura completa describe la interacción y los contratos; no obliga a precargar archivos, certificados o todas las versiones en cada consulta. Esos datos se obtienen por la operación autorizada correspondiente. Respetar la semántica vigente de configuración frente a respuestas de solo filas (`IncludeConfig`): al solicitar configuración se devuelven todas las opciones autorizadas; al paginar con configuración reutilizada deben mantenerse capacidades por fila y coherencia con el contexto/permisos actuales. Un cambio de contexto o permisos no puede conservar un menú obsoleto como autoridad de ejecución.

Aceptación obligatoria: usuario con todas las autorizaciones recibe estructuras de tipología, firma, historial, reemplazo y las acciones de versión aplicables; usuario sin borrado conserva las demás opciones que sí tiene; usuario con solo maestro general recibe reemplazo en los ámbitos operacionales autorizados; historial de solo lectura no contiene mutaciones autorizadas por arrastre; API ejecutora pendiente conserva la estructura con ejecución no disponible; estructura y metadatos sobreviven a paginación/refresco según el contrato. Verificar el JSON serializado completo y su adaptación en React, no solo presencia de un claim o un `Can*`.

### Qué significa dejar implementadas las demás opciones

| Opción | Entrega requerida en esta etapa | Dependencia de su API específica |
|---|---|---|
| Abrir documento | Conservar el recorrido real existente sin permiso funcional adicional y sin dependencia de capacidades de modificación | Reutilizar la resolución/visualización actual. |
| Cambiar tipología | Opción, elegibilidad de lectura backend, selector, adaptación listado/GET/PATCH, escritura real y refresco consistente de la clasificación | SCRUM-500 integrado y probado de punta a punta para los contextos admitidos; no queda como conexión futura. |
| Firma digital | Acción real en el catálogo y consumidor, confirmación, capacidades y datos canónicos, contrato de solicitud/respuesta y adaptador probado | Conectar la operación de firma con certificado; no sustituirla por consulta del estado o anotación de firma. |
| Consultar versiones | Opción, vista/listado de versiones, estados de carga/vacío/error, contrato de historial, permisos y selección de versión | Conectar la API de historial documental. No implementar un historial ficticio desde backups o versiones del editor. |
| Reemplazar documento/versión | Flujo de selección de archivo, validaciones de entrada acordadas, confirmación, contrato, capacidades backend y alternativa del maestro general visibles en la autorización | Conectar el reemplazo real; su API debe revalidar propiedad/permisos y auditar actor, propietario y uso maestro según el diseño aprobado. |
| Restaurar versión | Selección de versión, confirmación, permisos propios, contexto y contrato de invocación, resultado/refresco definidos | Conectar la API de restauración; no reutilizar el permiso de reemplazo. |
| Eliminar versión | Selección de versión, confirmación, permisos propios y contrato de invocación, resultado/refresco definidos | Conectar la API de eliminación de versiones; no confundirla con eliminar el documento. |
| Eliminar documento | Acción y confirmación completas, consumo de las políticas existentes y del pipeline; contrato y adaptador reutilizables | Conservar las integraciones existentes verificadas. Las divergencias WF/RA deben quedar resueltas en su diseño de compatibilidad antes de conectar o certificar el recorrido afectado; no crear una política sustituta por inferencia. |

La implementación debe incluir la preparación y despacho de acciones del backend y sus tipos/contratos, junto con los eventos, componentes y adaptadores del consumidor React donde correspondan. Cada acción transporta el ID canónico de almacenamiento y su contexto acreditado; las acciones de versión incluyen el ID de versión del contrato. No se deriva autorización desde el módulo enviado por cliente, ni se implementan componentes de interfaz que comparen propietarios.

El diseño debe distinguir permiso/elegibilidad, preparación del flujo y disponibilidad de integración. La falta de una API conectada no se presenta como falta de permiso ni como éxito. Una opción autorizada puede permitir preparar su flujo y mostrar explícitamente la integración pendiente; no debe invocar un destino inventado, cerrar como exitosa una confirmación ni alterar la fila como si hubiera persistido. Un botón deshabilitado o un handler vacío, sin contrato ni flujo desarrollado, no satisface esta entrega. Los nombres JSON y el comportamiento exacto de disponibilidad se fijan al diseñar el contrato aditivo; estas categorías no aprueban nombres nuevos por sí mismas.

Los puntos de integración deben estar centralizados y tener contratos explícitos de entrada, salida, errores y refresco, con adaptadores sustituibles. En pruebas se debe recorrer cada acción contra un doble de su contrato, incluyendo cancelación, denegación, error técnico, éxito de la operación simulada en pruebas y respuesta tardía de otro contexto. Eso acredita la preparación para integración, no la ejecución real ni la autorización de una API todavía desconectada. Tipología requiere además sus pruebas reales con SCRUM-500. No duplicar escritores, firma, recuperación de transacciones, auditoría o gestión física que correspondan a las APIs ejecutoras.

Los pendientes de fuente de permisos, semántica de maestros y diferencias de políticas son tareas de diseño que deben cerrarse para cada combinación módulo/acción incluida antes de declarar esta entrega preparada. No se permite trasladarlos a la futura conexión como si solo fueran detalles de transporte. Se mantiene el catálogo de módulos efectivamente soportados por los resolvers; preparar acciones reutilizables no habilita automáticamente resolvers o políticas de módulos nuevos. Las opciones no aplicables al contexto, en especial mutaciones desde Consulta, conservan esa restricción.

### Integridad del listado y actualización de tipología

1. Preservar la tarea activa y su vínculo con radicado, ruta, gabinete e ID canónico del documento. Cambiar tipología de un documento no selecciona ni reasigna una tarea, no cambia propietario ni actualiza otros documentos. La evaluación del menú tampoco produce esas escrituras.
2. Conservar contexto documental aunque `CanDelete=false`. El usuario con permiso y elegibilidad de tipología debe poder utilizarla aunque no pueda borrar; sin permiso, el backend debe rechazar el PATCH aunque se manipule el menú.
3. Reutilizar los permisos `wf.documentos.cambiar-tipologia` y `ra.documentos.cambiar-tipologia`, el contrato y las reglas de SCRUM-500. La evaluación de lectura comparte su política de elegibilidad; la escritura vuelve a acreditar contexto, propiedad efectiva y restricciones con datos vigentes. No consultar permiso mediante un PATCH ficticio.
4. Distinguir asignación, retirada y no-op; adaptar IDs y nombres entre listado, catálogo y PATCH. Tras éxito, mostrar la clasificación persistida y recalcular capacidades en el mismo contexto. Conservar selección de tarea, filtros, orden y página cuando sigan siendo válidos; si el documento deja de pertenecer al resultado filtrado, reconciliar el listado con el servidor. Una respuesta tardía de otra tarea no debe sobrescribir la vista actual.
5. Si cambia la tarea, el contexto o una restricción entre la consulta y el PATCH, aplicar la revalidación backend y presentar el error compatible; no forzar otro contexto ni dar por aplicado el cambio. No reintentar automáticamente resultados de escritura inciertos.
6. El alcance de integración vigente es WF/RA admitido por SCRUM-500. Para Gestión de Respuesta se conserva la dependencia del refinamiento 26: su modo de listado no equivale a soporte de escritura. No ampliar estados, propiedad o contrato por inferencia. Producción, DocuArchi y Migración tampoco se incorporan a ese PATCH por tener un permiso en el JWT.

La aceptación debe cubrir al menos: tipología permitida sin borrado; borrado permitido sin tipología; permiso ausente y llamada directa; documento/contexto de otra fila; asignación y retirada permitida/prohibida; no-op; firma/expediente/unicidad; cambio de tarea durante la solicitud; y regresión de selección, filtros y apertura sin permiso funcional. Los rechazos deben comprobar ausencia de mutación y conservar el diagnóstico HTTP de SCRUM-500.

### Garantía mínima de JWT para las otras opciones

La garantía comprende firma digital, consulta de versiones, reemplazo, restauración, eliminación de versiones y los permisos de eliminación documental que ya consume su pipeline. Para cada combinación módulo/acción incluida se debe cerrar el código público, la fuente persistida y su asignación por servidor. Conservar los códigos existentes y agregar los propuestos solo con mapeo explícito. No emitir permisos por defecto, por acceso al listado, por propiedad del documento ni a partir del agregado `gd.ver.version.*`.

Para RA/COR/PR/DA/MIG, comprobar y mapear por separado los flags de versionamiento de la tabla complementaria. Emitir el maestro general propuesto `gd.ver.master.version.reemplazar` exclusivamente desde `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO`; mantener separado el maestro WF y las operaciones restaurar/eliminar. La propiedad de una fila y el uso efectivo del maestro se evalúan al operar, no se congelan como afirmaciones globales del JWT.

Hallazgo específico de emisión: [InicioModuloGestorL][S35] reúne perfiles GD/WF/RA mediante [PermissionClaimsOrchestrator][S37], mientras que [IncioModuloWorkflowL][S36] llama `Build` con perfiles WF/diagramador y GD/RA nulos. Por ello, agregar el código del maestro general al builder GD no demuestra su presencia en un token obtenido por el recorrido WF. El prompt debe seguir la emisión real de cada flujo consumidor y resolver por servidor la concesión necesaria donde corresponda, sin incorporar indiscriminadamente permisos de otros perfiles. El [TokenService][S38] serializa `usuario.permisos` como claims `perm`: hay que comprobar toda la cadena hasta el token validado y su lectura por el backend, no solo el resultado del builder.

El proveedor administrativo actualmente incorporado al orquestador filtra códigos `ADM_`; no constituye por sí mismo una vía de emisión para estos permisos documentales. Reutilizar las fuentes existentes y fijar el mecanismo concreto para permisos nuevos; no ampliar ese proveedor como solución implícita.

Los códigos y fuentes de firma en determinados módulos, consulta de versiones y maestros adicionales marcados Pendiente deben resolverse en el bloque de permisos antes de declararlos garantizados. Si no se acredita su fuente, documentar la combinación pendiente y no emitir el claim. Esta denegación no equivale a completar la cobertura JWT de esa combinación. El cierre requiere una matriz sin pendientes para el alcance declarado, con evidencia de concesión y denegación por módulo.

Pruebas mínimas de la garantía JWT:

1. Flag/concesión habilitado emite el código exacto; deshabilitado, perfil ausente o fuente no acreditada no lo emite. Un permiso RA no concede COR/PR/DA/MIG ni Workflow.
2. Permiso normal de reemplazo no emite el maestro; maestro general emite su código propio sin fabricar los seis permisos normales ni conceder otras acciones. Cubrir tokens utilizados desde los distintos puntos de inicio aplicables, en particular Workflow.
3. Conservar permisos y consumidores anteriores; los agregados históricos no se traducen en concesiones granulares ni maestras. Verificar catálogo, metadata y emisión sin divergencias, incluso con un solo claim `perm` y con varios.
4. Validar un JWT firmado con la configuración de prueba y observar que el backend reconoce los permisos esperados. Mantener tokens y claves fuera de logs y evidencias; registrar únicamente aserciones y resultados sanitizados.
5. Verificar la obtención de un token nuevo tras cambiar una concesión. Identificar y probar el recorrido de renovación si existe para el consumidor; no asumir que un refresh recompone permisos ni que un JWT ya emitido se actualiza automáticamente. Un token antiguo sin códigos nuevos no acredita esas facultades por contener un agregado.

### Consulta y eliminación documental DocuArchi: políticas propias

Aclaración del solicitante posterior a la exportación de la matriz: en DocuArchi, consultar y eliminar documentos pertenecen a otras políticas existentes. La API compartida consume sus decisiones de autorización; este cambio no crea ni redefine sus permisos, claims, campos, precedencia de concesiones o políticas sustitutas. Se mantienen autenticación y revalidación backend según el contrato de cada operación.

| Operación DocuArchi | Tratamiento en esta exploración | Fuente y tabla destino |
|---|---|---|
| Consultar/listar documentos | Referenciar y consumir su política propia. No agregar un permiso nuevo de consulta documental al bloque JWT de esta API. | Las concesiones por gabinete observadas son antecedentes de la política existente; no se fija una tabla destino nueva ni se define aquí su política completa. |
| Eliminar documento | Reutilizar su política y el pipeline/resolvers existentes. Se retira la sugerencia de definir un claim DA nuevo para esta acción dentro de este cambio. | `ELIMINAR_REGISTRO` / `MASTER_ELIMINAR_REGISTRO` en permisos por usuario/grupo y gabinete son fuentes existentes; no hay campo o tabla nuevos por esta aclaración. |

Consultar documentos no equivale a consultar el historial de versiones; eliminar documentos no equivale a eliminar una versión. La aclaración no modifica por inferencia las propuestas y pendientes de versionamiento. Tampoco agrega un permiso funcional para abrir el documento, cuya definición ya fue confirmada. Las tablas originales aprobadas se conservan literalmente y se interpretan con esta separación de responsabilidades. El inventario físico de permisos sigue siendo evidencia del esquema, no una orden de trasladar todas esas políticas a esta API.

### Eliminación documental Workflow: autorización encontrada en el legado

Revisión estática solicitada sobre el repositorio viejo. En el recorrido de documentos relacionados de Workflow no se exige un flag normal independiente de eliminar documento. La autorización efectiva compara propiedad del archivo o aplica el maestro `MASTER_ELIMINA_GABINETE_WORKFLOW`, obtenido del perfil WF; las demás restricciones permanecen. La ausencia de un campo normal en `permisos_usuario_workflow` no demuestra un faltante del legado. Se retira de la matriz exportada la recomendación de agregar automáticamente ese permiso/campo. Introducir una concesión normal independiente cambiaría el comportamiento y necesitaría un diseño explícito, no se deriva de esta exploración.

| Paso | Validación observada | Fuente |
|---|---|---|
| Menú | Ofrece Eliminar en las filas WF sin consultar un flag normal de eliminación. Su presencia no autoriza la ejecución. | `GredviewControl.js`, construcción del menú WF [S01]. |
| Inicio de sesión | El lector consulta `MASTER_ELIMINA_GABINETE_WORKFLOW` en `permisos_usuario_workflow`; `InicioWorkflow` lo coloca en sesión desde `MatriPermisos(45)`. El JWT moderno ya tiene el código `wf.gabinete.master.eliminar` desde ese flag. | [Lector legado][S55], [inicio legado][S56] y [builder JWT][S14]. |
| Servicio de eliminación WF | Recibe el ID del documento; obtiene tarea y gabinete desde sesión y envía `option_verifica_propietario=1` y el maestro WF de sesión al backend. El recorrido de Enlace utiliza su tarea de sesión y el mismo maestro. | [WebServiceDocuarchi][S54], métodos `Service_elimina_documento_relacionado_workflow` y `Service_elimina_documento_enlace_workflow`. |
| Autorización normal por propiedad | Si el maestro no está activo, exige `DA_Login_Usuario`, consulta `USER` en la fila real del gabinete por ID y compara ambos valores sin distinguir mayúsculas. Si no coinciden, rechaza. No confundir dueño del archivo con asignatario de tarea. | [EliminarDocumentosGabinete][S53] y [consulta de propietario][S57]. |
| Excepción de propiedad | El maestro WF recibido permite omitir la comparación de propietario. No exige además un permiso normal WF inexistente para este recorrido. No se consulta el maestro de versiones para esa decisión. | [EliminarDocumentosGabinete][S53], bloque de propiedad. |
| Integridad de la tarea | El wrapper busca otro documento del radicado cuando hay imagen asociada a la tarea; si no encuentra sustituto rechaza. Tras eliminar actualiza la referencia de imagen de la tarea. | [ClassDaGabinete][S57], `Eliminar_documento_relcionado_workflow`. |
| Otras restricciones | La rutina revisa expediente y firmas del documento/versiones, además de relaciones documentales e inventario. La excepción para firmas se obtiene separadamente de `UTIL_FIR_MASTER_ELIMINA_DOCUMENTO`. El maestro WF no evita por sí solo estas validaciones. | [Rutina de eliminación][S53]. |

La política de propiedad del recorrido WF se resume como `EsPropietarioDelArchivo OR MaestroEliminacionWorkflow`, después de resolver contexto/documento y junto a las restantes restricciones. No representa una autorización universal ni sustituye la autenticación o el control de acceso a la tarea. Tampoco equivale a `UTIL_VER_WF_ELIMINA_VERSION_DOCUMENTO`, al maestro general de reemplazo, a `ELIMINAR_REGISTRO` ni a `MASTER_ELIMINAR_REGISTRO` de permisos por gabinete DocuArchi. La garantía JWT de este cambio debe reutilizar el claim maestro WF existente; la propiedad se acredita con persistencia al evaluar y ejecutar, no con una bandera del cliente o un claim global de propietario.

**Divergencia con la API nueva:** [DeleteOwnershipRule][S58] consulta `HasMasterDeleteByGabineteAsync(context.UsuarioId, ...)` antes de comparar login y propietario. El [lookup actual][S50] lee `permisos_usuarios_gabinetes.MASTER_ELIMINAR_REGISTRO` filtrando `USUARIOS_DA_Clave_Usuario` y gabinete; no es el campo del perfil WF que transmite el legado. El [builder][S14] sí emite `wf.gabinete.master.eliminar`, pero no se identificó consumo de ese claim en la regla de propiedad WF inspeccionada. Deben contrastarse tanto la fuente del maestro como la identidad que llega al filtro DA; no asumir que el ID actor de Gestión coincide con `IdUsuarioDa`. No se declara equivalencia entre ambas fuentes ni se modifica el backend con esta revisión.

También cambia la identidad comparada para propiedad: el legado utiliza `DA_Login_Usuario`; el proveedor moderno entrega el claim JWT `login` a `DeleteOwnershipRule`. La equivalencia entre ambos debe acreditarse desde las relaciones de identidad del servidor, sin asumir que Gestión, Workflow y DocuArchi comparten login ni aceptar un propietario del cliente.

El legado tiene detalles que no deben copiarse como validación segura: `If id_tarea <> 0 Or id_tarea <> -1` es siempre verdadero; la comprobación de imagen asociada consulta si `ID_IMAGEN` es no nulo, no acredita por sí sola que el documento solicitado sea el principal; algunas rutinas llamadas desde las comprobaciones también marcan estado de inventario. La API nueva debe acreditar la tarea/documento canónicos y evaluar capacidades sin ejecutar esa preparación de escritura. El [control moderno de relación WF][S59] ya distingue documento principal y existencia de sustituto; conservar ese comportamiento requiere sus pruebas, no sustituirlo por una copia literal del wrapper VB.

Casos de aceptación para reconciliar el recorrido: propietario con maestro WF 0 y sin flag normal nuevo; archivo ajeno con maestro WF 1 y maestro UG 0; archivo ajeno con maestro WF 0 y maestro UG 1 sin asumir equivalencia; documento firmado con maestro WF pero sin excepción de firma; documento principal sin sustituto; tarea/documento de otro contexto; evaluación de menú sin escrituras. El maestro de reemplazo y el permiso de eliminar versiones no deben conceder esta eliminación por arrastre. Estas son pruebas propuestas, no ejecuciones realizadas.

La [evidencia de revisión del legado][S52] conserva fuentes, hashes y puntos de inspección. Se mantienen literalmente las dos matrices aprobadas y la separación de políticas DocuArchi. El Excel actualizado precisa la autorización WF y retira la propuesta de columna nueva que se había recomendado sin contraste suficiente del recorrido histórico.

### Eliminación documental Radicación: diferencia de propiedad pendiente de decisión

El recorrido legado de Radicación Simplificada/Enlace llama al servicio `Service_elimina_documento_enlace_radicado_workflow`, que obtiene el contexto desde sesión y pasa `option_verifica_propietario=1` y `MASTER_ELIMINA_GABINETE_WORKFLOW`. El wrapper termina en la misma rutina que compara `gabinete.USER` con `DA_Login_Usuario` cuando el maestro no está activo. Esta conclusión corresponde al recorrido inspeccionado, no a todas las operaciones históricas que eliminen un registro o un anexo. [Servicio][S54], [wrapper][S57], [ejecutor][S53], [consumidor][S63].

| Aspecto | Legado Radicación Simplificada/Enlace | API nueva inspeccionada |
|---|---|---|
| Documento de otro propietario | La comparación de propiedad lo rechaza salvo maestro WF de sesión. | `RADICACION` se normaliza a Producción y `EvaluateGdProduccion` exige `gd.doc.eliminar.registro`, sin comparar propietario del archivo en esa regla. |
| Fuente normal | No se acreditó un permiso normal RA independiente de eliminación en ese recorrido. | Campo GD existente `ELIMINA_DOCUMENTOS`, con claim existente `gd.doc.eliminar.registro`. |
| Otras restricciones | Permanecen las comprobaciones de la rutina de eliminación; el maestro WF no sustituye la excepción específica de firmas. | Las reglas de inventario con radicado, relación Workflow, expediente, firmas, compartidos y relación activa Producción/radicado pueden bloquear. No basta pasar la regla de permiso. |
| Maestro adicional en API nueva | El maestro recibido en este recorrido es el WF. | Cuando aplica la excepción de inventario con radicado, se consulta `MASTER_ELIMINAR_REGISTRO` por usuario DA y gabinete; la relación Workflow tiene su propia regla. No son equivalencias automáticas del maestro WF. |

Fuentes modernas: [normalización de módulo][S60], [regla de propiedad/permisos][S58], [inventario con radicado][S61] y [excepciones de eliminación][S62]. La [evidencia de contraste estático][S64] conserva hashes de las fuentes inspeccionadas. El maestro general de reemplazo no concede eliminación en ninguno de estos criterios; tampoco equivale a eliminar una versión.

La eliminación de archivos ajenos en Radicación no puede declararse compatible entre ambos recorridos sin resolver esta diferencia funcional. El prompt debe distinguir comportamiento actual, antecedente histórico y política objetivo; no puede cambiar silenciosamente uno por otro ni agregar un flag normal RA por inferencia. Se puede avanzar en listado/tipología y en los componentes comunes de acciones; antes de cerrar la preparación de la acción de eliminación afectada debe fijarse su política objetivo y la evaluación backend que la represente. No se ejecutaron eliminaciones ni se modificó runtime durante este contraste.

### Tablas físicas de permisos: reutilización y cambios pendientes

La revisión inicial de fuentes del 2026-11-24 identificó tres tablas de perfiles en el recorrido de emisión documental. La consulta posterior del esquema real confirmó sus campos y amplió el inventario con permisos por usuario/gabinete y grupo/gabinete. El [contraste de esquema real][S49] y la sección siguiente precisan los resultados; la garantía por entorno sigue requiriendo comprobar su base destino.

| Tabla física y base lógica | Identidad utilizada para leer el perfil | Permisos acreditados en el recorrido de código | Cambio requerido según la exploración |
|---|---|---|---|
| `permisos_usuario_workflow`, alias de Workflow | `Usuario_Workflow_idU_suario` | Tipología `UTIL_WF_UPDATE_TIPOLOGIA`; firma `FIRMA_DIGITAL_DOCUMENTO_WF`; reemplazar/restaurar/eliminar versiones `UTIL_VER_WF_*`; maestro WF `UTIL_VER_WF_MASTER_REMPLAZA_VERSION_DOCUMENTO` | Reutilizar el perfil y los claims existentes. Tipología pertenece a SCRUM-500. Para consulta de versiones todavía falta cerrar el flag/código; un campo nuevo sería un cambio propio si no hay fuente equivalente acreditada. [Lectura][S39], [builder][S14]. |
| `perfilar_usuario_radicador`, alias de Gestión/Radicación | `Usuario_Radicador_id_usuario` | Tipología `UTIL_RA_UPDATE_TIPOLOGIA` | Reutilizar la columna de SCRUM-500 y su claim RA. Los permisos RA de versiones de la propuesta proceden del perfil GD, no de esta tabla. No hay un campo de firma RA acreditado en este modelo; su fuente/ubicación debe definirse antes de ordenar un ALTER. [Lectura][S40], [asignación JWT de tipología][S43]. |
| `remit_dest_interno_perfil_produccion`, alias de Gestión | `remit_dest_interno_idremit_dest_interno`; se toma el mayor `id_perfil_produccion` | Tipología Producción `UTIL_PR_UPDATE_TIPOLOGIA`, Migración `UTIL_MIGRA_UPDATE_TIPOLOGIA`; firma `FIRMA_DIGITAL_DOCUMENTO_GD`; los 15 flags normales de versiones RA/COR/PR/DA/MIG; los tres maestros generales de versiones; eliminación documental | Agregar mapeos JWT diferenciados desde los flags existentes y el claim propio del maestro general de reemplazo. No duplicar esos campos por agregar códigos públicos. Consulta de versiones y firmas sin fuente siguen pendientes de diseño. [Lectura][S41], [modelo][S12], [builder][S13]. |

El [SQL de permisos de SCRUM-500][S42] contiene únicamente tres columnas nuevas de tipología: `permisos_usuario_workflow.UTIL_WF_UPDATE_TIPOLOGIA`, `perfilar_usuario_radicador.UTIL_RA_UPDATE_TIPOLOGIA` y `remit_dest_interno_perfil_produccion.UTIL_PR_UPDATE_TIPOLOGIA`. Su aplicación fue reportada durante SCRUM-500 y existen evidencias posteriores propias de ese cambio. Son antecedente de instalación, no tres ALTER adicionales que deban ejecutarse otra vez para el listado. Comprobar presencia en cada entorno destino y conservar la trazabilidad del cambio original.

Para los flags normales de versiones, los sufijos reales son `REMPLAZA_VERSION_DOCUMENTO`, `RESTAURA_VERSION_DOCUMENTO_GABINETE` y `ELIMINA_VERSION_DOCUMENTO`, con prefijo `UTIL_VER_WF_` en Workflow y `UTIL_VER_RA_`, `UTIL_VER_COR_`, `UTIL_VER_PR_`, `UTIL_VER_DA_`, `UTIL_VER_MIG_` en GD. El maestro general de reemplazo es exactamente `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO` en GD; su aplicación transversal no exige crear una copia del flag en cada tabla/módulo.

| Pendiente de autorización | ¿Ya hay una columna nueva justificada y con nombre aprobado? | Decisión necesaria antes del SQL |
|---|---|---|
| Consultar historial de versiones por módulo, incluida Consulta cuando corresponda | No. Se confirmó que requiere permiso, pero no se acreditaron código ni fuente | Identificar una concesión existente equivalente o diseñar los nuevos flags en el perfil responsable. Se recomienda conservar WF en su perfil y los ámbitos RA/COR/PR/DA/MIG junto a sus flags de versiones GD; esta ubicación recomendada no es una migración aprobada. Cerrar aparte el ámbito Consulta. |
| Firma RA/COR/MIG sin fuente moderna acreditada | No | Recuperar una fuente equivalente o diseñar la concesión explícita. El esquema consultado no muestra un flag dedicado de firma de esos módulos en los perfiles revisados. |
| Firma DA por usuario y gabinete | La columna ya existe: `permisos_usuarios_gabinetes.FIRMA_DIGITAL_DOCUMENTO_DA`; confirmada en esquema real | Diseñar emisión/consumo con su ámbito de gabinete y relación de identidad DA. No crear otra columna ni transformar una concesión de un gabinete en autorización general. |
| Códigos públicos para maestros generales de restaurar/eliminar | No requieren un campo nuevo si se reutilizan los flags existentes del perfil GD | Definir alcance y códigos propios sin heredar la excepción funcional del maestro de reemplazo. |

Los nombres de propiedades de sesión, constantes o metadata no deben convertirse automáticamente en nombres de columnas. Ejemplo concreto: para `gd.doc.eliminar.registro`, el modelo y el builder usan `ELIMINA_DOCUMENTOS`, mientras la metadata declara `GA_ELIMINA_DOCUMENTOS`. Esto exige corregir/conciliar el mapeo con el esquema real; no justifica agregar una columna `GA_ELIMINA_DOCUMENTOS`. El otro permiso documental utiliza `Eliminar_documento`. Las divergencias de metadata de versionamiento ya registradas también deben conciliarse con sus flags reales.

Las tablas administrativas `adm_permiso`, `adm_perfil_permiso`, `adm_usuario_perfil` y `adm_perfil` existen en el [recorrido RBAC][S44], pero el [proveedor de claims administrativos][S45] solo emite códigos con prefijo `ADM_`. Agregar ahí filas `wf.*`, `ra.*`, `gd.*`, `gcor.*` o `da.*` no las incorporaría al JWT por ese proveedor. La exploración actual conserva los perfiles documentales y no adopta una migración de estas acciones al RBAC administrativo.

Conclusión de persistencia para el alcance inmediato: reutilizar las tres tablas de perfiles y separar en código los claims que hoy se agregan; para DocuArchi incorporar además las fuentes por gabinete acreditadas en la consulta real. La exploración todavía no define una lista cerrada de columnas nuevas para historial y firma pendiente. Los prompts deben resolver esas fuentes antes de prometer cobertura JWT completa; ningún ALTER adicional se considera aprobado por esta revisión. Tampoco se requieren permisos nuevos para abrir documentos ni permisos persistidos por cada fila o tarea.

### Límite de esta etapa y organización de prompts

Los bloques de esta etapa son **permisos/políticas y contratos de acciones**, **implementación backend de capacidades y preparación/despacho**, **implementación de todas las opciones en el consumidor**, **integración real de tipología** y **verificación de preparación para conectar las demás APIs**. Los prompts deben fijar SCRUM, repos/commits, consumidores y evidencias propias; mantener enlaces a SCRUM-405 y SCRUM-500. Tipología puede verificarse de forma independiente durante el trabajo, pero el cierre solicitado incluye las demás opciones implementadas hasta su punto de integración.

El maestro transversal y la auditoría de actor/propietario conservan su aprobación funcional. En esta etapa deben quedar implementados su representación de permisos, evaluación de lectura y preparación del flujo de reemplazo. La ejecución física, auditoría de una operación efectivamente realizada y consistencia transaccional pertenecen a la API ejecutora; deben figurar en su contrato y verificarse al conectarla. Emitir un claim no sustituye los componentes, contratos y adaptadores exigidos ahora ni demuestra que esa API ya lo valide. Los hallazgos de endpoints existentes siguen abiertos hasta su corrección; no se conecta como ejecutable un recorrido que carece de autorización suficiente.

Para los prompts de esta etapa, declarar aplicabilidad de [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) según los contratos y errores efectivamente afectados, y exigir evidencia de compatibilidad HTTP donde corresponda. Aplicar también [LEG-01 a LEG-08](../../Core/REGLA-LEGIBILIDAD-METODOS.md) a C# nuevo/modificado y [DOC-01 a DOC-08](../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) al cierre documental; incluir los enlaces explícitos en traspasos a repos hermanos. Esta precisión de alcance no crea prompts ni ejecuta pruebas runtime.

## Contraste ejecutado con el esquema real de base de datos

Consulta de solo lectura del 2026-11-24, utilizando las conexiones locales configuradas con alias `DA` y `WF`. Ambos servidores informaron `5.1.37-community`. Se consultaron versión y metadatos de `information_schema`: tablas, columnas, defaults, índices y restricciones. No se leyeron filas de usuarios, concesiones, documentos ni contenido de negocio; no se ejecutaron DDL, DML, login ni reemisión JWT. Las evidencias guardan consultas y metadatos, sin host, nombre físico de base ni credenciales.

| Tabla real | Alias / motor | Confirmación contra la matriz | Trabajo pendiente |
|---|---|---|---|
| `permisos_usuario_workflow` | WF / MyISAM | Existen `UTIL_WF_UPDATE_TIPOLOGIA`, `FIRMA_DIGITAL_DOCUMENTO_WF`, los tres flags `UTIL_VER_WF_*` normales y `UTIL_VER_WF_MASTER_REMPLAZA_VERSION_DOCUMENTO` | Reutilizar sus columnas y claims; corregir metadata. No hay un flag dedicado de consulta de versiones en sus 68 columnas. |
| `perfilar_usuario_radicador` | DA / InnoDB | Existe `UTIL_RA_UPDATE_TIPOLOGIA`; los flags RA de versiones efectivamente pertenecen al perfil GD, no a este perfil | Definir fuente de firma RA e historial. `PermisoHistorialCorrespodencia` no se acredita como permiso para historial de versiones de archivos. |
| `remit_dest_interno_perfil_produccion` | DA / InnoDB | Existen los 15 flags normales de versiones RA/COR/PR/DA/MIG, los tres maestros generales, tipología PR/MIG, firma GD y los dos campos de eliminación documental | Agregar claims individuales y maestro general explícito; conservar agregados para compatibilidad. No duplicar columnas existentes. |
| `permisos_usuarios_gabinetes` | DA / InnoDB | Existe `FIRMA_DIGITAL_DOCUMENTO_DA`, además de `ELIMINAR_REGISTRO` y `MASTER_ELIMINAR_REGISTRO`; clave primaria compuesta por `USUARIOS_DA_Clave_Usuario` y `NOMBRE_GABINETE` | Fuente persistida de firma DA localizada. Falta emisión/consumo moderno con alcance por usuario y gabinete. Eliminación ya tiene lecturas en el repositorio actual. |
| `permisos_grupos_gabinetes` | DA / InnoDB | Existen `ELIMINAR_REGISTRO` y `MASTER_ELIMINAR_REGISTRO` por grupo/gabinete. No existe `FIRMA_DIGITAL_DOCUMENTO_DA`; sí `ADD_FIRMA_DIGTIAL_IMAGEN` | Conservar la política de eliminación por grupo; no convertir la anotación de firma en autorización de firma digital con certificado. |
| `relacion_usu_grup` | DA / InnoDB | Relaciona usuario DA con grupo. La PK es `USUARIOS_DA_Clave_Usuario` | Es una relación de identidad para resolver permisos; no es una nueva concesión de acción. |

Las dos matrices funcionales aprobadas se mantienen literalmente. Este resultado amplía el inventario de fuentes: tres tablas de perfiles de emisión y dos tablas de concesiones por gabinete, más su relación de grupo. No se requieren cinco tablas nuevas ni hay cinco ALTER aprobados.

### Resultado por familia de la matriz

| Familia | Resultado real | Consecuencia arquitectónica |
|---|---|---|
| Tipología WF/RA | Ambas columnas existen, `INT NOT NULL DEFAULT 0` | No hay migración nueva necesaria para esos campos en los destinos consultados. Continuar integración con el contrato y las políticas de SCRUM-500. |
| Tipología PR/MIG | Existen `UTIL_PR_UPDATE_TIPOLOGIA` y `UTIL_MIGRA_UPDATE_TIPOLOGIA` | Conservar claims; su presencia no amplía el PATCH WF/RA ni habilita GR/DA. |
| Versiones WF | Tres flags normales existentes, no nulos, default 0 | La fuente coincide con los builders; la metadata usa otros nombres que no existen en la tabla. |
| Versiones RA/COR/PR/DA/MIG | Los 15 campos esperados existen, no nulos, default 0 | Los códigos específicos propuestos necesitan catálogo/metadata/builders y pruebas JWT, no 15 columnas nuevas. |
| Maestro general de reemplazo | `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO` existe en GD, `int(10) NOT NULL DEFAULT 0` | Emitir su claim específico. Conservar su alcance transversal aprobado y comprobar su disponibilidad en el recorrido de token utilizado; el esquema no prueba esa emisión. |
| Maestro WF y maestros generales de restaurar/eliminar | Los cuatro maestros de versiones, incluido el general de reemplazo, existen en sus perfiles correspondientes | Mantener excepciones separadas. El campo existente no decide por sí solo las equivalencias o políticas pendientes. |
| Firma WF/GD | Sus dos campos existen | Reutilizar fuentes y claims. No son concesiones automáticas de firma RA/COR/MIG. |
| Firma DA | Existe en `permisos_usuarios_gabinetes`, no en `usuarios_da` ni en el perfil GD; no se encontró el campo equivalente en permisos de grupo | Corregir el pendiente anterior: la fuente física ya está localizada. Siguen pendientes contrato de autorización por gabinete y emisión/consumo moderno. |
| Consultar versiones | No se identificó un flag dedicado en las tablas completas de perfiles o permisos por gabinete inspeccionadas | La decisión de exigir permiso sigue vigente. Falta diseñar la fuente y código por ámbito; `CONSULTA_IMAGEN`, historial de correspondencia, permisos de mutación y configuración de versionamiento no se declaran equivalentes. |
| Eliminar documento | Existen `Eliminar_documento` y `ELIMINA_DOCUMENTOS` en GD y las concesiones de eliminación por usuario/grupo y gabinete | Reutilizar el pipeline y sus resolvers; no confundir estos permisos con `UTIL_VER_*_ELIMINA_VERSION_DOCUMENTO`. |

La firma DA requiere una precisión adicional para la garantía JWT: una concesión `FIRMA_DIGITAL_DOCUMENTO_DA=1` sobre gabinete A no acredita firma sobre gabinete B. El futuro diseño debe conservar el ámbito en los claims o revalidarlo por servidor al operar. Un claim general de capacidad, si se decide usarlo, no reemplaza esa autorización del recurso. El [lector legado de permisos por gabinete][S51] consulta por usuario DA y gabinete, pero el método inspeccionado proyecta permisos de imagen/anotación sin mostrar un mapeo de este campo de certificado; no se declara resuelta su carga de sesión ni su migración por encontrar la columna. El [repositorio moderno de eliminación][S50] sí lee las concesiones de eliminación por usuario y grupo. Esta inspección no vuelve a imponer permisos funcionales de apertura del documento.

### Diferencias confirmadas entre metadata y esquema/builders

El [contraste reproducible][S49] contiene 36 comprobaciones de campos de la matriz y sus operaciones relacionadas: todas las fuentes esperadas de esas comprobaciones existen. También registra ocho diferencias de metadata. La comprobación de columnas y lectura estática de código no equivale a probar la emisión efectiva de un token ni las concesiones de un usuario.

| Permiso | Fuente declarada por metadata | Fuente real / diferencia | Corrección prevista |
|---|---|---|---|
| `wf.ver.version.restaurar` | `VER_RESTAURA_VERSION` | No existe; el builder usa `UTIL_VER_WF_RESTAURA_VERSION_DOCUMENTO_GABINETE` | Corregir metadata; no crear el alias como columna. |
| `wf.ver.version.eliminar` | `VER_ELIMINA_VERSION` | No existe; el builder usa `UTIL_VER_WF_ELIMINA_VERSION_DOCUMENTO` | Corregir metadata. |
| `wf.ver.version.reemplazar` | `VER_REMPLAZA_VERSION` | No existe; el builder usa `UTIL_VER_WF_REMPLAZA_VERSION_DOCUMENTO` | Corregir metadata. |
| `wf.ver.master.version.reemplazar` | `VER_MASTER_REMPLAZA_VERSION` | No existe; el builder usa `UTIL_VER_WF_MASTER_REMPLAZA_VERSION_DOCUMENTO` | Corregir metadata. |
| `gd.doc.eliminar.registro` | `GA_ELIMINA_DOCUMENTOS` | No existe; el builder y la tabla usan `ELIMINA_DOCUMENTOS` | Corregir metadata. |
| `gd.ver.version.restaurar` | `UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO` | La columna existe, pero no es la fuente de restaurar; el builder agrega varios flags de restauración | Representar las fuentes reales del agregado y los permisos específicos propuestos. |
| `gd.ver.version.eliminar` | `UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO` | La columna existe, pero no es la fuente de eliminar; el builder agrega varios flags de eliminación | Mantener separados documento, versión y excepciones. |
| `gd.ver.version.reemplazar` | `UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO` | Existe, pero no representa las fuentes `UTIL_VER_*` y maestro que agrega el builder | Conservar compatibilidad y emitir cada fuente específica; no deducir una equivalencia desde metadata. |

El esquema confirma además que `UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO` y `UTIL_VER_MIG_REMPLAZA_VERSION_DOCUMENTO` son columnas distintas del perfil GD. Se mantiene la advertencia de no convertir automáticamente `gd.mig.version.reemplazar` en el código granular propuesto `gd.mig.ver.version.reemplazar`.

Los índices de WF y RA no imponen unicidad por usuario de perfil: WF tiene PK compuesta por ID de perfil y usuario; RA tiene un índice no único por usuario sin PK en los metadatos devueltos. GD permite varias filas por usuario y el lector elige el mayor `id_perfil_produccion`. Esto no demuestra que haya duplicados reales, porque no se leyeron concesiones. Para garantizar JWT, el prompt debe verificar la selección determinista del perfil en cada recorrido y cubrir ambigüedad sin ordenar una migración de índices como parte de esta exploración.

### Evidencias vigentes y efecto sobre los prompts

- [Esquema de perfiles, búsqueda de candidatos e índices DA/WF][S46].
- [Firma DA por gabinete, columnas y restricciones][S47].
- [Permisos por grupo/gabinete y relación de usuario][S48].
- [Contraste de campos, metadata, hashes de fuentes y evidencias][S49].

Con estos resultados, el bloque JWT debe priorizar los mapeos granulares, la metadata, el maestro general y las fuentes con ámbito de gabinete. Los nuevos campos todavía por diseñar se limitan a las concesiones no resueltas de consulta de versiones y firma de contextos sin equivalencia acreditada; no se generan ALTER ni códigos por analogía. La fuente física DA deja de estar pendiente, su integración moderna sigue pendiente. Se conserva la prioridad listado/tipología y las decisiones backend ya aprobadas. No se ha modificado código productivo, configuración, esquema, concesiones ni auditorías.

## Alcance y antecedentes

Se revisaron el listado de consulta y el operacional, sus DTOs y resolución de contexto, eliminación, visualización, reemplazo PDF, perfiles y construcción de claims, permisos del visor y el cambio de tipología de SCRUM-500. Se contrastaron consumidores del checkout local de React y las opciones del sistema antiguo.

Repositorios y ubicaciones de contexto: `DocuArchiCore`, `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Services`, `MiApp.Repository`, `DocuArchiCore.react` y el código VB/JavaScript del sistema anterior. La API de SCRUM-500 está en el worktree aislado registrado en su [evidencia de aislamiento][S20]; no basta buscar su controller en el checkout principal de `DocuArchi.Api`. La revisión inicial de frontend utilizó `D:/imagenesda/GestorDocumental/DocuArchiCore.react`; la revisión de compatibilidad del 2026-11-24 contrasta también `D:/imagenesda/React/DocuArchiCore.react`, ubicación señalada por el refinamiento de SCRUM-500. Son checkouts diferentes y sus hallazgos no deben mezclarse.

Antecedentes documentales:

- [Exploración de contexto documental global y CONSULTA](exploracion-contexto-documental-global-consulta.md).
- [Integración del listado operacional SCRUM-405][S21].
- [Contrato de actualización de tipología SCRUM-500][S22] y [su integración HTTP][S23].
- [Documentación histórica del listado][S24]. Sus contratos deben leerse junto con los cambios posteriores; la implementación actual restringe el alcance a `documentsOnly`.

## Opciones observadas en el sistema anterior

Video local aportado: `C:\Users\maum_\Downloads\Grabación 2026-11-23 173144-opciones.mp4`, duración aproximada de 18,77 segundos. No se incorpora el video ni imágenes con información documental al repositorio.

| Opción por documento | Observación y alcance |
|---|---|
| Ver documento | Se activa al seleccionar la fila. |
| Eliminar documento | Aparece en el menú contextual. |
| Cambiar tipología | Aparece en el menú y se abre su selector. |
| Firma digital | Aparece en el menú y se muestra una confirmación que se cancela. |
| Versiones del documento | Aparece en el menú; no se acredita en el video una operación completada sobre versiones. |
| Reemplazar documento | Aparece en el menú; no se acredita en el video un reemplazo completado. |

El menú también está en [GredviewControl.js][S01]. En Radicación, ese código condiciona Versiones y Reemplazar a `activa_registro_versionado == 1`; Workflow construye sus cinco opciones. El video muestra una etiqueta CERRADO: la presencia de un botón no demuestra autorización para ejecutar una mutación en ese estado.

Firma digital con certificado, anotación de firma en el visor y consulta del estado de firma son operaciones diferentes. El permiso de una no acredita las otras.

## APIs existentes y contextos admitidos

| Operación | Ruta | Comportamiento observado |
|---|---|---|
| Listado de consulta | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` | Fuerza `SourceModule=CONSULTA`, `DocumentRelationScope=documentsOnly` y no concede eliminación. |
| Listado operacional | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` | Resuelve contexto autorizado y evalúa `CanDelete` por documento. No anuncia Agregar. |
| Acción del listado | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/action` | Resuelve referencia para ver; Agregar responde con un resultado de interfaz sin almacenar; Eliminar debe usar el DELETE real. |
| Eliminar documento | `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` | Revalida restricciones; requiere la funcionalidad `DELETE_STORAGE_ENGINE_V2` activa. |
| Resolver visualización | `POST /api/gestor-documental/documentos/visualizacion/resolve` | Resuelve archivo y emite token temporal ligado al usuario. La apertura no requiere permiso funcional adicional, según la aclaración del solicitante registrada abajo. |
| Reemplazar PDF | `POST /api/gestor-documental/documentos/reemplazopdf` | Existe reemplazo físico y auditoría; su equivalencia con el versionamiento antiguo y su autorización están pendientes de integración. |
| Reemplazar páginas anotadas | `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas` | Recorrido propio de sustitución de páginas; no equivale a firmar con certificado. |
| Actualizar tipología WF/RA | `PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}` | Implementada en SCRUM-500, con autorización propia y preparación transaccional. |
| Consultar permisos del visor | `GET /api/gestor-documental/permisos-visorpdf/implementaciones/{codigoImpl}/mis-permisos` | Permisos efectivos por implementación y usuario; no sustituye autorización de las APIs documentales. |

Fuentes: [listado de consulta][S02], [operacional][S03], [DELETE][S04], [visualización][S05], [reemplazo][S06] y [controller de tipología en el worktree][S07]. Las rutas documentales están protegidas por autenticación; autenticación y autorización de la acción son controles distintos.

La fachada operacional actual admite estas combinaciones:

| Pantalla | ResolutionSource | SourceModule | WorkflowAccessMode | Acceso requerido |
|---|---|---|---|---|
| Radicación | `RADICACION` | `RADICACION` | Omitir | Propiedad del radicado según `IdUsuarioRadicador` del JWT. |
| Gestión de Respuesta | `WORKFLOW` | `WORKFLOW` | `GESTION_RESPUESTA` | Ruta y actividad autorizadas, asignación directa y estados compatibles; módulo de radicación en estado 1. |
| Bandeja Workflow | `WORKFLOW` | `WORKFLOW` | `WORKFLOW_INBOX` | Ruta y actividad autorizadas, asignación directa y estados compatibles; actividad ENLASE o módulo de radicación en estado 0. |

En el listado Workflow, los estados comunes exigen tarea sin selección ni finalización, estado de tarea 0, estado de actividad del módulo radicado 0 y actividad efectiva coincidente. No se concede acceso a tareas grupales sin asignación individual ni a tareas actualmente ajenas por tener historial propio. [Resolver actual][S08].

`PRODUCCION` se acepta transitoriamente como entrada de Radicación y se normaliza públicamente a `RADICACION`; la eliminación conserva internamente su política de Producción. Esto no habilita un contexto independiente de Producción en el listado operacional.

`ResolutionSource` selecciona el resolver; `SourceModule` declara un origen no confiable enviado por el consumidor; `WorkflowAccessMode` selecciona la política de acceso Workflow. Ninguno concede permisos por sí solo. DocuArchi, Migración, Producción y Correspondencia como origen independiente requieren integración explícita: no están admitidos automáticamente por disponer de flags históricos.

## Tipología ya implementada en SCRUM-500

| Contexto | Flag de perfil | Permiso exigido |
|---|---|---|
| Workflow | `UTIL_WF_UPDATE_TIPOLOGIA` | `wf.documentos.cambiar-tipologia` |
| Radicación | `UTIL_RA_UPDATE_TIPOLOGIA` | `ra.documentos.cambiar-tipologia` |

Solo el valor 1 genera la capacidad. El [autorizador existente][S09] exige el permiso exacto del contexto, identidad principal, identidad del módulo y aliases del JWT; rechaza permisos de otro módulo. Los builders ya conectan los flags con esos claims.

La operación acredita relación vigente entre Gestión y el usuario del módulo; contexto, radicado y gabinete canónicos; pertenencia del documento por ID y ENLASE; e inventario consistente. El [preparador transaccional][S10] comprueba firmas, expedientes, regla, unicidad y política de retirada antes de escribir.

Su política Workflow no es idéntica a la del listado: admite tareas seleccionadas o sin seleccionar, determina propietario efectivo y rechaza contradicciones entre asignaciones. Exige módulo radicado en estado 0 salvo actividad ENLASE. No debe inferirse capacidad de cambio a partir de que el listado permita ver el documento. [Repositorio de autorización de tipología][S11].

Para el menú falta integrar la acción y una evaluación de lectura de su capacidad. No se debe duplicar el PATCH ni usar una petición de actualización, siquiera un supuesto no-op, para calcular si se muestra el botón. La autoridad transaccional permanece en SCRUM-500.

La evidencia existente incluye actualización Workflow con HTTP 200, no-op en WF/RA, rechazo 403 por permiso insuficiente y rechazo 409 al retirar una tipología obligatoria. La exploración contrastó 60 hashes de fuentes productivas con el manifiesto de [229][S25]. El registro [150][S26] informa 337 pruebas aprobadas, cero fallidas y cero omitidas. Estos son resultados previos consultados, no pruebas reejecutadas al consolidar este archivo. El cierre de tareas, revisiones y publicación de SCRUM-500 debe consultarse en su estado vigente, sin deducirlo de un checkpoint aislado.

## Origen real de los permisos de versiones y firma

| Módulo | Origen en el modelo | Proyección JWT observada |
|---|---|---|
| Workflow | `PermisosUsuarioWorkflow`, familia `UTIL_VER_WF_*` | `wf.ver.version.restaurar`, `wf.ver.version.eliminar`, `wf.ver.version.reemplazar`; maestro WF separado. |
| Radicación | `RemitDestInternoPerfilProduccion`, familia `UTIL_VER_RA_*` | Agregado `gd.ver.version.*`. |
| Correspondencia | Mismo perfil, familia `UTIL_VER_COR_*` | Agregado `gd.ver.version.*`. |
| Producción | Mismo perfil, familia `UTIL_VER_PR_*` | Agregado `gd.ver.version.*`. |
| DocuArchi | Mismo perfil, familia `UTIL_VER_DA_*` | Agregado `gd.ver.version.*`. |
| Migración | Mismo perfil, familia `UTIL_VER_MIG_*` | Agregado `gd.ver.version.*`; además existe `gd.mig.version.reemplazar`, construido desde otro flag de Migración. |
| Maestro general | Mismo perfil, familias `UTIL_VER_MASTER_*` | Se incorpora al agregado de la operación; se pierde en ese claim la distinción normal/maestro. |

Ejemplos existentes para Radicación: `UTIL_VER_RA_RESTAURA_VERSION_DOCUMENTO_GABINETE`, `UTIL_VER_RA_ELIMINA_VERSION_DOCUMENTO` y `UTIL_VER_RA_REMPLAZA_VERSION_DOCUMENTO`. No aparecen en el perfil del radicador porque están en el [perfil de Gestión Documental][S12]. El origen administrativo del dato no determina el módulo funcional donde se puede usar.

El [builder GD][S13] combina los flags mediante OR. Un único flag RA de reemplazo genera el mismo claim `gd.ver.version.reemplazar` que uno DA; el claim no acredita cuál de los dos módulos fue concedido. El [builder WF][S14] conserva sus capacidades separadas.

| Firma digital | Situación observada |
|---|---|
| Workflow | `FIRMA_DIGITAL_DOCUMENTO_WF` genera `wf.firma.digital`. |
| Gestión Documental | `FIRMA_DIGITAL_DOCUMENTO_GD` genera `gd.firma.digital`. |
| DocuArchi | El esquema real confirma `permisos_usuarios_gabinetes.FIRMA_DIGITAL_DOCUMENTO_DA`, por usuario DA y gabinete; no se identificó emisión equivalente en los builders modernos revisados. |
| Radicación | No se identificó permiso propio de firma digital en el catálogo RA actual; no debe inventarse una concesión por disponer de acceso al radicado. |

El endpoint moderno de firma identificado consulta el estado del documento. No acredita una operación moderna de firma con certificado ya integrada. El legado distingue WF/GD/DA en [WebServiceFirmaDigital][S15].

## Hallazgos que condicionan la ampliación

| ID | Prioridad | Hallazgo y efecto | Acción propuesta |
|---|---|---|---|
| H01 | Crítica | El repositorio establece ENLASE desde el radicado autorizado y después permite sobrescribirlo con `StructuredFilters`. Puede consultar otro radicado del mismo gabinete pese a la validación de contexto. [Fuente][S16]. | Proteger el filtro de seguridad frente al cliente y probar el cruce de radicados en ambas fachadas. |
| H02 | Reclasificado por definición funcional | La revisión inicial señaló ausencia de validación específica para abrir el documento. El solicitante aclara que la apertura no tiene restricciones funcionales; no se considera un defecto por no exigir `pdf.view` u otro permiso de apertura. [Fuente][S05]. | Conservar resolución técnica del archivo, vínculo del token al usuario y caducidad. No incorporar restricciones de propiedad, estado o permiso de modificación para abrir. |
| H03 | Alta | Reemplazo PDF y páginas anotadas validan identidad, carga y firma, pero no se identificó exigencia del permiso funcional ni propiedad del documento destino. Propiedad de la carga no equivale a acceso al destino. [Fuente][S06]. | Autorizar módulo, documento y acción antes de mutar; no usar `ModuloRegistro` de auditoría como autorización. |
| H04 | Alta | Claims `gd.ver.version.*` agrupan permisos de módulos y maestros distintos. [Fuente][S13]. | Conservar el origen de cada capacidad y no autorizar un módulo nuevo solo por el agregado antiguo. |
| H05 | Media | Metadata WF usa campos como `VER_REMPLAZA_VERSION` en lugar del campo real `UTIL_VER_WF_REMPLAZA_VERSION_DOCUMENTO`. Metadata GD apunta las tres operaciones a `UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO`, diferente del builder. [WF][S17], [GD][S18]. | Reconciliar modelo, campo, tabla, claim, builder y configuración administrativa; no tratar metadata como prueba de concesión vigente. |
| H06 | Dependiente del checkout | La copia inicial bajo `GestorDocumental` usa consulta sin `ResolutionSource`. En la copia bajo `D:/imagenesda/React/DocuArchiCore.react`, revisada después, ya existen endpoint operacional y mapper con `ResolutionSource`/`WorkflowAccessMode`. [Inicial][S19], [mapper actualizado][S30], [servicio actualizado][S31]. | Fijar raíz, rama y commit del frontend de ejecución. No ordenar una migración ya existente basándose en la copia inicial; inspeccionar su integración concreta de acciones y probarla. |
| H07 | Media | El listado de consulta anuncia Agregar, pero su acción devuelve `added` sin almacenar un documento. [Fuente][S02]. | Retirar la opción de consulta o integrar un flujo real autorizado en el contexto correspondiente. |

H01-H07 proceden de inspección estática; no se ejecutaron explotaciones ni mutaciones para probarlos. Los hallazgos describen el alcance inspeccionado y deben revalidarse contra los commits de la implementación posterior.

## Propuesta de organización por módulo y acción

Como arquitecto, propongo permisos por módulo y por acción, conservando los existentes y separando los que hoy se agrupan en gd.ver.version.*.

Esta sería la matriz funcional objetivo. “Propio” significa permiso específico del módulo más acceso al documento y restricciones de negocio; no significa concedido automáticamente.

| Módulo consumidor | Listar y visualizar | Cambiar tipología | Firma digital | Consultar versiones | Reemplazar documento | Restaurar / eliminar versiones |
|---|---|---|---|---|---|---|
| Workflow | Tarea, ruta y actividad autorizadas | Permiso WF existente; reutilizar SCRUM-500 | Permiso WF existente | Acceso documental + versionamiento habilitado | Permiso WF + propiedad o excepción maestra | Permiso WF independiente para cada operación |
| Radicación | Radicado autorizado al radicador | Permiso RA existente; reutilizar SCRUM-500 | Definir autorización RA explícita | Acceso documental + versionamiento habilitado | Recuperar flag RA existente | Recuperar flags RA existentes por operación |
| Gestión de Respuesta / Correspondencia | Contexto de respuesta autorizado | Aplicar la política de tipología correspondiente; no asumir autorización por resolver mediante Workflow | Definir autorización de este contexto | Acceso documental + versionamiento habilitado | Recuperar flag COR existente | Recuperar flags COR existentes por operación |
| Producción documental | Acceso autorizado al documento | Permiso de Producción existente; operación fuera del contrato WF/RA de SCRUM-500 | Permiso GD existente | Acceso documental + versionamiento habilitado | Flag PR específico | Flags PR específicos por operación |
| DocuArchi | Acceso autorizado al gabinete/documento | Definir política propia si se habilita | Recuperar autorización DA del legado | Acceso documental + versionamiento habilitado | Flag DA específico | Flags DA específicos por operación |
| Migración | Acceso autorizado al registro/documento | Permiso de Migración existente; operación propia | Habilitar solo con política explícita | Acceso documental + versionamiento habilitado | Flag MIG específico | Flags MIG específicos por operación |
| Consulta | Contexto autorizado de lectura | No habilitar | No habilitar | Solo lectura, si el contexto lo permite | No habilitar | No habilitar |

La API compartida debe evaluar una combinación explícita de actor autenticado, módulo funcional acreditado, contexto canónico, documento y operación. Un permiso habilita una operación dentro de su ámbito; no sustituye las restricciones documentales.

Regla objetivo: `permitido = acceso al contexto y documento + permiso de acción en el módulo + restricciones satisfechas + funcionalidad disponible`.

La matriz es objetivo, no ampliación efectiva del catálogo de módulos. Debe acreditarse el ámbito funcional de Gestión de Respuesta: resolver datos con Workflow no transforma automáticamente un permiso COR en WF ni concede ambos. El diseño de su integración debe contrastar la política de acceso del listado con la autorización particular de cada acción.

Eliminar documento y eliminar una versión son operaciones distintas. La eliminación documental existente conserva su pipeline: en Radicación aplica internamente la política de Producción con `gd.doc.eliminar.registro`. Para Workflow, el legado compara propiedad o maestro del perfil WF; la regla moderna inspeccionada consulta en cambio un maestro por usuario/gabinete, divergencia descrita en la revisión específica de esta exploración. No debe sustituirse esa autorización por el permiso de eliminación de versiones ni por una bandera genérica de administrador.

## Identificadores y compatibilidad

Los identificadores de permisos quedarían así como criterio de diseño:

| Familia | Tratamiento recomendado |
|---|---|
| Tipología WF / RA | Conservar wf.documentos.cambiar-tipologia y ra.documentos.cambiar-tipologia. |
| Firma WF / GD | Conservar wf.firma.digital y gd.firma.digital. |
| Versiones Workflow | Conservar wf.ver.version.reemplazar, .restaurar y .eliminar. |
| Versiones RA / COR / PR / DA / MIG | Exponer autorización diferenciada por módulo usando los flags existentes. Los códigos públicos específicos deben definirse al diseñar el cambio. |
| Permisos genéricos gd.ver.version.* | Mantener compatibilidad con consumidores existentes; no utilizarlos como prueba suficiente de autorización para cualquier módulo. |
| Permisos maestros | Mantenerlos separados e identificar exactamente qué restricción pueden exceptuar. No deben equivaler a acceso universal. |

Para firma RA, COR y MIG, resolver equivalencia y fuente persistida antes de agregar códigos o campos. Para DA, reutilizar la fuente localizada por usuario/gabinete y diseñar su integración moderna conservando ese ámbito. No crear tablas o flags por analogía.

Los permisos del visor PDF se mantienen separados de firma con certificado y autorización de las APIs. La precedencia actual es override de usuario, perfil activo, default de implementación y denegación.

Los nuevos consumidores deben utilizar permisos diferenciados o una lectura confiable de sus flags originales. Si un token solo contiene el agregado antiguo, el servicio debe resolver la autorización específica desde servidor o denegar; no puede inferirla. La renovación del JWT será necesaria para observar claims nuevos. El mecanismo concreto de vigencia o revocación debe fijarse según los requisitos del cambio; esta exploración no implanta un sistema nuevo de sesiones.

## Complemento de códigos de permiso por módulo

Este complemento conserva literalmente la matriz funcional y la tabla de tratamiento recomendado anteriores. Relaciona sus acciones con códigos y fuentes sin presentar propuestas como permisos ya implementados.

**E** significa código existente en el catálogo y en el constructor de claims revisado. No acredita que una API ya lo exija ni que un usuario lo tenga concedido. **P** significa código propuesto para conservar el módulo de origen; requiere implementación, metadata, pruebas y emisión o resolución confiable por servidor. **Pendiente** significa que aún no se ha acreditado la fuente o política: no se debe inventar un flag ni conceder acceso por analogía con otro módulo.

| Módulo funcional | Cambiar tipología | Firma digital | Consultar versiones | Reemplazar documento | Restaurar versión | Eliminar versión |
|---|---|---|---|---|---|---|
| Workflow | **E** `wf.documentos.cambiar-tipologia` | **E** `wf.firma.digital` | Permiso de consulta de versiones obligatorio; código y fuente **Pendientes**, más contexto y versionamiento | **E** `wf.ver.version.reemplazar` con propiedad/excepción WF, o **P** `gd.ver.master.version.reemplazar` como alternativa general | **E** `wf.ver.version.restaurar` | **E** `wf.ver.version.eliminar` |
| Radicación | **E** `ra.documentos.cambiar-tipologia` | **Pendiente** de fuente y política RA | Permiso de consulta de versiones obligatorio; código y fuente **Pendientes**, más contexto y versionamiento | **P** `ra.ver.version.reemplazar` con propiedad, o **P** `gd.ver.master.version.reemplazar` sin exigir permiso normal RA | **P** `ra.ver.version.restaurar` | **P** `ra.ver.version.eliminar` |
| Gestión de Respuesta / Correspondencia | **Pendiente** de correspondencia funcional; usar `wf.documentos.cambiar-tipologia` solo cuando el contexto cumpla la autorización WF de SCRUM-500 | **Pendiente** de fuente y política; resolver mediante Workflow no concede `wf.firma.digital` | Permiso de consulta de versiones obligatorio; código y fuente **Pendientes**, más contexto y versionamiento | **P** `gcor.ver.version.reemplazar` con propiedad, o **P** `gd.ver.master.version.reemplazar` sin exigir permiso normal COR | **P** `gcor.ver.version.restaurar` | **P** `gcor.ver.version.eliminar` |
| Producción documental | **E** `gd.produccion.documentos.cambiar-tipologia`; no lo consume el PATCH WF/RA | **E** `gd.firma.digital` | Permiso de consulta de versiones obligatorio; código y fuente **Pendientes**, más contexto y versionamiento | **P** `gd.produccion.ver.version.reemplazar` con propiedad, o **P** `gd.ver.master.version.reemplazar` sin exigir permiso normal PR | **P** `gd.produccion.ver.version.restaurar` | **P** `gd.produccion.ver.version.eliminar` |
| DocuArchi | **Pendiente** de política propia | Fuente real `permisos_usuarios_gabinetes.FIRMA_DIGITAL_DOCUMENTO_DA`; código/consumo moderno **Pendientes**, con ámbito de gabinete | Permiso de consulta de versiones obligatorio; código y fuente **Pendientes**, más contexto y versionamiento | **P** `da.ver.version.reemplazar` con propiedad, o **P** `gd.ver.master.version.reemplazar` sin exigir permiso normal DA | **P** `da.ver.version.restaurar` | **P** `da.ver.version.eliminar` |
| Migración | **E** `gd.mig.update.tipologia`; no lo consume el PATCH WF/RA | **Pendiente**; no habilitar sin política explícita | Permiso de consulta de versiones obligatorio; código y fuente **Pendientes**, más contexto y versionamiento | **P** `gd.mig.ver.version.reemplazar` con propiedad, o **P** `gd.ver.master.version.reemplazar`; conservar la distinción con el código MIG existente | **P** `gd.mig.ver.version.restaurar` | **P** `gd.mig.ver.version.eliminar` |
| Consulta | No habilitar | No habilitar | Solo lectura de versiones con permiso acreditado; código y fuente **Pendientes** | No habilitar | No habilitar | No habilitar |

Los códigos **P** siguen la estructura de versionamiento ya utilizada por Workflow y agregan el ámbito que hoy se pierde en el claim GD. `gcor`, `da` y `gd.produccion` representan ámbitos funcionales propuestos para estas operaciones, no nuevos valores ya admitidos de `SourceModule` ni resolvers adicionales. El catálogo HTTP de módulos, la auditoría y el ámbito del permiso deben mapearse de forma explícita; no se derivan concatenando texto enviado por el cliente.

### Relación con los flags originales

| Ámbito | Flag para reemplazar | Flag para restaurar | Flag para eliminar | Perfil de origen |
|---|---|---|---|---|
| WF | `UTIL_VER_WF_REMPLAZA_VERSION_DOCUMENTO` | `UTIL_VER_WF_RESTAURA_VERSION_DOCUMENTO_GABINETE` | `UTIL_VER_WF_ELIMINA_VERSION_DOCUMENTO` | `PermisosUsuarioWorkflow` |
| RA | `UTIL_VER_RA_REMPLAZA_VERSION_DOCUMENTO` | `UTIL_VER_RA_RESTAURA_VERSION_DOCUMENTO_GABINETE` | `UTIL_VER_RA_ELIMINA_VERSION_DOCUMENTO` | `RemitDestInternoPerfilProduccion` |
| COR | `UTIL_VER_COR_REMPLAZA_VERSION_DOCUMENTO` | `UTIL_VER_COR_RESTAURA_VERSION_DOCUMENTO_GABINETE` | `UTIL_VER_COR_ELIMINA_VERSION_DOCUMENTO` | `RemitDestInternoPerfilProduccion` |
| PR | `UTIL_VER_PR_REMPLAZA_VERSION_DOCUMENTO` | `UTIL_VER_PR_RESTAURA_VERSION_DOCUMENTO_GABINETE` | `UTIL_VER_PR_ELIMINA_VERSION_DOCUMENTO` | `RemitDestInternoPerfilProduccion` |
| DA | `UTIL_VER_DA_REMPLAZA_VERSION_DOCUMENTO` | `UTIL_VER_DA_RESTAURA_VERSION_DOCUMENTO_GABINETE` | `UTIL_VER_DA_ELIMINA_VERSION_DOCUMENTO` | `RemitDestInternoPerfilProduccion` |
| MIG | `UTIL_VER_MIG_REMPLAZA_VERSION_DOCUMENTO` | `UTIL_VER_MIG_RESTAURA_VERSION_DOCUMENTO_GABINETE` | `UTIL_VER_MIG_ELIMINA_VERSION_DOCUMENTO` | `RemitDestInternoPerfilProduccion` |

Las filas RA/COR/PR/DA/MIG proponen conservar la concesión de cada flag por separado, no ampliar los permisos del usuario. Para emitir cada código normal **P**, se comprobaría exclusivamente su flag original con valor 1. El perfil se obtiene por servidor. Las filas provienen del [modelo GD][S12] y del [builder Workflow][S14]; su ubicación física en un perfil GD no las convierte en permisos para todos los módulos. La existencia de propiedades en el modelo no sustituye la comprobación del esquema y de su persistencia administrativa durante la implementación.

### Compatibilidad y permisos que no son equivalentes

| Código o fuente existente | Uso observado | Tratamiento para la API compartida |
|---|---|---|
| `gd.ver.version.reemplazar` | Agrega flags de varios módulos y maestro de reemplazo | Conservar contratos consumidores existentes; no traducirlo a todos los códigos específicos **P**. |
| `gd.ver.version.restaurar` | Agrega flags de varios módulos y maestro de restauración | Resolver el flag o permiso específico del contexto; no deducir el módulo desde este claim. |
| `gd.ver.version.eliminar` | Agrega flags de varios módulos, consulta de migración y maestro de eliminación | Conservar la distinción entre eliminar versión, eliminar documento y los ámbitos de consulta de migración. |
| `gd.mig.version.reemplazar` | Código existente emitido desde `UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO` | No es automáticamente equivalente al propuesto `gd.mig.ver.version.reemplazar`, cuyo origen sería `UTIL_VER_MIG_REMPLAZA_VERSION_DOCUMENTO`. Contrastar semántica y consumidores antes de definir equivalencia. |
| `wf.ver.master.version.reemplazar` | Código maestro WF existente, emitido desde `UTIL_VER_WF_MASTER_REMPLAZA_VERSION_DOCUMENTO` | Conservar la excepción de propiedad dentro de Workflow. Es distinto del maestro general transversal definido abajo; no convertirlo por analogía en maestro de todos los módulos. |
| `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO` | Flag maestro general existente; hoy participa en el agregado `gd.ver.version.reemplazar` | **P** `gd.ver.master.version.reemplazar`: conservar de forma explícita su autoridad de reemplazo en todos los módulos operacionales, incluido documento de otro usuario y sin exigir el permiso normal de reemplazo del módulo. |
| `UTIL_VER_MASTER_RESTAURA_VERSION_DOCUMENTO_GABINETE`, `UTIL_VER_MASTER_ELIMINA_VERSION_DOCUMENTO` | Flags maestros generales que hoy participan en agregados GD | Mantenerlos independientes del maestro de reemplazo. Sus códigos públicos específicos siguen pendientes; reemplazar no concede restaurar ni eliminar. |
| `gd.firma.master.elimina.documento` | Excepción controlada en restricciones de eliminación documental | No concede firmar, reemplazar, restaurar o eliminar cualquier versión. |
| `pdf.view`, `pdf.download`, `pdf.print`, `pdf.annotate.*` | Permisos del visor por implementación y usuario | `pdf.view` existe en el catálogo, pero no debe utilizarse como requisito para abrir el documento según la definición funcional confirmada. Descarga, impresión y anotaciones conservan sus decisiones propias; no equivalen a firma digital con certificado ni a autorización de otras APIs. |

La separación debe respetar dos controles: autoridad para reemplazar y regla de propiedad. Por definición funcional confirmada en esta exploración, el maestro general aporta autoridad de reemplazo transversal y exceptúa la propiedad, incluso sin permiso normal de reemplazo del módulo. El maestro específico WF conserva su excepción de propiedad en Workflow y no se convierte automáticamente en un permiso normal o general. Esta distinción no modifica los permisos de restauración o eliminación.

### Maestro general de reemplazo entre módulos

Requisito confirmado por el solicitante: el permiso maestro de reemplazar versión debe aplicarse a los otros módulos y permitir reemplazar versiones de documentos o archivos pertenecientes a otros usuarios. La fuente existente que representa esta autoridad transversal es `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO`, del perfil `RemitDestInternoPerfilProduccion`.

El [código antiguo de reemplazo][S27] ya admite ese maestro general en Migración, Workflow, Producción, DocuArchi, Radicación y Correspondencia sin exigir el permiso normal del módulo. Después omite la comprobación de propiedad cuando está concedido. El maestro WF, `UTIL_VER_WF_MASTER_REMPLAZA_VERSION_DOCUMENTO`, se evalúa separadamente para la propiedad en Workflow. La propuesta conserva esa diferencia y no altera literalmente la matriz funcional solicitada; este complemento precisa su alcance.

| Permiso o fuente | Estado | Alcance de reemplazo | Documento de otro usuario | Requiere permiso normal del módulo |
|---|---|---|---|---|
| `gd.ver.master.version.reemplazar` desde `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO=1` | Código **P**, flag existente | Workflow, Radicación, Gestión de Respuesta/Correspondencia, Producción, DocuArchi y Migración, según el contexto operacional acreditado | Sí | No |
| `wf.ver.master.version.reemplazar` desde `UTIL_VER_WF_MASTER_REMPLAZA_VERSION_DOCUMENTO=1` | Código **E**, flag existente | Workflow | Sí | Sí, en el recorrido de reemplazo normal WF; el maestro WF exceptúa propiedad |
| Permiso normal específico de reemplazo | WF **E**; otros códigos **P** | Solo su módulo | No, salvo excepción maestra aplicable | Es la autorización normal |

El código **P** `gd.ver.master.version.reemplazar` se propone para emitir el flag maestro general directamente y conservar su trazabilidad. No existe como constante o claim independiente en el catálogo revisado. No debe generarse por disponer de `gd.ver.version.reemplazar`, porque ese agregado también puede proceder de un único permiso normal de cualquier módulo.

Para todas las filas operacionales de la matriz de códigos, la celda de reemplazo admite además la alternativa del maestro general. No es necesario otorgar al usuario seis permisos normales ni replicar el flag maestro en seis perfiles. La fuente debe leerse o emitirse desde el perfil acreditado por servidor; nunca aceptarse como bandera del cuerpo HTTP.

Aplicación explícita solicitada para evitar que el maestro se pierda al leer cada módulo por separado:

| Módulo | Vía normal de reemplazo | Vía maestra alternativa | Fuente del maestro | ¿Permite archivo ajeno sin permiso normal del módulo? |
|---|---|---|---|---|
| Radicación | `ra.ver.version.reemplazar` y propiedad acreditada por backend | **P** `gd.ver.master.version.reemplazar` | Campo existente `remit_dest_interno_perfil_produccion.UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO` | Sí, conservando contexto, restricciones y auditoría. No requiere columna nueva en el perfil RA. |
| DocuArchi | `da.ver.version.reemplazar` y propiedad acreditada por backend | **P** `gd.ver.master.version.reemplazar` | El mismo campo existente del perfil GD | Sí, conservando contexto, restricciones y auditoría. No requiere un maestro DA nuevo en permisos por gabinete ni cambia sus políticas propias de consulta/eliminación documental. |

Las dos filas representan la misma concesión transversal, no dos maestros independientes. El flag físico existe; el código específico JWT y su integración siguen propuestos. Esta precisión corrige la omisión del maestro en el resumen posterior de permisos RA y su poca visibilidad en las filas del Excel, sin cambiar la regla ya aprobada.

La regla propuesta de reemplazo queda expresada así:

```text
CanReplace = ContextoYDocumentoAutorizados
             AND FuncionalidadDisponible
             AND RestriccionesDeReemplazoSatisfechas
             AND (MaestroGeneralDeReemplazo
                  OR (PermisoNormalDelModulo
                      AND (EsPropietario
                           OR (ModuloEsWorkflow AND MaestroWorkflowDeReemplazo))))
```

El maestro general permite actuar sobre propiedad ajena; no evita acreditar el contexto y el documento, ni convierte una pantalla de Consulta en un flujo de modificación. Se conservan la validación de archivo y versión, las restricciones aplicables de firma e integridad y la auditoría de actor real, módulo, propietario original y uso del maestro. No concede firma, cambio de tipología, restauración o eliminación. Estas condiciones delimitan el reemplazo autorizado sin reducir su aplicación transversal.

La evaluación de lectura del listado y el endpoint de reemplazo deben usar esta misma regla; la ejecución vuelve a comprobarla. Un rechazo basado únicamente en que el documento pertenece a otro usuario sería incorrecto cuando el maestro general esté acreditado y las demás condiciones se cumplan. Un token antiguo con el agregado genérico exige resolver el flag maestro en servidor o renovar la sesión; no se debe inferir un maestro desde un permiso agregado.

Casos de aceptación específicos:

1. Maestro general 1, permiso normal del módulo 0 y documento de otro usuario: permitir reemplazo en cada uno de los seis ámbitos operacionales cuando el contexto y las demás restricciones sean válidos.
2. Maestro general 0, permiso normal 1 y documento propio: permitir; si el documento es ajeno, denegar salvo excepción WF aplicable.
3. Maestro WF 1, maestro general 0 y permiso normal WF 1: permitir propiedad ajena en Workflow, sin extender esa excepción a RA/COR/PR/DA/MIG.
4. Claim genérico `gd.ver.version.reemplazar` sin evidencia del flag maestro: no conceder la excepción transversal.
5. Maestro general concedido y contexto no autorizado, pantalla de Consulta o restricción de reemplazo incumplida: no ejecutar la mutación.
6. Verificar auditoría del uso maestro y confirmar que no se han concedido por arrastre restauración, eliminación, firma o cambio de tipología.

### Correspondencia con el listado y sus acciones

| Acción funcional | Decisión que debe consultar el listado | Decisión al ejecutar |
|---|---|---|
| Listar y ver | Conservar la política de consulta del listado; la apertura del documento no requiere permiso funcional adicional | Resolver y entregar el archivo sin condicionar apertura a propietario, firma, estado o permisos de modificación. Conservar autenticación y controles técnicos existentes del token. |
| Cambiar tipología | Permiso específico existente y elegibilidad de lectura reutilizable de SCRUM-500 | El PATCH existente mantiene autorización transaccional, regla destino, firmas, expediente y unicidad. |
| Firmar digitalmente | Permiso de firma del módulo acreditado y restricciones del documento | La operación de firma debe exigir ese permiso; consultar estado de firma no la sustituye. |
| Consultar versiones | Permiso específico para consultar versiones, contexto y disponibilidad de versionamiento | Revalidar el permiso al consultar el historial; restaurar o eliminar requiere su permiso independiente. Abrir el documento no concede acceso automático al historial. |
| Reemplazar | Maestro general de reemplazo, o permiso normal específico con propiedad/excepción WF; en ambos casos contexto y restricciones acreditados | Revalidar la regla transversal al ejecutar; no rechazar solo por propiedad ajena cuando aplique el maestro general. `ModuloRegistro` no acredita autorización. |
| Restaurar o eliminar versión | Código específico de esa operación y módulo, más restricciones de la versión | Revalidar versión, documento, propiedad y excepciones antes de mutar. |

La aclaración del solicitante establece que consultar versiones también requiere permiso. Se sustituye la propuesta inicial de resolver esa opción solo con acceso al documento y configuración de versionamiento. El código y la fuente de concesión por módulo siguen pendientes de acreditación; no se declaran creados un claim o un flag de lectura. Mientras no exista una política de permisos implementada y probada para el historial, no debe anunciarse como una opción autorizada únicamente por poder abrir el documento. Reemplazar, restaurar o eliminar tampoco conceden implícitamente consulta de versiones sin una equivalencia funcional definida.

No se han agregado constantes, claims, columnas ni concesiones con este complemento. La implementación deberá comprobar que un usuario con un único flag RA y sin maestro general no obtiene capacidades COR/DA/PR/MIG, conservar los casos negativos de tipología y probar tokens antiguos, renovación y maestros. La matriz exacta anterior sigue siendo la referencia funcional; estas tablas aportan los códigos candidatos y su trazabilidad para diseñar el cambio.

## Capacidades del listado y autorización de ejecución

### Apertura del documento sin restricciones funcionales

Aclaración del solicitante del 2026-11-24: abrir el documento no tiene restricción funcional alguna. No se debe exigir permiso normal, maestro, propiedad, estado de tarea, estado del documento, ausencia de firma ni `pdf.view` para habilitar su apertura. Las restricciones específicas corresponden a cambiar tipología, firmar, reemplazar, restaurar o eliminar, según la operación.

La matriz funcional original se conserva literalmente. En su columna conjunta Listar y visualizar, los controles de contexto describen la consulta del listado; no deben trasladarse como una segunda barrera funcional a la apertura del documento. La aclaración no cambia la autenticación existente de los endpoints ni las políticas de consulta ya descritas para listar.

El frontend debe permitir abrir el documento independientemente de `CanDelete`, `CanChangeTypology`, `CanReplace` o cualquier otra capacidad de modificación. No se necesita introducir `CanView` como permiso: si se conserva por compatibilidad visual, no debe convertirse en una decisión de autorización funcional. Un archivo inexistente o un token inválido/caducado se trata como un resultado técnico de resolución, no como ausencia de permiso para abrir.

Se retira la recomendación inicial H02 de agregar un permiso o política funcional de apertura. La aceptación debe comprobar apertura de documentos propios y ajenos, firmados y con estados que bloqueen modificaciones, sin que esas condiciones bloqueen visualizar. Las pruebas de mutación mantienen sus restricciones independientes.

### Las demás opciones requieren permisos

Aclaración del solicitante del 2026-11-24: abrir el documento es la única opción de apertura sin restricción funcional de permiso; las demás opciones documentales requieren la autorización correspondiente en backend. Esta regla incluye cambiar tipología, firma digital, consultar el historial de versiones, reemplazar documento, restaurar versión, eliminar versión y eliminar documento.

| Opción | Regla funcional de permisos |
|---|---|
| Abrir documento | Sin permiso funcional de apertura, propiedad, firma o estado. |
| Cambiar tipología | Permiso específico del módulo y reglas de la actualización; reutilizar SCRUM-500 donde corresponde. |
| Firma digital | Permiso de firma del módulo y restricciones de la operación. |
| Consultar versiones | Permiso de consulta del historial; código y fuente por módulo pendientes de definición e implementación. |
| Reemplazar documento | Permiso normal y propiedad, o excepción maestra acreditada según la regla transversal. |
| Restaurar versión | Permiso específico de restauración y sus restricciones. |
| Eliminar versión | Permiso específico de eliminación de versiones y sus restricciones. |
| Eliminar documento | Autorización documental de eliminación y pipeline existente; no equivale a eliminar una versión. |

La matriz funcional original se conserva literalmente. Sus referencias a acceso y versionamiento son condiciones complementarias y no reemplazan el permiso de las opciones restringidas. El frontend solo presenta el resultado; cada endpoint vuelve a validarlo al ejecutar. Un permiso de una acción no concede las demás, salvo la excepción funcional expresamente definida para el maestro de reemplazo.

### Separación de contexto y capacidades aprobada

Decisión arquitectónica aprobada por el solicitante el 2026-11-24: el módulo de origen canónico de una fila autorizada debe devolverse independientemente de `CanDelete`. Denegar eliminación no debe vaciar `SourceModule` ni impedir evaluar las demás acciones.

El mapeo actual condiciona `Values.SOURCE_MODULE` a `canDelete` y `Meta.SourceModule` a `canDelete || includeSourceModuleWhenDenied`. La excepción utilizada para Radicación no resuelve la dependencia general. La actualización deberá separar la proyección del contexto de la evaluación de capacidades, conservando coherencia entre los campos de origen que se mantengan por compatibilidad. El origen devuelto procede del contexto acreditado por el backend, no de copiar sin validación el dato del cliente.

Cada capacidad se calcula de manera independiente: un documento puede tener `CanDelete=false`, `CanChangeTypology=true` y `CanReplace=true`, manteniendo su módulo de origen. Recibir `SourceModule=WORKFLOW`, por ejemplo, identifica el contexto resuelto y no concede autorización para ninguna de esas acciones.

La aprobación comprende esta separación de responsabilidades. La agrupación ilustrativa en `Meta.Capabilities`, los tipos y los demás nombres del JSON siguen pendientes de definición contractual; no se da por aprobada toda la exploración ni por implementado el cambio.

| Caso de aceptación de la decisión | Resultado esperado |
|---|---|
| Fila Workflow autorizada sin permiso de eliminar | El origen canónico se conserva; `CanDelete=false`. |
| Misma fila con permiso y elegibilidad para tipología o reemplazo | Las capacidades correspondientes se evalúan sin depender de `CanDelete`. |
| Fila Radicación autorizada sin permiso de eliminar | Los campos de origen conservados por compatibilidad son coherentes entre sí. |
| Cliente altera el módulo o invoca una acción directamente | El backend revalida contexto, permiso y restricciones; el dato devuelto anteriormente no actúa como autorización. |

El listado debe consultar una evaluación de lectura y devolver por documento las acciones aplicables con su estructura completa, disponibilidad y motivo funcional controlado, según la aclaración de entrega. Los candidatos para acciones restringidas son `CanDelete`, `CanChangeTypology`, `CanSign`, `CanViewVersions`, `CanReplace`, `CanRestoreVersion` y `CanDeleteVersion`; solo `CanDelete` está identificado actualmente en las filas del listado. Estos indicadores complementan los descriptores y flujos, no los sustituyen. Los nombres restantes y su ubicación serializada son propuesta, pendientes del contrato de implementación. `CanView` se discutió inicialmente y queda descartado como requisito de permiso para abrir por la aclaración anterior.

La capacidad no es un token de autorización. Cada endpoint debe volver a comprobar acceso, permiso y estado vigente antes de ejecutar. Un cambio de propietario, firma o estado posterior al listado puede hacer que la operación sea rechazada. Una opción sin backend disponible no se debe anunciar como ejecutable.

La evaluación común debe reutilizar componentes de dominio de las operaciones sin invocar sus mutaciones, abrir escrituras para pintar un menú ni copiar manualmente sus condiciones en React. Para tipología, la elegibilidad de abrir la opción se distingue de validar una tipología destino, su unicidad o una retirada concreta. Para versiones, consultar, restaurar, eliminar y reemplazar requieren decisiones diferentes.

La respuesta puede explicar bloqueos como permiso insuficiente, funcionalidad no disponible, documento firmado o estado incompatible, siempre que el usuario ya esté autorizado a conocer ese documento. Los rechazos de acceso no deben revelar propietarios, SQL, rutas, aliases ni contenido documental. La UI aplica capacidades y maneja los errores finales; no reconstruye permisos a partir del nombre de pantalla.

### Verificación de propiedad exclusivamente en backend

Requisito confirmado por el solicitante: cuando una acción restringida requiera verificar propietario, esa verificación corresponde al backend, tanto al calcular su capacidad en el listado o detalle como al ejecutar la acción. Abrir el documento no requiere esta verificación funcional. El frontend no compara propietarios ni decide si el usuario es dueño del documento.

El backend obtiene al actor desde el principal autenticado y al propietario real desde la persistencia del documento o versión dentro del contexto autorizado, mediante el repositorio correspondiente. La fuente y la relación de identidad deben definirse para cada operación: propietario del archivo, propietario del radicado y asignatario de la tarea no son identidades intercambiables. No se aceptan del cliente un propietario supuesto, `EsPropietario`, permisos ni banderas de maestro como prueba de autorización.

`EsPropietario` en la regla de reemplazo es un resultado interno del servidor. El backend lo combina con el permiso normal del módulo o la excepción maestra acreditada y devuelve capacidades como `CanReplace` y, cuando corresponda, un motivo funcional seguro. Para presentar el menú no es necesario enviar al frontend la identidad del propietario ni las reglas internas de comparación.

El endpoint ejecutor vuelve a leer y validar la propiedad vigente y las demás condiciones antes de mutar, con la protección de concurrencia que defina su recorrido. Tener el maestro general permite reemplazar el documento de otro usuario; el servidor sigue identificando al propietario real para aplicar la excepción y auditar separadamente actor, propietario original y permiso maestro utilizado.

La auditoría de reemplazo debe tomar el propietario original de esa lectura persistida, no del cuerpo HTTP ni del usuario ejecutor. En la implementación revisada, `UserPropietario = usuario.Trim()` atribuye ese campo al actor y debe corregirse al integrar reemplazo de documentos ajenos; no basta cambiar la visibilidad del botón.

La aceptación debe incluir manipulación de cualquier referencia de propietario enviada por el cliente, invocación directa sin pasar por el listado y cambio de propietario entre consulta y ejecución. La decisión permanece en backend en los tres casos; el frontend se limita a presentar capacidades y gestionar la respuesta final.

### Auditoría del actor y del propietario al usar reemplazo maestro

La atribución actual `UserPropietario = usuario.Trim()` aparece en ambos recorridos: reemplazo completo de PDF y reemplazo de páginas anotadas. Ambos registran también `UserOper = usuario.Trim()`, por lo que hoy los dos campos se atribuyen al ejecutor aunque el archivo pertenezca a otra persona. La corrección debe cubrir los dos recorridos que admitan reemplazo maestro.

| Dato de auditoría | Origen autorizado | Semántica propuesta |
|---|---|---|
| `UserOper` / columna `USER_OPER` | Actor del principal autenticado | Usuario que ejecuta el reemplazo. |
| `UserPropietario` / columna `USER_PROPIETARIO` | Propiedad persistida del documento, acreditada antes de mutar | Propietario original del archivo; no se sustituye por el ejecutor. |
| Uso del maestro | Resultado de la autorización backend de esta ejecución | Registrar si se utilizó la vía normal, maestro WF o maestro general; disponer del permiso no demuestra que esa vía se utilizara. |
| Permiso aplicado y contexto | Política acreditada por servidor | Código de permiso utilizado, módulo canónico, documento/gabinete y correlación de la operación. |

El [repositorio de auditoría][S28] ya proyecta `UserOper`, `UserPropietario` y `Campos` hacia `logdocuarchi`. Para el uso del maestro y el código aplicado se propone ampliar de forma compatible el contenido JSON de `CAMPOS`, preservando sus datos actuales. Los nombres definitivos y la persistencia deben verificarse con el esquema real; esta propuesta no declara creadas columnas nuevas ni campos tipados de auditoría maestro.

El localizador actual de reemplazo no lee al propietario en `StorageDocumentLocationModel`. La implementación debe resolver esa propiedad dentro del contexto autorizado y conservar la evidencia de autorización hasta construir la auditoría, en vez de sustituir el login del actor en una única línea. Si no puede acreditarse la propiedad requerida, no debe inventarla ni atribuirla al ejecutor. Reemplazar contenido mediante maestro no implica transferir la propiedad del documento.

La auditoría debe corresponder al resultado real de la operación: una evaluación de capacidades no registra un reemplazo ejecutado, y una sustitución física con fallo posterior de auditoría debe conservarse como incidente pendiente de resolución, no declararse rollback sin comprobarlo. El protocolo de consistencia entre archivo y auditoría queda por cerrar en el diseño de implementación.

Ejemplo de aceptación: actor B autorizado mediante maestro general reemplaza un archivo del usuario A. El registro debe conservar B como ejecutor, A como propietario original y la vía de maestro general efectivamente utilizada. Deben probarse también reemplazo propio por vía normal, maestro WF en su ámbito, propietario alterado desde el cliente y fallo de auditoría, para ambos recorridos aplicables.

## Revisión de claridad para prompts y compatibilidad con tipología

Revisión arquitectónica del 2026-11-24, actualizada con el alcance de entrega del solicitante: los prompts deben cubrir todas las opciones del listado hasta su punto de integración y garantizar tipología conectada a SCRUM-500. Se conservan dependencias explícitas de las APIs ejecutoras y de los módulos soportados; disponer de opciones implementadas no significa declarar ejecutables operaciones desconectadas. Los pendientes de fuentes y contratos deben cerrarse durante el diseño para el alcance incluido, no utilizarse para reducir la entrega a JWT. Las dos matrices solicitadas se conservan literalmente.

### Decisiones funcionales que deben trasladarse sin reabrirlas

| Decisión | Obligación para los prompts |
|---|---|
| Abrir documento sin permiso funcional | No agregar requisitos de propiedad, firma, estado o `pdf.view` para abrir; conservar la autenticación y resolución técnica existentes. |
| Las demás opciones requieren permisos | Cada acción restringida debe validar su permiso en backend. Consultar el historial de versiones también requiere autorización; su código/fuente aún no se han acreditado. |
| Contexto independiente de eliminación | Conservar el origen canónico aunque `CanDelete=false`; evaluar cada capacidad por separado. |
| Maestro general de reemplazo transversal | Autorizar propiedad ajena y no exigir permiso normal del módulo cuando el maestro general esté acreditado; conservar las demás condiciones de reemplazo. |
| Propiedad y auditoría en backend | Consultar propietario real y separar actor, propietario original y vía maestra utilizada; cubrir PDF completo y páginas anotadas. |
| Reutilizar tipología existente | Consumir SCRUM-500 con sus permisos, contrato y restricciones. El maestro de reemplazo no concede cambiar tipología. |

### Compatibilidad exacta con el PATCH de SCRUM-500

El contrato vigente de actualización es el [DTO y convertidor específico][S32], junto con [06-Contrato-HTTP][S22]. La API recibe exclusivamente `Contexto=WORKFLOW` o `Contexto=RADICACION`; rechaza propiedades ajenas. El listado y el catálogo GET tienen contratos diferentes: sus cuerpos o parámetros no se pueden copiar completos al PATCH.

| Dato de integración | Destino en el PATCH | Regla de compatibilidad |
|---|---|---|
| ID canónico de almacenamiento de la fila | `{idDocumento}` en la ruta | ID positivo del documento en el gabinete. No usar el RowId de presentación `doc-...`, el ID del inventario, la respuesta de correspondencia ni el documento del editor. |
| Contexto funcional acreditado WF/RA | `Contexto` | Adaptación explícita al contrato de escritura; no enviar `SourceModule` o `ResolutionSource` como propiedades del PATCH. |
| Gabinete canónico | `NombreGabinete` | Obligatorio; el backend lo contrasta con el contexto autorizado. |
| `IdTareaWorkflow` del listado | `IdTareaWf` | Obligatorio y positivo de 64 bits en Workflow; omitir en Radicación. No son el mismo nombre JSON. |
| `IdRutaWorkflow` del listado | `IdRutaWf` | Hint opcional de 32 bits positivo para Workflow; el backend resuelve y contrasta la ruta. Omitir en Radicación. |
| Radicado canónico | `Radicado` | Obligatorio en Radicación; opcional en Workflow, pero si se envía debe coincidir con la tarea. |
| Dirección del trámite RA | `Tipo` | Opcional `entrante`/`saliente`; omitir en Workflow. |
| Selección del catálogo público | `IdTipologiaDocumental` | Propiedad siempre presente. ID positivo de catálogo para asignar; null explícito para solicitar retirada condicionada. No usar ID de regla, cero, -1, string numérico ni omitir el campo. |
| Modo `GESTION_RESPUESTA` del listado | Sin campo equivalente vigente | No enviar `WorkflowAccessMode`: el PATCH actual lo rechaza. Su extensión es una propuesta dependiente, no una capacidad implementada. |
| Versión de respuesta del catálogo | Sin campo equivalente vigente | `VersionContrato` pertenece al GET; no enviarlo al PATCH. |
| Permiso, propietario y maestro | Ningún campo del cliente | El backend los acredita. No enviar claims, aliases, usuario, `EsPropietario` ni capacidades como autorización. |

El catálogo devuelve el identificador canónico de `tipo_doc_series.Id_Tipo_Doc_Series`; el ID `ID_TIPO_DOCUMENTAL_CHEQUEO` de la regla histórica no pertenece a ese contrato público. Con el GET V2, el consumidor debe mapear `tipologias[].id` al ID elegido del PATCH. Debe preservar la diferencia entre ausencia de selección UI, null de retirada y un ID positivo; consultar un catálogo no autoriza por sí solo actualizar.

Para integrar el selector, el prompt debe identificar la variante GET que ya consume el módulo y conservar sus parámetros. El [DTO del GET][S34] contiene campos como `IdTipoTramite`, `TipoPlantillaTramite`, `IdTareaWf`, `IdRutaWf` y `VersionContrato` que no corresponden todos al PATCH. Los estados `requiereTipologia`, `unico` y `obligatorio` ayudan a presentar el selector, pero la decisión definitiva de regla, unicidad y retirada permanece en la escritura.

En éxito, usar la [respuesta persistida de actualización][S33]: `data.IdDocumento`, `NombreGabinete`, `Contexto`, `IdRegistroProduccionDocumental`, `CambioAplicado` y `Clasificacion`. Actualizar o recargar la fila en el mismo contexto y recalcular capacidades. No construir nombres de tipología desde la selección enviada ni convertir el ID del inventario en ID de almacenamiento.

`CambioAplicado=false` con HTTP 200 es un resultado válido después de validar la operación y acreditar que no había cambios; no es un fallo ni exige auditoría funcional de cambio. La retirada conserva `Clasificacion.IdTipologiaDocumental` y `DescripcionTipologia` como null explícitos. El consumidor debe respetar el contrato PascalCase específico y conservar `Code`, `UserMessage` y `RequestId` en errores; no reintentar automáticamente un PATCH con resultado incierto.

Las pruebas de compatibilidad deben observar el JSON real: positivo/null/omisión, rechazo de campos ajenos, IDs canónicos, tipos/rangos, Contexto incompatible, 401/403, conflictos de firma/expediente/unicidad, no-op y recuperación pendiente. También deben acreditar que los nuevos permisos de reemplazo y su maestro no autorizan el PATCH de tipología.

### Gestión de Respuesta no está incorporada al contrato de escritura vigente

El listado `GESTION_RESPUESTA` exige módulo radicado en estado 1, tarea sin selección y asignación directa. El PATCH WF actual permite tareas seleccionadas o sin seleccionar, utiliza propietario efectivo y exige módulo 0 salvo actividad ENLASE. En consecuencia, un listado GR autorizado y un catálogo GET con estrategia GR no demuestran elegibilidad para el PATCH actual.

El [refinamiento 26 de SCRUM-500][S29] confirma que agregar `WorkflowAccessMode` al PATCH sigue siendo exploración para un ticket dependiente, sin implementación ni contrato nuevo aprobado. Esa propuesta conserva `Contexto=WORKFLOW` y `wf.documentos.cambiar-tipologia`; no propone conceder un permiso COR como sustituto del permiso WF ni cambiar el comportamiento WF/RA existente.

Los prompts de la API actual deben conservar ese límite. No solucionar un rechazo GR enviando `Contexto=RADICACION`, omitiendo referencias para forzar otro resolver, admitiendo estado 1 para cualquier WF o ignorando el convertidor. Para soportar plenamente GR se requiere el diseño y alcance dependiente; hasta entonces, cualquier acción que se anuncie debe acreditar compatibilidad con la política vigente y no prometer cobertura general de GR.

El evaluador de lectura de `CanChangeTypology` también está pendiente de implementación. No puede llamar al PATCH ni enviar una selección null ficticia para probar permiso: null significa retirada. Tampoco debe ejecutar el preparador completo de SQL/XML, que depende de la selección y de transacciones para mutar. La integración debe reutilizar las reglas comunes de elegibilidad sin cambiar la autoridad transaccional del PATCH.

### Distribución recomendada de prompts

| Bloque | Alcance concreto | Dependencia y límite |
|---|---|---|
| Permisos, políticas y contratos | Mapeos granulares por módulo, maestro general, metadata, fuente administrativa/JWT y contratos de todas las acciones | Cerrar fuentes de firma/historial y diferencias de eliminación antes de declarar preparados los recorridos incluidos. No inventar concesiones ni derivarlas del agregado GD. |
| Listado, capacidades y acciones backend | Contrato aditivo definitivo, contexto independiente de borrado, evaluación de lectura por acción, motivos, preparación y despacho hacia adaptadores | Reutilizar Dynamic UI y consulta; mantener CONSULTA sin mutaciones. Diferenciar permiso, elegibilidad, preparación y disponibilidad de integración. |
| Todas las opciones en React | Menús, eventos, confirmaciones, selector de archivo, vista y selección de versiones, estados de carga/error y refresco por contexto | Implementar consumidores tipados y adaptadores probados. No dejar handlers vacíos, decisiones de propietario en frontend ni botones como única entrega. |
| Integración de tipología vigente | Adaptador listado/GET/PATCH, selector y refresco de clasificación, consumo de permisos WF/RA y evaluación de lectura | Reutilizar SCRUM-500 sin duplicar endpoint, escritor o recuperación. Fijar commits/worktree y acreditar sus dependencias. |
| Preparación para conectar las demás APIs | Contratos/adaptadores y pruebas de cada flujo con dobles controlados, incluido reemplazo normal y maestro general | La conexión posterior debe limitarse al adaptador/transporte y pruebas reales. No diferir decisiones de permisos o creación de componentes. No simular persistencia en producción. |
| Extensión de tipología para GR | Diseño candidato del documento 26 y pruebas propias de modo/estado/asignación | Ticket dependiente; no atribuirlo a la API actual ni alterar las tareas o aceptación histórica de SCRUM-500. |
| APIs ejecutoras específicas y resolvers adicionales | Ejecución de firma, historial, reemplazo, restauración/eliminación, consistencia física y auditoría, o soporte de contextos nuevos donde falte | Dependencias con implementación y evidencias propias. Conectar recorridos verificados; no confundir la preparación completa del listado con certificación de esas APIs. |

Antes de entregar un prompt de implementación deben quedar fijados su SCRUM, repositorios/rutas, checkout real de React, commits base, operaciones incluidas y excluidas, JSON de capacidades y matriz de pruebas. No hace falta reabrir las decisiones funcionales ya confirmadas; sí resolver los puntos expresamente marcados Pendiente para el bloque que vaya a ejecutarse.

Los prompts históricos de esta carpeta son antecedentes de sus cambios. No deben reutilizarse sin reconciliarlos: uno describe crear una API que ya existe y conserva restricciones antiguas sobre la fuente Radicación para DELETE; otro propone acceso de tareas de grupo diferente del comportamiento observado. Los nuevos prompts deben citar esta revisión, las decisiones vigentes y el código de sus commits, manteniendo trazabilidad histórica sin restaurar instrucciones obsoletas.

Esta revisión comprueba compatibilidad documental y de fuentes inspeccionadas. No ejecuta PATCH, pruebas HTTP ni mutaciones. Un PASS textual de prompt-review no acredita la compatibilidad runtime: la aceptación posterior requiere pruebas serializadas y evidencia vigente ERR/LEG/DOC por el alcance concreto.

## Secuencia de implementación recomendada

1. Cerrar el alcance módulo/acción, fuentes de permisos, maestros y diferencias de políticas; definir contratos y puntos de integración. Reutilizar el esquema acreditado y corregir metadata sin renombrar el histórico.
2. Proteger el contexto canónico del listado, incluida H01, y separar contexto de capacidades. Mantener apertura sin permiso funcional y las políticas propias DocuArchi.
3. Implementar emisión JWT y evaluación backend de todas las acciones incluidas, con propiedad y excepciones resueltas por servidor. Conservar compatibilidad de consumidores y distinguir integración pendiente de denegación.
4. Implementar preparación/despacho, adaptadores y todas las opciones del consumidor, con sus confirmaciones, formularios, selección de versiones y estados de respuesta. No depender de escritores o APIs futuras para declarar construido un botón vacío.
5. Conectar y probar el recorrido real listado/GET/PATCH de tipología con SCRUM-500. Conservar la autorización transaccional y la integridad de tarea/documento después del cambio.
6. Verificar cada otra opción de extremo a extremo hasta el punto de integración con dobles de contrato. Reutilizar conexiones existentes verificadas; para las demás dejar únicamente el adaptador de la API ejecutora y sus pruebas reales como integración posterior. Resolver H03 en la API de reemplazo antes de habilitar su ejecución real.
7. Registrar evidencia propia de contrato, permisos/capacidades, flujos, compatibilidad, errores y preparación para integración. Diferenciar explícitamente lo probado con API real, lo probado con doble y lo aún no conectado antes de publicar.

Pruebas de aceptación mínimas: usuario autenticado sin permiso; permiso exclusivo de otro módulo; acceso a documento ajeno; manipulación de ENLASE; maestro con restricción no exceptuable; documento firmado; expediente no disponible; cambio de estado entre listado y ejecución; versionamiento deshabilitado; consulta sin mutaciones; operación no implementada; y regresión de SCRUM-500. La matriz funcional debe observar respuesta HTTP serializada y efectos SQL/archivo cuando correspondan, no solo una lista de campos o una compilación.

## Normas y límites de la consolidación

Las futuras implementaciones y traspasos a repos hermanos deben enlazar explícitamente [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01 a LEG-08](../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01 a DOC-08](../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), además de [OPSXJ_BACKEND_RULES](../../../../openspec/context/OPSXJ_BACKEND_RULES.md). No se heredan automáticamente las instrucciones del coordinador en los repos hermanos.

El cambio de capacidades modifica contratos API: debe identificar consumidores y puntos de pérdida de causa, conservar compatibilidad y acreditar sanitización, correlación, propagación y diagnóstico en Production. La evidencia aplicable debe registrarse en `architecture-review.json.apiErrorReview`. Métodos C# nuevos o modificados requieren nombres descriptivos en español, XML y revisión semántica vigente por miembro. El cierre documental contrasta inventario, firmas, casos y diagramas con fuentes vigentes y preserva evidencia local, sin tareas nuevas de CI.

Esta consolidación es documentación de exploración, no aprobación de implementación, despliegue ni publicación. No se ejecutaron pruebas funcionales ni consultas de negocio para crearla. Los enlaces a repos hermanos, al worktree y a evidencia local dependen del workspace y deben reconciliarse con los commits definitivos al implementar. Se conserva por separado la documentación previa y no se cambia el estado de SCRUM-500.

## Fuentes locales

| Referencia | Fuente principal |
|---|---|
| S01 | [Menú documental antiguo][S01] |
| S02 | [Servicio del listado de consulta y acciones][S02] |
| S03 | [Servicio del listado operacional][S03] |
| S04 | [Controller de eliminación documental][S04] |
| S05 | [Servicio de visualización][S05] |
| S06 | [Controller de reemplazo PDF][S06] |
| S07 | [Controller de actualización de tipología en worktree][S07] |
| S08 | [Resolución de contexto documental][S08] |
| S09 | [Autorización de actualización de tipología][S09] |
| S10 | [Preparación transaccional de tipología][S10] |
| S11 | [Repositorio de contexto autorizado de tipología][S11] |
| S12 | [Perfil de Gestión Documental y flags por módulo][S12] |
| S13 | [Construcción de claims GD][S13] |
| S14 | [Construcción de claims Workflow][S14] |
| S15 | [Webservice antiguo de firma digital][S15] |
| S16 | [Repositorio de listado y filtros][S16] |
| S17 | [Metadata de permisos Workflow][S17] |
| S18 | [Metadata de permisos Gestión Documental][S18] |
| S19 | [Constructor de solicitud React de documentos][S19] |
| S20 | [Aislamiento de API SCRUM-500][S20] |
| S21 | [Guía operacional SCRUM-405][S21] |
| S22 | [Contrato HTTP de tipología SCRUM-500][S22] |
| S23 | [Integración HTTP de tipología SCRUM-500][S23] |
| S24 | [Arquitectura histórica del listado SCRUM-205][S24] |
| S25 | [Checkpoint de rechazo de retirada obligatoria][S25] |
| S26 | [Resultado previo de pruebas de tipología][S26] |
| S27 | [Autorización histórica de reemplazo y maestros][S27] |
| S28 | [Persistencia de auditoría documental][S28] |
| S29 | [Propuesta dependiente de Gestión de Respuesta para tipología][S29] |
| S30 | [Mapper React con contexto y endpoint operacional][S30] |
| S31 | [Servicio React con ruta de consulta y operacional][S31] |
| S32 | [Request y convertidor del PATCH de tipología][S32] |
| S33 | [Respuesta del PATCH de tipología][S33] |
| S34 | [Request del catálogo GET de tipologías][S34] |
| S35 | [Composición de permisos al iniciar Gestor][S35] |
| S36 | [Composición de permisos al iniciar Workflow][S36] |
| S37 | [Orquestador de claims de permisos][S37] |
| S38 | [Serialización y validación de JWT][S38] |
| S39 | [Lectura de la tabla de permisos Workflow][S39] |
| S40 | [Lectura de la tabla de perfil Radicación][S40] |
| S41 | [Lectura de la tabla de perfil Gestión][S41] |
| S42 | [Columnas de tipología del cambio SCRUM-500][S42] |
| S43 | [Asignación de permisos de tipología al iniciar sesión][S43] |
| S44 | [Consulta de tablas RBAC administrativas][S44] |
| S45 | [Filtro de emisión de claims administrativos][S45] |
| S46 | [Consulta real de metadatos de perfiles DA/WF][S46] |
| S47 | [Consulta real de firma y permisos por usuario/gabinete][S47] |
| S48 | [Consulta real de permisos por grupo/gabinete][S48] |
| S49 | [Contraste reproducible de esquema y matriz][S49] |
| S50 | [Resolución moderna de permisos de eliminación por gabinete][S50] |
| S51 | [Consulta legada de permisos por usuario/gabinete][S51] |
| S52 | [Revisión de eliminación Workflow en el legado][S52] |
| S53 | [Ejecutor legado de eliminación documental][S53] |
| S54 | [Servicios legados de eliminación Workflow][S54] |
| S55 | [Lectura legada del perfil de permisos Workflow][S55] |
| S56 | [Carga legada de permisos en sesión Workflow][S56] |
| S57 | [Wrapper legado WF y consulta del propietario del archivo][S57] |
| S58 | [Regla moderna de propiedad en eliminación][S58] |
| S59 | [Regla moderna de integridad de relación Workflow][S59] |
| S60 | [Normalización de Radicación en eliminación documental][S60] |
| S61 | [Restricción de inventario con radicado][S61] |
| S62 | [Política moderna de excepciones de eliminación][S62] |
| S63 | [Consumidor legado de eliminación en Radicación Simplificada][S63] |
| S64 | [Contraste estático de propiedad en eliminación Radicación][S64] |
| S65 | [Contrato Dynamic UI de tablas y acciones][S65] |
| S66 | [Adaptación React de las acciones del listado][S66] |

[S01]: ../../../../../../js/java_general/GredviewControl.js
[S02]: ../../../../../MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs
[S03]: ../../../../../MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs
[S04]: ../../../../../DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs
[S05]: ../../../../../MiApp.Services/Service/GestorDocumental/Documentos/VisualizacionDocumento/IVisualizacionDocumentoService.cs
[S06]: ../../../../../DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs
[S07]: ../../../../../.tmp/opsxj/scrum-50-docuarch-scrum-500-pr/Controllers/GestorDocumental/TipologiasDocumentales/Actualizacion/WorkflowRadicacion/ActualizarTipologiaWorkflowRadicacionController.cs
[S08]: ../../../../../MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs
[S09]: ../../../../../MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/Actualizacion/AutorizacionActualizacionTipologiaService.cs
[S10]: ../../../../../MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/Actualizacion/PreparadorTransaccionalTipologia.cs
[S11]: ../../../../../MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/ContextoActualizacionTipologiaRepository.cs
[S12]: ../../../../../MiApp.Models/Models/GestorDocumental/usuario/RemitDestInternoPerfilProduccion.cs
[S13]: ../../../../../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/GestionDocumentalClaimsBuilder.cs
[S14]: ../../../../../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/WorkflowClaimsBuilder.cs
[S15]: ../../../../../../webservice/WebServiceFirmaDigital.asmx.vb
[S16]: ../../../../../MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs
[S17]: ../../../../../MiApp.Services/Service/Seguridad/Autorizacion/Metadata/WF/WorkflowPermissionMetadata.cs
[S18]: ../../../../../MiApp.Services/Service/Seguridad/Autorizacion/Metadata/GD/GestionDocumentalPermissionMetadata.cs
[S19]: ../../../../../../DocuArchiCore.react/src/modules/documentalWorkbench/dataSources/listaDocumentosRadicados.dataSource.ts
[S20]: ../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/Evidencias/125-aislamiento-api-http.json
[S21]: ../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/06-Documento-Tecnico-Frontend.md
[S22]: ../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md
[S23]: ../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/13-Integracion-HTTP-Y-E2E.md
[S24]: ../../../GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-205-Arquitectura.md
[S25]: ../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/Evidencias/229-checkpoint-e2e-real-retirada-prohibida.json
[S26]: ../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/Evidencias/150-http-compilacion-pruebas.txt
[S27]: ../../../../../../Gestion/Class_ra_ver_version_documento.vb
[S28]: ../../../../../MiApp.Repository/Repositorio/GestorDocumental/Common/Audit/ILogDocuarchiRepository.cs
[S29]: ../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/26-Refinamiento-Propuesto-Gestion-Respuesta-Workflow.md
[S30]: ../../../../../../../React/DocuArchiCore.react/src/modules/documentalWorkbench/adapters/listaDocumentosQueryPlan.mapper.ts
[S31]: ../../../../../../../React/DocuArchiCore.react/src/modules/documentalWorkbench/services/listaDocumentosRadicados.service.ts
[S32]: ../../../../../MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion/ActualizarTipologiaWorkflowRadicacionRequestDto.cs
[S33]: ../../../../../MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion/ActualizarTipologiaDocumentalResponseDto.cs
[S34]: ../../../../../MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRequest.cs
[S35]: ../../../../../MiApp.Services/Service/GestorDocumental/Inicio/InicioModuloGestorL.cs
[S36]: ../../../../../MiApp.Services/Service/Workflow/Inicio/IncioModuloWorkflowL.cs
[S37]: ../../../../../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/PermissionClaimsOrchestrator.cs
[S38]: ../../../../../MiApp.Services/Service/Autenticacion/TokenService.cs
[S39]: ../../../../../MiApp.Repository/Repositorio/Workflow/usuario/PermisosUsuarioWorkflowR.cs
[S40]: ../../../../../MiApp.Repository/Repositorio/Radicador/Usuario/PerfilarUsuarioRadicadorR.cs
[S41]: ../../../../../MiApp.Repository/Repositorio/GestorDocumental/usuario/RemitDestInternoPerfilProduccionR.cs
[S42]: ../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/Sql/01-agregar-permisos-tipologia-mysql51.sql
[S43]: ../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/12-Asignacion-Permisos-Inicio-Sesion.md
[S44]: ../../../../../MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs
[S45]: ../../../../../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/AdministracionClaimsProvider.cs
[S46]: Evidencias/2026-11-24-esquema-real-permisos.json
[S47]: Evidencias/2026-11-24-esquema-real-firma-gabinete.json
[S48]: Evidencias/2026-11-24-esquema-real-permisos-grupo.json
[S49]: Evidencias/2026-11-24-contraste-esquema-matriz-permisos.json
[S50]: ../../../../../MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs
[S51]: ../../../../../../Docuarchi/Class_permisos_usuarios_gabinetes.vb
[S52]: Evidencias/2026-11-24-eliminacion-documental-workflow-legado.json
[S53]: ../../../../../../Docuarchi/ClassEliminarDocListResult.vb
[S54]: ../../../../../../webservice/WebServiceDocuarchi.asmx.vb
[S55]: ../../../../../../workflow/Class_permisos_usuarios_workflow.vb
[S56]: ../../../../../../workflow/InicioWorkflow.vb
[S57]: ../../../../../../Docuarchi/ClassDaGabinete.vb
[S58]: ../../../../../MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteOwnershipRule.cs
[S59]: ../../../../../MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteWorkflowStateRule.cs
[S60]: ../../../../../MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs
[S61]: ../../../../../MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteRadicadoInventarioRule.cs
[S62]: ../../../../../MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeleteOverridePolicy.cs
[S63]: ../../../../../../js/RadicadorSimplificado/Web_form_radicacion_simpilificada.js
[S64]: Evidencias/2026-11-24-eliminacion-documental-radicacion-propiedad.json
[S65]: ../../../../../MiApp.DTOs/DTOs/UI/MuiTable/DynamicUiTableDtos.cs
[S66]: ../../../../../../../React/DocuArchiCore.react/src/modules/documentalWorkbench/adapters/listaDocumentosTable.mapper.ts
