# Diagnóstico y correlación — SCRUM-485

El servicio proyecta los motivos permitidos y conserva la causa interna en DatabaseOperationDiagnostics/excepción tipada sin serializarla ni registrarla cruda. Para causas conocidas reutiliza WorkflowTerminationDiagnostics; en ausencia de causa precisa declara la limitación. Un fallo secundario disponible se representa separado del principal; no se crean compensaciones nuevas.

La proyección distingue lectura de identidad y contexto de actividad/grupo. Un fallo del grupo conserva Operation=validar-grupo-actividad-ruta y se clasifica con WORKFLOW_ACTIVITY_QUERY_FAILED; el caso HTTP Production específico comprueba esa clasificación y la causa timeout disponible.

Cada preparación fallida de las ramas afectadas utiliza HttpContext.TraceIdentifier como meta.RequestId y en el log. Fuera de HTTP hay un identificador de correlación generado para la operación. El evento incluye Stage, Operation, ErrorCode, MetaStatus, DurationMs y usuario Gestión resuelto. No registra request completo, SQL, secretos, contenido documental ni excepción cruda.

La prueba HTTP real en Production comprueba los campos serializados, la igualdad de RequestId con el evento estructurado y ausencia de centinelas sensibles en cuerpo/logs. Incluye timeout anidado, causa desconocida, resultado fallido sin excepción, resultado con causa capturada y evidencia secundaria preservada. El detalle se obtiene por proyección controlada antes de truncar.

ERR-01/02: separación funcional/técnica y metadata. ERR-03: causa y secundaria. ERR-04: proyección segura. ERR-05: correlación observable. ERR-06: Production/Network. ERR-07: contrato público y ramas intactas. ERR-08: pruebas ejecutadas. La aprobación por requisito exige rutas y hashes en architecture-review.json.apiErrorReview; este documento no sustituye esa revisión ni marca pruebas omitidas como passed.
