# Contrato compatible del histórico

Endpoint existente: POST api/GestionCorrespondencia/respuestas/contexto-historico, [Authorize], claims defaulalias/usuarioid; con el flag habilitado se exige IdUsuarioDa válido para lectura documental. No crear contexto-agente. Request y límites actuales permanecen. Serializador actual conserva casing de propiedades.

| Campo previo | Bloque común AgentContext | Regla |
|---|---|---|
| RequestId / meta.RequestId | requestId | Misma correlación, sin duplicar claves en el objeto anterior |
| No existe versión común | schemaVersion | agent-context-v1 |
| No existe identidad de consulta durable | contextRequestId | UUID servidor diferente de correlación |
| ContextStatus | contextStatus | Normalización conservadora; preservar estado previo y explicar degradación del común |
| Fuentes | sources | Solo fuentes con procedencia comprobada; no copiar IDs locales como si fueran compartidos |
| DatosFaltantes | missingData | Arrays vacíos, nunca null |
| Warnings | warnings | Incluir limitación institucional y falta de procedencia |
| Limits/SourceCoverage | limits.truncated | Unión de truncamiento real y cobertura incompleta |

AgentContext es propiedad opcional omitida cuando el adaptador está deshabilitado; sus campos internos usan nombres JSON explícitos lowerCamelCase. El resto del DTO no se cambia de casing. La tool futura usa ese bloque y no confunde el histórico con hechos actuales.

SourceRef: sourceType, stableSourceId opaco, sourceVersion, extractionRef, fragmentId, contextRequestId, confidence y usage. Para metadatos no se exige un job OCR; para citas de fragmentos se exige identidad/versiones comprobadas. Fuentes no resolubles no se anuncian como exactas. No inventar confidence alta ni otra extracción. La resolución es servicio interno, no API adicional en esta fase.

HTTP baseline: 200 éxito, 400 fallo de servicio, 401 sin autenticación. La denegación documental mantiene 400 y no introduce política de rol/403; no se atribuye cobertura 403 a este endpoint. Conservar significado de message, Code, UserMessage y meta.RequestId. ERR-01..08 exige diagnóstico aditivo sanitizado, causa preservada y pruebas Production; véanse design.md D-07 y la norma. No basta un JSON ejemplo ni una lista de campos.
