# Diagnóstico y correlación — SCRUM-485

Actualización vigente de expediente relacionado: el alta exige selección si obliga_exp_radicado=1, valida cualquier ID informado y persiste el código resuelto desde DA. Conserva ausencia opcional, cero dinámico, modos de envío y contrato HTTP. Resultado final: 304 focales y 24 SQL local aprobadas; API completa con login real valida cinco rechazos sin altas ni cambios del0113. LEG68 y DOC447 símbolos/cuatro diagramas/ocho casos. [Detalle, evidencia y límites](26-Expediente-Relacionado-Obligatorio-Y-Validado.md).

Las ejecuciones anteriores se conservan como antecedentes de sus respectivas fuentes y alcances.


Actualización vigente de soporte documental, 2026-11-03: modalidad backend 3 omite solicitud y auditoría de respuesta, confirma plantilla 7 atómicamente y emite advertencia no bloqueante si requiere_respuesta=1. Código probado con 234 focales y 22 MySQL local; cinco omisiones de entorno explícitas. E2E 2600456700112 comparada con 0110: alta, pendiente, toma, política, cierre y replay, estado final 2 sin tarea ni respuesta. La política se habilitó solo en el proceso temporal de prueba. Inventario: 380 símbolos/17 archivos, cuatro diagramas/siete casos; LEG: 63 miembros. [Detalle, comandos, evidencias y límites](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md).

Los resultados anteriores que siguen son antecedentes de sus respectivas ejecuciones; no sustituyen esta validación vigente.


El servicio proyecta los motivos permitidos y conserva la causa interna en DatabaseOperationDiagnostics/excepción tipada sin serializarla ni registrarla cruda. Para causas conocidas reutiliza WorkflowTerminationDiagnostics; en ausencia de causa precisa declara la limitación. Un fallo secundario disponible se representa separado del principal; no se crean compensaciones nuevas.

La proyección distingue lectura de identidad y contexto de actividad/grupo. Un fallo del grupo conserva Operation=validar-grupo-actividad-ruta y se clasifica con WORKFLOW_ACTIVITY_QUERY_FAILED; el caso HTTP Production específico comprueba esa clasificación y la causa timeout disponible.

Cada preparación fallida de las ramas afectadas utiliza HttpContext.TraceIdentifier como meta.RequestId y en el log. Fuera de HTTP hay un identificador de correlación generado para la operación. El evento incluye Stage, Operation, ErrorCode, MetaStatus, DurationMs y usuario Gestión resuelto. No registra request completo, SQL, secretos, contenido documental ni excepción cruda.

La prueba HTTP real en Production comprueba los campos serializados, la igualdad de RequestId con el evento estructurado y ausencia de centinelas sensibles en cuerpo/logs. Incluye timeout anidado, causa desconocida, resultado fallido sin excepción, resultado con causa capturada y evidencia secundaria preservada. El detalle se obtiene por proyección controlada antes de truncar.

ERR-01/02: separación funcional/técnica y metadata. ERR-03: causa y secundaria. ERR-04: proyección segura. ERR-05: correlación observable. ERR-06: Production/Network. ERR-07: contrato público y ramas intactas. ERR-08: pruebas ejecutadas. La aprobación por requisito exige rutas y hashes en architecture-review.json.apiErrorReview; este documento no sustituye esa revisión ni marca pruebas omitidas como passed.

## Ampliación implementada — 2026-11-02

Las ramas ampliadas conservan causa interna mediante DatabaseOperationDiagnostics y proyectan una lista permitida de tipos/códigos existentes. La proyección no lee ex.Message para publicar el diagnóstico. Se separa commit intentado/confirmado y errores secundarios de rollback/dispose. El evento RegistrarEventoFalloAlta usa el mismo RequestId del cuerpo HTTP y registra Stage, Operation, ErrorCode, MetaStatus, DurationMs y UsuarioId.

Los métodos anteriores de alta y vínculo continúan devolviendo AppResponses fallido. Las capacidades diagnósticas solo amplían el contrato interno y no son DTOs HTTP. Un consumidor anterior sin capacidad conserva su camino; el servicio productivo usa la capacidad disponible. La auditoría de dominio CAMPOS/desc_op se escribe en su tabla, no en logs técnicos. Los casos de test usan sentinelas y nunca publican credenciales reales.
