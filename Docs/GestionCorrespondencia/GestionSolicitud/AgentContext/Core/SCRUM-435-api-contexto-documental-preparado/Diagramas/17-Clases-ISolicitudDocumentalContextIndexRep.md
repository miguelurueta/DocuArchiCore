# 17-Clases-ISolicitudDocumentalContextIndexRep

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalContextIndexRepository["ISolicitudDocumentalContextIndexRepository [code]"]
class code_SolicitudDocumentalContextIndexRepository["SolicitudDocumentalContextIndexRepository [code]"]
code_ISolicitudDocumentalContextIndexRepository : +ConsultarContextoAsync(ambito, identidadResuelta, cancelacion) Task~SolicitudContextoPersistidoNullable~
code_ISolicitudDocumentalContextIndexRepository : +GuardarProyeccionAsync(ambito, proyeccion, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexRepository : -_persistencia PersistenciaContextoSolicitud
code_SolicitudDocumentalContextIndexRepository : +SolicitudDocumentalContextIndexRepository(conexiones, motor)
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

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
