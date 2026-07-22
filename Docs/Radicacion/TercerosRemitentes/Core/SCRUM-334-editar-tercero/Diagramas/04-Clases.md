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
    class TercerosPlantillaValidacionRepository
    class TerceroActualizarRequestDto
    class TerceroOperacionResponseDto

    TercerosPlantillaValidacionController --> ITercerosPlantillaValidacionService
    TercerosPlantillaValidacionService ..|> ITercerosPlantillaValidacionService
    TercerosPlantillaValidacionService --> ITercerosPlantillaValidacionRepository
    TercerosPlantillaValidacionRepository ..|> ITercerosPlantillaValidacionRepository
    TerceroOperacionResponseDto --> TerceroActualizarRequestDto
```
