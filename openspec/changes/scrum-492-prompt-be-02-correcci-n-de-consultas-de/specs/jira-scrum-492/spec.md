## Purpose

Corregir Consulta Previa para consultar la fuente documental acreditada de cada plantilla, preservar contratos/causas y aceptar su integración con evidencia real y datos conservados.

## ADDED Requirements

### Requirement: RQ-13 Campos de selección configurados y compatibles
El sistema MUST publicar GRUPOSOCIAL como tipoPoblacion y MEDIORECEPCION como tipoRecepcion cuando sean campos visibles de selección acreditados. MUST utilizar Control=select, Operador=equals y Opciones Value/Label del catálogo existente por alias, plantilla y campo. Value MUST ser un ID positivo del catálogo como string y Label su descripción. MUST admitir el filtro de la opción y sus representaciones históricas inequívocas ID/texto sin reparar datos, conservando whitelist, parametrización, filas/COUNT equivalentes y ERR-01..08.

#### Scenario: Opciones acreditadas sin duplicados semánticos
- **WHEN** un campo visible de selección acreditado tiene opciones del catálogo de su plantilla y campo
- **THEN** la estructura publica su canónico correcto, select, equals y una opción por descripción recortada comparada sin distinguir mayúsculas; IDs repetidos para esa descripción quedan como equivalencias internas y el menor es Value

#### Scenario: Filtro de una opción con históricos ID y texto
- **WHEN** se aplica equals con el Value publicado o una representación histórica que identifica inequívocamente esa opción
- **THEN** filas y COUNT consideran sus strings acreditados de ID/texto con parámetros, sin conversiones numéricas indiscriminadas ni mezcla de opciones de otra plantilla/campo

#### Scenario: Valores vacíos y no acreditados
- **WHEN** la selección está vacía o se envía un valor sin correspondencia o un operador no admitido
- **THEN** el vacío no agrega predicado y los otros casos producen validación existente sin ejecutar la lectura documental

#### Scenario: Configuración ambigua o catálogo fallido
- **WHEN** un ID o token ID/texto identifica opciones distintas o la dependencia del catálogo falla
- **THEN** se conserva un fallo técnico seguro con causa disponible o motivo controlado; no se elige una coincidencia arbitraria ni se devuelve éxito vacío

#### Scenario: Catálogo vacío y comportamiento ajeno
- **WHEN** la lectura correcta no contiene opciones o se procesa un campo ajeno a las dos selecciones acreditadas
- **THEN** un catálogo vacío permanece vacío sin opciones inventadas y los controles/políticas de texto, fecha y autocomplete ajenos conservan su comportamiento

#### Scenario: Aceptación real de los desplegables
- **WHEN** se prepara aceptación de la corrección de población y recepción
- **THEN** se conservan pruebas reales por campo y combinadas con SQL independiente y datos preservados, la implementación React se descarta del alcance de SCRUM-492 por instrucción expresa del usuario y se entrega el prompt FE-06 separado; su E2E de navegador pertenece a ese trabajo futuro y no se declara aprobada; los fallos previos y datos/casos backend no disponibles no se presentan como aprobados

### Requirement: RQ-01 Contratos de Consulta Previa conservados
El sistema MUST conservar rutas, verbos, parámetros, autorización y contratos públicos de query, detalle y autocomplete de campos. La API MUST conservar AppResponses, sus nombres JSON efectivos y las respuestas de validación/autenticación existentes; no crear una segunda API de detalle.

#### Scenario: Contratos existentes
- **WHEN** se invocan las tres operaciones con solicitudes válidas y contexto autenticado
- **THEN** las respuestas mantienen la estructura AppTable, el detalle vertical PascalCase y las sugerencias configuradas, sin campos físicos nuevos en el request

#### Scenario: Autenticación y claims
- **WHEN** falta JWT o los claims requeridos son inválidos
- **THEN** se conservan respectivamente 401 o los errores de claims catalogados/400 antes de consultar documentos

### Requirement: RQ-02 Tabla por plantilla y dirección acreditada
La consulta MUST usar exclusivamente la tabla configurada y acreditada para la plantilla explícita en el contexto autenticado. La dirección MUST provenir de configuración documental y concordar con el tipo solicitado; modalidad y clasificación interna/externa MUST NOT sustituirla. Las plantillas históricas inactivas válidas MUST conservar su fuente.

#### Scenario: Tabla diferente
- **WHEN** la plantilla configura una tabla documental permitida distinta de rad_gestion
- **THEN** query, detalle y valores distintos consultan esa fuente sin fallback a rad_gestion ni a la plantilla predeterminada

#### Scenario: Tabla propia por configuración
- **WHEN** se consulta una plantilla válida con su propia tabla documental configurada
- **THEN** se utiliza esa tabla y se conserva el filtro parametrizado por ID de plantilla, sin seleccionar la tabla de otra configuración

Aclaración del usuario: cada configuración tiene su propia tabla. La E2E hipotética de dos plantillas compartiendo tabla no aplica a SCRUM-492; no se registra como ejecutada ni aprobada y no requiere crear esa configuración.

#### Scenario: Modalidades de una dirección
- **WHEN** existen Nuevo, Anexo y Relacionado de la misma dirección acreditada
- **THEN** una modalidad válida no queda excluida por equipararla a entrante o saliente

#### Scenario: Histórico inactivo
- **WHEN** el documento pertenece a una plantilla inactiva con configuración histórica válida
- **THEN** se conserva su identidad y tabla sin sustituirlas por la selección operativa vigente

### Requirement: RQ-03 Listado y total coherentes
Resultados y COUNT MUST usar la misma tabla, plantilla, búsqueda, filtros y alcance acreditados. La API MUST conservar whitelist, filtros parametrizados, sort y paginación. Una columna inexistente o incompatible MUST producir fallo controlado en lugar de datos silenciosamente vacíos.

#### Scenario: Filtros y paginación
- **WHEN** se consulta una tabla válida con búsqueda/filtros y paginación
- **THEN** las filas cumplen el mismo predicado del total y sólo el listado recibe limit/offset/sort

#### Scenario: Sin coincidencias
- **WHEN** la consulta válida no encuentra documentos
- **THEN** se mantiene éxito con filas vacías y total cero, conservando columnas y acciones del contrato

#### Scenario: Esquema incompatible
- **WHEN** una proyección o filtro autorizado requiere una columna que no existe en la tabla real
- **THEN** la operación devuelve error técnico seguro y no declara éxito ni omite el error como valor nulo

#### Scenario: Campo fijo no aplicable a la dirección
- **WHEN** la configuración acredita dirección saliente y el cargo de destinatario no es un campo fijo aplicable
- **THEN** la estructura no publica ese fijo como consultable ni sustituye su columna por la de cargo del remitente; los campos dinámicos configurados conservan su visibilidad y validación de esquema

### Requirement: RQ-04 Detalle con identidad persistida contrastada
El detalle MUST contrastar consecutivo completo, plantilla, ID documental y tabla persistidos antes de proyectar la fila. MUST funcionar sin un query previo y conservar campos visibles/consultables, orden y destacados reales. Una referencia ausente MUST distinguirse de una identidad contradictoria o un fallo técnico.

#### Scenario: Detalle directo
- **WHEN** se solicita un consecutivo existente de la plantilla y dirección compatibles sin consultar antes el listado
- **THEN** el detalle devuelve la fila acreditada y sus campos visibles desde su tabla real

#### Scenario: Ausencia y referencia ajena
- **WHEN** el documento no existe o no pertenece a la plantilla/dirección solicitadas
- **THEN** se retorna DetalleNotFound/404 y no se reutiliza otra identidad

#### Scenario: Referencia contradictoria
- **WHEN** el índice es ambiguo/huérfano o contradice configuración o documento
- **THEN** se rechaza con fallo de identidad seguro, diferente técnicamente de ausencia y sin reparar datos

### Requirement: RQ-05 Autocomplete de campos compatible con su configuración
El autocomplete MUST mantener catálogo/estrategia, visibilidad, autorización de columna, límites, texto y contexto propios del campo. MUST consultar valores distintos en la fuente acreditada y conservar Items/Value/Label/HasMore; no convertirlo en autocomplete nuevo de radicados ni consultar índice documental por cada sugerencia.

#### Scenario: Sugerencia reutilizable
- **WHEN** un campo configurado obtiene coincidencias de la plantilla
- **THEN** los valores ordenados y sin duplicados pueden usarse como filtro de query con el mismo alcance

#### Scenario: Campo no habilitado
- **WHEN** el campo no está visible/autorizado o no dispone de estrategia habilitada
- **THEN** se conserva su rechazo funcional y no se ejecuta consulta documental

#### Scenario: Límite y vacío
- **WHEN** la solicitud válida contiene un límite permitido y tiene más coincidencias o ninguna
- **THEN** se conservan límite+1/HasMore sin COUNT y el contrato de vacío exitoso

### Requirement: RQ-06 Aislamiento y entradas seguras
El sistema MUST obtener alias/actor de autenticación y validar ID/tabla/identidad sin permitir SQL o identificadores físicos del cliente. MUST parametrizar valores, verificar rangos antes de conversiones y propagar cancelación según soporte real de las dependencias. Estas operaciones MUST conservar su naturaleza de lectura.

#### Scenario: Intento de cambiar fuente
- **WHEN** el cliente agrega alias, nombre de tabla, columna o SQL
- **THEN** esos valores no cambian el contexto autenticado ni el plan permitido de consulta

#### Scenario: Conversión fuera de rango
- **WHEN** un ID o actor no puede representarse en el contrato interno del resolvedor
- **THEN** la operación devuelve validación/claims catalogados sin overflow ni conversión silenciosa

#### Scenario: Cancelación y preservación
- **WHEN** se cancela la solicitud entre etapas de lectura
- **THEN** no se inicia la siguiente etapa y no se modifican documentos ni configuración; no se promete interrupción de SQL sin soporte de token

### Requirement: RQ-07 Diagnóstico seguro con compatibilidad de errores
Aplicar ERR-01..08. La API MUST separar Code y UserMessage funcionales, significado estable de message y diagnóstico seguro Stage/Operation/TechnicalCode/TechnicalDetail correlacionado por RequestId, disponible también en Production. MUST preservar causa interna disponible y secundarios, distinguir causa desconocida/no disponible y sanitizar antes de truncar sin publicar SQL, secretos, rutas, stack traces o contenido documental, tampoco en logs.

#### Scenario: Fallo técnico observable
- **WHEN** el proveedor o resolvedor falla con causa conocida, desconocida o sin excepción
- **THEN** la respuesta conserva código/HTTP de la operación y muestra diagnóstico controlado y correlación observable sin causa cruda

#### Scenario: Error de estructura no degradado
- **WHEN** autocomplete recibe un fallo técnico de su dependencia de estructura
- **THEN** lo propaga como fallo técnico/500 con causa preservada y no como campo no permitido/400; un campo realmente no permitido conserva 400

#### Scenario: Fallo secundario
- **WHEN** ocurre un fallo adicional de limpieza o logging cuando ese recorrido lo contempla
- **THEN** se conserva la causa principal, el secundario permanece interno y no se exponen datos sensibles

#### Scenario: Regresión de errores existentes
- **WHEN** se repiten validaciones y fallos catalogados del baseline
- **THEN** se conservan Code/UserMessage, significado de message, HTTP y comportamiento del consumidor salvo la corrección técnica expresamente descrita y probada

### Requirement: RQ-08 Compatibilidad de consumidores y límites
La adopción MUST conservar el detalle PascalCase como lista de campos y los contratos usados por React y copia. MUST permitir recuperar detalle desde otra tabla sin query previo para una dirección compatible. MUST conservar el límite público de 60 caracteres mientras no se apruebe y pruebe una ampliación fundada en datos reales; nunca truncar identidades ni dejar sin resolver una discrepancia de longitud observada antes de aceptar.

#### Scenario: Contrato efectivo
- **WHEN** se inspecciona la respuesta serializada del detalle
- **THEN** Campos es una lista PascalCase y sus propiedades públicas conservan nombre/tipo, sin volverla diccionario para compensar el mapper previo

#### Scenario: Acceso desde copiar
- **WHEN** CopiarDatosAsync solicita detalle origen de otra tabla con dirección compatible sin query anterior
- **THEN** recupera la identidad correcta; la prueba no declara resueltas referencias especiales ni copia entre direcciones fuera del alcance

#### Scenario: Bordes de longitud
- **WHEN** se prueban consecutivos de longitud 60 y 61 o se detectan identidades reales que exceden el límite
- **THEN** se conserva la validación actual sin truncar; si aparece discrepancia real, se diseña y prueba su solución antes de aprobar la integración

### Requirement: RQ-09 Aceptación con E2E real y datos preservados
SCRUM-492 MUST incluir E2E de las operaciones adoptadas con API completa, autenticación real y MySQL local autorizado, sin Docker ni mocks/TestServer como sustituto. MUST conservar evidencia sanitizada revisable con entorno/comandos/commits/resultados y contraste SQL independiente; corregir supuestos incorrectos del descubrimiento de datos en runners existentes. Las pruebas MUST conservar documentos y configuración ajenos.

#### Scenario: Matriz real ejecutada
- **WHEN** se ejecutan query/COUNT, detalle y autocomplete con escenarios acreditados de tablas/modalidades/dirección del alcance
- **THEN** las respuestas coinciden con contraste SQL independiente y se conserva evidencia real por prueba y estado documental antes/después

#### Scenario: Escenario no disponible
- **WHEN** falta un escenario obligatorio, autenticación, datos o evidencia real
- **THEN** el caso permanece pendiente o bloqueado y el SCRUM no se declara aprobado/cerrado por inventario, dry-run o pruebas controladas

#### Scenario: Evidencia segura
- **WHEN** se generan reportes para revisión
- **THEN** no contienen JWT, credenciales, conexión, datos personales ni dumps; identifican lo observado y distinguen casos reales de fallos controlados

### Requirement: RQ-10 Legibilidad y documentación vigente por SCRUM
El cambio MUST aplicar LEG-01..08 a miembros C# afectados con nombres españoles descriptivos, XML real y revisión semántica/hash, justificando excepciones de compatibilidad por miembro. MUST mantener documentación propia de SCRUM-492 enlazada a antecedentes y validar DOC-01..08 localmente contra código, firmas, inventario, casos y cuatro diagramas, sin añadir jobs CI ni atribuir fidelidad funcional por estructura.

#### Scenario: Revisión vigente
- **WHEN** se prepara publicación de la implementación
- **THEN** la evidencia LEG/DOC corresponde a las fuentes actuales y no contiene pendientes presentados como PASS

#### Scenario: Antecedentes separados
- **WHEN** se documenta el cambio sobre Consulta Previa
- **THEN** la carpeta propia distingue contratos/pruebas/evidencia de SCRUM-492 y conserva las referencias históricas de SCRUM-491/352/406

### Requirement: RQ-11 Composición y responsabilidades existentes
El cambio MUST conservar separación entre frontera HTTP, orquestación y persistencia, reutilizar composición modular y contratos existentes y trasladar explícitamente AGENTS/LEG/ERR/DOC a repos hermanos. MUST verificar composición real sin registros individuales nuevos en Program.cs ni cambios a la política JSON global.

#### Scenario: Composición validada
- **WHEN** se construyen los servicios del módulo con la composición real
- **THEN** se resuelven sus dependencias y el controller continúa delegando sin SQL ni acceso directo al repositorio

#### Scenario: Traspaso verificable
- **WHEN** se implementa en un repo hermano
- **THEN** su traspaso identifica normas, contratos/rutas, base y evidencias propias pendientes sin asumir herencia de AGENTS

### Requirement: RQ-12 Unidad integrada y entrega verificable
La implementación MUST fijar su propia unidad de snapshots/manifiesto y revisión vigente, demostrar compatibilidad de la secuencia y obtener CI aprobado antes de merge. MUST verificar checkpoint development antes del host gestionado y final delivery/archivo remoto antes de Jira Finalizado. La exclusión de E2E de SCRUM-491 MUST NOT heredarse; cualquier ventana pública autorizada MUST terminar con restauración privada verificada.

#### Scenario: Publicación verificable
- **WHEN** se publican PRs de implementación
- **THEN** los SHA y la revisión corresponden al código probado, sin PRs vacíos ni fallback a otro manifiesto, con medición de publicación real

#### Scenario: Cierre completo
- **WHEN** se solicita cerrar el SCRUM
- **THEN** todos los merges/checks, E2E real, entrega final y archivo remoto están verificados y los repositorios vuelven a privados tras la ventana autorizada

## Exclusión de aceptación autorizada por el usuario

El subcaso E2E de documento existente en plantilla inactiva se excluye expresamente del cierre de SCRUM-492. Se conserva como no ejecutado, sin PASS. La regla operativa comunicada por el usuario contempla una plantilla activa entrante y una saliente; la búsqueda de seis bases locales no encontró un histórico inactivo válido. Esto no elimina el comportamiento compatible de lectura histórica de RQ-02/RQ-04/RQ-08 ni su cobertura controlada. Las E2E reales del alcance operativo permanecen obligatorias y acreditadas por las plantillas 67 y 69. Evidencia: Docs492/Evidencias/exclusion-historico-inactivo.json.
