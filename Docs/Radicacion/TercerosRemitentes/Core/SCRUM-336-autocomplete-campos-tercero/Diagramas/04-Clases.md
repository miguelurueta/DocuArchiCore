# Clases

```mermaid
classDiagram
    class TerceroCampoAutocompleteRequestDto {
        int IdScript
        string NombreCampo
        string TextoBuscado
    }

    class TerceroCampoAutocompleteOptionDto {
        object IdValue
        string TexValue
    }

    class TercerosPlantillaValidacionController {
        AutocompleteCampo(request)
    }

    class ITercerosPlantillaValidacionService {
        AutocompleteCampoAsync(request, defaultDbAlias, requestId, usuarioId)
    }

    class ITercerosPlantillaValidacionRepository {
        SolicitaOpcionesAutocompleteCampoAsync(plantilla, campo, texto, limite, alias)
    }

    TercerosPlantillaValidacionController --> ITercerosPlantillaValidacionService
    ITercerosPlantillaValidacionService --> ITercerosPlantillaValidacionRepository
    ITercerosPlantillaValidacionService --> TerceroCampoAutocompleteRequestDto
    ITercerosPlantillaValidacionRepository --> TerceroCampoAutocompleteOptionDto
```
