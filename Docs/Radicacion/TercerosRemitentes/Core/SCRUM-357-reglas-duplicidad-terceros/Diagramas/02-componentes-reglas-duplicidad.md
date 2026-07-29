# Diagrama de Componentes

```mermaid
classDiagram
    class TercerosPlantillaValidacionController {
        +Crear(request)
        +Actualizar(idRegistro, request)
    }

    class ITercerosPlantillaValidacionService {
        +CrearAsync(request, alias, requestId)
        +ActualizarAsync(idRegistro, request, alias, requestId)
    }

    class ITercerosDuplicidadValidacionService {
        +EvaluarAsync(idPlantilla, tabla, pk, campos, metadata, alias, excluirId)
    }

    class ITercerosDuplicidadReglasRepository {
        +ObtenerReglasActivasAsync(idPlantilla, alias, requestId)
        +BuscarCandidatosAsync(tabla, pk, metadata, campos, alias, excluirId)
    }

    class TerceroOperacionResponseDto {
        +int IdScript
        +int IdRegistro
        +TerceroRowTomDto RowTom
        +TerceroDuplicidadResultadoDto Duplicidad
    }

    class TerceroDuplicidadResultadoDto {
        +string CodigoRegla
        +string Accion
        +string Comparador
        +Campos[]
        +Candidatos[]
    }

    TercerosPlantillaValidacionController --> ITercerosPlantillaValidacionService
    ITercerosPlantillaValidacionService --> ITercerosDuplicidadValidacionService
    ITercerosDuplicidadValidacionService --> ITercerosDuplicidadReglasRepository
    ITercerosPlantillaValidacionService --> TerceroOperacionResponseDto
    TerceroOperacionResponseDto --> TerceroDuplicidadResultadoDto
```
