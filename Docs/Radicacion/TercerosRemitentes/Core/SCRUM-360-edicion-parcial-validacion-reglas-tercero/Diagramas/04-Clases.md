# Clases

```mermaid
classDiagram
  class TercerosPlantillaValidacionService {
    +ActualizarAsync(request)
    -DetectarCamposModificados(actuales, efectivos)
  }

  class TercerosDuplicidadValidacionService {
    +EvaluarAsync(contexto)
    -FiltrarReglasPorCamposModificados(reglas, campos)
  }

  class TercerosDuplicidadReglasRepository {
    +BuscarReglasActivasAsync(...)
    +BuscarCandidatosAsync(...)
  }

  class ContextoEdicionTercero {
    +IdRegistroActual
    +ValoresActuales
    +ValoresEfectivos
    +CamposModificados
  }

  TercerosPlantillaValidacionService --> ContextoEdicionTercero
  TercerosPlantillaValidacionService --> TercerosDuplicidadValidacionService
  TercerosDuplicidadValidacionService --> TercerosDuplicidadReglasRepository
```

