# Clases

```mermaid
classDiagram
    class RadicacionPendientesController {
      +Contador()
    }
    class IRadicacionPendientesContadorService {
      +SolicitaTotalPendientes(idUsuarioGestion, defaultDbAlias, requestId)
    }
    class RadicacionPendientesContadorService
    class IRadicacionPendientesContadorRepository {
      +SolicitaTotalPendientes(idPlantilla, idUsuarioRadicacion, defaultDbAlias)
    }
    class RadicacionPendientesContadorRepository
    class RadicacionPendientesContadorDto {
      +int TotalPendientes
    }

    RadicacionPendientesController --> IRadicacionPendientesContadorService
    IRadicacionPendientesContadorService <|.. RadicacionPendientesContadorService
    RadicacionPendientesContadorService --> IRadicacionPendientesContadorRepository
    IRadicacionPendientesContadorRepository <|.. RadicacionPendientesContadorRepository
    RadicacionPendientesContadorService --> RadicacionPendientesContadorDto
    RadicacionPendientesContadorRepository --> RadicacionPendientesContadorDto
```
