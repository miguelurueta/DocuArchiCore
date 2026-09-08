# Clases

```mermaid
classDiagram
    class TercerosPlantillaValidacionController {
      +Crear(TerceroGuardarRequestDto)
      +ObtenerFormulario(TerceroFormularioRequestDto)
    }
    class ITercerosPlantillaValidacionService {
      +CrearAsync(request, alias, requestId, usuarioId)
      +ObtenerFormularioAsync(request, alias, requestId, usuarioId)
    }
    class TercerosPlantillaValidacionService
    class ITercerosPlantillaValidacionRepository {
      +CrearRegistroAsync(tabla, pk, campos, metadata, alias, usuario)
      +SolicitaScriptFormularioAsync(idScript, alias)
      +SolicitaValoresRegistroAsync(tabla, pk, idRegistro, columnas, alias)
    }
    class ITercerosDuplicidadValidacionService {
      +EvaluarAsync(..., excluirIdRegistro, camposModificados, requestId)
    }
    class ITercerosDuplicidadReglasRepository {
      +ObtenerReglasActivasAsync(idPlantillaValidacion, alias, requestId)
      +BuscarCandidatosAsync(tabla, pk, metadata, campos, alias, excluirIdRegistro, requestId)
    }
    class TerceroGuardarRequestDto
    class TerceroOperacionResponseDto
    class TerceroRowTomDto

    TercerosPlantillaValidacionController --> ITercerosPlantillaValidacionService
    TercerosPlantillaValidacionService ..|> ITercerosPlantillaValidacionService
    TercerosPlantillaValidacionService --> ITercerosPlantillaValidacionRepository
    TercerosPlantillaValidacionService --> ITercerosDuplicidadValidacionService
    ITercerosDuplicidadValidacionService --> ITercerosDuplicidadReglasRepository
    TerceroOperacionResponseDto --> TerceroRowTomDto
```

