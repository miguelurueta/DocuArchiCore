# jira-scrum-490 Specification

## Purpose
Garantizar un contexto documental canónico y compatible al registrar un radicado, tomar un pendiente y recuperar el activo autorizado, separando la clave concreta del trámite de su clasificación, dirección, plantilla y tipología, con diagnóstico seguro y evidencia verificable.
## Requirements
### Requirement: RQ-01 Identidad concreta y dirección documental
El sistema MUST publicar en ContextoDocumental.IdTipoTramite la clave concreta persistida del trámite, sin sustituirla por tipo_tramite, plantilla o tipología. TipoPlantillaTramite MUST corresponder a la dirección persistida: 1 a RADICACION ENTRANTE y 2 a RADICACION SALIENTE. Un valor nulo/no soportado MUST conservar contexto no utilizable o producir un rechazo seguro; nunca se suplirá con entrante.

#### Scenario: Trámites distintos con igual clasificación
- **WHEN** dos trámites de claves 37 y 38 comparten clasificación 1
- **THEN** cada contexto conserva su propia clave y la consulta Tipologías V2 recibe 37 o 38 respectivamente, sin cambiar las relaciones de catálogo

#### Scenario: Dirección saliente o desconocida
- **WHEN** el estado tiene dirección 2 o una dirección ausente/no soportada
- **THEN** la respuesta conserva RADICACION SALIENTE o una dirección no utilizable respectivamente, sin deducirla de otros IDs

### Requirement: RQ-02 Contexto coherente de activo y toma
Estado-activo y toma MUST entregar la misma identidad/dirección/nombre de un documento. La consulta de activo MUST seguir restringida al usuario y plantilla autenticados. La toma MUST conservar propietario, plantilla, transición 1 a 0, control de activo incompatible y tarea existente, sin entregar al cliente autoridad sobre el trámite o la dirección.

#### Scenario: Recuperación y toma del mismo documento
- **WHEN** se recupera un documento propio activo, se envía autorizadamente a pendiente y se toma
- **THEN** los contextos conservan el mismo trámite concreto y dirección, y sólo existe un estado activo y la tarea que corresponde a su modalidad

#### Scenario: Ausencia de activo
- **WHEN** el usuario y plantilla autorizados no tienen estado 0
- **THEN** estado-activo conserva el contrato exitoso sin activo y ContextoDocumental nulo

#### Scenario: Propietario, plantilla o activo incompatible
- **WHEN** se intenta tomar un pendiente ajeno, de otra plantilla o existiendo otro activo incompatible
- **THEN** se conserva el rechazo y HTTP status existentes sin activar el pendiente ni duplicar Workflow

### Requirement: RQ-03 Alta con contexto confirmado
El alta documental de modalidades backend 2/3 MUST conservar su request y ReturnRegistraRadicacion, EstadoAsignacion, Alertas y MetadataOperativa. MUST añadir contexto tipado desde los valores de la escritura y configuración backend confirmadas, sin autoridad del IdPlantilla ignorado del cliente. Los indicadores de entrada documental MUST acreditar estado/tarea/ruta reales. No se fabricará Workflow ni estado 0 en modalidades que no los generan.

#### Scenario: Alta documental confirmada
- **WHEN** se confirma el alta de un trámite con estado documental
- **THEN** su resultado incluye contexto utilizable con el mismo ID/dirección que la recuperación y la toma, conserva los campos anteriores y acredita únicamente la tarea/ruta efectivamente vinculadas

#### Scenario: Soporte documental sin Workflow
- **WHEN** se registra una modalidad de soporte documental sin tarea Workflow
- **THEN** se conserva el estado documental que corresponda y su contexto, sin fabricar tarea/ruta ni modificar la política vigente de respuesta/carga

#### Scenario: Continuidad directa por Workflow
- **WHEN** la modalidad backend 1 confirma el traspaso con tarea y ruta
- **THEN** se conserva el contrato de continuidad existente sin exigir contexto RADICACION ni fabricar estado 0; React limpia su contexto y no consulta estado-activo

#### Scenario: Preparación del contexto y regresión de fallo parcial
- **WHEN** se prepara el contexto documental del alta o falla el traspaso Workflow existente después del registro
- **THEN** la captura de hechos de persistencia se prepara antes del commit y el contexto exitoso sólo usa esos hechos confirmados; el fallo parcial conserva identidad, código, mensaje y metadata existentes sin inducir a repetir el alta ni añadir una recuperación nueva

### Requirement: RQ-04 Compatibilidad de contratos y consumidores
El cambio MUST conservar las rutas POST registrar-entrante, POST pendientes/{idEstadoRadicado}/tomar y GET pendientes/estado-activo, autenticación, claims, HTTP status y AppResponses existentes. MUST acotar la corrección semántica de IdTipoTramite a los contextos de estas operaciones y documentar consumidores. React y otros módulos homónimos no se modificarán en este backend.

#### Scenario: Entrega escalonada con FE-01
- **WHEN** un consumidor previo ignora los campos aditivos del alta o usa recuperación por estado-activo
- **THEN** conserva los campos/casing anteriores y el fallback documentado; FE-01 recibe muestras HTTP, significado de IDs, commits y límites de aceptación UI

### Requirement: RQ-05 Diagnóstico seguro y causa observable
Las fronteras afectadas MUST cumplir ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. MUST conservar Code, UserMessage, message, requestId y HTTP status compatibles; transportar la causa interna disponible y exponer sólo diagnóstico controlado en Production. La falta de causa MUST declararse sin inventarla. No se publicarán mensajes del proveedor, SQL, secretos, rutas, stack traces ni contenido documental.

#### Scenario: Causa conocida, desconocida o fallo sin excepción
- **WHEN** una dependencia falla con causa conocida, causa no clasificada o resultado fallido sin excepción
- **THEN** HTTP serializado conserva el código funcional compatible y el diagnóstico seguro disponible, correlacionado con logs por requestId

#### Scenario: Fallo secundario y material sensible
- **WHEN** ocurre un fallo de rollback/limpieza secundario o una causa contiene material sensible incluso después de prefijos largos
- **THEN** la causa principal se conserva internamente, la secundaria se diferencia cuando existe, y respuesta/logs publican sólo descripciones permitidas sin depender de Development

#### Scenario: Flujo solicitado sin actividad inicial
- **WHEN** el alta documental solicita un flujo sin actividad inicial utilizable
- **THEN** rechaza antes de persistir conservando HTTP 400 y message, con Code RADICACION_REGISTRO_FLUJO_SIN_INICIO, UserMessage funcional, RequestId y diagnóstico controlado correlacionado con logs

### Requirement: RQ-06 Verificación proporcional y E2E autorizada
La implementación MUST ejecutar build, regresión focal, contratos HTTP Production y pruebas de repositorio/mapping aplicables. MUST inventariar primero Tools/e2e-agent y reutilizar su infraestructura. MUST conservar evidencia de ejecución y registrar lo no ejecutado. La E2E operativa coordinada con FE-01 MUST usar un radicado nuevo propio con autorización explícita para fixture/efectos y disponibilidad del activo; nunca liberar automáticamente radicados existentes ni repetir una mutación incierta.

#### Scenario: Matriz de pruebas backend
- **WHEN** se valida el cambio antes de publicar
- **THEN** la matriz incluye IDs distintos de clasificación, dos catálogos de igual clasificación, dirección entrante/saliente/no soportada, modalidades con/sin Workflow, rechazos de acceso y respuestas HTTP reales serializadas

#### Scenario: Ciclo documental E2E
- **WHEN** se autoriza y ejecuta la E2E con un fixture propio y una cuenta sin activo
- **THEN** alta, catálogo, carga de documento propio con tipología válida, pendiente/toma y recuperación conservan identidad/dirección y se verifican registro, relaciones y ausencia de efectos inesperados; sólo se acredita UI si se ejecutó

### Requirement: RQ-07 Evidencia documental, legibilidad y trazabilidad
El cambio MUST mantener documentación propia en Docs/Radicacion/Tramite/Core/SCRUM-490-contexto-documental-workbench, enlazar exploración y SCRUM-319/409/485/487 y aplicar DOC-01..08 y LEG-01..08. MUST registrar revisión arquitectónica ligada a commits, apiErrorReview con ERR-01..08 y codeReadabilityReview por miembro/hash. No se aprobará por compilación o prompt-review ni se agregarán tareas CI.

#### Scenario: Gate previo a publicación
- **WHEN** falta inventario, diagrama, caso de uso, XML útil, revisión semántica o evidencia vigente
- **THEN** el requisito permanece pendiente y la publicación queda bloqueada hasta corregirlo; la correspondencia estructural no se presenta como prueba completa del comportamiento

### Requirement: RQ-08 Aislamiento y orden de integración
Los cambios MUST seguir openspec/context/multi-repo-context.md y openspec/context/OPSXJ_BACKEND_RULES.md, preservar trabajo local ajeno y declarar impactos reales. Controllers/DTOs/Models/Services/Repository MUST respetar rutas y responsabilidades existentes; DI nuevo sólo en extensión modular si realmente se necesita. Los traspasos MUST enlazar AGENTS del coordinador y ERR/LEG/DOC con evidencias y commits; no hay herencia automática.

#### Scenario: Checkouts previos con trabajo local
- **WHEN** los repositorios hermanos contienen cambios previos
- **THEN** SCRUM-490 se implementa en clones aislados desde bases remotas comprobadas, conserva índices/ramas/archivos originales y no abre PRs funcionales vacíos para dependencias sólo de contexto

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-490.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-490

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

