# Clases

```mermaid
classDiagram
  class ServiceSolicitaListaTipologiasDocumentales
  class ITipologiasDocumentalesContextCoordinator
  class ITipologiasDocumentalesContextStrategy
  class ContextoTipologiaResolverService
  class ISolicitaListaTipologiasDocumentalesRepository
  ServiceSolicitaListaTipologiasDocumentales --> ITipologiasDocumentalesContextCoordinator
  ITipologiasDocumentalesContextCoordinator o-- ITipologiasDocumentalesContextStrategy
  ITipologiasDocumentalesContextStrategy --> ContextoTipologiaResolverService
  ITipologiasDocumentalesContextStrategy --> ISolicitaListaTipologiasDocumentalesRepository
```
