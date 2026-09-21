# Funciones

| Funcion | Entrada | Retorno / error | Provider |
|---|---|---|---|
| `Obtener` | contexto normalizado | estrategia unica; desconocido/duplicado deterministico | No aplica |
| `Validar` | request y version | campo invalido o `null` | No aplica |
| `ResolverAsync` | request, aliases, requestId y usuario | `ContextoTipologiaResuelto` | resolver existente |
| `ConsultarAsync` | request, contexto resuelto y version | filas, politica y fuente | operacion existente por contexto |
| `SolicitaListaTipologiasDocumentalesAsync` | request V1 | arreglo deduplicado | estrategia seleccionada |
| `SolicitaListaTipologiasDocumentalesV2Async` | request V2 | objeto V2 | estrategia seleccionada |

Radicacion llama su consulta; Workflow y Gestion Respuesta comparten la consulta Workflow; Produccion, TRD y Migracion conservan sus operaciones. Las excepciones se registran internamente y se traducen al error catalogado.
