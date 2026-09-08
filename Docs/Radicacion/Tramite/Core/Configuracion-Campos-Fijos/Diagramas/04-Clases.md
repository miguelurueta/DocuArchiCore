# Clases

```mermaid
classDiagram
    class RadicacionCamposFijosOptions {
        Dictionary~string, RadicacionCampoFijoOptions~
    }

    class RadicacionCampoFijoOptions {
        string Alias
        int? MaxLength
        List~string~ Equivalentes
    }

    class IRadicacionCampoFijoPolicyService {
        +Canonicalizar(string) string
        +ResolverAlias(string) string
        +ResolverMaxLengthFuncional(string) int?
        +ResolverMaxLengthOrDefault(string, int) int
    }

    class RadicacionCampoFijoPolicyService
    class ValidaDimensionCamposService
    class PlantillaRadicacionL
    class RadicacionServiceCollectionExtensions

    IRadicacionCampoFijoPolicyService <|.. RadicacionCampoFijoPolicyService
    RadicacionCampoFijoPolicyService --> RadicacionCamposFijosOptions
    RadicacionCamposFijosOptions --> RadicacionCampoFijoOptions
    ValidaDimensionCamposService --> IRadicacionCampoFijoPolicyService
    PlantillaRadicacionL --> IRadicacionCampoFijoPolicyService
    RadicacionServiceCollectionExtensions --> IRadicacionCampoFijoPolicyService
```
