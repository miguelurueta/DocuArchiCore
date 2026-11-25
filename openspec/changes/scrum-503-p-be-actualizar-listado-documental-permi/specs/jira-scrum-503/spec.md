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

### Requirement: RQ-03 Estructura completa por acción autorizada
El backend MUST reutilizar Dynamic UI y devolver la estructura de cada opción autorizada con su identificación, presentación, contexto, confirmación, preparación e integración. Autorización, elegibilidad y disponibilidad MUST ser decisiones separadas. Un fallo técnico MUST NOT representarse como permiso concedido ni denegación funcional acreditada.

#### Scenario: Reemplazo autorizado sin API ejecutora conectada
- **WHEN** el actor acredita la vía de reemplazo aplicable pero su ejecutor todavía no está integrado
- **THEN** la respuesta conserva el descriptor y los datos para preparar el flujo, comunica integración pendiente y no simula éxito ni ejecución

### Requirement: RQ-04 Compatibilidad de configuración y solo filas
El contrato MUST conservar los modos IncludeConfig=true/false, Id/RowId, Values/Cells y el shape público de AppResponses/Dynamic UI. Los cambios de contexto/permisos MUST invalidar la configuración obsoleta mediante el contrato definitivo, sin convertir el menú o su versión en autoridad.

#### Scenario: Una respuesta tardía pertenece a otra tarea
- **WHEN** una operación responde después de cambiar el contexto activo del consumidor
- **THEN** sus referencias permiten reconocer el contexto originador y el contrato de integración impide reconciliar la nueva tarea como si fuera la anterior

### Requirement: RQ-05 Concesiones granulares y JWT verificable
Los códigos específicos de versiones MUST emitirse o resolverse desde su flag y perfil acreditados por servidor; un agregado gd.ver.version.* MUST NOT conceder los ámbitos individuales ni un maestro. La compatibilidad histórica MUST conservarse y la emisión MUST probarse hasta JWT firmado/validado desde los inicios reales utilizados.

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
La implementación MUST resolver o excluir explícitamente las combinaciones afectadas por Q-01/Q-02/Q-03 y acreditar las fuentes de consulta de versiones. Disponer de flags históricos MUST NOT habilitar resolutores adicionales. Una ausencia de fuente MUST NOT tratarse como simple conexión HTTP pendiente ni justificar permisos por defecto.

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
