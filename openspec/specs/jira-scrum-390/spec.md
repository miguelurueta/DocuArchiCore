# jira-scrum-390 Specification

## Purpose
Definir el contrato, las reglas de autorización, la composición y la evidencia verificable del preview de transiciones Workflow publicado exclusivamente por `DocuArchi.Api`.
## Requirements
### Requirement: RQ-01 Endpoint autenticado de preview
`DocuArchi.Api` MUST exponer exclusivamente `GET /api/workflow/tareas/{idTarea}/transiciones` con `[ApiController]`, `[Authorize]`, `CancellationToken`, Swagger y `AppResponses<WorkflowTransitionPreviewDto>`. `DocuArchiCore` MUST NOT publicar un controller ejecutable equivalente ni actuar como proxy para esta operación.

#### Scenario: Preview exitoso
- **WHEN** un principal autenticado consulta en `DocuArchi.Api` un `idTarea` positivo que puede visualizar
- **THEN** el endpoint responde `200` con tarea, ruta efectiva, token opaco y transiciones autorizadas

#### Scenario: Solicitud sin autenticación
- **WHEN** un cliente sin principal autenticado consulta el endpoint en `DocuArchi.Api`
- **THEN** el middleware de autorización responde `401` antes de ejecutar el servicio

#### Scenario: Ausencia de host o proxy duplicado
- **WHEN** se inspeccionan los endpoints compilados y la configuración HTTP
- **THEN** el controller pertenece al assembly `DocuArchi.Api` y no existe controller equivalente ni proxy en `DocuArchiCore`

### Requirement: RQ-02 Entrada minima y contexto confiable
El navegador MUST aportar solamente `idTarea`; usuario Workflow, grupo, alias, ruta y actividad MUST resolverse desde claims normalizados y persistencia confiable.

#### Scenario: Datos tecnicos enviados por cliente
- **WHEN** el cliente intenta aportar usuario, grupo, alias o ruta por query, body o header funcional
- **THEN** el contrato no enlaza ni consume esos valores

### Requirement: RQ-03 Tarea seleccionada y activa
La tarea MUST considerarse activa solo con `FECHA_SELECCION IS NOT NULL`, `FECHA_FIN IS NULL` y `ESTADO_TAREA = 0`, usando ruta y actividad del estado activo.

#### Scenario: Tarea cerrada o no seleccionada
- **WHEN** no existe exactamente un estado activo para `idTarea`
- **THEN** se responde `404 WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE`

### Requirement: RQ-04 Autorizacion del propietario efectivo
El servicio MUST comparar el usuario Workflow autenticado con el propietario efectivo del estado activo antes de consultar conectores.

#### Scenario: Tarea de otro usuario
- **WHEN** la tarea activa pertenece a otro usuario Workflow
- **THEN** se responde `403 WORKFLOW_TASK_ACCESS_DENIED` y no se consulta ningun conector

### Requirement: RQ-05 Procedencia Ruta o Flujo
`ConnectorSource` MUST ser `Ruta` cuando `FLUJO_TRABAJO_WF = 0` y `Flujo` cuando sea mayor que cero; no representa `TransitionKind`.

#### Scenario: Configuracion sin fuente comprobable
- **WHEN** no puede resolverse de manera univoca la procedencia o una regla necesaria
- **THEN** se responde `409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`

### Requirement: RQ-06 Filtros de conectores Ruta
Los conectores Ruta MUST filtrarse por grupo efectivo, actividad origen del estado activo, ruta efectiva y actividad destino de la misma ruta.

#### Scenario: Conector de otro grupo o ruta
- **WHEN** existe un conector que no coincide con grupo, actividad o ruta efectivos
- **THEN** ese conector no aparece en la respuesta

### Requirement: RQ-07 Filtros de conectores Flujo
Los conectores Flujo MUST filtrarse por flujo, actividad de flujo fuente y usuario Workflow fuente cuando la configuracion lo restrinja.

#### Scenario: Restriccion de usuario fuente
- **WHEN** un conector esta asignado a otro usuario Workflow fuente
- **THEN** ese conector no aparece en la respuesta

### Requirement: RQ-08 Contrato publico minimo y seguro
La respuesta MUST exponer `idTarea`, `estadoTarea`, `tokenVersion`, `rutaEfectiva` y `transiciones` con destino seguro, permiso y requisitos comprobados. MUST NOT exponer prioridad, `TransitionKind`, `anexoObligatorio`, SQL, tablas, alias ni usuarios/grupos destino.

#### Scenario: Lista autorizada vacia
- **WHEN** la tarea es visible pero no tiene conectores autorizados
- **THEN** se responde `200` con `transiciones: []` sin inferir finalizacion

### Requirement: RQ-09 Token de version opaco
`tokenVersion` MUST derivarse del estado persistido sin devolver `id_Estado` crudo ni incluir alias o datos de infraestructura.

#### Scenario: Token emitido
- **WHEN** se construye un preview valido
- **THEN** el token no coincide con el identificador numerico crudo y tiene formato opaco estable

### Requirement: RQ-10 Errores sanitizados
Las respuestas MUST usar identificadores de solicitud seguros; los errores MUST usar catálogo/factory y devolver `Code`, `UserMessage` y `requestId` sanitizados para `400`, `403`, `404`, `409` y `500`; `401` pertenece al middleware de autorización.

#### Scenario: Excepcion de infraestructura
- **WHEN** una consulta falla con detalles de SQL, ruta, token o conexión
- **THEN** se responde `500 WORKFLOW_PREVIEW_UNEXPECTED_ERROR` sin filtrar el detalle sensible y con un `requestId` seguro

#### Scenario: Identificador HTTP no seguro
- **WHEN** el contexto HTTP entrega un identificador vacío o con caracteres fuera de la convención permitida
- **THEN** la respuesta usa un identificador generado con formato seguro en lugar de publicar el valor recibido

### Requirement: RQ-11 Solo lectura y cancelacion
El flujo MUST propagar `CancellationToken` y MUST NOT insertar, actualizar o eliminar datos, abrir transacciones de escritura, ejecutar eventos, correo, auditoria u outbox.

#### Scenario: Solicitud cancelada
- **WHEN** se cancela la solicitud durante una lectura
- **THEN** la cancelacion se propaga sin iniciar efectos externos ni escrituras

### Requirement: RQ-12 Composicion modular
Las dependencias preview MUST registrarse una sola vez en `DocuArchi.Api.Infrastructure.DependencyInjection.WorkflowTerminarServiceCollectionExtensions.AddWorkflowTerminar`; `DocuArchi.Api/Program.cs` solo MUST invocar esa extensión. La composición MUST reutilizar `ICurrentUserService` y el `IWorkflowDatabaseDialect` seleccionado por `DbEngine`, sin registrar un dialecto fijo adicional.

#### Scenario: Resolucion por DI
- **WHEN** se construye el contenedor de `DocuArchi.Api` con `DbEngine=mysql` o `DbEngine=sqlserver`
- **THEN** controller, servicio, autorización y repositorios se resuelven con lifetime scoped usando el dialecto configurado

#### Scenario: Motor ausente o no soportado
- **WHEN** `DbEngine` falta o no es `mysql` ni `sqlserver`
- **THEN** la composición falla cerrada sin seleccionar un dialecto implícito

### Requirement: RQ-13 Pruebas y evidencia
La implementación MUST cubrir entrada inválida, inactividad, acceso denegado, Ruta, Flujo, lista vacía, configuración incompleta, token opaco, SQL parametrizado, cancelación, ausencia de escrituras, assembly del controller, composición DI, Swagger, `401` sin autenticación y ausencia del controller duplicado.

#### Scenario: Validacion de cierre
- **WHEN** se ejecutan build de `DocuArchi.Api`, pruebas focales de contrato, servicio y DI, y verificaciones HTTP/OpenAPI
- **THEN** los resultados reales y cualquier bloqueo quedan documentados sin simular éxito

### Requirement: RQ-14 Trazabilidad y reglas backend
La propuesta, diseno, tareas y documentacion MUST mantener trazabilidad con SCRUM-390, `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Revision arquitectonica
- **WHEN** se revisa el cambio antes de publicar
- **THEN** cada pieza, requisito, prueba y repositorio impactado tiene evidencia verificable
