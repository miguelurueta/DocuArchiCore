# Clases

```mermaid
classDiagram
    class TercerosPlantillaValidacionController {
      +Actualizar(int, TerceroActualizarRequestDto)
    }
    class ITercerosPlantillaValidacionService {
      +ActualizarAsync(int, TerceroActualizarRequestDto, string, string, int?)
    }
    class TercerosPlantillaValidacionService
    class ITercerosPlantillaValidacionRepository {
      +ActualizarRegistroAsync(...)
    }
    class ITercerosDuplicidadValidacionService {
      +EvaluarAsync(..., camposModificados, requestId)
    }
    class TercerosPlantillaValidacionRepository
    class TerceroActualizarRequestDto
    class TerceroOperacionResponseDto

    TercerosPlantillaValidacionController --> ITercerosPlantillaValidacionService
    TercerosPlantillaValidacionService ..|> ITercerosPlantillaValidacionService
    TercerosPlantillaValidacionService --> ITercerosPlantillaValidacionRepository
    TercerosPlantillaValidacionService --> ITercerosDuplicidadValidacionService
    TercerosPlantillaValidacionRepository ..|> ITercerosPlantillaValidacionRepository
    TerceroOperacionResponseDto --> TerceroActualizarRequestDto
```
