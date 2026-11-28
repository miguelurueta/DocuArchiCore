# SCRUM-488: cambios técnicos

Incremento sobre [SCRUM-374](../SCRUM-374-politica-terminacion-radicado/01-Resumen.md), [SCRUM-417](../SCRUM-417-gateway-politica-workflow/01-Resumen.md) y [SCRUM-428](../../../../Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/01-Resumen.md). El GET conserva las reglas de autorización, selección y preparación gestionada; transporta hasta HTTP la condición comprobada y la causa técnica disponible.

| Repositorio | Archivo afectado | Responsabilidad del incremento |
|---|---|---|
| MiApp.Models | `Models/Radicacion/Terminar/RadicationCompletionPolicyModels.cs` | Diagnóstico interno inmutable y opcional en la resolución de política. |
| MiApp.Models | `Models/Workflow/Terminar/ManagedDestinationModels.cs` | Problemas tipados del destino; transporte interno, sin excepciones en DTO público. |
| MiApp.Repository | `Repositorio/Radicacion/Terminar/RadicationCompletionPolicyRepository.cs` | Entrada diagnóstica compatible; conserva Failed/Cause con DapperCrudEngine y QueryOptions. La entrada GetAsync histórica delega. |
| MiApp.Services | `Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs` | Distingue lectura, disponibilidad, configuración y vínculo; conserva diagnóstico al remapear códigos públicos. |
| MiApp.Services | `Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs` | Conserva motivo de autorización, lookup, propietario y estructura. |
| MiApp.Services | `Service/Radicacion/Terminar/WorkflowManagedDestinationPolicyResolver.cs` | Propaga problemas de respuesta, aprobación y destino sin alterar el evaluador. |
| MiApp.Services | `Service/Radicacion/Terminar/UnavailableWorkflowTerminationPolicyGateway.cs` | Expresa capacidad no disponible mediante diagnóstico tipado. |
| MiApp.Services | `Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs` | Añade problema opcional a los rechazos compartidos; se verifica regresión preview/POST. |
| MiApp.Services | `Service/Radicacion/Terminar/Errors/RadicationCompletionPolicyErrors.cs` | Proyección controlada de metadata, correlación y mensajes funcionales detallados autorizados. |
| DocuArchi.Api | `Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs` | Conserva RequestId del host, resolución de HTTP y observabilidad segura en frontera. |

Se reutilizan `DatabaseOperationDiagnostics`, `WorkflowTerminationDiagnostic`, `WorkflowPersistenceFailure` y las fábricas existentes. Las lecturas usan filtros parametrizados, límite y cancelación. `OperationCanceledException` se propaga. No se añaden SQL al controlador/servicio, mutaciones del GET, motor de datos, serializador global, dependencia de Services en Models ni DTOs públicos nuevos.

El fallo de lectura de un proveedor no se interpreta como registro ausente: Failed y Cause se transportan fuera de AppResponses; la respuesta solo recibe descriptores permitidos. Se mantiene el remapeo público histórico, incluido 404 en lectura fallida de Radicación y 409/503 del gateway según modalidad. Véase [contrato y matriz](05-Contratos-Api.md).

El [inventario de 334 símbolos](04-Funciones.md) identifica propietarios, sobrecargas, parámetros, retornos y dependencias reales. Las pruebas y sus límites están en [07-Pruebas](07-Pruebas.md), la [matriz Docker](11-Matriz-Sintetica-Docker.md) y [mensajes detallados](12-Mensajes-Funcionales-Detallados.md). Configuración local y Production se documentan por separado; las credenciales permanecen fuera de Git.
