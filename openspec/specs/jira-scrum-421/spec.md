# jira-scrum-421 Specification

## Purpose
TBD - created by archiving change scrum-421-terminar-tarea-unificar-resolucion-ruta. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Identidad y tarea activa
El backend MUST resolver la identidad Gestión–Workflow, alias y grupo efectivos desde claims y persistencia, y exigir una única tarea activa seleccionada cuyo propietario corresponda a esa identidad.

#### Scenario: Identidad o tarea no disponible
- **WHEN** no existe relación autenticada o la tarea pertenece a otro usuario
- **THEN** rechaza por acceso denegado sin publicar conectores ni revelar contexto de la tarea ajena

#### Scenario: Cardinalidad inválida
- **WHEN** la identidad o la tarea tiene múltiples filas candidatas
- **THEN** rechaza por configuración incompleta sin seleccionar arbitrariamente una fila

#### Scenario: Tarea inactiva o no seleccionada
- **WHEN** no existe una tarea activa seleccionada para terminación manual
- **THEN** devuelve tarea no disponible, preservando la consulta previa de replay idempotente

### Requirement: RQ-02 Fuente Ruta y Flujo consistente
El backend MUST determinar la fuente mediante ID_FLUJO_TRABAJO del estado activo y comprobar su igualdad con FLUJO_TRABAJO_WF de DAT_ADIC_TAR{NombreRuta}, conservando los nombres físicos y sin modificar tablas.

#### Scenario: Ruta consistente
- **WHEN** existe una única evidencia dinámica y ambos valores son cero
- **THEN** consulta exclusivamente Ruta

#### Scenario: Flujo consistente
- **WHEN** ambos valores coinciden y son positivos y la actividad de flujo pertenece a ese flujo y a la actividad Workflow del estado
- **THEN** consulta exclusivamente Flujo, conservando esa fuente aunque no existan conectores autorizados

#### Scenario: Evidencia inválida
- **WHEN** falta evidencia, es nula, múltiple, negativa, contradictoria o la actividad de flujo no pertenece al contexto
- **THEN** devuelve configuración incompleta sin consultar Ruta como alternativa

### Requirement: RQ-03 Filtros canónicos de Ruta
La selección de Ruta MUST exigir simultáneamente ruta y actividad origen efectivas, pertenencia del grupo efectivo a la actividad origen y pertenencia de la actividad destino a la misma ruta.

#### Scenario: Conector ajeno al contexto
- **WHEN** un conector pertenece a otra ruta, actividad origen o grupo, o su destino pertenece a otra ruta
- **THEN** se excluye tanto del preview como de la preparación y su selección manual se rechaza

### Requirement: RQ-04 Filtros canónicos de Flujo
La selección de Flujo MUST filtrar flujo y actividad de flujo origen efectivos y comprobar que la actividad de flujo destino pertenece al flujo y referencia una actividad Workflow existente.

#### Scenario: Usuario fuente global o efectivo
- **WHEN** el usuario fuente es NULL, cero o el usuario Workflow efectivo
- **THEN** el conector puede formar parte del conjunto si satisface las demás condiciones

#### Scenario: Origen o destino ajeno
- **WHEN** el usuario fuente positivo es otro usuario, el flujo o actividad origen difiere, o el destino no existe o no pertenece al flujo
- **THEN** el conector se excluye mediante los mismos filtros en GET y POST

### Requirement: RQ-05 Normalización y orden
El resolvedor MUST validar cada fila, consolidar duplicados equivalentes por (Source, Id) según la matriz D-04 y ordenar por DestinationActivityName con StringComparer.Ordinal y luego Id ascendente, sin límite funcional de conectores.

#### Scenario: Duplicados equivalentes
- **WHEN** dos filas tienen igual identidad y todos los identificadores, usuarios normalizados, textos, prioridad, permisos, reglas, conjuntos y diccionarios coinciden por valor según D-04
- **THEN** devuelve un único conector; IDs distintos permanecen distintos aunque tengan igual destino

#### Scenario: Duplicados contradictorios o datos inválidos
- **WHEN** difiere cualquier campo de la matriz D-04, hay identificadores obligatorios inválidos, nombre destino vacío o flags persistidos no binarios
- **THEN** rechaza toda la selección por configuración incompleta sin publicar una lista parcial

#### Scenario: Orden estable
- **WHEN** la base devuelve tres o más conectores en otro orden o cambia la cultura del proceso
- **THEN** conserva todos los conectores válidos en el mismo orden ordinal de nombre e ID, sin ordenar por prioridad numérica

### Requirement: RQ-06 Consumo compartido GET y POST
Preview y preparación manual MUST consumir ResolveSelectionAsync de ITransitionConnectorResolver como única política. ResolveAsync MUST delegar en esa operación para conservar la revalidación existente del motor.

#### Scenario: Paridad sin cambios
- **WHEN** tarea, identidad y configuración son iguales entre preview y preparación
- **THEN** coinciden fuente, IDs, destinos, metadatos de flujo y reglas; el preview solo proyecta el resultado y no escribe

#### Scenario: Revalidación antes de ejecutar
- **WHEN** se confirma una selección manual
- **THEN** la preparación relee tarea e identidad, valida tokenVersion y pertenencia del conector al conjunto actual antes de continuar por el motor

### Requirement: RQ-07 Errores y compatibilidad
El backend MUST conservar tokenVersion como StateId numérico y emitir errores tipados mediante AppResponses, con Code, UserMessage y requestId sanitizados. El cliente MUST NOT aportar alias, usuario, grupo, ruta, actividad o fuente como autoridad.

#### Scenario: Selección ya no autorizada
- **WHEN** la tarea está autorizada pero el conector solicitado no pertenece al conjunto actual
- **THEN** devuelve HTTP 409 con WORKFLOW_CONNECTOR_NOT_AVAILABLE sin transición

#### Scenario: Token de estado desactualizado
- **WHEN** una tarea activa autorizada tiene StateId distinto al tokenVersion recibido
- **THEN** devuelve HTTP 409 con WORKFLOW_TASK_CONCURRENCY_CONFLICT, conservando la comprobación bajo bloqueo

#### Scenario: Rechazos de acceso y configuración
- **WHEN** falla acceso, disponibilidad de tarea o consistencia de configuración
- **THEN** devuelve respectivamente 403 WORKFLOW_TASK_ACCESS_DENIED, 404 WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE o 409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE, sin SQL ni detalles internos

#### Scenario: Solicitud inválida o fallo técnico
- **WHEN** el ID de tarea es inválido en GET, la solicitud manual es inválida en POST o sucede una excepción inesperada
- **THEN** devuelve respectivamente 400 WORKFLOW_TASK_ID_INVALID, 400 WORKFLOW_REQUEST_INVALID, o 500 con WORKFLOW_PREVIEW_UNEXPECTED_ERROR en GET y WORKFLOW_TRANSACTION_UNEXPECTED_ERROR en POST; la cancelación se propaga

### Requirement: RQ-08 Cambios entre preview y confirmación
El POST MUST revalidar el ID seleccionado contra la configuración y autorización vigentes. El procedimiento administrativo MUST eliminar primero el conector antes de cambiar sus extremos o el grupo responsable asociado, y generar un ID nuevo al reemplazarlo sin reutilizar el anterior. Esta es una invariante administrativa, no una restricción física de la base. El contrato manual MUST conservar tokenVersion numérico e idConector sin exigir evidencia firmada adicional.

#### Scenario: Eliminación y recreación
- **WHEN** GET devuelve A y administración elimina A y crea B, aunque StateId no cambie y B conserve nombre o destino
- **THEN** POST de A devuelve 409 WORKFLOW_CONNECTOR_NOT_AVAILABLE sin escritura ni sustitución automática por B

#### Scenario: Cambio administrativo de grupo responsable
- **WHEN** administración cambia el grupo responsable eliminando primero el conector seleccionado
- **THEN** el POST del ID eliminado se rechaza; para un conector vigente se conserva la resolución del destinatario actual por el motor y sus rechazos por grupo ausente o ambiguo

#### Scenario: Cambios que conservan autorización
- **WHEN** se agrega otro conector, cambia un nombre o cambia el grupo efectivo del usuario manteniendo su acceso y el conector permitido
- **THEN** no rechaza únicamente por ese cambio y evalúa los requisitos vigentes antes de ejecutar

#### Scenario: Modificación SQL fuera del procedimiento
- **WHEN** una escritura directa altera destino o grupo sin eliminar el conector y sin cambiar StateId
- **THEN** no se atribuye a StateId/idConector la capacidad de detectar lo mostrado anteriormente; este caso queda fuera de la garantía administrativa y no introduce tokens ni cambios de frontend en SCRUM-421

### Requirement: RQ-09 Preservación del motor
La integración MUST conservar transacción, autorización bajo bloqueo, idempotencia, rollback, auditoría, outbox, notificaciones y modalidades final, normal, ordinaria, virtual y gestionada. MUST mantener las mejoras de Prompts 12 y 15 sin reimplementarlas.

#### Scenario: Replay de operación confirmada
- **WHEN** se repite una operación ya confirmada con la misma clave y payload
- **THEN** conserva el replay existente sin exigir que la tarea continúe activa ni duplicar efectos

#### Scenario: Fallo transaccional
- **WHEN** falla la operación dentro de la transacción
- **THEN** conserva el rollback y no publica efectos de una transición incompleta

### Requirement: RQ-10 Evidencia de aceptación
El cambio MUST registrar línea base, compilación de repos afectados, pruebas de paridad y regresión, documentación y revisión arquitectónica conforme a openspec/context/OPSXJ_BACKEND_RULES.md y openspec/context/multi-repo-context.md antes de publicar.

La aceptación MUST incluir ejecución E2E real de los casos del alcance, con resultado esperado, observado, aserciones, evidencia HTTP/persistencia, commits probados y limpieza. Un caso omitido, bloqueado, no ejecutado o cubierto solo con dobles MUST NOT contarse como E2E aprobado. El catálogo `Tools/e2e-agent/scenarios/scrum-421-coverage.json` establece la matriz mínima trazable RQ-01 a RQ-09; las variantes de campos de D-04 también deben quedar explícitas en las aserciones, sin considerar el número de casos una prueba de exhaustividad por sí mismo.

#### Scenario: Resultado incompleto
- **WHEN** falta ejecución, observación o evidencia de algún caso requerido, falla una aserción o la limpieza deja residuos
- **THEN** la evaluación permanece incompleta y no declara aceptación E2E ni reemplaza los resultados faltantes por pruebas unitarias

#### Scenario: Caso no representable sin alterar el esquema
- **WHEN** una restricción física impide construir un caso defensivo con datos reales
- **THEN** registra la restricción comprobada y su prueba complementaria; no modifica tablas ni lo contabiliza como E2E ejecutado, y conserva pendiente la resolución explícita de cobertura

#### Scenario: Verificación de entrega
- **WHEN** se evalúa la entrega
- **THEN** identifica comandos, resultados y evidencia, los PR dependientes y las limitaciones; no declara aceptación si persiste una política divergente

#### Scenario: Clasificación explícita de límites de validación
- **WHEN** el usuario autoriza cerrar con las cinco limitaciones verificadas de esquema y outbox deshabilitado
- **THEN** registra aceptación con límites y conserva 78/83 como cobertura E2E real, sin convertir los cinco casos en aprobaciones ni omitir gates de publicación, CI, dependencias o archivo

#### Scenario: E2E sin ambiente autorizado
- **WHEN** no hay autorización explícita de ambiente y cuentas para E2E autenticado
- **THEN** registra la limitación y la evidencia local disponible sin ejecutar pruebas reales ni declarar cobertura inexistente

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-421.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-421

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

