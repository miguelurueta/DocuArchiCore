# Clases

```mermaid
classDiagram
    class TercerosPlantillaValidacionController {
        +Eliminar(idRegistro, request)
    }
    class TercerosPlantillaValidacionService {
        +EliminarAsync(idRegistro, request, alias, requestId, usuarioId)
    }
    class ITercerosPlantillaValidacionRepository {
        +SolicitaPlantillasRadicacionConReferenciaAsync(idScript, idRegistro, alias)
        +TieneGuiasEnvioAsync(idRegistro, alias)
        +ExisteRelacionValidacionRadicacionAsync(idPlantillaValidacion, idRegistro, alias)
    }
    class TercerosPlantillaValidacionRepository {
        -CampoTerceroExternoRadicacion
        +SolicitaPlantillasRadicacionConReferenciaAsync(idScript, idRegistro, alias)
    }
    class IDapperCrudEngine {
        +GetAllAsync(QueryOptions)
    }

    TercerosPlantillaValidacionController --> TercerosPlantillaValidacionService
    TercerosPlantillaValidacionService --> ITercerosPlantillaValidacionRepository
    ITercerosPlantillaValidacionRepository <|.. TercerosPlantillaValidacionRepository
    TercerosPlantillaValidacionRepository --> IDapperCrudEngine
```
