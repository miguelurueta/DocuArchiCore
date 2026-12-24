# 20-Clases-ISolicitudDocumentalExtractionServi

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalExtractionService["ISolicitudDocumentalExtractionService [code]"]
class code_SolicitudDocumentalExtractionService["SolicitudDocumentalExtractionService [code]"]
code_ISolicitudDocumentalExtractionService : +LeerReferenciasPreparadasAsync(entrada, actor, requestId, cancelacion) Task~SolicitudDocumentalContextResponseDto~
code_ISolicitudDocumentalExtractionService : +PrepararReferenciasDocumentoAsync(identidad, resultado, identidadContexto, eventoOrigen, cancelacion) Task~SolicitudDocumentoProyeccion~
code_SolicitudDocumentalExtractionService : -MaximoTokensEstimados int
code_SolicitudDocumentalExtractionService : +SolicitudDocumentalExtractionService(consultas, indices, identidades, disponibilidad, lector, opciones, logger)
code_SolicitudDocumentalExtractionService : -ConsultarInventarioLecturaAsync(entrada, actor, requestId, cancelacion) Task~ResultadoConsultaConInventario~
code_SolicitudDocumentalExtractionService : -ContarDisponibilidadFuente(cobertura, estado) void
code_SolicitudDocumentalExtractionService : +LeerReferenciasPreparadasAsync(entrada, actor, requestId, cancelacion) Task~SolicitudDocumentalContextResponseDto~
code_SolicitudDocumentalExtractionService : -NormalizarCodigoRegistroPreparado(codigo) string
code_SolicitudDocumentalExtractionService : +PrepararReferenciasDocumentoAsync(identidad, resultado, identidadContexto, eventoOrigen, cancelacion) Task~SolicitudDocumentoProyeccion~
code_SolicitudDocumentalExtractionService : -ResolverAmbitoLectura(actor, usuarioDocumental, usuarioGestion) StorageProcessingScope
code_SolicitudDocumentalExtractionService : -SanitizarYLimitarFragmento(texto, caracteresDisponibles, tokensDisponibles, tokensEstimados, truncado) string
code_SolicitudDocumentalExtractionService ..|> code_ISolicitudDocumentalExtractionService
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
