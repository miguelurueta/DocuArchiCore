# Regla de diagnóstico de errores API

Fuente normativa única de ERR-01 a ERR-08. Aplica al crear APIs o modificar explícitamente su contrato o manejo de errores. Una referencia a almacenamiento, un incidente, tooling o documentación no activa por sí sola esta regla. Las APIs existentes se adaptan al tocar ese comportamiento; no se exige migración general ni una utilidad runtime nueva.

| ID | Requisito |
|---|---|
| ERR-01 | Separar código público estable, mensaje funcional y diagnóstico técnico. En AppResponses conservar errors[].Code, errors[].UserMessage y meta.RequestId; preservar el significado de message. |
| ERR-02 | Publicar contexto técnico útil y sanitizado en respuesta HTTP: etapa, operación, código técnico y detalle disponibles. Convención aditiva: meta.Metadata.Stage, Operation, TechnicalCode, TechnicalDetail. No inventar información desconocida ni repetir un código genérico como supuesta causa. |
| ERR-03 | Preservar la causa disponible y su cadena entre repositorio, servicio y frontera HTTP, incluidos resultados fallidos sin excepción. Distinguir causa principal de fallos secundarios de rollback/compensación. Preservar en memoria no autoriza registrar secretos. |
| ERR-04 | Sanitizar antes de truncar. Prohibir ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales en respuestas. Preferir códigos y descripciones controladas si no puede garantizarse la limpieza del proveedor. |
| ERR-05 | Correlacionar respuesta y logs por requestId. Registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. Prohibir tokens, passwords, connection strings, contenido documental y SQL sensible también en logs. |
| ERR-06 | Mantener diagnóstico público seguro disponible en Production, visible en Network, sin depender de stdout, Development ni páginas de excepción. Console requiere comportamiento frontend; no se promete automáticamente. |
| ERR-07 | Inspeccionar consumidores, serializadores y resolución del HTTP status antes de cambiar contratos existentes. Preservar significado de message y códigos/estados existentes. Admitir un contrato alternativo con diagnóstico equivalente si se identifica y se aportan evidencia y pruebas; no duplicarlo ni migrarlo solo para cumplir una convención. |
| ERR-08 | Exigir pruebas de contrato, sanitización, propagación, compatibilidad y correlación observable. Aprobación textual no certifica ejecución ni resolución del incidente original. |

## Ejemplo compatible

Fragmento ilustrativo del fallo de creación de expediente; conservar los demás campos del contrato:

```json
{
  "success": false,
  "message": "EXPEDIENTE_CREATE_FAILED",
  "data": null,
  "errors": [{"Code": "EXPEDIENTE_CREATE_FAILED", "UserMessage": "No fue posible crear el expediente."}],
  "meta": {
    "RequestId": "identificador-correlacionado",
    "Metadata": {
      "Stage": "lookup",
      "Operation": "ResolveLookup",
      "TechnicalCode": "LOOKUP_QUERY_FAILED",
      "TechnicalDetail": "No fue posible consultar la clasificación documental."
    }
  }
}
```

El ejemplo no declara implementada esa respuesta. Revisar el consumidor y la serialización real. Si almacenamiento ya ofrece diagnóstico equivalente en otro campo, identificar ese campo y exigir las pruebas correspondientes; decir solamente «legacy» o «no aplica» no justifica una excepción.

## Escritura de prompts y detección

Incluir una sección Markdown `## APLICABILIDAD / CONTRATO DE ERRORES` con `Tipo: API nueva`, `Tipo: API existente`, `Tipo: tooling`, `Tipo: documentación` o `Tipo: frontend`, y el alcance concreto. También se inspeccionan OBJETIVO y ALCANCE. Expresar requisitos como instrucciones en párrafos o viñetas, con comportamiento y campos relacionados juntos. Usar la [plantilla](Prompts/PLANTILLA-Contrato-Errores-Api.md); no basta copiar nombres de campos, un JSON o los IDs ERR.

El revisor normaliza acentos, mayúsculas y CRLF/LF. Su análisis léxico es deliberadamente limitado: no interpreta semántica completa, no valida código ni ejecuta APIs, no usa LLM ni red. Redacciones equivalentes no reconocidas requieren reformular el párrafo o revisión manual; nunca atribuir cumplimiento runtime por ausencia de hallazgos. Alcances contradictorios o ambiguos generan revisión manual. Referencias incidentales fuera de las secciones de alcance no activan esta regla.

## Hallazgos

| Código | Severidad | Requisitos |
|---|---|---|
| API_ERROR_DIAGNOSTIC_REQUIRED | BLOCKER | ERR-01/02 |
| API_ERROR_CAUSE_PRESERVATION_REQUIRED | BLOCKER | ERR-03 |
| API_ERROR_SANITIZATION_REQUIRED | BLOCKER | ERR-04 |
| API_ERROR_CORRELATION_REQUIRED | BLOCKER | ERR-05 |
| API_ERROR_PRODUCTION_REQUIRED | MAJOR | ERR-06 |
| API_ERROR_COMPATIBILITY_REQUIRED | BLOCKER, contratos existentes | ERR-07 |
| API_ERROR_TESTS_REQUIRED | MAJOR | ERR-08 |
| API_ERROR_SCOPE_REVIEW_REQUIRED | MAJOR | Aplicabilidad requiere revisión manual |

Se consolidan los dos hallazgos previos de sanitización/excepción cruda cuando aplica la regla nueva. Las demás reglas históricas continúan vigentes y pueden ser más amplias. El esquema de reporte no cambia: `status`, `promptPath`, `skillSource`, `reviewedAtUtc`, `summary`, `findings`; cada hallazgo incluye severidad, código, mensaje, corrección esperada y evidencia textual limitada. Exit 1 por BLOCKER, 0 sin BLOCKER (puede haber MAJOR pendientes), 2 por error de entrada/ejecución. `pass` significa solo ausencia de bloqueantes textuales.
