## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-503.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-503

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Legibilidad de metodos afectados
Los metodos C# nuevos o modificados MUST cumplir LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol, XML util y revision semantica con evidencia vigente; incluir la norma en traspasos a repos hermanos.

#### Scenario: Validacion previa a publicacion
- **WHEN** se revisa la implementacion para publicar
- **THEN** se valida codigo afectado y codeReadabilityReview por miembro/hash, sin aprobar significado solo por etiquetas XML ni renombrar codigo historico intacto

### Requirement: Validacion documental local al cierre
El cierre MUST aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md contra codigo, diagramas requeridos, inventario y casos de uso existentes, conservando CI sin tareas nuevas.

#### Scenario: Documentacion incompleta antes de publicar
- **WHEN** falta un diagrama, simbolo, firma, inventario o evidencia local vigente
- **THEN** corregir la documentacion y ejecutar el control local antes de publicar; no declarar fidelidad completa solo por correspondencia estructural

### Requirement: RQ-01 Aislamiento del radicado autorizado
El listado MUST conservar el predicado canónico de relación acreditado por servidor sin permitir que StructuredFilters lo reemplace, incluidos casing y aliases realmente admitidos. Filas y total MUST utilizar el mismo contexto en Consulta y Operacional, conservando DapperCrudEngine/QueryOptions y documentsOnly.

#### Scenario: Filtro intenta consultar otro radicado del mismo gabinete
- **WHEN** un cliente proporciona un filtro de relación distinto del radicado autorizado
- **THEN** ninguna fila ni el total pueden corresponder al otro radicado y la prueba de integración debe observarlo mediante SQL aislado real

### Requirement: RQ-02 Contexto independiente de capacidades
Cada fila autorizada MUST conservar identidad de almacenamiento, gabinete, radicado y referencias aplicables de tarea/ruta/origen, independientemente de CanDelete. RowId visual, inventario, versión y documento de editor MUST NOT sustituir el ID canónico de almacenamiento.

#### Scenario: Borrado denegado con tipología autorizada
- **WHEN** una fila Workflow tiene CanDelete=false y autorización independiente de tipología
- **THEN** Values.SOURCE_MODULE y Meta.SourceModule mantienen origen coherente y la evaluación de tipología no depende del borrado

#### Scenario: Metadata de contexto ampliada
- **WHEN** un consumidor solicita DocumentActionsVersion=2 y recibe una fila autorizada no eliminable
- **THEN** Meta.DocumentContext conserva las referencias canónicas aplicables y Meta.DocumentActions se calcula sin usar CanDelete como autorización de las otras acciones

### Requirement: RQ-03 Estructura completa por acción autorizada
El backend MUST reutilizar Dynamic UI y devolver la estructura de cada opción autorizada con su identificación, presentación, contexto, confirmación, preparación e integración. Autorización, elegibilidad y disponibilidad MUST ser decisiones separadas. Un fallo técnico MUST NOT representarse como permiso concedido ni denegación funcional acreditada.

#### Scenario: Reemplazo autorizado sin API ejecutora conectada
- **WHEN** el actor acredita la vía de reemplazo aplicable pero su ejecutor todavía no está integrado
- **THEN** la respuesta conserva el descriptor y los datos para preparar el flujo, comunica integración pendiente y no simula éxito ni ejecución

#### Scenario: Capacidades v2 de filas distintas
- **WHEN** la tabla contiene filas con concesiones o restricciones diferentes
- **THEN** DocumentActions identifica cambiar_tipologia, firmar_documento, ver_versiones, reemplazar_documento, restaurar_version y eliminar_version mediante Authorized, Eligibility, IntegrationStatus, CanPrepare, CanExecute y ReasonCode; la presencia de un descriptor de tabla no concede la acción a otra fila

#### Scenario: Fuente técnica no disponible
- **WHEN** la evaluación técnica de una acción no puede concluir
- **THEN** Authorized=null, Eligibility=unavailable, CanPrepare=false y CanExecute=false comunican indisponibilidad con motivo seguro; no se convierte el fallo en autorización ni se ejecuta una escritura

### Requirement: RQ-04 Compatibilidad de configuración y solo filas
El contrato MUST conservar los modos IncludeConfig=true/false, Id/RowId, Values/Cells y el shape público de AppResponses/Dynamic UI. Los cambios de contexto/permisos MUST invalidar la configuración obsoleta mediante el contrato definitivo, sin convertir el menú o su versión en autoridad.

#### Scenario: Una respuesta tardía pertenece a otra tarea
- **WHEN** una operación responde después de cambiar el contexto activo del consumidor
- **THEN** sus referencias permiten reconocer el contexto originador y el contrato de integración impide reconciliar la nueva tarea como si fuera la anterior

### Requirement: RQ-05 Concesiones granulares y JWT verificable
Los códigos específicos de versiones MUST emitirse o resolverse desde su flag y perfil acreditados por servidor; un agregado gd.ver.version.* MUST NOT conceder los ámbitos individuales ni un maestro. La compatibilidad histórica MUST conservarse y la emisión MUST probarse hasta JWT firmado/validado desde los inicios reales utilizados.

Por Q-04, SCRUM-503 MUST mantener los perfiles actuales y MUST NOT migrar permisos documentales al RBAC normalizado en esta entrega; esa propuesta corresponde a una segunda versión. Mantener perfiles no reduce el aislamiento por módulo y operación.

#### Scenario: Un único flag normal RA está habilitado
- **WHEN** los demás flags y maestros están deshabilitados
- **THEN** solo se acredita la operación RA correspondiente sin conceder WF/COR/PR/DA/MIG ni maestro general, y el token validado conserva los permisos históricos compatibles

### Requirement: RQ-06 Propiedad y maestros por servidor
El maestro general de reemplazo MUST derivar de UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO, admitir archivos ajenos sin normal del módulo y conservar acceso/contexto/restricciones. La excepción WF MUST permanecer separada. Actor, dueño de archivo, dueño de versión y asignatario de tarea MUST acreditarse según su relación real sin confiar en flags o propietarios del cliente.

#### Scenario: Maestro general sin permiso normal de reemplazo
- **WHEN** el maestro está acreditado en un contexto operacional admitido y las restantes restricciones se satisfacen
- **THEN** se autoriza la preparación del reemplazo ajeno sin conceder tipología, firma, restauración o eliminación y sin alterar su propietario

### Requirement: RQ-07 Elegibilidad de lectura compatible con tipología
La evaluación del listado MUST reutilizar el núcleo de política pertinente a SCRUM-500 mediante lectura sin selección ficticia ni preparadores transaccionales. El PATCH MUST mantener su autorización, persistencia, recuperación y auditoría. GR u otros módulos MUST NOT incorporarse por inferencia al contrato WF/RA.

#### Scenario: El listado Gestión Respuesta permite lectura pero el PATCH no acredita su modo
- **WHEN** se calcula la acción de tipología para un contexto sin compatibilidad de escritura acreditada
- **THEN** no se ejecuta PATCH ni se modifica el contexto para superar el rechazo y la decisión distingue acceso al listado de elegibilidad de escritura

### Requirement: RQ-08 Adaptación exacta al PATCH vigente
La integración MUST transformar las referencias canónicas al contrato exacto de SCRUM-500, conservar IdTipologiaDocumental presente positivo/null y no enviar propiedades ajenas. Respuesta persistida, CambioAplicado=false, errores y nulls de retirada MUST conservarse, sin reintento automático de una escritura incierta.

#### Scenario: El selector entrega un ID de regla histórica
- **WHEN** se prepara la selección que alimentará el PATCH
- **THEN** el contrato exige el ID público canónico del catálogo y no utiliza ID de regla, RowId visual o inventario como sustituto

### Requirement: RQ-09 Fuentes y alcance pendientes requieren definición
La implementación MUST incorporar los resolutores aprobados en Q-01, conservar la regla actual de eliminación RA por Q-02 e incorporar permisos propios de firma RA/MIG/COR según Q-03, denegados por defecto y sin copiar concesiones WF/GD. Sus fuentes físicas/emisión y las de consulta de versiones MUST acreditarse antes de habilitar las acciones. Disponer de flags históricos MUST NOT sustituir autorización de contexto. Una ausencia de fuente MUST NOT tratarse como simple conexión HTTP pendiente ni justificar permisos por defecto.

#### Scenario: Firma de un ámbito no tiene concesión acreditada
- **WHEN** se prepara su combinación módulo/acción antes de recibir la decisión funcional correspondiente
- **THEN** no se inventa o concede un flag/claim y la cobertura sigue declarada pendiente en el refinamiento

### Requirement: RQ-10 Puertos completos sin éxitos falsos
Firma, historial, reemplazo y operaciones de versión MUST definir contratos internos de preparación/resultado/error y selección pertinente antes de declararse listos para integración. APIs externas inexistentes MUST NOT recibir URLs inventadas. Agregar MUST NOT seguir anunciado como alta cuando solo devuelve added sin persistencia.

#### Scenario: Se confirma una acción con integración pendiente
- **WHEN** el usuario confirma su preparación
- **THEN** el servidor/contrato no presenta una mutación ejecutada ni altera la fila como si hubiera persistido y conserva el estado pendiente verificable

### Requirement: RQ-11 Compatibilidad de errores observada en HTTP
Las fronteras afectadas MUST cumplir ERR-01..08 con causa disponible, sanitización antes de truncar, correlación y diagnóstico seguro en Production. Los consumidores, status, Code y significado de message existentes MUST inspeccionarse y probarse; ningún PASS textual o build sustituye esa evidencia.

#### Scenario: El motor de datos falla sin lanzar excepción
- **WHEN** el Repository recibe un resultado fallido que contiene una causa técnica
- **THEN** el servicio conserva una causa sanitizable y la frontera publica diagnóstico seguro correlacionado, sin SQL, rutas, credenciales, propietarios ni contenido documental

### Requirement: RQ-12 Evidencia propia y límites de ejecución
El cambio MUST distinguir inventario, pruebas con dobles, MySQL aislado y E2E real supervisada. Los resultados históricos de SCRUM-405/500 MUST NOT atribuirse a esta implementación. React, escritores específicos y almacenamiento MUST conservar los límites del prompt backend; H03 requiere su corrección y evidencia propias antes de conectar reemplazo real.

#### Scenario: Existe un test de integración omitido y vacío
- **WHEN** se revisa la cobertura SQL del nuevo listado
- **THEN** ese archivo no acredita aceptación y se exige ejecutar la integración pertinente con fixtures reales aislados y resultados registrados

### Requirement: RQ-13 Resolución propia de Producción DocuArchi y Migración
Por aprobación expresa Q-01, el listado compartido MUST incorporar resolutores independientes para Producción, DocuArchi y Migración que acrediten sus referencias, gabinete, actor y acceso desde fuentes propias verificadas. WF/RA y CONSULTA MUST conservar su compatibilidad. La aprobación MUST NOT conceder nuevas acciones ni ampliar el PATCH WF/RA.

#### Scenario: Resolución explícita de Producción frente al alias legado
- **WHEN** se compara el nuevo recorrido propio de Producción con una petición histórica RADICACION cuyo SourceModule es PRODUCCION
- **THEN** el primero acredita contexto de Producción y el segundo conserva su normalización pública a Radicación sin cambiar silenciosamente su política

#### Scenario: Consulta de un origen adicional
- **WHEN** un contexto de lectura autorizado utiliza uno de los nuevos resolutores
- **THEN** la respuesta mantiene las restricciones de CONSULTA y no habilita mutaciones por el hecho de resolver ese módulo

#### Scenario: Referencia propia de un origen sin radicado
- **WHEN** el origen nuevo acredita un documento mediante su referencia persistida y el esquema no exige o no contiene radicado
- **THEN** el diseño usa pertenencia documental canónica sin fabricar radicado ni relajar el predicado ENLASE de WF/RA; identificar la referencia no sustituye su autorización

### Requirement: RQ-14 Identidad y pertenencia de versiones documentales
El historial MUST utilizar la fuente documental verificada y distinguir la PK de versión, su número y el documento del gabinete. La selección MUST acreditar pertenencia al gabinete/documento autorizado sin confiar en el propietario del cliente. El contrato nuevo MUST conservar precisión del BIGINT UNSIGNED y no sustituirlo por un Number JavaScript inseguro. Consultar historial vacío MUST NOT crear versión, contador o documento. Por Q-05, la lectura MUST usar los seis flags propios aprobados: WF en perfil Workflow y RA/COR/PR/DA/MIG en perfil GD, inicialmente 0, con concesión solo para valor 1 y sin heredar permisos de mutación o de otros módulos. La aplicación del SQL y la emisión MUST verificarse antes de acreditar autorización implementada.

#### Scenario: Versión de otro documento con ID numéricamente válido
- **WHEN** se proporciona una versión existente que no pertenece al documento/gabinete acreditado
- **THEN** el servidor rechaza la referencia sin revelar metadatos de ese otro documento ni invocar un ejecutor

#### Scenario: Identidad mayor del rango entero seguro del consumidor
- **WHEN** una versión tiene PK mayor de Number.MAX_SAFE_INTEGER
- **THEN** el contrato candidato conserva su identidad decimal exacta al serializar, seleccionar y volver a acreditar la referencia

### Requirement: RQ-15 Maestros de versión independientes por operación
La composición MUST distinguir los maestros generales existentes de reemplazo, restauración y eliminación y sus permisos normales de módulo. La propiedad de versión MUST NOT obtenerse del propietario del archivo actual o del asignatario WF. La excepción WF de propiedad en restauración MUST NOT conceder restaurar sin permiso normal ni autorizar eliminar. El menú MUST NOT ejecutar escritores físicos, SQL/XML o restauraciones para evaluar estas capacidades.

#### Scenario: Maestro WF de propiedad sin permiso normal de restauración
- **WHEN** el actor solo tiene el maestro WF de reemplazo y no el normal WF de restaurar ni el maestro general de restaurar
- **THEN** no se concede restauración ni eliminación por esa excepción de propiedad

#### Scenario: Maestro general de eliminar frente a versión activa
- **WHEN** el actor tiene el maestro de eliminar pero la versión seleccionada está activa
- **THEN** esa concesión no elimina la restricción de elegibilidad ni habilita una eliminación documental distinta

### Requirement: RQ-16 Negociación compatible del contrato de acciones
El listado MUST conservar sus endpoints y envoltorio, y admitir la ampliación opcional DocumentActionsVersion de la propuesta 12 como base de diseño D-01. Ausente o 1 MUST conservar el recorrido de acciones anterior; 2 MUST entregar DocumentContext/DocumentActions y descriptores ampliados. Una versión no soportada MUST producir validación compatible con el catálogo HTTP de su fachada. Las correcciones de aislamiento, identidad/origen y retirada del alta simulada MUST NOT depender del opt-in.

#### Scenario: Consumidor anterior
- **WHEN** el request omite DocumentActionsVersion o solicita 1
- **THEN** no recibe acciones v2 que su despacho genérico pueda enviar erróneamente a /action, conserva ResponseVersion del contrato anterior y mantiene abrir/eliminar compatibles

#### Scenario: Configuración completa frente a solo filas
- **WHEN** un consumidor solicita versión 2 con IncludeConfig=true o false
- **THEN** data sigue siendo tabla directa o TableId/Rows/Pagination respectivamente; meta.ResponseVersion=2.0 y meta.Metadata contiene DocumentActionsVersion=2 y ActionsConfigKey para detectar configuración obsoleta, incluso sin filas

#### Scenario: Versión de acciones no soportada
- **WHEN** el request operacional solicita DocumentActionsVersion=3
- **THEN** retorna HTTP 400 con Code=GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST, Field=DocumentActionsVersion y mensaje funcional controlado sin inventar causa técnica; no ejecuta la consulta documental

### Requirement: RQ-17 Traspaso frontend y despacho explícito
La entrega backend MUST incluir integración frontend contrastada con los adaptadores actuales, sin modificar React en este alcance. Las nuevas acciones MUST usar Request con claves planas ID/NOMBRE_GABINETE y handlers específicos; no caer en /action ni expresar autorización por Rules incompatible. La primera adaptación MUST conservar IncludeConfig=true; utilizar false exige manejo explícito de configuración coincidente. La validación HTTP backend MUST NOT acreditarse como E2E de navegador.

#### Scenario: Acción autorizada con borrado denegado
- **WHEN** una fila tiene CanDelete=false y cambiar_tipologia autorizada
- **THEN** documento_menu y acciones_avanzadas conservan esa opción; el consumidor decide por DocumentActions de esa fila y obtiene su contexto, sin comparar propietarios ni inferir permiso por nombres de claims

#### Scenario: Handler desconocido o integración pendiente
- **WHEN** una acción nueva no tiene handler o CanExecute=false por integración pendiente
- **THEN** no se envía al endpoint genérico ni se presenta éxito de escritura; la preparación solo se ofrece si CanPrepare y el handler disponible la permiten
