# Clases

```mermaid
classDiagram
    class PlantillaRadicacionController {
      +SolicitaPlantillaDefaultRadicacion()
    }
    class IPlantillaRadicacionDefaultService {
      +SolicitarPlantillaDefaultAsync(string, string)
    }
    class PlantillaRadicacionDefaultService
    class ISystemPlantillaRadicadoR {
      +SolicitaEstructuraPlantillaRadicacionDefault(string)
    }
    class PlantillaRadicacionDefaultDto {
      +int IdPlantillaRadicado
      +string NombrePlantilla
      +string TipoPlantilla
    }
    PlantillaRadicacionController --> IPlantillaRadicacionDefaultService
    PlantillaRadicacionDefaultService ..|> IPlantillaRadicacionDefaultService
    PlantillaRadicacionDefaultService --> ISystemPlantillaRadicadoR
    PlantillaRadicacionDefaultService --> PlantillaRadicacionDefaultDto
```

