# Funciones y responsabilidades

| Función / área | Entrada | Salida y responsabilidad |
|---|---|---|
| WorkflowDocumentRequirementEvaluator.EvaluateAsync | Conector y contexto internos | Allowed, requisitos satisfechos, violaciones y razones tipadas por requisito. |
| WorkflowTerminationPreparationResolver.ResolveAsync / RequirementFailure | Comando server-only | Preparación lista o rechazo con causa; configuración precede incumplimiento. |
| CompleteWorkflowTaskService.CompleteAsync / CompleteCoreAsync | Comando con RequestId, claves y hash existentes | Conserva estado/código, diagnóstico, transacción y replay; cancela sin convertir a negocio. |
| TransitionConnectorResolver.ResolveSelectionAsync / ResolveAsync | Contexto autorizado | Conserva diagnóstico técnico; ResolveAsync no transforma fallo técnico en lista vacía. |
| WorkflowPersistenceFailure.From | QueryResult interno y operación | Excepción interna que conserva Cause; nunca expone ErrorMessage crudo. |
| Stores/queries Workflow | Parámetros actuales, alias confiable y scope existente | Misma consulta/registro; fallo técnico distinguido de éxito sin filas o concurrencia. |
| UoW MySQL / SQL Server.ExecuteAsync | Topología y delegado transaccional | Un commit o rollback; conserva primario y señales secundarias de rollback/cleanup. |
| WorkflowTerminationDiagnostics.FromException / ToMetadata | Cadena interna o diagnóstico tipado | Diccionario de textos/códigos controlados, máximo 300 caracteres; no copiar mensajes de excepción. |
| WorkflowTerminationErrorResponseFactory.Create | Resultado, RequestId y Field opcional | AppResponses con primer error estable, hasta seis detalles permitidos y Metadata descrita. |
| WorkflowTaskTerminationsController.CompleteAsync | Ruta, request actual, Idempotency-Key y claims | HTTP según catálogo, RequestId HTTP y mapping sin nuevo campo público. |
| WithNotification / LogNotificationOutcome | Resultado confirmado y alarma | Conserva éxito; descripción controlada y correlación sin registrar clave completa. |

Ubicaciones canónicas: Models/Models/Workflow/Terminar; Repository/Repositorio/Workflow/Terminar; Services/Service/Workflow/Terminar y Service/Mapping/Workflow/Terminar; API/Controllers/Workflow/Terminar e Infrastructure/DependencyInjection. No se crean métodos base del motor.
