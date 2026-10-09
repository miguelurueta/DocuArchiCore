## MODIFIED Requirements

### Requirement: RQ-01 Endpoint autenticado de preview
`DocuArchi.Api` MUST exponer exclusivamente `GET /api/workflow/tareas/{idTarea}/transiciones` con `[ApiController]`, `[Authorize]`, `CancellationToken`, Swagger y `AppResponses<WorkflowTransitionPreviewDto>`. `DocuArchiCore` MUST NOT publicar un controller ejecutable equivalente ni actuar como proxy para esta operación.

#### Scenario: Preview exitoso desde la API pública
- **WHEN** un principal autenticado consulta en `DocuArchi.Api` un `idTarea` positivo que puede visualizar
- **THEN** el endpoint responde `200` con tarea, ruta efectiva, token opaco y transiciones autorizadas

#### Scenario: Solicitud sin autenticación
- **WHEN** un cliente sin principal autenticado consulta el endpoint en `DocuArchi.Api`
- **THEN** el middleware de autorización responde `401` antes de ejecutar el servicio

#### Scenario: Ausencia de host o proxy duplicado
- **WHEN** se inspeccionan los endpoints compilados y la configuración HTTP
- **THEN** el controller pertenece al assembly `DocuArchi.Api` y no existe controller equivalente ni proxy en `DocuArchiCore`

### Requirement: RQ-10 Errores sanitizados
Las respuestas MUST usar identificadores de solicitud seguros; los errores MUST usar catálogo/factory y devolver `Code`, `UserMessage` y `requestId` sanitizados para `400`, `403`, `404`, `409` y `500`; `401` pertenece al middleware de autorización.

#### Scenario: Excepcion de infraestructura
- **WHEN** una consulta falla con detalles de SQL, ruta, token o conexión
- **THEN** se responde `500 WORKFLOW_PREVIEW_UNEXPECTED_ERROR` sin filtrar el detalle sensible y con un `requestId` seguro

#### Scenario: Identificador HTTP no seguro
- **WHEN** el contexto HTTP entrega un identificador vacío o con caracteres fuera de la convención permitida
- **THEN** la respuesta usa un identificador generado con formato seguro en lugar de publicar el valor recibido

### Requirement: RQ-12 Composicion modular
Las dependencias preview MUST registrarse una sola vez en `DocuArchi.Api.Infrastructure.DependencyInjection.WorkflowTerminarServiceCollectionExtensions.AddWorkflowTerminar`; `DocuArchi.Api/Program.cs` solo MUST invocar esa extensión. La composición MUST reutilizar `ICurrentUserService` y el `IWorkflowDatabaseDialect` seleccionado por `DbEngine`, sin registrar un dialecto fijo adicional.

#### Scenario: Resolucion por DI para MySQL o SQL Server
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
