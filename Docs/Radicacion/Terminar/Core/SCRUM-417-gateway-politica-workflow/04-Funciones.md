# Funciones

## `WorkflowTerminationPolicyGateway.ResolveAsync`

- Ruta: `MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs`.
- Repo/clase: `MiApp.Services`, `WorkflowTerminationPolicyGateway`.
- Firma: `Task<WorkflowTerminationPolicyResolution> ResolveAsync(WorkflowTerminationPolicyRequest request, CancellationToken cancellationToken)`.
- Responsabilidad: revalidar identidad, tarea activa, propietario y relación Radicación antes de resolver el siguiente paso.
- Parametros: request interno con IDs/alias confiables y token de cancelación.
- Retorno: tarea y URI autorizadas, resolución gestionada completa o falla tipada.
- Errores: acceso denegado, tarea no activa, relación inválida, destino gestionado no disponible y error técnico sanitizado.
- Validaciones: valores positivos, alias presentes, identidad única, propietario efectivo y coincidencia exacta de estado.
- Dependencias: tres puertos read-only y el resolvedor gestionado.
- Observabilidad: logs estructurados por `requestId`, usuario, fase y código; sin datos sensibles.
- Pruebas: `WorkflowTerminationPolicyGatewayTests`.

## `RadicationCompletionPolicyService.BuildWorkflowPolicyAsync`

- Ruta: `MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs`.
- Firma: método interno asíncrono de construcción de política Workflow.
- Responsabilidad: construir el request interno exclusivamente con valores resueltos por backend.
- Parametros: registro autorizado, identidad, alias y cancelación.
- Retorno: fragmento Workflow de la política o error funcional tipado.
- Errores: conserva catálogo/factory existente y mensajes seguros.
- Dependencias: `IWorkflowTerminationPolicyGateway`.
- Observabilidad: conserva `requestId`, etapa y estado de la política.
- Pruebas: `RadicationCompletionPolicyTests` captura y verifica el contexto completo.

## `AddRadicacionTerminar`

- Ruta: `DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs`.
- Firma: extension method modular de registro de Radicación/Terminar.
- Responsabilidad: registrar gateway real y fallback gestionado con lifetime scoped.
- Parametros: colección de servicios y configuración vigente.
- Retorno: colección de servicios compuesta.
- Errores: una dependencia faltante falla durante resolución del grafo de prueba.
- Dependencias: Services y repositories ya registrados por los módulos propietarios.
- Observabilidad: no emite logs; la resolución se valida en pruebas DI.
- Pruebas: resolución completa para MySQL y SQL Server.
