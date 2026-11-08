# Contratos API — SCRUM-490

| Operación | Entrada | Éxito compatible |
|---|---|---|
| POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1 | Request previo; IdPlantilla permanece ignorado por JSON y resuelto en backend | ReturnRegistraRadicacion, EstadoAsignacion, Alertas y MetadataOperativa se conservan; contexto tipado aditivo en alta documental |
| POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar | Identidad de estado y tarea opcional compatible | Misma transición, propietario y plantilla; ID concreto y dirección persistida en el contexto |
| GET /api/radicacion/pendientes/estado-activo | Claims de actor y plantilla autorizados | Estado activo con ID concreto o éxito sin activo/contexto nulo |

El casing sigue PropertyNamingPolicy=null: envoltura success/message/data/errors/meta y DTOs PascalCase. Corregir el significado publicado de IdTipoTramite es un cambio semántico acotado: el frontend lo utiliza para tipologías y debe recibir la FK concreta, nunca la clasificación. Otros consumidores requieren la misma distinción; no se renombra todo el sistema.

Ejemplo sintético del contexto esperado, no captura de un radicado operativo:

```json
{"ContextoDocumental":{"IdTipoTramite":302,"TipoPlantillaTramite":"RADICACION ENTRANTE","NombreTramite":"Trámite propio"}}
```

Dirección 2 produce RADICACION SALIENTE; nula/no soportada conserva nulo. En soporte no se inventa IdTareaWorkflow ni IdRutaWorkflow. Workflow directo usa idTareaWf/idRutaWf y no requiere este contexto RADICACION.

Los rechazos mantienen los HTTP status existentes. El catch inesperado de servicio conserva message=Error al registrar radicacion entrante y HTTP 400 de su controlador; el catch de frontera conserva message=Error inesperado al registrar radicacion entrante y HTTP 500. Se añade Code=RADICACION_REGISTRO_UNEXPECTED con UserMessage y diagnóstico controlados. El activo mantiene sus códigos de repositorio/inesperado y añade metadata de causa conocida o ausencia explícita. Nunca se serializan excepciones internas.

Flujo sin actividad inicial: se conserva HTTP 400 y el texto previo; el código aditivo es RADICACION_REGISTRO_FLUJO_SIN_INICIO con UserMessage y meta.RequestId. Stage=validation, Operation=validar-actividad-inicial-workflow, TechnicalCode=WORKFLOW_INITIAL_ACTIVITY_NOT_CONFIGURED. Véanse respuestas antes/después en 08-Matriz-E2E-Operativa.md.
