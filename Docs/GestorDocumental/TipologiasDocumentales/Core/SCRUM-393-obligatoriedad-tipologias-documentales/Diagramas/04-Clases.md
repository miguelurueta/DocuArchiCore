# Diagrama de clases

```mermaid
classDiagram
  SolicitaListaTipologiasDocumentalesController --> IServiceSolicitaListaTipologiasDocumentales
  IServiceSolicitaListaTipologiasDocumentales <|.. ServiceSolicitaListaTipologiasDocumentales
  ServiceSolicitaListaTipologiasDocumentales --> IContextoTipologiaResolverService
  ServiceSolicitaListaTipologiasDocumentales --> ISolicitaListaTipologiasDocumentalesRepository
  ISolicitaListaTipologiasDocumentalesRepository <|.. SolicitaListaTipologiasDocumentalesRepository
  SolicitaListaTipologiasDocumentalesRepository --> IDapperCrudEngine
  ServiceSolicitaListaTipologiasDocumentales --> TipologiasDocumentalesResponseDto
  TipologiasDocumentalesResponseDto "1" o-- "*" TipologiaDocumentalDto

  class TipologiasDocumentalesResponseDto {
    +bool requiereTipologia
    +string contextoSolicitado
    +string contextoResuelto
    +string fuenteConfiguracion
    +TipologiaDocumentalDto[] tipologias
  }
  class TipologiaDocumentalDto {
    +long id
    +string descripcion
    +bool obligatorio
    +bool unico
  }
```
