# Clases

```mermaid
classDiagram
    class TramiteController {
      +SolicitaFechaLimiteRespuesta(int idTipoTramite, DateTime? fechaBase = null)
    }
    class IFechaLimiteRespuestaService {
      +SolicitaFechaLimiteRespuesta(int idTipoTramite, string defaultDbAlias, DateTime? fechaBase = null)
    }
    class FechaLimiteRespuestaService
    class FechaLimiteRespuestaDto {
      +int IdTipoTramite
      +int IdPlantilla
      +int DiasVencimiento
      +string FechaLimiteRespuesta
    }
    class ISystemPlantillaRadicadoR
    class ITotalDiasVencimientoTramiteRepository
    class IListaDiasFeriadosTramiteRepository

    TramiteController --> IFechaLimiteRespuestaService
    FechaLimiteRespuestaService ..|> IFechaLimiteRespuestaService
    FechaLimiteRespuestaService --> ISystemPlantillaRadicadoR
    FechaLimiteRespuestaService --> ITotalDiasVencimientoTramiteRepository
    FechaLimiteRespuestaService --> IListaDiasFeriadosTramiteRepository
    FechaLimiteRespuestaService --> FechaLimiteRespuestaDto
```

