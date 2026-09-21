# Modelo de requerimientos

| Regla | Comportamiento vigente |
|---|---|
| Contexto explicito | Es obligatorio, canonico e independiente de los IDs auxiliares. |
| RADICACION V2 | Requiere `idTipoTramite` y direccion canonica. |
| WORKFLOW | Acepta tramite directo o resuelve tarea/ruta segun SCRUM-304/309. |
| GESTION_RESPUESTA | Requiere `idTareaWf`; `idRutaWf` es opcional y verificable. |
| Compatibilidad | V1 continua como arreglo; V2 conserva objeto, flags y fuente. |
| Extensibilidad | Un contexto nuevo implementa la interfaz y se registra en DI. |
| Seguridad | Los errores publicos usan catalogo y `requestId`; el detalle tecnico queda en logs. |

No se crea un provider SQL nuevo: las estrategias reutilizan las operaciones de SCRUM-393 y el resolver Workflow existente.
