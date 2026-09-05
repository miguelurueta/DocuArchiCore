# Prompt 03 — Motor de transición atómica WF y DA

## CONTEXTO

La terminación de una tarea de Workflow puede cerrar el estado activo, crear una tarea sucesora y, para las rutas configuradas, cambiar también el estado de Radicación (DA). El legado ejecuta partes de esta operación mediante conexiones separadas, con riesgo de confirmar Workflow y fallar después en DA. Este corte establece un único contrato de escritura que elimina esa inconsistencia cuando la infraestructura permite una transacción local compartida.

La exploración ya identificó alias lógicos distintos (`WF` y `DA`) y una topología variable por ambiente. Por tanto, la atomicidad no se presume: debe probarse por alias efectivo, conexión y privilegios reales antes de habilitar escritura.

## ROL ESPERADO

Actúa como arquitecto de persistencia y desarrollador backend senior .NET 10/MySQL. Implementa el motor de transición de escritura sólo cuando las compuertas `G-01` (prueba real de transacción cruzada y política D-01) y `G-04` (contrato D-05 de idempotencia y concurrencia) estén cumplidas y trazables. Inspecciona patrones de la solución antes de modificar código; no copies el motor, SQL o componentes del repositorio legado.

## OBJETIVO

Implementar `CompleteWorkflowTaskService` y un coordinador de persistencia transaccional para una transición `Normal`: cerrar una única tarea activa, crear una única tarea sucesora y actualizar Radicación si la configuración efectiva lo exige, todo en una operación atómica.

El comando recibe un identificador de tarea, conector seleccionado, token de concurrencia e idempotency key. Resuelve nuevamente tarea, conector, autorización y reglas en servidor; nunca acepta desde el cliente alias, usuario efectivo, destino, ruta, actividad, permisos ni SQL.

## ALCANCE Y FLUJO CANONICO

Implementar el flujo siguiente sólo para conectores `Normal` aprobados por los Prompts 01 y 02:

```text
claims + idTarea + idConector + tokenVersion + idempotencyKey
  -> validar request, usuario, G-01 y G-04
  -> resolver tarea activa, ruta efectiva, conector y reglas vigentes
  -> adquirir conexión única elegible para WF y DA
  -> BEGIN
       verificar idempotencia y bloqueo/estado/token esperado
       cerrar estado de tarea activo (update condicional)
       crear una única tarea sucesora normal
       actualizar estado DA si la configuración efectiva lo requiere
       persistir auditoría e idempotencia
     COMMIT
  -> devolver resultado confirmado
```

El corte no ejecuta scripts, eventos dinámicos, envío de correo, publicación, despacho de outbox ni `FINALIZAR`. `Final` se difiere al Prompt 05. `Automatico` y `Reasignacion` se rechazan hasta disponer de sus políticas y contratos propios; no se habilitan automáticamente con el Prompt 05.

`WorkflowManagedDestination` del Prompt 00 es una variante de `Normal`, no un
`Automatico`. Para esta rama, el request incluye `policyVersion` y un selector de
destino opaco emitido por la política; para la selección manual incluye `idConector`.
Las dos formas son mutuamente excluyentes. El backend recalcula la política, el
conector y el destino usando el `idTarea` real antes de abrir la transacción.

## RUTAS CANONICAS DEL MULTI-REPO

Ubicar cada responsabilidad en la capa correspondiente:

- Controller: `DocuArchi.Api/Controllers/Workflow/Terminar/`.
- DTOs HTTP: `MiApp.DTOs/DTOs/Workflow/Terminar/`.
- Modelos de comando/resultado: `MiApp.Models/Models/Workflow/Terminar/`.
- Servicio y coordinador: `MiApp.Services/Service/Workflow/Terminar/`.
- Repositorios y unidad de trabajo: `MiApp.Repository/Repositorio/Workflow/Terminar/`.
- DI modular: `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`.
- Pruebas focales: en el proyecto de pruebas existente, por ejemplo `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`.

La plantilla multi-repo exigida es `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`, `MiApp.Models/Models/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/` y `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`. Para esta funcionalidad, `<Dominio>/<Componente>` se materializa como `Workflow/Terminar`.

## RESTRICCIONES CRITICAS

- Usar .NET 10, C#, `async/await` y propagar `CancellationToken` por controller, service, repositorios y transacción.
- `AtomicRequired` requiere una sola `MySqlConnection`, una sola `MySqlTransaction` y tablas calificadas por base/esquema cuando WF y DA estén en bases distintas del mismo servidor. Dos conexiones, dos commits o una compensación manual no son atómicos y no están permitidos en este modo.
- Antes de la primera escritura validar la elegibilidad real: alias efectivo, servidor, base/esquema, conexión compartida, permisos de ambas tablas y prueba automatizada de rollback completo. Si no se cumple, devolver `WORKFLOW_ATOMICITY_UNAVAILABLE` sin mutar datos.
- `EventualConsistency` sólo puede existir como política explícita aprobada por `D-01`, parametrizada por ruta/tenant y auditada. No es fallback automático de `AtomicRequired` y no se implementa en este corte sin decisión documentada.
- Todo update de estado, auditoría e idempotencia debe ser condicional y verificar filas afectadas. Cero o más de una fila esperada implica rollback y conflicto controlado.
- No usar WebForms, `Session`, `HttpContext.Current`, `ConfigurationManager`, `DataTable`, `dynamic`, código compilado en ejecución, `VBCodeProvider`, dependencias del legado ni reglas `if` por ruta.
- Usar consultas parametrizadas y metadatos confiables/allowlist. Está prohibido construir sentencias con valores externos o identificadores controlados por el cliente.
- No iniciar transacción ni hacer escrituras antes de resolver autorización, tarea activa, ruta efectiva, conector y reglas. Un fallo funcional deja intactos Workflow, DA, auditoría e idempotencia.
- El controller usa `[ApiController]`, `[Authorize]` y `AppResponses<T>`. **No SQL, no acceso directo a repositorios; delegar a service/use case.**

## CONTRATO HTTP Y OPENAPI

Exponer y documentar en Swagger/OpenAPI:

`POST /api/workflow/tareas/{idTarea}/terminaciones`

El request manual incluye `idConector`, `tokenVersion` y los datos funcionales que el Prompt 02 permita para validar reglas. La rama de destino gestionado incluye `policyVersion`, `managedDestinationPreviewToken` y `tokenVersion`; no acepta `idConector`, usuario ni destino proporcionados por el cliente. `Idempotency-Key` llega como header obligatorio y se asocia a usuario, tarea y operación. No recibir alias, usuario, destino, ruta, actividad, estado ni decisión de consistencia desde cliente.

El response `200`/`201` devuelve `AppResponses<T>` con id de tarea cerrada, tarea sucesora cuando exista, estado de sincronización DA, modo de consistencia aplicado e identificador de auditoría seguros. Declarar `ProducesResponseType` y documentar `400`, `401`, `403`, `404`, `409`, `422`, `500` y `503` cuando apliquen.

Repetir la misma idempotency key con el mismo usuario, tarea y payload compatible devuelve el resultado original sin una segunda transición. Una solicitud con una key nueva para una tarea ya cerrada devuelve conflicto controlado; una misma key con payload incompatible se rechaza también de forma controlada.

## ERRORES, SEGURIDAD Y OBSERVABILIDAD

Aplicar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`. Cada error funcional debe devolver `Code` estable, `UserMessage` seguro y `requestId`/meta de correlación. **No ex.Message crudo hacia frontend**: nunca exponer excepciones, stack trace, rutas internas, SQL, detalles de conexión o secretos; devolver mensaje sanitizado y `UserMessage`.

Definir o registrar códigos equivalentes a:

- `WORKFLOW_ATOMICITY_UNAVAILABLE` → 503, sin escrituras.
- `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` → 404.
- `WORKFLOW_TASK_ACCESS_DENIED` → 403.
- `WORKFLOW_CONNECTOR_NOT_AVAILABLE` y `WORKFLOW_TRANSITION_KIND_NOT_SUPPORTED` → 409/422.
- `WORKFLOW_RULE_VALIDATION_FAILED` → 422.
- `WORKFLOW_TASK_CONCURRENCY_CONFLICT` → 409.
- `WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD` → 409.
- `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` o `WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID` → 409/422, sin escrituras.
- `WORKFLOW_TRANSACTION_UNEXPECTED_ERROR` → 500, con rollback y mensaje genérico.

Registrar logs estructurados por fase/stage (`Preconditions`, `Resolve`, `Begin`, `CloseTask`, `CreateSuccessor`, `UpdateRadicacion`, `Audit`, `Commit`, `Rollback`) con `requestId`, `usuarioId`, alias lógico permitido, identificadores no sensibles, `durationMs`, `errorCode` y `metaStatus`. `Sanitizacion` prohíbe registrar tokens, passwords, connection strings, contenido documental y SQL sensible; tampoco registrar el request completo, secretos o datos personales innecesarios.

## PERSISTENCIA, CONCURRENCIA E IDEMPOTENCIA

Definir contratos explícitos, por ejemplo `IWorkflowTransitionUnitOfWork`, `IWorkflowTransitionRepository`, `IRadicacionTransitionRepository`, `IWorkflowIdempotencyRepository` e `ICompleteWorkflowTaskService`. La unidad de trabajo es dueña de abrir, confirmar y revertir una única conexión/transacción compartida; repositorios reciben esa conexión y transacción, no crean otras en forma implícita.

Para CRUD convencional usar `DapperCrudEngine` y `QueryOptions` conforme al patrón vigente. Las operaciones compuestas de transición, lock y estados condicionales pueden usar Dapper parametrizado en repositorios especializados, explicando en la documentación por qué no corresponden a CRUD genérico. No permitir interpolación de entradas de usuario en consultas.

La consistencia se debe comprobar con condiciones persistidas, no sólo en memoria:

1. Bloqueo o compare-and-swap de la tarea activa con `tokenVersion`/estado esperado.
2. Cierre condicional de exactamente una tarea activa.
3. Inserción única de la sucesora, vinculada a la transición/auditoría.
4. Actualización DA dentro de la misma transacción sólo cuando configuración lo ordena.
5. Registro de auditoría e idempotencia antes de `COMMIT`.
6. Ante excepción, cancelación o conteo inesperado, `ROLLBACK` completo y sin efectos secundarios posteriores.

Registrar DI en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; este módulo usa `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs` y expone `AddWorkflowTerminar(IServiceCollection services, IConfiguration configuration)`.

En `Program.cs` sólo se permite la llamada de alto nivel `builder.Services.Add<Modulo>(builder.Configuration)`; para este módulo, `builder.Services.AddWorkflowTerminar(builder.Configuration)`. Las dependencias concretas se mantienen dentro de la extensión. No usar `BuildServiceProvider`, service locator ni registro monolítico.

## DOCUMENTACION TECNICA

Antes de documentar, ubicar documentación existente de Workflow/Terminar y actualizar documentación existente que describa transiciones, consistencia o Radicación; si no se encuentra, solicitar ruta al usuario antes de crear documentación paralela. Usar la ruta canónica `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`; para este cambio, `Docs/Workflow/Terminar/Core/SCRUM-377-motor-transaccion-atomica-terminar-tarea/`.

Incluir `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `03-Funciones.md`, `04-Contratos.md`, `05-Pruebas.md`, `06-Observabilidad.md` y `09-Riesgos-Y-Compatibilidad.md`. Para el estándar end-to-end agregar o actualizar `02-Modelo-De-Requerimientos.md`, `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`.

`03-Funciones.md` debe registrar por cada función pública sus parámetros, retorno, errores, autorización, lecturas/escrituras, transacción y comportamiento ante rollback. Documentar también la prueba de atomicidad G-01, los alias efectivos sin secretos, los criterios de G-04 y la tabla de decisiones para `AtomicRequired`/`EventualConsistency`.

## PRUEBAS OBLIGATORIAS

Agregar pruebas unitarias, de integración focales y de base de datos transaccional según convenciones vigentes. Cubrir como mínimo:

1. Transición `Normal` exitosa: un cierre, una sucesora, DA cuando aplique, auditoría e idempotencia.
2. Usuario no autorizado, tarea inexistente/inactiva, conector no disponible y regla incumplida: cero escrituras.
3. Token/estado obsoleto y dos solicitudes paralelas: un único cierre, una única sucesora y conflicto controlado para la otra.
4. Doble reintento con la misma idempotency key: resultado original sin duplicar; misma key con payload distinto: conflicto.
5. Fallo inducido después de cerrar WF y antes de actualizar DA: rollback completo y ninguna auditoría/idempotencia confirmada.
6. Conexión/alias no elegible o privilegios insuficientes: `WORKFLOW_ATOMICITY_UNAVAILABLE` antes de mutar.
7. Prueba real de una conexión escribiendo WF y DA seguida de rollback, verificando ambas tablas para cada topología habilitada.
8. Destino gestionado válido: recalcula política y destino, usa `idTarea` real y ejecuta una sola transición `Normal`; token o política obsoletos no escriben.
9. Conector final, automático no gestionado o reasignación: rechazo controlado sin cerrar tarea.
9. Cancelación durante la operación y excepción inesperada: rollback, respuesta sanitizada y sin eventos/correos/outbox.

Ejecutar `dotnet build` sobre la solución o proyectos impactados y `dotnet test` sobre pruebas unit y focales/afectadas. Reportar comandos reales, resultado, número de pruebas y toda limitación reproducible de infraestructura.

## CRITERIOS DE ACEPTACION

- El endpoint autenticado usa `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI con contrato y códigos HTTP documentados.
- La transición normal se ejecuta sólo tras resolver en servidor tarea, ruta efectiva, conector, reglas, permisos y compuertas G-01/G-04.
- `AtomicRequired` confirma o revierte conjuntamente WF, DA, auditoría e idempotencia mediante una única conexión/transacción; ante cualquier falla no queda estado parcial.
- Sin elegibilidad de transacción cruzada se rechaza antes de escribir; no existe fallback silencioso ni doble commit.
- Concurrencia e idempotencia persisten una única transición y entregan resultados/conflictos controlados.
- Final, automático y reasignación no producen cierre accidental en este corte.
- Repositorios usan `DapperCrudEngine` y `QueryOptions` donde aplican, y consultas parametrizadas especializadas para el flujo compuesto.
- Errores, `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, logs y métricas cumplen los contratos definidos sin filtrar datos sensibles.
- DI modular, documentación técnica, diagramas, `dotnet build` y pruebas unit/focales quedan actualizados.

## ENTREGABLE FINAL

Entregar:

1. Archivos creados/modificados con ruta física y responsabilidad.
2. Contrato HTTP, request/response, códigos de error e idempotency key.
3. Diseño de unidad de trabajo y evidencia de la política `AtomicRequired`/G-01/G-04.
4. Explicación de locks, conteos condicionales, rollback e idempotencia.
5. Resultado de `dotnet build` y `dotnet test`, con pruebas ejecutadas y limitaciones.
6. Enlaces a documentación/diagramas, riesgos abiertos y alcance diferido a los Prompts 04 y 05.
