## ADDED Requirements

### Requirement: RQ-01 Identidad única del actor
El alta MUST resolver al propietario inicial desde el actor Gestión autenticado, mediante la consulta canónica de identidad Workflow, contrastando la relación inversa y sin fallback al destinatario.

#### Scenario: Actor distinto del destinatario
- **WHEN** A radica para B y se necesita crear una tarea nueva
- **THEN** el propietario y la actividad proceden de A y el destinatario y responsable de respuesta permanecen B

#### Scenario: Relación ausente cruzada o ambigua
- **WHEN** falta relación, hay más de una identidad o la relación inversa no coincide
- **THEN** se rechaza antes de cualquier escritura y no se elige la primera fila

### Requirement: RQ-02 Contexto habilitado coherente
El sistema MUST comprobar cuenta habilitada y vigente, grupo habilitado, actividad existente y ruta canónica compatible antes del alta, sin inventar campos de actividad.

#### Scenario: Configuración incompatible
- **WHEN** cuenta, grupo, actividad o ruta no son utilizables o sus relaciones no coinciden
- **THEN** el alta falla de forma controlada antes de escribir y no sustituye la ruta backend

### Requirement: RQ-03 Propietario específico de flujo
El sistema MUST conservar el usuario específico cero o compatible y rechazar una configuración de otro propietario efectivo sin borrar ni sobrescribirla.

#### Scenario: Flujo prescribe otro usuario
- **WHEN** el usuario específico positivo difiere del actor Workflow
- **THEN** el alta se rechaza antes de escribir manteniendo la configuración intacta

### Requirement: RQ-04 Compatibilidad funcional
El cambio MUST preservar módulo 3 sin exigencias Workflow nuevas, tareas reutilizadas sin reasignación, contrato público, destinatario, radicador, selección, marcadores y límites transaccionales actuales.

#### Scenario: Modalidad sin Workflow
- **WHEN** la modalidad backend no crea tarea
- **THEN** no se consultan ni exigen identidad, cuenta ni grupo nuevos de Workflow

#### Scenario: Tarea reutilizable
- **WHEN** existe una tarea reutilizable según el recorrido actual
- **THEN** no se crea otra ni se modifica su propietario o actividad

### Requirement: RQ-05 Diagnóstico seguro compatible
Los fallos afectados MUST cumplir ERR-01..08: causa preservada, proyección controlada, correlación HTTP/logs y diagnóstico Production, conservando mensajes, códigos y HTTP de ramas ajenas.

#### Scenario: Fallo de proveedor o resultado fallido sin excepción
- **WHEN** la resolución falla con causa conocida, desconocida o resultado fallido
- **THEN** la respuesta distingue validación de dependencia, conserva causa disponible y no publica SQL, rutas, secretos ni datos personales

### Requirement: RQ-06 Evidencia de aceptación
El cambio MUST aportar pruebas con parámetros exactos A/B, autorización, HTTP Production, persistencia aislada y escenario E2E; registrar como pendientes las verificaciones bloqueadas.

#### Scenario: Entorno E2E no disponible
- **WHEN** falta una precondición del entorno real aislado
- **THEN** se registra comando y bloqueo sin declarar PASS ni resolución integral

### Requirement: RQ-07 Documentación y revisión
El cambio MUST conservar evidencia propia en Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow y ejecutar DOC/LEG localmente, sin ampliar CI ni reescribir evidencia histórica.

#### Scenario: Cierre con documentación desactualizada
- **WHEN** fuentes, diagramas, firmas o evidencia no coinciden
- **THEN** no se aprueba la publicación hasta corregirlos y verificar hashes vigentes

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-485.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-485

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
