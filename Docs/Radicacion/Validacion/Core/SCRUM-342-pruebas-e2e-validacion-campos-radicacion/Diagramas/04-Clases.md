# Clases

```mermaid
classDiagram
  class AsignacionCamposValidacionDinamicaRequestDto {
    int IdScript
    string CampoRadicacion
    int IdPlantillaRadicacion
    string IdRegistroValidacion
  }
  class AsignacionCamposValidacionDinamicaResponseDto {
    int IdScript
    string CampoRadicacion
    List~CampoAsignadoValidacionDinamicaDto~ Campos
  }
  class CampoAsignadoValidacionDinamicaDto {
    string NombreCampo
    string TipoCampo
    string Valor
    bool SoloLectura
    string Origen
  }
  class PlantillaRadicacionController {
    AsignarCamposValidacionDinamica(request)
    SolicitaEstructuraCamposRadicacion()
  }
  class AsignacionCamposValidacionDinamicaService {
    AsignarCamposAsync(request, defaultDbAlias, requestId)
  }
  class Scrum342E2ETest {
    discoverScenario()
    loadLiveConfig()
    writeEvidence()
  }
  PlantillaRadicacionController --> AsignacionCamposValidacionDinamicaService
  AsignacionCamposValidacionDinamicaService --> AsignacionCamposValidacionDinamicaRequestDto
  AsignacionCamposValidacionDinamicaService --> AsignacionCamposValidacionDinamicaResponseDto
  AsignacionCamposValidacionDinamicaResponseDto --> CampoAsignadoValidacionDinamicaDto
  Scrum342E2ETest --> PlantillaRadicacionController
```
