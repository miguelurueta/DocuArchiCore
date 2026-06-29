# Clases

```mermaid
classDiagram
  class IOcrConfigurationResolver {
    +ResolveAsync(request)
    +CreatePreparedJobAsync(request, usuario)
  }
  class IOcrConfigurationRepository {
    +GetActiveProfileAsync(alias, sourceKind, extension, requestedProfileKey)
    +GetActiveEngineAsync(alias, engineConfigId)
  }
  class IOcrJobRepository {
    +CreatePreparedJobAsync(job, alias, usuario)
  }
  class OcrConfigurationSnapshot
  class OcrEngineConfig
  class OcrProfileConfig
  class OcrJob

  IOcrConfigurationResolver --> IOcrConfigurationRepository
  IOcrConfigurationResolver --> IOcrJobRepository
  IOcrConfigurationResolver --> OcrConfigurationSnapshot
  IOcrConfigurationRepository --> OcrEngineConfig
  IOcrConfigurationRepository --> OcrProfileConfig
  IOcrJobRepository --> OcrJob
```
