# Funciones principales

| Capa | Símbolo real | Retorno | Responsabilidad |
|---|---|---|---|
| API | `InstrumentosArchivisticosController.GetRetention(int, int, int?, string)` | `Task<ActionResult<AppResponses<InstrumentoArchivisticoRetencionDto>>>` | Resuelve correlación y contexto; delega al servicio y traduce el código funcional a HTTP. |
| Servicio | `IInstrumentoArchivisticoRetencionService.CalculateAsync(int, int, int?, string, string, int, string)` | `Task<AppResponses<InstrumentoArchivisticoRetencionDto>>` | Valida, consulta configuración y aplica reglas TRD/TVD. |
| Repositorio | `GetInstrumentAsync(int, string)` | `Task<InstrumentoRetencionInstrumentRow?>` | Obtiene tipo del instrumento mediante `QueryOptions`. |
| Repositorio | `GetSeriesRetentionAsync(int, int, string)` | `Task<InstrumentoRetencionConfigurationRow?>` | Obtiene tiempos de una serie relacionada con el instrumento. |
| Repositorio | `GetSubSeriesRetentionAsync(int, int, string)` | `Task<InstrumentoRetencionConfigurationRow?>` | Obtiene tiempos de una subserie relacionada con la serie. |
| Regla | `InstrumentoArchivisticoRetencionRules.Calculate(...)` | `InstrumentoArchivisticoRetencionDto` | Normaliza fecha y calcula retención sin valores hardcodeados. |

Las firmas completas y sus rutas están en el [flujo técnico](03-Flujo-Tecnico-Detallado.md).
