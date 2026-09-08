# Clases

```mermaid
classDiagram
    class TercerosPlantillaValidacionController {
        +Eliminar(int idRegistro, TerceroEliminarRequestDto request)
    }
    class ITercerosPlantillaValidacionService {
        +EliminarAsync(int idRegistro, TerceroEliminarRequestDto request, string alias, string requestId, int? usuarioId)
    }
    class TercerosPlantillaValidacionService
    class ITercerosPlantillaValidacionRepository {
        +TieneGuiasEnvioAsync(int idRegistro, string alias)
        +SolicitaPlantillasRadicacionConReferenciaAsync(int idScript, int idRegistro, string alias)
        +ExisteRelacionValidacionRadicacionAsync(int idPlantillaValidacion, int idRegistro, string alias)
        +EliminarRegistroAsync(string tabla, string pk, int idRegistro, string alias)
    }
    class TercerosPlantillaValidacionErrorCatalog {
        +TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO
        +TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES
        +TERCEROS_ELIMINAR_HAS_RADICACION_RELATION
    }
    class AppMeta {
        +string Status
        +string RequestId
        +Dictionary Metadata
    }
    class TerceroEliminarRequestDto {
        +int IdScript
    }
    class TerceroOperacionResponseDto {
        +int IdScript
        +int IdRegistro
        +TerceroRowTomDto RowTom
    }
    TercerosPlantillaValidacionController --> ITercerosPlantillaValidacionService
    TercerosPlantillaValidacionService ..|> ITercerosPlantillaValidacionService
    TercerosPlantillaValidacionService --> ITercerosPlantillaValidacionRepository
    TercerosPlantillaValidacionService --> TercerosPlantillaValidacionErrorCatalog
    TercerosPlantillaValidacionErrorCatalog --> AppMeta
```
