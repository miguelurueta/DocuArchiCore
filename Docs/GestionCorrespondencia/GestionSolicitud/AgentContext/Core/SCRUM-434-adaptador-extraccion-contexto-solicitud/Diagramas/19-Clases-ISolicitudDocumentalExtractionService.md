# 19-Clases-ISolicitudDocumentalExtractionService

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalExtractionService["ISolicitudDocumentalExtractionService [code]"]
class code_SolicitudDocumentalExtractionService["SolicitudDocumentalExtractionService [code]"]
code_ISolicitudDocumentalExtractionService : +LeerReferenciasPreparadasAsync(entrada, actor, requestId, cancelacion) Task~SolicitudDocumentalContextResponseDto~
code_ISolicitudDocumentalExtractionService : +PrepararReferenciasDocumentoAsync(identidad, resultado, identidadContexto, eventoOrigen, cancelacion) Task~SolicitudDocumentoProyeccion~
code_SolicitudDocumentalExtractionService : -MaximoTokensEstimados int
code_SolicitudDocumentalExtractionService : +SolicitudDocumentalExtractionService(consultas, indices, identidades, disponibilidad, lector, opciones, logger) void
code_SolicitudDocumentalExtractionService : -ConsultarInventarioLecturaAsync(entrada, actor, requestId, cancelacion) Task~ResultadoConsultaConInventario~
code_SolicitudDocumentalExtractionService : +LeerReferenciasPreparadasAsync(entrada, actor, requestId, cancelacion) Task~SolicitudDocumentalContextResponseDto~
code_SolicitudDocumentalExtractionService : +PrepararReferenciasDocumentoAsync(identidad, resultado, identidadContexto, eventoOrigen, cancelacion) Task~SolicitudDocumentoProyeccion~
code_SolicitudDocumentalExtractionService : -ResolverAmbitoLectura(actor, usuarioDocumental, usuarioGestion) StorageProcessingScope
code_SolicitudDocumentalExtractionService : -SanitizarYLimitarFragmento(texto, caracteresDisponibles, tokensDisponibles, tokensEstimados, truncado) string
code_SolicitudDocumentalExtractionService ..|> code_ISolicitudDocumentalExtractionService
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
