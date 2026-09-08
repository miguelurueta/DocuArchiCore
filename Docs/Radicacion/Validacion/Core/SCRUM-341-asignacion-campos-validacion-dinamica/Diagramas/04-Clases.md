```mermaid
classDiagram
  class PlantillaRadicacionController
  class IAsignacionCamposValidacionDinamicaService
  class AsignacionCamposValidacionDinamicaService
  class AsignacionCamposValidacionDinamicaRequestDto
  class AsignacionCamposValidacionDinamicaResponseDto
  class CampoAsignadoValidacionDinamicaDto
  class IPlantillaValidacionR
  class IDetallePlantillaRadicadoR
  PlantillaRadicacionController --> IAsignacionCamposValidacionDinamicaService
  IAsignacionCamposValidacionDinamicaService <|.. AsignacionCamposValidacionDinamicaService
  AsignacionCamposValidacionDinamicaService --> IPlantillaValidacionR
  AsignacionCamposValidacionDinamicaService --> IDetallePlantillaRadicadoR
  AsignacionCamposValidacionDinamicaService --> AsignacionCamposValidacionDinamicaRequestDto
  AsignacionCamposValidacionDinamicaService --> AsignacionCamposValidacionDinamicaResponseDto
  AsignacionCamposValidacionDinamicaResponseDto --> CampoAsignadoValidacionDinamicaDto
```
