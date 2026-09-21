# jira-scrum-407 Specification

## Purpose
TBD - created by archiving change scrum-407-fix-lista-documentos-workflow. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Contrato cerrado de WorkflowAccessMode

El sistema MUST aceptar `GESTION_RESPUESTA` y `WORKFLOW_INBOX` solo para `ResolutionSource=WORKFLOW`; el modo vacío MUST normalizarse a `GESTION_RESPUESTA`. `RADICACION` con modo y `WORKFLOW` con modo desconocido MUST responder 400.

#### Scenario: Compatibilidad actual
- **WHEN** un request WORKFLOW omite `WorkflowAccessMode`
- **THEN** se evalúa con `GESTION_RESPUESTA`

#### Scenario: Combinación inválida
- **WHEN** RADICACION informa modo o WORKFLOW informa un modo desconocido
- **THEN** responde 400 con `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST`

### Requirement: RQ-02 Identidad Workflow resuelta en backend

El sistema MUST derivar usuario Workflow, grupo, actividad y ruta desde `usuarioid` autenticado. El cliente MUST NOT conceder identidad, aliases ni permisos.

#### Scenario: Identidad no resoluble
- **WHEN** la cadena canónica no puede resolverse
- **THEN** responde 403 sanitizado y registra `WORKFLOW_IDENTITY_NOT_RESOLVED`

### Requirement: RQ-03 Fuente canónica de asignación vigente

El sistema MUST resolver la tarea mediante `estados_tarea_workflow` y `DAT_ADIC_TAR{ruta}` con `QueryOptions` y parámetros. `wf_gestion_tarea_usuario` MUST NOT decidir autorización.

#### Scenario: Tarea propia sin historial
- **WHEN** la tarea activa está asignada al usuario canónico y no tiene historial
- **THEN** GESTION_RESPUESTA autoriza y responde 200

#### Scenario: Historial no concede acceso
- **WHEN** existe historial propio pero la tarea vigente pertenece a otro usuario
- **THEN** responde 403

### Requirement: RQ-04 Cardinalidad y compatibilidad

El sistema MUST distinguir tarea inexistente, única y ambigua, y MUST revalidar ruta y radicado.

#### Scenario: Tarea inexistente
- **WHEN** la fuente canónica retorna cero filas
- **THEN** responde 404 con `GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND`

#### Scenario: Ambigüedad o radicado incompatible
- **WHEN** retorna varias filas o el radicado no coincide
- **THEN** responde 409 con `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT`

### Requirement: RQ-05 Política GESTION_RESPUESTA

El sistema MUST autorizar solamente tarea activa asignada directamente al usuario, de la actividad efectiva, con contexto operativo, ruta y radicado compatibles. Una tarea sin usuario o ajena MUST responder 403.

#### Scenario: Asignación directa válida
- **WHEN** todas las condiciones son válidas
- **THEN** continúa a la consulta documental

### Requirement: RQ-06 Política WORKFLOW_INBOX

El sistema MUST autorizar el acceso documental solamente cuando la tarea ya está asignada directamente al usuario de la actividad efectiva. La bandeja legacy puede descubrir tareas grupales sin usuario, pero debe asignarlas antes de consultar sus documentos. Una tarea sin asignar o ajena MUST responder 403.

#### Scenario: Tarea grupal todavía no asignada
- **WHEN** no tiene usuario aunque pertenezca a la actividad/grupo efectivo
- **THEN** responde 403 sin asignar ni modificar la tarea

#### Scenario: Estado de módulo por contexto
- **WHEN** el modo es GESTION_RESPUESTA
- **THEN** exige `DAT.estado_modulo_radicado = 1`
- **WHEN** el modo es WORKFLOW_INBOX y la actividad no es ENLASE
- **THEN** exige `DAT.estado_modulo_radicado = 0`
- **WHEN** el modo es WORKFLOW_INBOX y la actividad es ENLASE
- **THEN** no usa `DAT.estado_modulo_radicado` como condición de autorización

### Requirement: RQ-07 Contrato público RADICACION y política efectiva compatible

El flujo RADICACION MUST aceptar y conservar públicamente `SourceModule=RADICACION`.
El backend MUST traducir esa fuente a la política efectiva `PRODUCCION` antes de
evaluar `CanDelete` o eliminar, sin confiar en una política elegida por el cliente.
La respuesta Dynamic UI MUST publicar `SourceModule=RADICACION`, mientras las
reglas de propiedad, inventario, estado y override MUST ejecutarse con la política
efectiva `PRODUCCION`.

#### Scenario: Regresión RADICACION
- **WHEN** se consulta un fixture RADICACION válido
- **THEN** responde 200, publica `SourceModule=RADICACION` y calcula `CanDelete` con la política efectiva `PRODUCCION`

#### Scenario: Eliminación desde RADICACION
- **WHEN** el cliente solicita eliminar con `SourceModule=RADICACION`
- **THEN** el backend revalida todas las restricciones usando la política efectiva `PRODUCCION`

#### Scenario: Fuente incompatible
- **WHEN** RADICACION informa `SourceModule=WORKFLOW` o una fuente desconocida
- **THEN** responde 409 o 400 respectivamente sin consultar documentos ni eliminar

### Requirement: RQ-08 Seguridad, errores y observabilidad

Toda respuesta MUST usar `AppResponses<T>`, código estable, UserMessage sanitizado y requestId. Los logs MUST registrar regla, decisión y denialReason sin secretos, SQL ni datos sensibles.

#### Scenario: Acceso denegado
- **WHEN** una política deniega
- **THEN** la respuesta no revela propietario, grupo, actividad ni existencia sensible

### Requirement: RQ-09 E2E live real y read-only

La validación MUST ejecutar autenticación real, JWT real, API ASP.NET Core real, claims reales, MySQL documental y Workflow reales y POST real. MUST NOT usar mocks, TestServer, WebApplicationFactory, memoria, respuestas fabricadas ni writes de negocio.

#### Scenario: Precondición ausente
- **WHEN** infraestructura o fixture real no está disponible
- **THEN** queda `blocked/not-run` con diagnóstico y no se declara aprobado

### Requirement: RQ-10 Matriz E2E obligatoria e independiente

La E2E MUST cubrir: directa GESTION_RESPUESTA 200; propia sin historial 200; ajena 403; grupal en GESTION_RESPUESTA 403; directa WORKFLOW_INBOX 200 con estado de módulo propio de Workflow; grupal WORKFLOW_INBOX 403; otra actividad 403; asignada a otro 403; radicado alterado 409; sin JWT 401; RADICACION 200. El caso `historial sobre ajena 403` permanece en el inventario, pero se acepta como excepción explícita `blocked/not-run` por ausencia de contexto y fixture real; no se interpreta como PASS ni como evidencia de ese comportamiento.

#### Scenario: Fallo aislado
- **WHEN** un escenario falla o no puede ejecutarse
- **THEN** los demás se ejecutan y conservan evidencia; nunca termina con `scenarios: []`

#### Scenario: Excepción histórica sin fixture
- **WHEN** no existe un fixture real verificable para `historial sobre ajena 403` y el solicitante autoriza omitirlo
- **THEN** la evidencia conserva `blocked/not-run`, la documentación declara la brecha y el escenario no bloquea el cierre de los demás criterios

### Requirement: RQ-11 Evidencia E2E real

La prueba MUST generar JSON y HTML con fixture sanitizado, modo, precondición, HTTP esperado/obtenido, errorCode, requestId, durationMs y status. MUST demostrar la regresión y ausencia de writes.

#### Scenario: Evidencia principal
- **WHEN** existe tarea propia sin historial
- **THEN** muestra propiedad canónica, inexistencia de historial y HTTP 200

### Requirement: RQ-12 Documentación AS-BUILT y diagramas

La documentación SCRUM-405 MUST actualizarse con la corrección SCRUM-407, contratos, políticas, seguridad, observabilidad, matriz E2E y diagramas fieles al código final. No MUST crearse carpeta paralela.

#### Scenario: Finalización
- **WHEN** termina la implementación
- **THEN** documentos, diagramas, inventario y evidencia coinciden con firmas y comportamiento implementados

