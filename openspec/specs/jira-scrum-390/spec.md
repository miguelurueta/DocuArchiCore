# jira-scrum-390 Specification

## Purpose
TBD - created by archiving change scrum-390-implementacion-preview. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Endpoint autenticado de preview
El host MUST exponer `GET /api/workflow/tareas/{idTarea}/transiciones` con `[ApiController]`, `[Authorize]`, `CancellationToken`, Swagger y `AppResponses<WorkflowTransitionPreviewDto>`.

#### Scenario: Preview exitoso
- **WHEN** un principal autenticado consulta un `idTarea` positivo que puede visualizar
- **THEN** el endpoint responde `200` con tarea, ruta efectiva, token opaco y transiciones autorizadas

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
Los errores MUST usar catalogo/factory y devolver `Code`, `UserMessage` y `requestId` seguros para `400`, `403`, `404`, `409` y `500`; `401` pertenece al middleware de autorizacion.

#### Scenario: Excepcion de infraestructura
- **WHEN** una consulta falla con detalles de SQL, ruta, token o conexion
- **THEN** se responde `500 WORKFLOW_PREVIEW_UNEXPECTED_ERROR` sin filtrar el detalle sensible

### Requirement: RQ-11 Solo lectura y cancelacion
El flujo MUST propagar `CancellationToken` y MUST NOT insertar, actualizar o eliminar datos, abrir transacciones de escritura, ejecutar eventos, correo, auditoria u outbox.

#### Scenario: Solicitud cancelada
- **WHEN** se cancela la solicitud durante una lectura
- **THEN** la cancelacion se propaga sin iniciar efectos externos ni escrituras

### Requirement: RQ-12 Composicion modular
Las dependencias nuevas MUST registrarse una sola vez en `WorkflowTerminarServiceCollectionExtensions.AddWorkflowTerminar`; `Program.cs` solo MUST invocar esa extension.

#### Scenario: Resolucion por DI
- **WHEN** se construye el contenedor del host
- **THEN** controller, servicio, autorizacion y repositorios se resuelven con lifetime scoped

### Requirement: RQ-13 Pruebas y evidencia
La implementacion MUST cubrir entrada invalida, inactividad, acceso denegado, Ruta, Flujo, lista vacia, configuracion incompleta, token opaco, SQL parametrizado, cancelacion y ausencia de escrituras.

#### Scenario: Validacion de cierre
- **WHEN** se ejecutan build, pruebas focales, contrato, DI e inventario E2E
- **THEN** los resultados reales y cualquier bloqueo quedan documentados sin simular exito

### Requirement: RQ-14 Trazabilidad y reglas backend
La propuesta, diseno, tareas y documentacion MUST mantener trazabilidad con SCRUM-390, `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Revision arquitectonica
- **WHEN** se revisa el cambio antes de publicar
- **THEN** cada pieza, requisito, prueba y repositorio impactado tiene evidencia verificable

