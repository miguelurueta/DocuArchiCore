# Clases

```mermaid
classDiagram
    class TercerosPlantillaUbicacionContractTests
    class TercerosPlantillaUbicacionDebtGuardTests
    class TercerosPlantillaUbicacionServiceTests
    class TercerosPlantillaValidacionController
    class TercerosPlantillaUbicacionService
    class TerceroFormularioResponseDto
    class TerceroUbicacionMetadataDto

    TercerosPlantillaUbicacionContractTests --> TercerosPlantillaValidacionController
    TercerosPlantillaUbicacionContractTests --> TerceroFormularioResponseDto
    TerceroFormularioResponseDto --> TerceroUbicacionMetadataDto
    TercerosPlantillaUbicacionServiceTests --> TercerosPlantillaUbicacionService
    TercerosPlantillaUbicacionDebtGuardTests --> TercerosPlantillaValidacionController
```
