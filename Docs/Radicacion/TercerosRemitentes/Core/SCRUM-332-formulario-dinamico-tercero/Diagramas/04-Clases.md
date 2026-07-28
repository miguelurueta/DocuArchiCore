# Clases

```mermaid
classDiagram
  class TercerosPlantillaValidacionController {
    +ObtenerFormulario(request)
  }

  class ITercerosPlantillaValidacionService {
    +ObtenerFormularioAsync(request, alias, requestId, usuarioId)
  }

  class TercerosPlantillaValidacionService {
    -Validate()
    -MapCampo()
    -ResolveControl()
  }

  class ITercerosPlantillaValidacionRepository {
    +SolicitaScriptFormularioAsync(idScript, alias)
    +SolicitaValoresRegistroAsync(tabla, pk, idRegistro, columnas, alias)
  }

  class TerceroFormularioRequestDto {
    +IdScript
    +IdRegistro
    +Modo
  }

  class TerceroFormularioResponseDto {
    +IdScript
    +IdRegistro
    +NombrePlantillaValidacion
    +CampoPrimaryKey
    +Campos
    +Permisos
  }

  TercerosPlantillaValidacionController --> ITercerosPlantillaValidacionService
  ITercerosPlantillaValidacionService <|.. TercerosPlantillaValidacionService
  TercerosPlantillaValidacionService --> ITercerosPlantillaValidacionRepository
  ITercerosPlantillaValidacionRepository <|.. TercerosPlantillaValidacionRepository
  TercerosPlantillaValidacionService --> TerceroFormularioResponseDto
  TercerosPlantillaValidacionController --> TerceroFormularioRequestDto
```

## Actualizacion SCRUM-356

`TerceroCampoFormularioDto` incluye `MaxLength:int?` y `ValidaCapitalText:bool`. `TercerosPlantillaValidacionService` agrega helper interno `ResolveMaxLength`.
