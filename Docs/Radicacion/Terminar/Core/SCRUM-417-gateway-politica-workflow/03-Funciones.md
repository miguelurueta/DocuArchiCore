# Funciones

## `WorkflowTerminationPolicyGateway.ResolveAsync`

- Repo/ruta: `MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs`.
- Firma: `Task<WorkflowTerminationPolicyResolution> ResolveAsync(WorkflowTerminationPolicyRequest request, CancellationToken cancellationToken)`.
- Parámetros: contexto confiable de estado, tarea, plantilla, tipo documental, usuario, alias y modo.
- Retorno: tarea/URI autorizada, preview gestionado completo o código funcional de falla cerrada.
- Validaciones: estructura, identidad única, coherencia usuario/alias, tarea única activa, propietario,
  IDs de ruta/actividad y relación única con Radicación.
- Dependencias: puertos read-only de preview y resolvedor gestionado.
- Errores: acceso denegado, tarea no activa, destino gestionado no disponible; excepción técnica
  sanitizada. La cancelación se propaga.
- Observabilidad: logs estructurados con `requestId`, `usuarioId`, `stage`, `errorCode` y estado.
- Pruebas: `WorkflowTerminationPolicyGatewayTests`.

## `RadicationCompletionPolicyService.BuildWorkflowPolicyAsync`

- Repo/ruta: `MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs`.
- Cambio: entrega al gateway `IdEstadoRadicado`, plantilla, tipo documental y alias Radicación ya
  resueltos por backend.
- Compatibilidad: no modifica el DTO HTTP ni acepta esos campos desde el cliente.

## `AddRadicacionTerminar`

- Repo/ruta: `DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs`.
- Cambio: registra `WorkflowTerminationPolicyGateway` scoped y el fallback gestionado mediante
  `TryAddScoped`, permitiendo sustituirlo por una capacidad completa sin registro duplicado.
