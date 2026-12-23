# 17-Clases-ISolicitudDocumentalContextIndexRepository

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalContextIndexRepository["ISolicitudDocumentalContextIndexRepository [code]"]
class code_SolicitudDocumentalContextIndexRepository["SolicitudDocumentalContextIndexRepository [code]"]
code_ISolicitudDocumentalContextIndexRepository : +ConsultarContextoAsync(ambito, identidadResuelta, cancelacion) Task~SolicitudContextoPersistidoNullable~
code_ISolicitudDocumentalContextIndexRepository : +GuardarProyeccionAsync(ambito, proyeccion, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexRepository : -_persistencia PersistenciaContextoSolicitud
code_SolicitudDocumentalContextIndexRepository : +SolicitudDocumentalContextIndexRepository(conexiones, motor) void
code_SolicitudDocumentalContextIndexRepository : -ActualizarCobertura(contexto, documentos) void
code_SolicitudDocumentalContextIndexRepository : +ConsultarContextoAsync(ambito, identidadResuelta, cancelacion) Task~SolicitudContextoPersistidoNullable~
code_SolicitudDocumentalContextIndexRepository : -ConsultarFilaContextoAsync(sesion, clave) Task~SolicitudContextoFilaNullable~
code_SolicitudDocumentalContextIndexRepository : -ConsultarVinculoVigente(json) bool
code_SolicitudDocumentalContextIndexRepository : -GuardarAsociacionAsync(sesion, ambito, eventoOrigen, contexto, entrada, fila, ahora, vinculado) Task~SolicitudDocumentoFila~
code_SolicitudDocumentalContextIndexRepository : -GuardarLoteAsync(sesion, ambito, proyeccion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexRepository : +GuardarProyeccionAsync(ambito, proyeccion, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexRepository : ~InvalidarContextoSeguimientoAsync(sesion, ambito, identidadResuelta, evento, ahora, motivo) Task
code_SolicitudDocumentalContextIndexRepository : ~ValidarIdentidadOriginal(json, original) void
code_SolicitudDocumentalContextIndexRepository ..|> code_ISolicitudDocumentalContextIndexRepository
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
